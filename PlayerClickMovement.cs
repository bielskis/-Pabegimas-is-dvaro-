using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
// šis kodas buvo dalinai sugeneruotas naudojant ChatGPT 2026-10-06
// Užklausa: Hi can you generate me a script for a 2D unity game. The script is click
//to move. The player should be able to move a character by clicking around the map instead
//of using WASD. The player object is a capsule with a rigidbody2d and he should be able to
//move towards the clicked point, stop when he gets close, the script should also allow
//interactions with interactable layer objects in UNITY.

//Rezultatas labai daug koreguotas, klijuotas iš naujo kol prieita finalinė versija, pateiktas pats pirmasis prompt
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerClickMovement : MonoBehaviour
{
    [Header("Movement")]
    [Tooltip("Žaidėjo ėjimo greitis (units/sec)")]
    public float moveSpeed = 3f;

    [Tooltip("Atstumas, kuriame laikom, kad jau pasiekė tikslą")]
    public float arriveThreshold = 0.05f;

    [Header("References")]
    [SerializeField] private Camera mainCamera;   // jei tuščia – pasiims Camera.main
    [Tooltip("Layeriai, kuriuos laikom interaktyviais (durys, daiktai ir pan.)")]
    public LayerMask interactableMask;

    private Rigidbody2D rb;

    // kur einam
    private Vector3 targetPosition;
    private bool isMoving;

    // jeigu paspaudėm ant daikto – saugom čia
    private Interactable pendingInteract;

    // optional – jeigu yra animacijų valdiklis
    private PlayerAnimationController animController;

    
    public void CancelMovement()
    {
        isMoving = false;
        pendingInteract = null;
        targetPosition = transform.position;
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        if (mainCamera == null)
            mainCamera = Camera.main;

        targetPosition = transform.position;

        // jeigu uždėsi PlayerAnimationController – jis bus panaudotas
        animController = GetComponent<PlayerAnimationController>();
    }

    private void FixedUpdate()
    {
        // jeigu niekur neeina – sustabdom animaciją ir išeinam
        if (!isMoving)
        {
            if (animController != null)
            {
                animController.isMoving = false;
                animController.moveInput = Vector2.zero;
            }
            return;
        }

        Vector2 currentPos = rb.position;
        Vector2 targetPos2D = new Vector2(targetPosition.x, targetPosition.y);

        // judėjimas link tikslo
        Vector2 newPos = Vector2.MoveTowards(
            currentPos,
            targetPos2D,
            moveSpeed * Time.fixedDeltaTime
        );

        rb.MovePosition(newPos);

        // animacijai perduodam kryptį
        if (animController != null)
        {
            Vector2 dir = (targetPos2D - currentPos).normalized;
            animController.isMoving = true;
            animController.moveInput = dir;
        }

        // ar pasiekėm?
        if (Vector2.Distance(newPos, targetPos2D) <= arriveThreshold)
        {
            isMoving = false;

            // jeigu ėjom prie daikto – dabar galima kviest Interact()
            if (pendingInteract != null)
            {
                // paprastas atstumo tikrinimas
                float dist = Vector2.Distance(newPos, pendingInteract.InteractionPoint);
                if (dist <= pendingInteract.interactRange + arriveThreshold)
                {
                    pendingInteract.Interact();
                }

                pendingInteract = null;
            }

            if (animController != null)
            {
                animController.isMoving = false;
                animController.moveInput = Vector2.zero;
            }
        }
    }

public bool debugClicks = true;   // show logs in Console

public void OnClick(InputAction.CallbackContext ctx)
{
    if (!ctx.performed) return;

    if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
    {
        if (debugClicks)
            Debug.Log("[Click] Ignored because pointer is over UI.");

        return;
    }
    
    if (mainCamera == null) return;

    Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
    Vector3 worldPos3 = mainCamera.ScreenToWorldPoint(mouseScreenPos);
    worldPos3.z = 0f;
    Vector2 worldPos = worldPos3;

    // 1) Try to find an Interactable at the click point
    Collider2D col = Physics2D.OverlapPoint(worldPos, interactableMask);
    if (debugClicks)
        Debug.Log($"[Click] worldPos={worldPos} | hit={(col ? col.name : "none")} | mask={interactableMask.value}");

    if (col != null)
    {
        pendingInteract = col.GetComponent<Interactable>();
        if (pendingInteract != null)
        {
            targetPosition = pendingInteract.InteractionPoint;
            if (debugClicks)
                Debug.Log($"[Click] Interactable: {pendingInteract.name} | walking to {targetPosition}");
        }
        else
        {
            targetPosition = worldPos3;
            if (debugClicks)
                Debug.Log($"[Click] Collider {col.name} had NO Interactable component. Walking to ground.");
        }
    }
    else
    {
        // 2) No interactable → just walk to ground
        pendingInteract = null;
        targetPosition = worldPos3;
        if (debugClicks)
            Debug.Log($"[Click] Ground move to {targetPosition}");
    }

    isMoving = true;
}

}
