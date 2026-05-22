using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
// šis kodas buvo dalinai sugeneruotas naudojant ChatGPT 2026-11-05
// Užklausa: now make me a script for the whole zooming in part, when the
//player clicks on the painting it should smoothly open in fullscreen. While
//the painting is open the player movement should be turned off. Clicking
//outside the painting should close the UI. Add fade animations and also
//make it exitable by ESC key as a fail safe.
//Rezultatas daug koreguotas kol prieita finalinė versija
public class PaintingZoomUI : MonoBehaviour
{
    public static PaintingZoomUI Instance;

    [Header("References")]
    [SerializeField] private CanvasGroup cg;         // užsklanda ir kontentas
    [SerializeField] private Image dimImage;         // full screen užtemimas
    [SerializeField] private Image paintingImage;    // priartintas paveikslas
    [SerializeField] private RectTransform content;  // didinimas
    [SerializeField] private Button closeButton;     // išjungimas

    [Header("Timings")]
    public float fadeTime = 0.18f;
    public float popScale = 1.05f;
    public float popTime = 0.12f;
    public float closeArmDelay = 0.12f;

    [Header("SFX")]
    public AudioClip sfxOpen;
    public AudioClip sfxClose;
    [Range(0,1)] public float sfxVolume = 0.9f;

    bool isOpen = false;
    bool closeArmed = false;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;

        if (!cg)
        {
            cg = GetComponent<CanvasGroup>();
            if (!cg) cg = GetComponentInChildren<CanvasGroup>(true);
        }
        if (!cg) Debug.LogError("[PaintingZoomUI] No CanvasGroup found/assigned.");

        if (!paintingImage) Debug.LogWarning("[PaintingZoomUI] paintingImage not assigned.");
        if (!content)       Debug.LogWarning("[PaintingZoomUI] content not assigned.");

        if (closeButton) closeButton.onClick.AddListener(Close);

        var dimBtn = dimImage ? dimImage.GetComponent<Button>() : null;
        if (dimBtn) dimBtn.onClick.AddListener(CloseIfArmed);

        // Start hidden
        if (cg)
        {
            cg.alpha = 0f;
            cg.interactable = cg.blocksRaycasts = false;
        }
        if (content) content.localScale = Vector3.one;

        gameObject.SetActive(true);
        Debug.Log("[PaintingZoomUI] Awake OK. Alpha set to 0.");
    }

    public static PaintingZoomUI Get()
    {
        if (Instance == null) Instance = FindObjectOfType<PaintingZoomUI>(true);
        return Instance;
    }

    void Update()
    {
        if (!isOpen) return;
        if (closeArmed && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            Close();
    }

    public void Show(Sprite largeSprite)
    {
        Debug.Log("[PaintingZoomUI] Show called.");
        if (isOpen) { Debug.Log("[PaintingZoomUI] Already open, ignoring."); return; }
        if (!largeSprite) { Debug.LogWarning("[PaintingZoomUI] No sprite passed to Show."); return; }
        if (!cg) { Debug.LogError("[PaintingZoomUI] No CanvasGroup; cannot show."); return; }

        if (paintingImage)
        {
            paintingImage.sprite = largeSprite;
            paintingImage.preserveAspect = true;
        }

        StartCoroutine(CoOpen());
    }

    public void Close()        { if (isOpen && closeArmed) StartCoroutine(CoClose()); }
    public void CloseIfArmed() { if (isOpen && closeArmed) StartCoroutine(CoClose()); }

    IEnumerator CoOpen()
    {
        isOpen = true;
        closeArmed = false;

        var player = GameObject.FindGameObjectWithTag("Player");
        var input = player ? player.GetComponent<PlayerInput>() : null;
        if (input) input.enabled = false;

        if (sfxOpen) AudioSource.PlayClipAtPoint(sfxOpen, Vector3.zero, sfxVolume);

        cg.blocksRaycasts = cg.interactable = true;

        float t = 0f;
        Vector3 start = Vector3.one * 0.95f;
        Vector3 end   = Vector3.one * popScale;
        if (content) content.localScale = start;

        while (t < fadeTime)
        {
            t += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(t / fadeTime);
            cg.alpha = Mathf.Lerp(0f, 1f, k);

            float sp = Mathf.Clamp01(t / popTime);
            if (content) content.localScale = Vector3.Lerp(start, end, sp);

            yield return null;
        }
        cg.alpha = 1f;
        if (content) content.localScale = Vector3.one;

        Debug.Log("[PaintingZoomUI] Opened. Alpha=1");
        yield return new WaitForSecondsRealtime(closeArmDelay);
        closeArmed = true;
    }

    IEnumerator CoClose()
    {
        if (sfxClose) AudioSource.PlayClipAtPoint(sfxClose, Vector3.zero, sfxVolume);
        closeArmed = false;

        float t = 0f;
        Vector3 start = Vector3.one;
        Vector3 end   = Vector3.one * 0.97f;

        while (t < fadeTime)
        {
            t += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(t / fadeTime);
            cg.alpha = Mathf.Lerp(1f, 0f, k);
            if (content) content.localScale = Vector3.Lerp(start, end, k);
            yield return null;
        }

        cg.alpha = 0f;
        cg.blocksRaycasts = cg.interactable = false;

        var player = GameObject.FindGameObjectWithTag("Player");
        var input = player ? player.GetComponent<PlayerInput>() : null;
        if (input) input.enabled = true;

        isOpen = false;
        Debug.Log("[PaintingZoomUI] Closed. Alpha=0");
    }
}
