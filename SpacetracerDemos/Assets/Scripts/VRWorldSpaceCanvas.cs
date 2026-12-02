using UnityEngine;

[RequireComponent(typeof(Canvas))]
public class VRWorldSpaceCanvas : MonoBehaviour
{
    [SerializeField] private Transform vrAnchor;
    [SerializeField] private float vrScale = 0.001f;
    [SerializeField] private Vector2 vrSize = new Vector2(1920f, 1080f);

    private void Awake()
    {
        if(!XRPlatform.IsVR) return;

        GetComponent<Canvas>().renderMode = RenderMode.WorldSpace;
        RectTransform rect = (RectTransform)transform;
        rect.sizeDelta = vrSize;
        rect.SetPositionAndRotation(vrAnchor.position, vrAnchor.rotation);
        rect.localScale = Vector3.one * vrScale;
    }
}
