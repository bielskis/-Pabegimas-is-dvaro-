using UnityEngine;

// šis kodas buvo dalinai sugeneruotas naudojant ChatGPT 2026-05-06
// Užklausa: Okay can you now generate me a script for breakable barrel objects,
//the player should only be able to destroy the barrels if he has an axe item (ID "axe) 
//in the inventory. After interaction the barrel should switch from intact visuals to broken 
//visuals, disable collision and optionally reveal a hidden reward like a key just like we 
//did before with the bookshelves. Also remember to save the state using GameState flags 
//so broken barrels stay broken after scene reloads. Add support for glow objects and sound 
//effects too because I use glow to show interactable props in the game. The barrel should 
//also notify my BarrelBreakPuzzle manager script when it gets destroyed so I'll send you 
//the ID's I used for them.
//Rezultatas dalinai koreguotas

public class BreakableBarrel : Interactable
{
    [Header("Required Item")]
    public string requiredItemId = "axe";

    [Header("ID")]
    public string brokenFlagId = "barrel_1_broken";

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
    public BarrelBreakPuzzle puzzleManager;

    [Header("Collision")]
    public Collider2D solidCollider;

    private bool broken;

    private void Start()
    {
        // ar statine egzistuoja ?
        broken = GameState.I != null && GameState.I.HasFlag(brokenFlagId);
        ApplyState();

        if (rewardToEnable)
        {
            bool collected = false;

            var keyPickup = rewardToEnable.GetComponent<KeyPickup>();
            // pacheckinam ar daiktas jau buvo paimtas
            if (keyPickup && GameState.I != null)
                collected = GameState.I.IsCollected(keyPickup.GetPersistenceId());

            rewardToEnable.SetActive(broken && !collected);
        }
    }

    public override void Interact()
    {
        if (broken) return;

        // ar žaidėjas dar turi axe savo inventory
        bool hasAxe = Inventory.Instance != null && Inventory.Instance.HasItem(requiredItemId);

        if (!hasAxe) return;

        Break();
    }

    private void Break()
    {
        broken = true;

        if (GameState.I != null)
            GameState.I.SetFlag(brokenFlagId);

        if (breakSfx)
            AudioSource.PlayClipAtPoint(breakSfx, transform.position, breakVolume);

        ApplyState();

        if (rewardToEnable)
            rewardToEnable.SetActive(true);

        if (puzzleManager)
            puzzleManager.NotifyBarrelBroken(this);
    }

    public bool IsBroken() => broken;

    private void ApplyState()
    {
        if (intactVisual) intactVisual.SetActive(!broken);
        if (brokenVisual) brokenVisual.SetActive(broken);
        if (glowObject) glowObject.SetActive(!broken);

        if (solidCollider)
            solidCollider.enabled = !broken;
    }
}