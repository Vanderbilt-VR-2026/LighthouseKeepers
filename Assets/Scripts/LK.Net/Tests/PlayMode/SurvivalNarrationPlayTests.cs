using System;
using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using LighthouseKeepers.Core;
using Unity.XR.CoreUtils;

namespace LighthouseKeepers.Net.Tests
{
 public sealed class SurvivalNarrationPlayTests
 {
  bool hadBriefing;int priorBriefing;KeeperGameMode priorMode;
  static object Call(object o,string method,params object[] args)=>o.GetType().GetMethod(method,BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic).Invoke(o,args);
  static T Get<T>(object o,string name)=>(T)o.GetType().GetProperty(name).GetValue(o);
  static Component Find(string type){foreach(var m in UnityEngine.Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))if(m.GetType().Name==type)return m;return null;}
  [UnitySetUp] public IEnumerator Setup(){
#if UNITY_EDITOR
   UnityEditor.EditorUtility.audioMasterMute=true;
#endif
   hadBriefing=PlayerPrefs.HasKey(CrewBriefing.Preference);priorBriefing=PlayerPrefs.GetInt(CrewBriefing.Preference);priorMode=WatchModeSelection.Selected;yield return null;
  }
  [UnityTearDown] public IEnumerator Cleanup(){if(hadBriefing)PlayerPrefs.SetInt(CrewBriefing.Preference,priorBriefing);else PlayerPrefs.DeleteKey(CrewBriefing.Preference);PlayerPrefs.Save();WatchModeSelection.Selected=priorMode;LighthouseKeepers.StormWatch.WatchDayLaunch.RequestedDay=1;yield return null;}
  [UnityTest] public IEnumerator FloodWarningStaysVisibleWithoutOldNarration()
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
   Assert.GreaterOrEqual(Get<float>(state,"WaterDanger"),.5f);Assert.AreEqual(0,Get<int>(radio,"Cue"));Assert.True(Get<bool>(radio,"CaptionsOnly"));
   var intercom=radio.GetType().GetField("intercom",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(radio);
   Assert.NotNull(intercom,"The normal world-space PA should be present.");
   var sources=(AudioSource[])intercom.GetType().GetField("voice",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(intercom);
   yield return new WaitForSecondsRealtime(.4f);
   foreach(var source in sources)Assert.False(source.isPlaying,"Survival should not play old Harbor Master recordings.");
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
   foreach(var text in new[]{PlayerStrings.Get("survival.kit.walk"),PlayerStrings.Get("survival.kit.grip"),"Go UP to Floor 2 — generator room","Go DOWN to Floor 1 — pipe room","GRIP and hold the red valve for your partner","HOLD GRIP on START ASSIST while partner pulls","At the bunk, press GRIP to sleep"}){
    task.text=text;task.maxVisibleCharacters=int.MaxValue;task.ForceMeshUpdate();
    Assert.False(task.isTextTruncated,"Objective must fit: "+text);Assert.LessOrEqual(task.textInfo.lineCount,2,"Objective must use at most two lines: "+text);
   }
   var kit=Find("ArrivalEquipment");var target=Get<Transform>(kit,"Target");Assert.NotNull(target);
   rig.MoveCameraToWorldLocation(new Vector3(target.position.x+1.5f,1.6f,target.position.z));Physics.SyncTransforms();yield return null;
   Assert.AreEqual(PlayerStrings.Get("survival.kit.walk"),Title("GrabWalkie"));
   rig.MoveCameraToWorldLocation(new Vector3(target.position.x+.5f,1.6f,target.position.z));Physics.SyncTransforms();yield return null;
   Assert.AreEqual(PlayerStrings.Get("survival.kit.grip"),Title("GrabWalkie"));
   rig.MoveCameraToWorldLocation(new Vector3(0,1.6f,-7));Physics.SyncTransforms();yield return null;
   Assert.AreEqual("Go UP to Floor 2 — generator room",Title("Fuel"));
   rig.MoveCameraToWorldLocation(new Vector3(0,4.9f,0));Physics.SyncTransforms();yield return null;
   Assert.AreEqual("GRIP red can; tilt into generator tank",Title("Fuel"));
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
  [UnityTest] public IEnumerator PoweredBulbsBrightenAndReturnToBlackoutWithoutNewLights()
  {
   WatchModeSelection.Selected=KeeperGameMode.Survival;LighthouseKeepers.StormWatch.WatchDayLaunch.RequestedDay=1;
   yield return SceneManager.LoadSceneAsync("LK_Lab_Environment");yield return null;
   var view=Find("WatchDemoController");var briefing=Find("InWorldBriefing");if(briefing)Call(Get<object>(briefing,"Folder"),"Skip");
   var state=Get<object>(view,"State");var lighting=Find("LanternRoomLighting");Assert.NotNull(lighting);yield return null;
   var bulbs=(System.Collections.Generic.List<Renderer>)lighting.GetType().GetField("bulbs",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(lighting);
   Assert.AreEqual(5,bulbs.Count);var block=new MaterialPropertyBlock();bulbs[2].GetPropertyBlock(block);float dark=block.GetColor("_BaseColor").r;
   int lights=UnityEngine.Object.FindObjectsByType<Light>(FindObjectsSortMode.None).Length;
   var engine=Get<object>(state,"Engine");Call(engine,"Reset",1f,0f,true);yield return null;
   Assert.True((bool)Call(state,"HasPower",PowerCircuit.Lights));bulbs[2].GetPropertyBlock(block);float powered=block.GetColor("_BaseColor").r;
   Assert.Greater(powered,dark*5,"The powered F2 bulb must visibly brighten.");
   var emergency=Find("EmergencyLighting");Assert.NotNull(emergency);
   var flags=BindingFlags.Instance|BindingFlags.NonPublic;
   var materials=(System.Collections.Generic.List<Material>)emergency.GetType().GetField("materials",flags).GetValue(emergency);
   var rooms=(System.Collections.Generic.List<int>)emergency.GetType().GetField("rooms",flags).GetValue(emergency);
   var proximity=(System.Collections.Generic.List<int>)emergency.GetType().GetField("bulbProximity",flags).GetValue(emergency);
   for(int room=1;room<=4;room++){
    float litSurface=0;for(int i=0;i<materials.Count;i++)if(rooms[i]==room&&proximity[i]>0&&materials[i].HasProperty("_EmissionColor"))litSurface=Mathf.Max(litSurface,materials[i].GetColor("_EmissionColor").maxColorComponent);
    Assert.Greater(litSurface,.001f,"Surfaces near the powered Floor "+room+" bulb should receive a visible lift.");
   }
   Assert.AreEqual(lights,UnityEngine.Object.FindObjectsByType<Light>(FindObjectsSortMode.None).Length,"Power restoration must not create additional realtime lights.");
   Call(engine,"Reset",1f,0f,false);yield return null;bulbs[2].GetPropertyBlock(block);
   Assert.That(block.GetColor("_BaseColor").r,Is.EqualTo(dark).Within(.001f));
   for(int i=0;i<materials.Count;i++)if(rooms[i]==2&&materials[i].HasProperty("_EmissionColor"))Assert.Less(materials[i].GetColor("_EmissionColor").maxColorComponent,.001f,"The lift must turn off during blackout.");
  }
 }
}
