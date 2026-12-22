using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UIElements;

namespace Wdi.EditorTools
{
    /// Import rules for everything Angelo and the texture/audio scripts produce.
    public class Importer : AssetPostprocessor
    {
        void OnPreprocessModel()
        {
            if (!assetPath.Contains("Resources/Models")) return;
            var m = (ModelImporter)assetImporter;
            m.globalScale = 1; m.useFileScale = true; m.bakeAxisConversion = false; m.importCameras = m.importLights = m.importVisibility = m.importBlendShapes = false;
            m.animationType = ModelImporterAnimationType.None; m.importAnimation = false; m.addCollider = false; m.isReadable = true;
            m.importNormals = ModelImporterNormals.Import; m.importTangents = ModelImporterTangents.None; m.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
            m.meshCompression = ModelImporterMeshCompression.Medium; m.preserveHierarchy = true;
        }
        Material OnAssignMaterialModel(Material src, Renderer r)
        {
            if (!assetPath.Contains("Resources/Models")) return null;
            var n = src.name.Split('.')[0];
            var mat = AssetDatabase.LoadAssetAtPath<Material>($"Assets/Resources/Mats/{n}.mat");
            if (!mat) { Debug.LogError($"{assetPath}: no palette material '{n}'"); mat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Resources/Mats/magenta.mat"); }
            return mat;
        }
        void OnPreprocessTexture()
        {
            var t = (TextureImporter)assetImporter;
            if (assetPath.Contains("Resources/Tex")) { t.sRGBTexture = false; t.wrapMode = TextureWrapMode.Repeat; t.anisoLevel = 6; t.mipmapEnabled = true; t.maxTextureSize = 1024; t.textureCompression = TextureImporterCompression.CompressedHQ; t.alphaIsTransparency = false; }
            if (assetPath.Contains("Resources/Photos")) { t.wrapMode = TextureWrapMode.Clamp; t.maxTextureSize = 1024; t.textureCompression = TextureImporterCompression.CompressedHQ; t.npotScale = TextureImporterNPOTScale.None; }
        }
        void OnPreprocessAudio()
        {
            var a = (AudioImporter)assetImporter; var s = a.defaultSampleSettings; bool music = assetPath.Contains("/music_");
            s.loadType = music ? AudioClipLoadType.CompressedInMemory : AudioClipLoadType.DecompressOnLoad; s.compressionFormat = AudioCompressionFormat.Vorbis; s.quality = music ? .5f : .6f; a.defaultSampleSettings = s; a.loadInBackground = music;
        }
    }

    public static class Pipeline
    {
        const string R = "Assets/Resources/";

        [MenuItem("WDI/Set up project")]
        public static void Setup()
        {
            System.IO.Directory.CreateDirectory("Assets/StreamingAssets"); foreach (var f in new[] { "LICENSE", "THIRD_PARTY.md" }) System.IO.File.Copy("../" + f, "Assets/StreamingAssets/" + f + (f == "LICENSE" ? ".txt" : ""), true); AssetDatabase.Refresh();
            Materials(); AssetDatabase.ImportAsset("Assets/Resources/Models", ImportAssetOptions.ImportRecursive | ImportAssetOptions.ForceUpdate); Fonts(); UiFonts(); Rendering(); Ui(); Scene(); Player();
            AssetDatabase.SaveAssets(); AssetDatabase.Refresh();
            Debug.Log("WDI setup complete");
        }

        static T Load<T>(string p) where T : UnityEngine.Object => AssetDatabase.LoadAssetAtPath<T>(p);

