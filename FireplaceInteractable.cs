using UnityEngine;

// šis kodas buvo dalinai sugeneruotas naudojant ChatGPT 2026-04-23
// Užklausa: Can you make me a fireplace interaction script where the
//player should be able to light fireplaces by interacting with them and the
//lit state should save using GameState flags. Some fireplaces should start already
//lit and some should only be usable once. I also want to add fire particle fx
//later, lit/unlit visuals and a fire lighting sound.the fireplace should notify
//the DualFireplacePuzzle puzzle manager when it gets lit so the puzzle can check if
//both fireplaces are active.
//Rezultatas koreguotas ir pritaikytas prie žaidimo

public class FireplaceInteractable : Interactable
{
    [Header("ID / Persistence")]
    [Tooltip("Unique flag for this fireplace, e.g. fireplace_left_lit")]
    public string litFlagId = "";

    [Header("State")]
    public bool startsLit = false;
    public bool oneTimeOnly = true;

    [Header("Visuals")]
    public GameObject fireVfxObject;   // assign particle object / animated fire sprite
    public GameObject unlitVisual;     // optional
    public GameObject litVisual;       // optional

    [Header("Audio")]
    public AudioClip lightSfx;
    [Range(0f, 1f)] public float lightVolume = 0.9f;

    [Header("Puzzle")]
    public DualFireplacePuzzle puzzleManager;

    private bool isLit;

    private void Start()
    {
        isLit = startsLit;

        if (!string.IsNullOrEmpty(litFlagId) && GameState.I != null && GameState.I.HasFlag(litFlagId))
            isLit = true;

        ApplyState();
    }

    public override void Interact()
    {
        //fireplace jau dega ir pazymetas one time use
        if (isLit && oneTimeOnly)
            return;

        if (!isLit)
        {
            isLit = true;
            //busena issaugoma
            if (!string.IsNullOrEmpty(litFlagId) && GameState.I != null)
                GameState.I.SetFlag(litFlagId);

            if (lightSfx)
                AudioSource.PlayClipAtPoint(lightSfx, transform.position, lightVolume);

            ApplyState();
            //siunčiam manageriui
            if (puzzleManager != null)
                puzzleManager.NotifyFireplaceLit(this);
        }
    }

    public bool IsLit()
    {
        return isLit;
    }

    private void ApplyState()
    {
        if (fireVfxObject) fireVfxObject.SetActive(isLit);
        if (unlitVisual) unlitVisual.SetActive(!isLit);
        if (litVisual) litVisual.SetActive(isLit);
    }
}