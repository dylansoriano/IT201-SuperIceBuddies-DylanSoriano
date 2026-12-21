using UnityEngine;
using UnityEngine.InputSystem;
public class BigPenguinMover : MonoBehaviour
{
    [SerializeField] private float speed = 3f;

    private bool moving;


 void Update()
    {
        // press 1 once: turn around and start moving
        if (!moving && Keyboard.current != null &&
            Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            transform.Rotate(0f, 180f, 0f);
            moving = true;
        }

        // runs every frame once moving is true
        if (moving)
        {
            transform.Translate(Vector3.forward * speed * Time.deltaTime);
        }
    }

 void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("endBigPenguin"))
            Destroy(gameObject);
    }
}