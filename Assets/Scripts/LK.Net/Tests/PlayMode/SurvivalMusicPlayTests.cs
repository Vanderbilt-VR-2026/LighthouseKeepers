using System;
using System.Collections;
using System.Reflection;
using LighthouseKeepers.Core;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace LighthouseKeepers.Net.Tests
{
 public sealed class SurvivalMusicPlayTests
 {
  static MonoBehaviour Find(string name){foreach(var x in UnityEngine.Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))if(x.GetType().Name==name)return x;return null;}
  static object Get(object x,string name)=>x.GetType().GetProperty(name).GetValue(x);
  static object Call(object x,string name,params object[] args)=>x.GetType().GetMethod(name,BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic).Invoke(x,args);

  [UnityTest] public IEnumerator AetherResumesAndPressureUsesTheNewTrackWithoutRestarting()
  {
#if UNITY_EDITOR
   UnityEditor.EditorUtility.audioMasterMute=true;
#endif
   var previous=WatchModeSelection.Selected;int previousDay=LighthouseKeepers.StormWatch.WatchDayLaunch.RequestedDay;
   try{
    WatchModeSelection.Selected=KeeperGameMode.Survival;LighthouseKeepers.StormWatch.WatchDayLaunch.RequestedDay=1;
    yield return SceneManager.LoadSceneAsync("LK_Lab_Environment");yield return new WaitForSeconds(.3f);
    var music=Find("AdaptiveMusic");Assert.AreEqual("calm-watch",Get(music,"MainClip"));
    var flags=BindingFlags.Instance|BindingFlags.NonPublic;var type=music.GetType();
    var clips=(AudioClip[])type.GetField("clips",flags).GetValue(music);
    Assert.AreEqual("pressure",clips[1].name);Assert.AreSame(clips[1],clips[2]);
    Assert.Greater(clips[0].length,500);Assert.AreEqual(AudioClipLoadType.Streaming,clips[0].loadType);
    var choose=type.GetMethod("ChooseSurvival");
    Assert.AreEqual(0,choose.Invoke(null,new object[]{.2f,false,false,.58f,.80f}));
    Assert.AreEqual(1,choose.Invoke(null,new object[]{.2f,true,false,.58f,.80f}));
    Assert.AreEqual(2,choose.Invoke(null,new object[]{.85f,false,false,.58f,.80f}));
    Assert.False((bool)Call(music,"RequestAccent",0d),"The horror trailer accent must not leak into Survival.");
    var deck=(AudioSource[])type.GetField("deck",flags).GetValue(music);
    Call(music,"Transition",0,0d,0f);yield return new WaitForSeconds(.3f);
    int active=(int)type.GetField("active",flags).GetValue(music);deck[active].time=70;
    Call(music,"Transition",1,0d,0f);yield return null;
    Assert.Greater((float)type.GetField("calmCursor",flags).GetValue(music),69,"Keep the position in the calm song.");
    active=(int)type.GetField("active",flags).GetValue(music);
    Assert.That(deck[active].time,Is.InRange(30f,31f),"Pressure enters at the requested 30-second cue.");
    type.GetField("fadeAge",flags).SetValue(music,4f);float cursor=deck[active].time;
    Call(music,"Transition",2,0d,0f);yield return null;
    Assert.AreEqual(active,(int)type.GetField("active",flags).GetValue(music));
    Assert.GreaterOrEqual((float)type.GetField("fadeAge",flags).GetValue(music),4f,"Pressure to crisis keeps the same playing deck, without a second fade to silence.");
    Assert.GreaterOrEqual(deck[active].time,cursor);
    Call(music,"Transition",0,0d,0f);yield return null;
    active=(int)type.GetField("active",flags).GetValue(music);Assert.Greater(deck[active].time,69,"Resume after the danger, instead of repeating the intro.");
   }finally{WatchModeSelection.Selected=previous;LighthouseKeepers.StormWatch.WatchDayLaunch.RequestedDay=previousDay;}
  }
  [UnityTest] public IEnumerator SurvivalScoreKeepsPlayingAcrossTheOldSilenceWindowAndRecoversAStoppedDeck()
  {
#if UNITY_EDITOR
   UnityEditor.EditorUtility.audioMasterMute=true;
#endif
   var previous=WatchModeSelection.Selected;int previousDay=LighthouseKeepers.StormWatch.WatchDayLaunch.RequestedDay;
   try{
    WatchModeSelection.Selected=KeeperGameMode.Survival;LighthouseKeepers.StormWatch.WatchDayLaunch.RequestedDay=1;
    yield return SceneManager.LoadSceneAsync("LK_Lab_Environment");yield return null;
    var briefing=Find("InWorldBriefing");if(briefing)Call(Get(briefing,"Folder"),"Skip");
    var watch=Find("WatchDemoController");var state=Get(watch,"State");Call(state,"HoldBriefing",false);Call(state,"EngageWatch");Call(state,"Tick",150d);
    var music=Find("AdaptiveMusic");Assert.NotNull(music);var type=music.GetType();var flags=BindingFlags.Instance|BindingFlags.NonPublic;
    // Model a low-tension moment in the exact window that used to fade to zero.
    type.GetField("mode",flags).SetValue(music,1);type.GetField("restGain",flags).SetValue(music,1f);
    Assert.True((bool)type.GetMethod("StormRest").Invoke(null,new object[]{1,150d,1}));
    yield return new WaitForSeconds(2.2f);
    Assert.Greater((float)type.GetField("restGain",flags).GetValue(music),.99f,"Survival must not deliberately fade the score to silence.");
    var deck=(AudioSource[])type.GetField("deck",flags).GetValue(music);var active=(int)type.GetField("active",flags).GetValue(music);
    Assert.True(deck[active].isPlaying);Assert.Greater(deck[active].volume,0f);Assert.That(deck[active].priority,Is.LessThan(90),"Music remains ahead of routine world sounds at the real-voice limit.");
    deck[active].Stop();yield return null;Assert.True(deck[active].isPlaying,"An unexpectedly stopped music source should recover.");
   }finally{WatchModeSelection.Selected=previous;LighthouseKeepers.StormWatch.WatchDayLaunch.RequestedDay=previousDay;}
  }
 }
}
