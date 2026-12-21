using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace TechLine.Editor
{
    public static class BuildScript
    {
        public const string AppVersion = "0.1.0";

        [MenuItem("TechLine/Build Windows")]
        public static void BuildWindows()
        {
            PlayerSettings.companyName = "cloudstart-team";
            PlayerSettings.productName = "TechLine";
            PlayerSettings.bundleVersion = AppVersion;

            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone, BuildTarget.StandaloneWindows64))
            {
                Debug.LogError("TechLine build failed: Windows 64-bit build support is not installed.");
                return;
            }

            string directory = "Builds/Windows";
            Directory.CreateDirectory(directory);
            string location = Path.Combine(directory, "TechLine.exe");

            var options = new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Scenes/SampleScene.unity" },
                locationPathName = location,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            Debug.Log("TechLine build result: " + report.summary.result + " -> " + location);
        }
    }
}
