using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class WebGLBuildHelper
{
    private const string OutputFolder = "Build/WebGL";

    [MenuItem("Tools/Zombie Slayer/Build WebGL for AWS")]
    public static void BuildWebGLForAws()
    {
        string[] scenes = EditorBuildSettings.scenes
            .Where(s => s.enabled)
            .Select(s => s.path)
            .ToArray();

        if (scenes.Length == 0)
        {
            Debug.LogError("[WebGLBuild] No enabled scenes found in Build Settings!");
            return;
        }

        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = true;
        PlayerSettings.WebGL.dataCaching = true;
        PlayerSettings.WebGL.template = "PROJECT:ZombieSlayer";
        PlayerSettings.defaultWebScreenWidth = 1280;
        PlayerSettings.defaultWebScreenHeight = 720;
        PlayerSettings.productName = "Zombie Slayer";

        Directory.CreateDirectory(OutputFolder);

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = OutputFolder,
            target = BuildTarget.WebGL,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result == BuildResult.Succeeded)
        {
            Debug.Log($"[WebGLBuild] SUCCESS! Output: {Path.GetFullPath(OutputFolder)} ({report.summary.totalSize / (1024 * 1024)} MB). Run aws-backend/deploy-webgl.ps1 to publish.");
        }
        else
        {
            Debug.LogError($"[WebGLBuild] FAILED: {report.summary.result} ({report.summary.totalErrors} errors)");
        }
    }

    [MenuItem("Tools/Zombie Slayer/Reimport Group 1 UI Sprites")]
    public static void ReimportGroup1Sprites()
    {
        string[] folders = { "Assets/Resources/UI", "Assets/Resources/ShopIcons" };
        foreach (string folder in folders)
        {
            if (!Directory.Exists(folder)) continue;
            string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { folder });
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer != null)
                {
                    importer.textureType = TextureImporterType.Sprite;
                    importer.spriteImportMode = SpriteImportMode.Single;
                    importer.alphaIsTransparency = true;
                    importer.mipmapEnabled = false;
                    importer.SaveAndReimport();
                }
            }
        }
        Debug.Log("[Group1UI] Reimported all UI & ShopIcons textures as Sprites.");
    }
}
