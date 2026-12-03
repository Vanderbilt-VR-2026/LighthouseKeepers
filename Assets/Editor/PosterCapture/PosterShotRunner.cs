using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace PosterCapture
{
    [InitializeOnLoad] public static class PosterShotRunner
    {
        const string Pending="PosterCapture.RunPending";
        static IEnumerator routine;static double until;static bool batch,stopAfter;
        static Dictionary<Material,string> assetMaterials;
        [Serializable] sealed class SceneSetupCache {public SceneSetup[] scenes;}
        public static string Status {get;private set;}="Idle";
        public static void Review(string filter="")
        {SessionState.SetBool("PosterCapture.Review",true);SessionState.SetString("PosterCapture.Filter",filter);Start(false);}
        public static void Full(string filter="")
        {SessionState.SetBool("PosterCapture.Review",false);SessionState.SetString("PosterCapture.Filter",filter);Start(false);}
        static PosterShotRunner()
        {
            AssemblyReloadEvents.beforeAssemblyReload+=()=>{if(routine!=null)Complete(false);};
            EditorApplication.playModeStateChanged+=s=>
            {
                EditorUtility.audioMasterMute=true;
                if(s==PlayModeStateChange.EnteredPlayMode&&SessionState.GetBool(Pending,false)){SessionState.SetBool(Pending,false);StartSequence();}
                if(s==PlayModeStateChange.ExitingPlayMode){PosterCaptureSession.RestoreActive();if(routine!=null)Complete(false);}
                if(s==PlayModeStateChange.EnteredEditMode){RestoreMaterials();RestoreScenes();}
            };
        }
        [MenuItem("Lighthouse Keepers/Poster Capture/Run Shot List")]
        public static void RunMenu()=>Full();
        public static void Start(bool batchMode)
        {
            EditorUtility.audioMasterMute=true;
            if(EditorApplication.isPlaying&&!SessionState.GetBool("PosterCapture.OwnedSandbox",false))throw new InvalidOperationException("Exit the current Play session first. Capture uses its own offline sandbox so it cannot affect a live crew.");
            PosterAssets.Defaults();batch=batchMode;stopAfter=!EditorApplication.isPlaying;
            SessionState.SetBool("PosterCapture.Batch",batchMode);SessionState.SetBool("PosterCapture.StopAfter",stopAfter);
            if(EditorApplication.isPlaying){StartSequence();return;}
            for(int i=0;i<UnityEngine.SceneManagement.SceneManager.sceneCount;i++)if(UnityEngine.SceneManagement.SceneManager.GetSceneAt(i).isDirty)throw new InvalidOperationException("Save your scene edits before starting capture; this tool will not save them for you.");
            SessionState.SetString("PosterCapture.PreviousScenes",JsonUtility.ToJson(new SceneSetupCache{scenes=EditorSceneManager.GetSceneManagerSetup()}));
            SessionState.SetBool("PosterCapture.OwnedSandbox",true);
            CacheMaterials();
            EditorSceneManager.OpenScene("Assets/_LighthouseKeepers/Scenes/Development/LK_NetworkLobby.unity");
            SessionState.SetBool(Pending,true);EditorApplication.isPlaying=true;
        }
        static void CacheMaterials()
        {
            assetMaterials=new Dictionary<Material,string>();
            foreach(var id in AssetDatabase.FindAssets("t:Material",new[]{"Assets/Art/Avatars"}))
            {
                var m=AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(id));if(m)assetMaterials[m]=EditorJsonUtility.ToJson(m);
            }
            Directory.CreateDirectory("Library/PosterCapture");
            foreach(var kv in assetMaterials)File.WriteAllText("Library/PosterCapture/"+AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(kv.Key))+".json",kv.Value);
        }
        static void RestoreMaterials()
        {
            if(Directory.Exists("Library/PosterCapture"))foreach(var f in Directory.GetFiles("Library/PosterCapture","*.json"))
            {
                var m=AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(Path.GetFileNameWithoutExtension(f)));
                if(m){EditorJsonUtility.FromJsonOverwrite(File.ReadAllText(f),m);EditorUtility.ClearDirty(m);}File.Delete(f);
            }
        }
        static void RestoreScenes()
        {
            if(SessionState.GetBool("PosterCapture.ChangedOfflineFlag",false))
            {
                GameAccess.Type("LighthouseKeepers.Net.CrewLobbyTransport").GetField("ForceOfflineForTests").SetValue(null,SessionState.GetBool("PosterCapture.PreviousOfflineFlag",false));
                SessionState.SetBool("PosterCapture.ChangedOfflineFlag",false);
            }
            var json=SessionState.GetString("PosterCapture.PreviousScenes","");
            SessionState.EraseString("PosterCapture.PreviousScenes");SessionState.SetBool("PosterCapture.OwnedSandbox",false);
            if(string.IsNullOrEmpty(json))return;
            var saved=JsonUtility.FromJson<SceneSetupCache>(json);
            if(saved?.scenes?.Length>0)EditorSceneManager.RestoreSceneManagerSetup(saved.scenes);
        }
        static void StartSequence()
        {
            batch=SessionState.GetBool("PosterCapture.Batch",false);stopAfter=SessionState.GetBool("PosterCapture.StopAfter",false);
            routine=Sequence();EditorApplication.update-=Tick;EditorApplication.update+=Tick;
        }
        static void Tick()
        {
            if(EditorApplication.timeSinceStartup<until)return;
            try
            {
                if(routine!=null&&routine.MoveNext())
                {until=EditorApplication.timeSinceStartup+(routine.Current is double delay?delay:0);return;}
                Complete(true);
            }
            catch(Exception e){Debug.LogException(e);Status="FAILED: "+e;File.WriteAllText("Docs/Poster/evidence/capture-error.txt",e.ToString());Complete(false);}
        }
        static void Complete(bool success)
        {
            EditorApplication.update-=Tick;PosterCaptureSession.RestoreActive();
            var disposing=routine;routine=null;
            try{(disposing as IDisposable)?.Dispose();}catch(Exception e){success=false;Status="FAILED during restoration: "+e.Message;Debug.LogException(e);}
            if(success)Status="Complete";
            if(stopAfter)EditorApplication.isPlaying=false;
            if(batch)
            {
                int code=success?0:1;
                void ExitWhenStopped(){if(EditorApplication.isPlaying||EditorApplication.isPlayingOrWillChangePlaymode)return;EditorApplication.update-=ExitWhenStopped;RestoreMaterials();RestoreScenes();EditorApplication.Exit(code);}
                EditorApplication.update+=ExitWhenStopped;
            }
        }
        static IEnumerator Sequence()
        {
            Directory.CreateDirectory("Docs/Poster/img");Directory.CreateDirectory("Docs/Poster/evidence");
            var end=EditorApplication.timeSinceStartup+120;
            if(!GameAccess.Find("WatchDemoController"))
            {
                while(!GameObject.Find("Play")){if(EditorApplication.timeSinceStartup>end)throw new Exception("Lobby did not initialize");yield return .2d;}
                var offlineFlag=GameAccess.Type("LighthouseKeepers.Net.CrewLobbyTransport").GetField("ForceOfflineForTests");
                SessionState.SetBool("PosterCapture.PreviousOfflineFlag",(bool)offlineFlag.GetValue(null));SessionState.SetBool("PosterCapture.ChangedOfflineFlag",true);offlineFlag.SetValue(null,true);
                foreach(var button in new[]{"Play","HostPlay","StartCrew"})
                {var go=GameObject.Find(button);if(!go)throw new Exception("Missing lobby button "+button);go.GetComponent<Button>().onClick.Invoke();yield return .4d;}
            }
            while(!GameAccess.Find("WatchDemoController")||GameAccess.State==null){if(EditorApplication.timeSinceStartup>end)throw new Exception("Survival did not load");yield return .2d;}
            yield return 2d;
            string filter=Argument("-posterFilter")??SessionState.GetString("PosterCapture.Filter","");
            var shots=AssetDatabase.FindAssets("t:PosterShot",new[]{PosterAssets.ShotsPath}).Select(AssetDatabase.GUIDToAssetPath).OrderBy(p=>p).Select(AssetDatabase.LoadAssetAtPath<PosterShot>).Where(s=>s.shotName.Contains(filter)).ToArray();
            if(shots.Length==0)throw new Exception("No matching shots");
            foreach(var shot in shots)
            {
                using(var originalState=new GameAccess.StateScope())
                {
                Status="Staging "+shot.shotName;GameAccess.Prepare(shot);yield return .65d;yield return null;
                using(var session=new PosterCaptureSession(shot))
                {
                    PosterStaging.Apply(session);yield return null;
                    Status="Rendering "+shot.shotName;
                    bool preview=Environment.GetCommandLineArgs().Contains("-posterPreview")||SessionState.GetBool("PosterCapture.Review",false);
                    var path="Docs/Poster/img/"+shot.shotName+(preview?"-review":"")+".png";
                    int w=preview?1280:shot.resolution.x,h=preview?Mathf.RoundToInt(1280f*shot.resolution.y/shot.resolution.x):shot.resolution.y;
                    session.Render(path,w,h);
                    session.WriteRecord("Docs/Poster/evidence/"+shot.shotName+".json");
                }
                }
                yield return .2d;
            }
            WriteShotList();
        }
        public static string RenderOne(string id,bool review=true)
        {
            EditorUtility.audioMasterMute=true;
            var shot=AssetDatabase.LoadAssetAtPath<PosterShot>(PosterAssets.ShotsPath+"/"+id+".asset");
            if(!shot)throw new Exception("Unknown shot "+id);
            using(var s=new PosterCaptureSession(shot))
            {
                PosterStaging.Apply(s);
                string path="Docs/Poster/img/"+id+(review?"-review":"")+".png";
                s.Render(path,review?1280:shot.resolution.x,review?Mathf.RoundToInt(1280f*shot.resolution.y/shot.resolution.x):shot.resolution.y);
                return Path.GetFullPath(path);
            }
        }
        public static void PrepareOne(string id)
        {GameAccess.Prepare(AssetDatabase.LoadAssetAtPath<PosterShot>(PosterAssets.ShotsPath+"/"+id+".asset"));}
        [MenuItem("Lighthouse Keepers/Poster Capture/Adopt Recorded Avatar Poses")]
        public static void AdoptRecordedPoses()
        {
            if(EditorApplication.isPlaying)throw new InvalidOperationException("Adopt poses after leaving Play Mode.");
            foreach(var id in AssetDatabase.FindAssets("t:PosterShot",new[]{PosterAssets.ShotsPath}).Select(AssetDatabase.GUIDToAssetPath))
            {
                var shot=AssetDatabase.LoadAssetAtPath<PosterShot>(id);string file="Docs/Poster/evidence/"+shot.shotName+".json";
                if(!File.Exists(file))continue;
                var copy=ScriptableObject.CreateInstance<PosterShot>();JsonUtility.FromJsonOverwrite(File.ReadAllText(file),copy);shot.avatarPoses=copy.avatarPoses;UnityEngine.Object.DestroyImmediate(copy);EditorUtility.SetDirty(shot);
            }
            AssetDatabase.SaveAssets();WriteShotList();
        }
        public static void WriteShotList()
        {
            var lines=new List<string>{"# Poster capture shot list","","Source checkpoint: 9db0a8b6 (Sprint 5, Survival). All renders are staged desktop Editor images, not Quest screenshots. The original runtime scene is not saved. Capture shaders, lighting and quality are Editor-only.","","Lens and light positions use Unity world metres. Eight-bit PNG after HDR/ACES; actual render sizes and supersampling are in the capture log. Interior shots target 2560×1440; verticality 1440×2560; hero 5120×2160. Higher-resolution print masters are captured after composition selection.","","| Shot | Kind | Camera position | Camera Euler | Target PNG | Focal / focus / f-number | EV | SS |","|---|---|---|---|---|---|---|---|"};
            var shots=AssetDatabase.FindAssets("t:PosterShot",new[]{PosterAssets.ShotsPath}).Select(AssetDatabase.GUIDToAssetPath).OrderBy(p=>p).Select(AssetDatabase.LoadAssetAtPath<PosterShot>).ToArray();
            foreach(var s in shots)
                lines.Add($"| {s.shotName} | {s.kind} | {s.cameraPosition:F4} | {s.cameraRotation:F4} | {s.resolution.x}×{s.resolution.y} | {s.focalLength} mm / {s.focusDistance:F2} m / f{s.aperture} | {s.postExposureOverride} | {s.supersample} |");
            foreach(var s in shots)
            {lines.Add("\n## "+s.shotName+"\n");lines.Add("```json\n"+JsonUtility.ToJson(s,true)+"\n```\n");}
            File.WriteAllLines("Docs/Poster/shot-list.md",lines);
        }
        static string Argument(string key){var a=Environment.GetCommandLineArgs();int i=Array.IndexOf(a,key);return i>=0&&i+1<a.Length?a[i+1]:null;}
    }
    public static class Batch
    {
        // No -quit: exit after the asynchronous Play-mode shot list has restored the session.
        public static void RunAll(){SessionState.SetBool("PosterCapture.Review",false);SessionState.SetString("PosterCapture.Filter","");PosterShotRunner.Start(true);}
        public static void CreateAssets(){PosterAssets.Defaults();EditorApplication.Exit(0);}
    }
}
