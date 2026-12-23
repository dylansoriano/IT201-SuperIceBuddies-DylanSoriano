

using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using StarterAssets;


[RequireComponent(typeof(CharacterController))]
public class PlayerAbility : MonoBehaviour
{
    public float DashSpeed = 14f;
    public float DashDrag = 6f;
    public float DashCooldown = 0.25f;
    public float BrakeDeceleration = 40f;
    public static int sonBond = 0; //bond with your son
                            // increases if you're a good father
        //set to static???
    public static int lives = 3;

    private CharacterController controller;
    private StarterAssetsInputs input;
    private Vector3 dashVelocity;
    private float nextToggleTime;
    private bool dashing;
    private Animator animator;
    [SerializeField] TextMeshProUGUI sonBondText; // UI text to display the bond with your son
    
    public GameObject box;
    [SerializeField] TextMeshProUGUI deathText; // UI text to display the bond with your son
    


    //change height in dash mode
    public float DashJumpHeight = 2.5f;
    private ThirdPersonController thirdPerson;
    private float normalJumpHeight;
    //change gravity to make it funner
    public float DashGravity = -8f;
    private float normalGravity;


    // half gravity after touching the block trigger, until dashing stops
    //when the player triggers the triggerblock block, gravity is halved
    public float BlockGravityMultiplier = 0.5f;
    private bool blockGravityActive;




    //for debugging
    private bool wasDashing;
    private bool wasBraking;


    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        input = GetComponent<StarterAssetsInputs>();
        animator = GetComponentInChildren<Animator>();
        thirdPerson = GetComponent<ThirdPersonController>();
        normalJumpHeight = thirdPerson.JumpHeight;
        normalGravity = thirdPerson.Gravity;
        sonBond = 0;
        lives = 3;
        Time.timeScale = 1f;
    }


    private void OnDash(InputValue value)
    {
        if (!value.isPressed) return;                
        if (Time.time < nextToggleTime) return;      


        dashing = !dashing;                          
        nextToggleTime = Time.time + DashCooldown;
    }


    private void Update()
    {
        if (lives <= 0)
        {
            Time.timeScale = 0f;   // freezes the game: movement, animations, enemies
            box.SetActive(true);
            deathText.gameObject.SetActive(true);

            return;                // skip the rest of Update
        }

        sonBondText.text = "Lives: " + lives; 


        bool braking = Keyboard.current != null && Keyboard.current.leftCtrlKey.isPressed;
        bool hasInput = input.move.sqrMagnitude > 0.1f;


        // braking or letting go of the movement keys ends dash mode
        if (braking || !hasInput) dashing = false;
        // change jump height based on dash state
        thirdPerson.JumpHeight = dashing ? DashJumpHeight : normalJumpHeight;
        //same for gravity
        float baseGravity = dashing ? DashGravity : normalGravity;
        thirdPerson.Gravity = blockGravityActive ? baseGravity * BlockGravityMultiplier : baseGravity;
        // effect only lasts while dashing
        if (!dashing) blockGravityActive = false;
        if (dashing != wasDashing)
            {//track if dash or brake or  not
                Debug.Log(dashing ? "DASH MODE  STARTED" : "Dash ENDED");
                wasDashing = dashing;
            }


            if (braking != wasBraking)
            {
                Debug.Log(braking ? "Brake STARTED" : "Brake ENDED");
                wasBraking = braking;
            }
            // animation
            if (animator != null)
            {
                Vector3 horizontalVelocity = new Vector3(controller.velocity.x, 0f, controller.velocity.z);
                animator.SetBool("isWalking", horizontalVelocity.magnitude > 0.1f);
                animator.SetBool("isDashing", dashing);
            }
        if (braking)
        {
            //stop quickly
            dashVelocity = Vector3.MoveTowards(dashVelocity, Vector3.zero, BrakeDeceleration * Time.deltaTime);
        }
        else if (dashing)
        {
            //push in the direction being held
            dashVelocity = GetInputDirection() * DashSpeed;
        }
        else
        {
            //after dashing ends, glide to a stop
            dashVelocity = Vector3.MoveTowards(dashVelocity, Vector3.zero, DashDrag * Time.deltaTime);
        }


        if (dashVelocity.sqrMagnitude < 0.001f)
        {
            dashVelocity = Vector3.zero;
            return;
        }


        controller.Move(dashVelocity * Time.deltaTime);
    }


    // movement input, rotated to match the camera
    private Vector3 GetInputDirection()
    {
        Vector3 direction = new Vector3(input.move.x, 0f, input.move.y);
        float cameraYaw = Camera.main != null ? Camera.main.transform.eulerAngles.y : 0f;
        return Quaternion.Euler(0f, cameraYaw, 0f) * direction.normalized;
    }


    private void OnTriggerEnter(Collider other)
{
    if (other.CompareTag("PlacedBlock"))
        blockGravityActive = true;
}
}

