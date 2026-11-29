using UnityEditor;
using UnityEngine;

public class Unity6_UnlitBlinnPhongTriplanarGUI : ShaderGUI
{
    private static bool _foldCoord = true;
    private static bool _foldLayer1 = true;
    private static bool _foldLayer2 = true;
    private static bool _foldLayer3 = true;
    private static bool _foldLayer4 = true;
    private static bool _foldBiomeFx = true;
    private static bool _foldLighting = true;
    private static bool _foldRender = false;

    public override void OnGUI(MaterialEditor materialEditor, MaterialProperty[] properties)
    {
        Material mat = materialEditor.target as Material;
        if (mat == null) return;

        DrawHeaderAndMobileBudget(materialEditor, mat, properties);
        DrawBiomePresets(materialEditor, mat);

        EditorGUILayout.Space(6);

        // 1. Coordinate, Height & Slope Spaces
        _foldCoord = DrawSectionHeader("Coordinate, Height & Slope Space", _foldCoord);
        if (_foldCoord)
        {
            EditorGUI.indentLevel++;
            DrawProp(materialEditor, properties, "_CoordSpace");
            DrawProp(materialEditor, properties, "_HeightSpace");
            DrawProp(materialEditor, properties, "_HeightOffset");
            DrawProp(materialEditor, properties, "_SlopeSpace");
            EditorGUILayout.Space(3);
            DrawFeatureOffToggle(materialEditor, mat, properties, "_EnableSeamFix", "_SEAM_FIX_OFF");
            if (IsFeatureOn(properties, "_EnableSeamFix"))
            {
                DrawProp(materialEditor, properties, "_SeamNormalSmooth");
                DrawProp(materialEditor, properties, "_ReferenceNormalWS");
            }

            var coordProp = FindProperty("_CoordSpace", properties, false);
            if (coordProp != null && coordProp.floatValue < 1.5f)
            {
                DrawProp(materialEditor, properties, "_TriplanarSharpness");
            }

            DrawFeatureOffToggle(materialEditor, mat, properties, "_EnableNormalMaps", "_NORMALMAP_OFF");
            DrawProp(materialEditor, properties, "_EnableAntiTiling");
            var antiProp = FindProperty("_EnableAntiTiling", properties, false);
            if (antiProp != null && antiProp.floatValue > 0.5f)
            {
                EditorGUILayout.HelpBox(
                    "Anti-Tiling multiplies texture taps by 3x (9x in Triplanar). Consider disabling on low-end mobile and using Macro Color Variation instead.",
                    MessageType.Warning);
                DrawProp(materialEditor, properties, "_AntiTileRotation");
                DrawProp(materialEditor, properties, "_AntiTileContrast");
            }
            EditorGUI.indentLevel--;
        }

        // 2. Layer 1: Ground
        _foldLayer1 = DrawSectionHeader("Layer 1: Ground (Base)", _foldLayer1);
        if (_foldLayer1)
        {
            EditorGUI.indentLevel++;
            DrawTextureAndColor(materialEditor, properties, "_GroundMap", "_GroundColor");
            if (IsFeatureOn(properties, "_EnableNormalMaps"))
                DrawTextureAndScale(materialEditor, properties, "_GroundBumpMap", "_GroundBumpScale");
            DrawProp(materialEditor, properties, "_GroundScale");
            EditorGUI.indentLevel--;
        }

        // 3. Layer 2: Hilltop (Height)
        _foldLayer2 = DrawSectionHeader("Layer 2: Hilltop (Height-Based)", _foldLayer2);
        if (_foldLayer2)
        {
            EditorGUI.indentLevel++;
            DrawFeatureOffToggle(materialEditor, mat, properties, "_EnableHillLayer", "_LAYER2_HILL_OFF");
            if (IsFeatureOn(properties, "_EnableHillLayer"))
            {
                DrawTextureAndColor(materialEditor, properties, "_HillMap", "_HillColor");
                if (IsFeatureOn(properties, "_EnableNormalMaps"))
                    DrawTextureAndScale(materialEditor, properties, "_HillBumpMap", "_HillBumpScale");
                DrawProp(materialEditor, properties, "_HillScale");
                DrawProp(materialEditor, properties, "_HillStartHeight");
                DrawProp(materialEditor, properties, "_HillBlendRange");
                DrawProp(materialEditor, properties, "_HeightNoiseScale");
                DrawProp(materialEditor, properties, "_HeightNoiseStrength");
            }
            EditorGUI.indentLevel--;
        }

        // 4. Layer 3: Cliff (Slope)
        _foldLayer3 = DrawSectionHeader("Layer 3: Cliff (Slope-Based)", _foldLayer3);
        if (_foldLayer3)
        {
            EditorGUI.indentLevel++;
            DrawFeatureOffToggle(materialEditor, mat, properties, "_EnableCliffLayer", "_LAYER3_CLIFF_OFF");
            if (IsFeatureOn(properties, "_EnableCliffLayer"))
            {
                DrawTextureAndColor(materialEditor, properties, "_CliffMap", "_CliffColor");
                if (IsFeatureOn(properties, "_EnableNormalMaps"))
                    DrawTextureAndScale(materialEditor, properties, "_CliffBumpMap", "_CliffBumpScale");
                DrawProp(materialEditor, properties, "_CliffScale");
                DrawProp(materialEditor, properties, "_CliffSlopeThreshold");
                DrawProp(materialEditor, properties, "_CliffSlopeSoftness");
                DrawProp(materialEditor, properties, "_CliffNoiseScale");
                DrawProp(materialEditor, properties, "_CliffNoiseStrength");
            }
            EditorGUI.indentLevel--;
        }

        // 5. Layer 4: Multi-Texture / Noise / Vertex Color / Color Blend
        _foldLayer4 = DrawSectionHeader("Layer 4: Noise / Vertex Color / Biome Blend", _foldLayer4);
        if (_foldLayer4)
        {
            EditorGUI.indentLevel++;
            DrawProp(materialEditor, properties, "_EnableLayer4");
            if (IsFeatureOn(properties, "_EnableLayer4"))
            {
                DrawProp(materialEditor, properties, "_Layer4Mode");
                var modeProp = FindProperty("_Layer4Mode", properties, false);
                int mode = modeProp != null ? Mathf.RoundToInt(modeProp.floatValue) : 0;

                if (mode == 1 || mode == 2)
                    DrawProp(materialEditor, properties, "_Layer4VertexChannel");

                if (mode != 1)
                {
                    DrawProp(materialEditor, properties, "_Layer4NoiseSpace");
                    DrawProp(materialEditor, properties, "_Layer4NoiseScale");
                    DrawProp(materialEditor, properties, "_Layer4NoiseOctaves");
                }

                DrawProp(materialEditor, properties, "_Layer4Threshold");
                DrawProp(materialEditor, properties, "_Layer4Softness");
                DrawProp(materialEditor, properties, "_Layer4Strength");

                EditorGUILayout.Space(3);
                if (mode == 3)
                {
                    DrawProp(materialEditor, properties, "_Layer4Color");
                }
                else
                {
                    DrawTextureAndColor(materialEditor, properties, "_Layer4Map", "_Layer4Color");
                    if (IsFeatureOn(properties, "_EnableNormalMaps"))
                        DrawTextureAndScale(materialEditor, properties, "_Layer4BumpMap", "_Layer4BumpScale");
                    DrawProp(materialEditor, properties, "_Layer4Scale");
                }

                DrawProp(materialEditor, properties, "_Layer4Emission");
            }
            EditorGUI.indentLevel--;
        }

        // 6. Biome Macro Variation & Height Gradient
        _foldBiomeFx = DrawSectionHeader("Biome Macro Variation & Height Gradient (Zero Texture Cost)", _foldBiomeFx);
        if (_foldBiomeFx)
        {
            EditorGUI.indentLevel++;
            DrawProp(materialEditor, properties, "_EnableMacroVariation");
            if (IsFeatureOn(properties, "_EnableMacroVariation"))
            {
                DrawProp(materialEditor, properties, "_MacroNoiseScale");
                DrawProp(materialEditor, properties, "_MacroColorA");
                DrawProp(materialEditor, properties, "_MacroColorB");
                DrawProp(materialEditor, properties, "_MacroStrength");
            }

            EditorGUILayout.Space(4);
            DrawProp(materialEditor, properties, "_EnableHeightGradient");
            if (IsFeatureOn(properties, "_EnableHeightGradient"))
            {
                DrawProp(materialEditor, properties, "_GradientLowColor");
                DrawProp(materialEditor, properties, "_GradientHighColor");
                DrawProp(materialEditor, properties, "_GradientStartHeight");
                DrawProp(materialEditor, properties, "_GradientRange");
            }
            EditorGUI.indentLevel--;
        }

        // 7. Lighting, Rim, Shadows & Clouds
        _foldLighting = DrawSectionHeader("Lighting, Rim Glow, Shadows & Clouds", _foldLighting);
        if (_foldLighting)
        {
            EditorGUI.indentLevel++;
            DrawProp(materialEditor, properties, "_UnlitAmbient");
            DrawProp(materialEditor, properties, "_EmissionColor");

            EditorGUILayout.Space(3);
            DrawProp(materialEditor, properties, "_EnableRimLight");
            if (IsFeatureOn(properties, "_EnableRimLight"))
            {
                DrawProp(materialEditor, properties, "_RimColor");
                DrawProp(materialEditor, properties, "_RimPower");
                DrawProp(materialEditor, properties, "_RimIntensity");
                DrawProp(materialEditor, properties, "_RimLayer4Mask");
            }

            EditorGUILayout.Space(3);
            DrawProp(materialEditor, properties, "_UseSceneMainLight");
            if (!IsFeatureOn(properties, "_UseSceneMainLight"))
            {
                DrawProp(materialEditor, properties, "_CustomLightDir");
                DrawProp(materialEditor, properties, "_CustomLightColor");
            }
            DrawProp(materialEditor, properties, "_DiffuseStrength");
            DrawProp(materialEditor, properties, "_DiffuseWrap");
            DrawProp(materialEditor, properties, "_Shininess");
            DrawProp(materialEditor, properties, "_SpecularIntensity");
            DrawProp(materialEditor, properties, "_SpecColor");
            DrawProp(materialEditor, properties, "_UseAdditionalLights");

            EditorGUILayout.Space(3);
            DrawProp(materialEditor, properties, "_ReceiveShadows");
            if (IsFeatureOn(properties, "_ReceiveShadows"))
            {
                DrawProp(materialEditor, properties, "_ShadowIntensity");
                DrawProp(materialEditor, properties, "_ShadowColor");
            }

            EditorGUILayout.Space(3);
            DrawFeatureOffToggle(materialEditor, mat, properties, "_EnableCloudShadows", "_CLOUD_SHADOWS_OFF");
            if (IsFeatureOn(properties, "_EnableCloudShadows"))
            {
                DrawProp(materialEditor, properties, "_CloudScale");
                DrawProp(materialEditor, properties, "_CloudSpeed");
                DrawProp(materialEditor, properties, "_CloudOffset");
                DrawProp(materialEditor, properties, "_CloudCoverage");
                DrawProp(materialEditor, properties, "_CloudSoftness");
                DrawProp(materialEditor, properties, "_CloudShadowStrength");
            }
            EditorGUI.indentLevel--;
        }

        // 8. Render Settings
        _foldRender = DrawSectionHeader("Render Settings & Instancing", _foldRender);
        if (_foldRender)
        {
            EditorGUI.indentLevel++;
            DrawProp(materialEditor, properties, "_SrcBlend");
            DrawProp(materialEditor, properties, "_DstBlend");
            DrawProp(materialEditor, properties, "_ZWrite");
            DrawProp(materialEditor, properties, "_Cull");
            materialEditor.EnableInstancingField();
            materialEditor.RenderQueueField();
            EditorGUI.indentLevel--;
        }
    }

