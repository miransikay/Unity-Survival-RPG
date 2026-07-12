using UnityEngine;
using UnityEngine.AI;

public class NPCWaypoints : MonoBehaviour
{
    public GameObject npcWaypointsCluster; 
    private Transform[] waypoints;         
    private NavMeshAgent agent;
    private int currentWaypointIndex = 0;
    private Animator animator;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();

        // Cluster içindeki noktaları diziye aktar
        if (npcWaypointsCluster != null)
        {
            waypoints = new Transform[npcWaypointsCluster.transform.childCount];
            for (int i = 0; i < waypoints.Length; i++)
            {
                waypoints[i] = npcWaypointsCluster.transform.GetChild(i);
            }
        }

        // CRITICAL: A short delay or Warp may be required for the agent to settle on the NavMesh
        // Ama en güvenlisi Update içinde kontrol etmektir.
        Invoke("SetNextDestination", 0.1f); 
    }

    void Update()
    {
        // SAFETY CHECK: Skip processing if agent is inactive or not on NavMesh
        // This prevents "GetRemainingDistance" errors in the console.
        if (agent == null || !agent.isOnNavMesh || !agent.isActiveAndEnabled) return;

        // ANIMASYON SENKRONİZASYONU:
        // Ajanın hızı varsa 'iswalking' true olur, durunca false olur.
        if (animator != null)
        {
            bool isMoving = agent.velocity.magnitude > 0.1f;
            animator.SetBool("iswalking", isMoving);
        }

        // Hedefe ulaştı mı kontrol et
        if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            SetNextDestination();
        }
    }

    void SetNextDestination()
    {
        if (waypoints == null || waypoints.Length == 0) return;

        // NavMesh kontrolü olmadan hedef belirleme hataya sebep olabilir
        if (!agent.isOnNavMesh) return;

        if (waypoints[currentWaypointIndex] == null)
        {
            currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length;
            return;
        }

        agent.destination = waypoints[currentWaypointIndex].position;

        currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length;
    }
}