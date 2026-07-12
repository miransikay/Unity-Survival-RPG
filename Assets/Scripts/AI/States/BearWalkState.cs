using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI; // Required for NavMeshAgent

public class BearWalkState : StateMachineBehaviour
{
    float timer;
    public float walkingTime = 10f;

    Transform player;
    NavMeshAgent agent;

    public float detectionAreaRadius = 18f;
    public float walkSpeed = 2f;

    List<Transform> waypointsList = new List<Transform>();

    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        // Find the player
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) player = playerObj.transform;

        // Get the NavMeshAgent reference
        agent = animator.GetComponent<NavMeshAgent>();
        
        // Look in the parent object if not found on this object
        if (agent == null)
        {
            agent = animator.GetComponentInParent<NavMeshAgent>();
        }

        // If still null, log error and return to prevent crash
        if (agent == null)
        {
            Debug.LogError("ERROR: " + animator.gameObject.name + " is missing NavMeshAgent! Please ensure the component is attached.");
            return; 
        }

        agent.speed = walkSpeed;
        timer = 0;

        // Waypoint check
        NPCWaypoints waypointsScript = animator.GetComponent<NPCWaypoints>();
        if (waypointsScript == null) waypointsScript = animator.GetComponentInParent<NPCWaypoints>();

        if (waypointsScript != null && waypointsScript.npcWaypointsCluster != null)
        {
            waypointsList.Clear(); // Clear list to prevent duplicate entries on state re-entry
            foreach (Transform t in waypointsScript.npcWaypointsCluster.transform)
            {
                waypointsList.Add(t);
            }

            if (waypointsList.Count > 0)
            {
                Vector3 firstPosition = waypointsList[Random.Range(0, waypointsList.Count)].position;
                agent.SetDestination(firstPosition);
            }
        }
    }

    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        // Skip update if agent is null or not on NavMesh
        if (agent == null || !agent.isOnNavMesh) return;

        if (agent.remainingDistance <= agent.stoppingDistance)
        {
            if (waypointsList.Count > 0)
            {
                agent.SetDestination(waypointsList[Random.Range(0, waypointsList.Count)].position);
            }
        }

        timer += Time.deltaTime;
        if (timer > walkingTime)
        {
            animator.SetBool("iswalking", false);
        }

        if (player != null)
        {
            float distanceFromPlayer = Vector3.Distance(player.position, animator.transform.position);
            if (distanceFromPlayer < detectionAreaRadius)
            {
                animator.SetBool("ischasing", true);
            }
        }
    }

    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        // Stop the agent if it exists and is on NavMesh
        if (agent != null && agent.isOnNavMesh)
        {
            agent.SetDestination(agent.transform.position);
        }
    }
}