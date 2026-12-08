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
            if(assetPath!="Assets/WatchDemo/Resources/FinalTouches/ManualBilgePump.fbx")return;
            var model=(ModelImporter)assetImporter;
            model.globalScale=1;model.useFileScale=true;model.importAnimation=false;
            model.importCameras=false;model.importLights=false;
            model.materialImportMode=ModelImporterMaterialImportMode.ImportStandard;
        }
    }
}
