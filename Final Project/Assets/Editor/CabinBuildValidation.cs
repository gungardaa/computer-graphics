using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class CabinBuildValidation
{
    [MenuItem("Cabin/Build Windows Preview")]
    private static void BuildWindowsPreview()
    {
        Directory.CreateDirectory("Builds");
        BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { "Assets/Scenes/Cabin_Main.unity" },
            locationPathName = "Builds/PinehavenCabin.exe",
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        });

        Debug.Log($"Pinehaven Windows build: {report.summary.result}; " +
                  $"errors: {report.summary.totalErrors}, warnings: {report.summary.totalWarnings}.");
    }
}
