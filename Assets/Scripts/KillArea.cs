
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class KillArea : MonoBehaviour
{
    public int damage = 1;
    int lives = PlayerAbility.lives;

    [SerializeField] private GameObject gameOverScreen;
    public TMP_Text gameOverText;
    [SerializeField] private TextMeshProUGUI livesText;

    private bool playerKilled;

    void Start()
    {
        gameOverScreen.SetActive(false);
        UpdateLivesText();
        Time.timeScale = 1f;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player") || playerKilled)
            return;

        playerKilled = true;

        lives -= damage;

        UpdateLivesText();

        if (lives <= 0)
        {
            GameOver();
        }
    }

    void UpdateLivesText()
    {
        if (livesText != null)
            livesText.text = "Lives: " + lives;
    }

    void GameOver()
    {
        gameOverScreen.SetActive(true);
        Time.timeScale = 0f;
    }
}
