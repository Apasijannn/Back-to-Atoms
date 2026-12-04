Shader "Urai/Tutorial Spotlight"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Cull Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "UnityCG.cginc"

            float2 _CanvasSize;
            float4 _FocusA;
            float4 _FocusB;
            float2 _Radius;

            struct Input
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
            };

            struct Varyings
            {
                float4 vertex : SV_POSITION;
                float2 position : TEXCOORD0;
                fixed4 color : COLOR;
            };

            Varyings Vert(Input input)
            {
                Varyings output;
                output.vertex = UnityObjectToClipPos(input.vertex);
                output.position = input.uv * _CanvasSize;
                output.color = input.color;
                return output;
            }

            float LightAt(float2 position, float4 focus, float radius)
            {
                float2 q = abs(position - focus.xy) - focus.zw + radius;
                float distance = length(max(q, 0.0)) + min(max(q.x, q.y), 0.0) - radius;
                float valid = step(0.01, min(focus.z, focus.w));
                return valid * (1.0 - smoothstep(-4.0, 10.0, distance));
            }

            fixed4 Frag(Varyings input) : SV_Target
            {
                float lit = max(LightAt(input.position, _FocusA, _Radius.x),
                                LightAt(input.position, _FocusB, _Radius.y));
                return fixed4(input.color.rgb, input.color.a * (1.0 - lit));
            }
            ENDCG
        }
    }
}
