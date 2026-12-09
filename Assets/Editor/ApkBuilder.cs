using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

// ИНСТРУМЕНТ: собирает APK для Android со всеми сценами из Build Settings.
// Меню: Tools → Build APK. Файл появится в папке проекта: Builds/PenguinIceRun.apk
// Tools → Build APK (Development) — версия для Profiler (телефон по USB): Builds/PenguinIceRun_Dev.apk
// Tools → Build AAB (Release) — подписанный Android App Bundle для Google Play: Builds/PenguinIceRun.aab
// Все сборки: IL2CPP + ARM64 (так требует Google Play). Версия и версионный код — здесь.
public static class ApkBuilder
{
    const string Version = "1.0.0";   // видит игрок
    const int VersionCode = 2;        // растёт с каждой загрузкой в Google Play

    [MenuItem("Tools/Build AAB (Release)")]
    public static void BuildAab()
    {
        // ключ подписи: путь хранится в настройках, ПАРОЛИ вводятся вручную в Publishing Settings (в git их нет)
        if (!PlayerSettings.Android.useCustomKeystore || string.IsNullOrEmpty(PlayerSettings.Android.keystorePass)
            || string.IsNullOrEmpty(PlayerSettings.Android.keyaliasPass))
        {
            Debug.LogError("APK BUILD: no keystore. Player Settings → Publishing Settings → Custom Keystore + passwords");
            return;
        }
        EditorUserBuildSettings.buildAppBundle = true;
        Build("Builds/PenguinIceRun.aab", BuildOptions.None);
        EditorUserBuildSettings.buildAppBundle = false;
    }

    [MenuItem("Tools/Build APK")]
    public static void Build()
    {
        Build("Builds/PenguinIceRun.apk", BuildOptions.None);
    }

    [MenuItem("Tools/Build APK (Development)")]
    public static void BuildDev()
    {
        Build("Builds/PenguinIceRun_Dev.apk", BuildOptions.Development | BuildOptions.ConnectWithProfiler);
    }

    static void Build(string file, BuildOptions options)
    {
        PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android, "com.madok.penguinice");
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.bundleVersion = Version;
        PlayerSettings.Android.bundleVersionCode = VersionCode;
        Texture2D icon = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Store/icon_512.png");   // иконка игры
        if (icon != null) PlayerSettings.SetIcons(UnityEditor.Build.NamedBuildTarget.Unknown, new[] { icon }, IconKind.Any);

        Directory.CreateDirectory("Builds");
        string path = Path.GetFullPath(file);
        BuildPlayerOptions opt = new BuildPlayerOptions
        {
            scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
            locationPathName = path,
            target = BuildTarget.Android,
            options = options
        };
        BuildReport r = BuildPipeline.BuildPlayer(opt);
        Debug.Log("APK BUILD: " + r.summary.result + " -> " + path + " errors=" + r.summary.totalErrors);
    }
}
