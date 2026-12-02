public static class XRPlatform
{
#if UNITY_ANDROID && !UNITY_EDITOR
    public static readonly bool IsVR = true;
#else
    public static readonly bool IsVR = false;
#endif
}
