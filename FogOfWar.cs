using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// šis kodas buvo dalinai sugeneruotas naudojant ChatGPT 2026-11-05
// Užklausa: generate me a script for a fog of war, which will hide
//some rooms in complete darkness. the fog should be removed after solving
//certain puzzle or unlocking doors, the fog should smoothly fade out, make
//sure to make it so the script supports parent objects cause the fog is layered.
//Add a small idle pulse animation while the fog is active, the fog should also work
//with our GameState flags and not respawn after loading scenes. 
//Rezultatas dalinai koreguotas
public class FogOfWar : MonoBehaviour
{
    [Header("Reveal")]
    public float fadeTime = 0.35f;
    public bool disableAfterReveal = true;

    [Header("Idle FX")]
    public bool idlePulse = true;
    public float pulseSpeed = 0.3f;
    public float pulseAmount = 0.02f;

    [Header("Cross-Scene Auto Reveal")]
    [Tooltip("If this GameState flag is set, the fog reveals instantly on scene load.")]
    public string revealIfFlagSet = "";

    private bool revealed = false;
    private readonly List<SpriteRenderer> renderers = new List<SpriteRenderer>();
    private Vector3 baseScale;
    private Coroutine fadeRoutine;

    private void Awake()
    {
        renderers.Clear();

        // Finds SpriteRenderers on this object AND all children.
        // This works for both single-sprite fogs and layered fog parent objects.
        GetComponentsInChildren<SpriteRenderer>(true, renderers);

        baseScale = transform.localScale;
    }

    private void Start()
    {
        if (!string.IsNullOrEmpty(revealIfFlagSet) &&
            GameState.I != null &&
            GameState.I.HasFlag(revealIfFlagSet))
        {
            RevealInstant();
        }
        else
        {
            ResetVisible();
        }
    }

    private void Update()
    {
        if (!revealed && idlePulse)
        {
            float s = 1f + Mathf.Sin(Time.time * 2f * Mathf.PI * pulseSpeed) * pulseAmount;
            transform.localScale = baseScale * s;
        }
    }

    public void ResetVisible()
    {
        if (fadeRoutine != null)
        {
            StopCoroutine(fadeRoutine);
            fadeRoutine = null;
        }

        revealed = false;
        transform.localScale = baseScale;

        if (!gameObject.activeSelf)
            gameObject.SetActive(true);

        foreach (var r in renderers)
        {
            if (!r) continue;

            var c = r.color;
            c.a = 1f;
            r.color = c;
        }
    }

    public void Reveal()
    {
        if (revealed) return;

        if (fadeRoutine != null)
            StopCoroutine(fadeRoutine);

        fadeRoutine = StartCoroutine(CoFadeOut());
    }

    public void RevealInstant()
    {
        if (fadeRoutine != null)
        {
            StopCoroutine(fadeRoutine);
            fadeRoutine = null;
        }

        transform.localScale = baseScale;

        foreach (var r in renderers)
        {
            if (!r) continue;

            var c = r.color;
            c.a = 0f;
            r.color = c;
        }

        revealed = true;

        if (disableAfterReveal)
            gameObject.SetActive(false);
    }

    private IEnumerator CoFadeOut()
    {
        revealed = true;
        transform.localScale = baseScale;

        float t = 0f;
        var starts = new List<float>(renderers.Count);

        foreach (var r in renderers)
            starts.Add(r ? r.color.a : 1f);

        while (t < fadeTime)
        {
            t += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(t / fadeTime);

            for (int i = 0; i < renderers.Count; i++)
            {
                var r = renderers[i];
                if (!r) continue;

                var c = r.color;
                c.a = Mathf.Lerp(starts[i], 0f, k);
                r.color = c;
            }

            yield return null;
        }

        foreach (var r in renderers)
        {
            if (!r) continue;

            var c = r.color;
            c.a = 0f;
            r.color = c;
        }

        fadeRoutine = null;

        if (disableAfterReveal)
            gameObject.SetActive(false);
    }
}