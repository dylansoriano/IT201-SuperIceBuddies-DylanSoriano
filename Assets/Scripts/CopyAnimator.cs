using UnityEngine;

public class CopyAnimator : MonoBehaviour
{

    public Animator playerAnimator; 

    Animator myAnimator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        myAnimator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        myAnimator.SetBool("isWalking", playerAnimator.GetBool("isWalking"));
        myAnimator.SetBool("isDashing", playerAnimator.GetBool("isDashing"));
    }
}
