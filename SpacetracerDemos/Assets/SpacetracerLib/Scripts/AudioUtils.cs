public static class AudioUtils
{
    public static void Convolve(float[] input, float[] filter, float[] output)
    {
        for(int i = 0; i < input.Length; i++)
        {
            for(int j = 0; j < filter.Length; j++)
            {
                output[i + j] += input[i] * filter[j];
            }
        }
    }

    public static void AddScaled(float[] source, float gain, float[] destination, int offset)
    {
        for(int i = 0; i < source.Length && i + offset < destination.Length; i++)
        {
            destination[i + offset] += source[i] * gain;
        }
    }
}
