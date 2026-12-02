using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace PosterCapture
{
    public static class PosterAssets
    {
        public const string PipelinePath = "Assets/Settings/PosterCaptureURP.asset";
        public const string RendererPath = "Assets/Settings/PosterCaptureRendererData.asset";
        public const string ProfilePath = "Assets/Settings/PosterCapture.asset";
        public const string ShotsPath = "Assets/Editor/PosterCapture/Shots";
        public static UniversalRenderPipelineAsset Pipeline => AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(PipelinePath);

        internal static void Set(UnityEngine.Object o, string path, object value)
        {
            var so = new SerializedObject(o);
            var p = so.FindProperty(path) ?? throw new InvalidOperationException(o.name + ": missing " + path);
            if (value is bool b) p.boolValue=b;
            else if(value is int i) p.intValue=i;
            else if(value is float f) p.floatValue=f;
            else p.objectReferenceValue=(UnityEngine.Object)value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
        [MenuItem("Lighthouse Keepers/Poster Capture/Create or Update Capture Assets")]
        public static void Ensure()
        {
            EditorUtility.audioMasterMute = true;
            Directory.CreateDirectory(ShotsPath);
            if(!AssetDatabase.LoadAssetAtPath<UniversalRendererData>(RendererPath))
                AssetDatabase.CopyAsset("Assets/Settings/PC_Renderer.asset", RendererPath);
            var renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(RendererPath);
            renderer.name="PosterCaptureRendererData";
            // Forward, with real shadow maps. The cloned renderer owns its SSAO subasset.
            Set(renderer,"m_RenderingMode",0);
            Set(renderer,"m_DepthPrimingMode",0);
            renderer.postProcessData=AssetDatabase.LoadAssetAtPath<PostProcessData>("Packages/com.unity.render-pipelines.universal/Runtime/Data/PostProcessData.asset");
            foreach(var feature in renderer.rendererFeatures)
            {
                feature.SetActive(feature.GetType().Name=="ScreenSpaceAmbientOcclusion");
                if(feature.isActive)
                {
                    Set(feature,"m_Settings.Intensity",.6f);
                    Set(feature,"m_Settings.Radius",.25f);
                    Set(feature,"m_Settings.Downsample",true);
                }
            }
            EditorUtility.SetDirty(renderer);
            if(!Pipeline) AssetDatabase.CopyAsset("Assets/_LighthouseKeepers/Settings/RenderPipeline/EditorPreviewPipeline.asset",PipelinePath);
            var p=Pipeline;p.name="PosterCaptureURP";
            var s=new SerializedObject(p);var list=s.FindProperty("m_RendererDataList");list.arraySize=1;list.GetArrayElementAtIndex(0).objectReferenceValue=renderer;s.ApplyModifiedPropertiesWithoutUndo();
            p.supportsHDR=true;p.msaaSampleCount=8;p.renderScale=1;
            p.supportsCameraDepthTexture=true;p.supportsCameraOpaqueTexture=true;
            p.shadowDistance=120;p.shadowCascadeCount=4;p.mainLightShadowmapResolution=4096;
            p.maxAdditionalLightsCount=8;
            Set(p,"m_MainLightRenderingMode",1);Set(p,"m_MainLightShadowsSupported",true);
            Set(p,"m_SoftShadowsSupported",true);Set(p,"m_AdditionalLightsRenderingMode",1);
            Set(p,"m_AdditionalLightShadowsSupported",true);Set(p,"m_AdditionalLightsShadowmapResolution",4096);
            Set(p,"m_UseAdaptivePerformance",false);
            var profile=AssetDatabase.LoadAssetAtPath<VolumeProfile>(ProfilePath);
            if(!profile){profile=ScriptableObject.CreateInstance<VolumeProfile>();profile.name="PosterCapture";AssetDatabase.CreateAsset(profile,ProfilePath);}
            T Add<T>() where T:VolumeComponent { if(profile.TryGet<T>(out var c))return c;c=profile.Add<T>(true);AssetDatabase.AddObjectToAsset(c,profile);return c; }
            Add<Tonemapping>().mode.Override(TonemappingMode.ACES);
            var color=Add<ColorAdjustments>();color.postExposure.Override(.4f);color.contrast.Override(12);color.saturation.Override(6);
            var wb=Add<WhiteBalance>();wb.temperature.Override(-8);wb.tint.Override(2);
            // Small tint magnitude preserves neutral machinery and skin; no crushed teal shadows.
            var smh=Add<ShadowsMidtonesHighlights>();smh.shadows.Override(new Vector4(.83f,.94f,1.05f,0));smh.highlights.Override(new Vector4(1.08f,1.015f,.89f,0));
            var bloom=Add<Bloom>();bloom.threshold.Override(.9f);bloom.intensity.Override(.45f);bloom.scatter.Override(.65f);bloom.highQualityFiltering.Override(true);
            var v=Add<Vignette>();v.intensity.Override(.28f);v.smoothness.Override(.4f);
            var grain=Add<FilmGrain>();grain.type.Override(FilmGrainLookup.Medium1);grain.intensity.Override(.12f);grain.response.Override(.8f);
            Add<ChromaticAberration>().intensity.Override(.015f);Add<LensDistortion>().intensity.Override(-.025f);
            var dof=Add<DepthOfField>();dof.mode.Override(DepthOfFieldMode.Bokeh);dof.focusDistance.Override(2);dof.aperture.Override(3.5f);dof.focalLength.Override(50);
            Add<MotionBlur>().intensity.Override(0);
            Set(p,"m_VolumeProfile",profile);
            EditorUtility.SetDirty(p);EditorUtility.SetDirty(profile);
            var quality=new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/QualitySettings.asset")[0]);
            var levels=quality.FindProperty("m_QualitySettings");int index=-1;
            for(int i=0;i<levels.arraySize;i++)if(levels.GetArrayElementAtIndex(i).FindPropertyRelative("name").stringValue=="PosterCapture")index=i;
            if(index<0){index=levels.arraySize;levels.InsertArrayElementAtIndex(index);}
            var level=levels.GetArrayElementAtIndex(index);level.FindPropertyRelative("name").stringValue="PosterCapture";
            level.FindPropertyRelative("customRenderPipeline").objectReferenceValue=p;
            level.FindPropertyRelative("antiAliasing").intValue=8;
            var excluded=level.FindPropertyRelative("excludedTargetPlatforms");excluded.arraySize=3;
            excluded.GetArrayElementAtIndex(0).stringValue="Android";excluded.GetArrayElementAtIndex(1).stringValue="iPhone";excluded.GetArrayElementAtIndex(2).stringValue="Lumin";
            quality.ApplyModifiedPropertiesWithoutUndo();
            // m_CurrentQuality and m_PerPlatformDefaultQuality are deliberately not written.
            AssetDatabase.SaveAssets();
        }

        [MenuItem("Lighthouse Keepers/Poster Capture/Create Default Shot List")]
        public static void Defaults()
        {
            Ensure();
            Add("01-hero-a",ShotKind.Hero,new(29,2.8f,-31),new(-5,10,0),62, new(5120,2160),false);
            Add("01-hero-b",ShotKind.Hero,new(35,3.5f,-23),new(-5,9.4f,0),59,new(5120,2160),false);
            Add("01-hero-c",ShotKind.Hero,new(24,4,-36),new(-5,10.1f,0),60,new(5120,2160),false);
            Add("02-beacon",ShotKind.Beacon,new(.9f,11.4f,.6f),new(-3.2f,11.1f,0),64);
            Add("03-pipe",ShotKind.Pipe,new(1.45f,1.48f,-1.5f),new(3.3f,1.1f,.1f),58);
            Add("04-generator-a",ShotKind.Generator,new(-.35f,4.8f,1.4f),new(1,4.45f,3.4f),55);
            Add("04-generator-b",ShotKind.Generator,new(2.2f,4.75f,1.45f),new(.9f,4.35f,3.55f),56);
            Add("04-generator-c",ShotKind.Generator,new(-.15f,4.4f,2.0f),new(.85f,4.4f,3.4f),60);
            Add("05-radio",ShotKind.Radio,new(1.5f,11.4f,-1.4f),new(2.1f,11.1f,0),56);
            Add("06-crew-a",ShotKind.Crew,new(-1.9f,4.75f,.8f),new(.45f,4.35f,2.7f),62);
            Add("06-crew-b",ShotKind.Crew,new(2.8f,4.9f,.5f),new(.3f,4.35f,2.8f),62);
            Add("06-crew-c",ShotKind.Crew,new(-1.7f,4.1f,1.5f),new(.5f,4.35f,2.6f),63);
            Add("07-verticality",ShotKind.Verticality,new(-1.1f,1.3f,1.3f),new(-.2f,9.7f,-.6f),86,new(1440,2560),false);
            Add("08-house",ShotKind.House,new(-1.1f,1.3f,-7.6f),new(-3.2f,1.05f,-8.4f),57);
            AssetDatabase.SaveAssets();AssetDatabase.Refresh();
        }
        static void Add(string id,ShotKind kind,Vector3 camera,Vector3 target,float fov,Vector2Int size=default,bool dof=true)
        {
            string path=ShotsPath+"/"+id+".asset";
            if(AssetDatabase.LoadAssetAtPath<PosterShot>(path))return;
            var shot=ScriptableObject.CreateInstance<PosterShot>();shot.shotName=id;shot.kind=kind;shot.cameraPosition=camera;
            shot.cameraRotation=Quaternion.LookRotation(target-camera).eulerAngles;shot.fieldOfView=fov;shot.focusDistance=Vector3.Distance(camera,target);
            shot.resolution=size==default?new Vector2Int(2560,1440):size;shot.dofEnabled=dof;
            shot.supersample=kind==ShotKind.Hero?1:2;
            shot.powerState=kind!=ShotKind.Generator;shot.floodLevel=kind==ShotKind.Pipe?.24f:0;
            shot.keyPosition=target+new Vector3(-.6f,1.4f,-.65f);shot.keyTarget=target;
            shot.rimPosition=target+new Vector3(1.1f,1.1f,.5f);
            shot.notes="Staged in-engine capture, desktop-only lighting and post. Not Quest appearance or co-op transport evidence.";
            AssetDatabase.CreateAsset(shot,path);
        }
    }
}
