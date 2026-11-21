using UnityEngine;

[CreateAssetMenu(menuName = "Spacetracer/Acoustic Material")]
public class SpacetracerMaterial : ScriptableObject
{
    static readonly AcousticBand DefaultBand = new AcousticBand(0.625f, 0f, 2f / 3f);

    [SerializeField]
    AcousticBand band125Hz = DefaultBand;
    [SerializeField]
    AcousticBand band250Hz = DefaultBand;
    [SerializeField]
    AcousticBand band500Hz = DefaultBand;
    [SerializeField]
    AcousticBand band1000Hz = DefaultBand;
    [SerializeField]
    AcousticBand band2000Hz = DefaultBand;
    [SerializeField]
    AcousticBand band4000Hz = DefaultBand;

    public BandGains TransmissionGains { get; private set; }
    public BandGains ScatterGains { get; private set; }
    public BandGains ReflectionGains { get; private set; }
    public bool IsTransmissive { get; private set; }

    private void OnEnable()
    {
        CacheGains();
    }

    private void OnValidate()
    {
        CacheGains();
    }

    void CacheGains()
    {
        AcousticBand[] bands = { band125Hz, band250Hz, band500Hz, band1000Hz, band2000Hz, band4000Hz };
        BandGains transmission = default;
        BandGains scatter = default;
        BandGains reflection = default;

        for(int b = 0; b < AcousticBands.Count; b++)
        {
            float remaining = 1f - bands[b].Absorption;
            transmission[b] = remaining * bands[b].Transmission;
            remaining -= transmission[b];
            scatter[b] = remaining * bands[b].Scattering;
            reflection[b] = remaining - scatter[b];
        }

        TransmissionGains = transmission;
        ScatterGains = scatter;
        ReflectionGains = reflection;
        IsTransmissive = transmission.Sum() > 0f;
    }
}

[System.Serializable]
public struct AcousticBand
{
    [SerializeField]
    [Range(0f, 1f)]
    [Tooltip("Share of incoming energy that is absorbed")]
    float absorption;
    [SerializeField]
    [Range(0f, 1f)]
    [Tooltip("Share of the non-absorbed energy that passes through the surface")]
    float transmission;
    [SerializeField]
    [Range(0f, 1f)]
    [Tooltip("Share of the bounced energy that scatters diffusely; the rest reflects like a mirror")]
    float scattering;

    public AcousticBand(float absorption, float transmission, float scattering)
    {
        this.absorption = absorption;
        this.transmission = transmission;
        this.scattering = scattering;
    }

    public float Absorption => absorption;
    public float Transmission => transmission;
    public float Scattering => scattering;
}
