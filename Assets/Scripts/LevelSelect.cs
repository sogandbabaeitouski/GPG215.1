using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelSelect : MonoBehaviour
{
    public Button[] buttons;


    private void Awake()
    {
        int unlockedLevels = PlayerPrefs.GetInt("Unlocked level", 1); //keeping l1 unlocked

        for (int i = 0; i < buttons.Length; i++)
        {
            buttons[i].interactable = false;
        }
        for (int i = 0;i < unlockedLevels; i++)
        {
            buttons[i].interactable = true;
        }
            
        
    }

    public void OpenScene(int levelIndex)
    {
        SceneManager.LoadScene(levelIndex);
    }
}
