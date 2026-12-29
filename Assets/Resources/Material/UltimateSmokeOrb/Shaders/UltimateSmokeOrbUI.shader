Shader "UI/URP/Ultimate Smoke Orb"
{
    Properties
    {
        [PerRendererData] _MainTex ("Texture (unused)", 2D) = "white" {}
        _Tint ("Smoke Tint", Color) = (0.58, 0.25, 1.0, 1.0)
        _SmokeScale ("Smoke Scale", Range(1, 8)) = 4.2
        _Swirl ("Domain Warp / Swirl", Range(0, 2)) = 1.0
        _Density ("Smoke Density", Range(0, 2)) = 1.15
        _RimWidth ("Orb Shell Width", Range(0.04, 0.30)) = 0.17
        _Intensity ("Intensity", Range(0, 2)) = 1.0
        _Speed ("Flow Speed", Range(0, 3)) = 1.0
        _PulseAmount ("Pulse Amount", Range(0, 0.5)) = 0.08
        _PulseSpeed ("Pulse Speed", Range(0, 8)) = 2.0
        [HideInInspector] _ClipRect ("Clip Rect", Vector) = (-32767, -32767, 32767, 32767)

        // Standard UGUI stencil / clipping properties.
        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
        [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            Name "UIUnlitSmokeOrb"
            Tags { "LightMode"="UniversalForward" }

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "UltimateSmokeOrbFunctions.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
                float2 positionUI : TEXCOORD1;
            };

            CBUFFER_START(UnityPerMaterial)
                float4 _Tint;
                float4 _ClipRect;
                float _SmokeScale;
                float _Swirl;
                float _Density;
                float _RimWidth;
                float _Intensity;
                float _Speed;
                float _PulseAmount;
                float _PulseSpeed;
            CBUFFER_END

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionHCS = TransformObjectToHClip(input.positionOS.xyz);
                output.positionUI = input.positionOS.xy;
                output.color = input.color;
                output.uv = input.uv;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float3 effectColor;
                float effectAlpha;

                UltimateSmokeOrb_float(
                    input.uv,
                    _Time.y,
                    _SmokeScale,
                    _Swirl,
                    _Density,
                    _RimWidth,
                    _Intensity,
                    _Speed,
                    _PulseAmount,
                    _PulseSpeed,
                    _Tint,
                    effectColor,
                    effectAlpha
                );

                float4 finalColor = float4(effectColor, effectAlpha) * input.color;

                #ifdef UNITY_UI_CLIP_RECT
                    float2 inside = step(_ClipRect.xy, input.positionUI) * step(input.positionUI, _ClipRect.zw);
                    finalColor.a *= inside.x * inside.y;
                #endif

                #ifdef UNITY_UI_ALPHACLIP
                    clip(finalColor.a - 0.001);
                #endif

                return finalColor;
            }
            ENDHLSL
        }
    }
}
