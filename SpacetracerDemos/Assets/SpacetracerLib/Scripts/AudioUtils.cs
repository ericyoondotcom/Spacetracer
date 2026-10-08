public static class AudioUtils
{
    public static float[] Convolve(float[] input, float[] filter)
    {
        int outputLength = input.Length + filter.Length - 1;
        float[] output = new float[outputLength];

        for (int i = 0; i < input.Length; i++)
        {
            for (int j = 0; j < filter.Length; j++)
            {
                output[i + j] += input[i] * filter[j];
            }
        }

        return output;
    }
}
