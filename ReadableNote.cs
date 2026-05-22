using System.Collections;
using UnityEngine;
using TMPro;

public class ReadableNote : Interactable
{
    public GameObject notePanel;
    public TMP_Text noteText;

    [TextArea(3, 8)]
    public string message = "The princess loved her flowers.";

    public float displayTime = 4f;

    public AudioClip readSfx;
    [Range(0f, 1f)] public float volume = 0.8f;

    private Coroutine hideRoutine;

    public override void Interact()
    {
        if (notePanel)
            notePanel.SetActive(true);

        if (noteText)
            noteText.text = message;

        if (readSfx)
            AudioSource.PlayClipAtPoint(readSfx, transform.position, volume);

        if (hideRoutine != null)
            StopCoroutine(hideRoutine);

        hideRoutine = StartCoroutine(HideAfterDelay());
    }

    private IEnumerator HideAfterDelay()
    {
        yield return new WaitForSeconds(displayTime);

        if (notePanel)
            notePanel.SetActive(false);

        hideRoutine = null;
    }
}