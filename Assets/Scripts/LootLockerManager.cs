using UnityEngine;
using LootLocker.Requests;

public class LootLockerManager : MonoBehaviour
{
    public static LootLockerManager Instance { get; private set; }

    [Header("Leaderboard")]
    [SerializeField] private string leaderboardKey = "supaboru_fastest_time";

    private bool isLoggedIn;

    void Awake()
    {
        // Prevent multiple LootLocker managers.
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // Keep the manager when changing scenes.
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        StartGuestLogin();
    }

    void StartGuestLogin()
    {
        LootLockerSDKManager.StartGuestSession(response =>
        {
            if (!response.success)
            {
                isLoggedIn = false;
                Debug.LogError("LootLocker login failed.");
                Debug.LogError(response.errorData.ToString());
                return;
            }

            isLoggedIn = true;
            Debug.Log("LootLocker login successful!");
        });
    }

    public void SubmitCompletionTime(float elapsedTime)
    {
        if (!isLoggedIn)
        {
            Debug.LogWarning("Cannot submit score: LootLocker session is not ready.");
            return;
        }

        if (elapsedTime <= 0f)
        {
            Debug.LogWarning("Cannot submit an invalid completion time.");
            return;
        }

        // Convert seconds into milliseconds.
        int score = Mathf.RoundToInt(elapsedTime * 1000f);

        LootLockerSDKManager.SubmitScore("", score, leaderboardKey, response =>
            {
                if (!response.success)
                {
                    Debug.LogError("Leaderboard score submission failed.");
                    Debug.LogError(response.errorData.ToString());
                    return;
                }

                Debug.Log("Leaderboard score submitted successfully!");
            }
        );
    }

///---------------------------------------------------------------------------------players' name input 
    public void SetPlayerName(string playerName)
    {
        if (!isLoggedIn)
        {
            Debug.LogWarning("LootLocker is not logged in yet.");
            return;
        }

        playerName = playerName.Trim();

        if (playerName.Length < 3 || playerName.Length > 8)
        {
            Debug.LogWarning("Username must be 3–8 characters.");
            return;
        }

        LootLockerSDKManager.SetPlayerName(playerName, response =>
        {
            if (response.success)
            {
                Debug.Log("Username saved: " + playerName);
            }
            else
            {
                Debug.LogError("Failed to save username.");
            }
        });
    }

}
