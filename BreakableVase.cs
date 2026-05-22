using UnityEngine;

// šis kodas buvo dalinai sugeneruotas naudojant ChatGPT 2026-04-24
// Užklausa: I need a script where the player should need a hammer 
//item to destroy vases. After interaction the vase should switch from 
//intact visuals to broken visuals and optionally reveal a hidden reward 
//object like a key by activating the game object. Don't forget to use the 
//gamestate flags, also make sure the vase notifies the VaseBreakPuzzle manager 
//script when it gets destroyed also add sounds fx.
//Rezultatas koreguotas ir pritaikytas prie žaidimo ranka

public class BreakableVase : Interactable
{
    [Header("Required Item")]
    public string requiredItemId = "hammer";

    [Header("Vase ID")]
    public string brokenFlagId = "vase_left_broken";

    [Header("Visuals")]
    public GameObject intactVisual;
    public GameObject brokenVisual;
    public GameObject glowObject;

    [Header("Reward")]
    public GameObject rewardToEnable;

    [Header("Audio")]
    public AudioClip breakSfx;
    [Range(0f, 1f)] public float breakVolume = 0.9f;

    [Header("Puzzle")]
    public VaseBreakPuzzle puzzleManager;

    private bool broken;

    private void Start()
    {
        broken = GameState.I != null && GameState.I.HasFlag(brokenFlagId);

        ApplyState();

        if (rewardToEnable)
        {
            bool rewardCollected = false;

            var keyPickup = rewardToEnable.GetComponent<KeyPickup>();
            if (keyPickup && GameState.I != null)
                rewardCollected = GameState.I.IsCollected(keyPickup.GetPersistenceId());

            rewardToEnable.SetActive(broken && !rewardCollected);
        }
    }

    public override void Interact()
    {
        if (broken) return;

        bool hasHammer = Inventory.Instance != null && Inventory.Instance.HasItem(requiredItemId);

        if (!hasHammer)
        {
            return;
        }

        Break();
    }

    private void Break()
    {
        broken = true;

        if (GameState.I != null && !string.IsNullOrEmpty(brokenFlagId))
            GameState.I.SetFlag(brokenFlagId);

        if (breakSfx)
            AudioSource.PlayClipAtPoint(breakSfx, transform.position, breakVolume);

        ApplyState();

        if (rewardToEnable)
            rewardToEnable.SetActive(true);

        if (puzzleManager)
            puzzleManager.NotifyVaseBroken(this);
    }

    public bool IsBroken()
    {
        return broken;
    }

    private void ApplyState()
    {
        if (intactVisual) intactVisual.SetActive(!broken);
        if (brokenVisual) brokenVisual.SetActive(broken);
        if (glowObject) glowObject.SetActive(!broken);
    }
}