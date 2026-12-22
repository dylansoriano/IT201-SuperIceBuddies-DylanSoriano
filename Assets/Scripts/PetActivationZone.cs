using UnityEngine;
using TMPro;


public class PetActivationZone : MonoBehaviour
{
    [SerializeField] PetMovement pet;   //take pet reference from pet scirpt 
    [SerializeField] public string message = "Little Jimmy: Hi dad lets go on a walk pls\n Dad: ok";
    public TextMeshProUGUI dialogueText;
    
    public GameObject dialogueBox;

    [SerializeField] GameObject PetActivator;
   // [SerializeField] PlayerAbility playerAbility;


    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")){


            pet.Activate();
            dialogueText.text = message;
            dialogueBox.SetActive(true);
            dialogueText.gameObject.SetActive(true);
            PlayerAbility.sonBond += 1; // you've bonded with your son
            
        }
        
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")){

            dialogueBox.SetActive(false);
            dialogueText.gameObject.SetActive(false);

            PetActivator.SetActive(false);
        }
    }
}