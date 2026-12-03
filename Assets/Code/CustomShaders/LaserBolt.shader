Shader "Custom/Laser Bolt"
{
    Properties
    {
        [Header(Texture)]
        _MainTex ("Texture (optional)", 2D) = "white" {}

        [Header(Colors)]
        _CoreColor ("Core Color", Color) = (1, 0.9, 0.75, 1)
        _GlowColor ("Glow Color", Color) = (1, 0.02, 0.01, 1)

        [Header(Shape)]
        _CoreWidth ("Core Width", Range(0.01, 1)) = 0.42
        _GlowWidth ("Glow Width", Range(0.05, 1)) = 0.9
        _EndSoftness ("End Softness", Range(0.01, 0.5)) = 0.08
        _CorePower ("Core Power", Range(0.5, 8)) = 1.5
        _ForwardOffset ("Forward Offset", Range(0, 1)) = 0

        [Header(Energy)]
        _Intensity ("Intensity", Range(0, 10)) = 5
        _PulseSpeed ("Pulse Speed", Float) = 30
        _PulseAmount ("Pulse Amount", Range(0, 1)) = 0.08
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

        Blend SrcAlpha One
        ZWrite Off
        Cull Off
        Lighting Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.5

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

            fixed4 _CoreColor;
            fixed4 _GlowColor;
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

            fixed4 frag(v2f i) : SV_Target
            {
                float2 uv = i.uv;

                // Поперечный профиль: белое ядро и красный ореол.
                float x = abs(uv.x - 0.5) * 2.0;
                float lengthMask = smoothstep(0.0, _EndSoftness, uv.y) *
                                   smoothstep(0.0, _EndSoftness, 1.0 - uv.y);
                float taper = pow(saturate(lengthMask), 0.35);

                float core = saturate(1.0 - x / max(_CoreWidth * taper, 0.001));
                core = pow(core, _CorePower);

                float glow = saturate(1.0 - x / max(_GlowWidth * taper, 0.001));
                glow = pow(glow, 1.6) * lengthMask;

                // Небольшая пульсация энергии вдоль болта.
                float pulse = 1.0 - _PulseAmount * 0.5 +
                              _PulseAmount * 0.5 *
                              sin((uv.y * _PulseFrequency + _Time.y * _PulseSpeed));

                fixed3 coreColor = _CoreColor.rgb * core * _Intensity * pulse;
                fixed3 glowColor = _GlowColor.rgb * glow * _Intensity * 0.55;
                fixed3 color = coreColor + glowColor;
                fixed alpha = saturate((core + glow * 0.7) * lengthMask * pulse);

                fixed4 tex = tex2D(_MainTex, uv);
                return fixed4(color * tex.rgb, alpha * tex.a);
            }
            ENDCG
        }
    }

    Fallback Off
}
