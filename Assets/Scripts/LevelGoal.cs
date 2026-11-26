using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class LevelGoal : MonoBehaviour
{
    [SerializeField] private GameObject gateLid;

    [Header("Next Level")]
    public string nextSceneName = "Level2";

    [Header("Goal Platform")]
    public SpriteRenderer goalPlatformRenderer;

    [Header("Goal Lid")] 
    public SpriteRenderer goalLidRenderer;

    [Header("Colours")]
    public Color lockedColour = Color.red;
    public Color unlockedColour = Color.green;

    private bool isUnlocked;
    private bool levelCompleted;
    
    private float levelStartTime;

    void Start()
    {
        gateLid.SetActive(true);

        // Goal starts locked and red
        isUnlocked = false;

        goalPlatformRenderer.color = lockedColour;
        goalLidRenderer.color = lockedColour;
                
        // Start tracking the level completion time
        levelStartTime = Time.time;
        
        // Record when this level starts
        StartCoroutine(RecordLevelStartedWhenReady());
    }
    
    IEnumerator RecordLevelStartedWhenReady()
    {
        // Wait until Unity Analytics is initialized and consent is granted
        yield return new WaitUntil(() => GameAnalyticsManager.Instance != null && GameAnalyticsManager.Instance.IsReadyToRecord);

        GameAnalyticsManager.Instance.RecordLevelStarted(SceneManager.GetActiveScene().name);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Only complete the level when the goal is unlocked
        if (other.CompareTag("Player") && isUnlocked && !levelCompleted)
        {
            levelCompleted = true;
            
            // Calculate how long the player took to complete the level
            float completionTime = Time.time - levelStartTime;

            // Record level completion in Unity Analytics
            GameAnalyticsManager.Instance?.RecordLevelCompleted(SceneManager.GetActiveScene().name, completionTime);
            
            // Submit completion time to LootLocker leaderboard
            LootLockerManager.Instance?.SubmitCompletionTime(completionTime);
            
            SceneManager.LoadScene(nextSceneName);
        }
    }

    public void UnlockGoal()
    {
        if (isUnlocked)
        {
            return;
        }

        gateLid.SetActive(false);

        // Unlock the goal
        isUnlocked = true;

        // Turn the goal platform green
        goalPlatformRenderer.color = unlockedColour;
        
        goalLidRenderer.color = unlockedColour;
    }
}