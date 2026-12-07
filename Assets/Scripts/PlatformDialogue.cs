using UnityEngine;
using TMPro;

public class PlatformDialogue : MonoBehaviour
{
    public GameObject dialogueBox;
    public TMP_Text dialogueText;   // text is childof box
    public string message = "Little Jimmy: Dad I'm hungry we need to eat some fish";
    public float fontSize = 36f;

    void Start()
    {
        if (dialogueBox != null)
            dialogueBox.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        float size = fontSize;  

    if (message.Contains("what do you want"))
        size = 28f;


        dialogueText.text = message;
        dialogueText.fontSize = size;
        dialogueText.gameObject.SetActive(true);  
        dialogueBox.SetActive(true);
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        dialogueBox.SetActive(false);
    }
}