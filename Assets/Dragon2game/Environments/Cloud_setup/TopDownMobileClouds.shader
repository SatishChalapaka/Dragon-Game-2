Shader "Custom/TopDownMobileClouds"
{
    Properties
    {
        [Header(Noise Settings)]
        [Toggle(_USE_CUSTOM_TEXTURE)] _UseCustomTexture ("Use Custom Noise Texture", Float) = 0
        _NoiseTex ("Cloud Noise Texture (R)", 2D) = "white" {}
        _NoiseScale ("Noise Scale", Float) = 3.0
        _NoiseDetail ("Procedural Detail (Octaves)", Range(1, 3)) = 2
        _ScrollSpeed ("Wind Scroll Speed (XY)", Vector) = (0.05, 0.03, 0, 0)

        [Header(Cloud Appearance)]
        _CloudColor ("Cloud Lit Color", Color) = (1, 1, 1, 1)
        _ShadowColor ("Cloud Shadow Color", Color) = (0.55, 0.62, 0.72, 1)
        _Coverage ("Cloud Coverage", Range(0, 1)) = 0.5
        _Softness ("Edge Softness", Range(0.01, 0.5)) = 0.15
        _Opacity ("Overall Opacity", Range(0, 1)) = 0.9

        [Header(Mobile 3D Parallax Depth)]
        [IntRange] _ParallaxSteps ("Depth Layers (Mobile: 2-4)", Range(1, 6)) = 3
        _ParallaxDepth ("3D Thickness / Depth", Range(0, 0.2)) = 0.05
        _ShadowOffset ("Fake Sun Shadow Offset (XY)", Vector) = (0.02, 0.02, 0, 0)

        [Header(Clearance Mask)]
        [KeywordEnum(None, Radial, Vertical, Horizontal)] _MaskMode ("Mask Shape", Float) = 1
        [Toggle] _InvertMask ("Invert Mask (Keep Clouds Inside)", Float) = 0
        _MaskCenter ("Mask Center (UV XY)", Vector) = (0.5, 0.5, 0, 0)
        _MaskRadius ("Clearance Size / Width", Range(0, 1)) = 0.25
        _MaskFalloff ("Mask Edge Feathering", Range(0.01, 0.5)) = 0.15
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
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Back

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            // Mobile-friendly shader variants
            #pragma shader_feature_local _USE_CUSTOM_TEXTURE
            #pragma shader_feature_local _MASKMODE_NONE _MASKMODE_RADIAL _MASKMODE_VERTICAL _MASKMODE_HORIZONTAL

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 viewDirTS : TEXCOORD1;
                float4 color : COLOR;
            };

            TEXTURE2D(_NoiseTex);
            SAMPLER(sampler_NoiseTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _NoiseTex_ST;
                float _NoiseScale;
                float _NoiseDetail;
                float4 _ScrollSpeed;

                half4 _CloudColor;
                half4 _ShadowColor;
                half _Coverage;
                half _Softness;
                half _Opacity;

                int _ParallaxSteps;
                half _ParallaxDepth;
                float4 _ShadowOffset;

                half _InvertMask;
                float4 _MaskCenter;
                half _MaskRadius;
                half _MaskFalloff;
            CBUFFER_END

            // ---------------------------------------------------------
            // Fast Mobile Procedural Value Noise
            // ---------------------------------------------------------
            inline half Hash21(float2 p)
            {
                p = frac(p * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
            }

            half ValueNoise(float2 uv)
            {
                float2 i = floor(uv);
                float2 f = frac(uv);
                f = f * f * (3.0 - 2.0 * f); // Smoothstep interpolation

                half a = Hash21(i);
                half b = Hash21(i + float2(1.0, 0.0));
                half c = Hash21(i + float2(0.0, 1.0));
                half d = Hash21(i + float2(1.0, 1.0));

                return lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y);
            }

            half ProceduralFBM(float2 uv)
            {
                half value = 0.0;
                half amp = 0.5;
                
                // Unrolled/capped loop for mobile ALU efficiency
                int octaves = (int)_NoiseDetail;
                for (int i = 0; i < octaves; i++)
                {
                    value += amp * ValueNoise(uv);
                    uv = uv * 2.03 + float2(17.1, 31.7);
                    amp *= 0.5;
                }
                return value;
            }

            // ---------------------------------------------------------
            // Unified Noise Sampler (Texture vs Procedural)
            // ---------------------------------------------------------
            half SampleCloudDensity(float2 uv)
            {
                float2 scrolledUV = uv * _NoiseScale + (_Time.y * _ScrollSpeed.xy);
                
                #if defined(_USE_CUSTOM_TEXTURE)
                    return SAMPLE_TEXTURE2D(_NoiseTex, sampler_NoiseTex, scrolledUV).r;
                #else
                    return ProceduralFBM(scrolledUV);
                #endif
            }

            // ---------------------------------------------------------
            // Clearance Mask Calculator
            // ---------------------------------------------------------
            half CalculateMask(float2 uv)
            {
                #if defined(_MASKMODE_NONE)
                    return 1.0;
                #else
                    half dist = 0.0;
                    #if defined(_MASKMODE_RADIAL)
                        dist = distance(uv, _MaskCenter.xy);
                    #elif defined(_MASKMODE_VERTICAL)
                        // Clears a vertical strip along X
                        dist = abs(uv.x - _MaskCenter.x);
                    #elif defined(_MASKMODE_HORIZONTAL)
                        // Clears a horizontal strip along Y
                        dist = abs(uv.y - _MaskCenter.y);
                    #endif

                    half mask = smoothstep(_MaskRadius, _MaskRadius + _MaskFalloff, dist);
                    return lerp(mask, 1.0 - mask, _InvertMask);
                #endif
            }

            // ---------------------------------------------------------
            // Vertex Shader
            // ---------------------------------------------------------
            Varyings vert(Attributes input)
            {
                Varyings output;
                VertexPositionInputs posInputs = GetVertexPositionInputs(input.positionOS.xyz);
                output.positionCS = posInputs.positionCS;
                output.uv = input.uv;
                output.color = input.color;

                // Calculate view vector in object/tangent space for top-down plane
                float3 viewDirWS = GetWorldSpaceNormalizeViewDir(posInputs.positionWS);
                float3 viewDirOS = TransformWorldToObjectDir(viewDirWS);
                
                // Normalize Z to prevent extreme stretching at shallow angles
                output.viewDirTS = viewDirOS / max(abs(viewDirOS.y), 0.25);

                return output;
            }

            // ---------------------------------------------------------
            // Fragment Shader
            // ---------------------------------------------------------
            half4 frag(Varyings input) : SV_Target
            {
                // 1. Evaluate Clearance Mask first (early out optimization)
                half mask = CalculateMask(input.uv);
                if (mask <= 0.001) discard;

                // 2. Mobile 3D Parallax Raymarching Loop
                half totalDensity = 0.0;
                half totalLight = 0.0;
                
                int steps = max(1, _ParallaxSteps);
                half stepWeight = 1.0 / (half)steps;
                float2 parallaxOffset = input.viewDirTS.xz * (_ParallaxDepth / (half)steps);

                half threshold = 1.0 - _Coverage;

                for (int i = 0; i < steps; i++)
                {
                    // Offset UVs deeper into the plane per step
                    float2 layerUV = input.uv - (parallaxOffset * i);
                    
                    half rawNoise = SampleCloudDensity(layerUV);
                    half layerDensity = smoothstep(threshold - _Softness, threshold + _Softness, rawNoise);

                    // Sample slightly offset toward "sun" for cheap volumetric self-shadowing
                    half shadowNoise = SampleCloudDensity(layerUV + _ShadowOffset.xy);
                    half shadowDensity = smoothstep(threshold - _Softness, threshold + _Softness, shadowNoise);
                    
                    // Higher layers receive more light; occluded areas get shadowed
                    half heightGradient = 1.0 - ((half)i * stepWeight);
                    half lighting = saturate(heightGradient - (shadowDensity * 0.5) + 0.35);

                    totalDensity += layerDensity * stepWeight;
                    totalLight += lighting * layerDensity * stepWeight;
                }

                // Normalize lighting across accumulated density
                half finalLight = totalDensity > 0.001 ? saturate(totalLight / totalDensity) : 1.0;
                half3 finalRGB = lerp(_ShadowColor.rgb, _CloudColor.rgb, finalLight);

                // Apply mask, opacity, and vertex color tinting
                half finalAlpha = saturate(totalDensity * mask * _Opacity * input.color.a);
                finalRGB *= input.color.rgb;

                return half4(finalRGB, finalAlpha);
            }
            ENDHLSL
        }
    }
    Fallback "Universal Render Pipeline/Unlit"
}