using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public GameObject modePanel;

    void Start()
    {
        // Play menu music when entering menu scene
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayMenuMusic();
        }
    }

    public void ShowModePanel()
    {
        modePanel.SetActive(true);
    }

    public void HideModePanel()
    {
        modePanel.SetActive(false);
    }

    public void LoadEasyGame()
    {
        SceneManager.LoadScene("easy");
    }

    public void LoadMediumGame()
    {
        SceneManager.LoadScene("medium");
    }

    public void LoadHardGame()
    {
        SceneManager.LoadScene("game");
    }

    public void ExitGame()
    {
        Debug.Log("Exit game button clicked.");
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}