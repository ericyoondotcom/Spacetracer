#ifndef FLASHLIGHT_CONE_INCLUDED
#define FLASHLIGHT_CONE_INCLUDED

float3 _FlashlightPosition;
float3 _FlashlightDirection;
float _FlashlightRange;
float _FlashlightCosOuter;

float FlashlightMask(float3 positionWS)
{
    float3 toPoint = positionWS - _FlashlightPosition;
    float distance = length(toPoint);
    float cosAngle = dot(toPoint / max(distance, 1e-4), _FlashlightDirection);
    float inCone = step(_FlashlightCosOuter, cosAngle);
    return inCone * step(distance, _FlashlightRange);
}

float2 WorldBoxUV(float3 positionWS, float3 normalWS)
{
    float3 axisWeights = abs(normalWS);
    if (axisWeights.x > axisWeights.y && axisWeights.x > axisWeights.z)
    {
        return positionWS.zy;
    }
    if (axisWeights.y > axisWeights.z)
    {
        return positionWS.xz;
    }
    return positionWS.xy;
}

#endif
