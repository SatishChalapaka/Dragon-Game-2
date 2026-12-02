Shader "Custom/MobileCrescentShield"
{
    Properties
    {
        [Header(Colors and Glow)]
        [HDR] _RimColor ("Leading Edge / Rim Color", Color) = (0.15, 0.95, 1.0, 1.0)
        [HDR] _CoreColor ("Inner Shield Tint", Color) = (0.0, 0.55, 0.85, 0.35)
        _OverallAlpha ("Master Opacity", Range(0, 2)) = 1.0

        [Header(Fresnel Rim Settings)]
        _FresnelPower ("Rim Sharpness (Fresnel Power)", Range(0.5, 8.0)) = 2.5
        _RimIntensity ("Rim Brightness", Range(0, 5)) = 1.8

        [Header(Shape Mode Full Half Crescent)]
        [KeywordEnum(Full, Half, Crescent)] _ShieldShape ("Shield Coverage Mode", Float) = 2
        _Direction ("Shield Facing Axis (Object Space)", Vector) = (0, 0, 1, 0)
        _Coverage ("Arc Length (Full to Half to Crescent)", Range(-1.0, 1.0)) = 0.15
        _EdgeSoftness ("Back Fade Gradient Softness", Range(0.01, 1.5)) = 0.45

        [Header(Crescent Inner Cutout)]
        _CrescentCutout ("Crescent Inner Hollow", Range(0.0, 1.5)) = 0.45
        _CrescentSoftness ("Crescent Inner Fade", Range(0.05, 1.0)) = 0.35

        [Header(Optional Energy Flow Texture)]
        [Toggle(_USE_ENERGY_TEX)] _UseEnergyTex ("Enable Scrolling Energy Texture", Float) = 0
        _EnergyTex ("Energy Pattern Texture (R)", 2D) = "white" {}
        _EnergyScale ("Pattern Tiling", Float) = 2.0
        _ScrollSpeed ("Flow Speed (XY)", Vector) = (0.0, -0.4, 0, 0)
        _PatternStrength ("Pattern Visibility", Range(0, 1)) = 0.35

        [Header(Render Settings)]
        [Enum(UnityEngine.Rendering.CullMode)] _CullMode ("Cull Mode (Back or Off)", Float) = 2
    }

    SubShader
    {
        Tags 
        { 
            "RenderType" = "Transparent" 
            "Queue" = "Transparent" 
            "RenderPipeline" = "UniversalPipeline"
            "IgnoreProjector" = "True"
        }

        Pass
        {
            Name "ShieldForward"
            Tags { "LightMode" = "UniversalForward" }

            // Additive-friendly alpha blend for luminous energy look on mobile
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull [_CullMode]

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            // Compile-time keyword stripping for zero unused branch cost on mobile GPUs
            #pragma shader_feature_local _SHIELDSHAPE_FULL _SHIELDSHAPE_HALF _SHIELDSHAPE_CRESCENT
            #pragma shader_feature_local _USE_ENERGY_TEX

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 positionOS : TEXCOORD1;
                float3 normalWS : TEXCOORD2;
                float3 viewDirWS : TEXCOORD3;
                float4 color : COLOR;
            };

            TEXTURE2D(_EnergyTex);
            SAMPLER(sampler_EnergyTex);

            CBUFFER_START(UnityPerMaterial)
                half4 _RimColor;
                half4 _CoreColor;
                half _OverallAlpha;

                half _FresnelPower;
                half _RimIntensity;

                float4 _Direction;
                half _Coverage;
                half _EdgeSoftness;

                half _CrescentCutout;
                half _CrescentSoftness;

                float4 _EnergyTex_ST;
                float _EnergyScale;
                float4 _ScrollSpeed;
                half _PatternStrength;
            CBUFFER_END

            Varyings vert(Attributes input)
            {
                Varyings output;
                VertexPositionInputs posInputs = GetVertexPositionInputs(input.positionOS.xyz);
                VertexNormalInputs normInputs = GetVertexNormalInputs(input.normalOS);

                output.positionCS = posInputs.positionCS;
                output.positionOS = input.positionOS.xyz;
                output.normalWS = normInputs.normalWS;
                output.viewDirWS = GetWorldSpaceNormalizeViewDir(posInputs.positionWS);
                output.uv = input.uv;
                output.color = input.color;

                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                // 1. Normalize interpolated vectors
                half3 normalWS = normalize(input.normalWS);
                half3 viewDirWS = normalize(input.viewDirWS);
                
                // Support double-sided rendering cleanly if Cull Off is chosen
                half ndotv = abs(dot(normalWS, viewDirWS));

                // 2. Fresnel Rim Calculation (creates the bright outer arc)
                half fresnel = pow(saturate(1.0 - ndotv), _FresnelPower);

                // 3. Directional Shape Masking (Object Space)
                half shapeMask = 1.0;

                #if !defined(_SHIELDSHAPE_FULL)
                    // Normalize object-space position & facing vector
                    half3 dirOS = normalize(input.positionOS + 1e-5);
                    half3 facingAxis = normalize(_Direction.xyz + 1e-5);
                    
                    // alignment: +1 at front tip of shield, 0 at equator, -1 at back
                    half alignment = dot(dirOS, facingAxis);

                    // Outer arc fade (Controls Half vs Partial Dome)
                    half outerMask = smoothstep(_Coverage - _EdgeSoftness, _Coverage + _EdgeSoftness, alignment);

                    #if defined(_SHIELDSHAPE_HALF)
                        shapeMask = outerMask;
                    #elif defined(_SHIELDSHAPE_CRESCENT)
                        // Carves out the inner/back curve to form a true crescent moon / shockwave arc
                        // Combines directional gradient with center-facing transparency
                        half centerHollow = smoothstep(_CrescentCutout - _CrescentSoftness, _CrescentCutout + _CrescentSoftness, 1.0 - ndotv + (alignment * 0.35));
                        shapeMask = outerMask * centerHollow;
                    #endif
                #endif

                // Early discard for invisible pixels to save mobile fill-rate
                if (shapeMask <= 0.002) discard;

                // 4. Optional Scrolling Energy Texture
                half energyPattern = 1.0;
                #if defined(_USE_ENERGY_TEX)
                    float2 animUV = input.uv * _EnergyScale + (_Time.y * _ScrollSpeed.xy);
                    half texSample = SAMPLE_TEXTURE2D(_EnergyTex, sampler_EnergyTex, animUV).r;
                    energyPattern = lerp(1.0, texSample, _PatternStrength);
                #endif

                // 5. Combine Rim & Core Colors
                half rimFactor = saturate(fresnel * _RimIntensity);
                half3 finalRGB = lerp(_CoreColor.rgb, _RimColor.rgb, rimFactor) * energyPattern;

                // Leading edge boost so the crescent tip glows brightest like in the reference
                finalRGB += _RimColor.rgb * (fresnel * shapeMask * 0.45);

                // Calculate smooth alpha fade
                half baseAlpha = lerp(_CoreColor.a, 1.0, rimFactor);
                half finalAlpha = saturate(baseAlpha * shapeMask * energyPattern * _OverallAlpha * input.color.a);

                return half4(finalRGB * input.color.rgb, finalAlpha);
            }
            ENDHLSL
        }
    }
    Fallback "Universal Render Pipeline/Unlit"
}