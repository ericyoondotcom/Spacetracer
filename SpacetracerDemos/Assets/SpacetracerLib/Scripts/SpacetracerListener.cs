using UnityEngine;

[RequireComponent(typeof(AudioListener))]
[DefaultExecutionOrder(-67)]
public class SpacetracerListener : MonoBehaviour
{
    public static SpacetracerListener Instance { get; private set; }

    [SerializeField]
    SpacetracerRenderingMethod renderingMethod;
    [SerializeField]
    HrtfData hrtf;
    [SerializeField]
    int maxRaytracerBounces = 3;
    [SerializeField]
    float maxRaytracerDistance = 10f;
    [SerializeField]
    int rayResolution = 20;
    [SerializeField]
    float rayAmplitudeModifier = 5f;
    [SerializeField]
    float directPathAmplitudeModifier = 0.5f;
    [SerializeField]
    [Range(0.01f, 1f)]
    float irSmoothing = 0.15f;
    [SerializeField]
    [Tooltip("Used for any collider without a SpacetracerSurface")]
    SpacetracerMaterial defaultMaterial;

    public bool useDelay = true;
    public bool useHrtf = true;
    public bool doRaytracing = true;


    [SerializeField]
    [Tooltip("If listener is very close to audio source it will be very loud, we need to bound this")]
    float minListenerDistance = 0.05f;
    
    private AudioListener audioListener;
    private AudioRaytracer audioRaytracer;

    public HrtfData HrtfData => hrtf;
    public SpacetracerRenderingMethod RenderingMethod => renderingMethod;
    public float MinListenerDistance => minListenerDistance;
    public float RayAmplitudeModifier => rayAmplitudeModifier;
    public float DirectPathAmplitudeModifier => directPathAmplitudeModifier;
    public float IrSmoothing => irSmoothing;
    public AudioRaytracer AudioRaytracer => audioRaytracer;

    private void Awake()
    {
        if(Instance != null)
        {
            Debug.LogWarning("Multiple instances of SpacetracerListener detected! Destroying duplicate");
            Destroy(this);
            return;
        }
        Instance = this;

        audioListener = GetComponent<AudioListener>();
        if(defaultMaterial == null)
        {
            defaultMaterial = ScriptableObject.CreateInstance<SpacetracerMaterial>();
        }
        audioRaytracer = new AudioRaytracer(maxRaytracerBounces, maxRaytracerDistance, rayResolution, defaultMaterial);
    }

    private void Update()
    {
        audioRaytracer.RunRaytrace(transform);
    }

    public ISpatialRenderer CreateSpatialRenderer(int chunkLength)
    {
        switch(renderingMethod)
        {
            case SpacetracerRenderingMethod.HeadphonesBinaural:
                return new BinauralHeadphonesRenderer(chunkLength);
            default:
                Debug.LogError("Unsupported rendering method");
                return null;
        }
    }
}
