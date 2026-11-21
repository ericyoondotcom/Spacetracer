using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SpacetracerStatusLabel : MonoBehaviour
{
    private const string OnText = "Spacetracer <color=#76B900>ON</color>";
    private const string OffText = "Spacetracer OFF";

    [SerializeField] private float fontSize = 96f;
    [SerializeField] private float topMargin = 40f;

    private TextMeshProUGUI label;

    private void Awake()
    {
        GameObject canvasObject = new GameObject("SpacetracerStatusCanvas", typeof(Canvas), typeof(CanvasScaler));
        canvasObject.transform.SetParent(transform, false);
        canvasObject.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);

        GameObject labelObject = new GameObject("Label", typeof(RectTransform));
        labelObject.transform.SetParent(canvasObject.transform, false);
        label = labelObject.AddComponent<TextMeshProUGUI>();
        label.fontSize = fontSize;
        label.fontStyle = FontStyles.Bold | FontStyles.Italic;
        label.alignment = TextAlignmentOptions.Top;
        label.color = Color.white;
        label.outlineWidth = 0.25f;
        label.outlineColor = Color.black;
        label.raycastTarget = false;

        RectTransform rect = label.rectTransform;
        rect.anchorMin = new Vector2(0.5f, 1f);
        rect.anchorMax = new Vector2(0.5f, 1f);
        rect.pivot = new Vector2(0.5f, 1f);
        rect.anchoredPosition = new Vector2(0f, -topMargin);
        rect.sizeDelta = new Vector2(1600f, fontSize * 1.5f);
    }

    private void Update()
    {
        bool isOn = GameStateManager.Instance != null && GameStateManager.Instance.IsSpacetracerEnabled;
        label.text = isOn ? OnText : OffText;
    }
}
