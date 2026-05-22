using UnityEngine;

// šis kodas buvo dalinai sugeneruotas naudojant ChatGPT 2026-04-23
// Užklausa: generate me an interactable bookshelf script, The idea is that the player can 
//search bookshelves and some of them can reveal hidden items or keys. I want the 
//bookshelf sprite to change from full to empty after the interaction and save its 
//state using my GameState system so it stays searched after reloading the scene. 
//The script should also optionally activate a hidden reward object if it wasn’t 
//collected already. Add sound effects when searching and when finding an item. Also
//make it possible to make some shelves reusable and some one-time only.
//Rezultatas dalinai koreguotas ir pritaikytas prie žaidimo


public class BookshelfInteractable : Interactable
{
    [Header("Sprites")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite fullShelfSprite;
    [SerializeField] private Sprite emptyShelfSprite;

    [Header("Audio")]
    [SerializeField] private AudioClip searchSfx;
    [SerializeField, Range(0f, 1f)] private float searchVolume = 0.9f;

    [SerializeField] private AudioClip foundItemSfx;
    [SerializeField, Range(0f, 1f)] private float foundItemVolume = 1f;

    [Header("Reward")]
    [Tooltip("Assign a disabled key/item prefab already placed in the scene.")]
    [SerializeField] private GameObject rewardToEnable;

    [Header("Persistence")]
    [Tooltip("Unique flag for this shelf, e.g. shelf_library_bottom_right")]
    [SerializeField] private string searchedFlagId;

    [Header("Behavior")]
    [SerializeField] private bool allowRepeatInteract = false;

    private bool searched;

    private void Awake()
    {
        if (!spriteRenderer)
            spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        searched = GameState.I != null && GameState.I.HasFlag(searchedFlagId);

        ApplyVisualState();

        if (rewardToEnable != null)
        {
            bool alreadyCollected = RewardAlreadyCollected();

            if (searched)
            {
                // prizas duodamas tik jei jau nebuvo paimtas zaidejo
                rewardToEnable.SetActive(!alreadyCollected);
            }
            else
            {
                //jei lentyna dar netikrinta neduoti prizo
                rewardToEnable.SetActive(false);
            }
        }
    }

    public override void Interact()
    {
        if (searched && !allowRepeatInteract)
            return;

        if (!searched)
        {
            searched = true;

            if (GameState.I != null && !string.IsNullOrEmpty(searchedFlagId))
                GameState.I.SetFlag(searchedFlagId);

            if (searchSfx)
                AudioSource.PlayClipAtPoint(searchSfx, transform.position, searchVolume);

            ApplyVisualState();

            if (rewardToEnable != null)
            {
                bool alreadyCollected = RewardAlreadyCollected();

                if (!alreadyCollected)
                {
                    // reveal daikta
                    rewardToEnable.SetActive(true);
                    //paleidziam garsa
                    if (foundItemSfx)
                        AudioSource.PlayClipAtPoint(foundItemSfx, transform.position, foundItemVolume);
                }
            }
        }
        else
        {
            if (searchSfx)
                AudioSource.PlayClipAtPoint(searchSfx, transform.position, searchVolume);
        }
    }

    private void ApplyVisualState()
    {
        if (!spriteRenderer) return;

        if (searched && emptyShelfSprite != null)
            spriteRenderer.sprite = emptyShelfSprite;
        else if (!searched && fullShelfSprite != null)
            spriteRenderer.sprite = fullShelfSprite;
    }

    private bool RewardAlreadyCollected()
    {
        if (rewardToEnable == null || GameState.I == null)
            return false;

        var keyPickup = rewardToEnable.GetComponent<KeyPickup>();
        // checkinam ar rewardas jau buvo paimtas
        if (keyPickup != null)
            return GameState.I.IsCollected(keyPickup.GetPersistenceId());

        return false;
    }
}