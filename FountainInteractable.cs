using UnityEngine;
// šis kodas buvo dalinai sugeneruotas naudojant ChatGPT 2026-05-22
// Užklausa: give me a fountain interaction script. The whole idea 
//is that the player can interact with a dry fountain sprite and after 
//activating it the sprite changes into flowing water sprite and a sound 
//effect plays. I also want the interaction to unlock a door or a scene 
//exit somewhere else in the map and save the activation using a GameState 
//flag. Make it support both my Doorway and SceneExit scripts.
//Rezultatas koreguotas ir pritaikytas prie žaidimo ranka

public class FountainInteractable : Interactable
{
    [Header("Sprites")]
    public SpriteRenderer spriteRenderer;
    public Sprite drySprite;
    public Sprite flowingSprite;

    [Header("Audio")]
    public AudioClip activateSfx;
    [Range(0f, 1f)] public float volume = 0.9f;

    [Header("Unlock")]
    public string fountainActivatedFlagId = "fountain_activated";
    public string doorIdToUnlock = "final_room_door";

    [Tooltip("Optional: drag the locked door object here if it is in the same scene.")]
    public Doorway doorToUnlock;

    [Tooltip("Optional: if your door is a SceneExit instead of Doorway, drag it here.")]
    public SceneExit sceneExitToUnlock;

    private bool activated;

    private void Awake()
    {
        if (!spriteRenderer)
            spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        activated = GameState.I != null && GameState.I.HasFlag(fountainActivatedFlagId);

        ApplyVisual();

        if (activated)
            UnlockDoorInstant();
    }

    public override void Interact()
    {
        if (activated) return;

        activated = true;

        if (GameState.I != null)
            GameState.I.SetFlag(fountainActivatedFlagId);

        if (activateSfx)
            AudioSource.PlayClipAtPoint(activateSfx, transform.position, volume);

        ApplyVisual();
        UnlockDoorInstant();
    }

    private void ApplyVisual()
    {
        if (!spriteRenderer) return;
        //pakeiciam spraita
        spriteRenderer.sprite = activated ? flowingSprite : drySprite;
    }

    private void UnlockDoorInstant()
    {
        if (Inventory.Instance != null && !string.IsNullOrEmpty(doorIdToUnlock))
            Inventory.Instance.MarkDoorUnlocked(doorIdToUnlock);
        //jei naudojam duris
        if (doorToUnlock)
            doorToUnlock.locked = false;
        //jei einam i kita scena
        if (sceneExitToUnlock)
            sceneExitToUnlock.locked = false;
    }
}