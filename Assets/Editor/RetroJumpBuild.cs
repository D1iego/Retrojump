using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class RetroJumpBuild
{
    [MenuItem("RetroJump/Exportar para web")]
    public static void Export()
    {
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.WebGL)
            throw new InvalidOperationException("Selecciona Web en Build Profiles.");
        string[] scenes = {"MenuPrincipal", "Nivel#1", "Escena#2", "MainScene", "Win"};
        string[] paths = scenes.Select(n => "Assets/Scenes/" + n + ".unity").ToArray();
        if (!paths.All(File.Exists)) throw new FileNotFoundException("Falta una escena de RetroJump.");
        EditorBuildSettings.scenes = paths.Select(p => new EditorBuildSettingsScene(p, true)).ToArray();
        PlayerSettings.productName = "RetroJump";
        PlayerSettings.defaultWebScreenWidth = 960;
        PlayerSettings.defaultWebScreenHeight = 540;
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = true;
        PlayerSettings.SetIl2CppCodeGeneration(NamedBuildTarget.WebGL, Il2CppCodeGeneration.OptimizeSize);
        PlayerSettings.SplashScreen.show = false;
        AssetDatabase.SaveAssets();
        var options = new BuildPlayerOptions {
            scenes = paths, target = BuildTarget.WebGL,
            locationPathName = Environment.GetEnvironmentVariable("RETROJUMP_OUTPUT") ?? "Builds/RetroJump",
            options = BuildOptions.None
        };
        Debug.Log("RetroJump | Inicio de compilación web");
        BuildReport report = BuildPipeline.BuildPlayer(options);
        Debug.Log("RetroJump | " + report.summary.result + " | " + report.summary.totalSize + " bytes");
        if (report.summary.result != BuildResult.Succeeded)
            throw new Exception("Exportación fallida (" + report.summary.totalErrors + " errores)");
    }
}
