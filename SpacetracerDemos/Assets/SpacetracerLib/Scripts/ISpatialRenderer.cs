using UnityEngine;
using System.Collections.Generic;

public interface ISpatialRenderer
{
    void SetPaths(List<AudioRayResult> paths);
    void Render(float[] data, int channels);
}
