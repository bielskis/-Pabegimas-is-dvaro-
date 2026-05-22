using System.Collections;
using UnityEngine;

public class CameraShake2D : MonoBehaviour
{
    private Coroutine shakeRoutine;
    private Vector3 originalLocalPos;

    private void Awake()
    {
        originalLocalPos = transform.localPosition;
    }

    public void Shake(float duration, float magnitude)
    {
        if (shakeRoutine != null)
            StopCoroutine(shakeRoutine);

        shakeRoutine = StartCoroutine(CoShake(duration, magnitude));
    }

    private IEnumerator CoShake(float duration, float magnitude)
    {
        originalLocalPos = transform.localPosition;

        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;

            float offsetX = Random.Range(-1f, 1f) * magnitude;
            float offsetY = Random.Range(-1f, 1f) * magnitude;

            transform.localPosition = originalLocalPos + new Vector3(offsetX, offsetY, 0f);
            yield return null;
        }

        transform.localPosition = originalLocalPos;
        shakeRoutine = null;
    }
}