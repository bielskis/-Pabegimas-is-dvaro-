using System.Collections;
using UnityEngine;

// šis kodas buvo dalinai sugeneruotas naudojant ChatGPT 2026-04-23
// Užklausa: give me a puzzle script where the player 
//has to light up 2 fireplaces in the same room. When both fireplaces 
//are lit the puzzle should count as solved. I want it to play a sound
//effect, shake the camera a little and later I’ll use this 
//flag to open the basement entrance in another scene. Each fireplace 
//should notify the manager script when it gets lit so the puzzle can instantly 
//check if both are active.
//Rezultatas dalinai koreguotas ir pritaikytas prie žaidimo ranka

public class DualFireplacePuzzle : MonoBehaviour
{
    public FireplaceInteractable fireplaceA;
    public FireplaceInteractable fireplaceB;

    public string solvedFlagId = "church_basement_revealed";

    public AudioClip solvedSfx;
    [Range(0f, 1f)] public float solvedVolume = 1f;
    public float solveDelay = 0.15f;

    public CameraShake2D cameraShake;
    public float shakeDuration = 0.35f;
    public float shakeMagnitude = 0.12f;

    private bool solved;

    private void Start()
    {
        if (!string.IsNullOrEmpty(solvedFlagId) && GameState.I != null && GameState.I.HasFlag(solvedFlagId))
        {
            solved = true;
            return;
        }

        CheckSolved();
    }

    public void NotifyFireplaceLit(FireplaceInteractable source)
    {
        if (solved) return;
        CheckSolved();
    }

    private void CheckSolved()
    {
        if (fireplaceA == null || fireplaceB == null) return;

        if (fireplaceA.IsLit() && fireplaceB.IsLit())
        {
            solved = true;

            if (!string.IsNullOrEmpty(solvedFlagId) && GameState.I != null)
                GameState.I.SetFlag(solvedFlagId);

            StartCoroutine(CoSolveSequence());
        }
    }

    private IEnumerator CoSolveSequence()
    {
        if (solvedSfx)
            AudioSource.PlayClipAtPoint(solvedSfx, transform.position, solvedVolume);

        if (cameraShake != null)
            cameraShake.Shake(shakeDuration, shakeMagnitude);

        if (solveDelay > 0f)
            yield return new WaitForSeconds(solveDelay);
    }
}