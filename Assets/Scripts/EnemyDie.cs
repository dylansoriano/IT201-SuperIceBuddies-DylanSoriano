using UnityEngine;
using UnityEngine.AI;

public class EnemyDie : MonoBehaviour
{
    public GameObject hitbox;          
    public float destroyAfter = 5f; 
    public int hitsToDie = 3;
    int hits;   
    public static int enemiesKilled;  

    bool dead;

    public void TakeHit(){

        hits++;

        if (hits >= hitsToDie){
            Die();
        }
    }

    public void Die()
    {
        enemiesKilled++;
        Debug.Log("Kills " + enemiesKilled);
        if (dead) return;            //only fall through ground once
        dead = true;

       //stop walking
        GetComponent<EnemyMovement>().enabled = false;
        GetComponent<NavMeshAgent>().enabled = false;

        if (hitbox != null)
            hitbox.SetActive(false);

        //to help fall down
        foreach (Collider c in GetComponentsInChildren<Collider>())
            c.enabled = false;

        Rigidbody rb = gameObject.AddComponent<Rigidbody>();
        rb.useGravity = true;

        Destroy(gameObject, destroyAfter);
    }
}
