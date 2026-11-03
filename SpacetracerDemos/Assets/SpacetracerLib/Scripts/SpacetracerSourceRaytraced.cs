using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SpacetracerSourceRaytraced : MonoBehaviour
{
    private AudioSource audioSource;

    private bool listenerActive = false;
    // Direction the audio is coming from, *relative to the player's phyiscal head*
    private Vector3 localDirection;
    private List<AudioRayResult> currentRays;

    // Buffers (so we don't have to allocate them in OnAudioFilterRead)
    float[] monoUnfiltered;
    int chunkLength;

    private ISpatialRenderer spatialRenderer;

    private void Awake()
    {
        currentRays = new List<AudioRayResult>();
        audioSource = GetComponent<AudioSource>();
        audioSource.spatialBlend = 0;
    }

    private void Update()
    {
        listenerActive = SpacetracerListener.Instance != null;
        if(!listenerActive) return;

        // We can't access scene tree during audio thread,
        // so we have to copy values to local variables here

        Transform listenerTransform = SpacetracerListener.Instance.transform;
        localDirection = listenerTransform.InverseTransformDirection(transform.position - listenerTransform.position);
    }

    // Data is interleaved like [sample1_channel1, sample1_channel2, sample2_channel1, sample2_channel2, ...]
    private void OnAudioFilterRead(float[] data, int channels)
    {
        SpacetracerListener listener = SpacetracerListener.Instance;
        if(listener == null || listener.HrtfData == null) return;

        int newChunkLength = data.Length / channels;
        if(newChunkLength != chunkLength)
        {
            chunkLength = newChunkLength;
            monoUnfiltered = new float[chunkLength];
            spatialRenderer = CreateSpatialRenderer(listener.RenderingMethod);
        }
        if(spatialRenderer == null) return;

        for(int i = 0; i < data.Length / channels; i++)
        {
            // process mono signal as average of L and R
            monoUnfiltered[i] = 0.5f * (data[i * channels] + data[i * channels + 1]);

            // Apply inverse linear rolloff
            // this is NOT inverse square, since we are dealing with amplitude, not intensity
            float distance = localDirection.magnitude;
            float gain = 1.0f / Mathf.Max(distance, listener.MinListenerDistance);
            monoUnfiltered[i] *= gain;
        }

        spatialRenderer.IngestDirectionalChunk(monoUnfiltered, localDirection);
        spatialRenderer.QueryBuffer(data, channels);
    }

    public void ClearRaySet()
    {
        currentRays.Clear();
    }

    public void AddRayResult(AudioRayResult rayResult)
    {
        currentRays.Add(rayResult);
    }

    private ISpatialRenderer CreateSpatialRenderer(SpacetracerRenderingMethod renderingMethod)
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
