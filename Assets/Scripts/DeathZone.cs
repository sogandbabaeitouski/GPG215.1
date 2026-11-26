using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class DeathZone : MonoBehaviour
{
    [Header("Death Settings")]
    public float restartDelay = 1f;

    private bool isDead;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !isDead)
        {
            StartCoroutine(RestartLevel());
        }
    }

    IEnumerator RestartLevel()
    {
        // Prevent the death zone from activating multiple times
        isDead = true;
        
        // Record the player's death in Unity Analytics
        GameAnalyticsManager.Instance?.RecordPlayerDied(SceneManager.GetActiveScene().name);

        // Freeze the game
        Time.timeScale = 0f;

        // Wait before restarting
        yield return new WaitForSecondsRealtime(restartDelay);

        // Resume normal game time
        Time.timeScale = 1f;

        // Restart the current scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}