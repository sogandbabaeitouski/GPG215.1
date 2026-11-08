using UnityEngine;
using UnityEngine.SceneManagement;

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

    void Start()
    {
        gateLid.SetActive(true);

        // Goal starts locked and red
        isUnlocked = false;

        goalPlatformRenderer.color = lockedColour;
        goalLidRenderer.color = lockedColour;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Only complete the level when the goal is unlocked
        if (other.CompareTag("Player") && isUnlocked && !levelCompleted)
        {
            levelCompleted = true;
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