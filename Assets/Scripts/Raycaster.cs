using UnityEngine;

public class Raycaster : MonoBehaviour
{
    [SerializeField] private GameObject prefab;
    [SerializeField] private LayerMask groundMask;
    [SerializeField] private float maxDistance = 100f;
    private Camera cam;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = Camera.main;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E)) //E to cast
        {
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hit, maxDistance, groundMask))
            {
                Instantiate(prefab, hit.point, Quaternion.identity);
            }
        }
    }
}