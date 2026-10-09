using UnityEngine;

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
    float[] accumulatorLeft;
    float[] accumulatorRight;
    int chunkLength;

    private void Awake()
    {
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
            leftFiltered = new float[chunkLength];
            rightFiltered = new float[chunkLength];
            int accLen = (
                chunkLength +
                listener.HrtfData.MaxIrLength - 1 +
                Mathf.CeilToInt(listener.HrtfData.MaxDelay)
            ); 
            accumulatorLeft = new float[accLen];
            accumulatorRight = new float[accLen];
        }

        switch(listener.RenderingMethod)
        {
            case SpacetracerRenderingMethod.HeadphonesBinaural:
                OnAudioFilterReadBinauralHeadphones(data, channels);
                break;
            default:
                Debug.LogError("Unsupported rendering method");
                break;
        }
    }

    private void OnAudioFilterReadBinauralHeadphones(float[] data, int channels)
    {
        SpacetracerListener listener = SpacetracerListener.Instance;

        if(channels != 2)
        {
            Debug.LogError("HeadphonesBinaural rendering requires 2 channels.");
            return;
        }
        HrtfMeasurement measurement = listener.HrtfData.GetMeasurementForDirection(localDirection);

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

        if(listener.useHrtf)
        {
            leftFiltered = measurement.ConvolveLeft(monoUnfiltered);
            rightFiltered = measurement.ConvolveRight(monoUnfiltered);
        } else
        {
            // simple volume difference
            leftFiltered = new float[monoUnfiltered.Length];
            rightFiltered = new float[monoUnfiltered.Length];
            for(int i = 0; i < monoUnfiltered.Length; i++)
            {
                float PAN_VS_HRTF_VOLUME = 1.0f;
                float pan = localDirection.x / Mathf.Max(localDirection.magnitude, listener.MinListenerDistance);
                leftFiltered[i] = monoUnfiltered[i] * 0.5f * PAN_VS_HRTF_VOLUME * (1.0f - pan);
                rightFiltered[i] = monoUnfiltered[i] * 0.5f * PAN_VS_HRTF_VOLUME * (1.0f + pan);
            }
        }


        for(int i = 0; i < leftFiltered.Length; i++)
        {
            float delayLeft = SpacetracerListener.Instance.useDelay ? measurement.DelayLeft : 0.0f;
            float delayRight = SpacetracerListener.Instance.useDelay ? measurement.DelayRight : 0.0f;
            accumulatorLeft[i + Mathf.RoundToInt(delayLeft)] += leftFiltered[i];
            accumulatorRight[i + Mathf.RoundToInt(delayRight)] += rightFiltered[i];
        }
        
        for(int i = 0; i < chunkLength; i++)
        {
            data[i * channels] = accumulatorLeft[i];
            data[i * channels + 1] = accumulatorRight[i];
        }

        // shift buffer left (we should prob be using a ring buffer but whatevs)
        int remaining = accumulatorLeft.Length - chunkLength;
        System.Array.Copy(accumulatorLeft, chunkLength, accumulatorLeft, 0, remaining);
        System.Array.Clear(accumulatorLeft, remaining, chunkLength);
        System.Array.Copy(accumulatorRight, chunkLength, accumulatorRight, 0, remaining);
        System.Array.Clear(accumulatorRight, remaining, chunkLength);
    }
}
