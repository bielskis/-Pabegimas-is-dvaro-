using UnityEngine;

public class NoteItem : Interactable
{
    public string noteText = "blablabla";

    public override void Interact()
    {
        Debug.Log($"NOTE: {noteText}");
    }
}
