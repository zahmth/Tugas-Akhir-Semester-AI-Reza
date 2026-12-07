
using UnityEngine;
using TMPro;

[RequireComponent(typeof(TMP_Text))]
public class TimePopupEffect : MonoBehaviour
{
    public float lifetime = 1f;
    public float riseSpeed = 100f;

    private TMP_Text popupText;
    private RectTransform rect;
    private Color originalColor;
    private float elapsed;

    void Awake()
    {
        popupText = GetComponent<TMP_Text>();
        rect = GetComponent<RectTransform>();
        originalColor = popupText.color;
    }

    public void SetText(string message)
    {
        popupText.text = message;
    }

    void Update()
    {
        elapsed += Time.unscaledDeltaTime;

        rect.anchoredPosition +=
            Vector2.up * riseSpeed * Time.unscaledDeltaTime;

        float progress = Mathf.Clamp01(elapsed / lifetime);

        Color color = originalColor;
        color.a = 1f - progress;
        popupText.color = color;

        if (elapsed >= lifetime)
            Destroy(gameObject);
    }
}
