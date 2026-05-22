using UnityEngine;

// šis kodas buvo dalinai sugeneruotas naudojant ChatGPT 2026-11-05
// Užklausa: make me a script for an interactable painting. The player 
//should be able to walk up to the painting an click on it, a canvas should open 
//with a "zoomed in" version of the painting, so the player could see the painting 
//up close. Some paintings might have a clue inside them, some will not and just be 
//a red hearing
//Rezultatas koreguotas ir pritaikytas prie žaidimo
public class PaintingInteractable : Interactable
{
    [Header("Zoom Content")]
    public Sprite largePainting;

    [Header("Clue")]
    public bool markClueOnOpen = true;
    public string clueId = "saw_code_953";

    public override void Interact()
    {
        if (!PaintingZoomUI.Instance) { Debug.LogWarning("PaintingZoomUI not found."); return; }
        PaintingZoomUI.Instance.Show(largePainting);

        if (markClueOnOpen && Inventory.Instance is IClueLog log && !string.IsNullOrEmpty(clueId))
            log.MarkClueFound(clueId);
    }
}
