using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class LevelGoal : MonoBehaviour
{
    [SerializeField] private GameObject gateLid;

    [Header("Next Level")]
    public string nextSceneName = "Level2";

    [Header("Level Progression")]
    [SerializeField] private int currentLevelNumber = 1;

    [Header("Goal Platform")]
    public SpriteRenderer goalPlatformRenderer;

    [Header("Goal Lid")]
    public SpriteRenderer goalLidRenderer;

    [Header("Colours")]
    public Color lockedColour = Color.red;
    public Color unlockedColour = Color.green;
    
    [Header("Results Screen")]
    [SerializeField] private GameObject resultsPanel;

    private bool isUnlocked;
    private bool levelCompleted;

    private float levelStartTime;

    void Start()
    {
        gateLid.SetActive(true);
        
        resultsPanel.SetActive(false);

        isUnlocked = false;

        goalPlatformRenderer.color = lockedColour;
        goalLidRenderer.color = lockedColour;

        //start tracking completion time
        levelStartTime = Time.time;

        StartCoroutine(RecordLevelStartedWhenReady());
    }

    IEnumerator RecordLevelStartedWhenReady()
    {
        yield return new WaitUntil(() =>
            GameAnalyticsManager.Instance != null &&
            GameAnalyticsManager.Instance.IsReadyToRecord);

        GameAnalyticsManager.Instance.RecordLevelStarted(
            SceneManager.GetActiveScene().name
        );
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && isUnlocked && !levelCompleted)
        {
            levelCompleted = true;

            float completionTime = Time.time - levelStartTime;

            //record completion in Analytics
            GameAnalyticsManager.Instance?.RecordLevelCompleted(
                SceneManager.GetActiveScene().name,
                completionTime
            );

            //submit completion time to LootLocker
            LootLockerManager.Instance?.SubmitCompletionTime(completionTime);

            //unlock the next level
            LevelSelect.UnlockNextLevel(currentLevelNumber);

            Debug.Log("Level " + currentLevelNumber + " completed!");
            
            resultsPanel.SetActive(true);

            Time.timeScale = 0f;
        }
    }

    public void UnlockGoal()
    {
        if (isUnlocked)
        {
            return;
        }

        gateLid.SetActive(false);

        isUnlocked = true;

        goalPlatformRenderer.color = unlockedColour;
        goalLidRenderer.color = unlockedColour;
    }
    
    public void LoadNextLevel()
    {
        // Resume normal game time
        Time.timeScale = 1f;

        // Load the next level
        SceneManager.LoadScene(nextSceneName);
    }

    public void ReplayLevel()
    {
        // Resume normal game time
        Time.timeScale = 1f;

        // Restart the current level
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
