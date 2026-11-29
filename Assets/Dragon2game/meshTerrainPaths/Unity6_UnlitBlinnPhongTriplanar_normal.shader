Shader "Custom/Unity6_UnlitBlinnPhongTriplanarNormal"
{
    Properties
    {
        [Header(Coordinate Space and Seam Fix)]
        [Enum(World Space, 0, Local Space, 1, UV Space, 2)] _CoordSpace ("Coordinate Space", Float) = 0
        _SeamNormalSmooth ("Split-Edge Normal Smoothing", Range(0.0, 1.0)) = 0.35
        _ReferenceNormalWS ("Smooth Macro Normal (World XYZ)", Vector) = (0.0, 1.0, 0.0, 0.0)

        [Header(Triplanar and Anti Tiling)]
        _TriplanarSharpness ("Triplanar Blend Sharpness", Range(1.0, 16.0)) = 4.0
        [Toggle] _EnableAntiTiling ("Anti-Tiling (Break Repetition)", Float) = 1
        _AntiTileRotation ("Anti-Tile Random Rotation", Range(0.0, 1.0)) = 1.0
        _AntiTileContrast ("Anti-Tile Blend Contrast", Range(1.0, 8.0)) = 3.0

        [Header(Layer 1 Ground Lowland)]
        [MainTexture] _GroundMap ("Ground Albedo (RGBA)", 2D) = "white" {}
        [MainColor] _GroundColor ("Ground Tint", Color) = (1, 1, 1, 1)
        [Normal] _GroundBumpMap ("Ground Normal Map", 2D) = "bump" {}
        _GroundBumpScale ("Ground Normal Strength", Range(0.0, 3.0)) = 1.0
        _GroundScale ("Ground World Tiling Scale", Float) = 0.2

        [Header(Layer 2 Hilltop Highland)]
        _HillMap ("Hilltop Albedo (RGBA)", 2D) = "white" {}
        _HillColor ("Hilltop Tint", Color) = (1, 1, 1, 1)
        [Normal] _HillBumpMap ("Hilltop Normal Map", 2D) = "bump" {}
        _HillBumpScale ("Hilltop Normal Strength", Range(0.0, 3.0)) = 1.0
        _HillScale ("Hilltop World Tiling Scale", Float) = 0.2
        _HillStartHeight ("Hilltop Start Height (World Y)", Float) = 5.0
        _HillBlendRange ("Hilltop Blend Range (World Y)", Range(0.1, 50.0)) = 6.0
        _HeightNoiseStrength ("Height Transition Noise", Range(0.0, 10.0)) = 2.0

        [Header(Layer 3 Cliff Steep Slope)]
        _CliffMap ("Cliff Albedo (RGBA)", 2D) = "white" {}
        _CliffColor ("Cliff Tint", Color) = (1, 1, 1, 1)
        [Normal] _CliffBumpMap ("Cliff Normal Map", 2D) = "bump" {}
        _CliffBumpScale ("Cliff Normal Strength", Range(0.0, 3.0)) = 1.0
        _CliffScale ("Cliff World Tiling Scale", Float) = 0.15
        _CliffSlopeThreshold ("Cliff Slope Threshold (0=Flat, 1=Vertical)", Range(0.0, 1.0)) = 0.35
        _CliffSlopeSoftness ("Cliff Slope Softness", Range(0.01, 0.5)) = 0.15

        [Header(Unlit Base and Ambient)]
        _UnlitAmbient ("Unlit Ambient Color", Color) = (0.18, 0.18, 0.22, 1.0)
        [HDR] _EmissionColor ("Emission Color", Color) = (0, 0, 0, 1)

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
        [Toggle] _EnableCloudShadows ("Enable Cloud Shadows", Float) = 1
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

            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile _ _FORWARD_PLUS
            #pragma multi_compile_fog

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float4 tangentOS  : TANGENT;
                float2 uv         : TEXCOORD0;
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

            CBUFFER_START(UnityPerMaterial)
                float  _CoordSpace;
                float  _SeamNormalSmooth;
                float4 _ReferenceNormalWS;

                float  _TriplanarSharpness;
                float  _EnableAntiTiling;
                float  _AntiTileRotation;
                float  _AntiTileContrast;

                half4  _GroundColor;
                float  _GroundBumpScale;
                float  _GroundScale;

                half4  _HillColor;
                float  _HillBumpScale;
                float  _HillScale;
                float  _HillStartHeight;
                float  _HillBlendRange;
                float  _HeightNoiseStrength;

                half4  _CliffColor;
                float  _CliffBumpScale;
                float  _CliffScale;
                float  _CliffSlopeThreshold;
                float  _CliffSlopeSoftness;

                half4  _UnlitAmbient;
                half4  _EmissionColor;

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
                float s = sin(angle);
                float c = cos(angle);
                return float2(uv.x * c - uv.y * s, uv.x * s + uv.y * c);
            }

            // Triangle-grid stochastic anti-tiling sampler (3 taps, preserves mipmaps via rotated ddx/ddy)
            half4 SampleAntiTile2D(TEXTURE2D_PARAM(tex, samp), float2 uv)
            {
                if (_EnableAntiTiling < 0.5)
                {
                    return SAMPLE_TEXTURE2D(tex, samp, uv);
                }

                float2 duvdx = ddx(uv);
                float2 duvdy = ddy(uv);

                // Skew UV into equilateral triangle grid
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
            }

            // Samples Albedo and Normal for a single layer in World Space Triplanar (0), Local Space Triplanar (1), or UV Space (2)
            void SampleSurfaceLayer(
                TEXTURE2D_PARAM(albedoTex, albedoSamp),
                TEXTURE2D_PARAM(bumpTex, bumpSamp),
                float3 samplePos,
                float3 sampleNormal,
                float3 triWeights,
                float2 uv,
                float3x3 tangentToWorld,
                float scale,
                float bumpScale,
                out half4 outAlbedo,
                out half3 outNormalWS)
            {
                if (_CoordSpace > 1.5)
                {
                    // Mode 2: UV Space
                    float2 scaledUV = uv * scale * 10.0;
                    outAlbedo = SampleAntiTile2D(TEXTURE2D_ARGS(albedoTex, albedoSamp), scaledUV);
                    half3 normalTS = UnpackNormalScale(SampleAntiTile2D(TEXTURE2D_ARGS(bumpTex, bumpSamp), scaledUV), bumpScale);
                    outNormalWS = (half3)normalize(TransformTangentToWorld(normalTS, tangentToWorld));
                    return;
                }

                // Mode 0 (World Space) or Mode 1 (Local Space) Triplanar
                float2 uvX = samplePos.zy * scale;
                float2 uvY = samplePos.xz * scale;
                float2 uvZ = samplePos.xy * scale;

                half4 colX = SampleAntiTile2D(TEXTURE2D_ARGS(albedoTex, albedoSamp), uvX);
                half4 colY = SampleAntiTile2D(TEXTURE2D_ARGS(albedoTex, albedoSamp), uvY);
                half4 colZ = SampleAntiTile2D(TEXTURE2D_ARGS(albedoTex, albedoSamp), uvZ);
                outAlbedo = colX * (half)triWeights.x + colY * (half)triWeights.y + colZ * (half)triWeights.z;

                half3 tnormalX = UnpackNormalScale(SampleAntiTile2D(TEXTURE2D_ARGS(bumpTex, bumpSamp), uvX), bumpScale);
                half3 tnormalY = UnpackNormalScale(SampleAntiTile2D(TEXTURE2D_ARGS(bumpTex, bumpSamp), uvY), bumpScale);
                half3 tnormalZ = UnpackNormalScale(SampleAntiTile2D(TEXTURE2D_ARGS(bumpTex, bumpSamp), uvZ), bumpScale);

                // Swizzle tangent normals into sample space (UDN / Whiteout style)
                half3 axisSign = (half3)sign(sampleNormal);
                half3 normalX = half3(0.0h, tnormalX.y, tnormalX.x * axisSign.x) + half3((half)sampleNormal.x, 0.0h, 0.0h);
                half3 normalY = half3(tnormalY.x, 0.0h, tnormalY.y * axisSign.y) + half3(0.0h, (half)sampleNormal.y, 0.0h);
                half3 normalZ = half3(tnormalZ.x * axisSign.z, tnormalZ.y, 0.0h) + half3(0.0h, 0.0h, (half)sampleNormal.z);

                half3 blendedNormal = normalize(normalX * (half)triWeights.x + normalY * (half)triWeights.y + normalZ * (half)triWeights.z);
                if (_CoordSpace > 0.5)
                {
                    // Convert Local Space normal to World Space
                    blendedNormal = (half3)TransformObjectToWorldNormal((float3)blendedNormal);
                }
                outNormalWS = blendedNormal;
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
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                // Smooth split boundary vertex normals across adjacent mesh seams
                float3 rawNormalWS  = normalize(IN.normalWS);
                float3 refNormalWS  = normalize(_ReferenceNormalWS.xyz + float3(0.0, 1e-5, 0.0));
                float3 geomNormalWS = normalize(lerp(rawNormalWS, refNormalWS, _SeamNormalSmooth));

                float3x3 tangentToWorld = float3x3(
                    normalize(IN.tangentWS),
                    normalize(IN.bitangentWS),
                    geomNormalWS
                );

                // Select Coordinate Space: 0 = World Space (seamless across meshes), 1 = Local Space, 2 = UV Space
                float3 samplePos    = (_CoordSpace > 0.5) ? IN.positionOS : IN.positionWS;
                float3 sampleNormal = (_CoordSpace > 0.5) ? normalize(IN.normalOS) : geomNormalWS;

                // Triplanar blend weights
                float3 triWeights = pow(abs(sampleNormal), _TriplanarSharpness);
                triWeights /= max(triWeights.x + triWeights.y + triWeights.z, 1e-5);

                // 1. Sample Ground, Hilltop, and Cliff layers
                half4 groundAlbedo, hillAlbedo, cliffAlbedo;
                half3 groundNormal, hillNormal, cliffNormal;

                SampleSurfaceLayer(
                    TEXTURE2D_ARGS(_GroundMap, sampler_GroundMap),
                    TEXTURE2D_ARGS(_GroundBumpMap, sampler_GroundBumpMap),
                    samplePos, sampleNormal, triWeights, IN.uv, tangentToWorld, _GroundScale, _GroundBumpScale,
                    groundAlbedo, groundNormal);
                groundAlbedo *= _GroundColor;

                SampleSurfaceLayer(
                    TEXTURE2D_ARGS(_HillMap, sampler_HillMap),
                    TEXTURE2D_ARGS(_HillBumpMap, sampler_HillBumpMap),
                    samplePos, sampleNormal, triWeights, IN.uv, tangentToWorld, _HillScale, _HillBumpScale,
                    hillAlbedo, hillNormal);
                hillAlbedo *= _HillColor;

                SampleSurfaceLayer(
                    TEXTURE2D_ARGS(_CliffMap, sampler_CliffMap),
                    TEXTURE2D_ARGS(_CliffBumpMap, sampler_CliffBumpMap),
                    samplePos, sampleNormal, triWeights, IN.uv, tangentToWorld, _CliffScale, _CliffBumpScale,
                    cliffAlbedo, cliffNormal);
                cliffAlbedo *= _CliffColor;

                // 2. Height-based blend (Ground -> Hilltop) with organic noise breakup
                float heightCoord = (_CoordSpace > 0.5) ? IN.positionOS.y : IN.positionWS.y;
                float2 noiseCoord = (_CoordSpace > 0.5) ? IN.positionOS.xz : IN.positionWS.xz;
                float heightNoise = (ValueNoise(noiseCoord * 0.08) - 0.5) * _HeightNoiseStrength;
                float hillFactor  = saturate(((heightCoord + heightNoise) - _HillStartHeight) / max(_HillBlendRange, 0.01));

                half4 baseSample = lerp(groundAlbedo, hillAlbedo, (half)hillFactor);
                half3 normalWS   = normalize(lerp(groundNormal, hillNormal, (half)hillFactor));

                // 3. Slope-based blend (Terrain -> Cliff on steep walls/hills)
                float slope = 1.0 - saturate(geomNormalWS.y);
                float cliffFactor = smoothstep(_CliffSlopeThreshold - _CliffSlopeSoftness, _CliffSlopeThreshold + _CliffSlopeSoftness, slope);

                baseSample = lerp(baseSample, cliffAlbedo, (half)cliffFactor);
                normalWS   = normalize(lerp(normalWS, cliffNormal, (half)cliffFactor));

                half3 viewDirWS = (half3)normalize(GetWorldSpaceViewDir(IN.positionWS));

                // 4. Unlit ambient base
                half3 color = baseSample.rgb * _UnlitAmbient.rgb;

                // 5. Main light + Real-time Shadows + World-Space Cloud Shadows
                float4 shadowCoord = TransformWorldToShadowCoord(IN.positionWS);
                Light mainLight = GetMainLight(shadowCoord);

                half3 mainDir   = (_UseSceneMainLight > 0.5) ? normalize((half3)mainLight.direction) : (half3)normalize(_CustomLightDir.xyz + float3(0.0, 1e-5, 0.0));
                half3 mainColor = (_UseSceneMainLight > 0.5) ? (half3)mainLight.color : _CustomLightColor.rgb;

                half mainShadow = 1.0h;
                if (_ReceiveShadows > 0.5)
                {
                    mainShadow = lerp(1.0h, (half)mainLight.shadowAttenuation, (half)_ShadowIntensity);
                }

                if (_EnableCloudShadows > 0.5)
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

                // 6. Optional Point / Spot Lights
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

                color += _EmissionColor.rgb;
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

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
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

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
            };

            Varyings DepthOnlyVertex(Attributes input)
            {
                Varyings output;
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
}
