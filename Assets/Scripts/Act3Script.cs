using UnityEngine;

public class Act3Script : MonoBehaviour
{
    public GameObject pet;
    public GameObject lazyPet;
    public GameObject Act3Start;

    bool swap;  
    void Start()
    {
        Act3Start.SetActive(true);
    }

    void Update()
    {
        if (swap) return;
        if (Act3Start != null) return;

        swap = true;
        pet.SetActive(false);
        lazyPet.SetActive(true);
    }
}