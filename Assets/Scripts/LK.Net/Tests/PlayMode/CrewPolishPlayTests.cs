using System;
using System.Collections;
using System.IO;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Unity.XR.CoreUtils;
using LighthouseKeepers.Core;
using LighthouseKeepers.Lobby;
namespace LighthouseKeepers.Net.Tests
{
 public sealed class CrewPolishPlayTests
 {
  const BindingFlags F=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance;
  Component view,helper;object state;XROrigin rig;KeeperGameMode prior;CrewDuty duty;
  static object Call(object o,string n,params object[] a)=>o.GetType().GetMethod(n,F).Invoke(o,a);
  static T Get<T>(object o,string n)=>(T)o.GetType().GetProperty(n,F).GetValue(o);
  static Component Find(string n){foreach(var m in UnityEngine.Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))if(m.GetType().Name==n)return m;return null;}
  [UnitySetUp] public IEnumerator Setup(){
#if UNITY_EDITOR
   UnityEditor.EditorUtility.audioMasterMute=true;
#endif
   prior=WatchModeSelection.Selected;duty=CrewDuties.Preference;WatchModeSelection.Selected=KeeperGameMode.Survival;CrewDuties.Preference=CrewDuty.Lightkeeper;
   LighthouseKeepers.StormWatch.WatchDayLaunch.RequestedDay=1;yield return SceneManager.LoadSceneAsync("LK_Lab_Environment");yield return null;
   view=Find("WatchDemoController");state=Get<object>(view,"State");helper=Find("CrewCompanion");rig=UnityEngine.Object.FindAnyObjectByType<XROrigin>();
   var briefing=Find("InWorldBriefing");Call(Get<object>(briefing,"Folder"),"Skip");Call(state,"HoldBriefing",false);Call(state,"EngageWatch");
   Find("ArrivalEquipment").GetType().GetField("radioTaken",F).SetValue(Find("ArrivalEquipment"),true);yield return new WaitForSeconds(1.7f);
  }
  [UnityTearDown]public IEnumerator End(){Time.timeScale=1;WatchModeSelection.Selected=prior;CrewDuties.Preference=duty;yield return null;}
  [UnityTest]public IEnumerator AnyHandContactReadsPaperButKeeperNeverGetsPrivateCode()
  {
   ((Behaviour)helper).enabled=false;Call(state,"SetKeeperCount",2);CrewDuties.Preference=CrewDuty.Machinist;
   var paper=Find("CodeSource");var key=Find("TelegramEnterKey");Call(paper,"Refresh");var contact=Get<Transform>(key,"Contact");
   Assert.False((bool)Call(key,"ContactSample",0,contact.position+Vector3.up*.4f,contact.position+Vector3.up*.4f,false,false));
   Assert.True((bool)Call(key,"ContactSample",0,contact.position+Vector3.up*.08f,contact.position,true,false),"An open palm requires no grip, trigger or pointing state.");
   Assert.True(Get<bool>(paper,"Revealed"));yield return new WaitForSeconds(.2f);
   Assert.False((bool)Call(key,"ContactSample",0,contact.position,contact.position,true,false),"Resting a hand must not repeatedly click.");
   CrewDuties.Preference=CrewDuty.Lightkeeper;Call(paper,"Refresh");Call(key,"ContactSample",1,contact.position+Vector3.up*.4f,contact.position+Vector3.up*.4f,false,false);
   Assert.False((bool)Call(key,"ContactSample",1,contact.position,contact.position,true,false));Assert.False(Get<bool>(paper,"Revealed"));
   CrewDuties.Preference=CrewDuty.Machinist;Call(paper,"Refresh");Call(key,"ContactSample",1,contact.position+Vector3.up*.4f,contact.position+Vector3.up*.4f,false,false);
   var center=paper.transform.TransformPoint(new Vector3(0,.064f,0));Assert.True((bool)Call(key,"ContactSample",1,center,center,false,false),"Touching the paper itself works with a fist too.");
  }
  [UnityTest]public IEnumerator HardhatLensAndBeamFollowGeneratorPowerTogether()
  {
   var helmets=UnityEngine.Object.FindObjectsByType<KeeperHelmet>(FindObjectsSortMode.None);Assert.Greater(helmets.Length,0,"Owen must wear the actual hardhat asset.");
   var engine=Get<object>(state,"Engine");Call(engine,"Reset",1f,0f,true);yield return null;
   foreach(var h in helmets)Assert.False(h.Lit);
   Call(engine,"Reset",1f,0f,false);yield return null;
   foreach(var h in helmets){Assert.True(h.Lit);Assert.NotNull(h.Lens);Assert.Less(Vector3.Distance(h.Lens.bounds.center,h.LensPosition),.03f,"Emissive glass must sit on the lamp housing.");}
   Capture("helmet-outage",helmets[0].transform.position+helmets[0].transform.forward*.75f+Vector3.up*.06f,helmets[0].transform.position+Vector3.up*.04f);
   Call(engine,"Reset",1f,0f,true);yield return null;foreach(var h in helmets)Assert.False(h.Lit);
   Capture("helmet-powered",helmets[0].transform.position+helmets[0].transform.forward*.75f+Vector3.up*.06f,helmets[0].transform.position+Vector3.up*.04f);
  }
  [UnityTest]public IEnumerator BunksFitInsideBedroomAndHaveSeparateReachableBerths()
  {
   var bunks=Find("KeeperBunks");Assert.NotNull(bunks);var lower=(Transform)Call(bunks,"Grip",0);var upper=(Transform)Call(bunks,"Grip",1);
   Assert.Greater(Vector3.Distance(lower.position,upper.position),.9f);
   var center=Get<Vector3>(bunks,"SleepCentre");Assert.True((bool)Call(bunks,"CanReach",0,center,lower.position,center));Assert.False((bool)Call(bunks,"CanReach",0,center,upper.position,center));
   foreach(var r in bunks.GetComponentsInChildren<MeshRenderer>()){
    var b=r.bounds;Assert.GreaterOrEqual(b.min.y,6.60f,r.name);Assert.Less(b.max.y,9.80f,r.name);
    foreach(float x in new[]{b.min.x,b.max.x})foreach(float z in new[]{b.min.z,b.max.z})Assert.Less(new Vector2(x,z).magnitude,3.82f,r.name+" must clear the curved wall.");
   }
   Assert.False((bool)Call(view,"TrySleepAt",0),"Unfinished jobs cannot be skipped by sleeping.");
   rig.MoveCameraToWorldLocation(new Vector3(.5f,8.1f,-.3f));yield return null;
   Capture("two-bunk-alcove",new Vector3(1.2f,8.2f,2.15f),bunks.transform.position+Vector3.up*1.35f);
  }
  void FinishWatch()
  {
   var engine=Get<object>(state,"Engine");Call(engine,"Reset",1f,0f,true);Call(state,"CompleteRepair");Call(state,"IgniteBeacon",true);
   var radio=Get<object>(state,"Radio");Call(radio,"ToggleMain");Call(radio,"Tune",Get<float>(radio,"TargetMHz"));Call(state,"Tick",3d);
   for(int i=0;i<Get<int>(radio,"CodeLength");i++)Call(radio,"PressCode",Call(radio,"CodeSymbol",i));Call(radio,"SetMicrophone",true,true);Call(state,"Tick",5d);
   for(int i=0;i<2400&&!Get<bool>(state,"Complete");i++){if(Get<int>(state,"AimingShip")>=0)Call(state,"AlignBeacon",Get<float>(state,"ShipWheelTarget"));Call(state,"Tick",.1d);}
   Assert.True(Get<bool>(view,"CanSleep"));
  }
  [UnityTest]public IEnumerator SoloWaitsForOwenAtOtherBunkThenAdvancesAndResets()
  {
   FinishWatch();var bunks=Find("KeeperBunks");var center=Get<Vector3>(bunks,"SleepCentre");rig.MoveCameraToWorldLocation(center+Vector3.left*.7f);
   Assert.True((bool)Call(view,"TrySleepAt",0));Assert.True(Get<bool>(bunks,"SoloWaiting"));Assert.False(Get<bool>(view,"Sleeping"));
   // Owen walks the real baked routes from Floor 1 to the bedroom; no teleport shortcut.
   float deadline=Time.time+90;int day=Get<int>(state,"Day");
   while(Get<int>(state,"Day")==day&&Time.time<deadline)yield return null;
   Assert.AreEqual(day+1,Get<int>(state,"Day"),"Owen must be able to reach the other berth and finish shared rest.");
   Assert.AreEqual(0,Call(bunks,"Occupant",0));Assert.AreEqual(0,Call(bunks,"Occupant",1));
  }
  [UnityTest]public IEnumerator CoastalPipeConnectsAndRisingSeaLeavesWavesAndShipsIntact()
  {
   FinishWatch();Assert.True((bool)Call(state,"Sleep"));Call(view,"BeginWatch");yield return null;
   var intake=Find("CoastalIntake");Assert.NotNull(intake);var inside=Get<Vector3>(intake,"InteriorConnection");var seaEnd=Get<Vector3>(intake,"SeaConnection");
   Assert.That(inside.y,Is.EqualTo(.9f).Within(.001f));Assert.Greater(seaEnd.x,7);Assert.Less(seaEnd.y,-1.2f);
   var ocean=GameObject.Find("Original storm ocean presentation");float original=ocean.transform.position.y;
   Call(Find("FloodController"),"SetHeight",.48f);Call(state,"Tick",90d);yield return null;
   float deadline=Time.time+28;while(Time.time<deadline){Call(Find("FloodController"),"SetHeight",.48f);yield return null;}
   Assert.Greater(ocean.transform.position.y,original+.2f);Assert.Greater(ocean.transform.position.y,0,"High surge must wash over the low island apron.");Assert.AreEqual(1,Time.timeScale);
   Assert.AreEqual(1,Shader.GetGlobalFloat("_LK_CoastalSurge"));
   Capture("coastal-intake",new Vector3(8.7f,1.65f,5.5f),new Vector3(5.1f,.28f,1.6f));
   Capture("surge-outside",new Vector3(6.3f,1.7f,5.9f),new Vector3(1,.2f,-4));
  }
  static void Capture(string name,Vector3 pos,Vector3 target)
  {
   if(SystemInfo.graphicsDeviceType==UnityEngine.Rendering.GraphicsDeviceType.Null)return;
   string folder=Path.GetFullPath("Docs/Verification/FinalTouches/CrewPolish");Directory.CreateDirectory(folder);
   var go=new GameObject("Crew polish verification camera");var c=go.AddComponent<Camera>();c.CopyFrom(Camera.main);c.enabled=false;c.stereoTargetEye=StereoTargetEyeMask.None;c.fieldOfView=60;c.nearClipPlane=.025f;
   c.transform.SetPositionAndRotation(pos,Quaternion.LookRotation(target-pos));Camera.main.transform.SetPositionAndRotation(pos,c.transform.rotation);Call(Find("KeeperHeadlamps"),"LateUpdate");Call(Find("LanternRoomLighting"),"LateUpdate");
   var rt=new RenderTexture(1600,1000,24);var im=new Texture2D(1600,1000,TextureFormat.RGB24,false);var old=RenderTexture.active;
   try{c.targetTexture=rt;c.Render();RenderTexture.active=rt;im.ReadPixels(new Rect(0,0,1600,1000),0,0);im.Apply();File.WriteAllBytes(Path.Combine(folder,name+".png"),im.EncodeToPNG());}
   finally{RenderTexture.active=old;c.targetTexture=null;rt.Release();UnityEngine.Object.Destroy(rt);UnityEngine.Object.Destroy(im);UnityEngine.Object.Destroy(go);}
  }
 }
}
