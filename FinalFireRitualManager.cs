using UnityEngine;

// šis kodas buvo dalinai sugeneruotas naudojant ChatGPT 2026-05-07
// Užklausa: Can you make me a manager script for the final
//fireplace ritual puzzle the idea is that the player has to light all
//marked fireplaces around the manor and when all required fireplace flags are
//active the ritual should complete. After that it should save a completed GameState
//flag, remove the fire source item from the inventory, play a sound fx and shake the
//camera. I had issues before with 3D/spatial audio sounding weird during camera shake so
//force the audio source to be fully 2D.

//Rezultatas koreguotas ir pritaikytas prie žaidimo
public class FinalFireRitualManager : MonoBehaviour
{
    [Header("Required Fireplace Flags")]
    public string[] requiredLitFlags;

    [Header("Completion")]
    public string completedFlagId = "final_fire_redistributed";

    [Header("Torch")]
    public string fireSourceItemId = "fire_source";
    public bool removeFireSourceWhenComplete = false;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip completedSfx;
    [Range(0f, 1f)] public float completedVolume = 1f;

    [Header("Shake")]
    public CameraShake2D cameraShake;
    public float shakeDuration = 0.5f;
    public float shakeMagnitude = 0.12f;

    private bool completed;

    private void Start()
    {
        completed = GameState.I != null && GameState.I.HasFlag(completedFlagId);

        if (audioSource)
        {
            audioSource.spatialBlend = 0f;
            audioSource.dopplerLevel = 0f;
            audioSource.playOnAwake = false;
            audioSource.loop = false;
        }

        if (!completed)
            CheckRitual();
    }

    public void CheckRitual()
    {
        if (completed) return;
        if (GameState.I == null) return;

        if (requiredLitFlags == null || requiredLitFlags.Length == 0)
        {
            Debug.LogWarning("[FinalFireRitualManager] No required fireplace flags set.");
            return;
        }

        foreach (string flag in requiredLitFlags)
        {
            if (string.IsNullOrEmpty(flag) || !GameState.I.HasFlag(flag))
                return;
        }

        CompleteRitual();
    }

    private void CompleteRitual()
    {
        completed = true;

        if (GameState.I != null)
            GameState.I.SetFlag(completedFlagId);

        if (removeFireSourceWhenComplete && Inventory.Instance != null)
            Inventory.Instance.RemoveItem(fireSourceItemId);

        if (completedSfx)
        {
            if (audioSource)
            {
                audioSource.Stop();
                audioSource.clip = completedSfx;
                audioSource.volume = completedVolume;
                audioSource.spatialBlend = 0f;
                audioSource.dopplerLevel = 0f;
                audioSource.Play();
            }
            else
            {
                Debug.LogWarning("[FinalFireRitualManager] No 2D AudioSource assigned.");
            }
        }

        if (cameraShake)
            cameraShake.Shake(shakeDuration, shakeMagnitude);

        Debug.Log("[FinalFireRitualManager] Final fire ritual completed.");
    }
}