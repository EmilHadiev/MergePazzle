Shader "Custom/Laser Bolt"
{
    Properties
    {
        [Header(Texture)]
        _MainTex ("Texture (optional)", 2D) = "white" {}

        [Header(Colors)]
        _CoreColor ("Core Color", Color) = (1, 0.9, 0.75, 1)
        _GlowColor ("Glow Color", Color) = (1, 0.02, 0.01, 1)
        _HotCore ("Hot Core", Range(0, 1)) = 0.7

        [Header(Shape)]
        _CoreWidth ("Core Width", Range(0.01, 1)) = 0.5
        _GlowWidth ("Glow Width", Range(0.05, 1)) = 1
        _EndSoftness ("End Softness", Range(0.01, 0.5)) = 0.1
        _CorePower ("Core Power", Range(0.5, 8)) = 1.2
        _ForwardOffset ("Forward Offset", Range(0, 1)) = 0

        [Header(Energy)]
        _Intensity ("Intensity", Range(0, 20)) = 15
        _PulseSpeed ("Pulse Speed", Float) = 30
        _PulseAmount ("Pulse Amount", Range(0, 1)) = 0.12
        _PulseFrequency ("Pulse Frequency", Float) = 14
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
            "IgnoreProjector" = "True"
            "PreviewType" = "Plane"
        }

        ZWrite Off
        Cull Off
        Lighting Off

        CGINCLUDE
        #include "UnityCG.cginc"

        struct appdata_t
        {
            float4 vertex : POSITION;
            float2 uv : TEXCOORD0;
        };

        struct v2f
        {
            float4 pos : SV_POSITION;
            float2 uv : TEXCOORD0;
        };

        sampler2D _MainTex;
        float4 _MainTex_ST;

        float4 _CoreColor;
        float4 _GlowColor;
        float _HotCore;
        float _CoreWidth;
        float _GlowWidth;
        float _EndSoftness;
        float _CorePower;
        float _ForwardOffset;
        float _Intensity;
        float _PulseSpeed;
        float _PulseAmount;
        float _PulseFrequency;

        v2f vert(appdata_t v)
        {
            v2f o;

            // Квад всегда разворачиваем к камере, сохраняя ось длины болта.
            float3 lengthAxis = normalize(mul((float3x3)unity_ObjectToWorld, float3(0.0, 1.0, 0.0)));
            float3 objectScale = float3(
                length(mul((float3x3)unity_ObjectToWorld, float3(1.0, 0.0, 0.0))),
                length(mul((float3x3)unity_ObjectToWorld, float3(0.0, 1.0, 0.0))),
                length(mul((float3x3)unity_ObjectToWorld, float3(0.0, 0.0, 1.0))));

            float boltWidth = objectScale.x;
            float boltLength = objectScale.y;
            float3 center = mul(unity_ObjectToWorld, float4(0.0, 0.0, 0.0, 1.0)).xyz;
            center += lengthAxis * (boltLength * _ForwardOffset);

            float3 viewDir = normalize(_WorldSpaceCameraPos.xyz - center);
            float3 side = cross(lengthAxis, viewDir);
            float sideLength = length(side);

            if (sideLength < 0.0001)
            {
                side = cross(lengthAxis, float3(0.0, 0.0, 1.0));

                if (length(side) < 0.0001)
                {
                    side = float3(1.0, 0.0, 0.0);
                }
            }

            side = normalize(side);

            float3 worldPos = center
                + side * (v.vertex.x * boltWidth)
                + lengthAxis * (v.vertex.y * boltLength);

            o.pos = mul(UNITY_MATRIX_VP, float4(worldPos, 1.0));
            o.uv = TRANSFORM_TEX(v.uv, _MainTex);
            return o;
        }

        float GetLengthMask(float2 uv)
        {
            return smoothstep(0.0, _EndSoftness, uv.y) *
                   smoothstep(0.0, _EndSoftness, 1.0 - uv.y);
        }

        float GetPulse(float2 uv)
        {
            return 1.0 - _PulseAmount * 0.5 +
                   _PulseAmount * 0.5 *
                   sin(uv.y * _PulseFrequency + _Time.y * _PulseSpeed);
        }
        ENDCG

        // Широкий аддитивный ореол.
        Pass
        {
            Name "GLOW"
            Blend One One

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment fragGlow
            #pragma target 2.5

            float4 fragGlow(v2f i) : SV_Target
            {
                float2 uv = i.uv;
                float x = abs(uv.x - 0.5) * 2.0;
                float lengthMask = GetLengthMask(uv);
                float taper = pow(saturate(lengthMask), 0.35);

                float glow = saturate(1.0 - x / max(_GlowWidth * taper, 0.001));
                glow = pow(glow, 1.6) * lengthMask;

                float pulse = GetPulse(uv);
                float3 color = _GlowColor.rgb * glow * _Intensity * 0.85 * pulse;
                return float4(color, 1.0);
            }
            ENDCG
        }

        // Плотное ядро, чтобы лазер не терялся на светлом фоне.
        Pass
        {
            Name "CORE"
            Blend SrcAlpha OneMinusSrcAlpha

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment fragCore
            #pragma target 2.5

            float4 fragCore(v2f i) : SV_Target
            {
                float2 uv = i.uv;
                float x = abs(uv.x - 0.5) * 2.0;
                float lengthMask = GetLengthMask(uv);
                float taper = pow(saturate(lengthMask), 0.35);

                float coreProfile = saturate(1.0 - x / max(_CoreWidth * taper, 0.001));
                coreProfile = pow(coreProfile, _CorePower);

                float core = coreProfile * lengthMask;
                float hot = pow(coreProfile, 4.0) * _HotCore;
                float3 coreRgb = lerp(_CoreColor.rgb, float3(1.0, 0.96, 0.9), hot);

                float pulse = GetPulse(uv);
                float3 color = coreRgb * _Intensity * pulse;
                float alpha = saturate(core * pulse);
                return float4(color, alpha);
            }
            ENDCG
        }
    }

    Fallback Off
}
