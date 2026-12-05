// Butir debu yang melayang di berkas cahaya. Bentuk bulatnya dihitung dari UV, jadi tanpa gambar.
// Warna dan pudar diatur oleh Particle System lewat warna vertex.
Shader "Urai/Dust"
{
    Properties
    {
        _Intensity("Kekuatan", Range(0,2)) = 0.6
    }

    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" "IgnoreProjector"="True" }

        Pass
        {
            Name "Forward"
            Tags { "LightMode"="UniversalForward" }
            Blend One One
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half _Intensity;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                output.color = input.color;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                half distanceFromCenter = length(input.uv - 0.5) * 2.0;
                half disc = 1.0 - smoothstep(0.55, 1.0, distanceFromCenter);
                return half4(input.color.rgb * input.color.a * disc * _Intensity, 0.0);
            }
            ENDHLSL
        }
    }
}
