using UnityEngine;
using UnityEngine.InputSystem;

// Put this on the pet.
// Click the left mouse button and the pet shoots a ray at whatever the camera is pointing at.
public class PetRay : MonoBehaviour
{
    public float range = 100f;
    public LayerMask whatToHit;   //untick player and pet 
    public GameObject dot;
    public GameObject coolFire;
    public GameObject bigFireBall;

    Camera cam;


    void Start()
    {
        cam = Camera.main;
    }

    void Update()
    {
        
            //true every frame = hold down 
        bool fHeld = Input.GetKey(KeyCode.F);
        dot.SetActive(fHeld);
        coolFire.SetActive(fHeld);
        //do nothing unless lmb is clicked or f key held, stops unwanted firing
        if (!fHeld || !Mouse.current.leftButton.wasPressedThisFrame) return;
        
        //ray from middle of screen
        Ray cameraRay = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        Vector3 lookingAt = cameraRay.GetPoint(range);  

        RaycastHit cameraHit;
        if (Physics.Raycast(cameraRay, out cameraHit, range, whatToHit, QueryTriggerInteraction.Ignore))
        {
            lookingAt = cameraHit.point;
        }

        //ray from pet to point in middle of screen
        Vector3 JimmyLaserEyes = transform.position + Vector3.up * 0.5f;
        Vector3 direction = lookingAt - JimmyLaserEyes;


        RaycastHit petHit;
        if (Physics.Raycast(JimmyLaserEyes, direction, out petHit, range, whatToHit, QueryTriggerInteraction.Ignore))
        {
            Debug.Log("Pet hit: " + petHit.collider.name);

            EnemyDie enemy = petHit.collider.GetComponentInParent<EnemyDie>();
            if (enemy != null)
                enemy.TakeHit();

        }
       Vector3 spawnPoint = petHit.point + petHit.normal * 0.5f;
        GameObject fireball = Instantiate(bigFireBall, spawnPoint, Quaternion.identity);
        Destroy(fireball, 3f);  


       
        Debug.DrawRay(JimmyLaserEyes, direction, Color.red, 5f);
    }
}