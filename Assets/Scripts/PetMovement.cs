using UnityEngine;
using UnityEngine.AI;

public class PetMovement : MonoBehaviour
{
    public Transform player;
    public float followDistance = 2f;

    private Animator animator;
    private NavMeshAgent navMeshAgent;

    public Camera cam; 

    void Start()
    {
        cam = Camera.main;
        navMeshAgent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        navMeshAgent.speed = 0f;
    }

    void Update()
    {
        if (player == null) return;

         if (Input.GetKey(KeyCode.F))
        {
            navMeshAgent.ResetPath(); 

            // only use the camera's left/right turn (Y), so the pet stays level
            Quaternion lookRotation = Quaternion.Euler(0f, cam.transform.eulerAngles.y, 0f);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, 10f * Time.deltaTime);
            return;   // skip the following code while aiming
        }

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

