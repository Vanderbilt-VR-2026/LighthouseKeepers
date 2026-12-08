using System;
using System.Collections;
using System.IO;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.SceneManagement;
using Unity.XR.CoreUtils;
using UnityEngine.XR;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Readers;
using LighthouseKeepers.Core;
using LighthouseKeepers.Lobby;
using LighthouseKeepers.Gameplay.Interaction;

namespace LighthouseKeepers.Net.Tests
{
 public sealed class FinalTouchesPlayTests
 {
  const BindingFlags Flags=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
  Component view,pump,helper;object state;XROrigin rig;KeeperGameMode priorMode;
  static object Call(object o,string method,params object[] args)=>o.GetType().GetMethod(method,Flags).Invoke(o,args);
  static T Get<T>(object o,string name)=>(T)o.GetType().GetProperty(name,Flags).GetValue(o);
  static Component Find(string type){foreach(var m in UnityEngine.Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))if(m.GetType().Name==type)return m;return null;}
  [UnitySetUp] public IEnumerator Start()
  {
#if UNITY_EDITOR
   UnityEditor.EditorUtility.audioMasterMute=true;
#endif
   priorMode=WatchModeSelection.Selected;WatchModeSelection.Selected=KeeperGameMode.Survival;
   LighthouseKeepers.StormWatch.WatchDayLaunch.RequestedDay=2;
   yield return SceneManager.LoadSceneAsync("LK_Lab_Environment");yield return null;
   view=Find("WatchDemoController");state=Get<object>(view,"State");pump=Find("ManualBilgePump");helper=Find("CrewCompanion");rig=UnityEngine.Object.FindAnyObjectByType<XROrigin>();
   var briefing=Find("InWorldBriefing");if(briefing)Call(Get<object>(briefing,"Folder"),"Skip");
   Call(state,"HoldBriefing",false);Call(state,"EngageWatch");
   var kit=Find("ArrivalEquipment");kit.GetType().GetField("radioTaken",Flags).SetValue(kit,true);
   yield return new WaitForSeconds(1.6f);Assert.NotNull(pump);Assert.NotNull(rig);
  }
  [UnityTearDown] public IEnumerator End(){Time.timeScale=1;WatchModeSelection.Selected=priorMode;LighthouseKeepers.StormWatch.WatchDayLaunch.RequestedDay=1;yield return null;}
  void StopHelper(){if(helper)((Behaviour)helper).enabled=false;Call(state,"SetScriptedPartner",false);}
  Vector3 StrokePoint(float phase)=>pump.transform.TransformPoint(new Vector3(0,.065f,.14f)+Quaternion.Euler(Mathf.Lerp(-35,35,phase),0,0)*new Vector3(0,.27f,.24f));
  [UnityTest] public IEnumerator RealStrokesDrainWithoutPowerAndReleaseCannotDrain()
  {
   StopHelper();var flood=Find("FloodController");Call(Get<object>(state,"Engine"),"Reset",1f,0f,false);
   Call(flood,"SetHeight",.43f);yield return null;
   var s=Get<ManualBilgePumpState>(state,"ManualPump");Assert.True(s.RecoveryNeeded);
   Assert.False((bool)Call(view,"ManualPumpCommand",1,pump.transform.position+Vector3.right*3,true),"Hands cannot pump remotely.");
   float before=Get<float>(flood,"Height");int initial=s.Cycles;
   for(int i=0;i<=60;i++){
    float phase=Mathf.PingPong(i/30f,1);Assert.True((bool)Call(view,"ManualPumpCommand",1,StrokePoint(phase),true));
    if(i==15)Assert.False((bool)Call(view,"ManualPumpCommand",2,StrokePoint(phase),true),"A second keeper must not double-pump the same handle.");
    yield return new WaitForSeconds(.02f);
   }
   Assert.AreEqual(initial+1,s.Cycles);Assert.Less(Get<float>(flood,"Height"),before-.015f,"Drainage must beat ongoing leakage.");
   Call(view,"ManualPumpCommand",1,StrokePoint(0),false);Assert.AreEqual(0,s.Holder);
   yield return new WaitForSeconds(.8f);Assert.AreEqual(initial+1,s.Cycles,"A released handle must not keep draining.");
   var snapshot=Call(state,"Capture",Get<float>(flood,"Height")); // authoritative pump data is included in the normal watch snapshot
   Assert.NotNull(snapshot);
  }
  [UnityTest] public IEnumerator HighWaterWindowAllowsRecoveryButStillLosesIfIgnored()
  {
   StopHelper();Call(state,"Tick",120d);var flood=Find("FloodController");var t=Get<S4Tuning>(state,"Tuning");
   Call(flood,"SetHeight",t.failWaterHeightM+.01f);
   Call(state,"ObserveWater",(double)t.failWaterSustainSeconds-.1d,t.failWaterHeightM+.01f);Assert.False(Get<bool>(state,"Failed"));
   Call(state,"ObserveWater",0d,t.failWaterHeightM-.01f);Assert.Zero(Get<double>(state,"HighWaterElapsed"));
   Call(state,"ObserveWater",(double)t.failWaterSustainSeconds-.1d,t.failWaterHeightM+.01f);Assert.False(Get<bool>(state,"Failed"));
   Call(state,"ObserveWater",.11d,t.failWaterHeightM+.01f);Assert.True(Get<bool>(state,"HighWaterFailed"));
   Assert.AreEqual(-1,(int)Call(view,"ManualPumpSample",1,0f,true),"A pump cannot undo an already completed loss.");
   Assert.True((bool)Call(view,"RetryDay"));yield return null;
   Assert.False(Get<bool>(state,"Failed"));Assert.Less(Get<float>(flood,"Height"),.03f);
  }
  [UnityTest] public IEnumerator OwenReachesTheRealPumpRecoversThenReturnsToWork()
  {
   var flood=Find("FloodController");Call(flood,"SetHeight",.35f);
   rig.MoveCameraToWorldLocation(Get<Vector3>(pump,"StandingPosition")+Vector3.up*1.65f-pump.transform.right*.8f);
   float end=Time.realtimeSinceStartup+70;var s=Get<ManualBilgePumpState>(state,"ManualPump");
   while(Time.realtimeSinceStartup<end&&s.Cycles<2){yield return null;}
   Assert.GreaterOrEqual(s.Cycles,2,"Owen must route to the physical handle and perform full strokes. Position: "+Get<Vector3>(helper,"Position"));
   Assert.Less(Vector3.Distance(Get<Vector3>(helper,"Position"),Get<Vector3>(pump,"StandingPosition")),1.2f);
   Capture("pump-owen",pump.transform.TransformPoint(new Vector3(-1.1f,.50f,1.7f)),pump.transform.position+Vector3.up*.12f);
   Call(flood,"SetHeight",.08f);yield return null;yield return null;
   Assert.False(s.RecoveryNeeded);Assert.AreEqual(0,s.Holder,"Owen releases the pump after recovery.");
   Assert.AreNotEqual("ManualPump",Get<object>(helper,"WorkingStep").ToString(),"Owen must return to normal shared station work.");
  }
  [UnityTest] public IEnumerator FloorDirectionsUseWalkableStairsAndPumpModelHasMetreScale()
  {
   StopHelper();var route=Find("ObjectiveRouteMarkers");Assert.NotNull(route);((Behaviour)route).enabled=false;
   var presentation=Find("DirectorPresentation");var step=Type.GetType("LighthouseKeepers.WatchDemo.KeeperStep, Assembly-CSharp",true);
   foreach(string name in new[]{"ManualPump","RadioPower","Sleep"}){
    rig.MoveCameraToWorldLocation(new Vector3(0,1.6f,-7));Physics.SyncTransforms();yield return null;
    var target=(Vector3)Call(presentation,"HintPosition",Enum.Parse(step,name));Call(route,"DrawTo",target);
    Assert.True(Get<bool>(route,"HasCompleteRoute"),"No complete floor/stair route for "+name+" at "+target);
    Assert.Greater(Get<int>(route,"VisibleCount"),1,"Long routes need repeated arrows.");
   }
   Assert.Less(Vector3.Distance(Get<Transform>(pump,"Handle").position,pump.transform.position),.6f,"Handle must remain within reach after FBX import.");
   var renderers=pump.GetComponentsInChildren<MeshRenderer>();Renderer body=null;
   foreach(var r in renderers)if(r.name=="PumpBody")body=r;
   Assert.NotNull(body);Assert.That(body.bounds.size.magnitude,Is.InRange(.3f,1f),"Imported pump must use metres, not centimetres.");
   Call(Get<object>(state,"Engine"),"Reset",1f,0f,true);yield return new WaitForSeconds(.2f);
   Capture("pump-detail",pump.transform.TransformPoint(new Vector3(-.7f,.40f,1.30f)),pump.transform.position+Vector3.up*.10f);
   rig.MoveCameraToWorldLocation(new Vector3(0,1.6f,-7));Call(route,"DrawTo",pump.transform.position);
   Capture("route-house",new Vector3(0,1.65f,-7),new Vector3(0,1,-1));
  }
  [UnityTest] public IEnumerator BothWalkieGripsPreserveWristPoseAndReturnToBelt()
  {
   StopHelper();Call(Get<object>(state,"Engine"),"Reset",1f,0f,true);yield return new WaitForSeconds(.2f);var radios=Find("HandheldCrewRadio");var grab=Get<XRGrabInteractable>(radios,"Grab");var manager=UnityEngine.Object.FindAnyObjectByType<XRInteractionManager>();
   // No tracked devices in Editor batch mode: instantiate the same shipping
   // hand prefabs and use a controlled direct interactor for each grip input.
   var hands=new HandRig[2];for(int i=0;i<2;i++){
    hands[i]=UnityEngine.Object.Instantiate(Resources.Load<GameObject>(i==0?"Hands/PF_Hand_L":"Hands/PF_Hand_R"),rig.transform,false).GetComponent<HandRig>();
    hands[i].transform.SetPositionAndRotation(new Vector3(-2.5f+i*.3f,1.2f,-8),Quaternion.identity);
   }
   yield return null;
   foreach(var hand in hands){
    Assert.NotNull(hand.Direct);
    var input=new GameObject("Controlled test grip").AddComponent<XRDirectInteractor>();input.transform.SetParent(hand.transform,false);input.transform.localPosition=HandRig.ToolGripPoint;
    input.selectInput=new XRInputButtonReader("Test grip",inputSourceMode:XRInputButtonReader.InputSourceMode.ManualValue);input.selectInput.manualPerformed=true;input.selectInput.manualValue=1;
    yield return null;
    var before=hand.VisualRotation;var trackedBefore=hand.transform.localRotation;
    manager.SelectEnter((IXRSelectInteractor)input,(IXRSelectInteractable)grab);yield return null;yield return new WaitForSeconds(.2f);
    Assert.True(grab.isSelected);Assert.Less(Quaternion.Angle(before,hand.VisualRotation),1,"Holding the walkie must not flip the wrist.");
    Assert.Less(Quaternion.Angle(trackedBefore,hand.transform.localRotation),1);
    Vector3 contact=grab.transform.TransformPoint(new Vector3(0,-.035f,0));
    Assert.Less(Vector3.Distance(contact,hand.TrackedToolContact.position),.015f,"Case must sit within the curled fingers.");
    var center=hand.TrackedToolContact.position;Capture("walkie-"+hand.Node,center+rig.Camera.transform.forward*.35f+Vector3.up*.12f,center);
    manager.SelectExit((IXRSelectInteractor)input,(IXRSelectInteractable)grab);yield return null;yield return null;
    Assert.True(Get<bool>(radios,"Carried"));UnityEngine.Object.Destroy(input.gameObject);UnityEngine.Object.Destroy(hand.gameObject);
   }
  }
  static void Capture(string name,Vector3 position,Vector3 target)
  {
   if(SystemInfo.graphicsDeviceType==UnityEngine.Rendering.GraphicsDeviceType.Null)return;
   string folder=Path.GetFullPath("Docs/Verification/FinalTouches");Directory.CreateDirectory(folder);
   var go=new GameObject("Final touches verification camera");var camera=go.AddComponent<Camera>();camera.CopyFrom(Camera.main);camera.enabled=false;camera.stereoTargetEye=StereoTargetEyeMask.None;camera.fieldOfView=58;camera.nearClipPlane=.025f;
   camera.transform.SetPositionAndRotation(position,Quaternion.LookRotation(target-position));
   // View from the keeper's actual headlamp, not from an unlit third-person camera.
   Camera.main.transform.SetPositionAndRotation(camera.transform.position,camera.transform.rotation);var lamps=Find("KeeperHeadlamps");if(lamps)Call(lamps,"LateUpdate");var lighting=Find("LanternRoomLighting");if(lighting)Call(lighting,"LateUpdate");
   var previous=RenderTexture.active;var rt=new RenderTexture(1600,1000,24);var image=new Texture2D(1600,1000,TextureFormat.RGB24,false);
   try{camera.targetTexture=rt;camera.Render();RenderTexture.active=rt;image.ReadPixels(new Rect(0,0,1600,1000),0,0);image.Apply();File.WriteAllBytes(Path.Combine(folder,name+".png"),image.EncodeToPNG());}
   finally{RenderTexture.active=previous;camera.targetTexture=null;rt.Release();UnityEngine.Object.Destroy(rt);UnityEngine.Object.Destroy(image);UnityEngine.Object.Destroy(go);}
  }
 }
}
