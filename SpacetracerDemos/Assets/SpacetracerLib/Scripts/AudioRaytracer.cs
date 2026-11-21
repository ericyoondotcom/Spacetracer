using UnityEngine;
using System.Collections.Generic;

public class AudioRaytracer
{
    private const float SurfaceOffset = 0.001f;

    private int maxBounces;
    private float maxDistance;
    private int rayResolution;
    private SpacetracerMaterial defaultMaterial;
    private RaycastHit[] occluderHits = new RaycastHit[16];

    public List<SpacetracerSourceRaytraced> sources;

    public AudioRaytracer(int maxBounces, float maxDistance, int rayResolution, SpacetracerMaterial defaultMaterial)
    {
        this.maxBounces = maxBounces;
        this.maxDistance = maxDistance;
        this.rayResolution = rayResolution;
        this.defaultMaterial = defaultMaterial;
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

        if(!SpacetracerListener.Instance.doRaytracing)
        {
            AddUnoccludedDirectPaths(listenerTransform);
            return;
        }

        // Direct paths
        foreach(SpacetracerSourceRaytraced source in sources)
        {
            if(!TryGetTransmission(listenerTransform.position, source.gameObject.transform.position, out BandGains transmission)) continue;

            AudioRayResult rayResult = new AudioRayResult
            {
                directionFromHead = listenerTransform.InverseTransformDirection(source.gameObject.transform.position - listenerTransform.position),
                cumulativeDistance = Vector3.Distance(listenerTransform.position, source.gameObject.transform.position),
                amplitudeModifier = transmission * SpacetracerListener.Instance.DirectPathAmplitudeModifier,
                isDirect = true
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

    private void AddUnoccludedDirectPaths(Transform listenerTransform)
    {
        foreach(SpacetracerSourceRaytraced source in sources)
        {
            Vector3 localDirection = listenerTransform.InverseTransformDirection(source.transform.position - listenerTransform.position);
            source.AddRayResult(new AudioRayResult
            {
                directionFromHead = localDirection,
                cumulativeDistance = localDirection.magnitude,
                amplitudeModifier = BandGains.One,
                isDirect = true
            });
            source.OnAllRaysAdded();
        }
    }

    private void TraceRay(Vector3 origin, Vector3 initialDirection, Transform listenerTransform, int numRays)
    {
        Vector3 currentDirection = initialDirection;
        Vector3 currentPosition = origin;
        float cumulativeDistance = 0;

        void ConnectToSoundSources(Vector3 position, BandGains pathEnergy)
        {
            // We do a Phong-style direct closed-form lookup to all sources
            foreach(SpacetracerSourceRaytraced source in sources)
            {
                if(!TryGetTransmission(position, source.gameObject.transform.position, out BandGains transmission)) continue;

                AudioRayResult rayResult = new AudioRayResult
                {
                    directionFromHead = listenerTransform.InverseTransformDirection(initialDirection),
                    cumulativeDistance = cumulativeDistance + Vector3.Distance(position, source.gameObject.transform.position),
                    amplitudeModifier = pathEnergy * transmission * (SpacetracerListener.Instance.RayAmplitudeModifier / numRays)
                };
                source.AddRayResult(rayResult);
            }
        }

        BandGains energy = BandGains.One;

        for(int bounce = 0; bounce < maxBounces; bounce++)
        {
            bool didHit = Physics.Raycast(currentPosition, currentDirection, out RaycastHit hitInfo, maxDistance - cumulativeDistance);
            if(!didHit) return;

            cumulativeDistance += hitInfo.distance;
            SpacetracerMaterial material = GetMaterial(hitInfo.collider);
            BandGains transmitted = energy * material.TransmissionGains;
            BandGains scattered = energy * material.ScatterGains;
            BandGains reflected = energy * material.ReflectionGains;
            Vector3 frontPosition = hitInfo.point + hitInfo.normal * SurfaceOffset;

            float transmittedTotal = transmitted.Sum();
            float scatteredTotal = scattered.Sum();
            float reflectedTotal = reflected.Sum();
            float total = transmittedTotal + scatteredTotal + reflectedTotal;
            if(total <= 0f) return;

            if(scatteredTotal > 0f)
            {
                ConnectToSoundSources(frontPosition, scattered);
            }

            float pick = Random.value * total;
            if(reflectedTotal > 0f && pick >= transmittedTotal + scatteredTotal)
            {
                energy = reflected * (total / reflectedTotal);
                currentPosition = frontPosition;
                currentDirection = Vector3.Reflect(currentDirection, hitInfo.normal);
            }
            else if(scatteredTotal > 0f && pick >= transmittedTotal)
            {
                energy = scattered * (total / scatteredTotal);
                currentPosition = frontPosition;
                currentDirection = (hitInfo.normal + Random.onUnitSphere).normalized;
            }
            else
            {
                energy = transmitted * (total / transmittedTotal);
                currentPosition = hitInfo.point - hitInfo.normal * SurfaceOffset;
            }
        }
    }

    private bool TryGetTransmission(Vector3 from, Vector3 to, out BandGains transmission)
    {
        transmission = BandGains.One;
        if(!Physics.Linecast(from, to, out RaycastHit firstHit)) return true;
        if(!GetMaterial(firstHit.collider).IsTransmissive) return false;

        Vector3 offset = to - from;
        float distance = offset.magnitude;
        int hitCount = Physics.RaycastNonAlloc(from, offset / distance, occluderHits, distance);
        for(int i = 0; i < hitCount; i++)
        {
            SpacetracerMaterial material = GetMaterial(occluderHits[i].collider);
            if(!material.IsTransmissive) return false;
            transmission = transmission * material.TransmissionGains;
        }
        return true;
    }

    private SpacetracerMaterial GetMaterial(Collider collider)
    {
        if(collider.TryGetComponent(out SpacetracerSurface surface) && surface.Material != null)
        {
            return surface.Material;
        }
        return defaultMaterial;
    }
}

public struct AudioRayResult
{
    public Vector3 directionFromHead;
    public float cumulativeDistance;
    public BandGains amplitudeModifier; // should NOT take into account distance rolloff
    public bool isDirect;
}
