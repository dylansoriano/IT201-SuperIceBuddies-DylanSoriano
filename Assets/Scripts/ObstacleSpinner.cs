using UnityEngine;

public class ObstacleSpinner : MonoBehaviour
{
    
    void Start()
    {
        
    }

    void Update()
    {
        transform.Rotate(new Vector3(0, -45, 0) * Time.deltaTime); 
    }

}
