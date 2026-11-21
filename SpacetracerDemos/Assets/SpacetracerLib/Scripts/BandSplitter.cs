using UnityEngine;

public class BandSplitter
{
    class Lowpass
    {
        readonly float b0;
        readonly float b1;
        readonly float b2;
        readonly float a1;
        readonly float a2;
        float z1;
        float z2;

        public Lowpass(float cutoff, int sampleRate)
        {
            float omega = 2f * Mathf.PI * cutoff / sampleRate;
            float cos = Mathf.Cos(omega);
            float alpha = Mathf.Sin(omega) / Mathf.Sqrt(2f);
            float a0 = 1f + alpha;
            b1 = (1f - cos) / a0;
            b0 = b1 * 0.5f;
            b2 = b0;
            a1 = -2f * cos / a0;
            a2 = (1f - alpha) / a0;
        }

        public float Process(float input)
        {
            float output = b0 * input + z1;
            z1 = b1 * input - a1 * output + z2;
            z2 = b2 * input - a2 * output;
            return output;
        }
    }

    readonly Lowpass[] crossovers;

    public BandSplitter(int sampleRate)
    {
        crossovers = new Lowpass[AcousticBands.CrossoverFrequencies.Length];
        for(int i = 0; i < crossovers.Length; i++)
        {
            crossovers[i] = new Lowpass(AcousticBands.CrossoverFrequencies[i], sampleRate);
        }
    }

    public void Process(float[] input, float[][] bands)
    {
        for(int n = 0; n < input.Length; n++)
        {
            float remainder = input[n];
            for(int b = 0; b < crossovers.Length; b++)
            {
                float band = crossovers[b].Process(remainder);
                bands[b][n] = band;
                remainder -= band;
            }
            bands[crossovers.Length][n] = remainder;
        }
    }
}