    private void DrawHeaderAndMobileBudget(MaterialEditor materialEditor, Material mat, MaterialProperty[] properties)
    {
        var coordProp = FindProperty("_CoordSpace", properties, false);
        bool isUV = coordProp != null && coordProp.floatValue > 1.5f;
        bool normalsOn = IsFeatureOn(properties, "_EnableNormalMaps");
        bool antiTileOn = IsFeatureOn(properties, "_EnableAntiTiling");
        bool hillOn = IsFeatureOn(properties, "_EnableHillLayer");
        bool cliffOn = IsFeatureOn(properties, "_EnableCliffLayer");
        bool l4On = IsFeatureOn(properties, "_EnableLayer4");
        var l4ModeProp = FindProperty("_Layer4Mode", properties, false);
        bool l4UsesTex = l4On && (l4ModeProp == null || l4ModeProp.floatValue < 2.5f);

        int activeLayers = 1 + (hillOn ? 1 : 0) + (cliffOn ? 1 : 0) + (l4UsesTex ? 1 : 0);
        int mapsPerLayer = normalsOn ? 2 : 1;
        int tapsPerMap = (isUV ? 1 : 3) * (antiTileOn ? 3 : 1);
        int estimatedTaps = activeLayers * mapsPerLayer * tapsPerMap;

        string tier = estimatedTaps <= 6 ? "Mobile Optimal" : (estimatedTaps <= 18 ? "Mobile Medium" : "Heavy (Reduce for Mobile)");
        MessageType msgType = estimatedTaps <= 6 ? MessageType.Info : (estimatedTaps <= 18 ? MessageType.None : MessageType.Warning);

        EditorGUILayout.BeginVertical(EditorStyles.helpBox);
        EditorGUILayout.LabelField($"Multi-Biome Terrain Framework  |  Est. Texture Taps: {estimatedTaps}/px ({tier})", EditorStyles.boldLabel);
        if (estimatedTaps > 18)
        {
            EditorGUILayout.HelpBox("Tip: Disable Anti-Tiling (use Macro Variation instead) or disable Normal Maps / switch to UV Space for high mobile FPS.", msgType);
        }

        if (GUILayout.Button("Apply Mobile Fast Mode (Disable Anti-Tiling, Enable Macro Variation)"))
        {
            Undo.RecordObject(mat, "Apply Mobile Fast Mode");
            SetFeature(mat, "_EnableAntiTiling", "_ANTI_TILING_ON", false);
            SetFeature(mat, "_EnableMacroVariation", "_MACRO_VARIATION_ON", true);
            EditorUtility.SetDirty(mat);
        }
        EditorGUILayout.EndVertical();
    }