        [MenuItem("WDI/Rebuild materials")]
        public static void Materials()
        {
            foreach (var d in Palette.All)
            {
                var path = $"{R}Mats/{d.name}.mat"; var m = Load<Material>(path); bool made = !m;
                if (made) m = new Material(Shader.Find(d.shader)); else m.shader = Shader.Find(d.shader);
                m.SetColor("_Color", d.c); m.SetColor("_Emit", d.emit);
                if (d.shader == "WDI/Toy")
                {
                    m.SetColor("_Color2", d.c2); m.SetFloat("_Smooth", d.smooth); m.SetFloat("_Metal", d.metal); m.SetFloat("_Tile", d.tile); m.SetFloat("_TexAmt", d.amt); m.SetFloat("_Bump", d.bump); m.SetFloat("_Pattern", d.pattern); m.SetFloat("_Rim", d.rim);
                    m.SetTexture("_Tex", d.tex == null ? null : Load<Texture2D>($"{R}Tex/{d.tex}.png"));
                }
                if (made) AssetDatabase.CreateAsset(m, path); else EditorUtility.SetDirty(m);
            }
            foreach (var (n, s) in new[] { ("_picture", "WDI/Glow"), ("_backdrop", "WDI/Backdrop") })
                if (!Load<Material>($"{R}Mats/{n}.mat")) AssetDatabase.CreateAsset(new Material(Shader.Find(s)), $"{R}Mats/{n}.mat");
            AssetDatabase.SaveAssets();
        }

        const string Chars = " !\"#$%&'()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ[\\]^_`abcdefghijklmnopqrstuvwxyz{|}~°½×÷—–‘’“”…éàâÉÀ−£•";

        static void Fonts()
        {
            var sym = MakeFont("Symbols", "SymbolsSDF", " ←↑→↓↖↗↘↙↺↻⟲⟳♩♪♫♬●○■□▲△▼▽◆◇★☆✓✔✗✘☐☑☒☎☂☃☀☁☽☾♠♣♥♦♡⚓⚙⚡☠⌂∞≠≤≥√πΩ▶◀·•", 512);
            foreach (var (f, n) in new[] { ("Caprasimo-Regular", "DisplaySDF"), ("CourierPrime-Bold", "TypeSDF"), ("PatrickHand-Regular", "HandSDF"), ("BodyBold", "BodySDF") })
            {
                var a = MakeFont(f, n, Chars, 1024);
                a.fallbackFontAssetTable = new List<TMP_FontAsset> { sym }; EditorUtility.SetDirty(a);
            }
        }
        static TMP_FontAsset MakeFont(string ttf, string name, string chars, int size)
        {
            var path = $"{R}Fonts/{name}.asset"; var old = Load<TMP_FontAsset>(path); if (old) return old;
            var a = TMP_FontAsset.CreateFontAsset(Load<Font>($"{R}Fonts/{ttf}.ttf"), 72, 7, UnityEngine.TextCore.LowLevel.GlyphRenderMode.SDFAA, size, size, AtlasPopulationMode.Dynamic, true);
            a.name = name; a.TryAddCharacters(chars, out var missing); if (!string.IsNullOrEmpty(missing)) Debug.LogWarning($"{name} missing: {missing}");
            a.atlasPopulationMode = AtlasPopulationMode.Static;
            AssetDatabase.CreateAsset(a, path); a.material.name = name + " Mat"; AssetDatabase.AddObjectToAsset(a.material, a);
            foreach (var t in a.atlasTextures) { t.name = name + " Atlas"; AssetDatabase.AddObjectToAsset(t, a); }
            return a;
        }
        /// UI Toolkit keeps its own font asset type, so the HUD gets matching copies with the same symbol fallback.
        static void UiFonts()
        {
            var sym = UiFont("Symbols", "SymbolsUI", null);
            foreach (var (f, n) in new[] { ("Caprasimo-Regular", "DisplayUI"), ("CourierPrime-Bold", "TypeUI"), ("PatrickHand-Regular", "HandUI"), ("BodyBold", "BodyUI") }) UiFont(f, n, sym);
        }
        static UnityEngine.TextCore.Text.FontAsset UiFont(string ttf, string name, UnityEngine.TextCore.Text.FontAsset fallback)
        {
            var path = $"{R}Fonts/{name}.asset"; var old = Load<UnityEngine.TextCore.Text.FontAsset>(path); if (old) return old;
            var a = UnityEngine.TextCore.Text.FontAsset.CreateFontAsset(Load<Font>($"{R}Fonts/{ttf}.ttf"), 64, 7, UnityEngine.TextCore.LowLevel.GlyphRenderMode.SDFAA, 1024, 1024, UnityEngine.TextCore.Text.AtlasPopulationMode.Dynamic, true);
            a.name = name; a.TryAddCharacters(fallback ? Chars : " ←↑→↓↖↗↘↙↺↻⟲⟳♩♪♫♬●○■□▲△▼▽◆◇★☆✓✔✗✘☐☑☒☎☂☃☀☁☽☾♠♣♥♦♡⚓⚙⚡☠⌂∞≠≤≥√πΩ▶◀·•"); if (fallback) a.fallbackFontAssetTable = new List<UnityEngine.TextCore.Text.FontAsset> { fallback };
            AssetDatabase.CreateAsset(a, path); a.material.name = name + " Mat"; AssetDatabase.AddObjectToAsset(a.material, a); foreach (var t in a.atlasTextures) { t.name = name + " Atlas"; AssetDatabase.AddObjectToAsset(t, a); } EditorUtility.SetDirty(a); return a;
        }

