using System.Collections;using System.Reflection;using NUnit.Framework;using UnityEngine;using UnityEngine.SceneManagement;using UnityEngine.TestTools;using Unity.XR.CoreUtils;using LighthouseKeepers.Core;using LighthouseKeepers.Lobby;
namespace LighthouseKeepers.Net.Tests {
 public sealed class WartimePlayTests {
  const BindingFlags F=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance;
  static Component Find(string type){foreach(var b in Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))if(b.GetType().Name==type)return b;return null;}
  static T Get<T>(object o,string n)=>(T)o.GetType().GetProperty(n,F).GetValue(o);
  [UnityTest]public IEnumerator ColdOpenUsesActualGalleryAndCutsPowerWithoutCameraMotion(){
#if UNITY_EDITOR
   UnityEditor.EditorUtility.audioMasterMute=true;
#endif
   int old=PlayerPrefs.GetInt(WartimeTuning.Preference,1);PlayerPrefs.SetInt(WartimeTuning.Preference,1);var mode=WatchModeSelection.Selected;WatchModeSelection.Selected=KeeperGameMode.Survival;
   LighthouseKeepers.StormWatch.WatchDayLaunch.RequestedDay=1;
   yield return SceneManager.LoadSceneAsync("LK_Lab_Environment");yield return new WaitForSeconds(1);
   var rig=Object.FindAnyObjectByType<XROrigin>();Assert.Greater(rig.transform.position.y,9.7f);
   Assert.False(Get<bool>(Find("InWorldBriefing"),"IsOpen"));var watch=Find("WatchDemoController");var war=Find("WartimeDirector");Assert.NotNull(war);var before=rig.Camera.transform.rotation;
   yield return new WaitForSeconds(11);Assert.True(Get<WartimeFrame>(war,"Frame").struck);Assert.AreEqual("Off",Get<object>(Get<object>(watch,"State"),"Power").ToString());
   Assert.Less(Quaternion.Angle(before,rig.Camera.transform.rotation),.1f);Assert.Greater(rig.transform.position.y,9.7f);
   Assert.True(UnityEngine.JsonUtility.FromJson<WartimeFrame>(UnityEngine.JsonUtility.ToJson(Get<WartimeFrame>(war,"Frame"))).Valid());
   Capture();PlayerPrefs.SetInt(WartimeTuning.Preference,old);WatchModeSelection.Selected=mode;
  }

  [UnityTest]public IEnumerator MineLessonCanBeCompletedInTheActualGallery(){
#if UNITY_EDITOR
   UnityEditor.EditorUtility.audioMasterMute=true;
#endif
   PlayerPrefs.SetInt(WartimeTuning.Preference,1);WatchModeSelection.Selected=KeeperGameMode.Survival;LighthouseKeepers.StormWatch.WatchDayLaunch.RequestedDay=1;
   yield return SceneManager.LoadSceneAsync("LK_Lab_Environment");yield return new WaitForSeconds(2);
   var war=Find("WartimeDirector");var frame=Get<WartimeFrame>(war,"Frame");frame.clock=22;war.GetType().GetMethod("Apply").Invoke(war,new object[]{frame});yield return new WaitForSeconds(.3f);
   Assert.True(Get<bool>(war,"Tutorial"));Assert.IsNotNull(Find("CrewCompanion"));Assert.True(Get<bool>(Find("CrewCompanion"),"Active"));
   var defense=Find("WartimeDefense");Assert.NotNull(defense);var pivot=Get<Transform>(defense,"Gun").position;foreach(var r in defense.GetComponentsInChildren<MeshRenderer>())if(r.name.Contains("DeckGun")){Assert.Greater(r.bounds.size.magnitude,.5f,r.name);Assert.Less(r.bounds.size.magnitude,4,r.name);}
   var mine=(Vector3)war.GetType().GetMethod("MinePosition").Invoke(war,new object[]{0});var d=(mine-pivot).normalized;var side=Vector3.Cross(Vector3.up,d).normalized;var mid=pivot-d*.42f;
   Assert.True((bool)war.GetType().GetMethod("Control").Invoke(war,new object[]{1,0,mid-side*.21f,mid+side*.21f,true,true,true,true}));
   yield return new WaitForSeconds(.25f);Assert.True(Get<WartimeFrame>(war,"Frame").lessonCleared);Assert.Greater(Get<WartimeFrame>(war,"Frame").shotSerial,0);
   Assert.True(Get<string>(war,"Instruction").Contains("CHANNEL CLEAR"));
   var cam=Camera.main;cam.transform.rotation=Quaternion.LookRotation((pivot+Vector3.up*.1f)-cam.transform.position);Capture("defense-gallery");
  }

