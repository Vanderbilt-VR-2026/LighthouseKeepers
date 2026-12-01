using System;using System.Reflection;using NUnit.Framework;using UnityEngine;
namespace LighthouseKeepers.Net.Tests {
 public sealed class ObjectiveRecallTests {
  static Type T(string n)=>Type.GetType("LighthouseKeepers.WatchDemo."+n+", Assembly-CSharp",true);
  [Test] public void HeightStaysBelowEyeLineAndPersistsWithoutChangingHead() {
   var t=T("ObjectiveHudSettings");var height=t.GetProperty("Height");float old=(float)height.GetValue(null);
   try {foreach(float input in new[]{-30f,-13.5f,0f}) {height.SetValue(null,input);float actual=(float)height.GetValue(null);Assert.AreEqual(Mathf.Clamp(input,-20,-5),actual);Assert.AreEqual(actual,PlayerPrefs.GetFloat("LK.Objective.Height"));
    var q=(Quaternion)t.GetMethod("Facing").Invoke(null,new object[]{Quaternion.identity});var f=q*Vector3.forward;Assert.That(Mathf.Asin(f.y)*Mathf.Rad2Deg,Is.EqualTo(actual).Within(.01));Assert.That(f.x,Is.EqualTo(0).Within(.001));}}
   finally{height.SetValue(null,old);}
  }
  [Test] public void TapShowsImmediatelyHoldExtendsAndOnlyDoubleTapReplays() {
   var t=T("ObjectiveRecallState");var o=Activator.CreateInstance(t);var input=t.GetMethod("Input");var visible=t.GetMethod("Visible");
   Assert.AreEqual(1,input.Invoke(o,new object[]{true,10f}));Assert.True((bool)visible.Invoke(o,new object[]{10f}));
   Assert.AreEqual(0,input.Invoke(o,new object[]{false,10.1f}));Assert.AreEqual(2,input.Invoke(o,new object[]{true,10.2f}));
   Assert.AreEqual(0,input.Invoke(o,new object[]{true,18f}));Assert.True((bool)visible.Invoke(o,new object[]{18f}));
   input.Invoke(o,new object[]{false,19f});Assert.True((bool)visible.Invoke(o,new object[]{23.9f}));Assert.False((bool)visible.Invoke(o,new object[]{24.1f}));
   Assert.AreEqual(1,input.Invoke(o,new object[]{true,25f}));
  }
  [Test] public void NewObjectivesTypeOncePerPlayerAndWaitUntilVisible() {
   var t=T("ObjectiveTypewriter");var a=Activator.CreateInstance(t);var b=Activator.CreateInstance(t);
   var begin=t.GetMethod("Begin");var advance=t.GetMethod("Advance");var visible=t.GetProperty("Visible");
   begin.Invoke(a,new object[]{"Turn the wheel toward the ship"});
   Assert.AreEqual(0,visible.GetValue(a));
   advance.Invoke(a,new object[]{5f,false});Assert.AreEqual(0,visible.GetValue(a),"A briefing or menu must not consume the reveal.");
   advance.Invoke(a,new object[]{.2f,true});Assert.That((int)visible.GetValue(a),Is.GreaterThan(0).And.LessThan(30));
   advance.Invoke(a,new object[]{5f,true});Assert.AreEqual(30,visible.GetValue(a));
   begin.Invoke(a,new object[]{"Turn the wheel toward the ship"});Assert.AreEqual(30,visible.GetValue(a),"A repeat is immediately readable.");
   begin.Invoke(b,new object[]{"Turn the wheel toward the ship"});Assert.AreEqual(0,visible.GetValue(b),"One keeper's history does not affect another.");
   begin.Invoke(a,new object[]{"Grip the valve"});Assert.AreEqual(0,visible.GetValue(a));
   t.GetMethod("RevealImmediately").Invoke(a,null);Assert.AreEqual(14,visible.GetValue(a),"B recall must never wait for typing.");
   begin.Invoke(a,new object[]{"Grip the valve"});Assert.AreEqual(14,visible.GetValue(a));
  }
  [Test] public void HistoryKeepsThreeMostRecentHostLines() {
   var t=T("HarborRecallHistory");var o=Activator.CreateInstance(t);foreach(int cue in new[]{1,7,3,5})t.GetMethod("Remember").Invoke(o,new object[]{cue});
   CollectionAssert.AreEqual(new[]{5,3,7},(System.Collections.IEnumerable)t.GetProperty("Cues").GetValue(o));Assert.AreEqual(5,t.GetProperty("Latest").GetValue(o));
  }
  [Test] public void ReminderPersistsUntilActualBUseEvenOnPreviouslyTaughtInstalls() {
   const string key="LK.Objective.BUsed.v2";int old=PlayerPrefs.GetInt(key,0),legacy=PlayerPrefs.GetInt("LK.Objective.BTaught",0);var hud=T("ObjectiveHud");var due=hud.GetMethod("RecallTeachingDue");
   try {PlayerPrefs.SetInt(key,0);PlayerPrefs.SetInt("LK.Objective.BTaught",1);
    Assert.True((bool)due.Invoke(null,new object[]{1,int.MinValue,2}),"Arrival teaches B even if the old flash was missed");
    Assert.True((bool)due.Invoke(null,new object[]{2,2,3}));Assert.True((bool)due.Invoke(null,new object[]{5,3,4}));
    Assert.False((bool)due.Invoke(null,new object[]{1,2,2}),"An unchanged objective must not repeat the hint");
    hud.GetMethod("AcknowledgeRecallButton").Invoke(null,null);
    Assert.False((bool)due.Invoke(null,new object[]{1,2,3}));Assert.False((bool)due.Invoke(null,new object[]{5,3,4}));
   } finally {PlayerPrefs.SetInt(key,old);PlayerPrefs.SetInt("LK.Objective.BTaught",legacy);}
  }
  [Test] public void IdleRecallRemindersRespectSpacingAndBlockedPresentation() {
   var method=T("ObjectiveHud").GetMethod("IdleRecallReminderDue");
   bool Due(float now,float next,float changed,bool blocked)=>(bool)method.Invoke(null,new object[]{now,next,changed,blocked});
   Assert.False(Due(59,60,0,false));Assert.True(Due(60,60,0,false));
   Assert.False(Due(150,150,125,false),"A recently changed objective should not immediately nag.");
   Assert.False(Due(150,150,0,true),"A briefing, loss, or sleep must not reveal a reminder.");
   Assert.True(Due(150,150,0,false));Assert.False(Due(float.NaN,150,0,false));
  }
  [Test] public void SurvivalDirectionsLeadWithTheCorrectFloorAndStopAtTheLanding() {
   var hud=T("ObjectiveHud");var step=T("KeeperStep");var travel=hud.GetMethod("SurvivalTravel");
   string Travel(string job,int target,int here)=>(string)travel.Invoke(null,new[]{Enum.Parse(step,job),(object)target,here});
   Assert.AreEqual("Go UP to Floor 2 — generator room",Travel("Fuel",2,0));
   Assert.AreEqual("Go UP to Floor 2 — generator room",Travel("HoldStarterAssist",2,1));
   Assert.AreEqual("Go DOWN to Floor 1 — pipe room",Travel("HoldValve",1,2));
   Assert.AreEqual("Go DOWN to Floor 1 — pipe room",Travel("TightenBolt",1,4));
   Assert.AreEqual("Go UP to Floor 3 — bedroom",Travel("Sleep",3,1));
   Assert.AreEqual("Go UP to Floor 4 — beacon outside",Travel("KeepLight",4,2));
   Assert.AreEqual("Go to the House — telegram",Travel("ReadCode",0,4));
   Assert.AreEqual("Go to the House — wrench",Travel("GrabWrench",0,1));
   Assert.AreEqual("",Travel("HoldValve",1,1),"Show the action when the player has reached the correct floor.");
   Assert.AreEqual("",Travel("ReadyShip",-1,1),"A portable walkie has no invented destination.");
   var floor=hud.GetMethod("NavigationFloor");int Floor(Vector3 feet)=>(int)floor.Invoke(null,new object[]{feet});
   Assert.AreEqual(0,Floor(new Vector3(0,0,-7)));Assert.AreEqual(1,Floor(Vector3.zero));
   Assert.AreEqual(1,Floor(new Vector3(0,2.8f,0)),"The next floor should not appear halfway up the stairs.");
   Assert.AreEqual(2,Floor(new Vector3(0,3.3f,0)));Assert.AreEqual(3,Floor(new Vector3(0,6.6f,0)));Assert.AreEqual(4,Floor(new Vector3(0,9.9f,0)));
  }
  [Test] public void WalkieGuidanceChangesNearTheBenchWithoutFlickeringAtTheBoundary(){
   var m=T("ObjectiveHud").GetMethod("WalkieWithinReach");bool Near(bool wasNear,float distance)=>(bool)m.Invoke(null,new object[]{wasNear,distance});
   Assert.False(Near(false,1.4f));Assert.True(Near(false,.8f));Assert.True(Near(true,1.1f));Assert.False(Near(true,1.4f));
   StringAssert.Contains("LEFT stick",LighthouseKeepers.Core.PlayerStrings.Get("survival.kit.walk"));
   StringAssert.Contains("SIDE GRIP",LighthouseKeepers.Core.PlayerStrings.Get("survival.kit.grip"));
  }
  [Test] public void OwenGuidanceFollowsHisFloorAndPortableWalkieHasNoInventedFloor() {
   var root=new GameObject("Companion objective fixture");var actor=new GameObject("Owen fixture");
   var watch=root.AddComponent(T("WatchDemoController"));var companion=root.AddComponent(T("CrewCompanion"));
   var actorField=companion.GetType().GetField("actor",BindingFlags.Instance|BindingFlags.NonPublic);actorField.SetValue(companion,actor);
   try {
    var step=T("KeeperStep");var follow=Enum.Parse(step,"HelpPartner");var portable=Enum.Parse(step,"ReadyShip");
    var floor=watch.GetType().GetMethod("InstructionFloor");
    foreach(var sample in new[]{(new Vector3(0,0,-6),0),(Vector3.zero,1),(new Vector3(0,3.3f,0),2),(new Vector3(0,6.6f,0),3),(new Vector3(0,9.9f,0),4)}){
     actor.transform.position=sample.Item1;Assert.AreEqual(sample.Item2,floor.Invoke(watch,new[]{follow}));
    }
    Assert.AreEqual(-1,floor.Invoke(watch,new[]{portable}));
    var director=T("ObjectiveDirector");Assert.IsNotEmpty((string)director.GetMethod("Location").Invoke(null,new[]{follow}));
    Assert.IsNotEmpty((string)director.GetMethod("Location").Invoke(null,new[]{portable}));
    Assert.AreEqual("Your walkie",T("ObjectiveHud").GetMethod("LocationLine").Invoke(null,new object[]{"Your walkie",-1,2}));
    var guide=root.AddComponent(T("DirectorPresentation"));guide.GetType().GetField("watch",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(guide,watch);
    Assert.AreSame(actor.transform,guide.GetType().GetMethod("Target").Invoke(guide,new[]{follow}));
    actor.SetActive(false);Assert.AreEqual(-1,floor.Invoke(watch,new[]{follow}));
   }finally{actorField.SetValue(companion,null);UnityEngine.Object.DestroyImmediate(actor);UnityEngine.Object.DestroyImmediate(root);}
  }
 }
}