        static void Set(SerializedObject so, string p, object v)
        {
            var s = so.FindProperty(p); if (s == null) { Debug.LogWarning("no prop " + p); return; }
            if (v is int i) { if (s.propertyType == SerializedPropertyType.Float) s.floatValue = i; else s.intValue = i; } else if (v is float f) s.floatValue = f; else if (v is bool b) s.boolValue = b;
        }

        static void Rendering()
        {
            foreach (var pc in new[] { true, false })
            {
                var n = pc ? "PC" : "Mobile"; var a = Load<UniversalRenderPipelineAsset>($"Assets/Settings/{n}_RPAsset.asset"); var so = new SerializedObject(a);
                Set(so, "m_AdditionalLightsPerObjectLimit", 8); Set(so, "m_MSAA", pc ? 4 : 2); Set(so, "m_RenderScale", 1f); Set(so, "m_SupportsHDR", true);
                Set(so, "m_AdditionalLightShadowsSupported", true); Set(so, "m_SoftShadowsSupported", true); Set(so, "m_SoftShadowQuality", pc ? 2 : 1); Set(so, "m_AdditionalLightsShadowmapResolution", pc ? 2048 : 1024); Set(so, "m_MainLightShadowmapResolution", pc ? 2048 : 1024);
                Set(so, "m_ShadowDepthBias", .6f); Set(so, "m_ShadowNormalBias", .5f); so.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(a);
                var rd = Load<UniversalRendererData>($"Assets/Settings/{n}_Renderer.asset"); rd.renderingMode = RenderingMode.Forward; EditorUtility.SetDirty(rd);
// no renderer features: after switching platforms Unity 7 beta can strip SSAO's shaders and then every frame is black
                foreach (var f in rd.rendererFeatures.ToArray()) if (f) { AssetDatabase.RemoveObjectFromAsset(f); UnityEngine.Object.DestroyImmediate(f, true); } var ro = new SerializedObject(rd); ro.FindProperty("m_RendererFeatures").ClearArray(); ro.FindProperty("m_RendererFeatureMap").ClearArray(); ro.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(rd);
            }
        }

        static void Ui()
        {
            Directory.CreateDirectory(R + "UI");
            var tss = R + "UI/Theme.tss"; if (!File.Exists(tss)) { File.WriteAllText(tss, "@import url(\"unity-theme://default\");\n"); AssetDatabase.ImportAsset(tss); }
            var p = R + "UI/Panel.asset"; var ps = Load<PanelSettings>(p);
            if (!ps) { ps = ScriptableObject.CreateInstance<PanelSettings>(); AssetDatabase.CreateAsset(ps, p); }
            ps.themeStyleSheet = Load<ThemeStyleSheet>(tss); ps.scaleMode = PanelScaleMode.ConstantPixelSize; EditorUtility.SetDirty(ps);
        }

        static void Scene()
        {
            var s = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            new GameObject("What Did I Come In Here For").AddComponent<Game>();
            EditorSceneManager.SaveScene(s, "Assets/Scenes/Main.unity");
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Scenes/Main.unity", true) };
        }

