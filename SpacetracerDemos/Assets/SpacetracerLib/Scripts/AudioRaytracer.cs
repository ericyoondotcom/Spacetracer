using UnityEngine;
using System.Collections.Generic;

public class AudioRaytracer
{
    private int maxBounces;
    private float maxDistance;
    private int rayResolution;

    public List<SpacetracerSourceRaytraced> sources;

    public AudioRaytracer(int maxBounces, float maxDistance, int rayResolution)
    {
        this.maxBounces = maxBounces;
        this.maxDistance = maxDistance;
        this.rayResolution = rayResolution;
        sources = new List<SpacetracerSourceRaytraced>();
    }

    public void RegisterSource(SpacetracerSourceRaytraced source)
    {
        sources.Add(source);
    }

    public void RunRaytrace()
    {
        sources.RemoveAll(source => source == null || !source.isActiveAndEnabled);

        foreach(SpacetracerSourceRaytraced source in sources)
        {
            source.ClearRaySet();
        }

        for(float u = 0; u < 2 * Mathf.PI; u += Mathf.PI / rayResolution)
        {
            for(float v = 0; v < Mathf.PI; v += Mathf.PI / rayResolution)
            {
                Vector3 direction = new Vector3(
                    Mathf.Sin(v) * Mathf.Cos(u),
                    Mathf.Cos(v),
                    Mathf.Sin(v) * Mathf.Sin(u)
                );
                TraceRay(source.transform.position, direction);
            }
        }
    }

    private void TraceRay(Vector3 origin, Vector3 initialDirection)
    {
        Vector3 currentDirection = initialDirection;
        Vector3 currentPosition = origin;
        float cumulativeDistance = 0;
        float amplitude = 1;

        for(int bounce = 0; bounce < maxBounces; bounce++)
        {
            bool didHit = Physics.Raycast(currentPosition, currentDirection, out RaycastHit hitInfo, maxDistance);
            if(!didHit) return;

            float random = Random.Range(0f, 1f);
            // TODO: replace these numbers with material properties
            if(random < 0.3f || bounce == maxBounces - 1)
            {
                // Refract (analogous to doing Phong lookup in graphics raytracing)
                foreach(SpacetracerSourceRaytraced source in sources)
                {
                    AudioRayResult rayResult = new AudioRayResult
                    {
                        directionFromHead = initialDirection,
                        amplitude = amplitude,
                        cumulativeDistance = cumulativeDistance + Vector3.Distance(currentPosition, source.gameObject.transform.position)
                    };
                    source.AddRayResult(rayResult);
                }
                return;
            }
            else if(random < 0.8f)
            {
                // Reflect
                currentDirection = Vector3.Reflect(currentDirection, hitInfo.normal);
                cumulativeDistance += Vector3.Distance(currentPosition, hitInfo.point);
                currentPosition = hitInfo.point;
            }
            else if(random < 0.9f)
            {
                // Transmit
                // apparently most audio engines assume no transmittance?
                // TODO devise a way to pop out the other side of this gameobject, or otherwise ignore it
            }
            else
            {
                // Absorb
                return;
            }
        }
    }
}

public struct AudioRayResult
{
    public Vector3 directionFromHead;
    public float amplitude;
    public float cumulativeDistance;
}
