using UnityEngine;
using UnityEngine.SceneManagement;

public class GoalButton : MonoBehaviour
{
    [Header("Goal")]
    public LevelGoal levelGoal;

    [Header("Colours")]
    public Color inactiveColour = Color.red;
    public Color activatedColour = Color.green;

    [Header("Lid")] 
    public GameObject Lid;

    private SpriteRenderer spriteRenderer;

    private bool isActivated;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        // Button starts inactive and red
        isActivated = false;
        spriteRenderer.color = inactiveColour;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !isActivated)
        {
            ActivateButton();
        }
    }

    void ActivateButton()
    {
        isActivated = true;

        // Change button colour to green
        spriteRenderer.color = activatedColour;

        // Unlock the goal
        levelGoal.UnlockGoal();
        
        //Disable Lid game object
        Lid.SetActive(false);
        
        // Record goal button activation in Unity Analytics
        GameAnalyticsManager.Instance?.RecordGoalButtonActivated(SceneManager.GetActiveScene().name);
    }
}