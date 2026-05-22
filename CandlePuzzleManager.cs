using UnityEngine;

// šis kodas buvo dalinai sugeneruotas naudojant ChatGPT 2026-04-24
// Užklausa: I need a manager script for a candle puzzle there will 
//be 5 candles and each one can be either lit or unlit. I want to set the 
//correct combination in the inspector with bools, and when the player gets
// the right pattern the puzzle should save as solved with GameState. After 
// solving it should play a success sound, shake the camera a little, disable 
// some objects like a wall/blocking object and enable other objects like a hidden 
// door. If the player leaves and comes back, the candles should stay in the correct 
// solved pattern and not be clickable anymore.
//Rezultatas daug koreguotas ir pritaikytas prie žaidimo

public class CandlePuzzleManager : MonoBehaviour
{
    [Header("Candles in order 1-5")]
    public CandleInteractable[] candles = new CandleInteractable[5];

    [Header("Correct Pattern")]
    public bool[] correctPattern = new bool[5];

    [Header("Progression")]
    public string solvedFlagId = "candle_puzzle_basement_solved";

    [Header("Objects To Change Immediately")]
    public GameObject[] disableOnSolved;
    public GameObject[] enableOnSolved;

    [Header("Fog")]
    public FogOfWar fogToReveal;

    [Header("FX")]
    public AudioClip solvedSfx;
    [Range(0f, 1f)] public float solvedVolume = 1f;

    public CameraShake2D cameraShake;
    public float shakeDuration = 0.25f;
    public float shakeMagnitude = 0.08f;

    private bool solved;

    private void Start()
    {   
        // check ar puzle jau nebuvo aktyvuota
        solved = GameState.I != null && GameState.I.HasFlag(solvedFlagId);

        if (solved)
        {
            //ispresta
            ApplyCorrectCandlePattern();
            ApplySolvedStateInstant();
        }
    }

    public void CheckSolution()
    {
        if (solved) return;

        if (candles.Length != correctPattern.Length)
        {
            Debug.LogWarning("Nesutapimas tarp žvakių išsidėstymo");
            return;
        }

        for (int i = 0; i < candles.Length; i++)
        {
            if (candles[i] == null) return;

            if (candles[i].IsLit() != correctPattern[i])
                return;
        }

        SolvePuzzle();
    }

    private void SolvePuzzle()
    {
        solved = true;

        if (GameState.I != null)
            GameState.I.SetFlag(solvedFlagId);

        if (solvedSfx)
            AudioSource.PlayClipAtPoint(solvedSfx, transform.position, solvedVolume);

        if (cameraShake)
            cameraShake.Shake(shakeDuration, shakeMagnitude);

        ApplyCorrectCandlePattern();
        ApplySolvedStateInstant();

        Debug.Log("Candle puzzle solved.");
    }

    private void ApplyCorrectCandlePattern()
    {
        for (int i = 0; i < candles.Length; i++)
        {
            if (candles[i])
                candles[i].SetLitState(correctPattern[i], true);
        }
    }

    private void ApplySolvedStateInstant()
    {
        // panaikinam objektus kuriu nereikia
        foreach (var obj in disableOnSolved)
        {
            if (obj) obj.SetActive(false);
        }
        // prizas aktyvuojamas
        foreach (var obj in enableOnSolved)
        {
            if (obj) obj.SetActive(true);
        }
        // nuemam fog of wara
        if (fogToReveal)
            fogToReveal.RevealInstant();
    }
}