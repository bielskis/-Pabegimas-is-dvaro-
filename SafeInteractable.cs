using UnityEngine;
// šis kodas buvo dalinai sugeneruotas naudojant ChatGPT 2026-11-06
// Užklausa: i need a safe interaction script, the player finds a clue in the
//zoomed in painting and there will be a hidden number combination which will
//be used to open a safe with 3 digits. the player should be able to interact
//with the safe and the same thing as with the painting should happen. A full
//screen version of the safe with buttons and UI appears and if the player enters
//a correct code a key should be revealed. save the open state after.
//Rezultatas koreguotas ir pritaikytas prie žaidimo ranka

public class SafeInteractable : Interactable
{
    [Header("Code")]
    public int codeA = 9, codeB = 5, codeC = 3;

    [Header("Clue Gate")]
    public bool requireClue = true;
    public string requiredClueId = "saw_code_953";
    public AudioClip sfxLockedHint;
    [Range(0,1)] public float sfxVol = 0.9f;

    [Header("Reward")]
    public GameObject rewardToEnable;
    public string persistFlagId = "safe_opened";

    private bool opened;

    private void Start()
    {
        // are seifas jau atrakintas?
        if (Inventory.Instance is IClueLog log && !string.IsNullOrEmpty(persistFlagId))
            opened = log.HasClue(persistFlagId);

        if (opened && rewardToEnable)
        {
            bool alreadyCollected = false;

            var kp = rewardToEnable.GetComponent<KeyPickup>();
            if (kp && GameState.I != null)
            {
                var id = kp.GetPersistenceId();
                alreadyCollected = GameState.I.IsCollected(id);
            }

            rewardToEnable.SetActive(!alreadyCollected);
        }

        if (opened && rewardToEnable)
        {
            bool alreadyCollected = false;
            var kp = rewardToEnable.GetComponent<KeyPickup>();
            if (kp && GameState.I != null)
                alreadyCollected = GameState.I.IsCollected(kp.GetPersistenceId());

            // duoti reward tik tada jei jis dar nebuvo paiimtas
            rewardToEnable.SetActive(!alreadyCollected);
        }
    }

    public override void Interact()
    {
        if (opened)
        {
            // seifas jau atidarytas
            return;
        }

        if (requireClue && Inventory.Instance is IClueLog log && !log.HasClue(requiredClueId))
        {
            if (sfxLockedHint) AudioSource.PlayClipAtPoint(sfxLockedHint, transform.position, sfxVol);
            return;
        }

        if (!SafeUI.Instance) { Debug.LogError("SafeUI.Instance not found in scene."); return; }
        SafeUI.Instance.Show(codeA, codeB, codeC, OnClosed);
    }

    void OnClosed(bool solved)
    {
        if (!solved || opened) return;

        opened = true;
        if (Inventory.Instance is IClueLog log && !string.IsNullOrEmpty(persistFlagId))
            log.MarkClueFound(persistFlagId);

        if (rewardToEnable)
        {
            // jei pirmą kart išpręsta duodi reward
            rewardToEnable.SetActive(true);
        }
    }
}
