// Berkas cahaya palsu (pengganti volumetric). Satu bidang transparan yang ditambahkan ke warna di belakangnya.
// Tanpa gambar: pudar di pinggir dan ujung dihitung dari UV. Sangat ringan untuk WebGL.
Shader "Urai/Light Beam"
{
    Properties
    {
        _Color("Warna", Color) = (1,0.85,0.62,1)
        _Intensity("Kekuatan", Range(0,1)) = 0.2
        _EdgeSoftness("Kehalusan pinggir", Range(0.01,1)) = 0.45
        _Shimmer("Kilau", Range(0,1)) = 0.25
        _Speed("Kecepatan kilau", Range(0,2)) = 0.15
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
                half4 _Color;
                half _Intensity;
                half _EdgeSoftness;
                half _Shimmer;
                half _Speed;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                // uv.x melintang berkas, uv.y sepanjang berkas: 0 di arah lampu, 1 di ujung yang menyentuh meja.
                half across = 1.0 - abs(input.uv.x * 2.0 - 1.0);
                half edge = smoothstep(0.0, _EdgeSoftness, across);
                // Pudar di kedua ujung, supaya tidak ada garis tajam di tempat berkas memotong meja.
                half along = smoothstep(0.0, 0.3, input.uv.y) * (1.0 - smoothstep(0.6, 1.0, input.uv.y));
                half wave = 0.5 + 0.5 * sin(_Time.y * _Speed * 6.2832 + input.uv.x * 7.0 + input.uv.y * 3.0);
                half shimmer = 1.0 - _Shimmer * wave;
                return half4(_Color.rgb * _Intensity * edge * along * shimmer, 0.0);
            }
            ENDHLSL
        }
    }
}
