using UnityEngine;

public class TrashArea : MonoBehaviour
{
    //public static bool carryingTrash = false; // Static variable to track if the player is carrying trash
    [SerializeField] private GameObject trashPrefab;   
    [SerializeField] private string messageText = "Text";
    SimpleDialogue dialogue;

    void Start()
    {
        //carryingTrash = false;
         dialogue = GetComponent<SimpleDialogue>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {

            GameObject placed = Instantiate(trashPrefab, transform.position, Quaternion.identity);
            Destroy(placed.GetComponent<TrashScript>());
            dialogue.ShowDialogue(messageText);
        }
    }
}