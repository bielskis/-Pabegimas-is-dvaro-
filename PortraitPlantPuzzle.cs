using System.Collections;
using UnityEngine;
// šis kodas buvo dalinai sugeneruotas naudojant ChatGPT 2026-05-07
// Užklausa: Now generate me the puzzle manager (PortraitPlantPuzzle). the whole
//thing is that there will be 16 different interactable portraits and each of them will
//have 3 different versions that the player can swap between. When the specific portraits
//are showing the princess the puzzle is solved. I want to be able to manually choose which
//portrait slots are supposed to be the princess ones in the inspector because Im not sure
//about the final layout yet. Also don't forgert to save the puzzle state with the
//gamestate, add a door/scene unlock, shake the camera on finishing and add a sfx.
//Rezultatas daug koreguotas ranka
public class PortraitPlantPuzzle : MonoBehaviour
{
    [Header("Portraits 1-16")]
    public PortraitCycleInteractable[] portraits = new PortraitCycleInteractable[16];

    [Header("Correct Princess Slots")]
    public int[] princessSlots = { 1, 2, 3, 5, 11, 12, 14, 16 };

    [Header("Progression")]
    public string solvedFlagId = "portrait_plant_puzzle_solved";

    [Header("Unlock")]
    public string doorIdToUnlock = "2C_right_room";
    public SceneExit sceneExitToUnlock;
    public Doorway doorToUnlock;

    [Header("FX")]
    public AudioClip solvedSfx;
    [Range(0f, 1f)] public float solvedVolume = 1f;

    public CameraShake2D cameraShake;
    public float shakeDuration = 0.25f;
    public float shakeMagnitude = 0.08f;

    private bool solved;

    private void Start()
    {
        if (GameState.I != null && GameState.I.HasFlag(solvedFlagId))
        {
            solved = true;
            UnlockInstant();
        }
    }

    public void CheckSolution()
    {
        if (solved) return;
        if (portraits == null || portraits.Length == 0) return;

        for (int i = 0; i < portraits.Length; i++)
        {
            if (portraits[i] == null) return;

            int slotNumber = i + 1;
            bool shouldBePrincess = SlotShouldBePrincess(slotNumber);
            bool isPrincess = portraits[i].IsPrincess();

            if (shouldBePrincess != isPrincess)
                return;
        }

        Solve();
    }

    private bool SlotShouldBePrincess(int slotNumber)
    {
        foreach (int slot in princessSlots)
        {
            if (slot == slotNumber)
                return true;
        }

        return false;
    }

    private void Solve()
    {
        solved = true;

        if (GameState.I != null)
            GameState.I.SetFlag(solvedFlagId);

        if (Inventory.Instance != null && !string.IsNullOrEmpty(doorIdToUnlock))
            Inventory.Instance.MarkDoorUnlocked(doorIdToUnlock);

        if (solvedSfx)
            AudioSource.PlayClipAtPoint(solvedSfx, transform.position, solvedVolume);

        if (cameraShake)
            cameraShake.Shake(shakeDuration, shakeMagnitude);

        UnlockInstant();
    }

    private void UnlockInstant()
    {
        if (sceneExitToUnlock)
            sceneExitToUnlock.locked = false;

        if (doorToUnlock)
            doorToUnlock.locked = false;
    }
}