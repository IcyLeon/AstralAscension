Shader "Custom/URP/ArtifactBubbleTextured"
{
    Properties
    {
        _MainTex        ("Bubble Texture (RGBA)", 2D) = "white" {}
        _Opacity        ("Opacity", Range(0, 1)) = 1

        [Header(Rarity Recolor)]
        _Recolor        ("Recolor Amount (0 = original art)", Range(0, 1)) = 0
        [HDR] _ColorLow  ("Edge / Dark Color",  Color) = (0.95, 0.80, 0.40, 1)
        [HDR] _ColorHigh ("Center / Light Color", Color) = (0.96, 0.92, 0.84, 1)
        _LumMin         ("Source Luminance Min", Range(0, 1)) = 0.70
        _LumMax         ("Source Luminance Max", Range(0, 1)) = 0.95

        [Header(Motion)]
        _Wobble         ("Rim Wobble Amount", Range(0, 0.03)) = 0.006
        _WobbleSpeed    ("Wobble Speed", Range(0, 4)) = 0.8
        _PulseSpeed     ("Pulse Speed", Range(0, 6)) = 1.6
        _PulseAmount    ("Pulse Amount", Range(0, 0.4)) = 0.06

        [Header(Rim Shimmer)]
        _RimStart       ("Rim Mask Start", Range(0, 1)) = 0.62
        _RimEnd         ("Rim Mask End", Range(0, 1)) = 0.92
        _ShimmerSpeed   ("Shimmer Speed", Range(0, 6)) = 1.2
        _ShimmerIntensity ("Shimmer Intensity", Range(0, 1.5)) = 0.35
    }

    SubShader
    {
        Tags
        {
            "RenderType"="Transparent"
            "Queue"="Transparent"
            "RenderPipeline"="UniversalPipeline"
        }

        Pass
        {
            Name "Bubble"
            Tags { "LightMode"="UniversalForward" }

            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                half4 _ColorLow, _ColorHigh;
                float _Opacity, _Recolor, _LumMin, _LumMax;
                float _Wobble, _WobbleSpeed, _PulseSpeed, _PulseAmount;
                float _RimStart, _RimEnd, _ShimmerSpeed, _ShimmerIntensity;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; float2 uv : TEXCOORD0; };
            struct Varyings   { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; };

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = TRANSFORM_TEX(IN.uv, _MainTex);
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float t = _Time.y;
                float2 p = (IN.uv - 0.5) * 2.0;
                float d = length(p);

                // Gentle liquid wobble, stronger toward the rim
                float edgeW = smoothstep(0.4, 0.95, d);
                float2 warp = float2(
                    sin(IN.uv.y * 9.0 + t * _WobbleSpeed),
                    cos(IN.uv.x * 8.0 + t * _WobbleSpeed * 1.3)) * _Wobble * edgeW;

                half4 tex = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uv + warp);
                half3 col = tex.rgb;

                // Optional recolor for other rarities (remap by luminance)
                float lum = dot(col, half3(0.299, 0.587, 0.114));
                float k = saturate((lum - _LumMin) / max(_LumMax - _LumMin, 1e-4));
                half3 recolored = lerp(_ColorLow.rgb, _ColorHigh.rgb, k);
                col = lerp(col, recolored, _Recolor);

                // Slow breathing glow
                float pulse = 1.0 + sin(t * _PulseSpeed) * _PulseAmount;
                col *= pulse;

                // Light sweeping around the rim
                float ang = atan2(p.y, p.x);
                float sweep = pow(saturate(sin(ang * 2.0 - t * _ShimmerSpeed) * 0.5 + 0.5), 4.0);
                float rimMask = smoothstep(_RimStart, _RimEnd, d) * (1.0 - smoothstep(_RimEnd, 1.0, d));
                col += _ColorHigh.rgb * sweep * rimMask * _ShimmerIntensity * tex.a;

                return half4(col, tex.a * _Opacity);
            }
            ENDHLSL
        }
    }
}
