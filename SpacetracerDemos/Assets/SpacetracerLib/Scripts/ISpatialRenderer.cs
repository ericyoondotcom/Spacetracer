using UnityEngine;

public interface ISpatialRenderer
{
    void IngestDirectionalChunk(float[] mono, Vector3 localDirection);
    void QueryBuffer(float[] data, int channels);
}
