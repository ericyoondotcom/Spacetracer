using UnityEngine;
using CircularBuffer;

[RequireComponent(typeof(AudioSource))]
public class SpacetracerSourceNonPhysical : MonoBehaviour
{
    private AudioSource audioSource;

    private bool listenerActive = false;
    // Direction the audio is coming from, *relative to the player's phyiscal head*
    private Vector3 localDirection;

    // Buffers (so we don't have to allocate them in OnAudioFilterRead)
    float[] monoUnfiltered;
    float[] leftFiltered;
    float[] rightFiltered;
    float[] spilloverLeft;
    float[] spilloverRight;
    CircularBuffer<float> history;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.spatialBlend = 0;
        int bufferSize;
        AudioSettings.GetDSPBufferSize(out bufferSize, out _);
        monoUnfiltered = new float[bufferSize];
        leftFiltered = new float[bufferSize];
        rightFiltered = new float[bufferSize];
        spilloverLeft = new float[SpacetracerListener.Instance.HrtfData.MaxIrLength - 1];
        spilloverRight = new float[SpacetracerListener.Instance.HrtfData.MaxIrLength - 1];
        history = new CircularBuffer<float>();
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
        switch(SpacetracerListener.Instance.RenderingMethod)
        {
            case SpacetracerRenderingMethod.HeadphonesBinaural:
                {
                    if(channels != 2)
                    {
                        Debug.LogError("HeadphonesBinaural rendering requires 2 channels.");
                        return;
                    }
                    HrtfMeasurement measurement = SpacetracerListener.Instance.HrtfData.GetMeasurementForDirection(localDirection);

                    for(int i = 0; i < data.Length / channels; i++)
                    {
                        // process mono signal as average of L and R
                        monoUnfiltered[i] = 0.5f * (data[i * channels] + data[i * channels + 1]);
                        
                        // Apply inverse linear rolloff
                        // this is NOT inverse square, since we are dealing with amplitude, not intensity
                        float distance = localDirection.magnitude;
                        float gain = 1.0f / Mathf.Max(distance, SpacetracerListener.Instance.MinListenerDistance);
                        monoUnfiltered[i] *= gain;
                    }

                    leftFiltered = measurement.ConvolveLeft(monoUnfiltered);
                    rightFiltered = measurement.ConvolveRight(monoUnfiltered);
                    
                    // OnAudioFilterRead expects data[] to be written back to
                    for(int i = 0; i < leftFiltered.Length; i++)
                    {
                        if(i < data.Length / channels)
                        {
                            data[i * channels] = leftFiltered[i];
                            data[i * channels + 1] = rightFiltered[i];
                            if(i < spilloverLeft.Length)
                            {
                                data[i * channels] += spilloverLeft[i];
                                data[i * channels + 1] += spilloverRight[i];
                                spilloverLeft[i] = 0.0f;
                                spilloverRight[i] = 0.0f;
                            }
                        } else
                        {
                            spilloverLeft[i - data.Length / channels] = leftFiltered[i];
                            spilloverRight[i - data.Length / channels] = rightFiltered[i];
                        }
                    }
                    break;
                }
        }
    }
}
