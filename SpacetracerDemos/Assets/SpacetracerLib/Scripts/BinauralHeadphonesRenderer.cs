using System.Collections.Generic;
using UnityEngine;

public class BinauralHeadphonesRenderer : ISpatialRenderer
{
    class StereoIr
    {
        public float[] left;
        public float[] right;
    }

    volatile StereoIr latestIr;
    float[] mono;
    float[] accumulatorLeft;
    float[] accumulatorRight;
    int chunkLength;
    int irLength;

    public BinauralHeadphonesRenderer(int chunkLength)
    {
        HrtfData hrtf = SpacetracerListener.Instance.HrtfData;
        this.chunkLength = chunkLength;
        irLength = hrtf.MaxIrLength + Mathf.CeilToInt(hrtf.MaxDelay);
        mono = new float[chunkLength];
        accumulatorLeft = new float[chunkLength + irLength - 1];
        accumulatorRight = new float[chunkLength + irLength - 1];
    }

    public void SetPaths(List<AudioRayResult> paths)
    {
        SpacetracerListener listener = SpacetracerListener.Instance;
        StereoIr ir = new StereoIr { left = new float[irLength], right = new float[irLength] };

        foreach(AudioRayResult path in paths)
        {
            HrtfMeasurement m = listener.HrtfData.GetMeasurementForDirection(path.directionFromHead);
            float gain = path.amplitudeModifier;
            gain /= Mathf.Max(path.cumulativeDistance, listener.MinListenerDistance);
            int delayLeft = listener.useDelay ? Mathf.RoundToInt(m.DelayLeft) : 0;
            int delayRight = listener.useDelay ? Mathf.RoundToInt(m.DelayRight) : 0;

            if(listener.useHrtf)
            {
                AudioUtils.AddScaled(m.IrLeft, gain, ir.left, delayLeft);
                AudioUtils.AddScaled(m.IrRight, gain, ir.right, delayRight);
            }
            else
            {
                float pan = path.directionFromHead.x / Mathf.Max(path.directionFromHead.magnitude, listener.MinListenerDistance);
                ir.left[delayLeft] += gain * 0.5f * (1f - pan);
                ir.right[delayRight] += gain * 0.5f * (1f + pan);
            }
        }

        latestIr = ir;
    }

    public void Render(float[] data, int channels)
    {
        if(data.Length != chunkLength * channels) return;
        StereoIr ir = latestIr;
        if(ir == null || channels != 2) return;

        for(int i = 0; i < chunkLength; i++)
        {
            mono[i] = 0.5f * (data[i * 2] + data[i * 2 + 1]);
        }

        AudioUtils.Convolve(mono, ir.left, accumulatorLeft);
        AudioUtils.Convolve(mono, ir.right, accumulatorRight);

        for(int i = 0; i < chunkLength; i++)
        {
            data[i * 2] = accumulatorLeft[i];
            data[i * 2 + 1] = accumulatorRight[i];
        }

        int remaining = accumulatorLeft.Length - chunkLength;
        System.Array.Copy(accumulatorLeft, chunkLength, accumulatorLeft, 0, remaining);
        System.Array.Clear(accumulatorLeft, remaining, chunkLength);
        System.Array.Copy(accumulatorRight, chunkLength, accumulatorRight, 0, remaining);
        System.Array.Clear(accumulatorRight, remaining, chunkLength);
    }
}