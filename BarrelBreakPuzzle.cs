using UnityEngine;

// šis kodas buvo dalinai sugeneruotas naudojant ChatGPT 2026-05-06
// Užklausa: "Can you generate me a code for breaking barrel objects inside my 2D Unity game? 
// The idea is that the player finds an axe and can use it to destroy marked wooden barrels in one room.
//The code should use an axe item ID from my inventory system, check when all required barrels are broken, then remove/deactivate the axe after the puzzle is done.
//Also use a GameState flag so after leaving/loading the scene again the axe stays used up and the puzzle doesn’t repeat. Add a sound effect for when the axe breaks/gets used up."
//Rezultatas koreguotas ir pritaikytas prie žaidimo ranka

public class BarrelBreakPuzzle : MonoBehaviour
{
    [Header("Barrels")]
    public BreakableBarrel[] barrels;

    [Header("Axe")]
    public string axeItemId = "axe";
    public string axeUsedFlagId = "axe_used_up";

    [Header("Audio")]
    public AudioClip axeBreakSfx;
    [Range(0f, 1f)] public float volume = 1f;

    private bool usedUp;

    private void Start()
    {
        // ar kirvis buvo panaudotas?
        usedUp = GameState.I != null && GameState.I.HasFlag(axeUsedFlagId);

        if (!usedUp)
            CheckAllBroken();
    }

    public void NotifyBarrelBroken(BreakableBarrel barrel)
    {
        //patikriname ar visos sudaužytos del viso pikto
        CheckAllBroken();
    }

    private void CheckAllBroken()
    {
        if (usedUp || barrels == null || barrels.Length == 0) return;

        foreach (var b in barrels)
        {
            if (b == null || !b.IsBroken())
                return;
        }

        // Visos vazos sudaužytos
        usedUp = true;

        if (Inventory.Instance != null)
            Inventory.Instance.RemoveItem(axeItemId);

            //kad nerespawnintų grįžus į sceną
        if (GameState.I != null)
            GameState.I.SetFlag(axeUsedFlagId);

        if (axeBreakSfx)
            AudioSource.PlayClipAtPoint(axeBreakSfx, transform.position, volume);
    }
}