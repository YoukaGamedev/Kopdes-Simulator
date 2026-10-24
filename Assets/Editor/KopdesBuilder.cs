#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using Kopdes;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

/// Menu Editor: Kopdes > Generate Scene / Build.
/// Unity 6000.0.x (URP maupun Built-in).
public static class KopdesBuilder
{
    const string ScenePath = "Assets/Scenes/KopdesStore.unity";
    const string MatDir = "Assets/Materials/Kopdes";
    static readonly Dictionary<string, Material> mats = new Dictionary<string, Material>();

    // =====================================================================
    //  GENERATE SCENE
    // =====================================================================
    [MenuItem("Kopdes/1. Generate Scene Toko")]
    public static void GenerateScene()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        mats.Clear();
        EnsureFolder("Assets/Scenes");
        EnsureFolder("Assets/Materials");
        EnsureFolder(MatDir);

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // --- Pencahayaan ---
        var sun = new GameObject("Sun").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 1.1f;
        sun.shadows = LightShadows.Soft;
        sun.transform.rotation = Quaternion.Euler(55f, -30f, 0f);
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.62f, 0.62f, 0.68f);

        var store = new GameObject("Store").transform;

        // --- Warna dasar ---
        var white = Mat("Putih", new Color(0.95f, 0.95f, 0.95f));
        var redM = Mat("Merah", new Color(0.8f, 0.1f, 0.1f));
        var wood = Mat("Rak", new Color(0.55f, 0.4f, 0.25f));
        var dark = Mat("Gelap", new Color(0.15f, 0.15f, 0.17f));

        // --- Lantai, jalan, dinding ---
        Box("Jalan", store, new Vector3(0, -0.1f, 0), new Vector3(60, 0.1f, 60), Mat("Aspal", new Color(0.25f, 0.25f, 0.27f)));
        Box("Lantai", store, new Vector3(0, -0.025f, 0), new Vector3(16, 0.05f, 12), Mat("Keramik", new Color(0.85f, 0.85f, 0.8f)));
        Box("DindingBelakang", store, new Vector3(0, 1.6f, 6.15f), new Vector3(16.6f, 3.2f, 0.3f), white);
        Box("DindingKiri", store, new Vector3(-8.15f, 1.6f, 0), new Vector3(0.3f, 3.2f, 12f), white);
        Box("DindingKanan", store, new Vector3(8.15f, 1.6f, 0), new Vector3(0.3f, 3.2f, 12f), white);
        Box("DindingDepanKiri", store, new Vector3(-4.9f, 1.6f, -6.15f), new Vector3(6.8f, 3.2f, 0.3f), white);
        Box("DindingDepanKanan", store, new Vector3(4.9f, 1.6f, -6.15f), new Vector3(6.8f, 3.2f, 0.3f), white);
        Box("AtasPintu", store, new Vector3(0, 2.9f, -6.15f), new Vector3(3f, 0.6f, 0.3f), white);
        Box("GarisMerah", store, new Vector3(0, 2.6f, 5.95f), new Vector3(16f, 0.25f, 0.05f), redM, false);

        // --- Papan nama ---
        Box("PapanNama", store, new Vector3(0, 3.7f, -6.3f), new Vector3(7f, 1f, 0.2f), redM);
        Label(store, "KOPDES", new Vector3(0, 3.7f, -6.45f), 0.075f, 100);

        // --- Dekorasi: kulkas ---
        Box("Kulkas", store, new Vector3(-7.5f, 1f, 0f), new Vector3(0.8f, 2f, 4f), Mat("Kulkas", new Color(0.6f, 0.8f, 0.95f)));

        // --- Rak produk (5) ---
        var shelves = new[]
        {
            ("Indomie Goreng", -6f, 3500, new Color(0.95f, 0.45f, 0.1f)),
            ("Teh Botol",      -3f, 5000, new Color(0.2f, 0.7f, 0.3f)),
            ("Roti Tawar",      0f, 8000, new Color(0.95f, 0.85f, 0.55f)),
            ("Susu UHT",        3f, 7000, new Color(0.9f, 0.95f, 1f)),
            ("Minyak Goreng",   6f, 9000, new Color(0.95f, 0.75f, 0.1f)),
        };
        foreach (var (name, x, price, col) in shelves)
        {
            var root = new GameObject("Rak_" + name);
            root.transform.SetParent(store, false);
            root.transform.position = new Vector3(x, 0, 5.5f);
            root.transform.rotation = Quaternion.Euler(0, 180f, 0);    // menghadap -Z
            Box("Body", root.transform, new Vector3(0, 0.9f, 0), new Vector3(2.4f, 1.8f, 0.6f), wood);
            var sh = root.AddComponent<Shelf>();
            sh.productName = name; sh.price = price; sh.itemColor = col; sh.stock = 4; sh.maxStock = 8;
            Label(store, name, new Vector3(x, 2.25f, 5.85f), 0.03f, 100);
        }

        // --- Kasir ---
        var counter = new GameObject("Kasir");
        counter.transform.SetParent(store, false);
        counter.transform.position = new Vector3(5f, 0, -3.5f);
        Box("Body", counter.transform, new Vector3(0, 0.5f, 0), new Vector3(3f, 1f, 0.8f), Mat("MejaKasir", new Color(0.7f, 0.15f, 0.15f)));
        Box("Top", counter.transform, new Vector3(0, 1.03f, 0), new Vector3(3.2f, 0.06f, 1f), white);
        Box("Mesin", counter.transform, new Vector3(1f, 1.25f, 0), new Vector3(0.45f, 0.35f, 0.4f), dark);
        var qs = new GameObject("QueueStart").transform;
        qs.SetParent(counter.transform, false);
        qs.localPosition = new Vector3(0, 0, 0.9f);                      // z dunia = -2.6
        var cashier = counter.AddComponent<Cashier>();
        cashier.queueStart = qs; cashier.queueDir = Vector3.forward;

        // --- Gudang (peti stok) ---
        var crate = Box("Gudang_PetiStok", store, new Vector3(-6.5f, 0.5f, -4.8f), new Vector3(1.4f, 1f, 1f), Mat("Peti", new Color(0.45f, 0.3f, 0.15f)));
        crate.AddComponent<StockCrate>();
        Box("PetiAtas", store, new Vector3(-6.5f, 1.2f, -4.8f), new Vector3(0.8f, 0.4f, 0.7f), Mat("PetiAtas", new Color(0.6f, 0.42f, 0.2f)), false);
        Label(store, "GUDANG", new Vector3(-6.5f, 2.1f, -5.8f), 0.04f, 100);

        // --- Titik pintu ---
        var dOut = new GameObject("PintuLuar").transform; dOut.SetParent(store, false); dOut.position = new Vector3(0, 0, -9.5f);
        var dIn = new GameObject("PintuDalam").transform; dIn.SetParent(store, false); dIn.position = new Vector3(0, 0, -4f);

        // --- Pemain ---
        var player = new GameObject("Player");
        player.tag = "Untagged";
        player.transform.position = new Vector3(5f, 0.05f, -4.7f);
        var cc = player.AddComponent<CharacterController>();
        cc.height = 1.8f; cc.radius = 0.3f; cc.center = new Vector3(0, 0.9f, 0); cc.stepOffset = 0.3f;
        var camGo = new GameObject("Camera");
        camGo.tag = "MainCamera";
        camGo.transform.SetParent(player.transform, false);
        camGo.transform.localPosition = new Vector3(0, 1.65f, 0);
        var cam = camGo.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.55f, 0.75f, 0.95f);
        cam.nearClipPlane = 0.05f;
        camGo.AddComponent<AudioListener>();
        var pc = player.AddComponent<PlayerController>();
        pc.cam = camGo.transform;

        // --- Game Manager ---
        var gmGo = new GameObject("GameManager");
        var gm = gmGo.AddComponent<GameManager>();
        gm.cashier = cashier; gm.doorOutside = dOut; gm.doorInside = dIn;
        gm.customerMaterial = Mat("Pelanggan", Color.white);

        // --- Simpan & daftarkan ke Build Settings ---
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        ApplyPlayerSettings();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[Kopdes] Scene dibuat: " + ScenePath + "  -> tekan Play!");
    }

    // =====================================================================
    //  BUILD
    // =====================================================================
    [MenuItem("Kopdes/2. Build Windows 64-bit")]
    public static void BuildWindows() { Build(BuildTarget.StandaloneWindows64, "Builds/Windows/KopdesSimulator.exe"); }

    [MenuItem("Kopdes/3. Build macOS")]
    public static void BuildMac() { Build(BuildTarget.StandaloneOSX, "Builds/macOS/KopdesSimulator.app"); }

    [MenuItem("Kopdes/4. Build WebGL")]
    public static void BuildWebGL() { Build(BuildTarget.WebGL, "Builds/WebGL"); }

    [MenuItem("Kopdes/Generate Scene + Build Windows")]
    public static void GenerateAndBuildWindows() { GenerateScene(); BuildWindows(); }

    /// Untuk CI:  Unity -batchmode -quit -projectPath . -executeMethod KopdesBuilder.BuildWindowsCLI
    public static void BuildWindowsCLI()
    {
        GenerateScene();
        var ok = Build(BuildTarget.StandaloneWindows64, "Builds/Windows/KopdesSimulator.exe");
        if (!ok) EditorApplication.Exit(1);
    }

    static bool Build(BuildTarget target, string outPath)
    {
        if (!File.Exists(ScenePath)) GenerateScene();
        ApplyPlayerSettings();

        var dir = target == BuildTarget.WebGL ? outPath : Path.GetDirectoryName(outPath);
        Directory.CreateDirectory(dir);

        var opts = new BuildPlayerOptions
        {
            scenes = new[] { ScenePath },
            locationPathName = outPath,
            target = target,
            options = BuildOptions.None
        };
        var report = BuildPipeline.BuildPlayer(opts);
        var s = report.summary;
        if (s.result == BuildResult.Succeeded)
        {
            Debug.Log($"[Kopdes] Build {target} sukses ({s.totalSize / 1048576f:0.0} MB, {s.totalTime.TotalSeconds:0}s) -> {s.outputPath}");
            if (!Application.isBatchMode) EditorUtility.RevealInFinder(s.outputPath);
            return true;
        }
        Debug.LogError($"[Kopdes] Build {target} gagal: {s.result} (errors: {s.totalErrors}). Cek modul platform di Unity Hub.");
        return false;
    }

    static void ApplyPlayerSettings()
    {
        PlayerSettings.productName = "Kopdes Simulator";
        PlayerSettings.companyName = "Kopdes Studio";
        PlayerSettings.defaultScreenWidth = 1280;
        PlayerSettings.defaultScreenHeight = 720;
        PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;
        PlayerSettings.runInBackground = true;
    }

    // =====================================================================
    //  HELPER
    // =====================================================================
    static GameObject Box(string name, Transform parent, Vector3 pos, Vector3 scale, Material m, bool collider = true)
    {
        var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
        g.name = name;
        g.transform.SetParent(parent, false);
        g.transform.localPosition = pos;
        g.transform.localScale = scale;
        g.GetComponent<Renderer>().sharedMaterial = m;
        if (!collider) Object.DestroyImmediate(g.GetComponent<Collider>());
        return g;
    }

    static void Label(Transform parent, string text, Vector3 pos, float charSize, int fontSize)
    {
        var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        var g = new GameObject("Label_" + text);
        g.transform.SetParent(parent, false);
        g.transform.position = pos;
        var tm = g.AddComponent<TextMesh>();
        tm.text = text; tm.font = font; tm.fontSize = fontSize; tm.characterSize = charSize;
        tm.anchor = TextAnchor.MiddleCenter; tm.alignment = TextAlignment.Center;
        tm.color = Color.white;
        g.GetComponent<MeshRenderer>().sharedMaterial = font.material;
    }

    static Material Mat(string name, Color c)
    {
        if (mats.TryGetValue(name, out var cached)) return cached;
        string path = $"{MatDir}/{name}.mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null)
        {
            Shader sh = GraphicsSettings.defaultRenderPipeline != null ? Shader.Find("Universal Render Pipeline/Lit") : null;
            if (sh == null) sh = Shader.Find("Standard");
            m = new Material(sh);
            AssetDatabase.CreateAsset(m, path);
        }
        m.color = c;
        EditorUtility.SetDirty(m);
        mats[name] = m;
        return m;
    }

    static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        var parent = Path.GetDirectoryName(path).Replace('\\', '/');
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
    }
}
#endif
