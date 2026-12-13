using UnityEngine;
using UnityEngine.EventSystems;


public class UiDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] private RectTransform rectTransform;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private Canvas canvas;

    private Transform originalParent;
    private Vector2 originalPosition;
    private Vector3 originalScale;

    bool originalScaleSetted = false;

    private void OnEnable()
    {
        if (!canvas)
            canvas = CanvasInstance.Instance.GetCanvas;

        if (originalScaleSetted)
            return;

        originalScale = rectTransform.localScale;
        originalScaleSetted = true;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        InventoryManager.Instance.EnableDropZone(true);
        originalParent = transform.parent;
        originalPosition = rectTransform.anchoredPosition;

        canvasGroup.blocksRaycasts = false;

        transform.SetParent(canvas.transform);
        transform.SetAsLastSibling();
    }

    public void OnDrag(PointerEventData eventData)
    {
        rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        Debug.Log(
        eventData.pointerCurrentRaycast.gameObject != null
            ? $"Raycast hit: {eventData.pointerCurrentRaycast.gameObject.name}"
            : "Raycast hit NOTHING"
        );

        ResetIconPosition();
    }

    public void ResetIconPosition()
    {
        canvasGroup.blocksRaycasts = true;

        if (transform.parent == canvas.transform)
        {
            transform.SetParent(originalParent);
            rectTransform.anchoredPosition = originalPosition;
            rectTransform.localScale = originalScale;
            Debug.Log("Orriginal scale: " + originalScale);
        }

        InventoryManager.Instance.EnableDropZone(false);
    }
}
