using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonGlow : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public float scaleFactor = 1.1f;   // How much bigger it gets
    public float duration = 0.15f;     // How long the animation lasts

    private Vector3 originalScale;
    private Coroutine scaleCoroutine;

    bool originalScaleSetted = false;

    void Start()
    {
        originalScale = transform.localScale;
        originalScaleSetted = true;
    }

    public virtual void OnPointerEnter(PointerEventData eventData)
    {
        // Stop any running animation and start growing
        if (scaleCoroutine != null) StopCoroutine(scaleCoroutine);
        scaleCoroutine = StartCoroutine(ScaleTo(originalScale * scaleFactor));
    }

    public virtual void OnPointerExit(PointerEventData eventData)
    {
        // Stop any running animation and return to normal
        if (scaleCoroutine != null) StopCoroutine(scaleCoroutine);
        scaleCoroutine = StartCoroutine(ScaleTo(originalScale));
    }

    private IEnumerator ScaleTo(Vector3 targetScale)
    {
        Vector3 startScale = transform.localScale;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime; // unscaled = still works when game is paused
            float t = elapsed / duration;
            transform.localScale = Vector3.Lerp(startScale, targetScale, t);
            yield return null;
        }

        transform.localScale = targetScale;
    }
}
