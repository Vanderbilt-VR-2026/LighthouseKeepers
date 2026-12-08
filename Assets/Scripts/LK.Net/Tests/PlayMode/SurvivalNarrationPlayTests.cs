using System;
using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using LighthouseKeepers.Core;
using Unity.XR.CoreUtils;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Interactors.Casters;
using UnityEngine.UI;

namespace LighthouseKeepers.Net.Tests
{
 public sealed class SurvivalNarrationPlayTests
 {
  bool priorTypedOnly;bool hadBriefing;int priorBriefing;KeeperGameMode priorMode;
  static object Call(object o,string method,params object[] args)=>o.GetType().GetMethod(method,BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic).Invoke(o,args);
  static T Get<T>(object o,string name)=>(T)o.GetType().GetProperty(name).GetValue(o);
  static Component Find(string type){foreach(var m in UnityEngine.Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))if(m.GetType().Name==type)return m;return null;}
  [UnitySetUp] public IEnumerator Setup(){
#if UNITY_EDITOR
   UnityEditor.EditorUtility.audioMasterMute=true;
#endif
   priorTypedOnly=AudioPassSettings.Current.survivalTypedOnly;AudioPassSettings.Current.survivalTypedOnly=false; // Exercise the retained opt-in recorded mode.
   hadBriefing=PlayerPrefs.HasKey(CrewBriefing.Preference);priorBriefing=PlayerPrefs.GetInt(CrewBriefing.Preference);priorMode=WatchModeSelection.Selected;yield return null;
  }
  [UnityTearDown] public IEnumerator Cleanup(){AudioPassSettings.Current.survivalTypedOnly=priorTypedOnly;if(hadBriefing)PlayerPrefs.SetInt(CrewBriefing.Preference,priorBriefing);else PlayerPrefs.DeleteKey(CrewBriefing.Preference);PlayerPrefs.Save();WatchModeSelection.Selected=priorMode;LighthouseKeepers.StormWatch.WatchDayLaunch.RequestedDay=1;yield return null;}
  [UnityTest] public IEnumerator FloodWarningStaysVisibleWithTheMatchingRecordedWarning()
  {
#if UNITY_EDITOR
   UnityEditor.EditorUtility.audioMasterMute=true;
#endif
   WatchModeSelection.Selected=KeeperGameMode.Survival;
   LighthouseKeepers.StormWatch.WatchDayLaunch.RequestedDay=2;
   yield return SceneManager.LoadSceneAsync("LK_Lab_Environment");yield return null;
   var view=Find("WatchDemoController");Assert.NotNull(view);var state=Get<object>(view,"State");Assert.True(Get<bool>(state,"Survival"));
   var briefing=Find("InWorldBriefing");if(briefing)Call(Get<object>(briefing,"Folder"),"Skip");
   Call(state,"HoldBriefing",false);Call(state,"EngageWatch");
   var flood=Find("FloodController");Assert.NotNull(flood);Call(flood,"SetHeight",.30f);
   var radio=Find("HarborRadio");Assert.NotNull(radio);
   for(int i=0;i<120&&Get<float>(state,"WaterDanger")<.5f;i++)yield return null;
   Assert.GreaterOrEqual(Get<float>(state,"WaterDanger"),.5f);
   for(int i=0;i<120&&Get<int>(radio,"Cue")!=27;i++)yield return null;
   Assert.AreEqual(27,Get<int>(radio,"Cue"));Assert.False(Get<bool>(radio,"CaptionsOnly"));
   var intercom=radio.GetType().GetField("intercom",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(radio);
   Assert.NotNull(intercom,"The normal world-space PA should be present.");
   var sources=(AudioSource[])intercom.GetType().GetField("voice",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(intercom);
   yield return new WaitForSecondsRealtime(.5f);
   foreach(var source in sources)Assert.True(source.isPlaying,"The matching recorded warning should play through the PA.");
   Assert.AreEqual(PlayerStrings.Get("radio.27"),Get<string>(radio,"Subtitle"));
   var tracker=GameObject.Find("Transient objective tracker");Assert.NotNull(tracker);
   var warning=tracker.transform.Find("Danger cause");Assert.True(warning.gameObject.activeSelf);Assert.AreEqual("HIGH WATER",warning.GetComponent<TMPro.TMP_Text>().text);
  }
  [UnityTest] public IEnumerator FloorDirectionsChangeToTheActionAtTheActualLanding()
  {
   WatchModeSelection.Selected=KeeperGameMode.Survival;LighthouseKeepers.StormWatch.WatchDayLaunch.RequestedDay=1;
   yield return SceneManager.LoadSceneAsync("LK_Lab_Environment");yield return null;
   var view=Find("WatchDemoController");var briefing=Find("InWorldBriefing");if(briefing)Call(Get<object>(briefing,"Folder"),"Skip");
   var hud=Find("ObjectiveHud");var rig=UnityEngine.Object.FindAnyObjectByType<XROrigin>();Assert.NotNull(hud);Assert.NotNull(rig);
   var step=Type.GetType("LighthouseKeepers.WatchDemo.KeeperStep, Assembly-CSharp",true);
   string Title(string name)=>(string)Call(hud,"Title",Convert.ToInt32(Enum.Parse(step,name)));
   var task=(TMPro.TMP_Text)hud.GetType().GetField("task",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(hud);
   foreach(var text in new[]{PlayerStrings.Get("survival.kit.walk"),PlayerStrings.Get("survival.kit.grip"),"Go UP to Floor 4 — radio room","Go UP to Floor 2 — generator room","Go DOWN to Floor 1 — pipe room","GRIP and hold the red valve for your partner","HOLD GRIP on START ASSIST while partner pulls","At the bunk, press GRIP to sleep"}){
    task.text=text;task.maxVisibleCharacters=int.MaxValue;task.ForceMeshUpdate();
    Assert.False(task.isTextTruncated,"Objective must fit: "+text);Assert.LessOrEqual(task.textInfo.lineCount,2,"Objective must use at most two lines: "+text);
   }
   var kit=Find("ArrivalEquipment");var target=Get<Transform>(kit,"Target");Assert.NotNull(target);
   rig.MoveCameraToWorldLocation(new Vector3(target.position.x+1.5f,1.6f,target.position.z));Physics.SyncTransforms();yield return null;
   Assert.AreEqual(PlayerStrings.Get("survival.kit.walk"),Title("GrabWalkie"));
   var partner=(TMPro.TMP_Text)hud.GetType().GetField("partner",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(hud);
   Assert.IsEmpty(partner.text,"Do not show a later partner job while teaching the first pickup.");
   rig.MoveCameraToWorldLocation(new Vector3(target.position.x+.5f,1.6f,target.position.z));Physics.SyncTransforms();yield return null;
   Assert.AreEqual(PlayerStrings.Get("survival.kit.grip"),Title("GrabWalkie"));
   rig.MoveCameraToWorldLocation(new Vector3(0,1.6f,-7));Physics.SyncTransforms();yield return null;
   Assert.AreEqual("Go UP to Floor 2 — generator room",Title("Fuel"));
   rig.MoveCameraToWorldLocation(new Vector3(0,4.9f,0));Physics.SyncTransforms();yield return null;
   Assert.AreEqual("GRIP red can; tilt into generator tank",Title("Fuel"));
   Assert.AreEqual("Go UP to Floor 4 — radio room",Title("RadioPower"));
   Assert.AreEqual("Go DOWN to Floor 1 — pipe room",Title("HoldValve"));
   Assert.AreEqual("Go UP to Floor 3 — bedroom",Title("Sleep"));
   Call(hud,"ShowEquipmentHint",PlayerStrings.Get("radio.belt"),8f);yield return null;
   var subtitle=(TMPro.TMP_Text)hud.GetType().GetField("subtitle",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(hud);
   Assert.AreEqual(PlayerStrings.Get("radio.belt"),subtitle.text,"The belt hint must be visible when the player takes a walkie.");
   rig.MoveCameraToWorldLocation(new Vector3(0,1.6f,0));Physics.SyncTransforms();yield return null;
   Assert.AreEqual("GRIP and hold the red valve for your partner",Title("HoldValve"));
   rig.MoveCameraToWorldLocation(new Vector3(0,8.2f,0));Physics.SyncTransforms();yield return null;
   Assert.AreEqual("At the bunk, press GRIP to sleep",Title("Sleep"));
  }
  [UnityTest] public IEnumerator FirstWrenchInstructionWaitsForTheHeldToolAtThePipe()
  {
   WatchModeSelection.Selected=KeeperGameMode.Survival;LighthouseKeepers.StormWatch.WatchDayLaunch.RequestedDay=1;
   yield return SceneManager.LoadSceneAsync("LK_Lab_Environment");yield return null;
   var briefing=Find("InWorldBriefing");Call(Get<object>(briefing,"Folder"),"Skip");
   var helper=Find("CrewCompanion");if(helper)((Behaviour)helper).enabled=false;
   var pipe=Find("WatchPipeRepair");Assert.NotNull(pipe);var wrench=(XRGrabInteractable)pipe.GetType().GetField("wrench").GetValue(pipe);
   var radio=Find("HarborRadio");var manager=UnityEngine.Object.FindAnyObjectByType<XRInteractionManager>();
   var hand=new GameObject("Test wrench hand").AddComponent<XRDirectInteractor>();hand.transform.position=Get<Vector3>(pipe,"ActivePosition");
   var collider=hand.gameObject.AddComponent<SphereCollider>();collider.isTrigger=true;collider.radius=.04f;
   wrench.transform.position=hand.transform.position;Physics.SyncTransforms();yield return new WaitForSeconds(.5f);
   Assert.AreEqual(0,Get<int>(radio,"Cue"),"Do not tell the valve holder to use a wrench that no keeper has picked up.");
   hand.transform.position=Get<Vector3>(pipe,"ActivePosition");wrench.transform.position=hand.transform.position;Physics.SyncTransforms();
   manager.SelectEnter((IXRSelectInteractor)hand,(IXRSelectInteractable)wrench);
   for(int i=0;i<120&&Get<int>(radio,"Cue")!=3;i++)yield return null;
   Assert.AreEqual(3,Get<int>(radio,"Cue"),"The recorded wrench tutorial should play when the held wrench reaches the pipe.");
   manager.SelectExit((IXRSelectInteractor)hand,(IXRSelectInteractable)wrench);UnityEngine.Object.Destroy(hand.gameObject);
  }
  [UnityTest] public IEnumerator PoweredRoomsAndBackupHeadlampFollowTheLightsCircuit()
  {
   WatchModeSelection.Selected=KeeperGameMode.Survival;LighthouseKeepers.StormWatch.WatchDayLaunch.RequestedDay=1;
   yield return SceneManager.LoadSceneAsync("LK_Lab_Environment");yield return null;
   var view=Find("WatchDemoController");var briefing=Find("InWorldBriefing");if(briefing)Call(Get<object>(briefing,"Folder"),"Skip");
   var state=Get<object>(view,"State");var lighting=Find("LanternRoomLighting");Assert.NotNull(lighting);var engine=Get<object>(state,"Engine");Call(engine,"Reset",1f,0f,false);yield return null;
   var bulbs=(System.Collections.Generic.List<Renderer>)lighting.GetType().GetField("bulbs",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(lighting);
   Assert.AreEqual(5,bulbs.Count);var block=new MaterialPropertyBlock();bulbs[2].GetPropertyBlock(block);float dark=block.GetColor("_BaseColor").r;
   int lights=UnityEngine.Object.FindObjectsByType<Light>(FindObjectsSortMode.None).Length;
   var roomLight=Get<Light>(lighting,"PoweredRoomLight");Assert.NotNull(roomLight);Assert.False(roomLight.enabled);
   var rig=UnityEngine.Object.FindAnyObjectByType<XROrigin>();var lamps=Find("KeeperHeadlamps");
   var beams=(System.Collections.Generic.IEnumerable<Light>)lamps.GetType().GetProperty("Lights").GetValue(lamps);Light headlamp=null;
   foreach(var beam in beams)if(beam.transform.IsChildOf(rig.Camera.transform))headlamp=beam;
   Assert.NotNull(headlamp);Assert.True(headlamp.enabled,"The headlamp should provide backup light during an outage.");
   Call(engine,"Reset",1f,0f,true);yield return null;
   Assert.True((bool)Call(state,"HasPower",PowerCircuit.Lights));Assert.True(roomLight.enabled);Assert.False(headlamp.enabled);Assert.AreEqual(LightShadows.None,roomLight.shadows);bulbs[2].GetPropertyBlock(block);float powered=block.GetColor("_BaseColor").r;
   Assert.Greater(powered,dark*5,"The powered F2 bulb must visibly brighten.");
   var emergency=Find("EmergencyLighting");Assert.NotNull(emergency);
   var flags=BindingFlags.Instance|BindingFlags.NonPublic;
   var materials=(System.Collections.Generic.List<Material>)emergency.GetType().GetField("materials",flags).GetValue(emergency);
   var rooms=(System.Collections.Generic.List<int>)emergency.GetType().GetField("rooms",flags).GetValue(emergency);
   var proximity=(System.Collections.Generic.List<int>)emergency.GetType().GetField("bulbProximity",flags).GetValue(emergency);
   for(int room=1;room<=4;room++){
    float litSurface=0,farSurface=0;for(int i=0;i<materials.Count;i++)if(rooms[i]==room&&materials[i].HasProperty("_EmissionColor")){float value=materials[i].GetColor("_EmissionColor").maxColorComponent;if(proximity[i]>0)litSurface=Mathf.Max(litSurface,value);else farSurface=Mathf.Max(farSurface,value);}
    Assert.Greater(litSurface,.01f,"Surfaces near the powered Floor "+room+" bulb should be visible.");Assert.Greater(farSurface,.01f,"Walls far from the powered Floor "+room+" bulb should also be visible.");
   }
   rig.MoveCameraToWorldLocation(new Vector3(0,4.9f,1.2f));yield return new WaitForSeconds(2.2f);
   Assert.True(roomLight.enabled,"The Quest light budget must preserve the pooled room light.");Assert.That(roomLight.transform.position.y,Is.EqualTo(5.5f).Within(.01f),"The pooled light follows the local keeper to Floor 2.");
   Assert.AreEqual(lights,UnityEngine.Object.FindObjectsByType<Light>(FindObjectsSortMode.None).Length,"Power restoration must not create additional realtime lights.");
   Call(engine,"Reset",1f,0f,false);yield return null;Assert.False(roomLight.enabled);Assert.True(headlamp.enabled);bulbs[2].GetPropertyBlock(block);
   Assert.That(block.GetColor("_BaseColor").r,Is.EqualTo(dark).Within(.001f));
   for(int i=0;i<materials.Count;i++)if(rooms[i]==2&&materials[i].HasProperty("_EmissionColor"))Assert.Less(materials[i].GetColor("_EmissionColor").maxColorComponent,.001f,"The lift must turn off during blackout.");
  }
  [UnityTest] public IEnumerator WalkieIsReachableAndReturnsToHipAfterEveryRelease()
  {
   WatchModeSelection.Selected=KeeperGameMode.Survival;LighthouseKeepers.StormWatch.WatchDayLaunch.RequestedDay=1;
   yield return SceneManager.LoadSceneAsync("LK_Lab_Environment");yield return null;
   var briefing=Find("InWorldBriefing");if(briefing)Call(Get<object>(briefing,"Folder"),"Skip");
   var radioObject=GameObject.Find("CREW_RADIO_0");Assert.NotNull(radioObject);
   var radio=Find("HandheldCrewRadio");Assert.NotNull(radio);var grab=Get<XRGrabInteractable>(radio,"Grab");var collider=grab.GetComponent<BoxCollider>();
   var manager=UnityEngine.Object.FindAnyObjectByType<XRInteractionManager>();Assert.NotNull(manager);
   var probe=new GameObject("Test Quest near-hand caster");probe.transform.position=grab.transform.position+grab.transform.right*.14f;
   var caster=probe.AddComponent<SphereInteractionCaster>();caster.castOrigin=probe.transform;caster.castRadius=.1f;caster.physicsTriggerInteraction=QueryTriggerInteraction.Ignore;
   yield return null;Physics.SyncTransforms();var hits=new System.Collections.Generic.List<Collider>();caster.TryGetColliderTargets(manager,hits);
   Assert.Contains(collider,hits,"The Quest's near-hand caster must see the enlarged solid pickup volume.");
   var hand=new GameObject("Test radio hand").AddComponent<XRDirectInteractor>();var handCollider=hand.gameObject.AddComponent<SphereCollider>();handCollider.isTrigger=true;handCollider.radius=.04f;
   var kit=Find("ArrivalEquipment");Assert.AreEqual("GrabWalkie",Get<object>(kit,"Step").ToString());
   var helper=Find("CrewCompanion");Assert.NotNull(helper);
   for(int i=0;i<120&&!Get<bool>(helper,"Active");i++)yield return null;
   Assert.True(Get<bool>(helper,"Active"),"Solo play should have a partner.");
   Assert.False(Get<bool>(helper,"ReportActive"),"Owen should not describe a later job while the player is still learning the walkie.");
   var belt=Find("KeeperToolBelt");Assert.NotNull(belt);
   for(int attempt=0;attempt<2;attempt++){
    hand.transform.position=grab.transform.position;yield return null;manager.SelectEnter((IXRSelectInteractor)hand,(IXRSelectInteractable)grab);yield return null;
    Assert.True(grab.isSelected,"Grip should select the walkie.");
    if(attempt==0){for(int i=0;i<8;i++)yield return null;Assert.True(Get<bool>(helper,"ReportActive"),"Owen should explain his job once the walkie is taken.");}
    hand.transform.position+=Vector3.forward;yield return null;manager.SelectExit((IXRSelectInteractor)hand,(IXRSelectInteractable)grab);yield return null;yield return null;
    Assert.True(Get<bool>(radio,"Carried"),"Letting go away from the hip should return the walkie to it.");
    var hip=(Vector3)Call(belt,"Position",ToolBeltSlot.Radio);Assert.Less(Vector3.Distance(grab.transform.position,hip),.04f,"Walkie should follow the hip.");
   }
   Assert.AreNotEqual("GrabWalkie",Get<object>(kit,"Step").ToString(),"The first job should advance after pickup.");
   UnityEngine.Object.Destroy(hand.gameObject);UnityEngine.Object.Destroy(probe);
  }
  [UnityTest] public IEnumerator DutyBriefingCanBeReopenedWithoutPausingTheWatch()
  {
   WatchModeSelection.Selected=KeeperGameMode.Survival;LighthouseKeepers.StormWatch.WatchDayLaunch.RequestedDay=1;
   yield return SceneManager.LoadSceneAsync("LK_Lab_Environment");yield return null;
   var view=Find("WatchDemoController");var briefing=Find("InWorldBriefing");Assert.NotNull(briefing);
   Call(Get<object>(briefing,"Folder"),"Skip");var state=Get<object>(view,"State");Call(state,"EngageWatch");
   var menu=Find("WatchMenu");Assert.NotNull(menu);Call(menu,"Open");yield return null;
   var button=GameObject.Find("ReadDutyBriefing").GetComponent<Button>();Assert.True(button.interactable);
   Assert.That(button.GetComponent<RectTransform>().anchoredPosition.y,Is.EqualTo(10).Within(.01f),"The briefing should be prominent in the main watch menu.");
   button.onClick.Invoke();yield return null;
   Assert.True(Get<bool>(briefing,"IsOpen"));Assert.False(Get<bool>(state,"BriefingHeld"),"Reopening is local and must not pause a crew's watch.");
   double before=Get<double>(state,"Elapsed");Call(state,"Tick",1d);Assert.Greater(Get<double>(state,"Elapsed"),before);
   Call(Get<object>(briefing,"Folder"),"Skip");yield return null;Assert.False(Get<bool>(briefing,"IsOpen"));
  }
  [UnityTest] public IEnumerator FirstDayMovesFromPipeToRadioWithoutAVisitToTheGenerator()
  {
   WatchModeSelection.Selected=KeeperGameMode.Survival;LighthouseKeepers.StormWatch.WatchDayLaunch.RequestedDay=1;
   yield return SceneManager.LoadSceneAsync("LK_Lab_Environment");yield return null;
   var view=Find("WatchDemoController");var state=Get<object>(view,"State");var briefing=Find("InWorldBriefing");Call(Get<object>(briefing,"Folder"),"Skip");
   var engine=Get<object>(state,"Engine");Assert.True(Get<bool>(engine,"Running"));Assert.True((bool)Call(state,"IsDone","STN_GENERATOR"));
   var helper=Find("CrewCompanion");if(helper)((Behaviour)helper).enabled=false;Call(state,"SetScriptedPartner",false);
   var kit=Find("ArrivalEquipment");kit.GetType().GetField("radioTaken",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(kit,true);
   Assert.True((bool)Call(state,"CompleteRepair"));var director=Get<object>(state,"Director");
   for(int i=0;i<120&&Get<object>(director,"First").ToString()!="RadioPower";i++)yield return null;
   Assert.AreEqual("RadioPower",Get<object>(director,"First").ToString(),"After the pipe, the next task is the Floor 4 radio.");
   Assert.True(Get<bool>(engine,"Running"),"The tutorial must not stop the generator.");
  }
  [UnityTest] public IEnumerator CompanionPipeMessageDoesNotFollowThePlayerToTheGenerator()
  {
   WatchModeSelection.Selected=KeeperGameMode.Survival;LighthouseKeepers.StormWatch.WatchDayLaunch.RequestedDay=1;
   yield return SceneManager.LoadSceneAsync("LK_Lab_Environment");yield return null;
   var view=Find("WatchDemoController");var briefing=Find("InWorldBriefing");Call(Get<object>(briefing,"Folder"),"Skip");
   var kit=Find("ArrivalEquipment");kit.GetType().GetField("radioTaken",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(kit,true);
   var helper=Find("CrewCompanion");for(int i=0;i<120&&!Get<bool>(helper,"Active");i++)yield return null;
   Assert.True(Get<bool>(helper,"Active"));Call(helper,"Report","Take the wrench to the pipe.");Assert.True(Get<bool>(helper,"ReportActive"));
   var radio=Find("HarborRadio");Assert.AreEqual("Take the wrench to the pipe.",Get<string>(radio,"LastCaption"));
   Assert.True((bool)Call(Get<object>(view,"State"),"CompleteRepair"));
   for(int i=0;i<120&&Get<bool>(helper,"ReportActive");i++)yield return null;
   Assert.False(Get<bool>(helper,"ReportActive"));Assert.AreNotEqual("Take the wrench to the pipe.",Get<string>(radio,"LastCaption"));
  }
 }
}
