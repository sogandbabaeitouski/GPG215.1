
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UsernameUI : MonoBehaviour
{                                                                      //confirming input and sendoing the player to level1
    [SerializeField] private TMP_InputField usernameInput;
    

    public void ConfirmUsername()
    {
        LootLockerManager.Instance.SetPlayerName(usernameInput.text);
        SceneManager.LoadScene("Map");
    }
}
