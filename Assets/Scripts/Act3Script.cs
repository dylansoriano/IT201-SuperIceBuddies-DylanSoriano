using UnityEngine;

public class Act3Script : MonoBehaviour
{
    public GameObject pet;
    public GameObject lazyPet;
    public GameObject Act3Start;
    public GameObject goodDialogue;
    public GameObject badDialogue;
    public GameObject tower;

    public GameObject ending1;
    public GameObject ending2;

    bool swapped;        
    bool goodEnding;    
    bool endingShown;    

    void Start()
    {
        Act3Start.SetActive(true);
    }

    void Update()
    {
        
        if (!swapped)
        {
            if (Act3Start != null) return;

            swapped = true;
            pet.SetActive(false);
            lazyPet.SetActive(true);

            goodEnding = PlayerAbility.sonBond >= 4;

            if (goodEnding)
                goodDialogue.SetActive(true);
            else
                badDialogue.SetActive(true);

            return;
        }

        
        if (endingShown) return;

        GameObject chosenDialogue = goodEnding ? goodDialogue : badDialogue;
        if (chosenDialogue != null) return;   

        endingShown = true;

        if (goodEnding){
            ending1.SetActive(true);
            tower.SetActive(false);
        }
        else
            ending2.SetActive(true);
    }
}
