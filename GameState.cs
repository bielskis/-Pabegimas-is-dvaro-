using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// šis kodas buvo dalinai sugeneruotas naudojant ChatGPT 2026-05-23
// Užklausa: I need a basic progress manager for my game. The game has
//a lot of rooms, pickupable items, locked doors and puzzles, so I need one 
//script that can save simple progress between scene loads. It should not get 
//destroyed when loading another scene. I mainly need it to remember which pickups 
//were already collected and which event flags are already completed, we can use
//PlayerPrefs for now. Also add simple New Game and Continue functions and a way to 
//reset all progress because during testing I need to restart from the beginning a lot.
//Rezultatas labai daug koreguotas ir iteratyviai isplestas žaidimo kurimo metu, pateikta uzklausa yra viena is pirmuju versiju kurias sugebejau rasti
public class GameState : MonoBehaviour
{
    public static GameState I { get; private set; }

    [Header("Startup")]
    [SerializeField] private bool alwaysStartFreshOnAppLaunch = true;

    [Header("Dev")]
    [Tooltip("If true and running in the Unity Editor, we wipe progress on startup (New Game on Play).")]
    [SerializeField] private bool startAsNewGameInEditor = false;

    [Header("Startup")]
    [Tooltip("Fallback scene to load when starting a New Game or when no last scene is found.")]
    [SerializeField] private string defaultStartScene = "Manor_Entrance";

    // ---- Persisted data ----
    private readonly HashSet<string> collectedPickupIds = new HashSet<string>();
    private readonly HashSet<string> flags = new HashSet<string>();
    private string lastSceneName = "";

    // ---- PlayerPrefs keys  ----
    private const string PP_Pickups   = "GS_CollectedPickups_v2";
    private const string PP_Flags     = "GS_Flags_v2";
    private const string PP_LastScene = "GS_LastScene_v2";

    private void Awake()
    {
        if (I != null && I != this) { Destroy(gameObject); return; }
        I = this;
        DontDestroyOnLoad(gameObject);

        if (alwaysStartFreshOnAppLaunch)
        {
            ResetAllProgress();
        }
        else
        {
            LoadAll();
        }

    #if UNITY_EDITOR
        if (startAsNewGameInEditor)
        {
            ResetAllProgress();
        }
    #endif

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        if (I == this)
            SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        lastSceneName = scene.name;
        SaveLastScene();
    }

    // ---------------- Pickups ----------------
    public bool IsCollected(string id) =>
        !string.IsNullOrEmpty(id) && collectedPickupIds.Contains(id);

    public void MarkCollected(string id)
    {
        if (string.IsNullOrEmpty(id)) return;
        if (collectedPickupIds.Add(id)) SavePickups();
    }

    // ---------------- Flags ----------------
    public bool HasFlag(string flag) =>
        !string.IsNullOrEmpty(flag) && flags.Contains(flag);

    public void SetFlag(string flag)
    {
        if (string.IsNullOrEmpty(flag)) return;
        if (flags.Add(flag)) SaveFlags();
    }

    // ---------------- Public control ----------------
    public void NewGame()
    {
        ResetAllProgress();           // viską išvalom
        LoadSceneSafe(defaultStartScene);
    }

    public void ContinueGame()
    {
        var target = string.IsNullOrEmpty(lastSceneName) ? defaultStartScene : lastSceneName;
        LoadSceneSafe(target);
    }

    public void ResetAllProgress()
    {
        // Clear prefs
        PlayerPrefs.DeleteKey(PP_Pickups);
        PlayerPrefs.DeleteKey(PP_Flags);
        PlayerPrefs.DeleteKey(PP_LastScene);
        PlayerPrefs.Save();

        // Clear in-memory
        collectedPickupIds.Clear();
        flags.Clear();
        lastSceneName = "";
    }

    // ---------------- Save / Load ----------------
    private void SavePickups()
    {
        PlayerPrefs.SetString(PP_Pickups, string.Join("|", collectedPickupIds));
        PlayerPrefs.Save();
    }

    private void LoadPickups()
    {
        collectedPickupIds.Clear();
        var data = PlayerPrefs.GetString(PP_Pickups, "");
        if (string.IsNullOrEmpty(data)) return;
        foreach (var id in data.Split('|'))
            if (!string.IsNullOrEmpty(id))
                collectedPickupIds.Add(id);
    }

    private void SaveFlags()
    {
        PlayerPrefs.SetString(PP_Flags, string.Join("|", flags));
        PlayerPrefs.Save();
    }

    private void LoadFlags()
    {
        flags.Clear();
        var data = PlayerPrefs.GetString(PP_Flags, "");
        if (string.IsNullOrEmpty(data)) return;
        foreach (var f in data.Split('|'))
            if (!string.IsNullOrEmpty(f))
                flags.Add(f);
    }

    private void SaveLastScene()
    {
        PlayerPrefs.SetString(PP_LastScene, lastSceneName ?? "");
        PlayerPrefs.Save();
    }

    private void LoadLastScene()
    {
        lastSceneName = PlayerPrefs.GetString(PP_LastScene, "");
    }

    private void LoadAll()
    {
        LoadPickups();
        LoadFlags();
        LoadLastScene();
    }

    private static void LoadSceneSafe(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName))
        {
            Debug.LogError("[GameState] No scene specified to load.");
            return;
        }
        SceneManager.LoadScene(sceneName);
    }
}
