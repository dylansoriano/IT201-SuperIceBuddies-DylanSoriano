using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

using StarterAssets;

public class ArrayDialogue : MonoBehaviour
{
    public TextMeshProUGUI dialogueText;
    public GameObject dialogueBox;
    public string[] lines;  
        
    [SerializeField] PlayerAbility playerAbility; //for son bond
    public ThirdPersonController player; 
    public bool playOnce = false;          
    public bool stopPlayer = false;   

    int index;
    bool showing;


    void Start()
    {
        //dialogueBox.SetActive(false);
    }

    
    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;  

        if (lines.Length == 0) return;       
       
        index = 0;
        showing = true;
        dialogueText.text = lines[index];
        dialogueBox.SetActive(true);
        dialogueText.gameObject.SetActive(true);
        
        if (stopPlayer)
            player.enabled = false;
    }

    void OnTriggerExit(Collider other)
    {

        if (other.CompareTag("Player")){
  
            Hide();
        }
        if (playOnce) Destroy(gameObject); 

         
    }

    void Update()
    {
        if (!showing) return;

        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            index++;

            if (index < lines.Length)
                dialogueText.text = lines[index];   //next line
            else{
                Hide();                             //no more lines
            }   
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            index++;
            PlayerAbility.sonBond += 1;

            if (index < lines.Length)
                dialogueText.text = lines[index];   //next line
            else{
                Hide();                             //no more lines
            }   
        }
    }

 
    void Hide()
    {
        showing = false;
        dialogueBox.SetActive(false);
        dialogueText.gameObject.SetActive(false);
        
        if (stopPlayer)
            player.enabled = true;
    }
}