using UnityEngine;

[RequireComponent(typeof(Light))]
public class FlashlightConeBroadcaster : MonoBehaviour
{
    private static readonly int PositionId = Shader.PropertyToID("_FlashlightPosition");
    private static readonly int DirectionId = Shader.PropertyToID("_FlashlightDirection");
    private static readonly int RangeId = Shader.PropertyToID("_FlashlightRange");
    private static readonly int CosOuterId = Shader.PropertyToID("_FlashlightCosOuter");

    private Light spotLight;

    private void Awake()
    {
        spotLight = GetComponent<Light>();
    }

    private void LateUpdate()
    {
        Shader.SetGlobalVector(PositionId, transform.position);
        Shader.SetGlobalVector(DirectionId, transform.forward);
        Shader.SetGlobalFloat(RangeId, spotLight.enabled ? spotLight.range : 0f);
        Shader.SetGlobalFloat(CosOuterId, Mathf.Cos(spotLight.spotAngle * 0.5f * Mathf.Deg2Rad));    }

    private void OnDisable()
    {
        Shader.SetGlobalFloat(RangeId, 0f);
    }
}
