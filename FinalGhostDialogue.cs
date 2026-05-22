using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

// šis kodas buvo dalinai sugeneruotas naudojant ChatGPT 2026-05-12
// Užklausa: I need a final ghost dialogue script for the ending of the gamme. 
//after entering the secret room the player should interact with the ghost and have to 
//choose between leaving the manor or staying with the ghost. The script should disable 
//player movement input during dialogue. show 2 choice buttons and trigger different ending 
//sequences depending on the option picked. If the player chooses to leave, play a sound, 
//shake the camera, fade the screen to black and show the ending UI that's it. If the player 
//chooses stay, play a different sfx, shake the camera, remove part of the wall and activate
//an outside exit so the player can leave the manor. Also force 2D audio.
//Rezultatas daug koreguotas ranka kol buvo pasiektas dabartinis variantas


public class FinalGhostDialogue : Interactable
{
    [Header("UI")]
    public GameObject dialogueUI;
    public Text dialogueText;
    public Button option1Button;
    public Button option2Button;

    [Header("End Screen UI")]
    public GameObject endScreenUI;

    [Header("Dialogue")]
    [TextArea] public string greetingText =
        "Tu atradai tai ko nevisiems pavyksta... Dabar laikas pasirinkti ar išeiti ir palikti mane vieną ar likti šiame dvare su manimi...";

    [TextArea] public string leaveText =
        "Tu toks pat kaip ir kiti...";

    [TextArea] public string stayText =
        "Po šitiek laiko... Nesavanaudis žmogus... Negaliu tau leisti kentėti šio dvaro prakeiksmo... Bėk.";

    public string leaveButtonText = "Leave";
    public string stayButtonText = "Stay";

    [Header("Stay Ending Reveal")]
    public GameObject wallToRemove;
    public GameObject outsideExitToEnable;

    [Header("Audio Source")]
    public AudioSource audioSource;

    [Header("Leave FX")]
    public AudioClip leaveSfx;
    [Range(0f, 1f)] public float leaveSfxVolume = 1f;

    [Header("Stay FX")]
    public AudioClip staySfx;
    [Range(0f, 1f)] public float staySfxVolume = 1f;

    [Header("Shake")]
    public CameraShake2D cameraShake;
    public float shakeDuration = 0.6f;
    public float shakeMagnitude = 0.15f;

    [Header("Timing")]
    public float stayTextReadTime = 4f;
    public float leaveTextReadTime = 2.5f;
    public float fadeTime = 1.2f;

    private PlayerClickMovement playerMovement;
    private PlayerInput playerInput;
    private bool activeEnding;

    private void Start()
    {
        FindPlayer();

        if (dialogueUI)
            dialogueUI.SetActive(false);

        if (endScreenUI)
            endScreenUI.SetActive(false);

        if (outsideExitToEnable)
            outsideExitToEnable.SetActive(false);
    }

    public override void Interact()
    {
        if (activeEnding) return;

        FindPlayer();

        if (playerMovement)
        {
            playerMovement.CancelMovement();
            playerMovement.enabled = false;
        }

        if (playerInput)
            playerInput.enabled = false;

        if (dialogueUI)
            dialogueUI.SetActive(true);

        ShowChoice();
    }

    private void ShowChoice()
    {
        dialogueText.text = greetingText;

        option1Button.gameObject.SetActive(true);
        option2Button.gameObject.SetActive(true);

        SetButtonText(option1Button, leaveButtonText);
        SetButtonText(option2Button, stayButtonText);

        option1Button.onClick.RemoveAllListeners();
        option2Button.onClick.RemoveAllListeners();

        option1Button.onClick.AddListener(ChooseLeave);
        option2Button.onClick.AddListener(ChooseStay);
    }

    private void ChooseLeave()
    {
        if (activeEnding) return;
        activeEnding = true;

        dialogueText.text = leaveText;

        option1Button.gameObject.SetActive(false);
        option2Button.gameObject.SetActive(false);

        StartCoroutine(LeaveEndingSequence());
    }

    private void ChooseStay()
    {
        if (activeEnding) return;
        activeEnding = true;

        dialogueText.text = stayText;

        option1Button.gameObject.SetActive(false);
        option2Button.gameObject.SetActive(false);

        StartCoroutine(StayEndingSequence());
    }

    private IEnumerator LeaveEndingSequence()
    {
        Play2DSound(leaveSfx, leaveSfxVolume);

        if (cameraShake)
            cameraShake.Shake(shakeDuration, shakeMagnitude);

        yield return new WaitForSeconds(leaveTextReadTime);

        if (dialogueUI)
            dialogueUI.SetActive(false);

        if (ScreenFade.Instance)
            yield return ScreenFade.Instance.FadeOut(fadeTime);

        if (endScreenUI)
            endScreenUI.SetActive(true);

        Debug.Log("ENDING: Žaidėjas pasirinko išeiti:()");
    }

    private IEnumerator StayEndingSequence()
    {
        Play2DSound(staySfx, staySfxVolume);

        if (cameraShake)
            cameraShake.Shake(shakeDuration, shakeMagnitude);

        yield return new WaitForSeconds(stayTextReadTime);

        if (wallToRemove)
            wallToRemove.SetActive(false);

        if (outsideExitToEnable)
            outsideExitToEnable.SetActive(true);

        if (dialogueUI)
            dialogueUI.SetActive(false);

        activeEnding = false;

        if (playerMovement)
            playerMovement.enabled = true;

        if (playerInput)
            playerInput.enabled = true;

        Debug.Log("ENDING PATH: Žaidėjas pasirinko likti, parodom išėjimą");
    }

    private void Play2DSound(AudioClip clip, float volume)
    {
        if (!clip) return;

        if (audioSource)
        {
            audioSource.Stop();
            audioSource.clip = clip;
            audioSource.volume = volume;
            audioSource.spatialBlend = 0f;
            audioSource.dopplerLevel = 0f;
            audioSource.Play();
        }
        else
        {
            Debug.LogWarning("[FinalGhostDialogue] Nėra prijungto garso.");
        }
    }

    private void FindPlayer()
    {
        var player = GameObject.FindGameObjectWithTag("Player");
        if (!player) return;

        playerMovement = player.GetComponent<PlayerClickMovement>();
        playerInput = player.GetComponent<PlayerInput>();
    }

    private void SetButtonText(Button button, string text)
    {
        if (!button) return;

        Text buttonText = button.GetComponentInChildren<Text>();
        if (buttonText)
            buttonText.text = text;
    }
}