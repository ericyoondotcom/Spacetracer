using System.Collections.Generic;
using UnityEngine;

public class BinauralHeadphonesRenderer : ISpatialRenderer
{
    class BandIrs
    {
        public float[][] left;
        public float[][] right;
    }

    volatile BandIrs latestIrs;
    BandSplitter bandSplitter;
    float[] mono;
    float[][] bandSignals;
    float[] accumulatorLeft;
    float[] accumulatorRight;
    float[][] reflectionsLeft;
    float[][] reflectionsRight;
    float[][] smoothedReflectionsLeft;
    float[][] smoothedReflectionsRight;
    int chunkLength;
    int irLength;

    public BinauralHeadphonesRenderer(int chunkLength)
    {
        HrtfData hrtf = SpacetracerListener.Instance.HrtfData;
        this.chunkLength = chunkLength;
        irLength = hrtf.MaxIrLength + Mathf.CeilToInt(hrtf.MaxDelay);
        bandSplitter = new BandSplitter(AudioSettings.outputSampleRate);
        mono = new float[chunkLength];
        bandSignals = CreateBandArrays(chunkLength);
        accumulatorLeft = new float[chunkLength + irLength - 1];
        accumulatorRight = new float[chunkLength + irLength - 1];
        reflectionsLeft = CreateBandArrays(irLength);
        reflectionsRight = CreateBandArrays(irLength);
        smoothedReflectionsLeft = CreateBandArrays(irLength);
        smoothedReflectionsRight = CreateBandArrays(irLength);
    }

    static float[][] CreateBandArrays(int length)
    {
        float[][] arrays = new float[AcousticBands.Count][];
        for(int b = 0; b < AcousticBands.Count; b++)
        {
            arrays[b] = new float[length];
        }
        return arrays;
    }

    public void SetPaths(List<AudioRayResult> paths)
    {
        BandIrs irs = new BandIrs { left = CreateBandArrays(irLength), right = CreateBandArrays(irLength) };
        for(int b = 0; b < AcousticBands.Count; b++)
        {
            System.Array.Clear(reflectionsLeft[b], 0, irLength);
            System.Array.Clear(reflectionsRight[b], 0, irLength);
        }

        foreach(AudioRayResult path in paths)
        {
            if(path.isDirect)
            {
                AddPath(path, irs.left, irs.right);
            }
            else
            {
                AddPath(path, reflectionsLeft, reflectionsRight);
            }
        }

        float smoothing = SpacetracerListener.Instance.IrSmoothing;
        for(int b = 0; b < AcousticBands.Count; b++)
        {
            for(int i = 0; i < irLength; i++)
            {
                smoothedReflectionsLeft[b][i] = Mathf.Lerp(smoothedReflectionsLeft[b][i], reflectionsLeft[b][i], smoothing);
                smoothedReflectionsRight[b][i] = Mathf.Lerp(smoothedReflectionsRight[b][i], reflectionsRight[b][i], smoothing);
                irs.left[b][i] += smoothedReflectionsLeft[b][i];
                irs.right[b][i] += smoothedReflectionsRight[b][i];
            }
        }

        latestIrs = irs;
    }

    void AddPath(AudioRayResult path, float[][] left, float[][] right)
    {
        SpacetracerListener listener = SpacetracerListener.Instance;
        HrtfMeasurement m = listener.HrtfData.GetMeasurementForDirection(path.directionFromHead);
        float distanceGain = 1f / Mathf.Max(path.cumulativeDistance, listener.MinListenerDistance);
        int delayLeft = listener.useDelay ? Mathf.RoundToInt(m.DelayLeft) : 0;
        int delayRight = listener.useDelay ? Mathf.RoundToInt(m.DelayRight) : 0;
        float pan = path.directionFromHead.x / Mathf.Max(path.directionFromHead.magnitude, listener.MinListenerDistance);

        for(int b = 0; b < AcousticBands.Count; b++)
        {
            float gain = path.amplitudeModifier[b] * distanceGain;
            if(gain == 0f) continue;

            if(listener.useHrtf)
            {
                AudioUtils.AddScaled(m.IrLeft, gain, left[b], delayLeft);
                AudioUtils.AddScaled(m.IrRight, gain, right[b], delayRight);
            }
            else
            {
                left[b][delayLeft] += gain * 0.5f * (1f - pan);
                right[b][delayRight] += gain * 0.5f * (1f + pan);
            }
        }
    }

    public void Render(float[] data, int channels)
    {
        if(data.Length != chunkLength * channels) return;
        BandIrs irs = latestIrs;
        if(irs == null || channels != 2) return;

        for(int i = 0; i < chunkLength; i++)
        {
            mono[i] = 0.5f * (data[i * 2] + data[i * 2 + 1]);
        }

        bandSplitter.Process(mono, bandSignals);

        for(int b = 0; b < AcousticBands.Count; b++)
        {
            AudioUtils.Convolve(bandSignals[b], irs.left[b], accumulatorLeft);
            AudioUtils.Convolve(bandSignals[b], irs.right[b], accumulatorRight);
        }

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
