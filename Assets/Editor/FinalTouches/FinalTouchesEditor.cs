using UnityEditor;
namespace LighthouseKeepers.FinalTouches.Editor
{
    [InitializeOnLoad] public static class FinalTouchesEditor
    {
        static FinalTouchesEditor(){EditorUtility.audioMasterMute=true;}
    }
    // Preserve the FBX metre units instead of treating its centimetre coordinates
    // as Unity metres. Scoped to this authored asset only.
    public sealed class ManualPumpImporter : AssetPostprocessor
    {
        void OnPreprocessModel()
        {
            if(!assetPath.StartsWith("Assets/WatchDemo/Resources/FinalTouches/")||!assetPath.EndsWith(".fbx"))return;
            var model=(ModelImporter)assetImporter;
            model.globalScale=1;model.useFileScale=true;model.importAnimation=false;model.isReadable=assetPath.EndsWith("KeeperBunks.fbx")||assetPath.EndsWith("WatchBelongings.fbx")||assetPath.EndsWith("Stores.fbx");
            model.importCameras=false;model.importLights=false;
            model.materialImportMode=ModelImporterMaterialImportMode.ImportStandard;
        }
    }
    public sealed class FinalTouchesTextureImporter : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            if(!assetPath.StartsWith("Assets/WatchDemo/Resources/FinalTouches/"))return;
            var t=(TextureImporter)assetImporter;
            bool normal=assetPath.EndsWith("Normal.png");
            bool print=assetPath.EndsWith("Paper.png")||assetPath.EndsWith("Gauge.png");
            t.textureType=normal?TextureImporterType.NormalMap:TextureImporterType.Default;
            t.sRGBTexture=!normal;t.mipmapEnabled=true;t.anisoLevel=4;
            t.filterMode=UnityEngine.FilterMode.Trilinear;
            t.wrapMode=print?UnityEngine.TextureWrapMode.Clamp:UnityEngine.TextureWrapMode.Repeat;
            t.maxTextureSize=print?2048:1024;
            var android=t.GetPlatformTextureSettings("Android");android.overridden=true;
            android.maxTextureSize=t.maxTextureSize;
            android.format=normal||print?TextureImporterFormat.ASTC_4x4:TextureImporterFormat.ASTC_6x6;
            t.SetPlatformTextureSettings(android);
        }
    }
}
