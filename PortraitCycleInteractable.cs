using UnityEngine;
// šis kodas buvo dalinai sugeneruotas naudojant ChatGPT 2026-05-07
// Užklausa: give a script which would cycle 3 different sprites every time a player
//clicks on it. The whole idea is that it will be a sprite of a painting and the player
//will need to flip on the correct paintings to progress. Give the each painting an ID
//or a flag to track it, add sfx and send the information to the puzzle manager emm
//let's call it PortraitPlantPuzzle.
//Rezultatas koreguotas ir pritaikytas prie žaidimo eigoje.
public class PortraitCycleInteractable : Interactable
{
    [Header("Portrait ID")]
    public int portraitNumber = 1;

    [Header("Sprites")]
    public SpriteRenderer spriteRenderer;
    public Sprite[] portraitSprites = new Sprite[3];

    [Tooltip("Which sprite index counts as the princess? 0, 1, or 2.")]
    public int princessSpriteIndex = 0;

    [Tooltip("Which sprite index this portrait starts on.")]
    public int startingIndex = 0;

    [Header("Audio")]
    public AudioClip cycleSfx;
    [Range(0f, 1f)] public float volume = 0.8f;

    [Header("Puzzle")]
    public PortraitPlantPuzzle puzzleManager;

    private int currentIndex;

    private void Awake()
    {
        if (!spriteRenderer)
            spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        currentIndex = Mathf.Clamp(startingIndex, 0, portraitSprites.Length - 1);
        ApplySprite();
    }

    public override void Interact()
    {
        if (portraitSprites == null || portraitSprites.Length == 0) return;

        currentIndex++;

        if (currentIndex >= portraitSprites.Length)
            currentIndex = 0;

        ApplySprite();

        if (cycleSfx)
            AudioSource.PlayClipAtPoint(cycleSfx, transform.position, volume);

        if (puzzleManager)
            puzzleManager.CheckSolution();
    }

    public bool IsPrincess()
    {
        return currentIndex == princessSpriteIndex;
    }

    private void ApplySprite()
    {
        if (!spriteRenderer) return;
        if (portraitSprites == null || portraitSprites.Length == 0) return;

        spriteRenderer.sprite = portraitSprites[currentIndex];
    }
}