  [UnityTest]public IEnumerator TankerSpectacleRendersWithoutChangingTheConvoyOutcome(){
#if UNITY_EDITOR
   UnityEditor.EditorUtility.audioMasterMute=true;
#endif
   PlayerPrefs.SetInt(WartimeTuning.Preference,1);WatchModeSelection.Selected=KeeperGameMode.Survival;LighthouseKeepers.StormWatch.WatchDayLaunch.RequestedDay=1;
   yield return SceneManager.LoadSceneAsync("LK_Lab_Environment");yield return new WaitForSeconds(1);
   var war=Find("WartimeDirector");var frame=Get<WartimeFrame>(war,"Frame");frame.clock=40;frame.lessonCleared=true;frame.attackStarted=true;frame.attackAt=33;
   war.GetType().GetMethod("Apply").Invoke(war,new object[]{frame});yield return new WaitForSeconds(.8f);
   var view=Find("WartimeSpectacle");Assert.NotNull(view);var flames=GameObject.Find("Burning oil flames").GetComponent<ParticleSystem>();Assert.True(flames.isPlaying);Assert.Greater(flames.particleCount,0);
   Assert.False(Get<bool>(Get<object>(Get<object>(Find("WatchDemoController"),"State"),"Ships"),"Lost"));Assert.Zero(Get<WartimeFrame>(war,"Frame").impacts);
   Capture("tanker-spectacle");
  }

  [UnityTest]public IEnumerator SharedFlareReturnsToCradleAndIlluminatesTheSea(){
#if UNITY_EDITOR
   UnityEditor.EditorUtility.audioMasterMute=true;
#endif
   PlayerPrefs.SetInt(WartimeTuning.Preference,1);WatchModeSelection.Selected=KeeperGameMode.Survival;LighthouseKeepers.StormWatch.WatchDayLaunch.RequestedDay=1;
   yield return SceneManager.LoadSceneAsync("LK_Lab_Environment");yield return new WaitForSeconds(1);
   var war=Find("WartimeDirector");var frame=Get<WartimeFrame>(war,"Frame");frame.clock=25;frame.lessonCleared=true;war.GetType().GetMethod("Apply").Invoke(war,new object[]{frame});yield return null;
   var pistol=Find("WatchFlareGun");Assert.NotNull(pistol);Assert.False((bool)pistol.GetType().GetMethod("HostFire").Invoke(pistol,null),"An unheld pistol cannot spend the signal");
   pistol.transform.position+=Vector3.right;pistol.GetType().GetMethod("OnNetworkReleased").Invoke(pistol,null);yield return new WaitForSeconds(2.4f);Assert.Less(Vector3.Distance(pistol.transform.position,WartimeTuning.Current.flareCradle+Vector3.up*.07f),.05f);
   Assert.True((bool)war.GetType().GetMethod("FireParachute").Invoke(war,new object[]{WartimeTuning.Current.flareCradle+Vector3.up,Vector3.up}));yield return new WaitForSeconds(3);
   Assert.Greater(Shader.GetGlobalVector("_LK_WarFlare").w,.9f);var canopy=GameObject.Find("Cloth canopy and eight suspension lines");Assert.NotNull(canopy);Assert.Greater(canopy.GetComponent<Renderer>().bounds.size.magnitude,4);
   Capture("parachute-flare");
  }
  void Capture(string name="cold-gallery"){var evidence=new GameObject("Evidence camera");var c=evidence.AddComponent<Camera>();c.CopyFrom(Camera.main);c.stereoTargetEye=StereoTargetEyeMask.None;c.transform.SetPositionAndRotation(Camera.main.transform.position,Camera.main.transform.rotation);if(name=="defense-gallery"){c.transform.position=new Vector3(-2.35f,11.8f,1.45f);c.transform.LookAt(new Vector3(-3.4f,11.15f,2.2f));}if(name=="tanker-spectacle"){c.transform.position=new Vector3(-4,11.6f,2);c.transform.LookAt(WartimeTuning.Current.tankerPosition+Vector3.up*4);c.fieldOfView=45;}if(name=="parachute-flare"){c.transform.position=new Vector3(-4,11.6f,2);c.transform.LookAt(Get<Vector3>(Find("WartimeDirector"),"FlarePosition"));c.fieldOfView=50;}var rt=new RenderTexture(1600,1000,24);var t=new Texture2D(1600,1000,TextureFormat.RGB24,false);var prior=RenderTexture.active;c.targetTexture=rt;c.Render();RenderTexture.active=rt;t.ReadPixels(new Rect(0,0,1600,1000),0,0);t.Apply();System.IO.Directory.CreateDirectory("Docs/Verification/Wartime");System.IO.File.WriteAllBytes("Docs/Verification/Wartime/"+name+".png",t.EncodeToPNG());c.targetTexture=null;RenderTexture.active=prior;rt.Release();Object.Destroy(rt);Object.Destroy(t);Object.Destroy(evidence);}
 }
}
