using UnityEngine;
using UnityEngine.AI;

public class BearChaseState : StateMachineBehaviour
{
    NavMeshAgent agent;
    Transform player;

    public float chaseSpeed = 6f;
    public float stopChasingDistance = 21f;
    public float attackingDistance = 2.5f;

    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        agent = animator.GetComponent<NavMeshAgent>();

        if (agent != null)
        {
            agent.speed = chaseSpeed;
            // CRITICAL: Set stopping distance equal to attack range to prevent the agent from clipping into the player
            agent.stoppingDistance = attackingDistance; 
        }
    }

    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        // 1. GÜVENLİK KONTROLÜ: Ajan NavMesh üzerinde değilse işlem yapma
        if (agent == null || !agent.isOnNavMesh) return;

        float distanceFromPlayer = Vector3.Distance(player.position, animator.transform.position);

        // 2. TAKİP MANTIĞI: Sadece saldırı mesafesinden uzaktaysan hedef güncelle
        if (distanceFromPlayer > attackingDistance)
        {
            agent.isStopped = false;
            agent.SetDestination(player.position);
        }
        else
        {
            // Saldırı mesafesine girdiğinde ajanı durdur ki seni ittirmesin
            agent.isStopped = true;
        }

        animator.transform.LookAt(player);

        // 3. DURUM GEÇİŞLERİ
        if (distanceFromPlayer > stopChasingDistance)
        {
            animator.SetBool("ischasing", false);
        }

        if (distanceFromPlayer < attackingDistance)
        {
            animator.SetBool("isattacking", true);
        }
    }

    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        // OnStateExit içindeki hatalı SetDestination çağrısını düzelttik
        if (agent != null && agent.isOnNavMesh)
        {
            agent.isStopped = true; // Durumdan çıkarken ajanı güvenli şekilde durdur
        }
    }
}