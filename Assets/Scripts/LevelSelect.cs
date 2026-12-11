
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelSelect : MonoBehaviour
{
    public Button[] buttons;

    private const string UnlockKey = "Unlocked level";

    private void Awake()
    {
        int unlockedLevels = PlayerPrefs.GetInt(UnlockKey, 1);

        for (int i = 0; i < buttons.Length; i++)
        {
            buttons[i].interactable = i < unlockedLevels;
        }
    }

    public static void UnlockNextLevel(int completedLevel)
    {
        int unlockedLevels = PlayerPrefs.GetInt(UnlockKey, 1);
        int nextLevel = completedLevel + 1;

        if (nextLevel > unlockedLevels)
        {
            PlayerPrefs.SetInt(UnlockKey, nextLevel);
            PlayerPrefs.Save();

            Debug.Log("Level " + nextLevel + " unlocked!");
        }
    }

    public void OpenScene(int levelIndex)
    {
        SceneManager.LoadScene(levelIndex);
    }
}