        static void Player()
        {
            PlayerSettings.companyName = "Nearby"; PlayerSettings.productName = "What Did I Come In Here For"; PlayerSettings.bundleVersion = "1.2.0"; PlayerSettings.Android.bundleVersionCode = 3; PlayerSettings.iOS.buildNumber = "3";
            foreach (var t in new[] { NamedBuildTarget.Standalone, NamedBuildTarget.Android, NamedBuildTarget.iOS }) PlayerSettings.SetApplicationIdentifier(t, "com.nearbycoder.whatdidicomeinherefor");
            PlayerSettings.colorSpace = ColorSpace.Linear; PlayerSettings.runInBackground = true; PlayerSettings.defaultScreenWidth = 1440; PlayerSettings.defaultScreenHeight = 810; PlayerSettings.resizableWindow = true; PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.SplashScreen.show = false; var ic = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Icon.png"); if (ic) PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { ic }, IconKind.Any);
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation; PlayerSettings.allowedAutorotateToPortrait = false; PlayerSettings.allowedAutorotateToPortraitUpsideDown = false; PlayerSettings.allowedAutorotateToLandscapeLeft = PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64; PlayerSettings.iOS.targetOSVersionString = "16.0"; PlayerSettings.iOS.targetDevice = iOSTargetDevice.iPhoneAndiPad; PlayerSettings.iOS.appleEnableAutomaticSigning = false;
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip; PlayerSettings.WebGL.decompressionFallback = true; PlayerSettings.WebGL.template = "PROJECT:Wdi"; PlayerSettings.WebGL.dataCaching = true; PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.ExplicitlyThrownExceptionsOnly;
        }

        static string Arg(string k, string d) { var a = Environment.GetCommandLineArgs(); int i = Array.IndexOf(a, k); return i >= 0 && i + 1 < a.Length ? a[i + 1] : d; }

        /// -executeMethod Wdi.EditorTools.Pipeline.Build -to Mac|Windows|Linux|Android|iOS|Web|Sim -out path
        public static void Build()
        {
            var to = Arg("-to", "Mac"); var path = Arg("-out", "../dist/" + to); var o = new BuildPlayerOptions { scenes = new[] { "Assets/Scenes/Main.unity" }, locationPathName = path };
            switch (to)
            {
                case "Mac": o.target = BuildTarget.StandaloneOSX; o.targetGroup = BuildTargetGroup.Standalone; break;
                case "Windows": o.target = BuildTarget.StandaloneWindows64; o.targetGroup = BuildTargetGroup.Standalone; break;
                case "Linux": o.target = BuildTarget.StandaloneLinux64; o.targetGroup = BuildTargetGroup.Standalone; break;
                case "Android": o.target = BuildTarget.Android; o.targetGroup = BuildTargetGroup.Android; Sign(); break;
                case "iOS": o.target = BuildTarget.iOS; o.targetGroup = BuildTargetGroup.iOS; PlayerSettings.iOS.sdkVersion = iOSSdkVersion.DeviceSDK; break;
                case "Sim": o.target = BuildTarget.iOS; o.targetGroup = BuildTargetGroup.iOS; PlayerSettings.iOS.sdkVersion = iOSSdkVersion.SimulatorSDK; break;
                case "Web": o.target = BuildTarget.WebGL; o.targetGroup = BuildTargetGroup.WebGL; break;
            }
            var r = BuildPipeline.BuildPlayer(o);
            // never leave this machine's key in the project: a fresh clone must build with the debug key
            PlayerSettings.Android.useCustomKeystore = false; PlayerSettings.Android.keystoreName = PlayerSettings.Android.keyaliasName = ""; AssetDatabase.SaveAssets();
            Debug.Log($"BUILD {to}: {r.summary.result} {r.summary.totalSize / 1048576} MB in {r.summary.totalTime}");
            if (r.summary.result != BuildResult.Succeeded) EditorApplication.Exit(1);
        }
        static void Sign()
        {
            var ks = Environment.GetEnvironmentVariable("WDI_KEYSTORE"); if (string.IsNullOrEmpty(ks)) return;
            PlayerSettings.Android.useCustomKeystore = true; PlayerSettings.Android.keystoreName = ks; PlayerSettings.Android.keyaliasName = "wdi";
            PlayerSettings.Android.keystorePass = PlayerSettings.Android.keyaliasPass = Environment.GetEnvironmentVariable("WDI_KEYPASS");
        }
    }
}
