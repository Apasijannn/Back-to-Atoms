// Shader toon dua sisi dengan efek gosong dan panas.
Shader "Urai/Item Toon"
{
    Properties
    {
        [MainColor] _BaseColor("Warna", Color) = (1,1,1,1)
        [MainTexture] _BaseMap("Texture", 2D) = "white" {}
        _Shade("Kekuatan bayangan", Range(0,1)) = 0
        _Inside("Kegelapan sisi dalam", Range(0,1)) = 0.28
        _Highlight("Highlight", Range(0,1)) = 0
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
        _ShadeColor("Warna bayangan", Color) = (0.6627451,0.6509804,0.8392157,1)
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
            half4 _GlowColor;
            half4 _ShadeColor;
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

        // Pengaturan untuk semua barang sekaligus, diisi dari Assets/Art/Shaders/ToonSettings.asset.
        // Sengaja di luar Properties dan CBUFFER: kalau di dalam, nilai di tiap material yang dipakai.
        float4 _ToonShadeColor; // rgb = warna bayangan, a = 1 kalau sudah diisi
        float4 _ToonBands;      // x = batas gelap, y = batas terang, z = kehalusan tepi, w = terang tingkat tengah
        float4 _ToonLight;      // x = pengaruh warna lampu, y = gelap bayangan jatuh
        float4 _ToonChar;       // rgb = warna arang
        float4 _ToonCharSpot;   // rgb = warna bercak di arang
        float4 _ToonEmber;      // rgb = warna bara (merah oranye)
        float4 _ToonEmberCore;  // rgb = warna garis api (kuning)
        float4 _ToonBurn;       // x = ukuran bercak, y = lebar bara, z = banyak bercak, w = banyak bintik bara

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

            // Batas tajam ala toon. Lebar peralihannya satu pixel layar, supaya tegas tapi tidak bergerigi.
            half Sharp(half edge, half x)
            {
                half width = max(fwidth(x), 0.0001) * 0.75;
                return smoothstep(edge - width, edge + width, x);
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
                // Kalau ToonSettings belum terpasang (nilai global masih 0), pakai nilai bawaan.
                bool tuned = _ToonShadeColor.a > 0.5;
                float4 bands = tuned ? _ToonBands : float4(0.0, 0.62, 0.04, 0.5);
                half3 shadeColor = (tuned ? _ToonShadeColor.rgb : half3(1.0, 1.0, 1.0)) * _ShadeColor.rgb;
                half3 lightColor = lerp(half3(1.0, 1.0, 1.0), light.color, tuned ? _ToonLight.x : 1.0);

                // Bayangan jatuh: Shadow Strength di lampu dibatalkan dulu, lalu diganti nilai dari ToonSettings.
                // 1 = bayangan jatuh sama gelap dengan sisi paling gelap barang.
                // Kalau Shadow Strength belum terisi (misalnya frame pertama), pakai nilai bayangan apa adanya.
                half strength = _MainLightShadowParams.x;
                half rawShadow = strength > 0.01 ? 1.0 - (1.0 - light.shadowAttenuation) / strength : light.shadowAttenuation;
                half shadow = tuned ? lerp(1.0, saturate(rawShadow), _ToonLight.y) : light.shadowAttenuation;

                // Tiga tingkat warna: gelap, tengah, terang. Batasnya diatur di ToonSettings.
                half band = bands.w * smoothstep(bands.x, bands.x + bands.z, facing) +
                    (1.0 - bands.w) * smoothstep(bands.y, bands.y + bands.z, facing);
                half lit = band * shadow;
                half shade = lerp(1.0 - _Shade, 1.0, lit) * (frontFace ? 1.0 : 1.0 - _Inside);
                half4 base = _BaseColor * SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv);
                // Bayangan juga kena warna lampu, lalu diwarnai warna bayangan. Jadi bayangan selalu lebih gelap dari bagian terang.
                half3 lighting = shade * lightColor * lerp(shadeColor, half3(1.0, 1.0, 1.0), lit);
                half3 color = base.rgb * lighting;

                // ---------- Gosong dan bara ----------
                // Warna dan ukuran diatur di ToonSettings. Semua batasnya tajam, warnanya rata, seperti bagian toon lain.
                float4 burn = tuned ? _ToonBurn : float4(4.0, 0.16, 0.58, 0.74);
                half3 charColor = tuned ? _ToonChar.rgb : half3(0.012, 0.009, 0.008);
                half3 charSpot = tuned ? _ToonCharSpot.rgb : half3(0.04, 0.03, 0.025);
                half3 ember = tuned ? _ToonEmber.rgb : half3(0.8, 0.07, 0.015);
                half3 emberCore = tuned ? _ToonEmberCore.rgb : half3(1.0, 0.64, 0.05);

                float noise = Noise(input.pattern * burn.x) * 0.7 + Noise(input.pattern * burn.x * 2.6) * 0.3;
                // Jarak dari titik api, digeser noise supaya garis apinya tidak bulat sempurna.
                float fire = distance(input.positionWS, TransformObjectToWorld(_BurnCenter.xyz)) + (noise - 0.5) * 0.5;
                float depth = _BurnRadius - fire; // lebih dari 0 berarti sudah dilewati api
                half inside = Sharp(0.0, depth);

                // Arang: hitam pekat dengan bercak sedikit lebih terang. Tetap kena bayangan dan warna lampu.
                half3 charred = lerp(charColor, charSpot, Sharp(burn.z, noise)) * lighting;
                color = lerp(color, charred, inside * _Char);

                // Bara: kuning di garis api, merah oranye di belakangnya, dan bintik bara di dalam arang.
                // Bara menyala sendiri, jadi tidak kena bayangan.
                half front = Sharp(-0.03, depth);
                half emberBand = front * (1.0 - Sharp(burn.y, depth));
                half coreBand = front * (1.0 - Sharp(burn.y * 0.4, depth));
                half emberSpots = inside * Sharp(burn.w, noise);
                half coreSpots = inside * Sharp(burn.w + 0.1, noise);
                color = lerp(color, ember, saturate(emberBand + emberSpots) * _Heat);
                color = lerp(color, emberCore, saturate(coreBand + coreSpots) * _Heat);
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