    private void DrawBiomePresets(MaterialEditor materialEditor, Material mat)
    {
        EditorGUILayout.BeginVertical(EditorStyles.helpBox);
        EditorGUILayout.LabelField("Biome Quick-Presets (Preserves Assigned Textures)", EditorStyles.boldLabel);
        EditorGUILayout.BeginHorizontal();

        if (GUILayout.Button("Nature"))
            ApplyBiomePreset(mat, BiomePreset.Nature);
        if (GUILayout.Button("Desert"))
            ApplyBiomePreset(mat, BiomePreset.Desert);
        if (GUILayout.Button("Snow"))
            ApplyBiomePreset(mat, BiomePreset.Snow);
        if (GUILayout.Button("Crystal"))
            ApplyBiomePreset(mat, BiomePreset.Crystal);
        if (GUILayout.Button("Otherworldly"))
            ApplyBiomePreset(mat, BiomePreset.Otherworldly);

        EditorGUILayout.EndHorizontal();
        EditorGUILayout.EndVertical();
    }

    private enum BiomePreset { Nature, Desert, Snow, Crystal, Otherworldly }

    private void ApplyBiomePreset(Material mat, BiomePreset preset)
    {
        Undo.RecordObject(mat, $"Apply {preset} Biome Preset");

        switch (preset)
        {
            case BiomePreset.Nature:
                mat.SetColor("_GroundColor", new Color(0.78f, 0.92f, 0.72f, 1f));
                mat.SetColor("_HillColor", new Color(0.88f, 0.85f, 0.75f, 1f));
                mat.SetColor("_CliffColor", new Color(0.62f, 0.60f, 0.58f, 1f));
                mat.SetColor("_UnlitAmbient", new Color(0.20f, 0.24f, 0.22f, 1f));
                mat.SetFloat("_Shininess", 24f);
                mat.SetFloat("_SpecularIntensity", 0.25f);
                SetFeature(mat, "_EnableMacroVariation", "_MACRO_VARIATION_ON", true);
                mat.SetColor("_MacroColorA", new Color(1.0f, 1.0f, 0.95f, 1f));
                mat.SetColor("_MacroColorB", new Color(0.76f, 0.88f, 0.72f, 1f));
                mat.SetFloat("_MacroStrength", 0.35f);
                SetFeature(mat, "_EnableRimLight", "_RIM_LIGHT_ON", false);
                SetFeatureOff(mat, "_EnableCloudShadows", "_CLOUD_SHADOWS_OFF", true);
                break;

            case BiomePreset.Desert:
                mat.SetColor("_GroundColor", new Color(1.0f, 0.88f, 0.68f, 1f));
                mat.SetColor("_HillColor", new Color(0.95f, 0.74f, 0.50f, 1f));
                mat.SetColor("_CliffColor", new Color(0.76f, 0.50f, 0.34f, 1f));
                mat.SetColor("_UnlitAmbient", new Color(0.32f, 0.22f, 0.16f, 1f));
                mat.SetFloat("_Shininess", 36f);
                mat.SetFloat("_SpecularIntensity", 0.45f);
                SetFeature(mat, "_EnableMacroVariation", "_MACRO_VARIATION_ON", true);
                mat.SetColor("_MacroColorA", new Color(1.0f, 0.96f, 0.88f, 1f));
                mat.SetColor("_MacroColorB", new Color(0.88f, 0.76f, 0.62f, 1f));
                mat.SetFloat("_MacroStrength", 0.30f);
                SetFeature(mat, "_EnableHeightGradient", "_HEIGHT_GRADIENT_ON", true);
                mat.SetColor("_GradientLowColor", new Color(0.95f, 0.85f, 0.75f, 1f));
                mat.SetColor("_GradientHighColor", new Color(1.0f, 0.95f, 0.85f, 1f));
                SetFeature(mat, "_EnableRimLight", "_RIM_LIGHT_ON", false);
                break;

            case BiomePreset.Snow:
                mat.SetColor("_GroundColor", new Color(0.92f, 0.96f, 1.0f, 1f));
                mat.SetColor("_HillColor", new Color(0.80f, 0.90f, 1.0f, 1f));
                mat.SetColor("_CliffColor", new Color(0.55f, 0.64f, 0.76f, 1f));
                mat.SetColor("_UnlitAmbient", new Color(0.26f, 0.32f, 0.44f, 1f));
                mat.SetFloat("_Shininess", 64f);
                mat.SetFloat("_SpecularIntensity", 0.85f);
                SetFeature(mat, "_EnableRimLight", "_RIM_LIGHT_ON", true);
                mat.SetColor("_RimColor", new Color(0.75f, 0.92f, 1.0f, 1f));
                mat.SetFloat("_RimPower", 3.5f);
                mat.SetFloat("_RimIntensity", 0.55f);
                mat.SetFloat("_RimLayer4Mask", 0.0f);
                break;

            case BiomePreset.Crystal:
                mat.SetColor("_GroundColor", new Color(0.45f, 0.50f, 0.72f, 1f));
                mat.SetColor("_HillColor", new Color(0.58f, 0.42f, 0.85f, 1f));
                mat.SetColor("_CliffColor", new Color(0.32f, 0.34f, 0.55f, 1f));
                mat.SetColor("_UnlitAmbient", new Color(0.18f, 0.16f, 0.32f, 1f));
                mat.SetFloat("_Shininess", 128f);
                mat.SetFloat("_SpecularIntensity", 1.5f);
                SetFeature(mat, "_EnableLayer4", "_LAYER4_BLEND_ON", true);
                mat.SetFloat("_Layer4Mode", 0f); // Procedural Noise
                mat.SetColor("_Layer4Color", new Color(0.4f, 0.95f, 1.0f, 1f));
                mat.SetColor("_Layer4Emission", new Color(0.15f, 0.65f, 0.95f, 1f));
                SetFeature(mat, "_EnableRimLight", "_RIM_LIGHT_ON", true);
                mat.SetColor("_RimColor", new Color(0.45f, 0.95f, 1.0f, 1f));
                mat.SetFloat("_RimPower", 2.5f);
                mat.SetFloat("_RimIntensity", 1.25f);
                break;

            case BiomePreset.Otherworldly:
                mat.SetColor("_GroundColor", new Color(0.38f, 0.24f, 0.48f, 1f));
                mat.SetColor("_HillColor", new Color(0.85f, 0.35f, 0.58f, 1f));
                mat.SetColor("_CliffColor", new Color(0.22f, 0.18f, 0.30f, 1f));
                mat.SetColor("_UnlitAmbient", new Color(0.20f, 0.12f, 0.28f, 1f));
                mat.SetFloat("_Shininess", 72f);
                mat.SetFloat("_SpecularIntensity", 0.95f);
                SetFeature(mat, "_EnableMacroVariation", "_MACRO_VARIATION_ON", true);
                mat.SetColor("_MacroColorA", new Color(1.0f, 0.75f, 0.95f, 1f));
                mat.SetColor("_MacroColorB", new Color(0.55f, 0.85f, 1.0f, 1f));
                mat.SetFloat("_MacroStrength", 0.45f);
                SetFeature(mat, "_EnableRimLight", "_RIM_LIGHT_ON", true);
                mat.SetColor("_RimColor", new Color(1.0f, 0.4f, 0.85f, 1f));
                mat.SetFloat("_RimPower", 3.0f);
                mat.SetFloat("_RimIntensity", 0.9f);
                break;
        }

        EditorUtility.SetDirty(mat);
    }

