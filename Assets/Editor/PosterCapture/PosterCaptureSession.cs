using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Object=UnityEngine.Object;

namespace PosterCapture
{
    // All changes are scoped to one Play-mode shot. Reverse-order restoration also runs
    // on exceptions, assembly reload, Play-mode exit and Editor shutdown.
    public sealed class PosterCaptureSession:IDisposable
    {
        static PosterCaptureSession active;
        readonly List<Action> undo=new();
        readonly List<Object> owned=new();
        readonly Dictionary<Material,Material> materials=new();
        bool disposed;
        public GameObject Root {get;}
        public Camera Camera {get;}
        public PosterShot Shot {get;}
        public VolumeProfile Profile {get;}
        public int EffectiveMSAA {get;}
        public readonly List<AvatarPose> StagedPoses=new();
        public static void RestoreActive()=>active?.Dispose();
        public PosterCaptureSession(PosterShot shot)
        {
            if(active!=null)throw new InvalidOperationException("One capture session at a time.");
            active=this;Shot=shot;
            try
            {
                EditorUtility.audioMasterMute=true;
                int oldQuality=QualitySettings.GetQualityLevel();var oldPipeline=QualitySettings.renderPipeline;
                int captureQuality=Array.IndexOf(QualitySettings.names,"PosterCapture");
                if(captureQuality<0)throw new InvalidOperationException("Create the capture assets before beginning a session.");
                QualitySettings.SetQualityLevel(captureQuality,true);
                var originalCapturePipeline=QualitySettings.renderPipeline;
                undo.Add(()=>{QualitySettings.SetQualityLevel(captureQuality,false);QualitySettings.renderPipeline=originalCapturePipeline;QualitySettings.SetQualityLevel(oldQuality,false);QualitySettings.renderPipeline=oldPipeline;});
                var capturePipeline=Own(Object.Instantiate(PosterAssets.Pipeline));
                var probe=new RenderTextureDescriptor(512,512,RenderTextureFormat.ARGBHalf,24){msaaSamples=8};
                EffectiveMSAA=SystemInfo.GetRenderTextureSupportedMSAASampleCount(probe);
                capturePipeline.msaaSampleCount=EffectiveMSAA;
                QualitySettings.renderPipeline=capturePipeline;
                float oldScale=Time.timeScale;undo.Add(()=>Time.timeScale=oldScale);Time.timeScale=0;
                var mode=RenderSettings.ambientMode;var sky=RenderSettings.ambientSkyColor;var eq=RenderSettings.ambientEquatorColor;var ground=RenderSettings.ambientGroundColor;
                float ambient=RenderSettings.ambientIntensity,reflection=RenderSettings.reflectionIntensity;
                bool fog=RenderSettings.fog;float density=RenderSettings.fogDensity;Color fogColor=RenderSettings.fogColor;var fogMode=RenderSettings.fogMode;
                undo.Add(()=>{RenderSettings.ambientMode=mode;RenderSettings.ambientSkyColor=sky;RenderSettings.ambientEquatorColor=eq;RenderSettings.ambientGroundColor=ground;RenderSettings.ambientIntensity=ambient;RenderSettings.reflectionIntensity=reflection;RenderSettings.fog=fog;RenderSettings.fogDensity=density;RenderSettings.fogColor=fogColor;RenderSettings.fogMode=fogMode;});
                RenderSettings.ambientMode=AmbientMode.Trilight;RenderSettings.ambientSkyColor=new Color(.10f,.15f,.21f);RenderSettings.ambientEquatorColor=new Color(.055f,.075f,.10f);RenderSettings.ambientGroundColor=new Color(.025f,.035f,.046f);RenderSettings.ambientIntensity=.2f;RenderSettings.reflectionIntensity=.35f;
                RenderSettings.fog=shot.kind==ShotKind.Hero||shot.kind==ShotKind.Beacon;RenderSettings.fogMode=FogMode.ExponentialSquared;RenderSettings.fogDensity=shot.kind==ShotKind.Hero?.009f:.004f;RenderSettings.fogColor=new Color(.045f,.07f,.10f);
                // Freeze all game presentation writers so a runtime light budget/highlight pass
                // cannot overwrite this isolated render. Restore their exact enabled states.
                foreach(var b in Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))
                    if(b.enabled&&b.gameObject.scene.IsValid()&&(b.GetType().Namespace?.StartsWith("LighthouseKeepers")==true||b.GetType().Namespace?.StartsWith("UnityEngine.XR")==true)){var t=b;undo.Add(()=>{if(t)t.enabled=true;});t.enabled=false;}
                foreach(var volume in Object.FindObjectsByType<Volume>(FindObjectsSortMode.None)){bool enabled=volume.enabled;undo.Add(()=>{if(volume)volume.enabled=enabled;});volume.enabled=false;}
                foreach(var light in Object.FindObjectsByType<Light>(FindObjectsSortMode.None)){bool enabled=light.enabled;undo.Add(()=>{if(light)light.enabled=enabled;});light.enabled=false;}
                Root=Own(new GameObject("[EDITOR ONLY] Poster capture session"));Root.hideFlags=HideFlags.DontSave;
                var cameraGO=new GameObject("Poster detached camera");cameraGO.transform.SetParent(Root.transform,false);
                Camera=cameraGO.AddComponent<Camera>();Camera.enabled=false;Camera.tag="Untagged";
                Camera.transform.SetPositionAndRotation(shot.cameraPosition,Quaternion.Euler(shot.cameraRotation));
                Camera.nearClipPlane=.035f;Camera.farClipPlane=550;Camera.allowHDR=true;Camera.allowMSAA=true;
                Camera.useOcclusionCulling=false;Camera.clearFlags=CameraClearFlags.Skybox;
                Camera.usePhysicalProperties=true;Camera.focalLength=shot.focalLength;
                float sensorHeight=2*shot.focalLength*Mathf.Tan(shot.fieldOfView*Mathf.Deg2Rad*.5f);
                Camera.sensorSize=new Vector2(sensorHeight*shot.resolution.x/shot.resolution.y,sensorHeight);
                Camera.gateFit=Camera.GateFitMode.Vertical;
                var data=Camera.GetUniversalAdditionalCameraData();data.renderPostProcessing=true;data.antialiasing=AntialiasingMode.None;data.renderShadows=true;data.requiresDepthOption=CameraOverrideOption.On;data.requiresColorOption=CameraOverrideOption.On;data.allowXRRendering=false;data.volumeTrigger=Camera.transform;data.volumeLayerMask=~0;
                Profile=Own(Object.Instantiate(AssetDatabase.LoadAssetAtPath<VolumeProfile>(PosterAssets.ProfilePath)));
                // Instantiate each component too: Instantiate(profile) alone shares subassets.
                Profile.components=Profile.components.Select(c=>Own(Object.Instantiate(c))).ToList();
                Profile.TryGet<ColorAdjustments>(out var grade);grade.postExposure.Override(shot.postExposureOverride);
                Profile.TryGet<DepthOfField>(out var dof);dof.mode.Override(shot.dofEnabled?DepthOfFieldMode.Bokeh:DepthOfFieldMode.Off);dof.focusDistance.Override(shot.focusDistance);dof.aperture.Override(shot.aperture);dof.focalLength.Override(shot.focalLength);
                var vol=Root.AddComponent<Volume>();vol.isGlobal=true;vol.priority=100;vol.weight=1;vol.sharedProfile=Profile;
                foreach(var c in Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None))SetActive(c.gameObject,false);
                foreach(var go in new[]{"Transient objective tracker","Personal duty briefing","Local full keeper body"}){var o=GameObject.Find(go);if(o)SetActive(o,false);}
                var companion=GameAccess.Find("CrewCompanion");if(companion&&GameAccess.Get(companion,"actor") is GameObject actor)SetActive(actor,false);
                foreach(var body in Object.FindObjectsByType<LighthouseKeepers.Net.LocalKeeperBody>(FindObjectsSortMode.None))if(body.Body)SetActive(body.Body.gameObject,false);
                foreach(var hand in Object.FindObjectsByType<LighthouseKeepers.Gameplay.Interaction.HandRig>(FindObjectsSortMode.None))SetActive(hand.gameObject,false);
            }
            catch{Dispose();throw;}
        }
        public T Own<T>(T o)where T:Object{owned.Add(o);return o;}
        public void Restore(Action action)=>undo.Add(action);
        public void SetActive(GameObject go,bool value){bool original=go.activeSelf;undo.Add(()=>{if(go)go.SetActive(original);});go.SetActive(value);}
        public void Move(Transform t,Vector3 p,Quaternion q){var oldP=t.position;var oldQ=t.rotation;undo.Add(()=>{if(t)t.SetPositionAndRotation(oldP,oldQ);});t.SetPositionAndRotation(p,q);}
        public void Hide(Renderer r){bool value=r.enabled;undo.Add(()=>{if(r)r.enabled=value;});r.enabled=false;}
        public Material Lit(string name,Color color,float metal=0,float smooth=.4f,Color? emission=null)
        {
            var m=Own(new Material(Shader.Find("Universal Render Pipeline/Lit")){name="Poster "+name});
            m.color=color;m.SetFloat("_Metallic",metal);m.SetFloat("_Smoothness",smooth);
            if(emission.HasValue){m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",emission.Value);}return m;
        }
        public Light Light(string name,Vector3 position,Vector3 target,Color color,float intensity,float range=10,float angle=90,LightType type=LightType.Spot)
        {
            var go=new GameObject(name);go.transform.SetParent(Root.transform,false);go.transform.position=position;
            go.transform.rotation=Quaternion.LookRotation((target-position).normalized);
            var light=go.AddComponent<Light>();light.type=type;light.lightmapBakeType=LightmapBakeType.Realtime;light.color=color;light.intensity=intensity;light.range=range;
            light.spotAngle=angle;light.innerSpotAngle=angle*.65f;light.shadows=LightShadows.Soft;light.shadowResolution=LightShadowResolution.VeryHigh;light.shadowBias=.025f;light.shadowNormalBias=.12f;return light;
        }
        public GameObject Primitive(string name,PrimitiveType type,Vector3 position,Vector3 scale,Material material)
        {
            var go=GameObject.CreatePrimitive(type);go.name=name;go.transform.SetParent(Root.transform,false);go.transform.position=position;go.transform.localScale=scale;Object.DestroyImmediate(go.GetComponent<Collider>());go.GetComponent<Renderer>().sharedMaterial=material;return go;
        }
        public void WetMaterials()
        {
            var baseColors=new Dictionary<Material,Color>();
            var emergency=GameAccess.Find("EmergencyLighting");
            if(emergency&&GameAccess.Get(emergency,"materials") is System.Collections.IList mats&&GameAccess.Get(emergency,"baseColours") is System.Collections.IList colors)
                for(int n=0;n<Math.Min(mats.Count,colors.Count);n++)if(mats[n] is Material m)baseColors[m]=(Color)colors[n];
            foreach(var r in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
            {
                if(r.transform.IsChildOf(Root.transform)||r is ParticleSystemRenderer)continue;
                var original=r.sharedMaterials;var block=new MaterialPropertyBlock();r.GetPropertyBlock(block);
                var originalCast=r.shadowCastingMode;bool receive=r.receiveShadows;var probes=r.lightProbeUsage;int lightmap=r.lightmapIndex;
                undo.Add(()=>{if(r){r.sharedMaterials=original;r.SetPropertyBlock(block);r.shadowCastingMode=originalCast;r.receiveShadows=receive;r.lightProbeUsage=probes;r.lightmapIndex=lightmap;}});
                string label=(r.name+" "+r.transform.parent?.name).ToLowerInvariant();
                bool wet=new[]{"floor","stair","rock","wall","pipe","generator","metal","railing","coat"}.Any(label.Contains);
                var copies=new Material[original.Length];
                for(int i=0;i<copies.Length;i++)
                {
                    var m=original[i];if(!m)continue;
                    if(!materials.TryGetValue(m,out var clone))
                    {
                        clone=Own(new Material(m));clone.name=m.name+" [capture clone]";materials.Add(m,clone);
                        if(clone.HasProperty("_Smoothness"))clone.SetFloat("_Smoothness",Mathf.Clamp01(clone.GetFloat("_Smoothness")+.25f));
                        if(clone.HasProperty("_BaseColor")&&wet)clone.SetColor("_BaseColor",(baseColors.TryGetValue(m,out var baseColor)?baseColor:clone.GetColor("_BaseColor"))*.86f);
                        if(clone.HasProperty("_EmissionColor")&&!label.Contains("lamp")&&!label.Contains("lens")&&!label.Contains("filament")&&!label.Contains("bulb")&&!label.Contains("radio"))clone.SetColor("_EmissionColor",Color.black);
                        if(clone.HasProperty("_BaseColor"))
                        {
                            var c=clone.GetColor("_BaseColor");
                            if(c.r>.65f&&c.g<.12f&&c.b<.12f){clone.SetColor("_BaseColor",new Color(224/255f,67/255f,47/255f)*.6f);if(clone.HasProperty("_EmissionColor"))clone.SetColor("_EmissionColor",Color.black);}
                            if(c.g>.6f&&c.r<.2f&&c.b<.25f){clone.SetColor("_BaseColor",new Color(39/255f,192/255f,106/255f)*.6f);if(clone.HasProperty("_EmissionColor"))clone.SetColor("_EmissionColor",Color.black);}
                        }
                    }
                    copies[i]=clone;
                }
                r.sharedMaterials=copies;r.lightProbeUsage=LightProbeUsage.Off;r.lightmapIndex=-1;
                var workingBlock=new MaterialPropertyBlock();r.GetPropertyBlock(workingBlock);
                var tint=workingBlock.GetColor("_BaseColor");
                if(tint.r>.65f&&tint.g<.15f&&tint.b<.15f){workingBlock.SetColor("_BaseColor",new Color(.38f,.075f,.045f));workingBlock.SetColor("_EmissionColor",Color.black);r.SetPropertyBlock(workingBlock);}
                else if(tint.g>.65f&&tint.r<.2f&&tint.b<.3f){workingBlock.SetColor("_BaseColor",new Color(.06f,.3f,.16f));workingBlock.SetColor("_EmissionColor",Color.black);r.SetPropertyBlock(workingBlock);}
                if(r is MeshRenderer||r is SkinnedMeshRenderer){r.shadowCastingMode=ShadowCastingMode.On;r.receiveShadows=true;}
                if(label.Contains("glass_lantern"))
                {
                    var glass=Own(new Material(Resources.Load<Shader>("BeaconGlass")));
                    glass.SetColor("_BaseColor",new Color(.18f,.25f,.28f,1));glass.SetFloat("_Window",.25f);
                    r.sharedMaterial=glass;r.SetPropertyBlock(null);r.shadowCastingMode=ShadowCastingMode.Off;
                }
                if(Shot.hideHighlights&&(label.Contains("highlight")||label.Contains("instruction")||label.Contains("starter timing")||label.Contains("marked success band")||label.Contains("timing needle")||label.Contains("timing band bracket")||label.Contains("squeeze tally")||label.Contains("alignment needle")||label.Contains("target alignment")||label.Contains("hand-selected")))Hide(r);
                // Status lamps only: preserve the real control positions and remove flat backing.
                if((r.name.ToLowerInvariant().EndsWith("lamp")||r.name=="Pressure indicator"||r.name=="Starter recovery lens")&&r.bounds.size.magnitude<.3f)
                {
                    Hide(r);var lens=Primitive("Enamel status lens",PrimitiveType.Sphere,r.bounds.center,new Vector3(.027f,.027f,.014f),Lit("amber lens",new Color(.95f,.38f,.065f),.1f,.9f,new Color(1.1f,.32f,.045f)));
                    lens.transform.rotation=r.transform.rotation;
                    Light("Indicator spill",r.bounds.center-r.transform.forward*.03f,r.bounds.center-r.transform.forward,new Color(1,.48f,.16f),.12f,.2f,120,LightType.Point).shadows=LightShadows.None;
                }
            }
        }
        public void Render(string path,int? widthOverride=null,int? heightOverride=null)
        {
            int w=widthOverride??Shot.resolution.x,h=heightOverride??Shot.resolution.y;
            int ss=Shot.supersample;
            if(w*ss>SystemInfo.maxTextureSize||h*ss>SystemInfo.maxTextureSize)ss=1;
            // 16 GB shared GPU memory: keep peak targets bounded. Report the GPU's actual MSAA.
            if((long)w*h*ss*ss>23000000)ss=1;
            var previous=RenderTexture.active;var previousTarget=Camera.targetTexture;
            RenderTexture target=null,small=null;Texture2D image=null;
            try
            {
                target=new RenderTexture(w*ss,h*ss,24,RenderTextureFormat.ARGBHalf){name="Poster HDR target",antiAliasing=EffectiveMSAA,useMipMap=false};target.Create();Camera.targetTexture=target;
                Camera.Render();Camera.Render(); // warm temporal/volume resources, then capture a frozen frame
                small=new RenderTexture(w,h,0,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB){name="Poster box downsample",filterMode=FilterMode.Bilinear};small.Create();
                var downsample=Own(new Material(Shader.Find("Hidden/PosterCapture/BoxDownsample")));downsample.SetInt("_Samples",ss);
                Graphics.Blit(target,small,downsample);RenderTexture.active=small;
                image=new Texture2D(w,h,TextureFormat.RGB24,false,false);image.ReadPixels(new Rect(0,0,w,h),0,0);image.Apply();
                Directory.CreateDirectory(Path.GetDirectoryName(path));File.WriteAllBytes(path,image.EncodeToPNG());
                Debug.Log($"POSTER_CAPTURE {Shot.shotName} {w}x{h} supersample={ss} HDR MSAA{EffectiveMSAA} (requested 8) -> RGB8 PNG {path}");
            }
            finally
            {
                Camera.targetTexture=previousTarget;RenderTexture.active=previous;
                if(target){target.Release();Object.DestroyImmediate(target);}if(small){small.Release();Object.DestroyImmediate(small);}if(image)Object.DestroyImmediate(image);
            }
        }
        public void WriteRecord(string path)
        {
            var copy=Object.Instantiate(Shot);
            try{copy.avatarPoses=StagedPoses.ToArray();File.WriteAllText(path,JsonUtility.ToJson(copy,true));}
            finally{Object.DestroyImmediate(copy);}
        }
        public void Dispose()
        {
            if(disposed)return;disposed=true;
            for(int i=undo.Count-1;i>=0;i--)try{undo[i]();}catch(Exception e){Debug.LogException(e);}
            for(int i=owned.Count-1;i>=0;i--)if(owned[i])Object.DestroyImmediate(owned[i]);
            active=null;
        }
    }
    [InitializeOnLoad] internal static class SessionSafety
    {
        static SessionSafety()
        {
            AssemblyReloadEvents.beforeAssemblyReload+=PosterCaptureSession.RestoreActive;
            EditorApplication.quitting+=PosterCaptureSession.RestoreActive;
            EditorApplication.playModeStateChanged+=s=>{if(s==PlayModeStateChange.ExitingPlayMode)PosterCaptureSession.RestoreActive();};
        }
    }
}
