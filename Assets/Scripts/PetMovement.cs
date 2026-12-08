using UnityEngine;
using UnityEngine.AI;

public class PetMovement : MonoBehaviour
{
    public Transform player;
    public float followDistance = 2f;

    private Animator animator;
    private NavMeshAgent navMeshAgent;

    void Start()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        navMeshAgent.speed = 0f;
    }

    void Update()
    {
        if (player == null) return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance > followDistance)
        {
            animator.SetBool("isWalking", true);
            navMeshAgent.SetDestination(player.position);
        }
        else
        {
            animator.SetBool("isWalking", false);
            navMeshAgent.ResetPath(); 
        }
    }

    public void Activate(){
        navMeshAgent.speed = 12f;
    }
}

