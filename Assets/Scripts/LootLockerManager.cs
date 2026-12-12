using System;
using System.Collections;
using UnityEngine;
using LootLocker.Requests;

public class LootLockerManager : MonoBehaviour
{
    public static LootLockerManager Instance { get; private set; }

    [Header("Leaderboard")]
    [SerializeField] private string leaderboardKey = "supaboru_fastest_time";

    private bool isLoggedIn;
    private bool isSubmittingScore;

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

        isSubmittingScore = true;

        LootLockerSDKManager.SubmitScore("", score, leaderboardKey, response =>
        {
            isSubmittingScore = false;

            if (!response.success)
            {
                Debug.LogError("Leaderboard score submission failed.");
                Debug.LogError(response.errorData.ToString());
                return;
            }

            Debug.Log("Leaderboard score submitted successfully!");
        });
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
            Debug.LogWarning("Username must be 3-8 characters.");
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

    
    public void GetTopScores(int count, Action<string> onComplete)
    {
        StartCoroutine(GetTopScoresWhenReady(count, onComplete));
    }

    IEnumerator GetTopScoresWhenReady(int count, Action<string> onComplete)
    {
        // Wait for login and any current score submission to finish.
        float waitTime = 20f;

        while ((!isLoggedIn || isSubmittingScore) && waitTime > 0f)
        {
            waitTime -= Time.unscaledDeltaTime;
            yield return null;
        }

        if (!isLoggedIn)
        {
            onComplete?.Invoke("Leaderboard unavailable.");
            yield break;
        }

        if (isSubmittingScore)
        {
            onComplete?.Invoke("Score submission is still processing.");
            yield break;
        }

            // Retrieve the requested number of leaderboard entries.
            LootLockerSDKManager.GetScoreList(leaderboardKey, count, 0, response =>
            {
                if (!response.success)
                {
                    Debug.LogError("Failed to retrieve leaderboard.");
                    Debug.LogError(response.errorData.ToString());

                    onComplete?.Invoke("Could not load leaderboard.");
                    return;
                }

                if (response.items == null || response.items.Length == 0)
                {
                    onComplete?.Invoke("No leaderboard scores yet.");
                    return;
                }

                string leaderboardText = "TOP PLAYERS\n\n";

                foreach (var entry in response.items)
                {
                    string playerName = "Unnamed Player";

                    if (entry.player != null &&
                        !string.IsNullOrWhiteSpace(entry.player.name))
                    {
                        playerName = entry.player.name;
                    }

                    // Convert milliseconds back into seconds.
                    float completionTime = entry.score / 1000f;

                    leaderboardText += $"{entry.rank}. {playerName} - {completionTime:F2}s\n";
                }

                Debug.Log("Leaderboard successfully retrieved!");

                onComplete?.Invoke(leaderboardText);
            }
        );
    }
}