    private static void SetFeature(Material mat, string propName, string keyword, bool enabled)
    {
        mat.SetFloat(propName, enabled ? 1f : 0f);
        if (enabled) mat.EnableKeyword(keyword);
        else mat.DisableKeyword(keyword);
    }

    private static void SetFeatureOff(Material mat, string propName, string offKeyword, bool enabled)
    {
        mat.SetFloat(propName, enabled ? 1f : 0f);
        if (enabled) mat.DisableKeyword(offKeyword);
        else mat.EnableKeyword(offKeyword);
    }

    private static void DrawFeatureOffToggle(MaterialEditor editor, Material mat, MaterialProperty[] props, string propName, string offKeyword)
    {
        var prop = FindProperty(propName, props, false);
        if (prop == null) return;

        EditorGUI.BeginChangeCheck();
        bool val = EditorGUILayout.Toggle(prop.displayName, prop.floatValue > 0.5f);
        if (EditorGUI.EndChangeCheck())
        {
            Undo.RecordObject(mat, $"Toggle {prop.displayName}");
            SetFeatureOff(mat, propName, offKeyword, val);
            EditorUtility.SetDirty(mat);
        }
    }

    private static bool IsFeatureOn(MaterialProperty[] props, string name)
    {
        var prop = FindProperty(name, props, false);
        return prop != null && prop.floatValue > 0.5f;
    }

