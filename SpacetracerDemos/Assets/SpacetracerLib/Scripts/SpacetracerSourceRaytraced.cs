using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(AudioSource))]
public class SpacetracerSourceRaytraced : MonoBehaviour
{
    private AudioSource audioSource;

    private bool listenerActive = false;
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

    private void OnEnable()
    {
        if(SpacetracerListener.Instance == null) return;
        if(SpacetracerListener.Instance.AudioRaytracer == null) return;
        SpacetracerListener.Instance.AudioRaytracer.RegisterSource(this);
    }

    private void Update()
    {
        listenerActive = SpacetracerListener.Instance != null;
        if(!listenerActive) return;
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

        foreach(AudioRayResult ray in currentRays)
        {
            for(int i = 0; i < data.Length / channels; i++)
            {
                // process mono signal as average of L and R
                monoUnfiltered[i] = 0.5f * (data[i * channels] + data[i * channels + 1]);

                // Apply inverse linear rolloff
                float gain = 1.0f / Mathf.Max(ray.cumulativeDistance, listener.MinListenerDistance);
                monoUnfiltered[i] *= gain;
            }
            spatialRenderer.IngestDirectionalChunk(monoUnfiltered, ray.directionFromHead);
        }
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

    public void OnAllRaysAdded()
    {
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
