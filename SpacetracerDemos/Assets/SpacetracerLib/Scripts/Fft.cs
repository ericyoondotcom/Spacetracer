public static class Fft
{
    public static void Transform(float[] re, float[] im, bool inverse)
    {
        int n = re.Length;
        for(int i = 1, j = 0; i < n; i++)
        {
            int bit = n >> 1;
            for(; (j & bit) != 0; bit >>= 1)
            {
                j ^= bit;
            }
            j ^= bit;
            if(i < j)
            {
                float tempRe = re[i];
                re[i] = re[j];
                re[j] = tempRe;
                float tempIm = im[i];
                im[i] = im[j];
                im[j] = tempIm;
            }
        }

        for(int len = 2; len <= n; len <<= 1)
        {
            double angle = 2 * System.Math.PI / len * (inverse ? 1 : -1);
            double stepRe = System.Math.Cos(angle);
            double stepIm = System.Math.Sin(angle);
            int half = len / 2;
            for(int start = 0; start < n; start += len)
            {
                double wRe = 1;
                double wIm = 0;
                for(int k = 0; k < half; k++)
                {
                    int a = start + k;
                    int b = a + half;
                    float tRe = (float)(re[b] * wRe - im[b] * wIm);
                    float tIm = (float)(re[b] * wIm + im[b] * wRe);
                    re[b] = re[a] - tRe;
                    im[b] = im[a] - tIm;
                    re[a] += tRe;
                    im[a] += tIm;
                    double nextRe = wRe * stepRe - wIm * stepIm;
                    wIm = wRe * stepIm + wIm * stepRe;
                    wRe = nextRe;
                }
            }
        }

        if(inverse)
        {
            float scale = 1f / n;
            for(int i = 0; i < n; i++)
            {
                re[i] *= scale;
                im[i] *= scale;
            }
        }
    }
}
