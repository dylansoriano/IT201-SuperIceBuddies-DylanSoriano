
using UnityEngine;

public class HardCodedAnimator : MonoBehaviour
{
    public Animator animator;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            animator.SetBool("isDashing", true);
        }
        else{
            animator.SetBool("isDashing", false);
        }
    }
}
