using UnityEngine;
using TMPro;

public class SimpleDialogue : MonoBehaviour
{
    public TextMeshProUGUI dialogueText;
    public string message = "Text";
    [SerializeField] GameObject dialogueObject;


    void Start()
    {
        dialogueText.gameObject.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            dialogueText.text = message;
            dialogueText.gameObject.SetActive(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")){

            dialogueText.gameObject.SetActive(false);
            dialogueObject.SetActive(false);

        }
    }


    
}
