// Shader toon dua sisi dengan efek gosong dan panas.
Shader "Urai/Item Toon"
{
    Properties
    {
        [MainColor] _BaseColor("Warna", Color) = (1,1,1,1)
        [MainTexture] _BaseMap("Texture", 2D) = "white" {}
        _Shade("Kekuatan bayangan", Range(0,1)) = 0.38
        _Inside("Kegelapan sisi dalam", Range(0,1)) = 0.28
        _Highlight("Highlight", Range(0,1)) = 0
        _CharColor("Warna gosong", Color) = (0.2,0.17,0.16,1)
        [HDR] _HeatColor("Warna panas", Color) = (1.6,0.5,0.08,1)
        _Char("Gosong", Range(0,1)) = 0
        _Heat("Panas", Range(0,1)) = 0
        _BurnCenter("Titik api (object space)", Vector) = (0,0,0,0)
        _BurnRadius("Radius bakar", Float) = 0
        [HDR] _GlowColor("Warna nyala", Color) = (1,0.6,0.2,1)
        _Glow("Nyala", Range(0,4)) = 0
        [Header(Mode permukaan)]
        [Enum(UnityEngine.Rendering.BlendMode)] _SrcBlend("Source Blend", Float) = 1
        [Enum(UnityEngine.Rendering.BlendMode)] _DstBlend("Destination Blend", Float) = 0
        [Enum(Off,0,On,1)] _ZWrite("ZWrite", Float) = 1
        [Enum(UnityEngine.Rendering.CullMode)] _Cull("Sisi yang disembunyikan", Float) = 0
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" "RenderPipeline"="UniversalPipeline" }
        // Bawaannya dua sisi, supaya plane tipis dan bagian dalam kardus tetap terlihat.
        Cull [_Cull]

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            half4 _BaseColor;
            half4 _CharColor;
            half4 _HeatColor;
            half4 _GlowColor;
            float4 _BurnCenter;
            float _BurnRadius;
            half _Shade;
            half _Inside;
            half _Highlight;
            half _Char;
            half _Heat;
            half _Glow;
            float _SrcBlend;
            float _DstBlend;
            float _ZWrite;
            float _Cull;
        CBUFFER_END

        struct Attributes
        {
            float4 positionOS : POSITION;
            float3 normalOS : NORMAL;
            float2 uv : TEXCOORD0;
        };
        ENDHLSL

        Pass
        {
            Name "Forward"
            Tags { "LightMode"="UniversalForwardOnly" }
            Blend [_SrcBlend] [_DstBlend], One OneMinusSrcAlpha
            ZWrite [_ZWrite]

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
                float3 normalWS : TEXCOORD2;
                float3 pattern : TEXCOORD3;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.uv = TRANSFORM_TEX(input.uv, _BaseMap);
                // Pola menempel di barang, dan ukurannya tidak terpengaruh skala FBX.
                float3 scale = float3(
                    length(TransformObjectToWorldDir(float3(1,0,0), false)),
                    length(TransformObjectToWorldDir(float3(0,1,0), false)),
                    length(TransformObjectToWorldDir(float3(0,0,1), false)));
                output.pattern = input.positionOS.xyz * scale;
                return output;
            }

            float Hash(float3 p)
            {
                p = frac(p * 0.3183099 + 0.1);
                p *= 17.0;
                return frac(p.x * p.y * p.z * (p.x + p.y + p.z));
            }

            float Noise(float3 p)
            {
                float3 i = floor(p);
                float3 f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                return lerp(
                    lerp(lerp(Hash(i), Hash(i + float3(1,0,0)), f.x),
                         lerp(Hash(i + float3(0,1,0)), Hash(i + float3(1,1,0)), f.x), f.y),
                    lerp(lerp(Hash(i + float3(0,0,1)), Hash(i + float3(1,0,1)), f.x),
                         lerp(Hash(i + float3(0,1,1)), Hash(i + float3(1,1,1)), f.x), f.y),
                    f.z);
            }

            half4 Frag(Varyings input, bool frontFace : SV_IsFrontFace) : SV_Target
            {
                float3 normal = normalize(input.normalWS) * (frontFace ? 1.0 : -1.0);
                Light light = GetMainLight(TransformWorldToShadowCoord(input.positionWS));
                half facing = dot(normal, light.direction);
                half band = 0.5 * smoothstep(0.0, 0.04, facing) + 0.5 * smoothstep(0.62, 0.66, facing);
                half shade = lerp(1.0 - _Shade, 1.0, band * light.shadowAttenuation) * (frontFace ? 1.0 : 1.0 - _Inside);
                half4 base = _BaseColor * SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv);
                half3 color = base.rgb * shade;

                float noise = Noise(input.pattern * 5.0) * 0.65 + Noise(input.pattern * 13.0) * 0.35;
                float fire = distance(input.positionWS, TransformObjectToWorld(_BurnCenter.xyz)) + (noise - 0.5) * 0.5;
                half burned = 1.0 - smoothstep(_BurnRadius - 0.22, _BurnRadius, fire);
                half edge = smoothstep(_BurnRadius - 0.34, _BurnRadius - 0.08, fire) *
                    (1.0 - smoothstep(_BurnRadius - 0.08, _BurnRadius + 0.06, fire));
                color = lerp(color, _CharColor.rgb * (0.7 + 0.9 * noise) * shade, burned * _Char);
                color += _HeatColor.rgb * _Heat * (edge + burned * 0.45 * smoothstep(0.45, 0.75, noise));
                color = lerp(color, half3(1.0, 1.0, 1.0), _Highlight * 0.22);
                // Nyala dari dalam: gas yang disetrum, kaca cair, lampu indikator.
                color += _GlowColor.rgb * _Glow * (0.75 + 0.25 * band);
                return half4(color, base.a);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }
            ZWrite On
            ColorMask 0

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            float3 _LightDirection;

            float4 Vert(Attributes input) : SV_POSITION
            {
                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
                float3 normalWS = TransformObjectToWorldNormal(input.normalOS);
                return ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(positionWS, normalWS, _LightDirection)));
            }

            half4 Frag() : SV_Target { return 0; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode"="DepthOnly" }
            ZWrite On
            ColorMask R

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            float4 Vert(Attributes input) : SV_POSITION { return TransformObjectToHClip(input.positionOS.xyz); }
            half4 Frag(float4 positionCS : SV_POSITION) : SV_Target { return positionCS.z; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormalsOnly"
            Tags { "LightMode"="DepthNormalsOnly" }
            ZWrite On

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                return output;
            }

            half4 Frag(Varyings input, bool frontFace : SV_IsFrontFace) : SV_Target
            {
                return half4(normalize(input.normalWS) * (frontFace ? 1.0 : -1.0), 0.0);
            }
            ENDHLSL
        }
    }
}
