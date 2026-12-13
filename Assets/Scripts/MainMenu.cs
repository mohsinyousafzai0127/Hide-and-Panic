using UnityEngine;
using UnityEngine.SceneManagement;

// Buttons for the main menu, including the How to Play panel.
public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject helpPanel;   // drag HelpPanel here

    void Start()
    {
        // The game scene locks the cursor; make sure it is free in the menu
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (helpPanel != null) helpPanel.SetActive(false);
    }

    public void PlayGame()   { SceneManager.LoadScene("Game"); }
    public void OpenHelp()   { helpPanel.SetActive(true); }
    public void CloseHelp()  { helpPanel.SetActive(false); }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Quit pressed (does nothing in the Editor)");
    }
}