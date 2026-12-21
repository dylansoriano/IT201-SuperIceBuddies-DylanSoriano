using UnityEngine;

public class TurnOffFire : MonoBehaviour
{
    //specific to act1
    public GameObject jimmyFire;
    public GameObject krillDialogue;
    public bool fireOn;

    void Start()
    {
 
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;  
        if (fireOn)
        {
            jimmyFire.SetActive(false);
            fireOn = false;
            krillDialogue.SetActive(true);
        }

    }

   
}
