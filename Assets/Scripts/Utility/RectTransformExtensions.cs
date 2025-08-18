using UnityEngine;

public static class RectTransformExtensions
{
    public static void SetAnchorXMax(this RectTransform rectTransform, float xMax)
    {
        Vector2 anchorMax = rectTransform.anchorMax;
        anchorMax.x = xMax;
        rectTransform.anchorMax = anchorMax;
    }
}