using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
// šis kodas buvo dalinai sugeneruotas naudojant ChatGPT 2026-11-06
// Užklausa: Create me a script for changing scenes. The player should be
//able to let's say click on a door and be taken to a different scene. Some scene
//exits should be locked and play a sound fx when interacting with it.
//Rezultatas koreguotas ir pritaikytas prie žaidimo darbo eigos metu

public class SceneExit : Interactable
{
    [Header("Destination")]
    public string sceneName = "Hallway_Right";
    public string targetSpawnId = "from_entrance";

    [Header("Lock (optional)")]
    [Tooltip("Unique ID for this exit, used to remember if it was unlocked already.")]
    public string exitId = "hallway_right_exit";

    [Tooltip("If true, this exit requires a key before it can be used.")]
    public bool locked = false;

    [Tooltip("Key required to unlock this exit.")]
    public string keyId = "manor_master_key";

    [Header("FX")]
    public float fadeTime = 0.25f;
    public AudioClip sfxExit;
    public AudioClip sfxLocked;
    public AudioClip sfxUnlock;
    [Range(0,1)] public float sfxVolume = 0.9f;

    private void Start()
    {
        if (locked && Inventory.Instance != null && Inventory.Instance.IsDoorUnlocked(exitId))
        {
            locked = false;
        }
    }

    public override void Interact()
    {
        StartCoroutine(CoLoad());
    }

    private IEnumerator CoLoad()
    {
        // LOCK CHECK
        if (locked)
        {
            bool hasKey = Inventory.Instance != null && Inventory.Instance.HasKey(keyId);

            if (hasKey)
            {
                locked = false;

                if (Inventory.Instance != null)
                    Inventory.Instance.MarkDoorUnlocked(exitId);

                if (sfxUnlock)
                    AudioSource.PlayClipAtPoint(sfxUnlock, transform.position, sfxVolume);
            }
            else
            {
                if (sfxLocked)
                    AudioSource.PlayClipAtPoint(sfxLocked, transform.position, sfxVolume);

                yield break;
            }
        }

        // išjungti žaidėjo input kol vyksta trantition
        var player = GameObject.FindGameObjectWithTag("Player");
        var input = player ? player.GetComponent<PlayerInput>() : null;
        if (input) input.enabled = false;

        if (sfxExit)
            AudioSource.PlayClipAtPoint(sfxExit, player ? player.transform.position : Vector3.zero, sfxVolume);

        // Fade out
        if (ScreenFade.Instance)
            yield return ScreenFade.Instance.FadeOut(fadeTime);

        SceneSpawn.NextSpawnId = targetSpawnId;

        // Load scene
        SceneManager.LoadScene(sceneName);

    }
}