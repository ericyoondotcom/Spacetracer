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

    public void RunRaytrace(Transform listenerTransform)
    {
        sources.RemoveAll(source => source == null || !source.isActiveAndEnabled);

        foreach(SpacetracerSourceRaytraced source in sources)
        {
            source.ClearRaySet();
        }

        // Direct paths
        foreach(SpacetracerSourceRaytraced source in sources)
        {
            bool hasUnobstructedPath = !Physics.Linecast(listenerTransform.position, source.gameObject.transform.position);
            if(!hasUnobstructedPath) continue;

            AudioRayResult rayResult = new AudioRayResult
            {
                directionFromHead = listenerTransform.InverseTransformDirection(source.gameObject.transform.position - listenerTransform.position),
                cumulativeDistance = Vector3.Distance(listenerTransform.position, source.gameObject.transform.position),
                amplitudeModifier = SpacetracerListener.Instance.DirectPathAmplitudeModifier
            };
            source.AddRayResult(rayResult);
        }

        // Rays
        int numRays = rayResolution * rayResolution;
        for(float u = 0; u < 2 * Mathf.PI; u += Mathf.PI / rayResolution)
        {
            for(float v = 0; v < Mathf.PI; v += Mathf.PI / rayResolution)
            {
                Vector3 direction = new Vector3(
                    Mathf.Sin(v) * Mathf.Cos(u),
                    Mathf.Cos(v),
                    Mathf.Sin(v) * Mathf.Sin(u)
                );
                TraceRay(listenerTransform.transform.position, direction, listenerTransform, numRays);
            }
        }

        foreach(SpacetracerSourceRaytraced source in sources)
        {
            source.OnAllRaysAdded();
        }
    }

    private void TraceRay(Vector3 origin, Vector3 initialDirection, Transform listenerTransform, int numRays)
    {
        Vector3 currentDirection = initialDirection;
        Vector3 currentPosition = origin;
        float cumulativeDistance = 0;

        void ConnectToSoundSources()
        {
            // We do a Phong-style direct closed-form lookup to all sources
            foreach(SpacetracerSourceRaytraced source in sources)
            {
                bool hasUnobstructedPath = !Physics.Linecast(currentPosition, source.gameObject.transform.position);
                if(!hasUnobstructedPath) continue;

                AudioRayResult rayResult = new AudioRayResult
                {
                    directionFromHead = listenerTransform.InverseTransformDirection(initialDirection),
                    cumulativeDistance = cumulativeDistance + Vector3.Distance(currentPosition, source.gameObject.transform.position),
                    amplitudeModifier = SpacetracerListener.Instance.RayAmplitudeModifier / numRays
                };
                source.AddRayResult(rayResult);
            }
        }

        for(int bounce = 0; bounce < maxBounces; bounce++)
        {
            bool didHit = Physics.Raycast(currentPosition, currentDirection, out RaycastHit hitInfo, maxDistance - cumulativeDistance);
            if(!didHit) return;

            // TODO: replace these numbers with material properties
            float reflectionProb = 1f;
            float scatterProb = 2f;
            float absorbProb = 5f;
            float transmitProb = 0f;

            float random = Random.Range(0f, reflectionProb + scatterProb + absorbProb + transmitProb);
            Debug.Log(random);
            if(random < reflectionProb)
            {
                // Reflect
                currentDirection = Vector3.Reflect(currentDirection, hitInfo.normal);
                cumulativeDistance += Vector3.Distance(currentPosition, hitInfo.point);
                currentPosition = hitInfo.point + hitInfo.normal * 0.001f;
            }
            else if(random < reflectionProb + scatterProb)
            {
                // Scatter
                currentDirection = (hitInfo.normal + Random.onUnitSphere).normalized;
                cumulativeDistance += Vector3.Distance(currentPosition, hitInfo.point);
                currentPosition = hitInfo.point + hitInfo.normal * 0.001f;

                ConnectToSoundSources();
            }
            else if(random < reflectionProb + scatterProb + transmitProb)
            {
                // Transmit
                
                // apparently most audio engines assume no transmittance?
                // TODO devise a way to pop out the other side of this gameobject, or otherwise ignore it
                return;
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
    public float cumulativeDistance;
    public float amplitudeModifier; // should NOT take into account distance rolloff
}
