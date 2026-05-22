using UnityEngine;

public class FlagObjectController : MonoBehaviour
{
    [Header("Flag")]
    public string requiredFlagId = "basement_candle_puzzle_solved";

    [Header("Objects")]
    public GameObject[] disableIfFlagSet;
    public GameObject[] enableIfFlagSet;

    private void Start()
    {
        bool flagSet = GameState.I != null && GameState.I.HasFlag(requiredFlagId);

        foreach (var obj in disableIfFlagSet)
        {
            if (obj) obj.SetActive(!flagSet);
        }

        foreach (var obj in enableIfFlagSet)
        {
            if (obj) obj.SetActive(flagSet);
        }
    }
}