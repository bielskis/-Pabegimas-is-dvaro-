using System.Collections.Generic;
using UnityEngine;
// šis kodas buvo dalinai sugeneruotas naudojant ChatGPT 2026-11-05
// Užklausa: can you make me a inventory manager script. I have keys, pick-up-able 
//items. I want this script to be like a central script which tracks all items picked up 
//globally between ALL game scenes. Also make sure to NOT DESTROY items on new scene loads.
//It mainly needs to add check if already have keys/items, check if doors are 
//locked or unlocked...
//Rezultatas daug koreguotas eigoje, pridedant naujų funkcijų ir testuojant žaidimą.
public interface IClueLog
{
    bool HasClue(string clueId);
    void MarkClueFound(string clueId);
}

public class Inventory : MonoBehaviour, IClueLog
{
    public static Inventory Instance { get; private set; }

    // ---- KEYS ----
    private readonly HashSet<string> keys = new HashSet<string>();
    public bool HasKey(string keyId) =>
        !string.IsNullOrWhiteSpace(keyId) && keys.Contains(keyId);
    public void AddKey(string keyId)
    {
        if (string.IsNullOrWhiteSpace(keyId)) return;
        keys.Add(keyId);
        // Debug.Log($"[Inventory] Key added: {keyId}");
    }

    // ---- ITEMS ----
    private readonly HashSet<string> items = new HashSet<string>();

    public bool HasItem(string itemId) =>
        !string.IsNullOrWhiteSpace(itemId) && items.Contains(itemId);

    public void AddItem(string itemId)
    {
        if (string.IsNullOrWhiteSpace(itemId)) return;
        items.Add(itemId);
    }

    public void RemoveItem(string itemId)
    {
        if (string.IsNullOrWhiteSpace(itemId)) return;
        items.Remove(itemId);
    }

    // ---- CLUES ----
    private readonly HashSet<string> clues = new HashSet<string>();
    public bool HasClue(string clueId) =>
        !string.IsNullOrWhiteSpace(clueId) && clues.Contains(clueId);
    public void MarkClueFound(string clueId)
    {
        if (string.IsNullOrWhiteSpace(clueId)) return;
        clues.Add(clueId);
        // Debug.Log($"[Inventory] Clue discovered: {clueId}");
    }

    // ---- DOOR UNLOCKS ----
    private readonly HashSet<string> unlockedDoors = new HashSet<string>();
    public bool IsDoorUnlocked(string doorId) =>
        !string.IsNullOrWhiteSpace(doorId) && unlockedDoors.Contains(doorId);
    public void MarkDoorUnlocked(string doorId)
    {
        if (string.IsNullOrWhiteSpace(doorId)) return;
        unlockedDoors.Add(doorId);
        // Debug.Log($"[Inventory] Door unlocked: {doorId}");
    }

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void ResetInventory()
    {
        keys.Clear();
        items.Clear();
        clues.Clear();
        unlockedDoors.Clear();

        Debug.Log("[Inventory] Inventory reset.");
    }
}
