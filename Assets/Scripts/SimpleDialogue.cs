using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using StarterAssets;

public class SimpleDialogue : MonoBehaviour
{
    public TextMeshProUGUI dialogueText;
    public string message = "Text";
    public GameObject dialogueBox;
    public ThirdPersonController player;   

    public bool actionable = false;        
    public bool playOnce = false;          
    public bool stopPlayer = false; 

    
    bool showing;

    void Start()
    {
        dialogueBox.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;       
        Debug.Log(name + " entered, script on: " + gameObject.name);
        dialogueText.text = message;
        dialogueBox.SetActive(true);
        dialogueText.gameObject.SetActive(true);
        showing = true;

        if (stopPlayer)
            player.enabled = false;
    }

    public void ShowDialogue(string text)
    {
        dialogueText.text = text;
        dialogueBox.SetActive(true);
        dialogueText.gameObject.SetActive(true);
        showing = true;

        if (stopPlayer)
            player.enabled = false;
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        HideDialogue();
        if (playOnce) Destroy(gameObject); 
    }

    void Update()
    {
        if (!showing) return;

        bool canPressKey = actionable || stopPlayer;

        if (canPressKey && Input.GetKeyDown(KeyCode.Alpha1))
        {
            HideDialogue();
        }
    }

    void HideDialogue()
    {
        showing = false;
        dialogueBox.SetActive(false);
        dialogueText.gameObject.SetActive(false);

        if (stopPlayer)
            player.enabled = true;
    }
}