using UnityEngine;
public class BlockPlacer : MonoBehaviour
{
    [SerializeField] private GameObject prefab;
    [SerializeField] private float distance = 5f;
    private Camera cam;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = Camera.main;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q)){

            Vector3 screenPoint = Input.mousePosition;
            screenPoint.z = distance;
            Vector3 spawnPos = cam.ScreenToWorldPoint(screenPoint);
            Quaternion blockface = Quaternion.LookRotation(cam.transform.position - spawnPos);
            Quaternion offset = Quaternion.Euler(35f, 55f, 35f);
            Instantiate(prefab, spawnPos, blockface * offset);
        }

        
    }
}