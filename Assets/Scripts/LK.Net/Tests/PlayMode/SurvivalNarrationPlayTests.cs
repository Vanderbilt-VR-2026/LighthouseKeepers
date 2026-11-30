using System;
using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using LighthouseKeepers.Core;

namespace LighthouseKeepers.Net.Tests
{
 public sealed class SurvivalNarrationPlayTests
 {
  static object Call(object o,string method,params object[] args)=>o.GetType().GetMethod(method,BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic).Invoke(o,args);
  static T Get<T>(object o,string name)=>(T)o.GetType().GetProperty(name).GetValue(o);
  static Component Find(string type){foreach(var m in UnityEngine.Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))if(m.GetType().Name==type)return m;return null;}
  [UnityTest] public IEnumerator FloodWarningUsesTheRealRecordedVoiceThroughThePa()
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
   for(int i=0;i<120&&Get<int>(radio,"Cue")!=27;i++)yield return null;
   Assert.AreEqual(27,Get<int>(radio,"Cue"));Assert.False(Get<bool>(radio,"CaptionsOnly"));
   var intercom=radio.GetType().GetField("intercom",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(radio);
   Assert.NotNull(intercom,"The normal world-space PA should be present.");
   var sources=(AudioSource[])intercom.GetType().GetField("voice",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(intercom);
   yield return new WaitForSecondsRealtime(.4f);
   bool playing=false;foreach(var source in sources)playing|=source.clip&&source.clip.name=="keeper_water_knee"&&source.isPlaying;
   Assert.True(playing,"The recorded water warning must actually play from the PA, not just update a subtitle.");
   Assert.AreEqual("Water's at your knees, keeper.",Get<string>(radio,"Subtitle"));
   Assert.AreEqual(-7f,KeeperAudioMix.MusicSpeechDuck(false,true));
  }
 }
}
