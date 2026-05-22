using UnityEngine;

// šis kodas buvo dalinai sugeneruotas naudojant ChatGPT 2026-05-07
// Užklausa: I also need a controller script for the final fire ritual 
//of the game we just did, after the ritual is complete the giant fire blocking the 
//last exit should be deactivated and the exit should be activated. the script should 
//just check GameState on scene load.
//Rezultatas dalinai koreguotas

public class InfernoExitController : MonoBehaviour
{
    [Header("Flag")]
    public string completedFlagId = "final_fire_redistributed";

    [Header("Inferno / Exit")]
    public GameObject infernoObject;
    public GameObject secretExitObject;

    [Header("Optional Normal Fire")]
    public GameObject normalFireObject;

    private void Start()
    {
        ApplyState();
    }

    public void ApplyState()
    {
        bool completed = GameState.I != null && GameState.I.HasFlag(completedFlagId);

        if (infernoObject)
            infernoObject.SetActive(!completed);
        //atidarom slapta isejima
        if (secretExitObject)
            secretExitObject.SetActive(completed);

        if (normalFireObject)
            normalFireObject.SetActive(false);
    }
}