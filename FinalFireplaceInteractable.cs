using UnityEngine;

// šis kodas buvo dalinai sugeneruotas naudojant ChatGPT 2026-05-07
// Užklausa: I need a fireplace interaction script for the final
//fire ritual puzzle. The player should need a fire source item
//before being able to light the fireplaces around the map. When interacting, the
//fireplace should activate fire VFX, save its lit state using GameState flags and notify
//the FinalFireRitualManager script to check if all fireplaces were lit already. Add a
//sound fx slot too.
//Rezultatas koreguotas

public class FinalFireplaceInteractable : Interactable
{
    [Header("Required Item")]
    public string requiredItemId = "fire_source";

    [Header("ID / Persistence")]
    public string litFlagId = "final_fireplace_1_lit";

    [Header("Visuals")]
    public GameObject fireVfxObject;
    public GameObject glowObject;

    [Header("Audio")]
    public AudioClip lightSfx;
    [Range(0f, 1f)] public float lightVolume = 0.9f;

    [Header("Puzzle")]
    public FinalFireRitualManager ritualManager;

    private bool isLit;

    private void Start()
    {
        isLit = GameState.I != null && GameState.I.HasFlag(litFlagId);
        ApplyState();
    }

    public override void Interact()
    {
        if (isLit) return;
        //pacheckinam ar zaidejas turi ugni
        bool hasFireSource = Inventory.Instance != null && Inventory.Instance.HasItem(requiredItemId);

        if (!hasFireSource)
            return;

        isLit = true;

        if (GameState.I != null)
            GameState.I.SetFlag(litFlagId);

        if (lightSfx)
            AudioSource.PlayClipAtPoint(lightSfx, transform.position, lightVolume);

        ApplyState();
        //siunčiam menegeriui
        if (ritualManager)
            ritualManager.CheckRitual();
    }

    public bool IsLit()
    {
        return isLit;
    }

    private void ApplyState()
    {
        if (fireVfxObject)
        {
            fireVfxObject.SetActive(isLit);

            if (isLit)
            {
                var systems = fireVfxObject.GetComponentsInChildren<ParticleSystem>(true);
                foreach (var ps in systems)
                    ps.Play(true);
            }
        }

        if (glowObject)
            glowObject.SetActive(!isLit);
    }
}