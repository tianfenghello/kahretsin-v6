using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class BuildAndroid
{
	public const string OutputPath = "Builds/KAHRETSIN_V6_joystick.apk";

	[MenuItem("Tools/Build APK (Android)")]
	public static void BuildAPK()
	{
		string[] array = CollectScenes();
		if (array.Length == 0)
		{
			Debug.LogError("[BuildAndroid] 没找到场景，检查 Assets/Scene");
			return;
		}
		EditorBuildSettings.scenes = ToBuildSettings(array);
		Directory.CreateDirectory("Builds");

		PlayerSettings.companyName = string.IsNullOrEmpty(PlayerSettings.companyName) ? "Kahretsin" : PlayerSettings.companyName;
		PlayerSettings.productName = string.IsNullOrEmpty(PlayerSettings.productName) ? "KAHRETSIN V6" : PlayerSettings.productName;
		PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.kahretsin.v6");
		PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
		PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
		PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7;
		PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.Mono2x);
		PlayerSettings.Android.bundleVersionCode = Mathf.Max(1, PlayerSettings.Android.bundleVersionCode);

		BuildPlayerOptions buildPlayerOptions = new BuildPlayerOptions();
		buildPlayerOptions.scenes = array;
		buildPlayerOptions.locationPathName = OutputPath;
		buildPlayerOptions.target = BuildTarget.Android;
		buildPlayerOptions.options = BuildOptions.None;

		BuildReport buildReport = BuildPipeline.BuildPlayer(buildPlayerOptions);
		BuildSummary summary = buildReport.summary;
		Debug.Log("[BuildAndroid] result=" + summary.result + " size=" + summary.totalSize + " errors=" + summary.totalErrors);
		if (summary.result == BuildResult.Succeeded)
		{
			Debug.Log("[BuildAndroid] APK: " + Path.GetFullPath(OutputPath));
		}
	}

	private static string[] CollectScenes()
	{
		List<string> list = new List<string>();
		string[] files = Directory.GetFiles("Assets/Scene", "*.unity", SearchOption.AllDirectories);
		for (int i = 0; i < files.Length; i++)
		{
			list.Add(files[i].Replace('\\', '/'));
		}
		string text = "";
		for (int j = 0; j < list.Count; j++)
		{
			if (list[j].EndsWith("/MainMenu.unity"))
			{
				text = list[j];
				list.RemoveAt(j);
				break;
			}
		}
		list.Sort();
		if (!string.IsNullOrEmpty(text))
		{
			list.Insert(0, text);
		}
		return list.ToArray();
	}

	private static EditorBuildSettingsScene[] ToBuildSettings(string[] paths)
	{
		EditorBuildSettingsScene[] array = new EditorBuildSettingsScene[paths.Length];
		for (int i = 0; i < paths.Length; i++)
		{
			array[i] = new EditorBuildSettingsScene(paths[i], true);
		}
		return array;
	}
}