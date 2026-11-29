Shader "Custom/Unity6_UnlitBlinnPhongTriplanar"
{
    Properties
    {
        [Header(Coordinate Space and Seam Fix)]
        [Enum(World Space, 0, Local Space, 1, UV Space, 2)] _CoordSpace ("Texture Space", Float) = 0
        [Enum(World Space, 0, Local Space, 1)] _HeightSpace ("Height Calculation Space", Float) = 0
        _HeightOffset ("Height Offset (Pivot)", Float) = 0.0
        [Enum(World Space, 0, Local Space, 1)] _SlopeSpace ("Slope Calculation Space", Float) = 0
        _EnableSeamFix ("Enable Mesh-to-Mesh Seamless", Float) = 1
        _SeamNormalSmooth ("Split-Edge Normal Smoothing", Range(0.0, 1.0)) = 0.35
        _ReferenceNormalWS ("Smooth Macro Normal (World XYZ)", Vector) = (0.0, 1.0, 0.0, 0.0)

        [Header(Triplanar and Anti Tiling)]
        _TriplanarSharpness ("Triplanar Blend Sharpness", Range(1.0, 16.0)) = 4.0
        _EnableNormalMaps ("Enable Normal Maps", Float) = 1
        [Toggle(_ANTI_TILING_ON)] _EnableAntiTiling ("Anti-Tiling (Break Repetition)", Float) = 0
        _AntiTileRotation ("Anti-Tile Random Rotation", Range(0.0, 1.0)) = 1.0
        _AntiTileContrast ("Anti-Tile Blend Contrast", Range(1.0, 8.0)) = 3.0

        [Header(Layer 1 Ground Lowland)]
        [MainTexture] _GroundMap ("Ground Albedo (RGBA)", 2D) = "white" {}
        [MainColor] _GroundColor ("Ground Tint", Color) = (1, 1, 1, 1)
        [Normal] _GroundBumpMap ("Ground Normal Map", 2D) = "bump" {}
        _GroundBumpScale ("Ground Normal Strength", Range(0.0, 3.0)) = 1.0
        _GroundScale ("Ground Tiling Scale", Float) = 0.2

        [Header(Layer 2 Hilltop Highland)]
        _EnableHillLayer ("Enable Hilltop Layer", Float) = 1
        _HillMap ("Hilltop Albedo (RGBA)", 2D) = "white" {}
        _HillColor ("Hilltop Tint", Color) = (1, 1, 1, 1)
        [Normal] _HillBumpMap ("Hilltop Normal Map", 2D) = "bump" {}
        _HillBumpScale ("Hilltop Normal Strength", Range(0.0, 3.0)) = 1.0
        _HillScale ("Hilltop Tiling Scale", Float) = 0.2
        _HillStartHeight ("Hilltop Start Height", Float) = 5.0
        _HillBlendRange ("Hilltop Blend Range", Range(0.1, 50.0)) = 6.0
        _HeightNoiseScale ("Height Noise Scale", Float) = 0.08
        _HeightNoiseStrength ("Height Transition Noise", Range(0.0, 15.0)) = 2.0

        [Header(Layer 3 Cliff Steep Slope)]
        _EnableCliffLayer ("Enable Cliff Layer", Float) = 1
        _CliffMap ("Cliff Albedo (RGBA)", 2D) = "white" {}
        _CliffColor ("Cliff Tint", Color) = (1, 1, 1, 1)
        [Normal] _CliffBumpMap ("Cliff Normal Map", 2D) = "bump" {}
        _CliffBumpScale ("Cliff Normal Strength", Range(0.0, 3.0)) = 1.0
        _CliffScale ("Cliff Tiling Scale", Float) = 0.15
        _CliffSlopeThreshold ("Cliff Slope Threshold (0=Flat, 1=Vertical)", Range(0.0, 1.0)) = 0.35
        _CliffSlopeSoftness ("Cliff Slope Softness", Range(0.01, 0.5)) = 0.15
        _CliffNoiseScale ("Cliff Noise Scale", Float) = 0.08
        _CliffNoiseStrength ("Cliff Transition Noise", Range(0.0, 0.5)) = 0.0

        [Header(Layer 4 Multi Texture Noise and Color Blend)]
        [Toggle(_LAYER4_BLEND_ON)] _EnableLayer4 ("Enable Layer 4 (Noise / Vertex / Color)", Float) = 0
        [Enum(Procedural Noise, 0, Vertex Color Channel, 1, Noise x Vertex Color, 2, Color Tint Only (No Texture), 3)] _Layer4Mode ("Layer 4 Blend Mode", Float) = 0
        [Enum(Red, 0, Green, 1, Blue, 2, Alpha, 3)] _Layer4VertexChannel ("Vertex Color Channel", Float) = 0
        [Enum(World Space, 0, Local Space, 1)] _Layer4NoiseSpace ("Layer 4 Noise Space", Float) = 0
        _Layer4Map ("Layer 4 Albedo (RGBA)", 2D) = "white" {}
        _Layer4Color ("Layer 4 Tint", Color) = (1, 1, 1, 1)
        [Normal] _Layer4BumpMap ("Layer 4 Normal Map", 2D) = "bump" {}
        _Layer4BumpScale ("Layer 4 Normal Strength", Range(0.0, 3.0)) = 1.0
        _Layer4Scale ("Layer 4 Tiling Scale", Float) = 0.25
        _Layer4NoiseScale ("Layer 4 Noise Scale", Float) = 0.12
        _Layer4NoiseOctaves ("Layer 4 Noise Detail", Range(0.0, 1.0)) = 0.35
        _Layer4Threshold ("Layer 4 Threshold", Range(0.0, 1.0)) = 0.5
        _Layer4Softness ("Layer 4 Edge Softness", Range(0.01, 0.5)) = 0.15
        _Layer4Strength ("Layer 4 Blend Strength", Range(0.0, 1.0)) = 1.0
        [HDR] _Layer4Emission ("Layer 4 Emission (Crystals / Veins)", Color) = (0, 0, 0, 1)

        [Header(Biome Macro Variation and Height Gradient)]
        [Toggle(_MACRO_VARIATION_ON)] _EnableMacroVariation ("Enable Macro Color Variation (Zero Texture Cost)", Float) = 0
        _MacroNoiseScale ("Macro Noise Scale", Float) = 0.03
        _MacroColorA ("Macro Tint A", Color) = (1.0, 1.0, 1.0, 1.0)
        _MacroColorB ("Macro Tint B", Color) = (0.85, 0.9, 0.82, 1.0)
        _MacroStrength ("Macro Blend Strength", Range(0.0, 1.0)) = 0.35

        [Toggle(_HEIGHT_GRADIENT_ON)] _EnableHeightGradient ("Enable Stylized Height Gradient", Float) = 0
        _GradientLowColor ("Lowland Gradient Tint", Color) = (0.85, 0.9, 1.0, 1.0)
        _GradientHighColor ("Highland Gradient Tint", Color) = (1.0, 0.95, 0.85, 1.0)
        _GradientStartHeight ("Gradient Start Height", Float) = 0.0
        _GradientRange ("Gradient Height Range", Range(0.1, 100.0)) = 20.0

        [Header(Unlit Base Ambient and Rim)]
        _UnlitAmbient ("Unlit Ambient Color", Color) = (0.18, 0.18, 0.22, 1.0)
        [HDR] _EmissionColor ("Global Emission Color", Color) = (0, 0, 0, 1)

        [Toggle(_RIM_LIGHT_ON)] _EnableRimLight ("Enable Rim / Crystal / Snow Sheen", Float) = 0
        [HDR] _RimColor ("Rim Color", Color) = (0.6, 0.85, 1.0, 1.0)
        _RimPower ("Rim Sharpness (Power)", Range(0.5, 12.0)) = 3.5
        _RimIntensity ("Rim Intensity", Range(0.0, 3.0)) = 0.65
        _RimLayer4Mask ("Mask Rim by Layer 4", Range(0.0, 1.0)) = 0.0

        [Header(Blinn Phong Lighting)]
        [Toggle] _UseSceneMainLight ("Use Scene Main Light (Off = Custom Dir)", Float) = 1
        _CustomLightDir ("Custom Light Direction (XYZ)", Vector) = (0.4, 0.8, 0.3, 0.0)
        [HDR] _CustomLightColor ("Custom Light Color", Color) = (1.0, 0.96, 0.9, 1.0)
        _DiffuseStrength ("Diffuse Strength", Range(0.0, 2.0)) = 1.0
        _DiffuseWrap ("Diffuse Wrap", Range(0.0, 0.5)) = 0.0
        _Shininess ("Shininess (Specular Power)", Range(1.0, 256.0)) = 48.0
        _SpecularIntensity ("Specular Intensity", Range(0.0, 3.0)) = 0.65
        _SpecColor ("Specular Color", Color) = (1.0, 1.0, 1.0, 1.0)
        [Toggle] _UseAdditionalLights ("Include Point / Spot Lights", Float) = 1

        [Header(Shadows)]
        [Toggle] _ReceiveShadows ("Receive Shadows", Float) = 1
        _ShadowIntensity ("Shadow Opacity", Range(0.0, 1.0)) = 0.85
        _ShadowColor ("Shadow Tint", Color) = (0.0, 0.0, 0.0, 1.0)

        [Header(Cloud Shadows)]
        _EnableCloudShadows ("Enable Cloud Shadows", Float) = 1
        _CloudScale ("Cloud Scale (XY)", Vector) = (0.05, 0.05, 0, 0)
        _CloudSpeed ("Cloud Scroll Speed (XY)", Vector) = (0.015, -0.02, 0, 0)
        _CloudOffset ("Cloud Pattern Offset (XY)", Vector) = (0.0, 0.0, 0, 0)
        _CloudCoverage ("Cloud Coverage", Range(0.0, 1.0)) = 0.5
        _CloudSoftness ("Cloud Edge Softness", Range(0.05, 0.5)) = 0.25
        _CloudShadowStrength ("Cloud Shadow Strength", Range(0.0, 1.0)) = 0.65

        [Header(Render Settings)]
        [Enum(UnityEngine.Rendering.BlendMode)] _SrcBlend ("Src Blend", Float) = 1
        [Enum(UnityEngine.Rendering.BlendMode)] _DstBlend ("Dst Blend", Float) = 0
        [Enum(Off, 0, On, 1)] _ZWrite ("ZWrite", Float) = 1
        [Enum(UnityEngine.Rendering.CullMode)] _Cull ("Cull Mode", Float) = 2
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "Queue" = "Geometry"
            "RenderPipeline" = "UniversalPipeline"
        }

        Pass
        {
            Name "UnlitBlinnPhongTriplanarForward"
            Tags { "LightMode" = "UniversalForward" }

            Blend [_SrcBlend] [_DstBlend]
            ZWrite [_ZWrite]
            Cull [_Cull]

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #pragma multi_compile_instancing
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile _ _FORWARD_PLUS
            #pragma multi_compile_fog

            // Mobile-optimal local shader features (compile out unused features per material)
            #pragma shader_feature_local_fragment _SEAM_FIX_OFF
            #pragma shader_feature_local_fragment _NORMALMAP_OFF
            #pragma shader_feature_local_fragment _ANTI_TILING_ON
            #pragma shader_feature_local_fragment _LAYER2_HILL_OFF
            #pragma shader_feature_local_fragment _LAYER3_CLIFF_OFF
            #pragma shader_feature_local_fragment _LAYER4_BLEND_ON
            #pragma shader_feature_local_fragment _MACRO_VARIATION_ON
            #pragma shader_feature_local_fragment _HEIGHT_GRADIENT_ON
            #pragma shader_feature_local_fragment _RIM_LIGHT_ON
            #pragma shader_feature_local_fragment _CLOUD_SHADOWS_OFF

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float4 tangentOS  : TANGENT;
                float2 uv         : TEXCOORD0;
                half4  color      : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 positionWS  : TEXCOORD0;
                float3 normalWS    : TEXCOORD1;
                float3 positionOS  : TEXCOORD2;
                float3 normalOS    : TEXCOORD3;
                float3 tangentWS   : TEXCOORD4;
                float3 bitangentWS : TEXCOORD5;
                float2 uv          : TEXCOORD6;
                float  fogFactor   : TEXCOORD7;
                half4  vertexColor : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            TEXTURE2D(_GroundMap);
            SAMPLER(sampler_GroundMap);
            TEXTURE2D(_GroundBumpMap);
            SAMPLER(sampler_GroundBumpMap);

            TEXTURE2D(_HillMap);
            SAMPLER(sampler_HillMap);
            TEXTURE2D(_HillBumpMap);
            SAMPLER(sampler_HillBumpMap);

            TEXTURE2D(_CliffMap);
            SAMPLER(sampler_CliffMap);
            TEXTURE2D(_CliffBumpMap);
            SAMPLER(sampler_CliffBumpMap);

            TEXTURE2D(_Layer4Map);
            SAMPLER(sampler_Layer4Map);
            TEXTURE2D(_Layer4BumpMap);
            SAMPLER(sampler_Layer4BumpMap);

            CBUFFER_START(UnityPerMaterial)
                float  _CoordSpace;
                float  _HeightSpace;
                float  _HeightOffset;
                float  _SlopeSpace;
                float  _EnableSeamFix;
                float  _SeamNormalSmooth;
                float4 _ReferenceNormalWS;

                float  _TriplanarSharpness;
                float  _EnableNormalMaps;
                float  _EnableAntiTiling;
                float  _AntiTileRotation;
                float  _AntiTileContrast;

                half4  _GroundColor;
                float  _GroundBumpScale;
                float  _GroundScale;

                float  _EnableHillLayer;
                half4  _HillColor;
                float  _HillBumpScale;
                float  _HillScale;
                float  _HillStartHeight;
                float  _HillBlendRange;
                float  _HeightNoiseScale;
                float  _HeightNoiseStrength;

                float  _EnableCliffLayer;
                half4  _CliffColor;
                float  _CliffBumpScale;
                float  _CliffScale;
                float  _CliffSlopeThreshold;
                float  _CliffSlopeSoftness;
                float  _CliffNoiseScale;
                float  _CliffNoiseStrength;

                float  _EnableLayer4;
                float  _Layer4Mode;
                float  _Layer4VertexChannel;
                float  _Layer4NoiseSpace;
                half4  _Layer4Color;
                float  _Layer4BumpScale;
                float  _Layer4Scale;
                float  _Layer4NoiseScale;
                float  _Layer4NoiseOctaves;
                float  _Layer4Threshold;
                float  _Layer4Softness;
                float  _Layer4Strength;
                half4  _Layer4Emission;

                float  _EnableMacroVariation;
                float  _MacroNoiseScale;
                half4  _MacroColorA;
                half4  _MacroColorB;
                float  _MacroStrength;

                float  _EnableHeightGradient;
                half4  _GradientLowColor;
                half4  _GradientHighColor;
                float  _GradientStartHeight;
                float  _GradientRange;

                half4  _UnlitAmbient;
                half4  _EmissionColor;

                float  _EnableRimLight;
                half4  _RimColor;
                float  _RimPower;
                float  _RimIntensity;
                float  _RimLayer4Mask;

                float  _UseSceneMainLight;
                float4 _CustomLightDir;
                half4  _CustomLightColor;
                float  _DiffuseStrength;
                float  _DiffuseWrap;
                float  _Shininess;
                float  _SpecularIntensity;
                half4  _SpecColor;
                float  _UseAdditionalLights;

                float  _ReceiveShadows;
                float  _ShadowIntensity;
                half4  _ShadowColor;

                float  _EnableCloudShadows;
                float4 _CloudScale;
                float4 _CloudSpeed;
                float4 _CloudOffset;
                float  _CloudCoverage;
                float  _CloudSoftness;
                float  _CloudShadowStrength;
            CBUFFER_END

            float Hash21(float2 p)
            {
                p = frac(p * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
            }

            float3 Hash23(float2 p)
            {
                float3 p3 = frac(float3(p.xyx) * float3(0.1031, 0.1030, 0.0973));
                p3 += dot(p3, p3.yxz + 33.33);
                return frac((p3.xxy + p3.yzz) * p3.zyx);
            }

            float ValueNoise(float2 uv)
            {
                float2 i = floor(uv);
                float2 f = frac(uv);
                f = f * f * (3.0 - 2.0 * f);

                float a = Hash21(i);
                float b = Hash21(i + float2(1.0, 0.0));
                float c = Hash21(i + float2(0.0, 1.0));
                float d = Hash21(i + float2(1.0, 1.0));

                return lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y);
            }

            float2 RotateUV(float2 uv, float angle)
            {
                float s, c;
                sincos(angle, s, c);
                return float2(uv.x * c - uv.y * s, uv.x * s + uv.y * c);
            }

            // Triangle-grid stochastic anti-tiling sampler (only compiled when _ANTI_TILING_ON is enabled)
            half4 SampleTextureAuto(TEXTURE2D_PARAM(tex, samp), float2 uv)
            {
                #if defined(_ANTI_TILING_ON)
                    float2 duvdx = ddx(uv);
                    float2 duvdy = ddy(uv);

                    const float2x2 gridToSkewed = float2x2(1.0, -0.57735027, 0.0, 1.15470054);
                    float2 skewed = mul(gridToSkewed, uv * 3.464);

                    float2 baseId = floor(skewed);
                    float2 fracPos = frac(skewed);

                    float2 v1, v2, v3;
                    float w1, w2, w3;
                    if (fracPos.x > fracPos.y)
                    {
                        v1 = baseId;
                        v2 = baseId + float2(1.0, 0.0);
                        v3 = baseId + float2(1.0, 1.0);
                        w1 = 1.0 - fracPos.x;
                        w2 = fracPos.x - fracPos.y;
                        w3 = fracPos.y;
                    }
                    else
                    {
                        v1 = baseId;
                        v2 = baseId + float2(0.0, 1.0);
                        v3 = baseId + float2(1.0, 1.0);
                        w1 = 1.0 - fracPos.y;
                        w2 = fracPos.y - fracPos.x;
                        w3 = fracPos.x;
                    }

                    float3 h1 = Hash23(v1);
                    float3 h2 = Hash23(v2);
                    float3 h3 = Hash23(v3);

                    float a1 = h1.z * 6.2831853 * _AntiTileRotation;
                    float a2 = h2.z * 6.2831853 * _AntiTileRotation;
                    float a3 = h3.z * 6.2831853 * _AntiTileRotation;

                    half4 s1 = SAMPLE_TEXTURE2D_GRAD(tex, samp, RotateUV(uv, a1) + h1.xy, RotateUV(duvdx, a1), RotateUV(duvdy, a1));
                    half4 s2 = SAMPLE_TEXTURE2D_GRAD(tex, samp, RotateUV(uv, a2) + h2.xy, RotateUV(duvdx, a2), RotateUV(duvdy, a2));
                    half4 s3 = SAMPLE_TEXTURE2D_GRAD(tex, samp, RotateUV(uv, a3) + h3.xy, RotateUV(duvdx, a3), RotateUV(duvdy, a3));

                    float3 w = pow(float3(w1, w2, w3), _AntiTileContrast);
                    w /= max(w.x + w.y + w.z, 1e-5);

                    return s1 * (half)w.x + s2 * (half)w.y + s3 * (half)w.z;
                #else
                    return SAMPLE_TEXTURE2D(tex, samp, uv);
                #endif
            }

            // Samples Albedo and optional Normal for a single layer in World Space Triplanar (0), Local Space Triplanar (1), or UV Space (2)
            void SampleSurfaceLayer(
                TEXTURE2D_PARAM(albedoTex, albedoSamp),
                TEXTURE2D_PARAM(bumpTex, bumpSamp),
                float3 samplePos,
                float3 sampleNormal,
                half3 triWeights,
                float2 uv,
                float3x3 tangentToWorld,
                half3 geomNormalWS,
                float scale,
                float bumpScale,
                out half4 outAlbedo,
                out half3 outNormalWS)
            {
                if (_CoordSpace > 1.5)
                {
                    // Mode 2: UV Space (fastest for mobile)
                    float2 scaledUV = uv * scale * 10.0;
                    outAlbedo = SampleTextureAuto(TEXTURE2D_ARGS(albedoTex, albedoSamp), scaledUV);
                    #if !defined(_NORMALMAP_OFF)
                        half3 normalTS = UnpackNormalScale(SampleTextureAuto(TEXTURE2D_ARGS(bumpTex, bumpSamp), scaledUV), bumpScale);
                        outNormalWS = (half3)normalize(TransformTangentToWorld(normalTS, tangentToWorld));
                    #else
                        outNormalWS = geomNormalWS;
                    #endif
                    return;
                }

                // Mode 0 (World Space) or Mode 1 (Local Space) Triplanar
                float2 uvX = samplePos.zy * scale;
                float2 uvY = samplePos.xz * scale;
                float2 uvZ = samplePos.xy * scale;

                half4 colX = SampleTextureAuto(TEXTURE2D_ARGS(albedoTex, albedoSamp), uvX);
                half4 colY = SampleTextureAuto(TEXTURE2D_ARGS(albedoTex, albedoSamp), uvY);
                half4 colZ = SampleTextureAuto(TEXTURE2D_ARGS(albedoTex, albedoSamp), uvZ);
                outAlbedo = colX * triWeights.x + colY * triWeights.y + colZ * triWeights.z;

                #if !defined(_NORMALMAP_OFF)
                    half3 tnormalX = UnpackNormalScale(SampleTextureAuto(TEXTURE2D_ARGS(bumpTex, bumpSamp), uvX), bumpScale);
                    half3 tnormalY = UnpackNormalScale(SampleTextureAuto(TEXTURE2D_ARGS(bumpTex, bumpSamp), uvY), bumpScale);
                    half3 tnormalZ = UnpackNormalScale(SampleTextureAuto(TEXTURE2D_ARGS(bumpTex, bumpSamp), uvZ), bumpScale);

                    half3 axisSign = half3(
                        sampleNormal.x >= 0.0 ? 1.0h : -1.0h,
                        sampleNormal.y >= 0.0 ? 1.0h : -1.0h,
                        sampleNormal.z >= 0.0 ? 1.0h : -1.0h);
                    half3 normalX = half3(0.0h, tnormalX.y, tnormalX.x * axisSign.x) + half3((half)sampleNormal.x, 0.0h, 0.0h);
                    half3 normalY = half3(tnormalY.x, 0.0h, tnormalY.y * axisSign.y) + half3(0.0h, (half)sampleNormal.y, 0.0h);
                    half3 normalZ = half3(tnormalZ.x * axisSign.z, tnormalZ.y, 0.0h) + half3(0.0h, 0.0h, (half)sampleNormal.z);

                    half3 blendedNormal = normalize(normalX * triWeights.x + normalY * triWeights.y + normalZ * triWeights.z);
                    if (_CoordSpace > 0.5)
                    {
                        blendedNormal = (half3)TransformObjectToWorldNormal((float3)blendedNormal);
                    }
                    outNormalWS = blendedNormal;
                #else
                    outNormalWS = geomNormalWS;
                #endif
            }

            half3 ComputeBlinnPhong(
                half3 lightDir,
                half3 lightColor,
                half attenuation,
                half3 normalWS,
                half3 viewDirWS,
                half3 albedo,
                half3 shadowTint)
            {
                half rawNdotL = dot(normalWS, lightDir);
                half diffNdotL = saturate((rawNdotL + (half)_DiffuseWrap) / (1.0h + (half)_DiffuseWrap));
                half strictNdotL = saturate(rawNdotL);

                half3 halfDir = SafeNormalize(lightDir + viewDirWS);
                half NdotH = saturate(dot(normalWS, halfDir));

                half3 diffuse  = albedo * diffNdotL * (half)_DiffuseStrength;
                half3 specular = _SpecColor.rgb * pow(NdotH, (half)_Shininess) * (half)_SpecularIntensity * strictNdotL;

                return (diffuse + specular) * lightColor * attenuation * shadowTint;
            }

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                UNITY_SETUP_INSTANCE_ID(IN);
                UNITY_TRANSFER_INSTANCE_ID(IN, OUT);

                OUT.positionWS  = TransformObjectToWorld(IN.positionOS.xyz);
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);

                VertexNormalInputs normalInput = GetVertexNormalInputs(IN.normalOS, IN.tangentOS);
                OUT.normalWS    = normalInput.normalWS;
                OUT.tangentWS   = normalInput.tangentWS;
                OUT.bitangentWS = normalInput.bitangentWS;

                OUT.positionOS  = IN.positionOS.xyz;
                OUT.normalOS    = IN.normalOS;
                OUT.uv          = IN.uv;
                OUT.fogFactor   = ComputeFogFactor(OUT.positionHCS.z);
                OUT.vertexColor = IN.color;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(IN);

                // Smooth split boundary vertex normals across adjacent mesh seams
                float3 rawNormalWS  = normalize(IN.normalWS);
                #if !defined(_SEAM_FIX_OFF)
                    float3 refNormalWS  = normalize(_ReferenceNormalWS.xyz + float3(0.0, 1e-5, 0.0));
                    float3 geomNormalWS = normalize(lerp(rawNormalWS, refNormalWS, _SeamNormalSmooth));
                #else
                    float3 geomNormalWS = rawNormalWS;
                #endif

                float3x3 tangentToWorld = float3x3(
                    normalize(IN.tangentWS),
                    normalize(IN.bitangentWS),
                    geomNormalWS
                );

                // Texture Coordinate Space: 0 = World Space, 1 = Local Space, 2 = UV Space
                float3 samplePos    = (_CoordSpace > 0.5) ? IN.positionOS : IN.positionWS;
                float3 sampleNormal = (_CoordSpace > 0.5) ? normalize(IN.normalOS) : geomNormalWS;

                // Triplanar blend weights
                float3 tw = pow(abs(sampleNormal), _TriplanarSharpness);
                half3 triWeights = (half3)(tw / max(tw.x + tw.y + tw.z, 1e-5));

                // Independent Height & Slope Spaces (0 = World Space, 1 = Local Space)
                float  heightCoord = ((_HeightSpace > 0.5) ? IN.positionOS.y : IN.positionWS.y) - _HeightOffset;
                float2 heightXZ    = (_HeightSpace > 0.5) ? IN.positionOS.xz : IN.positionWS.xz;
                float3 slopeNormal = (_SlopeSpace > 0.5) ? normalize(IN.normalOS) : geomNormalWS;

                // 1. Layer 1: Ground (Always active)
                half4 baseSample;
                half3 normalWS;
                SampleSurfaceLayer(
                    TEXTURE2D_ARGS(_GroundMap, sampler_GroundMap),
                    TEXTURE2D_ARGS(_GroundBumpMap, sampler_GroundBumpMap),
                    samplePos, sampleNormal, triWeights, IN.uv, tangentToWorld, (half3)geomNormalWS, _GroundScale, _GroundBumpScale,
                    baseSample, normalWS);
                baseSample *= _GroundColor;

                // 2. Layer 2: Hilltop (Height-based, compiled out if disabled)
                #if !defined(_LAYER2_HILL_OFF)
                {
                    half4 hillAlbedo;
                    half3 hillNormal;
                    SampleSurfaceLayer(
                        TEXTURE2D_ARGS(_HillMap, sampler_HillMap),
                        TEXTURE2D_ARGS(_HillBumpMap, sampler_HillBumpMap),
                        samplePos, sampleNormal, triWeights, IN.uv, tangentToWorld, (half3)geomNormalWS, _HillScale, _HillBumpScale,
                        hillAlbedo, hillNormal);
                    hillAlbedo *= _HillColor;

                    float heightNoise = (ValueNoise(heightXZ * _HeightNoiseScale) - 0.5) * _HeightNoiseStrength;
                    half hillFactor   = (half)saturate(((heightCoord + heightNoise) - _HillStartHeight) / max(_HillBlendRange, 0.01));

                    baseSample = lerp(baseSample, hillAlbedo, hillFactor);
                    normalWS   = normalize(lerp(normalWS, hillNormal, hillFactor));
                }
                #endif

                // 3. Layer 3: Cliff (Slope-based, compiled out if disabled)
                #if !defined(_LAYER3_CLIFF_OFF)
                {
                    half4 cliffAlbedo;
                    half3 cliffNormal;
                    SampleSurfaceLayer(
                        TEXTURE2D_ARGS(_CliffMap, sampler_CliffMap),
                        TEXTURE2D_ARGS(_CliffBumpMap, sampler_CliffBumpMap),
                        samplePos, sampleNormal, triWeights, IN.uv, tangentToWorld, (half3)geomNormalWS, _CliffScale, _CliffBumpScale,
                        cliffAlbedo, cliffNormal);
                    cliffAlbedo *= _CliffColor;

                    float cliffNoise = (ValueNoise(heightXZ * _CliffNoiseScale) - 0.5) * _CliffNoiseStrength;
                    float slope = (1.0 - saturate(slopeNormal.y)) + cliffNoise;
                    half cliffFactor = (half)smoothstep(_CliffSlopeThreshold - _CliffSlopeSoftness, _CliffSlopeThreshold + _CliffSlopeSoftness, slope);

                    baseSample = lerp(baseSample, cliffAlbedo, cliffFactor);
                    normalWS   = normalize(lerp(normalWS, cliffNormal, cliffFactor));
                }
                #endif

                // 4. Layer 4: Multi-Texture / Noise / Vertex Color / Biome Overlay (compiled out if disabled)
                half layer4Mask = 0.0h;
                #if defined(_LAYER4_BLEND_ON)
                {
                    float2 l4NoiseXZ = (_Layer4NoiseSpace > 0.5) ? IN.positionOS.xz : IN.positionWS.xz;
                    float nBase = ValueNoise(l4NoiseXZ * _Layer4NoiseScale);
                    float nDetail = ValueNoise(l4NoiseXZ * (_Layer4NoiseScale * 2.37));
                    float l4Noise = lerp(nBase, nBase * 0.65 + nDetail * 0.35, _Layer4NoiseOctaves);

                    half vChan = IN.vertexColor.r;
                    if (_Layer4VertexChannel > 2.5)      vChan = IN.vertexColor.a;
                    else if (_Layer4VertexChannel > 1.5) vChan = IN.vertexColor.b;
                    else if (_Layer4VertexChannel > 0.5) vChan = IN.vertexColor.g;

                    float rawSignal = l4Noise;
                    if (_Layer4Mode > 0.5 && _Layer4Mode < 1.5)
                    {
                        // Mode 1: Vertex Color Channel
                        rawSignal = (float)vChan;
                    }
                    else if (_Layer4Mode >= 1.5 && _Layer4Mode < 2.5)
                    {
                        // Mode 2: Noise modulated by Vertex Color
                        rawSignal = l4Noise * (float)vChan;
                    }
                    // Mode 0 (Procedural Noise) and Mode 3 (Color Tint Only) both use l4Noise

                    layer4Mask = (half)(smoothstep(_Layer4Threshold - _Layer4Softness, _Layer4Threshold + _Layer4Softness, rawSignal) * _Layer4Strength);

                    if (_Layer4Mode > 2.5)
                    {
                        // Mode 3: Color Tint Only (Zero extra texture samples for mobile)
                        baseSample.rgb = lerp(baseSample.rgb, baseSample.rgb * _Layer4Color.rgb, layer4Mask);
                    }
                    else
                    {
                        half4 l4Albedo;
                        half3 l4Normal;
                        SampleSurfaceLayer(
                            TEXTURE2D_ARGS(_Layer4Map, sampler_Layer4Map),
                            TEXTURE2D_ARGS(_Layer4BumpMap, sampler_Layer4BumpMap),
                            samplePos, sampleNormal, triWeights, IN.uv, tangentToWorld, (half3)geomNormalWS, _Layer4Scale, _Layer4BumpScale,
                            l4Albedo, l4Normal);
                        l4Albedo *= _Layer4Color;

                        baseSample = lerp(baseSample, l4Albedo, layer4Mask);
                        normalWS   = normalize(lerp(normalWS, l4Normal, layer4Mask));
                    }
                }
                #endif

                // 5. Biome Macro Color Variation (Zero extra texture taps)
                #if defined(_MACRO_VARIATION_ON)
                {
                    float macroNoise = ValueNoise(heightXZ * _MacroNoiseScale);
                    half3 macroTint = lerp(_MacroColorA.rgb, _MacroColorB.rgb, (half)macroNoise);
                    baseSample.rgb = lerp(baseSample.rgb, baseSample.rgb * macroTint, (half)_MacroStrength);
                }
                #endif

                // 6. Stylized Height Color Gradient (Zero extra texture taps)
                #if defined(_HEIGHT_GRADIENT_ON)
                {
                    half gradT = (half)saturate((heightCoord - _GradientStartHeight) / max(_GradientRange, 0.01));
                    half3 gradTint = lerp(_GradientLowColor.rgb, _GradientHighColor.rgb, gradT);
                    baseSample.rgb *= gradTint;
                }
                #endif

                half3 viewDirWS = (half3)normalize(GetWorldSpaceViewDir(IN.positionWS));

                // 7. Unlit ambient base
                half3 color = baseSample.rgb * _UnlitAmbient.rgb;

                // 8. Main light + Real-time Shadows + World-Space Cloud Shadows
                float4 shadowCoord = TransformWorldToShadowCoord(IN.positionWS);
                Light mainLight = GetMainLight(shadowCoord);

                half3 mainDir   = (_UseSceneMainLight > 0.5) ? normalize((half3)mainLight.direction) : (half3)normalize(_CustomLightDir.xyz + float3(0.0, 1e-5, 0.0));
                half3 mainColor = (_UseSceneMainLight > 0.5) ? (half3)mainLight.color : _CustomLightColor.rgb;

                half mainShadow = 1.0h;
                if (_ReceiveShadows > 0.5)
                {
                    mainShadow = lerp(1.0h, (half)mainLight.shadowAttenuation, (half)_ShadowIntensity);
                }

                #if !defined(_CLOUD_SHADOWS_OFF)
                {
                    float2 cloudUV = IN.positionWS.xz * _CloudScale.xy + _CloudOffset.xy + (_Time.y * _CloudSpeed.xy);
                    float c1 = ValueNoise(cloudUV);
                    float c2 = ValueNoise(cloudUV * 2.1 - _Time.y * _CloudSpeed.xy * 0.5);
                    float cloudNoise = c1 * 0.65 + c2 * 0.35;

                    float cloudThreshold = 1.0 - _CloudCoverage;
                    float cloudMask = smoothstep(cloudThreshold - _CloudSoftness, cloudThreshold + _CloudSoftness, cloudNoise);
                    half cloudAtten = lerp(1.0h, 1.0h - (half)cloudMask, (half)_CloudShadowStrength);
                    mainShadow *= cloudAtten;
                }
                #endif

                half3 mainShadowTint = lerp(_ShadowColor.rgb, half3(1.0h, 1.0h, 1.0h), mainShadow);

                color += ComputeBlinnPhong(
                    mainDir,
                    mainColor,
                    mainShadow,
                    normalWS,
                    viewDirWS,
                    baseSample.rgb,
                    mainShadowTint
                );

                // 9. Optional Point / Spot Lights
                #if defined(_ADDITIONAL_LIGHTS)
                if (_UseAdditionalLights > 0.5)
                {
                    InputData inputData = (InputData)0;
                    inputData.positionWS = IN.positionWS;
                    inputData.normalWS = normalWS;
                    inputData.viewDirectionWS = viewDirWS;
                    inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(IN.positionHCS);

                    uint pixelLightCount = GetAdditionalLightsCount();
                    LIGHT_LOOP_BEGIN(pixelLightCount)
                        Light addLight = GetAdditionalLight(lightIndex, IN.positionWS, half4(1, 1, 1, 1));
                        if (addLight.distanceAttenuation > 0.0)
                        {
                            half addShadow = 1.0h;
                            if (_ReceiveShadows > 0.5)
                            {
                                addShadow = lerp(1.0h, (half)addLight.shadowAttenuation, (half)_ShadowIntensity);
                            }
                            half3 addShadowTint = lerp(_ShadowColor.rgb, half3(1.0h, 1.0h, 1.0h), addShadow);

                            color += ComputeBlinnPhong(
                                normalize((half3)addLight.direction),
                                (half3)addLight.color,
                                (half)addLight.distanceAttenuation * addShadow,
                                normalWS,
                                viewDirWS,
                                baseSample.rgb,
                                addShadowTint
                            );
                        }
                    LIGHT_LOOP_END
                }
                #endif

                // 10. Optional Rim / Fresnel Sheen (Snow, Crystals, Otherworldly)
                #if defined(_RIM_LIGHT_ON)
                {
                    half fresnel = pow(1.0h - saturate(dot(normalWS, viewDirWS)), (half)_RimPower);
                    half rimMask = lerp(1.0h, layer4Mask, (half)_RimLayer4Mask);
                    color += _RimColor.rgb * fresnel * (half)_RimIntensity * rimMask;
                }
                #endif

                color += _EmissionColor.rgb;
                #if defined(_LAYER4_BLEND_ON)
                    color += _Layer4Emission.rgb * layer4Mask;
                #endif

                color = MixFog(color, IN.fogFactor);

                return half4(color, baseSample.a);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }

            ZWrite On
            ZTest LEqual
            ColorMask 0
            Cull [_Cull]

            HLSLPROGRAM
            #pragma vertex ShadowPassVertex
            #pragma fragment ShadowPassFragment
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
            };

            float3 _LightDirection;
            float3 _LightPosition;

            Varyings ShadowPassVertex(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
                float3 normalWS   = TransformObjectToWorldNormal(input.normalOS);

                #if _CASTING_PUNCTUAL_LIGHT_SHADOW
                    float3 lightDirectionWS = normalize(_LightPosition - positionWS);
                #else
                    float3 lightDirectionWS = _LightDirection;
                #endif

                output.positionCS = TransformWorldToHClip(ApplyShadowBias(positionWS, normalWS, lightDirectionWS));
                #if UNITY_REVERSED_Z
                    output.positionCS.z = min(output.positionCS.z, UNITY_NEAR_CLIP_VALUE);
                #else
                    output.positionCS.z = max(output.positionCS.z, UNITY_NEAR_CLIP_VALUE);
                #endif
                return output;
            }

            half4 ShadowPassFragment(Varyings input) : SV_Target
            {
                return 0;
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }

            ZWrite On
            ColorMask R
            Cull [_Cull]

            HLSLPROGRAM
            #pragma vertex DepthOnlyVertex
            #pragma fragment DepthOnlyFragment
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
            };

            Varyings DepthOnlyVertex(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                return output;
            }

            half DepthOnlyFragment(Varyings input) : SV_Target
            {
                return input.positionCS.z;
            }
            ENDHLSL
        }
    }

    CustomEditor "Unity6_UnlitBlinnPhongTriplanarGUI"
}
