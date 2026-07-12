using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BearAttackingState : StateMachineBehaviour
{

    Transform player;
    UnityEngine.AI.NavMeshAgent agent;
    public float stopAttackingDistance=2.5f;


    public float attackRate=5f;
    private float attackTimer;
    public int damageToInflict=5;


     //OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {

        player=GameObject.FindGameObjectWithTag("Player").transform;
        agent=animator.GetComponent<UnityEngine.AI.NavMeshAgent>();
        
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        LookAtPlayer();

        if(attackTimer<=0)
        {
            Attack();
            attackTimer = 1f / attackRate;


        }
        else
        {
            attackTimer-=Time.deltaTime;
        }


        float distanceFromPlayer=Vector3.Distance(player.position, animator.transform.position);
        if(distanceFromPlayer> stopAttackingDistance)
        {
            animator.SetBool("isattacking", false);
        }
       
    }

    private void LookAtPlayer()
    {
        Vector3 direction= player.position-agent.transform.position;
        agent.transform.rotation=Quaternion.LookRotation(direction);

        var yRotation= agent.transform.eulerAngles.y;
        agent.transform.rotation=Quaternion.Euler(0,yRotation,0);
    }


    private void Attack()
    {

        agent.gameObject.GetComponent<Animal>().PlayAttackSound();


        PlayerState.Instance.TakeDamage(damageToInflict);
    }


    
}
