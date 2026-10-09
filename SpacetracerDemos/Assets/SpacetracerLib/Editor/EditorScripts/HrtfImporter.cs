using UnityEditor.AssetImporters;
using UnityEngine;
using PureHDF;
using PureHDF.VOL.Native;

[ScriptedImporter(1, "sofa")]
class HrtfImporter : ScriptedImporter
{
    const string CONVENTION = "SimpleFreeFieldHRIR";
    const int NUM_EARS = 2;
    const int INDEX_LEFT = 0;
    const int INDEX_RIGHT = 1;
    const int CHUNK_CACHE_SLOTS = 521;
    const ulong CHUNK_CACHE_BYTES = 256UL * 1024 * 1024;

    public override void OnImportAsset(AssetImportContext ctx)
    {
        using (NativeFile file = H5File.OpenRead(ctx.assetPath))
        {
            string convention = ReadStringAttribute(file, "SOFAConventions");
            if (convention != CONVENTION)
            {
                ctx.LogImportError("Only " + CONVENTION + " is supported");
                return;
            }

            NativeDataset irDataset = (NativeDataset)file.Dataset("Data.IR");
            ulong[] irShape = irDataset.Space.Dimensions;
            if (irShape.Length != 3 || irShape[1] != NUM_EARS)
            {
                ctx.LogImportError($"Data.IR must have shape [M, {NUM_EARS}, N].");
                return;
            }
            int measurementCount = (int)irShape[0];
            int tapCount = (int)irShape[2];

            IH5Dataset positionDataset = file.Dataset("SourcePosition");
            ulong[] positionShape = positionDataset.Space.Dimensions;
            if (positionShape.Length != 2 || (int)positionShape[0] != measurementCount || positionShape[1] != 3)
            {
                ctx.LogImportError($"SourcePosition must have shape [{measurementCount}, 3].");
                return;
            }
            bool positionsAreSpherical = IsSpherical(positionDataset);

            double[] delays = file.Dataset("Data.Delay").Read<double[]>();
            if (delays.Length != NUM_EARS && delays.Length != measurementCount * NUM_EARS)
            {
                ctx.LogImportError($"Data.Delay is of invalid length. Expected {NUM_EARS} or {measurementCount * NUM_EARS}.");
                return;
            }

            WarnIfListenerViewIsNotForward(ctx, file);

            int sampleRate = (int)file.Dataset("Data.SamplingRate").Read<double[]>()[0];
            H5DatasetAccess irAccess = new H5DatasetAccess(ChunkCache: new SimpleReadingChunkCache(CHUNK_CACHE_SLOTS, CHUNK_CACHE_BYTES));
            double[] impulseResponses = irDataset.Read<double[]>(datasetAccess: irAccess);
            double[] positions = positionDataset.Read<double[]>();

            HrtfMeasurement[] measurements = new HrtfMeasurement[measurementCount];
            for (int i = 0; i < measurementCount; i++)
            {
                Vector3 sofaPosition = ReadSofaCartesian(positions, i, positionsAreSpherical);
                int delayOffset = delays.Length == NUM_EARS ? 0 : i * NUM_EARS;

                measurements[i] = new HrtfMeasurement(
                    CopyImpulseResponse(impulseResponses, i, INDEX_LEFT, tapCount),
                    CopyImpulseResponse(impulseResponses, i, INDEX_RIGHT, tapCount),
                    (float)delays[delayOffset + INDEX_LEFT],
                    (float)delays[delayOffset + INDEX_RIGHT],
                    sofaPosition.magnitude,
                    SofaToUnityCoordinateConvention(sofaPosition).normalized
                );
            }

            HrtfData asset = ScriptableObject.CreateInstance<HrtfData>();
            asset.Initialize(
                sampleRate,
                ReadStringAttribute(file, "DatabaseName"),
                ReadStringAttribute(file, "ListenerShortName"),
                ReadStringAttribute(file, "Title"),
                measurements);

            ctx.AddObjectToAsset("hrtfdata", asset);
            ctx.SetMainObject(asset);
        }
    }

    static void WarnIfListenerViewIsNotForward(AssetImportContext ctx, NativeFile file)
    {
        if (!file.LinkExists("ListenerView"))
        {
            return;
        }

        IH5Dataset viewDataset = file.Dataset("ListenerView");
        double[] view = viewDataset.Read<double[]>();
        if (view.Length != 3)
        {
            ctx.LogImportWarning("ListenerView varies per measurement; assuming the listener faces +x.");
            return;
        }

        Vector3 sofaView = ReadSofaCartesian(view, 0, IsSpherical(viewDataset)).normalized;
        if (Vector3.Dot(sofaView, Vector3.right) < 0.999f)
        {
            ctx.LogImportWarning($"ListenerView is {sofaView}, not +x. Directions will be rotated incorrectly.");
        }
    }

    static bool IsSpherical(IH5Dataset dataset) => ReadStringAttribute(dataset, "Type") == "spherical";

    static string ReadStringAttribute(IH5Object owner, string name)
    {
        if (!owner.AttributeExists(name)) return string.Empty;
        IH5Attribute attribute = owner.Attribute(name);
        return attribute.Space.Type == H5DataspaceType.Null ? string.Empty : attribute.Read<string>();
    }

    static float[] CopyImpulseResponse(double[] impulseResponses, int measurement, int ear, int tapCount)
    {
        float[] result = new float[tapCount];
        int offset = (measurement * NUM_EARS + ear) * tapCount;
        for (int n = 0; n < tapCount; n++)
        {
            result[n] = (float)impulseResponses[offset + n];
        }
        return result;
    }

    static Vector3 ReadSofaCartesian(double[] values, int row, bool spherical)
    {
        float a = (float)values[row * 3];
        float b = (float)values[row * 3 + 1];
        float c = (float)values[row * 3 + 2];
        return spherical ? SphericalToCartesian(a, b, c) : new Vector3(a, b, c);
    }

    static Vector3 SphericalToCartesian(float azimuthDegrees, float elevationDegrees, float radius)
    {
        float azimuth = azimuthDegrees * Mathf.Deg2Rad;
        float elevation = elevationDegrees * Mathf.Deg2Rad;
        return radius * new Vector3(
            Mathf.Cos(elevation) * Mathf.Cos(azimuth),
            Mathf.Cos(elevation) * Mathf.Sin(azimuth),
            Mathf.Sin(elevation));
    }

    static Vector3 SofaToUnityCoordinateConvention(Vector3 sofa)
    {
        return new Vector3(-sofa.y, sofa.z, sofa.x);
    }
}
