using UnityEngine;
using TMPro;


public class PetActivationZone : MonoBehaviour
{
    [SerializeField] PetMovement pet;   //take pet reference from pet scirpt 
    [SerializeField] public string message = "Little Jimmy: Hi dad lets go on a walk pls\n Dad: ok";
    public TextMeshProUGUI messageText;

    [SerializeField] GameObject PetActivator;
    [SerializeField] PlayerAbility playerAbility;


    void Start()
    {
        messageText.gameObject.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")){


            pet.Activate();
            messageText.text = message;
            messageText.gameObject.SetActive(true);
            playerAbility.sonBond += 1; // you've bonded with your son
            
        }
        
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")){

            messageText.gameObject.SetActive(false);

            PetActivator.SetActive(false);
        }
    }
}