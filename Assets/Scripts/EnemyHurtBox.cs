
using UnityEngine;

public class EnemyHurtBox : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") || other.CompareTag("Pet"))
        {
            PlayerAbility.lives -= 1;
            Debug.Log("PLAYER DAMAGED");
        }
    }
}
