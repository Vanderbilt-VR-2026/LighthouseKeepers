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
 public sealed partial class FinalTouchesPlayTests
 {
  const BindingFlags Flags=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
  Component view,pump,helper;object state;XROrigin rig;KeeperGameMode priorMode;CrewDuty priorDuty;
  static object Call(object o,string method,params object[] args)=>o.GetType().GetMethod(method,Flags).Invoke(o,args);
  static T Get<T>(object o,string name)=>(T)o.GetType().GetProperty(name,Flags).GetValue(o);
  static Component Find(string type){foreach(var m in UnityEngine.Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))if(m.GetType().Name==type)return m;return null;}
  [UnitySetUp] public IEnumerator Start()
  {
#if UNITY_EDITOR
   UnityEditor.EditorUtility.audioMasterMute=true;
#endif
   priorDuty=CrewDuties.Preference;CrewDuties.Preference=CrewDuty.Lightkeeper;priorMode=WatchModeSelection.Selected;WatchModeSelection.Selected=KeeperGameMode.Survival;
   LighthouseKeepers.StormWatch.WatchDayLaunch.RequestedDay=2;
   yield return SceneManager.LoadSceneAsync("LK_Lab_Environment");yield return null;
   view=Find("WatchDemoController");state=Get<object>(view,"State");pump=Find("ManualBilgePump");helper=Find("CrewCompanion");rig=UnityEngine.Object.FindAnyObjectByType<XROrigin>();
   var briefing=Find("InWorldBriefing");if(briefing)Call(Get<object>(briefing,"Folder"),"Skip");
   Call(state,"HoldBriefing",false);Call(state,"EngageWatch");
   var kit=Find("ArrivalEquipment");kit.GetType().GetField("radioTaken",Flags).SetValue(kit,true);
   yield return new WaitForSeconds(1.6f);Assert.NotNull(pump);Assert.NotNull(rig);
  }
  [UnityTearDown] public IEnumerator End(){Time.timeScale=1;CrewDuties.Preference=priorDuty;WatchModeSelection.Selected=priorMode;LighthouseKeepers.StormWatch.WatchDayLaunch.RequestedDay=1;yield return null;}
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
  [UnityTest] public IEnumerator OneQuietLandmarkPerStairAndPumpHasTexturedMetreScale()
  {
   StopHelper();var route=Find("ObjectiveRouteMarkers");Assert.NotNull(route);((Behaviour)route).enabled=false;
   for(int room=0;room<4;room++){
    Call(route,"ShowTransition",room,4);Assert.AreEqual(1,Get<int>(route,"VisibleCount"));
    StringAssert.Contains("FLOOR "+(room+1),Get<string>(route,"MarkerText"));
    var marker=Get<Vector3>(route,"MarkerPosition");Assert.That(marker.y,Is.EqualTo(room==0?.98f:(room-1)*3.3f+.95f).Within(.02f));
    Call(route,"ShowTransition",room,room);Assert.Zero(Get<int>(route,"VisibleCount"),"No route marker in the destination room.");
   }
   Call(route,"ShowTransition",4,0);StringAssert.Contains("DOWN",Get<string>(route,"MarkerText"));
   Call(route,"ShowTransition",1,0);Assert.AreEqual("HOUSE",Get<string>(route,"MarkerText"));
   Call(route,"ShowTransition",2,-1);Assert.Zero(Get<int>(route,"VisibleCount"));
   Assert.Less(Vector3.Distance(Get<Transform>(pump,"Handle").position,pump.transform.position),.6f);
   Renderer body=null;foreach(var r in pump.GetComponentsInChildren<MeshRenderer>())if(r.name=="PumpBody")body=r;
   Assert.NotNull(body);Assert.That(body.bounds.size.magnitude,Is.InRange(.3f,1f));Assert.NotNull(body.sharedMaterial.GetTexture("_BaseMap"));
   Assert.IsNull(GameObject.Find("Sump danger mark"));
   Call(Get<object>(state,"Engine"),"Reset",1f,0f,true);yield return new WaitForSeconds(.2f);
   Capture("pump-detail",pump.transform.TransformPoint(new Vector3(-.7f,.40f,1.30f)),pump.transform.position+Vector3.up*.10f);
   rig.MoveCameraToWorldLocation(new Vector3(0,1.6f,-7));Call(route,"ShowTransition",0,2);Call(route,"LateUpdate");
   Capture("stair-marker-house",new Vector3(0,1.65f,-7),new Vector3(0,1,-1));
   rig.MoveCameraToWorldLocation(new Vector3(-1.55f,1.65f,3.05f));Call(route,"ShowTransition",1,2);Call(route,"LateUpdate");
   Capture("stair-marker-f1",new Vector3(-1.55f,1.65f,3.05f),Get<Vector3>(route,"MarkerPosition"));
  }
  [UnityTest] public IEnumerator HeldPumpFollowsContactBetweenNetworkSamples()
  {
   StopHelper();var manager=UnityEngine.Object.FindAnyObjectByType<XRInteractionManager>();
   var hand=new GameObject("Pump controlled grip").AddComponent<XRDirectInteractor>();
   hand.selectInput=new XRInputButtonReader("Test grip",inputSourceMode:XRInputButtonReader.InputSourceMode.ManualValue);
   hand.selectInput.manualPerformed=true;hand.selectInput.manualValue=1;
   var grab=Get<Transform>(pump,"Handle").GetComponent<XRSimpleInteractable>();hand.transform.position=StrokePoint(0);yield return null;
   manager.SelectEnter((IXRSelectInteractor)hand,(IXRSelectInteractable)grab);yield return null;
   Assert.True(Get<bool>(pump,"Selected"));
   pump.GetType().GetField("nextSend",Flags).SetValue(pump,Time.unscaledTime+5);
   float sampled=Get<ManualBilgePumpState>(state,"ManualPump").Phase;
   hand.transform.position=StrokePoint(.42f);yield return null;
   Assert.That(Get<float>(pump,"RenderedPhase"),Is.EqualTo(.42f).Within(.015f),"Held visual must respond before the next network send.");
   Assert.AreEqual(sampled,Get<ManualBilgePumpState>(state,"ManualPump").Phase);
   manager.SelectExit((IXRSelectInteractor)hand,(IXRSelectInteractable)grab);UnityEngine.Object.Destroy(hand.gameObject);
   float smooth=(float)pump.GetType().GetMethod("SmoothRemotePhase").Invoke(null,new object[]{0f,1f,1f/72});
   Assert.That(smooth,Is.InRange(.1f,.3f),"Remote steps must interpolate without jumping or overshooting.");
  }
  [UnityTest] public IEnumerator TelegramPhysicalEnterIsPrivateCompleteAndResetsOnRetry()
  {
   StopHelper();Call(state,"SetKeeperCount",2);CrewDuties.Preference=CrewDuty.Machinist;
   var paper=Find("CodeSource");Call(paper,"Refresh");var key=Find("TelegramEnterKey");Assert.NotNull(key);
   Assert.IsNull(GameObject.Find("Previous keeper open logbook"));
   var table=GameObject.Find("Wrench table top").GetComponent<Renderer>().bounds;
   Assert.That(paper.transform.position.y,Is.EqualTo(table.max.y+.006f).Within(.002f));
   StringAssert.Contains("TOUCH PAPER OR ENTER",Get<string>(paper,"PrintedText"));
   var contact=Get<Transform>(key,"Contact");
   bool Sample(Vector3 tip,bool contactSeen,bool trigger)=>(bool)Call(key,"ContactSample",0,tip,tip,contactSeen,trigger);
   Assert.False(Sample(contact.position+Vector3.up*.15f,false,false));
   Assert.True(Sample(contact.position,true,false),"A pointing fingertip pressing the key should reveal the code.");
   var radio=Get<object>(state,"Radio");string expected=(string)paper.GetType().GetMethod("CodeText").Invoke(null,new[]{radio});
   Assert.AreEqual(expected,Get<string>(paper,"PrintedText"));Assert.True(Get<bool>(paper,"Revealed"));
   foreach(var ink in paper.GetComponentsInChildren<TMPro.TextMeshPro>()){
    ink.ForceMeshUpdate();Assert.Less(ink.textBounds.size.x,.50f,"Telegram ink must fit on its paper: "+ink.name);
    Assert.Less(ink.textBounds.size.y,.11f,"Telegram must not spill off the bench: "+ink.name);
   }
   Call(Get<object>(state,"Engine"),"Reset",1f,0f,true);yield return new WaitForSeconds(.25f);
   Capture("telegram-machinist",paper.transform.position-paper.transform.forward*.40f+Vector3.up*.52f,paper.transform.position);
   Capture("telegram-bench",paper.transform.position+Vector3.right*.95f+Vector3.up*.52f+Vector3.back*.45f,paper.transform.position+Vector3.back*.25f);
   CrewDuties.Preference=CrewDuty.Lightkeeper;Call(paper,"Refresh");
   Assert.False((bool)Call(paper,"TryRead"));Assert.False(Get<bool>(paper,"Revealed"));
   StringAssert.DoesNotContain(expected,Get<string>(paper,"PrintedText"));
   Capture("telegram-keeper",paper.transform.position-paper.transform.forward*.40f+Vector3.up*.52f,paper.transform.position);
   CrewDuties.Preference=CrewDuty.Machinist;Call(paper,"Refresh");
   Assert.True(Sample(contact.position,false,true),"Near-key trigger must also work as a controller fallback.");
   Call(state,"Tick",5d);Call(paper,"Refresh");Call(state,"Retry");Call(paper,"Refresh");
   Assert.False(Get<bool>(paper,"Revealed"));StringAssert.Contains("TOUCH PAPER OR ENTER",Get<string>(paper,"PrintedText"));
   Assert.AreEqual(expected,paper.GetType().GetMethod("CodeText").Invoke(null,new[]{Get<object>(state,"Radio")}));
  }
  [UnityTest] public IEnumerator OwenReadsTheBenchAndRelaysAllFourButtons()
  {
   Call(Get<object>(state,"Engine"),"Reset",1f,0f,true);Call(state,"CompleteRepair");
   var paper=Find("CodeSource");rig.MoveCameraToWorldLocation(Get<Vector3>(paper,"ReaderPosition")+Vector3.right*.9f+Vector3.up*1.65f);
   Call(helper,"RequestReport");float end=Time.realtimeSinceStartup+55;
   while(Time.realtimeSinceStartup<end&&Get<string>(helper,"LearnedCode").Length==0)yield return null;
   var radio=Get<object>(state,"Radio");string expected=(string)paper.GetType().GetMethod("CodeText").Invoke(null,new[]{radio});
   Assert.AreEqual(expected,Get<string>(helper,"LearnedCode"),"Owen must physically reach the relocated telegram.");
   Assert.Less(Vector3.Distance(Get<Vector3>(helper,"Position"),Get<Vector3>(paper,"ReaderPosition")),.7f);
   if(!Get<bool>(helper,"CodeDelivered")){yield return new WaitForSeconds(2.1f);Call(helper,"RequestReport");}
   Assert.True(Get<bool>(helper,"CodeDelivered"));StringAssert.Contains(expected,Get<string>(helper,"ReportLine"));
   Assert.False(Get<bool>(paper,"Revealed"),"Owen's receipt must not reveal the Lightkeeper's paper.");
  }
  [UnityTest] public IEnumerator PointingKeepsIndexAndThumbOpenThenTriggerClosesThem()
  {
   StopHelper();Call(Get<object>(state,"Engine"),"Reset",1f,0f,true);yield return null;var hand=UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Hands/PF_Hand_R"),rig.transform,false).GetComponent<HandRig>();yield return null;hand.enabled=false;
   var data=(HandRig.Model)typeof(HandRig).GetField("data",Flags).GetValue(hand);
   var bones=(Transform[])typeof(HandRig).GetField("bones",Flags).GetValue(hand);
   typeof(HandRig).GetField("poseTime",Flags).SetValue(hand,10f);typeof(HandRig).GetField("gripBlend",Flags).SetValue(hand,1f);typeof(HandRig).GetField("triggerBlend",Flags).SetValue(hand,0f);Call(hand,"RenderFingerPose");
   Assert.True(hand.IsPointing);
   foreach(int i in new[]{2,3,6,7,8})Assert.Less(Quaternion.Angle(data.poses[0].rotations[i],bones[i].localRotation),.01f);
   Assert.Greater(Quaternion.Angle(data.poses[0].rotations[12],bones[12].localRotation),30);
   hand.transform.position=new Vector3(-2.5f,1.2f,-8);Call(hand,"LateUpdate");
   Capture("hand-point",hand.IndexTip.position+Vector3.up*.24f+Vector3.forward*.28f,hand.IndexTip.position-Vector3.forward*.07f);
   typeof(HandRig).GetField("triggerBlend",Flags).SetValue(hand,1f);Call(hand,"RenderFingerPose");
   Assert.False(hand.IsPointing);Assert.Greater(Quaternion.Angle(data.poses[0].rotations[7],bones[7].localRotation),30);
   UnityEngine.Object.Destroy(hand.gameObject);
  }
  [UnityTest] public IEnumerator EveryPoweredFloorUsesTheActualBulbAndHasABlackoutVariant()
  {
   StopHelper();var engine=Get<object>(state,"Engine");Call(engine,"Reset",1f,0f,true);yield return null;
   var lighting=Find("LanternRoomLighting");var positions=(Vector3[])lighting.GetType().GetField("RoomLights").GetValue(null);
   var light=Get<Light>(lighting,"PoweredRoomLight");
   Vector3[] eyes={new(0,1.65f,-7),new(-1.5f,1.65f,0),new(-1.3f,4.95f,-.8f),new(1.2f,8.25f,-1.7f),new(2.3f,11.55f,-1)};
   Vector3[] aim={new(-3,1,-8.2f),new(2,1,.2f),pump.transform.position,new(2,7.3f,1),new(-1,10.8f,2)};
   for(int room=0;room<5;room++){
    rig.MoveCameraToWorldLocation(eyes[room]);yield return null;Call(lighting,"LateUpdate");
    Assert.Less(Vector3.Distance(light.transform.position,positions[room]),.01f,"Fill must sit at a real bulb.");
    Capture("powered-room-"+room,eyes[room],aim[room]);
   }
   Call(engine,"Reset",1f,0f,false);rig.MoveCameraToWorldLocation(eyes[2]);yield return null;
   Assert.False(light.enabled);Capture("blackout-floor2",eyes[2],aim[2]);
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
    foreach(var r in hand.GetComponentsInChildren<Renderer>())r.enabled=true;
    Assert.NotNull(hand.Direct);
    var input=new GameObject("Controlled test grip").AddComponent<XRDirectInteractor>();input.transform.SetParent(hand.transform,false);input.transform.localPosition=HandRig.ToolGripPoint;
    input.selectInput=new XRInputButtonReader("Test grip",inputSourceMode:XRInputButtonReader.InputSourceMode.ManualValue);input.selectInput.manualPerformed=true;input.selectInput.manualValue=1;
    yield return null;
    var before=hand.VisualRotation;var trackedBefore=hand.transform.localRotation;
    manager.SelectEnter((IXRSelectInteractor)input,(IXRSelectInteractable)grab);yield return null;yield return new WaitForSeconds(.2f);
    Assert.True(grab.isSelected);Assert.Less(Quaternion.Angle(before,hand.VisualRotation),1,"Holding the walkie must not flip the wrist.");
    Assert.Less(Quaternion.Angle(trackedBefore,hand.transform.localRotation),1);
    Vector3 contact=grab.transform.TransformPoint(new Vector3(0,-.035f,0));
    Assert.Less(Vector3.Distance(contact,hand.TrackedToolContact.position+hand.TrackedToolContact.rotation*(new Vector3(0,-.051f,.035f)-HandRig.ToolGripPoint)),.006f,"Case must sit within the curled fingers.");
    var skin=hand.GetComponentInChildren<SkinnedMeshRenderer>();var baked=new Mesh();skin.BakeMesh(baked);
    float penetration=0;int deep=0;
    foreach(var vertex in baked.vertices){var q=grab.transform.InverseTransformPoint(skin.transform.TransformPoint(vertex));if(Mathf.Abs(q.y)>.09f)continue;
     float d=Mathf.Min(.020f-Mathf.Abs(q.x),.0125f-Mathf.Abs(q.z));penetration=Mathf.Max(penetration,d);if(d>.002f)deep++;}
    foreach(var other in hands)if(other&&other!=hand)foreach(var r in other.GetComponentsInChildren<Renderer>())r.enabled=false;
    Call(Get<object>(state,"Engine"),"Reset",1f,0f,false);yield return null;
    var center=grab.transform.TransformPoint(new Vector3(0,-.035f,0));Capture("walkie-"+hand.Node,center+grab.transform.rotation*new Vector3(.10f,.06f,.38f),center);
    UnityEngine.Object.Destroy(baked);Assert.Zero(deep,"Fingers/palm must wrap outside the radio case, not through it. Deep vertices="+deep+" max="+penetration);
    manager.SelectExit((IXRSelectInteractor)input,(IXRSelectInteractable)grab);yield return null;yield return null;
    Assert.True(Get<bool>(radios,"Carried"));UnityEngine.Object.Destroy(input.gameObject);UnityEngine.Object.Destroy(hand.gameObject);
   }
  }
  [UnityTest] public IEnumerator PumpAndWheelFitBothHandsThroughTravelAndRelease()
  {
   StopHelper();Call(Get<object>(state,"Engine"),"Reset",1f,0f,true);yield return null;
   var station=Find("WatchBeaconStation");var wheel=(Component)Get<object>(station,"Wheel");
   var manager=UnityEngine.Object.FindAnyObjectByType<XRInteractionManager>();
   for(int side=0;side<2;side++){
    var hand=UnityEngine.Object.Instantiate(Resources.Load<GameObject>(side==0?"Hands/PF_Hand_L":"Hands/PF_Hand_R"),rig.transform,false).GetComponent<HandRig>();yield return null;
    hand.Direct.enabled=false;
    var input=new GameObject("Controlled fitted handle grip").AddComponent<XRDirectInteractor>();input.transform.SetParent(hand.transform,false);
    input.selectInput=new XRInputButtonReader("Test grip",inputSourceMode:XRInputButtonReader.InputSourceMode.ManualValue);input.selectInput.manualPerformed=true;input.selectInput.manualValue=1;
    yield return null;
    for(int tool=0;tool<2;tool++){
     var anchor=tool==0?Get<Transform>(pump,"Handle"):wheel.transform;var grab=anchor.GetComponent<XRSimpleInteractable>();
     hand.transform.SetPositionAndRotation(tool==0?StrokePoint(0):anchor.TransformPoint(new Vector3(0,.20f,.035f)),Quaternion.identity);
     manager.SelectEnter((IXRSelectInteractor)input,(IXRSelectInteractable)grab);yield return new WaitForSeconds(.15f);
     Assert.True(grab.isSelected);Assert.AreEqual(tool==0?HandPose.PumpHandle:HandPose.WheelGrip,hand.CurrentPose);
     for(int step=0;step<=8;step++){
      float a=step*Mathf.PI/4;
      hand.transform.position=tool==0?StrokePoint(Mathf.PingPong(step/4f,1)):anchor.TransformPoint(new Vector3(Mathf.Sin(a)*.20f,Mathf.Cos(a)*.20f,.035f));
      yield return null;yield return null;
      var skin=hand.GetComponentInChildren<SkinnedMeshRenderer>();var mesh=new Mesh();skin.BakeMesh(mesh);int deep=0;float worst=0;
      foreach(var vertex in mesh.vertices){
       var q=anchor.InverseTransformPoint(skin.transform.TransformPoint(vertex));float distance;
       if(tool==0){if(Mathf.Abs(q.x)>.085f)continue;distance=Mathf.Sqrt(q.y*q.y+q.z*q.z);}
       else distance=Mathf.Sqrt(Mathf.Pow(new Vector2(q.x,q.y).magnitude-.20f,2)+Mathf.Pow(q.z-.035f,2));
       float depth=(tool==0?.022f:.0145f)-distance;if(depth>.0015f)deep++;worst=Mathf.Max(worst,depth);
      }
      UnityEngine.Object.Destroy(mesh);
      Assert.Zero(deep,$"{hand.Node} {(tool==0?"pump":"wheel")} sample {step}: {deep} vertices penetrate; deepest {worst}m.");
      Assert.Less(Quaternion.Angle(hand.transform.rotation,Quaternion.identity),.01f,"Never rotate the tracked controller to fit a visual hand.");
      if(step==0||step==4){
       var target=tool==0?anchor.position:anchor.TransformPoint(new Vector3(Mathf.Sin(a)*.20f,Mathf.Cos(a)*.20f,.035f));
       Capture("fitted-"+(tool==0?"pump":"wheel")+"-"+hand.Node+"-"+step,target+anchor.TransformDirection(new Vector3(.17f,.18f,.45f)),target);
      }
     }
     manager.SelectExit((IXRSelectInteractor)input,(IXRSelectInteractable)grab);yield return null;
     Assert.AreEqual(HandPose.Open,hand.CurrentPose,"Release restores the free hand.");
    }
    UnityEngine.Object.Destroy(input.gameObject);UnityEngine.Object.Destroy(hand.gameObject);yield return null;
   }
  }
  [UnityTest] public IEnumerator DirectionalBeaconFollowsTheWheelEvenWhenOffTarget()
  {
   StopHelper();Call(Get<object>(state,"Engine"),"Reset",1f,0f,true);Call(state,"SetCircuit",(int)PowerCircuit.Beacon,true);
   Type navigation=null;foreach(var assembly in AppDomain.CurrentDomain.GetAssemblies()){navigation=assembly.GetType("LighthouseKeepers.Core.Progression.ShipNavigation");if(navigation!=null)break;}
   float Heading(float value)=>(float)navigation.GetMethod("Heading").Invoke(null,new object[]{value});
   var b=Get<object>(state,"Beacon");Call(b,"Ignite",true,true);Call(b,"Align",.2f);yield return new WaitForSeconds(.2f);
   var visual=Find("WatchBeacon");var rotor=(Transform)visual.GetType().GetField("rotor").GetValue(visual);var beam=(Light)visual.GetType().GetField("beam").GetValue(visual);
   Assert.True(Get<bool>(visual,"Lit"),"Misalignment must not switch the physical light off.");
   Assert.Less(Mathf.Abs(Mathf.DeltaAngle(rotor.eulerAngles.y,Heading(.2f))),.05f);
   Call(b,"Align",.7f);yield return null;
   Assert.Less(Mathf.Abs(Mathf.DeltaAngle(rotor.eulerAngles.y,Heading(.7f))),.05f);
   Assert.Less(Mathf.Abs(Mathf.DeltaAngle(beam.transform.eulerAngles.y,rotor.eulerAngles.y)),.05f);
   Assert.NotNull(GameObject.Find("Single forward aiming lens"));Assert.IsNull(GameObject.Find("Amber lamp inside glass lens"));
   Assert.Greater(Shader.GetGlobalFloat("_LK_BeaconAmount"),0);
   rig.MoveCameraToWorldLocation(beam.transform.position+beam.transform.forward*1.6f+Vector3.up*.28f+beam.transform.right*.7f);yield return null;yield return null;
   Capture("finish-beacon-optic",beam.transform.position+beam.transform.forward*1.6f+Vector3.up*.28f+beam.transform.right*.7f,beam.transform.position);
   Call(b,"Ignite",false,true);yield return null;Assert.False(beam.enabled);Assert.Zero(Shader.GetGlobalFloat("_LK_BeaconAmount"));
  }
  [UnityTest] public IEnumerator FuelStreamCurvesSputtersAndStopsWhenReleased()
  {
   StopHelper();var controls=Find("WatchEngineControls");var can=(Component)Get<object>(controls,"FuelCan");var tip=Get<Transform>(can,"Tip");var filler=Get<Transform>(controls,"Filler");
   Call(Get<object>(state,"Engine"),"Reset",.2f,0f,false);
   can.transform.rotation=Quaternion.Euler(0,0,150);can.transform.position+=filler.position+new Vector3(.035f,.10f,.015f)-tip.position;
   Assert.True((bool)Call(controls,"CanPour",true));Assert.False((bool)Call(controls,"CanPour",false));
   ((Behaviour)controls).enabled=false;var effect=Find("FuelPourPresentation");
   for(int i=0;i<18;i++){Call(effect,"Sample",true,tip.position,filler.position,1f/60);yield return null;}
   var line=Get<LineRenderer>(effect,"Stream");Assert.True(line.enabled);Assert.Greater(line.positionCount,8);
   Assert.Less(Vector3.Distance(line.GetPosition(0),tip.position),.0001f);Assert.Less(Vector3.Distance(line.GetPosition(line.positionCount-1),filler.position),.0001f);
   var middle=Vector3.Lerp(tip.position,filler.position,(float)(line.positionCount/2)/(line.positionCount-1));Assert.Greater(Vector3.Distance(middle,line.GetPosition(line.positionCount/2)),.015f,"The stream must arc under gravity rather than stay a straight rod.");
   var particles=Get<ParticleSystem>(effect,"Droplets");Assert.Greater(particles.particleCount,0);Assert.LessOrEqual(particles.particleCount,32);
   Capture("finish-fuel-pour",filler.position+controls.transform.TransformDirection(new Vector3(.28f,.28f,.46f)),filler.position+Vector3.up*.07f);
   Call(effect,"Sample",false,tip.position,filler.position,.02f);Assert.False(line.enabled);yield return new WaitForSeconds(.45f);Assert.Zero(particles.particleCount);
  }
  [UnityTest] public IEnumerator BedroomBelongingsStayInsideTheRoomAndOffTheWalkway()
  {
   StopHelper();Call(Get<object>(state,"Engine"),"Reset",1f,0f,true);yield return null;
   var details=GameObject.Find("Two keepers' belongings");Assert.NotNull(details);int total=0;
   foreach(var mesh in details.GetComponentsInChildren<MeshFilter>())foreach(var point in mesh.sharedMesh.vertices){
    var p=mesh.transform.TransformPoint(point);total++;Assert.Less(new Vector2(p.x,p.z).magnitude,3.72f,"No prop may penetrate the bedroom's curved wall.");Assert.That(p.y,Is.InRange(6.64f,9.50f));Assert.Greater(p.x,1.78f,"Keep the stair/bedroom circulation strip clear.");
   }
   Assert.Greater(total,100);Assert.LessOrEqual(details.GetComponentsInChildren<Renderer>().Length,6);
   rig.MoveCameraToWorldLocation(new Vector3(.40f,8.05f,-2.0f));yield return null;yield return null;
   Capture("finish-bedroom",new Vector3(.40f,8.05f,-2.0f),new Vector3(2.4f,7.95f,-.30f));
   Capture("finish-bedroom-details",new Vector3(1.38f,8.12f,-1.82f),new Vector3(2.07f,8.11f,-1.35f));
  }
  [UnityTest] public IEnumerator LeftStickHopUsesXriCollisionAndDoesNotRepeatWhileHeld()
  {
   StopHelper();var run=Find("KeeperRunInput");((Behaviour)run).enabled=false;
   rig.MoveCameraToWorldLocation(new Vector3(.4f,8.30f,.4f));yield return new WaitForSeconds(.6f);
   var jump=rig.GetComponentInChildren<UnityEngine.XR.Interaction.Toolkit.Locomotion.Jump.JumpProvider>();Assert.NotNull(jump);Assert.Zero(jump.inAirJumpCount);
   float start=rig.Origin.transform.position.y,maximum=start;int ascents=0;bool wasJumping=false;
   for(int i=0;i<90;i++){
    Call(run,"SampleJump",true);yield return new WaitForSeconds(.016f);maximum=Mathf.Max(maximum,rig.Origin.transform.position.y);
    if(jump.isJumping&&!wasJumping)ascents++;wasJumping=jump.isJumping;
   }
   Assert.Greater(maximum-start,.08f,"Pressing the left stick must leave the floor.");Assert.Less(maximum-start,.8f,"A small hop must not propel the player into the next storey.");
   Assert.AreEqual(1,ascents,"Holding the button must not bounce repeatedly.");Assert.That(rig.Origin.transform.position.y,Is.EqualTo(start).Within(.1f),"The real floor must catch the player.");
   Call(run,"SampleJump",false);yield return null;
  }
  static void Capture(string name,Vector3 position,Vector3 target)
  {
   if(SystemInfo.graphicsDeviceType==UnityEngine.Rendering.GraphicsDeviceType.Null)return;
   string folder=Path.GetFullPath(name.StartsWith("cleanup-")?"Docs/Verification/FinalTouches/Cleanup":(name.StartsWith("fitted-")||name.StartsWith("finish-"))?"Docs/Verification/FinalTouches/GripLobby":"Docs/Verification/FinalTouches/CrewPolish");Directory.CreateDirectory(folder);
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
