using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Audio;

public class MainMenuController : MonoBehaviour
{
    [Header("Panels")]
    public GameObject mainMenuPanel;
    public GameObject controlsPanel;

    [Header("Buttons")]
    public Button playButton;
    public Button controlsButton;
    public Button quitButton;
    public Button backButton;

    [Header("Scene")]
    public string firstGameSceneName = "Manor_Entrance";

    [Header("Audio")]
    public Slider masterVolumeSlider;
    public AudioMixer audioMixer;
    public string masterVolumeParameter = "MasterVolume";

    private const string VolumeSaveKey = "MasterVolume";

    private void Start()
    {
        ShowMainMenu();

        playButton.onClick.AddListener(PlayGame);
        controlsButton.onClick.AddListener(ShowControls);
        quitButton.onClick.AddListener(QuitGame);
        backButton.onClick.AddListener(ShowMainMenu);

        SetupVolume();
    }

    private void PlayGame()
    {
        Time.timeScale = 1f;

        if (GameState.I != null)
            GameState.I.ResetAllProgress();

        if (Inventory.Instance != null)
            Inventory.Instance.ResetInventory();

        SceneManager.LoadScene(firstGameSceneName);
    }

    private void ShowControls()
    {
        mainMenuPanel.SetActive(false);
        controlsPanel.SetActive(true);
    }

    private void ShowMainMenu()
    {
        mainMenuPanel.SetActive(true);
        controlsPanel.SetActive(false);
    }

    private void QuitGame()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    private void SetupVolume()
    {
        if (!masterVolumeSlider) return;

        float savedVolume = PlayerPrefs.GetFloat(VolumeSaveKey, 1f);
        masterVolumeSlider.value = savedVolume;
        SetMasterVolume(savedVolume);

        masterVolumeSlider.onValueChanged.AddListener(SetMasterVolume);
    }

    private void SetMasterVolume(float value)
    {
        PlayerPrefs.SetFloat(VolumeSaveKey, value);

        if (audioMixer)
        {
            float volumeDb = Mathf.Log10(Mathf.Max(value, 0.0001f)) * 20f;
            audioMixer.SetFloat(masterVolumeParameter, volumeDb);
        }
        else
        {
            AudioListener.volume = value;
        }
    }
}