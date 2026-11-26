#if UNITY_EDITOR && UNITY_CLOUD_BUILD
using UnityEditor;
using UnityEngine;
public static class MallCloudBuildHooks
{
    // Configure this exact method in Unity Build Automation > Advanced Settings > Pre-Export Method.
    public static void PreExport()
    {
        Debug.Log("Mall Simulator: generating scene for cloud build...");
        MallSceneBuilder.BuildScene();
        PlayerSettings.applicationIdentifier = "com.studiokamu.mallsimulator";
        PlayerSettings.productName = "Mall Simulator";
        PlayerSettings.companyName = "Studio Kamu";
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.bundleVersion = "0.1.0";
        PlayerSettings.Android.bundleVersionCode = 1;
        Debug.Log("Mall Simulator: scene generated and Android settings applied.");
    }
}
#endif
