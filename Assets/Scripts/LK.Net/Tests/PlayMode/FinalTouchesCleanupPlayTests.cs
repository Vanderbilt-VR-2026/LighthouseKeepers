using System;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Readers;
using LighthouseKeepers.Core;
using LighthouseKeepers.Gameplay.Interaction;

namespace LighthouseKeepers.Net.Tests
{
 public sealed partial class FinalTouchesPlayTests
 {
  [UnityTest] public IEnumerator ConsoleMicrophoneFitsBothHandsTransmitsAndReturnsToItsDock()
  {
   StopHelper();var microphone=Find("RadioMicrophone");Assert.NotNull(microphone);
   var grab=microphone.GetComponent<XRGrabInteractable>();var manager=UnityEngine.Object.FindAnyObjectByType<XRInteractionManager>();
   var home=grab.transform.position;var homeRotation=grab.transform.rotation;
   for(int side=0;side<2;side++){
    var hand=UnityEngine.Object.Instantiate(Resources.Load<GameObject>(side==0?"Hands/PF_Hand_L":"Hands/PF_Hand_R"),rig.transform,false).GetComponent<HandRig>();yield return null;
    hand.Direct.enabled=false;
    var input=new GameObject("Controlled microphone grip").AddComponent<XRDirectInteractor>();input.transform.SetParent(hand.transform,false);
    input.selectInput=new XRInputButtonReader("Mic grip",inputSourceMode:XRInputButtonReader.InputSourceMode.ManualValue);input.selectInput.manualPerformed=true;input.selectInput.manualValue=1;
    hand.transform.SetPositionAndRotation(home+Vector3.forward*.3f,Quaternion.identity);yield return null;
    var visualBefore=hand.VisualRotation;manager.SelectEnter((IXRSelectInteractor)input,(IXRSelectInteractable)grab);
    yield return new WaitForSeconds(.25f);Assert.True(grab.isSelected);Assert.AreEqual(HandPose.PumpHandle,hand.CurrentPose);
    for(int pose=0;pose<3;pose++){
     var rotation=Quaternion.Euler(pose*25,pose*35,pose*10);hand.transform.rotation=rotation;
     yield return new WaitForSeconds(.15f);
     Assert.Less(Quaternion.Angle(rotation,hand.transform.rotation),.01f,"Do not move the tracked wrist.");
     Assert.Less(Quaternion.Angle(visualBefore,hand.VisualRotation),1,"Do not flip the visual hand.");
     var contact=grab.transform.TransformPoint(new Vector3(0,-.075f,0));
     var expected=hand.TrackedToolContact.position+hand.TrackedToolContact.rotation*(HandRig.PumpGripPoint-HandRig.ToolGripPoint);
     Assert.Less(Vector3.Distance(contact,expected),.006f,$"{hand.Node} pose {pose} scale={grab.transform.lossyScale} mic={grab.transform.position} contact={contact} expected={expected} transformers={grab.singleGrabTransformersCount}");
     var skin=hand.GetComponentInChildren<SkinnedMeshRenderer>();var mesh=new Mesh();skin.BakeMesh(mesh);int deep=0;float worst=0;
     foreach(var vertex in mesh.vertices){
      var q=grab.transform.InverseTransformPoint(skin.transform.TransformPoint(vertex));
      float handle=q.y>=-.12f&&q.y<=.02f?.0225f-new Vector2(q.x,q.z).magnitude:-1;
      float capsule=Mathf.Min(.0425f-Mathf.Abs(q.x),.055f-Mathf.Abs(q.y-.045f),.0275f-Mathf.Abs(q.z));
      float depth=Mathf.Max(handle,capsule);if(depth>.002f)deep++;worst=Mathf.Max(depth,worst);
     }
     UnityEngine.Object.Destroy(mesh);Assert.Zero(deep,$"{hand.Node} pose {pose}: {deep} vertices inside mic; depth {worst}");
     if(pose==0){Call(Get<object>(state,"Engine"),"Reset",1f,0f,false);yield return null;Capture("cleanup-mic-"+hand.Node,contact+grab.transform.rotation*new Vector3(.16f,.14f,.32f),contact);}
    }
    grab.activated.Invoke(new ActivateEventArgs{interactorObject=input,interactableObject=grab});Assert.True(Get<bool>(microphone,"TriggerHeld"));
    grab.deactivated.Invoke(new DeactivateEventArgs{interactorObject=input,interactableObject=grab});Assert.False(Get<bool>(microphone,"TriggerHeld"));
    grab.activated.Invoke(new ActivateEventArgs{interactorObject=input,interactableObject=grab});
    manager.SelectExit((IXRSelectInteractor)input,(IXRSelectInteractable)grab);yield return null;yield return null;
    Assert.False(Get<bool>(microphone,"TriggerHeld"));Assert.AreEqual(HandPose.Open,hand.CurrentPose);Assert.Less(Vector3.Distance(home,grab.transform.position),.001f);Assert.Less(Quaternion.Angle(homeRotation,grab.transform.rotation),.1f);
    UnityEngine.Object.Destroy(input.gameObject);UnityEngine.Object.Destroy(hand.gameObject);yield return null;
   }
  }
  [UnityTest] public IEnumerator WallStoresStayClearOfWallsStationsAndRoutes()
  {
   StopHelper();var details=Find("LighthouseRoomDetails");Assert.NotNull(details);
   var racks=details.GetComponentsInChildren<BoxCollider>();Assert.AreEqual(4,racks.Length);Assert.AreEqual(16,details.GetComponentsInChildren<MeshRenderer>().Length);
   Assert.Zero(details.GetComponentsInChildren<Light>().Length);
   Physics.SyncTransforms();yield return new WaitForSeconds(.6f);
   foreach(var rack in racks){
    Assert.Less(rack.transform.position.y,7,"No gallery dressing.");Assert.Less(rack.size.x,.95f);Assert.Less(rack.size.z,.36f);
    var nearby=Physics.OverlapBox(rack.transform.TransformPoint(rack.center),rack.size*.49f,rack.transform.rotation,~0,QueryTriggerInteraction.Ignore);
    foreach(var other in nearby){
     if(other==rack||other.transform.IsChildOf(details.transform)||other.GetComponentInParent<HandRig>())continue;
     if(Physics.ComputePenetration(rack,rack.transform.position,rack.transform.rotation,other,other.transform.position,other.transform.rotation,out _,out float depth))
      Assert.Less(depth,.004f,$"{rack.name} clips {other.name} by {depth}m");
    }
    foreach(var interactable in UnityEngine.Object.FindObjectsByType<XRBaseInteractable>(FindObjectsSortMode.None)){
     if(!interactable.isActiveAndEnabled||interactable.GetComponentInParent<HandRig>())continue;
     Assert.Greater(Vector3.Distance(rack.ClosestPoint(interactable.transform.position),interactable.transform.position),.25f,$"Keep controls reachable: {interactable.name}");
    }
   }
   Assert.True(NavMesh.SamplePosition(new Vector3(-.9f,0,-8),out var from,1,NavMesh.AllAreas));
   foreach(var target in new[]{new Vector3(2.9f,0,.2f),new Vector3(.8f,3.3f,2.4f),new Vector3(1.65f,6.64f,0),new Vector3(-.5f,9.9f,1.2f),Get<Vector3>(pump,"StandingPosition")}){
    Assert.True(NavMesh.SamplePosition(target,out var to,1,NavMesh.AllAreas));var path=new NavMeshPath();NavMesh.CalculatePath(from.position,to.position,NavMesh.AllAreas,path);Assert.AreEqual(NavMeshPathStatus.PathComplete,path.status,"Route to "+target);
   }
   Call(Get<object>(state,"Engine"),"Reset",1f,0f,true);yield return null;
   Capture("cleanup-plumbing",new Vector3(1.2f,1.6f,2.7f),new Vector3(0,1.2f,3.7f));
   Capture("cleanup-engine",new Vector3(1.8f,4.95f,1.55f),new Vector3(2.55f,4.7f,2.55f));
   Capture("cleanup-bedroom",new Vector3(-.9f,8.2f,-2.4f),new Vector3(0,8,-3.4f));
   Capture("cleanup-house",new Vector3(2.35f,1.65f,-7.7f),new Vector3(3.25f,1.4f,-6.65f));
  }
  [UnityTest] public IEnumerator RestoredFirstDayStartsInHouseWithPowerPipeAndNoWeapons()
  {
   LighthouseKeepers.StormWatch.WatchDayLaunch.RequestedDay=1;
   yield return SceneManager.LoadSceneAsync("LK_Lab_Environment");yield return new WaitForSeconds(.4f);
   view=Find("WatchDemoController");state=Get<object>(view,"State");
   Assert.True(Get<bool>(state,"Survival"));Assert.AreEqual(1,Get<int>(state,"Day"));Assert.True(Get<bool>(Get<object>(state,"Engine"),"Running"));Assert.False(Get<bool>(state,"Repaired"));
   Assert.Less(Camera.main.transform.position.z,-5,"House start, not the gallery.");
   foreach(var behaviour in UnityEngine.Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))
    Assert.False(behaviour.GetType().Name.StartsWith("Wartime")||behaviour.GetType().Name=="WatchFlareGun"||behaviour.GetType().Name=="FlareFlight",behaviour.GetType().Name);
   var radio=Find("HarborRadio");Call(radio,"Play",20,1,0f);Assert.Zero(Get<int>(radio,"Cue"),"Survival keeps typed guidance, no old PA dialogue.");
   var lamps=Find("KeeperHeadlamps");Call(lamps,"ToggleManual");yield return null;
   var beam=GameObject.Find("Your helmet beam").GetComponent<Light>();Assert.True(beam.enabled);Assert.That(beam.spotAngle,Is.InRange(33,35));Assert.That(beam.range,Is.InRange(9.8f,10.0f));
   Assert.AreEqual(2,Get<System.Collections.Generic.IEnumerable<Light>>(lamps,"Lights").Count(),"No extra realtime lights.");
  }
 }
}
