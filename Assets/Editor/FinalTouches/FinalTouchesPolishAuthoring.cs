using System;
using UnityEditor;
using UnityEngine;
namespace LighthouseKeepers.FinalTouches.Editor
{
    public static class FinalTouchesPolishAuthoring
    {
        const string Root="Assets/WatchDemo/Resources/FinalTouches/";
        public static void Materials()
        {
            EditorUtility.audioMasterMute=true;
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            Make("PumpEnamel",.15f,.30f,"PumpEnamelNormal");
            Make("PumpBrass",.45f,.37f);
            Make("PumpRubber",0,.18f);
            Make("PumpGauge",0,.10f);
            Make("TelegramPaper",0,.08f);
            Make("TelegramTray",.18f,.25f);
            AssetDatabase.SaveAssets();
            Debug.Log("FINAL_TOUCHES_POLISH_MATERIALS_READY");
        }
        static void Make(string name,float metal,float smooth,string normal=null)
        {
            string path=Root+name+"Mat.mat";
            var material=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(!material){material=new Material(Shader.Find("Universal Render Pipeline/Lit")){name=name+"Mat"};AssetDatabase.CreateAsset(material,path);}
            var texture=AssetDatabase.LoadAssetAtPath<Texture2D>(Root+name+".png");if(!texture)throw new InvalidOperationException("Missing texture "+name);
            material.SetTexture("_BaseMap",texture);material.SetColor("_BaseColor",name=="TelegramPaper"?new Color(.65f,.65f,.65f):Color.white);
            if(name=="TelegramPaper"){material.SetFloat("_SpecularHighlights",0);material.EnableKeyword("_SPECULARHIGHLIGHTS_OFF");}
            material.SetFloat("_Metallic",metal);material.SetFloat("_Smoothness",smooth);
            material.EnableKeyword("_EMISSION");material.SetColor("_EmissionColor",Color.black);
            if(normal!=null){material.SetTexture("_BumpMap",AssetDatabase.LoadAssetAtPath<Texture2D>(Root+normal+".png"));material.SetFloat("_BumpScale",.40f);material.EnableKeyword("_NORMALMAP");}
            EditorUtility.SetDirty(material);
        }
        [MenuItem("Lighthouse Keepers/Final Touches/Rebuild polish materials and room lighting")]
        public static void ApplyAndBake(){Materials();QuestQualityLighting.Bake();}
    }
}
