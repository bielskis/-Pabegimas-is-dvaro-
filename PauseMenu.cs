using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class PauseMenu : MonoBehaviour
{
    [Header("UI")]
    public GameObject pausePanel;

    [Header("Scene")]
    public string mainMenuSceneName = "Main_Menu";

    private bool paused = false;

    private void Start()
    {
        if (pausePanel)
            pausePanel.SetActive(false);

        Time.timeScale = 1f;
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            TogglePause();
        }
    }

    public void TogglePause()
    {
        paused = !paused;

        if (pausePanel)
            pausePanel.SetActive(paused);

        Time.timeScale = paused ? 0f : 1f;
    }

    public void ResumeGame()
    {
        paused = false;

        if (pausePanel)
            pausePanel.SetActive(false);

        Time.timeScale = 1f;
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;

        if (GameState.I != null)
            GameState.I.ResetAllProgress();

        if (Inventory.Instance != null)
            Inventory.Instance.ResetInventory();

        SceneManager.LoadScene(mainMenuSceneName);
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}