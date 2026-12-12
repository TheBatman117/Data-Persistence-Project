using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuUIHandler : MonoBehaviour
{
    public TMP_InputField playerNameInput;

    public void StartGame()
    {
        if (playerNameInput == null)
        {
            Debug.LogError("Assign PlayerNameInput in MenuUIHandler on the Canvas.");
            return;
        }

        if (PlayerDataManager.Instance == null)
        {
            Debug.LogError("Add a PlayerDataManager GameObject to the Menu scene.");
            return;
        }

        PlayerDataManager.Instance.SetPlayerName(playerNameInput.text);
        Debug.Log("Starting Breakout as " + PlayerDataManager.Instance.PlayerName);
        SceneManager.LoadScene("main");
    }
}
