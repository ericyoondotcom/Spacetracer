using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(AudioSource))]
public class SpacetracerSourceRaytraced : MonoBehaviour
{
    [SerializeField, Min(0f)] private float volumeModifier = 1f;

    private AudioSource audioSource;
    private List<AudioRayResult> currentRays;
    private ISpatialRenderer spatialRenderer;
    private SpacetracerListener listener;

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

    private void Start()
    {
        AudioSettings.GetDSPBufferSize(out int bufferLength, out _);
        listener = SpacetracerListener.Instance;
        spatialRenderer = listener.CreateSpatialRenderer(bufferLength);
    }

    private void OnAudioFilterRead(float[] data, int channels)
    {
        if(spatialRenderer == null)
        {
            System.Array.Clear(data, 0, data.Length);
            return;
        }
        spatialRenderer.Render(data, channels);
        if(!listener.doRaytracing) return;
        for (int i = 0; i < data.Length; i++)
        {
            data[i] *= volumeModifier;
        }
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
        spatialRenderer?.SetPaths(currentRays);
    }
}
