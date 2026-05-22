using UnityEngine;
using System;
// šis kodas buvo dalinai sugeneruotas naudojant ChatGPT 2026-04-24
// Užklausa: make me a item pick up script, just like the key pick up script, but
//for other usable items. The item should get added to the inventory, play a pickup
//sound and disappear permanently.
//Rezultatas buvo daug koreguotas plečiant žaidimo apimtį
public class ItemPickup : Interactable
{
    [Header("Item")]
    public string itemId = "hammer";
    public AudioClip pickupSfx;
    [Range(0f, 1f)] public float volume = 0.8f;

    [Header("Persistence")]
    [SerializeField] private string pickupId;

    private void Start()
    {
        if (GameState.I != null && GameState.I.IsCollected(GetPersistenceId()))
            gameObject.SetActive(false);
    }

    public override void Interact()
    {
        if (Inventory.Instance == null)
        {
            Debug.LogWarning("[ItemPickup] No Inventory.Instance.");
            return;
        }

        Inventory.Instance.AddItem(itemId);

        if (GameState.I != null)
        {
            GameState.I.SetFlag(itemId + "_found");
            GameState.I.MarkCollected(GetPersistenceId());
        }

        if (pickupSfx)
            AudioSource.PlayClipAtPoint(pickupSfx, transform.position, volume);

        Destroy(gameObject);
    }

    public string GetPersistenceId() => string.IsNullOrEmpty(pickupId) ? itemId : pickupId;
}