using System.Collections.Generic;
using UnityEngine;

public class BinauralHeadphonesRenderer : ISpatialRenderer
{
    class BandSpectra
    {
        public float[][] leftRe;
        public float[][] leftIm;
        public float[][] rightRe;
        public float[][] rightIm;
    }

    volatile BandSpectra latestSpectra;
    BandSpectra previousSpectra;
    BandSplitter bandSplitter;
    float[] mono;
    float[][] bandSignals;
    float[] inputRe;
    float[] inputIm;
    float[] sumLeftRe;
    float[] sumLeftIm;
    float[] sumRightRe;
    float[] sumRightIm;
    float[] oldLeftRe;
    float[] oldLeftIm;
    float[] oldRightRe;
    float[] oldRightIm;
    float[] accumulatorLeft;
    float[] accumulatorRight;
    float[][] irLeft;
    float[][] irRight;
    float[][] reflectionsLeft;
    float[][] reflectionsRight;
    float[][] smoothedReflectionsLeft;
    float[][] smoothedReflectionsRight;
    int chunkLength;
    int irLength;
    int fftSize;

    public BinauralHeadphonesRenderer(int chunkLength)
    {
        HrtfData hrtf = SpacetracerListener.Instance.HrtfData;
        this.chunkLength = chunkLength;
        irLength = hrtf.MaxIrLength + Mathf.CeilToInt(hrtf.MaxDelay);
        fftSize = Mathf.NextPowerOfTwo(chunkLength + irLength - 1);
        bandSplitter = new BandSplitter(AudioSettings.outputSampleRate);
        mono = new float[chunkLength];
        bandSignals = CreateBandArrays(chunkLength);
        inputRe = new float[fftSize];
        inputIm = new float[fftSize];
        sumLeftRe = new float[fftSize];
        sumLeftIm = new float[fftSize];
        sumRightRe = new float[fftSize];
        sumRightIm = new float[fftSize];
        oldLeftRe = new float[fftSize];
        oldLeftIm = new float[fftSize];
        oldRightRe = new float[fftSize];
        oldRightIm = new float[fftSize];
        accumulatorLeft = new float[fftSize];
        accumulatorRight = new float[fftSize];
        irLeft = CreateBandArrays(irLength);
        irRight = CreateBandArrays(irLength);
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
        for(int b = 0; b < AcousticBands.Count; b++)
        {
            System.Array.Clear(irLeft[b], 0, irLength);
            System.Array.Clear(irRight[b], 0, irLength);
            System.Array.Clear(reflectionsLeft[b], 0, irLength);
            System.Array.Clear(reflectionsRight[b], 0, irLength);
        }

        foreach(AudioRayResult path in paths)
        {
            if(path.isDirect)
            {
                AddPath(path, irLeft, irRight);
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
                irLeft[b][i] += smoothedReflectionsLeft[b][i];
                irRight[b][i] += smoothedReflectionsRight[b][i];
            }
        }

        BandSpectra spectra = new BandSpectra
        {
            leftRe = CreateBandArrays(fftSize),
            leftIm = CreateBandArrays(fftSize),
            rightRe = CreateBandArrays(fftSize),
            rightIm = CreateBandArrays(fftSize)
        };
        for(int b = 0; b < AcousticBands.Count; b++)
        {
            System.Array.Copy(irLeft[b], spectra.leftRe[b], irLength);
            System.Array.Copy(irRight[b], spectra.rightRe[b], irLength);
            Fft.Transform(spectra.leftRe[b], spectra.leftIm[b], false);
            Fft.Transform(spectra.rightRe[b], spectra.rightIm[b], false);
        }

        latestSpectra = spectra;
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
        BandSpectra spectra = latestSpectra;
        if(spectra == null || channels != 2)
        {
            System.Array.Clear(data, 0, data.Length);
            return;
        }
        bool crossfade = previousSpectra != null && previousSpectra != spectra;

        for(int i = 0; i < chunkLength; i++)
        {
            mono[i] = 0.5f * (data[i * 2] + data[i * 2 + 1]);
        }

        bandSplitter.Process(mono, bandSignals);

        System.Array.Clear(sumLeftRe, 0, fftSize);
        System.Array.Clear(sumLeftIm, 0, fftSize);
        System.Array.Clear(sumRightRe, 0, fftSize);
        System.Array.Clear(sumRightIm, 0, fftSize);
        if(crossfade)
        {
            System.Array.Clear(oldLeftRe, 0, fftSize);
            System.Array.Clear(oldLeftIm, 0, fftSize);
            System.Array.Clear(oldRightRe, 0, fftSize);
            System.Array.Clear(oldRightIm, 0, fftSize);
        }

        for(int b = 0; b < AcousticBands.Count; b++)
        {
            System.Array.Copy(bandSignals[b], inputRe, chunkLength);
            System.Array.Clear(inputRe, chunkLength, fftSize - chunkLength);
            System.Array.Clear(inputIm, 0, fftSize);
            Fft.Transform(inputRe, inputIm, false);

            MultiplyAccumulate(spectra.leftRe[b], spectra.leftIm[b], sumLeftRe, sumLeftIm);
            MultiplyAccumulate(spectra.rightRe[b], spectra.rightIm[b], sumRightRe, sumRightIm);
            if(crossfade)
            {
                MultiplyAccumulate(previousSpectra.leftRe[b], previousSpectra.leftIm[b], oldLeftRe, oldLeftIm);
                MultiplyAccumulate(previousSpectra.rightRe[b], previousSpectra.rightIm[b], oldRightRe, oldRightIm);
            }
        }

        Fft.Transform(sumLeftRe, sumLeftIm, true);
        Fft.Transform(sumRightRe, sumRightIm, true);
        if(crossfade)
        {
            Fft.Transform(oldLeftRe, oldLeftIm, true);
            Fft.Transform(oldRightRe, oldRightIm, true);
        }

        for(int i = 0; i < fftSize; i++)
        {
            if(crossfade && i < chunkLength)
            {
                float w = (i + 1f) / chunkLength;
                accumulatorLeft[i] += w * sumLeftRe[i] + (1f - w) * oldLeftRe[i];
                accumulatorRight[i] += w * sumRightRe[i] + (1f - w) * oldRightRe[i];
            }
            else
            {
                accumulatorLeft[i] += sumLeftRe[i];
                accumulatorRight[i] += sumRightRe[i];
            }
        }
        previousSpectra = spectra;

        for(int i = 0; i < chunkLength; i++)
        {
            data[i * 2] = accumulatorLeft[i];
            data[i * 2 + 1] = accumulatorRight[i];
        }

        int remaining = fftSize - chunkLength;
        System.Array.Copy(accumulatorLeft, chunkLength, accumulatorLeft, 0, remaining);
        System.Array.Clear(accumulatorLeft, remaining, chunkLength);
        System.Array.Copy(accumulatorRight, chunkLength, accumulatorRight, 0, remaining);
        System.Array.Clear(accumulatorRight, remaining, chunkLength);
    }

    void MultiplyAccumulate(float[] hRe, float[] hIm, float[] sumRe, float[] sumIm)
    {
        for(int k = 0; k < fftSize; k++)
        {
            float xRe = inputRe[k];
            float xIm = inputIm[k];
            sumRe[k] += xRe * hRe[k] - xIm * hIm[k];
            sumIm[k] += xRe * hIm[k] + xIm * hRe[k];
        }
    }
}
