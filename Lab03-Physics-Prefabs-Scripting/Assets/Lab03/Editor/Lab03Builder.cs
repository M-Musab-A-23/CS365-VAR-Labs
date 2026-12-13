// Lab03Builder.cs - CS-365 Lab 03: Controlling GameObject Behaviour in Unity (Physics, Prefabs, Scripting)
// Builds every asset and both scenes of the lab from code so the result is reproducible:
//   Tools menu:  Lab 03 > Build Everything
// Physics Materials, textures -> materials (URP Lit / Simple Lit / Complex Lit / Unlit / transparent / emissive),
// prefabs + prefab variants, the Mini Tasks scene and the Physics Arena (lab task) scene.
#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public static class Lab03Builder
{
    const string Root = "Assets/Lab03";
    const string TexDir = Root + "/Textures";
    const string MatDir = Root + "/Materials";
    const string PhysDir = Root + "/PhysicsMaterials";
    const string PrefabDir = Root + "/Prefabs";
    const string SceneDir = Root + "/Scenes";
    const string SettingsDir = Root + "/Settings";
    public const string ArenaScene = SceneDir + "/Lab03_PhysicsArena.unity";
    public const string MiniScene = SceneDir + "/Lab03_MiniTasks.unity";

    static readonly Dictionary<string, Material> M = new Dictionary<string, Material>();
    static readonly Dictionary<string, PhysicsMaterial> PM = new Dictionary<string, PhysicsMaterial>();
    static readonly Dictionary<string, GameObject> P = new Dictionary<string, GameObject>();
    static Font _font;

    // =================================================================== menu
    [MenuItem("Lab 03/Build Everything", false, 1)]
    public static void BuildEverythingMenu() { Debug.Log(BuildAll()); }

    [MenuItem("Lab 03/Rebuild Physics Arena Scene", false, 2)]
    public static void ArenaMenu() { LoadAssets(); Debug.Log(BuildArenaScene()); }

    [MenuItem("Lab 03/Rebuild Mini Tasks Scene", false, 3)]
    public static void MiniMenu() { LoadAssets(); Debug.Log(BuildMiniTasksScene()); }

    public static string BuildAll()
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        EnsureFolders();
        ConfigureTextures();
        CreatePhysicsMaterials();
        CreateMaterials();
        CreatePrefabs();
        TuneRenderPipeline();
        AssetDatabase.SaveAssets();
        string a = BuildMiniTasksScene();
        string b = BuildArenaScene();
        AddScenesToBuildSettings();
        AssetDatabase.SaveAssets();
        return "[Lab03] built everything in " + sw.ElapsedMilliseconds + " ms | " + a + " | " + b;
    }

    public static string BuildAssetsOnly()
    {
        EnsureFolders(); ConfigureTextures(); CreatePhysicsMaterials(); CreateMaterials(); CreatePrefabs(); TuneRenderPipeline();
        AssetDatabase.SaveAssets();
        return "[Lab03] assets built: " + PM.Count + " physics materials, " + M.Count + " materials, " + P.Count + " prefabs";
    }

    static void EnsureFolders()
    {
        foreach (var d in new[] { TexDir, MatDir, PhysDir, PrefabDir, SceneDir, SettingsDir })
        {
            if (AssetDatabase.IsValidFolder(d)) continue;
            string parent = Path.GetDirectoryName(d).Replace('\\', '/');
            AssetDatabase.CreateFolder(parent, Path.GetFileName(d));
        }
    }

    // Re-populate the dictionaries from existing assets (used by the single-scene rebuild menus).
    static void LoadAssets()
    {
        if (M.Count > 0 && P.Count > 0) return;
        CreatePhysicsMaterials(); CreateMaterials(); CreatePrefabs();
    }

    // =================================================================== textures
    static void ConfigureTextures()
    {
        foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { TexDir }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var ti = AssetImporter.GetAtPath(path) as TextureImporter;
            if (ti == null) continue;
            bool changed = false;
            bool normal = path.EndsWith("_N.png");
            if (normal && ti.textureType != TextureImporterType.NormalMap) { ti.textureType = TextureImporterType.NormalMap; changed = true; }
            if (ti.wrapMode != TextureWrapMode.Repeat) { ti.wrapMode = TextureWrapMode.Repeat; changed = true; }
            if (ti.anisoLevel < 8) { ti.anisoLevel = 8; changed = true; }
            if (ti.mipmapEnabled == false) { ti.mipmapEnabled = true; changed = true; }
            if (changed) ti.SaveAndReimport();
        }
    }

    static Texture2D Tex(string name)
    {
        var t = AssetDatabase.LoadAssetAtPath<Texture2D>(TexDir + "/" + name + ".png");
        if (t == null) Debug.LogWarning("[Lab03] missing texture " + name);
        return t;
    }

    // =================================================================== physics materials
    static void CreatePhysicsMaterials()
    {
        MakePM("PM_Ground", 0.5f, 0.6f, 0.05f, PhysicsMaterialCombine.Average, PhysicsMaterialCombine.Average);
        MakePM("PM_Ice", 0.02f, 0.03f, 0.0f, PhysicsMaterialCombine.Minimum, PhysicsMaterialCombine.Average);
        MakePM("PM_Rubber", 0.9f, 1.0f, 0.3f, PhysicsMaterialCombine.Maximum, PhysicsMaterialCombine.Average);
        MakePM("PM_Bouncy", 0.3f, 0.3f, 0.95f, PhysicsMaterialCombine.Average, PhysicsMaterialCombine.Maximum);
        MakePM("PM_Wood", 0.45f, 0.55f, 0.15f, PhysicsMaterialCombine.Average, PhysicsMaterialCombine.Average);
        MakePM("PM_Steel", 0.25f, 0.3f, 0.1f, PhysicsMaterialCombine.Average, PhysicsMaterialCombine.Average);
        MakePM("PM_Plastic", 0.4f, 0.45f, 0.5f, PhysicsMaterialCombine.Average, PhysicsMaterialCombine.Average);
        MakePM("PM_Domino", 0.35f, 0.4f, 0.05f, PhysicsMaterialCombine.Average, PhysicsMaterialCombine.Average);
        AssetDatabase.SaveAssets();
    }

    static PhysicsMaterial MakePM(string name, float dynamicFriction, float staticFriction, float bounciness,
        PhysicsMaterialCombine frictionCombine, PhysicsMaterialCombine bounceCombine)
    {
        PhysicsMaterial pm = null;
        string[] exts = { ".physicsMaterial", ".physicMaterial", ".asset" };
        foreach (var e in exts)
        {
            pm = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(PhysDir + "/" + name + e);
            if (pm != null) break;
        }
        if (pm == null)
        {
            foreach (var e in exts)
            {
                string path = PhysDir + "/" + name + e;
                try
                {
                    var created = new PhysicsMaterial(name);
                    AssetDatabase.CreateAsset(created, path);
                    AssetDatabase.ImportAsset(path);
                    pm = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(path);
                }
                catch (System.Exception ex) { Debug.LogWarning("[Lab03] could not create " + path + ": " + ex.Message); pm = null; }
                if (pm != null) break;
                if (File.Exists(path)) AssetDatabase.DeleteAsset(path);
            }
        }
        pm.dynamicFriction = dynamicFriction;
        pm.staticFriction = staticFriction;
        pm.bounciness = bounciness;
        pm.frictionCombine = frictionCombine;
        pm.bounceCombine = bounceCombine;
        EditorUtility.SetDirty(pm);
        PM[name] = pm;
        return pm;
    }

    // =================================================================== materials
    const string LIT = "Universal Render Pipeline/Lit";
    const string SIMPLE = "Universal Render Pipeline/Simple Lit";
    const string COMPLEX = "Universal Render Pipeline/Complex Lit";
    const string UNLIT = "Universal Render Pipeline/Unlit";

    static Material Mat(string name, string shaderName, Color color, float smooth = 0.5f, float metal = 0f,
        Texture tex = null, Vector2? tiling = null, Texture normal = null, float normalScale = 1f,
        Color? emission = null, Texture emissionMap = null, bool transparent = false, Vector2? offset = null)
    {
        string path = MatDir + "/" + name + ".mat";
        var shader = Shader.Find(shaderName) ?? Shader.Find(LIT);
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null) { m = new Material(shader); AssetDatabase.CreateAsset(m, path); }
        else if (m.shader != shader) m.shader = shader;
        m.SetColor("_BaseColor", color);
        if (m.HasProperty("_Color")) m.SetColor("_Color", color);
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smooth);
        if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", metal);
        m.SetTexture("_BaseMap", tex);
        if (m.HasProperty("_MainTex")) m.SetTexture("_MainTex", tex);
        Vector2 t = tiling ?? Vector2.one, o = offset ?? Vector2.zero;
        m.SetTextureScale("_BaseMap", t); m.SetTextureOffset("_BaseMap", o);
        if (m.HasProperty("_MainTex")) { m.SetTextureScale("_MainTex", t); m.SetTextureOffset("_MainTex", o); }

        if (m.HasProperty("_BumpMap"))
        {
            m.SetTexture("_BumpMap", normal);
            if (m.HasProperty("_BumpScale")) m.SetFloat("_BumpScale", normalScale);
            if (normal != null) m.EnableKeyword("_NORMALMAP"); else m.DisableKeyword("_NORMALMAP");
        }

        if (emission.HasValue && m.HasProperty("_EmissionColor"))
        {
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", emission.Value);
            if (m.HasProperty("_EmissionMap")) m.SetTexture("_EmissionMap", emissionMap);
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        }
        else if (m.HasProperty("_EmissionColor"))
        {
            m.DisableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", Color.black);
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.EmissiveIsBlack;
        }

        if (transparent)
        {
            m.SetFloat("_Surface", 1f); m.SetFloat("_Blend", 0f);
            m.SetOverrideTag("RenderType", "Transparent");
            m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha); m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            if (m.HasProperty("_SrcBlendAlpha")) { m.SetFloat("_SrcBlendAlpha", (float)BlendMode.One); m.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha); }
            m.SetFloat("_ZWrite", 0f);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.renderQueue = (int)RenderQueue.Transparent;
            m.SetShaderPassEnabled("DepthOnly", false);
            m.SetShaderPassEnabled("ShadowCaster", false);
        }
        else
        {
            m.SetFloat("_Surface", 0f);
            m.SetOverrideTag("RenderType", "Opaque");
            m.SetFloat("_SrcBlend", (float)BlendMode.One); m.SetFloat("_DstBlend", (float)BlendMode.Zero);
            if (m.HasProperty("_SrcBlendAlpha")) { m.SetFloat("_SrcBlendAlpha", (float)BlendMode.One); m.SetFloat("_DstBlendAlpha", (float)BlendMode.Zero); }
            m.SetFloat("_ZWrite", 1f);
            m.DisableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.renderQueue = -1;
            m.SetShaderPassEnabled("DepthOnly", true);
            m.SetShaderPassEnabled("ShadowCaster", true);
        }
        EditorUtility.SetDirty(m);
        M[name] = m;
        return m;
    }

    static void CreateMaterials()
    {
        Color white = Color.white;
        // --- environment ---
        Mat("M_Floor", LIT, white, 0.35f, 0f, Tex("T_Floor_Tiles"), new Vector2(8f, 7f), Tex("T_Floor_Tiles_N"), 0.8f);
        Mat("M_MiniGround", LIT, white, 0.35f, 0f, Tex("T_Floor_Tiles"), new Vector2(7.5f, 3f), Tex("T_Floor_Tiles_N"), 0.8f);
        Mat("M_Brick_Back", LIT, white, 0.15f, 0f, Tex("T_Brick"), new Vector2(16f, 2f), Tex("T_Brick_N"), 1f);
        Mat("M_Brick_Side", LIT, white, 0.15f, 0f, Tex("T_Brick"), new Vector2(14f, 1f), Tex("T_Brick_N"), 1f);
        Mat("M_Glass", LIT, new Color(0.62f, 0.86f, 1f, 0.16f), 0.96f, 0f, null, null, null, 1f, null, null, true);
        Mat("M_IceLane", LIT, new Color(0.86f, 0.95f, 1f), 0.92f, 0f, Tex("T_Ice"), new Vector2(1.5f, 6.5f));
        Mat("M_RubberLane", LIT, white, 0.18f, 0f, Tex("T_Rubber"), new Vector2(3f, 13f), Tex("T_Rubber_N"), 1f);
        Mat("M_BouncyLane", LIT, white, 0.55f, 0f, Tex("T_Chevron"), new Vector2(1f, 4.5f));
        Mat("M_Hazard", LIT, white, 0.4f, 0f, Tex("T_Hazard"), new Vector2(22f, 1f));
        Mat("M_Metal", LIT, new Color(0.85f, 0.88f, 0.92f), 0.62f, 0.85f, Tex("T_Metal_Plate"), new Vector2(2f, 1f), Tex("T_Metal_Plate_N"), 0.8f);
        Mat("M_Pillar", LIT, new Color(0.35f, 0.37f, 0.42f), 0.5f, 0.8f, Tex("T_Metal_Plate"), new Vector2(1f, 4f), Tex("T_Metal_Plate_N"), 0.6f);
        Mat("M_HopperGlow", LIT, new Color(0.2f, 0.16f, 0.05f), 0.5f, 0f, null, null, null, 1f, new Color(4f, 2.6f, 0.6f));
        Mat("M_Stage", LIT, new Color(0.25f, 0.32f, 0.5f), 0.55f, 0.6f, Tex("T_Metal_Plate"), new Vector2(3f, 3f), Tex("T_Metal_Plate_N"), 0.7f);
        Mat("M_StageRim", LIT, new Color(0.05f, 0.15f, 0.2f), 0.6f, 0f, null, null, null, 1f, new Color(0.2f, 2.2f, 3.2f));
        Mat("M_Pedestal", LIT, new Color(0.78f, 0.78f, 0.8f), 0.3f, 0f, Tex("T_Floor_Tiles"), new Vector2(0.5f, 0.5f));
        Mat("M_BouncePad", LIT, white, 0.6f, 0f, Tex("T_BouncePad"), Vector2.one, null, 1f, Color.black);
        // --- morph core ---
        Mat("M_MorphCore", LIT, white, 0.7f, 0.4f, Tex("T_TechPanel"), Vector2.one, Tex("T_TechPanel_N"), 1f, new Color(0.3f, 1.8f, 2.4f), Tex("T_TechPanel_Emission"));
        Mat("M_MorphGhost", LIT, new Color(0.6f, 0.9f, 1f, 0.35f), 0.9f, 0f, Tex("T_TechPanel"), Vector2.one, null, 1f, new Color(0.3f, 1.8f, 2.4f), Tex("T_TechPanel_Emission"), true);
        // --- prefab materials ---
        Mat("M_Crate_Wood", LIT, white, 0.25f, 0f, Tex("T_Crate_Wood"), Vector2.one, Tex("T_Crate_Wood_N"), 1f);
        Mat("M_Crate_Painted", LIT, new Color(1f, 0.74f, 0.1f), 0.45f, 0f, null, Vector2.one, Tex("T_Crate_Wood_N"), 1.2f);
        Mat("M_Crate_Metal", LIT, new Color(0.8f, 0.84f, 0.9f), 0.55f, 0.9f, Tex("T_Metal_Plate"), Vector2.one, Tex("T_Metal_Plate_N"), 1f);
        Mat("M_Crate_Ice", LIT, new Color(0.8f, 0.94f, 1f, 0.72f), 0.95f, 0f, Tex("T_Ice"), Vector2.one, null, 1f, null, null, true);
        Mat("M_Ball_Base", LIT, new Color(0.92f, 0.92f, 0.9f), 0.6f);
        Mat("M_Ball_Bouncy", LIT, new Color(0.95f, 0.12f, 0.18f), 0.78f);
        Mat("M_Ball_Steel", LIT, new Color(0.92f, 0.93f, 0.96f), 0.93f, 1f);
        Mat("M_Ball_Glow", LIT, new Color(0.08f, 0.2f, 0.25f), 0.8f, 0f, null, null, null, 1f, new Color(0.25f, 2.0f, 2.8f));
        var cap = Mat("M_Capsule", SIMPLE, new Color(1f, 0.55f, 0.1f), 0.8f);
        SetSpecular(cap, new Color(1f, 1f, 1f, 0.8f));
        Mat("M_Domino", LIT, new Color(0.05f, 0.05f, 0.06f), 0.85f);
        Mat("M_Domino_Ivory", LIT, new Color(0.95f, 0.92f, 0.84f), 0.7f);
        // --- shader showcase ---
        Mat("SC_Lit_Chrome", LIT, white, 0.96f, 1f);
        Mat("SC_Lit_Matte", LIT, new Color(0.85f, 0.12f, 0.1f), 0.08f, 0f);
        Mat("SC_Lit_Checker", LIT, white, 0.4f, 0f, Tex("T_Checker"), new Vector2(4f, 2f), null, 1f, null, null, false, new Vector2(0.25f, 0f));
        var spec = Mat("SC_SimpleLit_Specular", SIMPLE, new Color(0.1f, 0.35f, 0.95f), 0.9f);
        SetSpecular(spec, new Color(1f, 1f, 1f, 0.9f));
        var coat = Mat("SC_ComplexLit_ClearCoat", COMPLEX, new Color(0.03f, 0.42f, 0.22f), 0.35f, 0.8f);
        SetClearCoat(coat, 1f, 0.95f);
        Mat("SC_Unlit_Flat", UNLIT, new Color(1f, 0.6f, 0.1f));
        Mat("SC_Lit_Glass", LIT, new Color(0.7f, 0.9f, 1f, 0.32f), 1f, 0f, null, null, null, 1f, null, null, true);
        Mat("SC_Lit_Emissive", LIT, new Color(0.08f, 0.02f, 0.06f), 0.6f, 0f, null, null, null, 1f, new Color(3.2f, 0.35f, 2.2f));
        // --- mini tasks ---
        Mat("M_Mini_Blue", LIT, new Color(0.2f, 0.5f, 0.95f), 0.6f);
        Mat("M_Mini_Green", LIT, new Color(0.25f, 0.8f, 0.35f), 0.6f);
        Mat("M_Mini_Grey", LIT, new Color(0.55f, 0.55f, 0.58f), 0.5f);
        Mat("M_Mini_Yellow", LIT, new Color(0.98f, 0.8f, 0.15f), 0.6f);
        Mat("M_Mini_Purple", LIT, new Color(0.62f, 0.32f, 0.92f), 0.6f);
        Mat("M_Mini_Orange", LIT, new Color(1f, 0.5f, 0.12f), 0.6f);
        Mat("M_Mini_Red", LIT, new Color(0.92f, 0.18f, 0.18f), 0.7f);
        // --- sky ---
        string skyPath = MatDir + "/M_Sky.mat";
        var sky = AssetDatabase.LoadAssetAtPath<Material>(skyPath);
        if (sky == null) { sky = new Material(Shader.Find("Skybox/Procedural")); AssetDatabase.CreateAsset(sky, skyPath); }
        sky.SetFloat("_SunSize", 0.035f);
        sky.SetFloat("_SunSizeConvergence", 6f);
        sky.SetFloat("_AtmosphereThickness", 0.85f);
        sky.SetColor("_SkyTint", new Color(0.46f, 0.55f, 0.74f));
        sky.SetColor("_GroundColor", new Color(0.26f, 0.26f, 0.28f));
        sky.SetFloat("_Exposure", 1.05f);
        EditorUtility.SetDirty(sky);
        M["M_Sky"] = sky;
        AssetDatabase.SaveAssets();
    }

    static void SetSpecular(Material m, Color specular)
    {
        if (m.HasProperty("_SpecColor")) m.SetColor("_SpecColor", specular);
        if (m.HasProperty("_SpecularHighlights")) m.SetFloat("_SpecularHighlights", 1f);
        m.EnableKeyword("_SPECULAR_COLOR");
        EditorUtility.SetDirty(m);
    }

    static void SetClearCoat(Material m, float mask, float smooth)
    {
        if (m.HasProperty("_ClearCoat")) m.SetFloat("_ClearCoat", 1f);
        if (m.HasProperty("_ClearCoatMask")) m.SetFloat("_ClearCoatMask", mask);
        if (m.HasProperty("_ClearCoatSmoothness")) m.SetFloat("_ClearCoatSmoothness", smooth);
        m.EnableKeyword("_CLEARCOAT");
        EditorUtility.SetDirty(m);
    }

    // =================================================================== prefabs
    static void CreatePrefabs()
    {
        // ---- Ball (base) + three variants
        var ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        ball.name = "Ball";
        ball.transform.localScale = Vector3.one * 0.7f;
        ball.GetComponent<MeshRenderer>().sharedMaterial = M["M_Ball_Base"];
        ball.GetComponent<SphereCollider>().sharedMaterial = PM["PM_Plastic"];
        ConfigureBody(ball.AddComponent<Rigidbody>(), 1f, 0.05f, 0.3f, CollisionDetectionMode.ContinuousDynamic);
        P["Ball"] = SavePrefab(ball, "Ball");

        P["Ball_Bouncy"] = SaveVariant(P["Ball"], "Ball_Bouncy", go =>
        {
            go.GetComponent<MeshRenderer>().sharedMaterial = M["M_Ball_Bouncy"];
            go.GetComponent<SphereCollider>().sharedMaterial = PM["PM_Bouncy"];
            go.GetComponent<Rigidbody>().mass = 0.6f;
        });
        P["Ball_Steel"] = SaveVariant(P["Ball"], "Ball_Steel", go =>
        {
            go.transform.localScale = Vector3.one * 0.6f;
            go.GetComponent<MeshRenderer>().sharedMaterial = M["M_Ball_Steel"];
            go.GetComponent<SphereCollider>().sharedMaterial = PM["PM_Steel"];
            var rb = go.GetComponent<Rigidbody>(); rb.mass = 6f; rb.angularDamping = 0.05f;
        });
        P["Ball_Glow"] = SaveVariant(P["Ball"], "Ball_Glow", go =>
        {
            go.GetComponent<MeshRenderer>().sharedMaterial = M["M_Ball_Glow"];
            var lgo = new GameObject("Glow Light");
            lgo.transform.SetParent(go.transform, false);
            var l = lgo.AddComponent<Light>();
            l.type = LightType.Point; l.color = new Color(0.3f, 0.9f, 1f); l.range = 3.2f; l.intensity = 3f; l.shadows = LightShadows.None;
        });

        // ---- Crate (base) + two variants
        var crate = GameObject.CreatePrimitive(PrimitiveType.Cube);
        crate.name = "Crate";
        crate.transform.localScale = Vector3.one * 0.9f;
        crate.GetComponent<MeshRenderer>().sharedMaterial = M["M_Crate_Wood"];
        crate.GetComponent<BoxCollider>().sharedMaterial = PM["PM_Wood"];
        ConfigureBody(crate.AddComponent<Rigidbody>(), 2f, 0.05f, 0.2f, CollisionDetectionMode.ContinuousDynamic);
        P["Crate"] = SavePrefab(crate, "Crate");

        P["Crate_Metal"] = SaveVariant(P["Crate"], "Crate_Metal", go =>
        {
            go.GetComponent<MeshRenderer>().sharedMaterial = M["M_Crate_Metal"];
            go.GetComponent<BoxCollider>().sharedMaterial = PM["PM_Steel"];
            go.GetComponent<Rigidbody>().mass = 5f;
        });
        P["Crate_Ice"] = SaveVariant(P["Crate"], "Crate_Ice", go =>
        {
            go.transform.localScale = Vector3.one * 0.8f;
            go.GetComponent<MeshRenderer>().sharedMaterial = M["M_Crate_Ice"];
            go.GetComponent<BoxCollider>().sharedMaterial = PM["PM_Ice"];
            go.GetComponent<Rigidbody>().mass = 1.5f;
        });

        // ---- Capsule
        var capsule = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        capsule.name = "Capsule";
        capsule.transform.localScale = Vector3.one * 0.6f;
        capsule.GetComponent<MeshRenderer>().sharedMaterial = M["M_Capsule"];
        capsule.GetComponent<CapsuleCollider>().sharedMaterial = PM["PM_Rubber"];
        ConfigureBody(capsule.AddComponent<Rigidbody>(), 1.2f, 0.05f, 0.2f, CollisionDetectionMode.ContinuousDynamic);
        P["Capsule"] = SavePrefab(capsule, "Capsule");

        // ---- Domino (base) + ivory variant
        var domino = GameObject.CreatePrimitive(PrimitiveType.Cube);
        domino.name = "Domino";
        domino.transform.localScale = new Vector3(0.16f, 1.0f, 0.5f);
        domino.GetComponent<MeshRenderer>().sharedMaterial = M["M_Domino"];
        domino.GetComponent<BoxCollider>().sharedMaterial = PM["PM_Domino"];
        ConfigureBody(domino.AddComponent<Rigidbody>(), 0.35f, 0.02f, 0.05f, CollisionDetectionMode.Discrete);
        P["Domino"] = SavePrefab(domino, "Domino");
        P["Domino_Ivory"] = SaveVariant(P["Domino"], "Domino_Ivory", go => go.GetComponent<MeshRenderer>().sharedMaterial = M["M_Domino_Ivory"]);
        AssetDatabase.SaveAssets();
    }

    static void ConfigureBody(Rigidbody rb, float mass, float linearDamping, float angularDamping, CollisionDetectionMode mode)
    {
        rb.mass = mass;
        rb.linearDamping = linearDamping;
        rb.angularDamping = angularDamping;
        rb.useGravity = true;
        rb.isKinematic = false;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = mode;
    }

    static GameObject SavePrefab(GameObject go, string name)
    {
        var prefab = PrefabUtility.SaveAsPrefabAsset(go, PrefabDir + "/" + name + ".prefab");
        Object.DestroyImmediate(go);
        return prefab;
    }

    static GameObject SaveVariant(GameObject basePrefab, string name, System.Action<GameObject> modify)
    {
        var inst = (GameObject)PrefabUtility.InstantiatePrefab(basePrefab);
        inst.name = name;
        modify(inst);
        var variant = PrefabUtility.SaveAsPrefabAsset(inst, PrefabDir + "/" + name + ".prefab");
        Object.DestroyImmediate(inst);
        return variant;
    }

    // Lab task: "changes to prefab properties automatically propagate across all instances"
    // invoke Lab03Builder.PropagationDemo paint|revert
    public static string PropagationDemo(string state)
    {
        CreateMaterials();
        string path = PrefabDir + "/Crate.prefab";
        var root = PrefabUtility.LoadPrefabContents(path);
        var mr = root.GetComponent<MeshRenderer>();
        mr.sharedMaterial = state == "paint" ? M["M_Crate_Painted"] : M["M_Crate_Wood"];
        PrefabUtility.SaveAsPrefabAsset(root, path);
        PrefabUtility.UnloadPrefabContents(root);
        AssetDatabase.SaveAssets();
        return "Crate.prefab material -> " + (state == "paint" ? "M_Crate_Painted" : "M_Crate_Wood");
    }

    // =================================================================== render pipeline
    static void TuneRenderPipeline()
    {
        var rp = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
        if (rp == null) return;
        var so = new SerializedObject(rp);
        var p = so.FindProperty("m_AdditionalLightsShadowmapResolution");
        if (p != null && p.intValue < 4096) { p.intValue = 4096; so.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(rp); }
    }

    static VolumeProfile PostProfile()
    {
        string path = SettingsDir + "/Lab03_PostProcessing.asset";
        if (AssetDatabase.LoadAssetAtPath<VolumeProfile>(path) != null) AssetDatabase.DeleteAsset(path);
        var profile = ScriptableObject.CreateInstance<VolumeProfile>();
        AssetDatabase.CreateAsset(profile, path);
        var bloom = profile.Add<Bloom>(true);
        bloom.threshold.Override(1.0f); bloom.intensity.Override(0.8f); bloom.scatter.Override(0.65f);
        var tone = profile.Add<Tonemapping>(true);
        tone.mode.Override(TonemappingMode.ACES);
        var vig = profile.Add<Vignette>(true);
        vig.intensity.Override(0.2f); vig.smoothness.Override(0.45f);
        var ca = profile.Add<ColorAdjustments>(true);
        ca.postExposure.Override(0.45f); ca.contrast.Override(10f); ca.saturation.Override(10f);
        foreach (var c in profile.components)
        {
            c.hideFlags = HideFlags.HideInInspector | HideFlags.HideInHierarchy;
            AssetDatabase.AddObjectToAsset(c, profile);
        }
        EditorUtility.SetDirty(profile);
        AssetDatabase.SaveAssets();
        return profile;
    }

    // =================================================================== scene helpers
    static Font LabelFont { get { if (_font == null) _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); return _font; } }

    static GameObject Group(string name, Transform parent = null)
    {
        var g = new GameObject(name);
        if (parent != null) g.transform.SetParent(parent, false);
        return g;
    }

    static GameObject Prim(PrimitiveType type, string name, Transform parent, Vector3 pos, Vector3 scale, Material mat, Vector3 euler = default(Vector3))
    {
        var go = GameObject.CreatePrimitive(type);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.position = pos;
        go.transform.eulerAngles = euler;
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().sharedMaterial = mat;
        return go;
    }

    /// Cylinder with a MeshCollider (a flattened cylinder's default CapsuleCollider would be a sphere).
    static GameObject Disc(string name, Transform parent, Vector3 pos, float diameter, float height, Material mat, PhysicsMaterial pm = null)
    {
        var go = Prim(PrimitiveType.Cylinder, name, parent, pos, new Vector3(diameter, height * 0.5f, diameter), mat);
        Object.DestroyImmediate(go.GetComponent<CapsuleCollider>());
        var mc = go.AddComponent<MeshCollider>();
        mc.sharedMaterial = pm;
        return go;
    }

    static void SetPM(GameObject go, PhysicsMaterial pm)
    {
        var c = go.GetComponent<Collider>();
        if (c != null) c.sharedMaterial = pm;
    }

    static GameObject Place(GameObject prefab, Transform parent, Vector3 pos, Vector3 euler)
    {
        var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
        go.transform.position = pos;
        go.transform.eulerAngles = euler;
        return go;
    }

    static GameObject Label(string text, Transform parent, Vector3 pos, float size, Color color, Vector3 viewer)
    {
        var go = new GameObject("Label - " + text.Split('\n')[0]);
        go.transform.SetParent(parent, false);
        go.transform.position = pos;
        var tm = go.AddComponent<TextMesh>();
        tm.text = text;
        tm.font = LabelFont;
        tm.fontSize = 96;
        tm.characterSize = size;
        tm.anchor = TextAnchor.MiddleCenter;
        tm.alignment = TextAlignment.Center;
        tm.color = color;
        tm.fontStyle = FontStyle.Bold;
        go.GetComponent<MeshRenderer>().sharedMaterial = LabelFont.material;
        Vector3 dir = pos - viewer; dir.y *= 0.35f;
        go.transform.rotation = Quaternion.LookRotation(dir.normalized, Vector3.up);
        return go;
    }

    static Light MakeLight(string name, Transform parent, LightType type, Vector3 pos, Vector3 lookAt, Color color, float intensity,
        float range, float spotAngle, LightShadows shadows, float shadowStrength)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.position = pos;
        if (lookAt != pos) go.transform.rotation = Quaternion.LookRotation(lookAt - pos);
        var l = go.AddComponent<Light>();
        l.type = type;
        l.color = color;
        l.intensity = intensity;
        if (type != LightType.Directional) l.range = range;
        if (type == LightType.Spot) { l.spotAngle = spotAngle; l.innerSpotAngle = spotAngle * 0.6f; }
        l.shadows = shadows;
        l.shadowStrength = shadowStrength;
        return l;
    }

    static Camera MakeCamera(Vector3 pos, Vector3 lookAt, float fov, bool post)
    {
        var go = new GameObject("Main Camera");
        go.tag = "MainCamera";
        go.transform.position = pos;
        go.transform.LookAt(lookAt);
        var cam = go.AddComponent<Camera>();
        cam.fieldOfView = fov;
        cam.nearClipPlane = 0.1f;
        cam.farClipPlane = 400f;
        cam.allowHDR = true;
        go.AddComponent<AudioListener>();
        var data = go.AddComponent<UniversalAdditionalCameraData>();
        data.renderPostProcessing = post;
        data.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
        data.antialiasingQuality = AntialiasingQuality.High;
        data.renderShadows = true;
        return cam;
    }

    static void SetupEnvironment(float ambientScale)
    {
        RenderSettings.skybox = M["M_Sky"];
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.42f, 0.48f, 0.62f) * ambientScale;
        RenderSettings.ambientEquatorColor = new Color(0.34f, 0.35f, 0.38f) * ambientScale;
        RenderSettings.ambientGroundColor = new Color(0.2f, 0.19f, 0.18f) * ambientScale;
        RenderSettings.fog = false;
        RenderSettings.defaultReflectionMode = DefaultReflectionMode.Skybox;
        RenderSettings.reflectionIntensity = 1f;
    }

    static Light Sun(float intensity, float strength)
    {
        var l = MakeLight("Directional Light (Sun)", null, LightType.Directional, Vector3.zero, Vector3.zero,
            new Color(1f, 0.95f, 0.87f), intensity, 0f, 0f, LightShadows.Soft, strength);
        l.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
        l.transform.position = new Vector3(0f, 20f, 0f);
        RenderSettings.sun = l;
        return l;
    }

    static void AddScenesToBuildSettings()
    {
        var list = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        foreach (var p in new[] { MiniScene, ArenaScene })
            if (!list.Exists(s => s.path == p)) list.Add(new EditorBuildSettingsScene(p, true));
        EditorBuildSettings.scenes = list.ToArray();
    }

    static GameObject Ramp(string name, Transform parent, float x, float width, float thickness, float topY, float topZ, float bottomY, float bottomZ,
        Material mat, PhysicsMaterial pm, float lift = 0f)
    {
        Vector3 top = new Vector3(x, topY, topZ), bottom = new Vector3(x, bottomY, bottomZ);
        float angle = Mathf.Atan2(topY - bottomY, topZ - bottomZ) * Mathf.Rad2Deg;
        Quaternion rot = Quaternion.Euler(-angle, 0f, 0f);
        Vector3 up = rot * Vector3.up;
        Vector3 centre = (top + bottom) * 0.5f - up * (thickness * 0.5f) + up * lift;
        var go = Prim(PrimitiveType.Cube, name, parent, centre, new Vector3(width, thickness, Vector3.Distance(top, bottom)), mat, new Vector3(-angle, 0f, 0f));
        SetPM(go, pm);
        go.isStatic = true;
        return go;
    }

    // =================================================================== MINI TASKS SCENE
    public static string BuildMiniTasksScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        SetupEnvironment(1.1f);
        Sun(1.25f, 0.8f);
        Vector3 camPos = new Vector3(0f, 6.4f, -15.5f);
        MakeCamera(camPos, new Vector3(0f, 1.0f, 0.5f), 48f, false);

        var env = Group("Environment");
        var ground = Prim(PrimitiveType.Cube, "Ground", env.transform, new Vector3(0f, -0.1f, 0f), new Vector3(30f, 0.2f, 12f), M["M_MiniGround"]);
        SetPM(ground, PM["PM_Ground"]);
        ground.isStatic = true;

        var tasks = Group("Tasks");
        Color labelCol = new Color(1f, 1f, 1f);

        // --- Task 7 / Mini Task 1: Awake / OnEnable / Start order
        var t7 = Group("Task 7 - Mini Task 1 (Awake and Start)", tasks.transform);
        var a = Prim(PrimitiveType.Cube, "Cube A", t7.transform, new Vector3(-11.3f, 0.5f, 0f), Vector3.one * 0.9f, M["M_Mini_Blue"]);
        var b = Prim(PrimitiveType.Cube, "Cube B", t7.transform, new Vector3(-9.7f, 0.5f, 0f), Vector3.one * 0.9f, M["M_Mini_Green"]);
        var c = Prim(PrimitiveType.Cube, "Cube C (script starts disabled)", t7.transform, new Vector3(-10.5f, 0.5f, 1.6f), Vector3.one * 0.9f, M["M_Mini_Grey"]);
        var ia = a.AddComponent<InitializationOrder>(); ia.label = "Cube A";
        var ib = b.AddComponent<InitializationOrder>(); ib.label = "Cube B";
        var ic = c.AddComponent<InitializationOrder>(); ic.label = "Cube C"; ic.enabled = false;
        ia.enableLater = ic; ia.enableDelay = 2f;
        Label("Task 7 - Mini Task 1\nAwake / OnEnable / Start", t7.transform, new Vector3(-10.5f, 2.6f, 0.5f), 0.028f, labelCol, camPos);

        // --- Task 8: MessagePrinter
        var t8 = Group("Task 8 - Console Message", tasks.transform);
        var mp = Prim(PrimitiveType.Sphere, "MessagePrinter", t8.transform, new Vector3(-7f, 0.6f, 0f), Vector3.one * 1.2f, M["M_Mini_Yellow"]);
        mp.AddComponent<MessagePrinter>();
        Label("Task 8\nMessagePrinter", t8.transform, new Vector3(-7f, 2.6f, 0.5f), 0.028f, labelCol, camPos);

        // --- Task 9: ChangeObjectBehavior
        var t9 = Group("Task 9 - Change Behaviour", tasks.transform);
        var cob = Prim(PrimitiveType.Capsule, "ChangeObjectBehavior", t9.transform, new Vector3(-3.5f, 1.1f, 0f), Vector3.one, M["M_Mini_Purple"]);
        cob.AddComponent<ChangeObjectBehavior>();
        Label("Task 9\nChangeObjectBehavior", t9.transform, new Vector3(-3.5f, 2.9f, 0.5f), 0.028f, labelCol, camPos);

        // --- Task 10: Update vs FixedUpdate
        var t10 = Group("Task 10 - Update vs FixedUpdate", tasks.transform);
        var um = Prim(PrimitiveType.Cube, "Update Mover (Transform)", t10.transform, new Vector3(0f, 0.4f, -1f), Vector3.one * 0.8f, M["M_Mini_Blue"]);
        var fm = Prim(PrimitiveType.Cube, "FixedUpdate Mover (Rigidbody)", t10.transform, new Vector3(0f, 0.4f, 1f), Vector3.one * 0.8f, M["M_Mini_Orange"]);
        var frb = fm.AddComponent<Rigidbody>();
        frb.mass = 1f; frb.interpolation = RigidbodyInterpolation.Interpolate;
        frb.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionY;
        SetPM(fm, PM["PM_Ice"]);
        var uvf = Group("UpdateVsFixedUpdate", t10.transform).AddComponent<UpdateVsFixedUpdate>();
        uvf.transform.position = new Vector3(0f, 0f, 0f);
        uvf.updateMover = um.transform; uvf.physicsMover = frb;
        Label("Task 10\nUpdate vs FixedUpdate", t10.transform, new Vector3(0f, 2.6f, 0.5f), 0.028f, labelCol, camPos);

        // --- Task 11: MyPhysicsScript
        var t11 = Group("Task 11 - Runtime Physics", tasks.transform);
        var ballGo = Prim(PrimitiveType.Sphere, "Physics Ball", t11.transform, new Vector3(3.5f, 1.2f, -2f), Vector3.one * 0.7f, M["M_Mini_Red"]);
        var brb = ballGo.AddComponent<Rigidbody>(); brb.mass = 1f; brb.interpolation = RigidbodyInterpolation.Interpolate;
        SetPM(ballGo, PM["PM_Plastic"]);
        var mps = ballGo.AddComponent<MyPhysicsScript>(); mps.launchImpulse = 3.2f; mps.force = 10f;
        for (int i = 0; i < 3; i++)
        {
            var box = Prim(PrimitiveType.Cube, "Stack Box " + (i + 1), t11.transform, new Vector3(3.5f, 0.3f + i * 0.6f, 1.5f), Vector3.one * 0.6f, M["M_Mini_Grey"]);
            var r = box.AddComponent<Rigidbody>(); r.mass = 0.4f; r.interpolation = RigidbodyInterpolation.Interpolate;
            SetPM(box, PM["PM_Wood"]);
        }
        Label("Task 11\nMyPhysicsScript", t11.transform, new Vector3(3.5f, 2.9f, 0.5f), 0.028f, labelCol, camPos);

        // --- Task 12: PrefabManager
        var t12 = Group("Task 12 - Prefabs", tasks.transform);
        var container = Group("Prefab Container", t12.transform);
        container.transform.position = new Vector3(7f, 0f, 0f);
        var pmgr = container.AddComponent<PrefabManager>();
        pmgr.prefabToInstantiate = P["Crate"];
        pmgr.spawnPosition = new Vector3(5.9f, 2.5f, 0f);
        pmgr.variants = new[] { P["Crate_Metal"], P["Crate_Ice"] };
        pmgr.variantSpacing = new Vector3(1.2f, 0f, 0f);
        Label("Task 12\nPrefabManager", t12.transform, new Vector3(7f, 3.3f, 0.5f), 0.028f, labelCol, camPos);

        // --- Task 13 / Mini Task 2: Input
        var t13 = Group("Task 13 - Mini Task 2 (Input)", tasks.transform);
        var ih = Prim(PrimitiveType.Cube, "Input Cube", t13.transform, new Vector3(10.5f, 0.45f, 0f), Vector3.one * 0.9f, M["M_Mini_Orange"]);
        var irb = ih.AddComponent<Rigidbody>(); irb.mass = 1f; irb.interpolation = RigidbodyInterpolation.Interpolate;
        SetPM(ih, PM["PM_Wood"]);
        ih.AddComponent<InputHandler>();
        Label("Task 13 - Mini Task 2\nInput (Space / keys / mouse)", t13.transform, new Vector3(10.5f, 2.6f, 0.5f), 0.028f, labelCol, camPos);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, MiniScene);
        return "saved " + MiniScene;
    }

    // =================================================================== PHYSICS ARENA SCENE (lab task)
    const float LaneTopZ = 12f, LaneTopY = 6f, LaneBottomZ = 0f, LaneBottomY = 0f;

    public static string BuildArenaScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        SetupEnvironment(1.0f);
        Vector3 camPos = new Vector3(0f, 13.5f, -25.5f);
        Vector3 camLook = new Vector3(0f, 2.2f, -1.5f);

        // ---------------------------------------------------------- lighting system
        var lights = Group("Lighting");
        var sun = Sun(1.1f, 0.75f);
        sun.transform.SetParent(lights.transform, true);
        MakeLight("Spot Light - Ice Zone (cool blue)", lights.transform, LightType.Spot, new Vector3(-3.4f, 11.5f, 2.5f), new Vector3(-3.4f, 0f, -1.5f),
            new Color(0.35f, 0.65f, 1f), 140f, 24f, 52f, LightShadows.Hard, 1f);
        MakeLight("Point Light - Crate Zone (warm orange)", lights.transform, LightType.Point, new Vector3(0f, 3.4f, -3.8f), Vector3.zero,
            new Color(1f, 0.55f, 0.15f), 22f, 10f, 0f, LightShadows.Soft, 0.55f).transform.rotation = Quaternion.identity;
        MakeLight("Spot Light - Bounce Zone (magenta)", lights.transform, LightType.Spot, new Vector3(5f, 10.5f, 0.5f), new Vector3(4.6f, 0f, -3.2f),
            new Color(0.95f, 0.25f, 1f), 120f, 22f, 55f, LightShadows.Soft, 0.8f);
        MakeLight("Spot Light - Domino Zone (green)", lights.transform, LightType.Spot, new Vector3(-8.5f, 9.5f, -2.5f), new Vector3(-7.8f, 0f, -5.2f),
            new Color(0.4f, 1f, 0.45f), 110f, 18f, 72f, LightShadows.Hard, 0.9f);
        MakeLight("Spot Light - Shader Showcase (white)", lights.transform, LightType.Spot, new Vector3(-7f, 7f, -17.5f), new Vector3(-7f, 0.8f, -11.8f),
            new Color(1f, 0.98f, 0.95f), 90f, 18f, 62f, LightShadows.Soft, 0.6f);
        var spawnLight = MakeLight("Point Light - Spawner (amber)", lights.transform, LightType.Point, new Vector3(0f, 10.2f, 11f), Vector3.zero,
            new Color(1f, 0.78f, 0.35f), 14f, 9f, 0f, LightShadows.None, 0f);
        var probeGo = new GameObject("Reflection Probe");
        probeGo.transform.SetParent(lights.transform, false);
        probeGo.transform.position = new Vector3(0f, 4f, -3f);
        var probe = probeGo.AddComponent<ReflectionProbe>();
        probe.mode = ReflectionProbeMode.Realtime;
        probe.refreshMode = ReflectionProbeRefreshMode.OnAwake;
        probe.timeSlicingMode = ReflectionProbeTimeSlicingMode.NoTimeSlicing;
        probe.size = new Vector3(36f, 16f, 32f);
        probe.resolution = 256;
        probe.intensity = 1f;

        // ---------------------------------------------------------- camera + post
        var cam = MakeCamera(camPos, camLook, 50f, true);
        var volGo = new GameObject("Global Volume (Post-processing)");
        var vol = volGo.AddComponent<Volume>();
        vol.isGlobal = true; vol.priority = 1f; vol.sharedProfile = PostProfile();

        // ---------------------------------------------------------- arena shell
        var arena = Group("Arena");
        var floor = Prim(PrimitiveType.Cube, "Floor", arena.transform, new Vector3(0f, -0.25f, 0f), new Vector3(32f, 0.5f, 28f), M["M_Floor"]);
        SetPM(floor, PM["PM_Ground"]); floor.isStatic = true;
        var walls = Group("Walls", arena.transform);
        var bw = Prim(PrimitiveType.Cube, "Back Wall (brick)", walls.transform, new Vector3(0f, 2f, 14.25f), new Vector3(33f, 4f, 0.5f), M["M_Brick_Back"]);
        var lw = Prim(PrimitiveType.Cube, "Left Wall (brick)", walls.transform, new Vector3(-16.25f, 1f, 0f), new Vector3(0.5f, 2f, 28f), M["M_Brick_Side"]);
        var rw = Prim(PrimitiveType.Cube, "Right Wall (glass)", walls.transform, new Vector3(16.15f, 1.1f, 0f), new Vector3(0.3f, 2.2f, 28f), M["M_Glass"]);
        var fw = Prim(PrimitiveType.Cube, "Front Wall (glass)", walls.transform, new Vector3(0f, 0.6f, -14.15f), new Vector3(32f, 1.2f, 0.3f), M["M_Glass"]);
        foreach (var w in new[] { bw, lw, rw, fw }) { SetPM(w, PM["PM_Wood"]); w.isStatic = true; }

        // ---------------------------------------------------------- lanes (ramps) with three physics materials
        var lanes = Group("Ramps (3 lanes)", arena.transform);
        float[] laneX = { -3.4f, 0f, 3.4f };
        string[] laneName = { "Ice Lane (PM_Ice)", "Rubber Lane (PM_Rubber)", "Bouncy Lane (PM_Bouncy)" };
        string[] laneMat = { "M_IceLane", "M_RubberLane", "M_BouncyLane" };
        string[] lanePm = { "PM_Ice", "PM_Rubber", "PM_Bouncy" };
        for (int i = 0; i < 3; i++)
            Ramp(laneName[i], lanes.transform, laneX[i], 3.0f, 0.3f, LaneTopY, LaneTopZ, LaneBottomY, LaneBottomZ, M[laneMat[i]], PM[lanePm[i]]);
        foreach (float rx in new[] { -5.05f, -1.7f, 1.7f, 5.05f })
            Ramp("Rail x=" + rx.ToString("F1"), lanes.transform, rx, 0.2f, 0.6f, LaneTopY, LaneTopZ, LaneBottomY, LaneBottomZ, M["M_Hazard"], PM["PM_Steel"], 0.6f);
        var backstop = Prim(PrimitiveType.Cube, "Lane Backstop", lanes.transform, new Vector3(0f, 6.6f, 12.35f), new Vector3(10.3f, 1.6f, 0.3f), M["M_Metal"]);
        backstop.isStatic = true;
        // supports
        var supports = Group("Supports", lanes.transform);
        foreach (float sx in new[] { -5.3f, 5.3f })
            foreach (float sz in new[] { 11.6f, 6.5f })
            {
                float h = LaneTopY * (sz / LaneTopZ);
                var pil = Prim(PrimitiveType.Cube, "Pillar", supports.transform, new Vector3(sx, h * 0.5f, sz), new Vector3(0.35f, h, 0.35f), M["M_Pillar"]);
                pil.isStatic = true;
            }

        // ---------------------------------------------------------- spawner (hopper) - the designated spawn location
        var hopper = Group("Spawner Hopper", arena.transform);
        float hy = 8.1f;
        Prim(PrimitiveType.Cube, "Hopper Front", hopper.transform, new Vector3(0f, hy, 10.55f), new Vector3(10.4f, 1.4f, 0.15f), M["M_Metal"]);
        Prim(PrimitiveType.Cube, "Hopper Back", hopper.transform, new Vector3(0f, hy, 12.45f), new Vector3(10.4f, 1.4f, 0.15f), M["M_Metal"]);
        Prim(PrimitiveType.Cube, "Hopper Left", hopper.transform, new Vector3(-5.2f, hy, 11.5f), new Vector3(0.15f, 1.4f, 2.05f), M["M_Metal"]);
        Prim(PrimitiveType.Cube, "Hopper Right", hopper.transform, new Vector3(5.2f, hy, 11.5f), new Vector3(0.15f, 1.4f, 2.05f), M["M_Metal"]);
        Prim(PrimitiveType.Cube, "Hopper Glow Strip", hopper.transform, new Vector3(0f, hy + 0.74f, 10.5f), new Vector3(10.4f, 0.08f, 0.22f), M["M_HopperGlow"]);
        var spawnerGo = Group("Prefab Spawner", hopper.transform);
        spawnerGo.transform.position = new Vector3(0f, 8.3f, 11.5f);
        var hopperClick = spawnerGo.AddComponent<BoxCollider>();
        hopperClick.isTrigger = true; hopperClick.size = new Vector3(10f, 1.2f, 1.8f);
        var spawner = spawnerGo.AddComponent<PrefabSpawner>();
        spawner.prefabs = new[]
        {
            new PrefabSpawner.Entry { prefab = P["Crate"], weight = 2f },
            new PrefabSpawner.Entry { prefab = P["Crate_Metal"], weight = 1f },
            new PrefabSpawner.Entry { prefab = P["Crate_Ice"], weight = 1.5f },
            new PrefabSpawner.Entry { prefab = P["Ball"], weight = 0.8f },
            new PrefabSpawner.Entry { prefab = P["Ball_Bouncy"], weight = 2f },
            new PrefabSpawner.Entry { prefab = P["Ball_Steel"], weight = 1.5f },
            new PrefabSpawner.Entry { prefab = P["Ball_Glow"], weight = 1.2f },
            new PrefabSpawner.Entry { prefab = P["Capsule"], weight = 1.5f },
        };
        spawner.areaSize = new Vector3(9.4f, 0.2f, 1.2f);
        spawner.interval = 0.55f;
        spawner.maxAlive = 55;
        spawner.lifetime = 24f;
        spawner.spawnLight = spawnLight;
        var spawned = Group("Spawned Objects (runtime)");
        spawner.container = spawned.transform;

        // ---------------------------------------------------------- floor props
        var props = Group("Props (prefab instances)", arena.transform);

        // domino run: quarter arc from the ice-lane exit towards the left
        var dominoes = Group("Domino Run", props.transform);
        Vector3 arcC = new Vector3(-10f, 0f, -1.5f);
        float arcR = 6.6f;
        int dominoCount = 20;
        for (int i = 0; i < dominoCount; i++)
        {
            float phi = -Mathf.PI * 0.5f * i / (dominoCount - 1);
            Vector3 p = arcC + new Vector3(Mathf.Cos(phi), 0f, Mathf.Sin(phi)) * arcR;
            p.y = 0.5f;
            float yaw = 90f - phi * Mathf.Rad2Deg;
            var d = Place(i % 2 == 0 ? P["Domino"] : P["Domino_Ivory"], dominoes.transform, p, new Vector3(0f, yaw, 0f));
            d.name = (i % 2 == 0 ? "Domino " : "Domino_Ivory ") + (i + 1);
        }

        // crate pyramid in front of the rubber lane
        var pyramid = Group("Crate Pyramid", props.transform);
        int n = 0;
        for (int row = 0; row < 4; row++)
            for (int k = 0; k < 4 - row; k++)
            {
                float x = (k - (3 - row) * 0.5f) * 0.92f;
                var cr = Place(P["Crate"], pyramid.transform, new Vector3(x, 0.45f + row * 0.9f, -3.6f), Vector3.zero);
                cr.name = "Crate " + (++n);
            }

        // bounce pads in front of the bouncy lane
        var pads = Group("Bounce Pads", props.transform);
        Vector3[] padPos = { new Vector3(3.6f, 0.1f, -1.9f), new Vector3(6.4f, 0.1f, -2.7f), new Vector3(4.8f, 0.1f, -4.7f) };
        for (int i = 0; i < padPos.Length; i++)
        {
            var pad = Disc("Bounce Pad " + (i + 1), pads.transform, padPos[i], 2.2f, 0.2f, M["M_BouncePad"], PM["PM_Bouncy"]);
            pad.AddComponent<BouncePad>();
        }

        // drop test: three ball variants falling side by side
        var drop = Group("Drop Test (ball variants)", props.transform);
        Place(P["Ball_Bouncy"], drop.transform, new Vector3(-1.4f, 5f, -8.8f), Vector3.zero).name = "Drop - Ball_Bouncy";
        Place(P["Ball"], drop.transform, new Vector3(0f, 5f, -8.8f), Vector3.zero).name = "Drop - Ball";
        Place(P["Ball_Steel"], drop.transform, new Vector3(1.4f, 5f, -8.8f), Vector3.zero).name = "Drop - Ball_Steel";

        // friction demo: crates resting on the rubber lane, an ice block at the top of the ice lane
        var fric = Group("Friction Demo", props.transform);
        float laneAngle = Mathf.Atan2(LaneTopY - LaneBottomY, LaneTopZ - LaneBottomZ) * Mathf.Rad2Deg;
        Quaternion laneRot = Quaternion.Euler(-laneAngle, 0f, 0f);
        Vector3 laneUp = laneRot * Vector3.up;
        foreach (float z in new[] { 7.2f, 3.6f })
        {
            Vector3 surf = new Vector3(0f, LaneTopY * (z / LaneTopZ), z);
            Place(P["Crate"], fric.transform, surf + laneUp * 0.47f, new Vector3(-laneAngle, 0f, 0f)).name = "Crate on Rubber (static friction)";
        }
        {
            float z = 10.8f;
            Vector3 surf = new Vector3(-3.4f, LaneTopY * (z / LaneTopZ), z);
            Place(P["Crate_Ice"], fric.transform, surf + laneUp * 0.42f, new Vector3(-laneAngle, 0f, 0f)).name = "Ice Block on Ice (slides)";
        }

        // ---------------------------------------------------------- morph core stage + scripted object
        var stage = Group("Morph Core Stage", arena.transform);
        Vector3 sc = new Vector3(9.5f, 0f, -8f);
        Disc("Stage Rim (emissive)", stage.transform, sc + new Vector3(0f, 0.03f, 0f), 6.5f, 0.06f, M["M_StageRim"], PM["PM_Ground"]);
        Disc("Stage Floor", stage.transform, sc + new Vector3(0f, 0.06f, 0f), 6.1f, 0.12f, M["M_Stage"], PM["PM_Ground"]);
        var stageProps = Group("Stage Props", stage.transform);
        Place(P["Capsule"], stageProps.transform, sc + new Vector3(-2.6f, 0.45f, 1.2f), new Vector3(90f, 0f, 0f));
        Place(P["Capsule"], stageProps.transform, sc + new Vector3(2.4f, 0.45f, -1.4f), new Vector3(90f, 30f, 0f));
        Place(P["Crate"], stageProps.transform, sc + new Vector3(0.2f, 0.57f, 2.0f), new Vector3(0f, 20f, 0f));
        Place(P["Crate_Metal"], stageProps.transform, sc + new Vector3(-0.4f, 0.57f, -2.1f), new Vector3(0f, -15f, 0f));
        Place(P["Ball_Glow"], stageProps.transform, sc + new Vector3(1.6f, 0.5f, 0.9f), Vector3.zero);
        Place(P["Ball_Bouncy"], stageProps.transform, sc + new Vector3(-1.5f, 0.5f, -0.8f), Vector3.zero);

        var core = GameObject.CreatePrimitive(PrimitiveType.Cube);
        core.name = "Morph Core (scripted)";
        core.transform.position = sc + new Vector3(0f, 1.7f, 0f);
        core.transform.localScale = Vector3.one * 1.1f;
        core.GetComponent<MeshRenderer>().sharedMaterial = M["M_MorphCore"];
        core.GetComponent<BoxCollider>().sharedMaterial = PM["PM_Steel"];
        var crb = core.AddComponent<Rigidbody>();
        crb.mass = 5f; crb.isKinematic = true; crb.useGravity = false;
        crb.interpolation = RigidbodyInterpolation.Interpolate;
        crb.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
        var glow = new GameObject("Core Glow Light");
        glow.transform.SetParent(core.transform, false);
        var gl = glow.AddComponent<Light>();
        gl.type = LightType.Point; gl.range = 5f; gl.intensity = 8f; gl.color = new Color(0.3f, 0.9f, 1f); gl.shadows = LightShadows.None;
        var ctrl = core.AddComponent<MorphCoreController>();
        ctrl.pathCentre = sc + new Vector3(0f, 1.7f, 0f);
        ctrl.solidMaterial = PM["PM_Steel"];
        ctrl.bouncyMaterial = PM["PM_Bouncy"];
        ctrl.ghostMaterial = M["M_MorphGhost"];
        ctrl.glowLight = gl;
        core.transform.SetParent(stage.transform, true);

        // ---------------------------------------------------------- material / shader showcase
        var show = Group("Shader Showcase", arena.transform);
        string[] showMats = { "SC_Lit_Chrome", "SC_Lit_Matte", "SC_Lit_Checker", "SC_SimpleLit_Specular", "SC_ComplexLit_ClearCoat", "SC_Unlit_Flat", "SC_Lit_Glass", "SC_Lit_Emissive" };
        string[] showNames = { "Lit\nchrome", "Lit\nmatte", "Lit\ntexture", "Simple Lit\nspecular", "Complex Lit\nclear coat", "Unlit\nflat", "Lit\nglass", "Lit\nemissive" };
        for (int i = 0; i < showMats.Length; i++)
        {
            float x = -12.6f + i * 1.6f;
            var ped = Disc("Pedestal " + (i + 1), show.transform, new Vector3(x, 0.4f, -11.8f), 0.9f, 0.8f, M["M_Pedestal"], PM["PM_Ground"]);
            ped.isStatic = true;
            var sph = Prim(PrimitiveType.Sphere, "Sphere - " + showMats[i], show.transform, new Vector3(x, 1.3f, -11.8f), Vector3.one * 0.95f, M[showMats[i]]);
            sph.isStatic = true;
            Label(showNames[i], show.transform, new Vector3(x, 2.25f, -11.8f), 0.02f, new Color(0.95f, 0.95f, 1f), camPos);
        }

        // ---------------------------------------------------------- signs
        var signs = Group("Signs", arena.transform);
        Label("SPAWNER", signs.transform, new Vector3(0f, 9.55f, 10.4f), 0.05f, new Color(1f, 0.85f, 0.4f), camPos);
        Label("ICE", signs.transform, new Vector3(-3.4f, 7.4f, 9.6f), 0.04f, new Color(0.7f, 0.9f, 1f), camPos);
        Label("RUBBER", signs.transform, new Vector3(0f, 7.4f, 9.6f), 0.04f, new Color(1f, 0.75f, 0.45f), camPos);
        Label("BOUNCY", signs.transform, new Vector3(3.4f, 7.4f, 9.6f), 0.04f, new Color(1f, 0.6f, 1f), camPos);
        Label("DOMINO RUN", signs.transform, new Vector3(-11.5f, 1.8f, -3.2f), 0.035f, new Color(0.6f, 1f, 0.65f), camPos);
        Label("MORPH CORE\n(scripted)", signs.transform, new Vector3(9.5f, 4.4f, -6.5f), 0.035f, new Color(0.6f, 0.95f, 1f), camPos);
        Label("DROP TEST", signs.transform, new Vector3(0f, 6.2f, -8.8f), 0.03f, new Color(1f, 1f, 1f), camPos);

        // ---------------------------------------------------------- kill zone + HUD
        var kz = new GameObject("Kill Zone (trigger)");
        kz.transform.position = new Vector3(0f, -8f, 0f);
        var kzb = kz.AddComponent<BoxCollider>(); kzb.isTrigger = true; kzb.size = new Vector3(120f, 4f, 120f);
        kz.AddComponent<KillZone>();

        var rig = cam.gameObject.AddComponent<CameraRig>();
        rig.views = new[]
        {
            new CameraRig.View { name = "Overview", position = camPos, lookAt = camLook, fieldOfView = 50f },
            new CameraRig.View { name = "Lanes", position = new Vector3(-7.5f, 7f, -8.5f), lookAt = new Vector3(0f, 2.6f, 4.5f), fieldOfView = 55f },
            new CameraRig.View { name = "Dominoes + Showcase", position = new Vector3(-15f, 5.5f, -19f), lookAt = new Vector3(-7f, 0.8f, -7f), fieldOfView = 52f },
        };
        rig.followTarget = core.transform;

        var hudGo = new GameObject("HUD");
        var hud = hudGo.AddComponent<ArenaHUD>();
        hud.core = ctrl; hud.spawner = spawner; hud.cameraRig = rig;

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, ArenaScene);
        return "saved " + ArenaScene;
    }
}
#endif
