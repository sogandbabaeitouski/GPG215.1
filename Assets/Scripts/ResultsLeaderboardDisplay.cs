using UnityEngine;
using TMPro;
using System.Collections;

public class ResultsLeaderboardDisplay : MonoBehaviour
{
    [Header("Leaderboard Display")]
    [SerializeField] private TMP_Text leaderboardText;

    [SerializeField] private int entriesToDisplay = 5;

    void OnEnable()
    {
        StartCoroutine(LoadLeaderboard());
    }

    IEnumerator LoadLeaderboard()
    {
        // Display a loading message.
        leaderboardText.text = "Loading leaderboard...";

        // Wait for the LootLocker manager if necessary.
        float waitTime = 10f;

        while (LootLockerManager.Instance == null && waitTime > 0f)
        {
            waitTime -= Time.unscaledDeltaTime;
            yield return null;
        }

        if (LootLockerManager.Instance == null)
        {
            leaderboardText.text = "Leaderboard unavailable.";
            yield break;
        }

        // Request the leaderboard entries.
        LootLockerManager.Instance.GetTopScores(entriesToDisplay, result =>
            {
                leaderboardText.text = result;
            }
        );
    }
}