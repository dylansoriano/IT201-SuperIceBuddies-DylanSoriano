using UnityEngine;

public class Instantiator : MonoBehaviour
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
        if (Input.GetMouseButtonDown(0)){
            Vector3 screenPoint = Input.mousePosition;
            screenPoint.z = distance;
            Vector3 spawnPos = cam.ScreenToWorldPoint(screenPoint);
            Vector3 directionToCam = cam.transform.position - spawnPos;

            Quaternion rotation = Quaternion.LookRotation(directionToCam);
            Instantiate(prefab, spawnPos, rotation);
        }
        
    }
}