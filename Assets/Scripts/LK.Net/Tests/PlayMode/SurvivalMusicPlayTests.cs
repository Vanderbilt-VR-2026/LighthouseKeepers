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
