using UnityEngine;
// šis kodas buvo dalinai sugeneruotas naudojant ChatGPT 2026-04-24
// Užklausa: generate me a script for a puzzle manager for the breakable vases.
//The idea is that the player uses a hammer to destroy 2 marked vases and after both
//vases are destroyed the hammer should be removed from the inventory because it “breaks”
//after the use. make sure to only remove the hammer when BOTH vases are broken, play a
//hammer breaking sound fx, send the info to gamestate so the hammer doesn't respawn x)
//Rezultatas koreguotas ir pritaikytas prie žaidimo situacijos

public class VaseBreakPuzzle : MonoBehaviour
{
    [Header("Vases")]
    public BreakableVase vaseA;
    public BreakableVase vaseB;

    [Header("Hammer")]
    public string hammerItemId = "hammer";
    public string hammerUsedUpFlagId = "hammer_used_up_on_vases";

    [Header("Audio")]
    public AudioClip hammerBreakSfx;
    [Range(0f, 1f)] public float hammerBreakVolume = 1f;

    private bool hammerUsedUp;

    private void Start()
    {
        hammerUsedUp = GameState.I != null && GameState.I.HasFlag(hammerUsedUpFlagId);
        //hammer jau sunaudotas
        if (!hammerUsedUp)
            CheckBothBroken();
    }

    public void NotifyVaseBroken(BreakableVase vase)
    {
        CheckBothBroken();
    }

    private void CheckBothBroken()
    {
        if (hammerUsedUp) return;
        if (!vaseA || !vaseB) return;
        //jei ABI vazos sudauzytos
        if (vaseA.IsBroken() && vaseB.IsBroken())
        {
            hammerUsedUp = true;

            if (Inventory.Instance != null)
                Inventory.Instance.RemoveItem(hammerItemId);

            if (GameState.I != null)
                GameState.I.SetFlag(hammerUsedUpFlagId);

            if (hammerBreakSfx)
                AudioSource.PlayClipAtPoint(hammerBreakSfx, transform.position, hammerBreakVolume);
        }
    }
}