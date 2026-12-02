using UnityEngine;
using UnityEngine.UI;

public class FlashlightBatteryMeter : MonoBehaviour
{
    [SerializeField]
    Flashlight flashlight;
    [SerializeField]
    Image fill;
    [SerializeField]
    Color emptyColor = new Color(0.9f, 0.15f, 0.1f);
    [SerializeField]
    Color fullColor = new Color(0.3f, 0.9f, 0.3f);

    private void LateUpdate()
    {
        float battery = flashlight.Battery;
        fill.rectTransform.anchorMax = new Vector2(battery, 1f);
        fill.color = Color.Lerp(emptyColor, fullColor, battery);
    }
}
