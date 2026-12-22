using UnityEngine;

using TMPro;
public class Act1End : MonoBehaviour
{
    public GameObject Act2Trigger;
     public TextMeshProUGUI dialogueText;
    public GameObject GetJimmy;
    public string message = "Text";
    public GameObject dialogueBox;
    public GameObject WhosThat;
    public Material newSkyBox;
    public GameObject spookyTower;
    public GameObject petActivator; // to activate jimmy 
    public Transform player;  
    public GameObject pet;
    public PetRay petRay;
    public GameObject Act3;
    public EnemyMovement[] enemies;
    //public float maxDistance = 10f;
    public EnemyMovement chillEnemy;
    bool startOnce;
    bool messageShown; 
    bool chillEnemySpawned;
    


   
    public float speed = 50f;    
    public float targetY = 150f;  

    public bool Act2 = false;

    void Start(){
        
        EnemyDie.enemiesKilled = 0;
        GetJimmy.SetActive(false); 
        petRay = pet.GetComponent<PetRay>();//turn on when act 2 start
        petRay.enabled = false;
        
    }


    void Update(){

        //float distance = Vector3.Distance(transform.position, player.position);
        //bool isAway = distance > maxDistance;
        if (Act2Trigger == null){
            Act2 = true;
        }

        if (!Act2) return;

        //once
        if (!startOnce)
        {
            startOnce = true;
            Debug.Log("Act 2 starting");
            GetJimmy.SetActive(true);
            RenderSettings.skybox = newSkyBox;
            DynamicGI.UpdateEnvironment();
            petRay.enabled = true;
            petActivator.SetActive(true);

        
        }

        //for every frame
        bool rising = spookyTower.transform.position.y < (targetY - 10);

            if (rising)
        {
            spookyTower.transform.Translate(Vector3.up * speed * Time.deltaTime, Space.World);

            //show when rise begings
            if (!messageShown)
            {
                messageShown = true;
                dialogueText.text = message;
                dialogueBox.SetActive(true);
                dialogueText.gameObject.SetActive(true);
            }
        }
        else if (messageShown)
        {
            //the tower has stopped so hide the message once
            messageShown = false;
            dialogueBox.SetActive(false);
            dialogueText.gameObject.SetActive(false);

            //spawn enemies 
            foreach (EnemyMovement enemy in enemies)
            {
                if (enemy != null)
                    enemy.gameObject.SetActive(true);
            }
                        
        }

        if (!chillEnemySpawned && EnemyDie.enemiesKilled >= 2)
        {
             chillEnemySpawned = true;
             chillEnemy.gameObject.SetActive(true);
             WhosThat.SetActive(true);
             
                Act3.SetActive(true);



            }
        

    }

}
