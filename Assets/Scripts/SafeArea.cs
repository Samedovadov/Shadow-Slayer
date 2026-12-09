using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class SafeArea : MonoBehaviour
{
    private RectTransform panel;
    private RectTransform parent;
    private Canvas canvas;
    private Rect lastSafeArea;
    private Rect lastCanvasRect;
    private Rect lastParentRect;
    private bool applied;

    private void OnEnable()
    {
        panel = (RectTransform)transform;
        parent = panel.parent as RectTransform;
        canvas = GetComponentInParent<Canvas>()?.rootCanvas;
        applied = false;
        Apply();
    }

    private void LateUpdate()
    {
        Apply();
    }

    private void Apply()
    {
        if (canvas == null || parent == null)
            return;

        Rect safe = Screen.safeArea;
        Rect viewport = canvas.pixelRect;
        Rect bounds = parent.rect;

        if (viewport.width <= 0f || viewport.height <= 0f || bounds.width <= 0f || bounds.height <= 0f)
            return;

        if (applied && safe == lastSafeArea && viewport == lastCanvasRect && bounds == lastParentRect)
            return;

        Vector2 min = Vector2.Max(safe.min, viewport.min);
        Vector2 max = Vector2.Min(safe.max, viewport.max);
        if (max.x <= min.x || max.y <= min.y)
        {
            min = viewport.min;
            max = viewport.max;
        }

        Camera uiCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, min, uiCamera, out Vector2 localMin) ||
            !RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, max, uiCamera, out Vector2 localMax))
            return;

        panel.anchorMin = new Vector2(
            Mathf.InverseLerp(bounds.xMin, bounds.xMax, localMin.x),
            Mathf.InverseLerp(bounds.yMin, bounds.yMax, localMin.y));
        panel.anchorMax = new Vector2(
            Mathf.InverseLerp(bounds.xMin, bounds.xMax, localMax.x),
            Mathf.InverseLerp(bounds.yMin, bounds.yMax, localMax.y));
        panel.offsetMin = Vector2.zero;
        panel.offsetMax = Vector2.zero;

        lastSafeArea = safe;
        lastCanvasRect = viewport;
        lastParentRect = bounds;
        applied = true;
    }
}
