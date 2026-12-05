using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using Debug = UnityEngine.Debug;

public static class PeerReleaseBuild
{
    const string BuildInfoPath = "Assets/Resources/BuildInfo.asset";

    [MenuItem("Tools/Distribution/Build Signed Peer APK")]
    public static void Build()
    {
        var form = Resources.Load<TextAsset>("PeerFeedbackUrl");
        if (form == null || !Uri.TryCreate(form.text.Trim(), UriKind.Absolute, out var url)
            || url.Scheme != Uri.UriSchemeHttps
            || !(url.Host == "forms.gle" || (url.Host == "docs.google.com" && url.AbsolutePath.StartsWith("/forms/", StringComparison.Ordinal))))
            throw new InvalidOperationException("Add the verified Google Forms responder link to Assets/Resources/PeerFeedbackUrl.txt.");

        BuildSignedApk("Builds");
    }

    [MenuItem("Tools/Distribution/Build Final Signed APK")]
    public static void BuildFinal()
    {
        BuildSignedApk("Builds/Final");
    }

    static void BuildSignedApk(string folder)
    {
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
            throw new InvalidOperationException("Switch the active build target to Android.");
        if (PlayerSettings.GetScriptingBackend(NamedBuildTarget.Android) != ScriptingImplementation.IL2CPP
            || PlayerSettings.Android.targetArchitectures != AndroidArchitecture.ARM64)
            throw new InvalidOperationException("The signed Android release requires IL2CPP and ARM64 only.");
        if (!PlayerSettings.Android.useCustomKeystore ||
            !File.Exists(PlayerSettings.Android.keystoreName) ||
            string.IsNullOrEmpty(PlayerSettings.Android.keyaliasName) ||
            string.IsNullOrEmpty(PlayerSettings.Android.keystorePass) ||
            string.IsNullOrEmpty(PlayerSettings.Android.keyaliasPass))
            throw new InvalidOperationException("Select the existing release keystore and enter both passwords in Unity Publishing Settings.");

        string path = $"{folder}/NoStarsRemain-{PlayerSettings.bundleVersion}-arm64.apk";
        if (File.Exists(path))
            throw new InvalidOperationException("Archive the existing APK before building a new binary under this version.");

        var asset = AssetDatabase.LoadAssetAtPath<BuildInfo>(BuildInfoPath);
        if (asset == null) throw new InvalidOperationException($"Build metadata asset is missing at {BuildInfoPath}.");

        string source = ReadGit("rev-parse --short HEAD");
        if (ReadGit("status --porcelain -- Assets Packages ProjectSettings").Length > 0) source += "+dirty";

        Directory.CreateDirectory(folder);
        bool appBundle = EditorUserBuildSettings.buildAppBundle;
        string originalMetadata = EditorJsonUtility.ToJson(asset);
        BuildReport report;
        try
        {
            var metadata = new SerializedObject(asset);
            metadata.FindProperty("buildDate").stringValue = DateTime.UtcNow.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
            metadata.FindProperty("gitHash").stringValue = source;
            metadata.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssetIfDirty(asset);

            EditorUserBuildSettings.buildAppBundle = false;
            report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path).ToArray(),
                locationPathName = path,
                target = BuildTarget.Android,
                options = BuildOptions.None
            });
        }
        finally
        {
            EditorUserBuildSettings.buildAppBundle = appBundle;
            EditorJsonUtility.FromJsonOverwrite(originalMetadata, asset);
            EditorUtility.SetDirty(asset);
            AssetDatabase.SaveAssetIfDirty(asset);
        }

        if (report.summary.result != BuildResult.Succeeded)
            throw new InvalidOperationException($"Signed APK build failed: {report.summary.result}");
        using var apk = File.OpenRead(path);
        using var sha = SHA256.Create();
        string hash = BitConverter.ToString(sha.ComputeHash(apk)).Replace("-", "").ToLowerInvariant();
        Debug.Log($"[Signed APK] {path} version={PlayerSettings.bundleVersion} code={PlayerSettings.Android.bundleVersionCode} guid={report.summary.guid} source={source} sha256={hash}");
    }

    static string ReadGit(string arguments)
    {
        using var process = Process.Start(new ProcessStartInfo("git", arguments)
        {
            WorkingDirectory = Path.GetFullPath(Path.Combine(Application.dataPath, "..")),
            UseShellExecute = false,
            RedirectStandardOutput = true,
            CreateNoWindow = true
        });
        if (process == null) throw new InvalidOperationException("Git could not be started.");
        string output = process.StandardOutput.ReadToEnd().Trim();
        process.WaitForExit();
        if (process.ExitCode != 0) throw new InvalidOperationException($"Git could not determine the build source ({arguments}).");
        return output;
    }
}
