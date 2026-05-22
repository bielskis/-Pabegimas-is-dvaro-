using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

// šis kodas buvo dalinai sugeneruotas naudojant ChatGPT 2026-11-05
// Užklausa: I need a doorway/teleport script where the player should
//be able to interact with doors and get teleported to another point/room. 
//Some doors should start locked and require a key from the inventory. Once 
//unlocked the door should stay unlocked even after changing scenes. I also
//want optional fog of war reveal support because some rooms are hidden by 
//fog before opening the door. Add fade in/fade out transitions, sound effects
//for locked/unlocked/opening doors and temporarily disable player input while 
//teleporting so movement doesn’t bug out like it did before :D
//Rezultatas daug kartų koreguotas ir keistas ir testuotas ir pritaikytas prie žaidimo ranka

public class Doorway : Interactable
{
    [Header("ID & Teleport")]
    public string doorId = "manor_small_room";   // unique kiekvienom durim
    public Transform destinationPoint;
    public bool snapPlayerFacingDown = true;

    [Header("Lock")]
    public bool locked = true;                   // pradine stadija editoriuje
    public string keyId = "key1";   // reik rakto
    // NEPASALINAM RAKTO IS INVENTORIAUS

    [Header("Fog Reveal (same scene, optional)")]
    public FogOfWar fogToReveal;

    [Header("Fog Reveal (cross-scene, optional)")]
    [Tooltip("If set, this flag will be written to GameState when the door is unlocked.")]
    public string revealFlagOnUnlock = "";

    [Header("FX")]
    public float fadeTime = 0.25f;
    public float preTeleportDelay = 0.05f;
    public float postTeleportDelay = 0.05f;
    public AudioClip sfxDoor;
    public AudioClip sfxWhoosh;
    public AudioClip sfxLocked;
    public AudioClip sfxUnlock;
    [Range(0f, 1f)] public float sfxVolume = 0.9f;

    void Start()
    {
        bool unlocked = false;

        // Runtime/session unlock state
        if (Inventory.Instance != null && Inventory.Instance.IsDoorUnlocked(doorId))
            unlocked = true;

        if (unlocked)
        {
            locked = false;
            if (fogToReveal) fogToReveal.RevealInstant();
        }
        else
        {
            if (fogToReveal) fogToReveal.ResetVisible();
        }
    }

    public override void Interact()
    {
        if (!destinationPoint) return;
        StartCoroutine(CoDoorFlow());
    }

    IEnumerator CoDoorFlow()
    {
        // patikrinam ar uzrakintos durys
        if (locked)
        {
            bool hasKey = Inventory.Instance != null && Inventory.Instance.HasKey(keyId);

            if (hasKey)
            {
                locked = false;

                if (Inventory.Instance != null)
                    Inventory.Instance.MarkDoorUnlocked(doorId);

                // Cross-scene progression flag
                if (GameState.I != null && !string.IsNullOrEmpty(revealFlagOnUnlock))
                    GameState.I.SetFlag(revealFlagOnUnlock);

                if (sfxUnlock)
                    AudioSource.PlayClipAtPoint(sfxUnlock, transform.position, sfxVolume);

                // nuimam for of war toj pacioj scenoj
                if (fogToReveal)
                    fogToReveal.Reveal();
            }
            else
            {
                if (sfxLocked)
                    AudioSource.PlayClipAtPoint(sfxLocked, transform.position, sfxVolume);

                yield break;
            }
        }

        // teleportavimasis.........
        var player = GameObject.FindGameObjectWithTag("Player");
        if (!player) yield break;

        var mover = player.GetComponent<PlayerClickMovement>();
        if (mover) mover.CancelMovement();

        var input = player.GetComponent<PlayerInput>();
        if (input) input.enabled = false;

        if (sfxDoor)
            AudioSource.PlayClipAtPoint(sfxDoor, player.transform.position, sfxVolume);

        if (ScreenFade.Instance)
            yield return ScreenFade.Instance.FadeOut(fadeTime);

        if (preTeleportDelay > 0f)
            yield return new WaitForSecondsRealtime(preTeleportDelay);

        var rb = player.GetComponent<Rigidbody2D>();
        if (rb) rb.position = destinationPoint.position;
        player.transform.position = destinationPoint.position;

        if (sfxWhoosh)
            AudioSource.PlayClipAtPoint(sfxWhoosh, player.transform.position, sfxVolume);

        if (snapPlayerFacingDown)
        {
            var anim = player.GetComponent<Animator>();
            if (anim)
            {
                anim.SetBool("isMoving", false);
                anim.SetFloat("moveX", 0f);
                anim.SetFloat("moveY", -1f);
            }
        }

        if (postTeleportDelay > 0f)
            yield return new WaitForSecondsRealtime(postTeleportDelay);

        if (ScreenFade.Instance)
            yield return ScreenFade.Instance.FadeIn(fadeTime);

        if (input) input.enabled = true;
    }
}