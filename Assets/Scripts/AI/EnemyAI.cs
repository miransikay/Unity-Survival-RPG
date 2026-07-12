using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Rigidbody))]
public class EnemyAI : MonoBehaviour
{
    [Header("General Settings")]
    public string enemyName;
    public float detectRange = 15f;    // Distance to detect the player
    public float attackRange = 2.5f;   // Distance to attack the player
    public float walkSpeed = 3.5f;
    public float runSpeed = 6.0f;

    [Header("Patrol Settings")]
    public GameObject npcWaypointsCluster; // Waypoint cluster parent
    private List<Transform> waypoints = new List<Transform>();
    private int currentWaypointIndex = 0;

    [Header("References")]
    private Transform player;
    private NavMeshAgent agent;
    private Animator animator;
    private Animal animalScript;
    private Rigidbody rb;

    private bool isChasing = false;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        animalScript = GetComponent<Animal>();
        rb = GetComponent<Rigidbody>();
        
        // Find player (Tag must be 'Player')
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            player = playerObj.transform;

        // Retrieve waypoints
        if (npcWaypointsCluster != null)
        {
            foreach (Transform child in npcWaypointsCluster.transform)
            {
                waypoints.Add(child);
            }
        }

        // --- PHYSICS SETTINGS FOR GRAVITY ISSUES ---
        // Enable gravity so the enemy doesn't float in the air
        if (rb != null)
        {
            rb.useGravity = true;           // Use gravity
            rb.isKinematic = false;         // Enable physical falling
            rb.constraints = RigidbodyConstraints.FreezeRotation; // Lock rotation to prevent tipping over
        }

        // Agent configuration
        if (agent != null)
        {
            agent.updatePosition = true;
            agent.updateRotation = true;
            agent.stoppingDistance = attackRange - 0.5f; // Stop when in attack range
        }
        
        SetNextWaypoint();
    }

    void Update()
    {
        // Do nothing if dead
        if (animalScript != null && animalScript.isDead)
        {
            EnableAgent(false);
            return;
        }

        if (player == null) return;

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        // State 1: Chase player if in range
        if (distanceToPlayer <= detectRange)
        {
            ChasePlayer();
        }
        // State 2: Patrol if player is out of range
        else
        {
            Patrol();
        }

        // Update Animator speed parameters
        UpdateAnimation();
    }

    void ChasePlayer()
    {
        isChasing = true;
        agent.speed = runSpeed;
        agent.SetDestination(player.position);

        if (animator != null)
        {
             animator.SetBool("iswalking", false);
             animator.SetBool("isRunning", true); // Run animation if available
        }
    }

    void Patrol()
    {
        isChasing = false;
        agent.speed = walkSpeed;

        if (waypoints.Count == 0) return;

        // Check if destination is reached
        if (!agent.pathPending && agent.remainingDistance < 1f)
        {
            // Advance to the next waypoint
            currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Count;
            SetNextWaypoint();
        }

        if (animator != null)
        {
             animator.SetBool("iswalking", true);
             animator.SetBool("isRunning", false);
        }
    }

    void SetNextWaypoint()
    {
        if (waypoints.Count == 0) return;
        if (waypoints[currentWaypointIndex] != null)
        {
            agent.SetDestination(waypoints[currentWaypointIndex].position);
        }
    }

    void UpdateAnimation()
    {
        // Optional animation parameter checks
    }

    void EnableAgent(bool state)
    {
        if (agent != null && agent.enabled != state) 
            agent.enabled = state;
    }
}
