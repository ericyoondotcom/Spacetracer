using UnityEngine;

public class BinauralHeadphonesRenderer : ISpatialRenderer
{
    float[] leftFiltered;
    float[] rightFiltered;
    float[] accumulatorLeft;
    float[] accumulatorRight;
    int chunkLength;

    public BinauralHeadphonesRenderer(int chunkLength)
    {
        SpacetracerListener listener = SpacetracerListener.Instance;

        this.chunkLength = chunkLength;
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

    public void IngestDirectionalChunk(float[] monoUnfiltered, Vector3 localDirection)
    {
        SpacetracerListener listener = SpacetracerListener.Instance;

        HrtfMeasurement measurement = listener.HrtfData.GetMeasurementForDirection(localDirection);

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
    }

    public void QueryBuffer(float[] data, int channels)
    {
        if(channels != 2)
        {
            Debug.LogError("HeadphonesBinaural rendering requires 2 channels.");
            return;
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
