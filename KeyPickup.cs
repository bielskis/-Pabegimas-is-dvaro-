using UnityEngine;
using System;
// šis kodas buvo dalinai sugeneruotas naudojant ChatGPT 2026-11-05
// Užklausa: i need a key pick up script, the player should be able
//to walk up to the key, press on it, interact with it, and pick it up. It basically
//just needs to deactivate the key prefab when triggered, add a key flag to the
//inventory and have a unique id for different doors and stuff
//Rezultatas koreguotas ir pritaikytas prie žaidimo ranka
public class KeyPickup : Interactable
{
    [Header("Key")]
    public string keyId = "manor_main_door";
    public AudioClip pickupSfx;
    [Range(0,1)] public float volume = 0.8f;

    [Header("Persistence")]
    [SerializeField] private string pickupId;

    private void Start()
    {
        if (GameState.I != null && GameState.I.IsCollected(GetPersistenceId()))
            gameObject.SetActive(false);
    }

    public override void Interact()
    {
        if (Inventory.Instance == null) { Debug.LogWarning("[KeyPickup] No Inventory.Instance."); return; }

        Inventory.Instance.AddKey(keyId);

        if (pickupSfx) AudioSource.PlayClipAtPoint(pickupSfx, transform.position, volume);

        if (GameState.I != null) GameState.I.MarkCollected(GetPersistenceId());

        Destroy(gameObject);
    }

    public string GetPersistenceId() => string.IsNullOrEmpty(pickupId) ? keyId : pickupId;
}