    private static void DrawProp(MaterialEditor editor, MaterialProperty[] props, string name)
    {
        var prop = FindProperty(name, props, false);
        if (prop != null)
            editor.ShaderProperty(prop, prop.displayName);
    }

    private static void DrawTextureAndColor(MaterialEditor editor, MaterialProperty[] props, string texName, string colorName)
    {
        var tex = FindProperty(texName, props, false);
        var col = FindProperty(colorName, props, false);
        if (tex != null && col != null)
            editor.TexturePropertySingleLine(new GUIContent(tex.displayName), tex, col);
    }

    private static void DrawTextureAndScale(MaterialEditor editor, MaterialProperty[] props, string texName, string scaleName)
    {
        var tex = FindProperty(texName, props, false);
        var scale = FindProperty(scaleName, props, false);
        if (tex != null && scale != null)
            editor.TexturePropertySingleLine(new GUIContent(tex.displayName), tex, scale);
    }

    private static bool DrawSectionHeader(string title, bool expanded)
    {
        EditorGUILayout.Space(2);
        var rect = GUILayoutUtility.GetRect(16f, 22f, GUILayout.ExpandWidth(true));
        GUI.Box(rect, GUIContent.none, EditorStyles.toolbar);

        var e = Event.current;
        if (e.type == EventType.MouseDown && rect.Contains(e.mousePosition))
        {
            expanded = !expanded;
            e.Use();
        }

        var labelRect = new Rect(rect.x + 18f, rect.y + 2f, rect.width - 20f, rect.height - 2f);
        EditorGUI.Foldout(new Rect(rect.x + 4f, rect.y + 2f, 14f, rect.height), expanded, GUIContent.none);
        EditorGUI.LabelField(labelRect, title, EditorStyles.boldLabel);
        return expanded;
    }
}
