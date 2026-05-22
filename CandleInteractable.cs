using UnityEngine;

// šis kodas buvo dalinai sugeneruotas naudojant ChatGPT 2026-04-24
// Užklausa: now i need a small script for the individual candles, each 
//candle should be interactable and switch between lit and unlit sprites 
//when clicked. It should play a sound every time it changes and then tell the 
//CandlePuzzleManager to check if the whole combination is correct. Also add a 
//way for the manager to force the candle into a certain state and lock it after the 
//puzzle is solved, because I don’t want players changing the candles again after solving it.
//Rezultatas daug koreguotas ir pritaikytas prie žaidimo



public class CandleInteractable : Interactable
{
    public SpriteRenderer spriteRenderer;
    public Sprite unlitSprite;
    public Sprite litSprite;

    public AudioClip toggleSfx;
    [Range(0f, 1f)] public float volume = 0.8f;

    public CandlePuzzleManager puzzleManager;

    private bool isLit;
    private bool locked;

    private void Awake()
    {
        if (!spriteRenderer)
            spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        ApplyVisual();
    }

    public override void Interact()
    {   
        //uzlockinam zvakes po puzzle isprendimo
        if (locked) return;

        isLit = !isLit;

        if (toggleSfx)
            AudioSource.PlayClipAtPoint(toggleSfx, transform.position, volume);

        ApplyVisual();

        //siunčiam manageriui
        if (puzzleManager)
            puzzleManager.CheckSolution();
    }

    public bool IsLit()
    {
        return isLit;
    }

    public void SetLitState(bool lit, bool lockCandle = false)
    {
        //siunciam manageriui
        isLit = lit;
        locked = lockCandle;
        ApplyVisual();
    }

    private void ApplyVisual()
    {
        if (!spriteRenderer) return;
        //pakeiciam spraita
        spriteRenderer.sprite = isLit ? litSprite : unlitSprite;
    }
}