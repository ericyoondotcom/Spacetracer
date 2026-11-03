using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(AudioSource))]
public class SpacetracerSourceRaytraced : MonoBehaviour
{
    private AudioSource audioSource;
    private List<AudioRayResult> currentRays;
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

    private void Start()
    {
        AudioSettings.GetDSPBufferSize(out int bufferLength, out _);
        spatialRenderer = SpacetracerListener.Instance.CreateSpatialRenderer(bufferLength);
    }

    private void OnAudioFilterRead(float[] data, int channels)
    {
        spatialRenderer?.Render(data, channels);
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
