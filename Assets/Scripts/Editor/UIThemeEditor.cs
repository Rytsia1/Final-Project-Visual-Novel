#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using TMPro;

/// <summary>
/// Aset bersama untuk scene builder remodel: font (Poppins Regular/Bold, Patrick Hand, Caveat Brush)
/// dan sprite sudut bulat bawaan. Poppins Regular dijadikan font default TMP dengan Poppins Bold di tabel weight,
/// sehingga teks yang dibuat saat runtime (FontStyles.Bold) memakai Poppins Bold asli, bukan faux-bold LiberationSans.
/// </summary>
public static class UIThemeEditor
{
    private const string POPPINS_REGULAR_TTF = "Assets/Fonts/Poppins-Regular.ttf";
    private const string POPPINS_REGULAR_SDF = "Assets/Fonts/Poppins-Regular SDF.asset";
    private const string POPPINS_BOLD_SDF = "Assets/Fonts/Poppins-Bold SDF.asset";
    private const string PATRICK_SDF = "Assets/Fonts/PatrickHand-Regular SDF.asset";
    private const string CAVEAT_SDF = "Assets/Fonts/CaveatBrush-Regular SDF.asset";

    public struct FontSet
    {
        public TMP_FontAsset regular, bold, dialogue, display;
    }

    public static FontSet Fonts()
    {
        FontSet f;
        f.regular = TMPFallbackFontSetup.EnsureFontAsset(POPPINS_REGULAR_TTF, POPPINS_REGULAR_SDF, "Poppins-Regular SDF");
        f.bold = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(POPPINS_BOLD_SDF);
        f.dialogue = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(PATRICK_SDF);
        f.display = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(CAVEAT_SDF);
        ApplyDefaults(f.regular, f.bold);
        return f;
    }

    /// <summary>Bangun ulang HUD/dialog, ponsel (di atas SampleScene yang sama), lalu main menu, plus render pratinjau.</summary>
    [MenuItem("Game Debug/Build Semua UI (Remodel)")]
    public static void BuildAll()
    {
        IngameSceneBuilder.BuildIngameScene();
        PhoneSceneBuilder.BuildFunctionalPhone();
        MainMenuSceneBuilder.BuildMainMenuScene();
    }

    public static Sprite RoundedSprite()
    {
        return AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
    }

    // TMP_Settings & tabel weight hanya bisa ditulis lewat SerializedObject (setter-nya internal)
    private static void ApplyDefaults(TMP_FontAsset regular, TMP_FontAsset bold)
    {
        if (regular == null) return;

        if (bold != null)
        {
            var so = new SerializedObject(regular);
            SerializedProperty table = so.FindProperty("m_FontWeightTable");
            if (table != null && table.arraySize > 7)
            {
                SerializedProperty w700 = table.GetArrayElementAtIndex(7).FindPropertyRelative("regularTypeface");
                if (w700 != null && w700.objectReferenceValue != bold)
                {
                    w700.objectReferenceValue = bold;
                    so.ApplyModifiedPropertiesWithoutUndo();
                }
            }
        }

        TMP_Settings settings = TMP_Settings.instance;
        if (settings != null)
        {
            var so = new SerializedObject(settings);
            SerializedProperty def = so.FindProperty("m_defaultFontAsset");
            if (def != null && def.objectReferenceValue != regular)
            {
                def.objectReferenceValue = regular;
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(settings);
            }
        }
        AssetDatabase.SaveAssets();
    }
}
#endif
