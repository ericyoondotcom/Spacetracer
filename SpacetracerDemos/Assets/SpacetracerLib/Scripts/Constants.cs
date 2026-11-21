public enum SpacetracerRenderingMethod
{
    HeadphonesBinaural,
    // To be later extended to support 5.1, 7.1, etc
}

public static class AcousticBands
{
    public const int Count = 6;
    public static readonly float[] CrossoverFrequencies = { 177f, 354f, 707f, 1414f, 2828f };
}
