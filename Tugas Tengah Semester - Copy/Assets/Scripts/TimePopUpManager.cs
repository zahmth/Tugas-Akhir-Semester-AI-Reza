
using UnityEngine;

public class TimePopupManager : MonoBehaviour
{
    public static TimePopupManager Instance;

    [Header("Popup")]
    public TimePopupEffect popupPrefab;
    public Canvas canvas;
    public Vector2 screenOffset = new Vector2(0f, 65f);

    void Awake()
    {
        Instance = this;

        if (canvas == null)
            canvas = GetComponent<Canvas>();
    }

    public void ShowPopup(Vector3 worldPosition, string message)
    {
        if (popupPrefab == null ||
            canvas == null ||
            Camera.main == null)
            return;

        Vector3 screenPoint =
            Camera.main.WorldToScreenPoint(worldPosition);

        if (screenPoint.z <= 0f)
            return;

        Camera uiCamera =
            canvas.renderMode == RenderMode.ScreenSpaceOverlay
            ? null : canvas.worldCamera;

        RectTransform canvasRect =
            canvas.GetComponent<RectTransform>();

        Vector2 localPoint;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect,
            screenPoint,
            uiCamera,
            out localPoint
        );

        TimePopupEffect popup = Instantiate(
            popupPrefab,
            canvas.transform
        );

        RectTransform popupRect =
            popup.GetComponent<RectTransform>();

        popupRect.anchoredPosition =
            localPoint + screenOffset;

        popup.SetText(message);
    }
}
