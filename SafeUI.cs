using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
// šis kodas buvo dalinai sugeneruotas naudojant ChatGPT 2026-11-06
// Užklausa: now generate me a script for the whole zoomed in safe UI thing. It
//needs to have 3 number code on it, with buttons that can increase or decrease
//the number value, the numbers should go from 0 to 9. add sfx on success and fail, add
//buttons to close the safe and to try to unlock it, add sfx when pressing number
//buttons, disable player movement when opened.
//Rezultatas daug koreguotas ir keistas žaidimo eigoje

public class SafeUI : MonoBehaviour
{
    public static SafeUI Instance;

    [Header("Refs")]
    public CanvasGroup cg;
    public Text txtA; public Button upA; public Button dnA;
    public Text txtB; public Button upB; public Button dnB;
    public Text txtC; public Button upC; public Button dnC;
    public Button btnConfirm;
    public Button btnClose;

    [Header("FX")]
    public float fadeTime = 0.18f;

    [Header("SFX")]
    public AudioClip sfxTick;
    public AudioClip sfxSuccess;
    public AudioClip sfxFail;
    [Range(0,1)] public float sfxVol = 0.9f;

    int a, b, c;
    int tA, tB, tC;
    bool open;
    bool closeArmed;
    Action<bool> onClose;

    void Awake()
    {
        Instance = this;
        if (!cg) cg = GetComponent<CanvasGroup>();

        if (upA) upA.onClick.AddListener(() => SetA(a+1));
        if (dnA) dnA.onClick.AddListener(() => SetA(a-1));
        if (upB) upB.onClick.AddListener(() => SetB(b+1));
        if (dnB) dnB.onClick.AddListener(() => SetB(b-1));
        if (upC) upC.onClick.AddListener(() => SetC(c+1));
        if (dnC) dnC.onClick.AddListener(() => SetC(c-1));

        if (btnConfirm) btnConfirm.onClick.AddListener(Confirm);
        if (btnClose)   btnClose.onClick.AddListener(() => Close(false));

        cg.alpha = 0; cg.interactable = cg.blocksRaycasts = false;
        UpdateTexts();
    }

    void Update()
    {
        if (open && closeArmed && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            Close(false);
    }

    void SetA(int v){ a=(v%10+10)%10; UpdateTexts(); if (sfxTick) AudioSource.PlayClipAtPoint(sfxTick, Vector3.zero, sfxVol); }
    void SetB(int v){ b=(v%10+10)%10; UpdateTexts(); if (sfxTick) AudioSource.PlayClipAtPoint(sfxTick, Vector3.zero, sfxVol); }
    void SetC(int v){ c=(v%10+10)%10; UpdateTexts(); if (sfxTick) AudioSource.PlayClipAtPoint(sfxTick, Vector3.zero, sfxVol); }

    void UpdateTexts(){ if (txtA) txtA.text=a.ToString(); if (txtB) txtB.text=b.ToString(); if (txtC) txtC.text=c.ToString(); }

    public void Show(int targetA, int targetB, int targetC, Action<bool> onCloseCb=null, int startA=0, int startB=0, int startC=0)
    {
        if (open) return;
        tA=targetA; tB=targetB; tC=targetC;
        a=startA; b=startB; c=startC; UpdateTexts();
        onClose = onCloseCb;
        StartCoroutine(CoOpen());
    }

    IEnumerator CoOpen()
    {
        open = true; closeArmed = false;

        var player = GameObject.FindGameObjectWithTag("Player");
        var input  = player ? player.GetComponent<PlayerInput>() : null;
        if (input) input.enabled = false;

        float t=0; cg.blocksRaycasts = cg.interactable = true;
        while (t < fadeTime){ t += Time.unscaledDeltaTime; cg.alpha=Mathf.Lerp(0,1,t/fadeTime); yield return null; }
        cg.alpha = 1;
        yield return new WaitForSecondsRealtime(0.1f);
        closeArmed = true;
    }

    void Confirm()
    {
        bool ok = (a==tA && b==tB && c==tC);
        if (ok) { if (sfxSuccess) AudioSource.PlayClipAtPoint(sfxSuccess, Vector3.zero, sfxVol); }
        else    { if (sfxFail)    AudioSource.PlayClipAtPoint(sfxFail,    Vector3.zero, sfxVol); }
        Close(ok);
    }

    public void Close(bool solved)
    {
        if (!open) return;
        StartCoroutine(CoClose(solved));
    }

    IEnumerator CoClose(bool solved)
    {
        closeArmed = false;
        float t=0;
        while (t < fadeTime){ t += Time.unscaledDeltaTime; cg.alpha=Mathf.Lerp(1,0,t/fadeTime); yield return null; }
        cg.alpha = 0; cg.blocksRaycasts = cg.interactable = false;

        var player = GameObject.FindGameObjectWithTag("Player");
        var input  = player ? player.GetComponent<PlayerInput>() : null;
        if (input) input.enabled = true;

        open = false;
        onClose?.Invoke(solved);
        onClose = null;
    }
}
