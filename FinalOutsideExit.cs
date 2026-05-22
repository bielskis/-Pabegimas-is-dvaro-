using System.Collections;
using UnityEngine;

public class FinalOutsideExit : Interactable
{
    [Header("End Screen UI")]
    public GameObject endScreenUI;

    [Header("Ending FX")]
    public AudioClip endingSfx;
    [Range(0f, 1f)] public float volume = 1f;

    public AudioSource audioSource;

    public CameraShake2D cameraShake;
    public float shakeDuration = 0.4f;
    public float shakeMagnitude = 0.1f;

    public float fadeTime = 1.5f;

    private bool endingStarted;

    private void Start()
    {
        if (endScreenUI)
            endScreenUI.SetActive(false);
    }

    public override void Interact()
    {
        if (endingStarted) return;
        endingStarted = true;

        StartCoroutine(EndGameSequence());
    }

    private IEnumerator EndGameSequence()
    {
        if (audioSource && endingSfx)
        {
            audioSource.clip = endingSfx;
            audioSource.volume = volume;
            audioSource.Play();
        }
        else if (endingSfx)
        {
            AudioSource.PlayClipAtPoint(endingSfx, transform.position, volume);
        }

        if (cameraShake)
            cameraShake.Shake(shakeDuration, shakeMagnitude);

        yield return new WaitForSeconds(0.5f);

        if (ScreenFade.Instance)
            yield return ScreenFade.Instance.FadeOut(fadeTime);

        if (endScreenUI)
            endScreenUI.SetActive(true);

        Debug.Log("ENDING: Player escaped outside.");
    }
}