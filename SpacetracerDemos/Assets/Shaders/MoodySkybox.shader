Shader "Spacetracer/Demos/MoodySkybox"
{
    Properties
    {
        _ZenithColor ("Zenith", Color) = (0.03, 0.03, 0.035, 1)
        _HorizonColor ("Horizon", Color) = (0.26, 0.26, 0.27, 1)
        _GroundColor ("Ground", Color) = (0.05, 0.05, 0.05, 1)
        _HorizonFalloff ("Horizon Falloff", Range(0.5, 8)) = 2.5
    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" "RenderPipeline"="UniversalPipeline" }
        Cull Off
        ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _ZenithColor;
                half4 _HorizonColor;
                half4 _GroundColor;
                half _HorizonFalloff;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 direction : TEXCOORD0;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.direction = input.positionOS.xyz;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float height = normalize(input.direction).y;
                half3 sky = lerp(_HorizonColor.rgb, _ZenithColor.rgb, pow(saturate(height), 1.0 / _HorizonFalloff));
                half3 ground = lerp(_HorizonColor.rgb, _GroundColor.rgb, saturate(-height * 8.0));
                half3 color = height >= 0 ? sky : ground;
                return half4(dot(color, half3(0.2126, 0.7152, 0.0722)).xxx, 1);
            }
            ENDHLSL
        }
    }
}
