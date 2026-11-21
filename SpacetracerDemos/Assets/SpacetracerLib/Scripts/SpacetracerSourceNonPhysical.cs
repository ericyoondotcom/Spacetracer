using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(AudioSource))]
public class SpacetracerSourceNonPhysical : MonoBehaviour
{
    private AudioSource audioSource;
    private List<AudioRayResult> directPath = new List<AudioRayResult>(1);
    private ISpatialRenderer spatialRenderer;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.spatialBlend = 0;
    }

    private void Start()
    {
        AudioSettings.GetDSPBufferSize(out int bufferLength, out _);
        spatialRenderer = SpacetracerListener.Instance.CreateSpatialRenderer(bufferLength);
    }

    private void Update()
    {
        SpacetracerListener listener = SpacetracerListener.Instance;
        if(listener == null || spatialRenderer == null) return;

        Transform listenerTransform = listener.transform;
        Vector3 localDirection = listenerTransform.InverseTransformDirection(transform.position - listenerTransform.position);

        directPath.Clear();
        directPath.Add(new AudioRayResult
        {
            directionFromHead = localDirection,
            cumulativeDistance = localDirection.magnitude,
            amplitudeModifier = BandGains.One,
            isDirect = true
        });
        spatialRenderer.SetPaths(directPath);
    }

    private void OnAudioFilterRead(float[] data, int channels)
    {
        spatialRenderer?.Render(data, channels);
    }

    
}
