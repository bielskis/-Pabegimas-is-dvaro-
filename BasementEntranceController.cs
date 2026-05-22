using UnityEngine;

public class BasementEntranceController : MonoBehaviour
{
    [Header("Flag")]
    public string revealFlagId = "church_basement_revealed";

    [Header("Objects")]
    public GameObject coverObject;
    public GameObject basementExitObject;

    private void Start()
    {
        // ar rusys atrakintas?
        bool revealed = GameState.I != null && GameState.I.HasFlag(revealFlagId);
        
        if (coverObject) coverObject.SetActive(!revealed);
        // atrakinam
        if (basementExitObject) basementExitObject.SetActive(revealed);
    }
}