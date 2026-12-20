using System;
using System.IO;
using System.Linq;
using System.Threading;
using PLATEAU.CityImport.AreaSelector;
using PLATEAU.CityImport.Config;
using PLATEAU.CityImport.Config.PackageImportConfigs;
using PLATEAU.CityImport.Import;
using PLATEAU.Dataset;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

// Batch only. Build a local, self-contained test scene from the SDK fixture,
// then reopen it to detect lost geometry or texture references.
public static class GeoSceneCheck
{
    const string Grid = "53392642";
    const string Folder = "Assets/samples/plateau-" + Grid;
    const string SceneFile = Folder + "/buildings.unity";


    public static async void Run()
    {
        if (!Application.isBatchMode) throw new InvalidOperationException("Batch mode only.");
        try
        {
            var package = UnityEditor.PackageManager.PackageInfo.FindForAssembly(typeof(CityImporter).Assembly);
            var rp = GraphicsSettings.currentRenderPipeline;
            if (!rp || !rp.GetType().Name.Contains("Universal")) throw new Exception("URP not active");
            Debug.Log($"[geoscene] editor={Application.unityVersion} sdk={package.version} rp={rp.name}");
            if (!File.Exists(SceneFile))
            {
                var input = Directory.GetDirectories(Path.Combine(package.resolvedPath, "Tests", "TestData"),
                    "TestDataSimpleGml", SearchOption.AllDirectories).Single();
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                using var grids = GridCodeList.CreateFromGridCodesStr(new[] { Grid });
                var source = new ConfigBeforeAreaSelect(new DatasetSourceConfigLocal(input), 9);
                var selection = new AreaSelectResult(source, grids, AreaSelectResult.ResultReason.Confirm);
                var cfg = CityImportConfig.CreateWithAreaSelectResult(selection);
                var buildings = cfg.GetConfigForPackage(PredefinedCityModelPackage.Building);
                buildings.ImportPackage = buildings.IncludeTexture = true;
                buildings.EnableTexturePacking = false;
                buildings.DoSetAttrInfo = false; // Geometry-only: fixture has invalid numeric attributes.
                buildings.LODRange = new LODRange(2, 2, 2);
                using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(2));
                await CityImporter.ImportAsync(cfg, null, timeout.Token);
                var renderers = Inspect(scene, "import");
                if (!AssetDatabase.IsValidFolder("Assets/samples"))
                    AssetDatabase.CreateFolder("Assets", "samples");
                if (!AssetDatabase.IsValidFolder(Folder))
                    AssetDatabase.CreateFolder("Assets/samples", "plateau-" + Grid);
                int serial = 0;
                foreach (var renderer in renderers)
                {
                    Persist(ref serial, renderer.GetComponent<MeshFilter>().sharedMesh, ".asset");
                    foreach (var material in renderer.sharedMaterials)
                    {
                        Persist(ref serial, material.mainTexture, ".asset");
                        Persist(ref serial, material, ".mat");
                    }
                }
                var bounds = renderers[0].bounds;

                foreach (var renderer in renderers) bounds.Encapsulate(renderer.bounds);
                var camera = new GameObject("Overview").AddComponent<Camera>();
                camera.tag = "MainCamera";
                camera.orthographic = true;
                camera.orthographicSize = bounds.extents.magnitude * 1.08f;
                camera.transform.rotation = Quaternion.Euler(40, -32, 0);
                camera.transform.position = bounds.center - camera.transform.forward * 700f;
                camera.farClipPlane = 2000;
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = new Color(0.16f, 0.22f, 0.26f);
                var sun = new GameObject("Sun").AddComponent<Light>();
                sun.type = LightType.Directional;
                sun.transform.rotation = Quaternion.Euler(48, -65, 0);
                sun.intensity = 1.3f;
                AssetDatabase.SaveAssets();
                if (!EditorSceneManager.SaveScene(scene, SceneFile)) throw new IOException(SceneFile);
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            }
            var saved = EditorSceneManager.OpenScene(SceneFile, OpenSceneMode.Single);
            Inspect(saved, "reopen");
            CheckFrame(saved);
            EditorApplication.Exit(0);
        }
        catch (Exception e)
        {
            Debug.LogException(e);
            EditorApplication.Exit(2);
        }
    }

    // Render a small off-screen frame; count visible geometry and error-shader pixels.
    static void CheckFrame(Scene scene)
    {
        var camera = scene.GetRootGameObjects().Select(go => go.GetComponent<Camera>()).First(c => c);
        const int w = 800, h = 600;
        var target = RenderTexture.GetTemporary(w, h, 24, RenderTextureFormat.ARGB32);
        var previous = RenderTexture.active;
        var readback = new Texture2D(w, h, TextureFormat.RGB24, false);
        try
        {
            camera.targetTexture = target;
            camera.Render();
            RenderTexture.active = target;
            readback.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            readback.Apply();
            var pixels = readback.GetPixels32();
            var bg = pixels[0];
            int visible = pixels.Count(c => Math.Abs(c.r - bg.r) + Math.Abs(c.g - bg.g) + Math.Abs(c.b - bg.b) > 32);
            int magenta = pixels.Count(c => c.r > 230 && c.b > 230 && c.g < 30);
            Debug.Log($"[geoscene] gpu={SystemInfo.graphicsDeviceType} foreground={visible} magenta={magenta}");
            if (visible < 300 || magenta > 10) throw new Exception("Empty frame or shader failure");
        }
        finally
        {
            camera.targetTexture = null;
            RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(target);
            Object.DestroyImmediate(readback);
        }
    }

    static void Persist(ref int serial, Object value, string extension)
    {
        if (!value || EditorUtility.IsPersistent(value)) return;
        string path = AssetDatabase.GenerateUniqueAssetPath($"{Folder}/part-{++serial:000}{extension}");
        AssetDatabase.CreateAsset(value, path);
    }

    static MeshRenderer[] Inspect(Scene scene, string phase)
    {
        var renderers = scene.GetRootGameObjects().SelectMany(go => go.GetComponentsInChildren<MeshRenderer>(true)).ToArray();
        var meshes = renderers.Select(r => r.GetComponent<MeshFilter>().sharedMesh).ToArray();
        var materials = renderers.SelectMany(r => r.sharedMaterials).Distinct().ToArray();
        if (materials.Any(m => !m || !m.shader || !m.shader.isSupported || m.shader.name.Contains("ErrorShader") || m.shader.name == "Standard"))
            throw new Exception("Broken material reference");
        var textures = materials.Select(m => m.mainTexture).Where(t => t && t.width > 4).Distinct().ToArray();
        int triangles = meshes.Sum(m => Enumerable.Range(0, m.subMeshCount).Sum(i => (int)m.GetIndexCount(i) / 3));
        Debug.Log($"[geoscene] {phase} shaders={string.Join(",", materials.Select(m => m.shader.name).Distinct())} grid={Grid} meshes={meshes.Length} triangles={triangles} textures={textures.Length}");
        if (meshes.Length != 8 || triangles == 0 || textures.Length < 8 || (phase == "reopen" && textures.Count(t => AssetDatabase.GetAssetPath(t).StartsWith(Folder + "/")) != 8) || meshes.Any(m => m.vertexCount != m.uv.Length))
            throw new Exception("Expected textured geometry with UVs");
        return renderers;
    }
}
