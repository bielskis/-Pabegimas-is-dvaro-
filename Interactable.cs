using UnityEngine;

public abstract class Interactable : MonoBehaviour
{
    [Header("Interaction")]
    [Tooltip("Interaction atstumas")]
    public float interactRange = 0.25f;

    public Vector2 interactionOffset = Vector2.zero;

    public Vector2 InteractionPoint => (Vector2)transform.position + interactionOffset;

    public virtual void Interact() { }
    
}
