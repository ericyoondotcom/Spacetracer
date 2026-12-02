Shader "Spacetracer/Demos/FlashlightColor"
{
    Properties
    {
        _BaseMap ("Texture", 2D) = "white" {}
        _BaseColor ("Color", Color) = (1,1,1,1)
        _UnlitBrightness ("Brightness Outside Beam", Range(0, 1)) = 0.3
        _DarknessDistance ("Fade To Black Distance", Float) = 20
        [Toggle(_WORLD_UV)] _WorldUV ("World Space UV", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #pragma shader_feature_local _WORLD_UV
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "FlashlightCone.hlsl"

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                half4 _BaseColor;
                half _UnlitBrightness;
                float _DarknessDistance;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
                float3 normalWS : TEXCOORD2;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.uv = input.uv;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                #if defined(_WORLD_UV)
                    float2 uv = WorldBoxUV(input.positionWS, normalize(input.normalWS));
                #else
                    float2 uv = input.uv;
                #endif
                uv = uv * _BaseMap_ST.xy + _BaseMap_ST.zw;

                half3 color = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, uv).rgb * _BaseColor.rgb;
                half distanceFade = saturate(1 - distance(input.positionWS, _WorldSpaceCameraPos) / _DarknessDistance);
                half3 grey = dot(color, half3(0.2126, 0.7152, 0.0722)).xxx * _UnlitBrightness * distanceFade * distanceFade;
                return half4(lerp(grey, color, FlashlightMask(input.positionWS)), 1);
            }
            ENDHLSL
        }
    }
}
