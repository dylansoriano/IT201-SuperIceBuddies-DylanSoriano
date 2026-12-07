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

            Vector3 screenPoint = new Vector3(Screen.width / 2f, Screen.height / 2f, distance);
            Vector3 spawnPos = cam.ScreenToWorldPoint(screenPoint);
            Instantiate(prefab, spawnPos, Quaternion.Euler(45f, 45f, 45f));
        }
        
    }
}