#ifndef TOON_RAMP_INCLUDED
#define TOON_RAMP_INCLUDED

#if SHADERGRAPH_PREVIEW
void ToonRamp_float(float3 PositionWS, float3 NormalWS, out float Ramp)
{
    Ramp = 1.0;
}

void ToonRamp_half(float3 PositionWS, float3 NormalWS, out float Ramp)
{
    Ramp = 1.0;
}
#else
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

void ToonRamp_float(float3 PositionWS, float3 NormalWS, out float Ramp)
{
    float4 shadowCoord = TransformWorldToShadowCoord(PositionWS);
    Light light = GetMainLight(shadowCoord);
    float NdotL = saturate(dot(NormalWS, light.direction)) * light.shadowAttenuation;
    Ramp = smoothstep(_ShadowThreshold - _Softness, _ShadowThreshold + _Softness, NdotL);
}

void ToonRamp_half(float3 PositionWS, float3 NormalWS, out float Ramp)
{
    float4 shadowCoord = TransformWorldToShadowCoord(PositionWS);
    Light light = GetMainLight(shadowCoord);
    half NdotL = saturate(dot((half3)NormalWS, (half3)light.direction)) * light.shadowAttenuation;
    Ramp = smoothstep((half)(_ShadowThreshold - _Softness), (half)(_ShadowThreshold + _Softness), NdotL);
}
#endif

#endif
