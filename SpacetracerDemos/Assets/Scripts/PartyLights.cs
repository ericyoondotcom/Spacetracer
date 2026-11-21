using UnityEngine;

[RequireComponent(typeof(Light))]
public class PartyLights : MonoBehaviour
{
    private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

    [SerializeField] private float cyclesPerSecond = 0.25f;
    [SerializeField, Range(0f, 1f)] private float saturation = 1f;
    [SerializeField, Range(0f, 1f)] private float value = 1f;

    private Light partyLight;
    private Material meshMaterial;
    private float emissionIntensity;

    private void Awake()
    {
        partyLight = GetComponent<Light>();
        if(TryGetComponent(out Renderer meshRenderer))
        {
            meshMaterial = meshRenderer.material;
            emissionIntensity = meshMaterial.GetColor(EmissionColorId).maxColorComponent;
        }
    }

    private void Update()
    {
        float hue = Mathf.Repeat(Time.time * cyclesPerSecond, 1f);
        Color color = Color.HSVToRGB(hue, saturation, value);
        partyLight.color = color;

        if(meshMaterial != null)
        {
            meshMaterial.color = color;
            meshMaterial.SetColor(EmissionColorId, Color.HSVToRGB(hue, saturation, 1f) * emissionIntensity);
        }
    }
}
