using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections.Generic; 
using TMPro;


public class PlayerController : MonoBehaviour
{
    public float speed = 0;
    public float jumpForce = 7f;
    public float dashForce = 12f;
    public float dashCooldown = 1f;
    public TextMeshProUGUI countText;
    public TextMeshProUGUI livesText;
    public GameObject winTextObject;
    public GameObject Door;
    public GameObject exitPortal;
    public string nextSceneName = "TerrainScene";
    public AudioClip pickupSound;
private AudioSource audioSource;

    public float turnSpeed = 12f; 

    public int lives = 3;

    private Rigidbody rb;
    private int count; 
    private bool coffee = false;
    private float movementX;
    private float movementY;
    private bool isGrounded;
    private float nextDashTime = 0f;
    private Vector3 startPosition;
    private bool isGameOver = false; 

    private List<GameObject> openDialogues = new List<GameObject>();

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        count = 0;                   //change count here 
        startPosition = transform.position;

        foreach (GameObject obj in GameObject.FindGameObjectsWithTag("OpenDialogue"))
            {
                openDialogues.Add(obj);
                obj.SetActive(false);
            }

        if (exitPortal != null)
        {
            exitPortal.SetActive(false);
        }

        SetCountText();
        SetLivesText();
        winTextObject.SetActive(false);
    }

    void OnMove(InputValue movementValue)
    {
        if (isGameOver) return;

        Vector2 movementVector = movementValue.Get<Vector2>();
        movementX = movementVector.x;
        movementY = movementVector.y;
    }

    void OnJump()
    {
        if (isGameOver) return;

        if (isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }
    }

    void OnSprint(InputValue value)
    {
        if (isGameOver) return;
        if (!value.isPressed) return;

        if (Time.time >= nextDashTime)
        {
            Vector3 dashDirection = new Vector3(movementX, 0f, movementY);

            if (dashDirection.sqrMagnitude > 0.01f)
            {
                rb.AddForce(dashDirection.normalized * dashForce, ForceMode.Impulse);
                nextDashTime = Time.time + dashCooldown;
            }
        }
    }

    void LoseLife()
    {
        if (isGameOver) return;

        lives--;
        SetLivesText();

        if (lives <= 0)
        {
            GameOver();
        }
        else
        {
            Respawn();
        }
    }

    void GameOver()
    {
        isGameOver = true;
        movementX = 0f;
        movementY = 0f;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        winTextObject.SetActive(true);
        winTextObject.GetComponent<TextMeshProUGUI>().text = "Game Over";
    }

    void LeaveLevel()
    {
        if (isGameOver) return;

        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            isGameOver = true;
            movementX = 0f;
            movementY = 0f;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            winTextObject.SetActive(true);
            winTextObject.GetComponent<TextMeshProUGUI>().text = "You Win!";
        }
    }

    void Respawn()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        transform.position = startPosition;
        isGrounded = false;
    }

    void SetLivesText()
    {
        if (livesText != null)
        {
            livesText.text = "Lives: " + lives.ToString();
        }
    }

    void SetCountText()
    {
        countText.text = "Count: " + count.ToString();

        if (count >= 12 || coffee)
        {
               
            if (exitPortal != null)
            {
                exitPortal.SetActive(true);
                winTextObject.GetComponent<TextMeshProUGUI>().text = "Exit opened!";
                winTextObject.SetActive(true);
            }

           // GameObject enemy = GameObject.FindGameObjectWithTag("Enemy");
            //if (enemy != null)
           // {
            //    Destroy(enemy);
           // }
        }

        if (count >= 2)
        {
            Door.SetActive(false);
        }
    }

    void FixedUpdate()
    {
        if (isGameOver) return;

        Vector3 movement = new Vector3(movementX, 0.0f, movementY);
        rb.AddForce(movement * speed);
        if (movement.sqrMagnitude > 0.01f)
    {
        Quaternion targetRot = Quaternion.LookRotation(movement.normalized)
                               * Quaternion.Euler(0f, 0f, 0f);

        rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetRot, turnSpeed * Time.fixedDeltaTime));
    }
    }

    private void OnTriggerEnter(Collider other)
    {
       
        if (other.gameObject.CompareTag("PickUp"))
        {
            other.gameObject.SetActive(false);
            count = count + 1;
            SetCountText();
            if (audioSource != null && pickupSound != null)
                {
                    audioSource.PlayOneShot(pickupSound);
                }
        }

          if (other.gameObject.CompareTag("Coffee"))
            {
                other.gameObject.SetActive(false);
                coffee = true;
                exitPortal.SetActive(true);
                winTextObject.GetComponent<TextMeshProUGUI>().text = "Exit opened!";

                foreach (GameObject obj in GameObject.FindGameObjectsWithTag("LockedDialogue"))
                    obj.SetActive(false);

                foreach (GameObject obj in openDialogues)
                    obj.SetActive(true);

            }

        if (other.gameObject.CompareTag("KillFloor"))
        {
            LoseLife();
        }

        if (other.gameObject.CompareTag("Exit"))
        {
            LeaveLevel();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        foreach (ContactPoint contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                isGrounded = true;
                break;
            }
        }

        if (collision.gameObject.CompareTag("Enemy"))
        {
            LoseLife();
        }
        if (collision.gameObject.CompareTag("LockedDoor") && coffee)
        {
            Rigidbody doorRb = collision.rigidbody;

            if (doorRb != null && doorRb.isKinematic)
            {
                doorRb.isKinematic = false;   
                Vector3 pushDir = ((Vector3.right*20f) + Vector3.back).normalized;
                doorRb.AddForce(pushDir * 20f, ForceMode.Impulse);

                
            }
        }

         if (collision.gameObject.CompareTag("Exit"))
        {
            LeaveLevel();
        }
    }
}