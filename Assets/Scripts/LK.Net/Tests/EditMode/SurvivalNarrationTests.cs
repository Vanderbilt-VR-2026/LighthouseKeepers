using System;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using LighthouseKeepers.Core;

namespace LighthouseKeepers.Net.Tests
{
 public sealed class SurvivalNarrationTests
 {
  const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
  static Type T(string name)=>Type.GetType("LighthouseKeepers.WatchDemo."+name+", Assembly-CSharp",true);
  static object Call(object target,string name,params object[] args)=>target.GetType().GetMethod(name,BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic).Invoke(target,args);
  static V Get<V>(object target,string name)=>(V)target.GetType().GetProperty(name).GetValue(target);
  static void Field(object target,string name,object value)=>target.GetType().GetField(name,Private).SetValue(target,value);
  bool priorTypedOnly;GameObject hostRoot,guestRoot;Component hostRadio,guestRadio;object host,guest;AudioClip noise;
  object NewState(KeeperGameMode mode)
  {
   var catalog=Resources.Load("M3Campaign");var days=catalog.GetType().GetField("nights").GetValue(catalog);
   return Activator.CreateInstance(T("WatchState"),days,2,Resources.Load("S4Tuning"),Resources.Load("S4M2Tuning"),Resources.Load("ImmersionTuning"),mode);
  }
  Component Rig(string name,object state,out GameObject root)
  {
   root=new GameObject(name);var watch=root.AddComponent(T("WatchDemoController"));Field(watch,"state",state);
   var radioObject=new GameObject("narration");radioObject.transform.SetParent(root.transform);
   var radio=radioObject.AddComponent(T("HarborRadio"));Field(radio,"watch",watch);Field(radio,"catalog",Resources.Load("HarborRadioLines"));
   foreach(string field in new[]{"wall","belt","wallNoise","beltNoise"})
   {var go=new GameObject(field);go.transform.SetParent(root.transform);var source=go.AddComponent<AudioSource>();source.playOnAwake=false;if(field.Contains("Noise"))source.clip=noise;Field(radio,field,source);}
   Call(radio,"InitializeSituationalLines");return radio;
  }
  [SetUp] public void Setup()
  {
   priorTypedOnly=AudioPassSettings.Current.survivalTypedOnly;AudioPassSettings.Current.survivalTypedOnly=false; // Legacy recordings are opt-in.
   EditorUtility.audioMasterMute=true;noise=AudioClip.Create("muted test noise",2400,1,24000,false);
   host=NewState(KeeperGameMode.Survival);guest=NewState(KeeperGameMode.Survival);Call(guest,"SetRemoteReplica",true);
   hostRadio=Rig("host",host,out hostRoot);guestRadio=Rig("guest",guest,out guestRoot);
  }
  [TearDown] public void Cleanup()
  {
   AudioPassSettings.Current.survivalTypedOnly=priorTypedOnly;
   foreach(var radio in new[]{hostRadio,guestRadio})if(radio)Field(radio,"belt",null);
   if(hostRoot)UnityEngine.Object.DestroyImmediate(hostRoot);if(guestRoot)UnityEngine.Object.DestroyImmediate(guestRoot);
   if(noise)UnityEngine.Object.DestroyImmediate(noise);Call(host,"DisposeSurvival");Call(guest,"DisposeSurvival");
  }
  [Test] public void SurvivalUsesOnlyAvailableRecordedCuesWhileCampaignStaysCaptionOnly()
  {
   var catalog=Resources.Load<ScriptableObject>("HarborRadioLines");var cat=catalog.GetType();var policy=T("HarborRadio").GetMethod("SurvivalRecordedCue");
   foreach(int cue in new[]{3,12,16,18,20,27,29,83,91,96}){
    Assert.True((bool)policy.Invoke(null,new object[]{cue}),cue.ToString());
    Assert.NotNull(cat.GetMethod("Line").Invoke(catalog,new object[]{cue}),"Missing recorded clip "+cue);
    Assert.IsNotEmpty((string)cat.GetMethod("RecordedCaption").Invoke(catalog,new object[]{cue}));
   }
   foreach(int cue in new[]{1,2,4,8,21,22,30,31,32,35,44,78,80,82,84,85,86,90,94,95,97,98,99,100,101,200})
    Assert.False((bool)policy.Invoke(null,new object[]{cue}),"Outdated, misleading, or synthesized cue "+cue);
   Assert.False(Get<bool>(hostRadio,"CaptionsOnly"));
   var campaign=NewState(KeeperGameMode.Campaign);var watch=hostRoot.GetComponent(T("WatchDemoController"));Field(watch,"state",campaign);
   try{Assert.True(Get<bool>(hostRadio,"CaptionsOnly"));}finally{Field(watch,"state",host);Call(campaign,"DisposeSurvival");}
   Assert.AreEqual(-7f,KeeperAudioMix.MusicSpeechDuck(false,true),"Music is ducked, never muted, during radio speech.");
  }
  [Test] public void FloodWarningReplicatesRecordedClipAndNewWatchClearsTheGuest()
  {
   Call(hostRadio,"UpdateSurvival");Call(host,"ObserveWater",0d,.30f);Call(hostRadio,"UpdateSurvival");
   Assert.AreEqual(27,Get<int>(hostRadio,"Cue"));Assert.Greater(Get<int>(hostRadio,"Serial"),0);
   var catalog=Resources.Load<ScriptableObject>("HarborRadioLines");string caption=(string)catCall(catalog,"RecordedCaption",27);
   Assert.AreEqual(caption,Get<string>(hostRadio,"Subtitle"));
   var snapshot=Call(host,"Capture",.30f);Call(hostRadio,"Capture",snapshot);
   Assert.True((bool)Call(guest,"ApplyRemote",snapshot));Call(guestRadio,"Apply",snapshot);
   Assert.AreEqual(27,Get<int>(guestRadio,"Cue"));Assert.AreEqual(caption,Get<string>(guestRadio,"Subtitle"));
   var hostWall=(AudioSource)hostRadio.GetType().GetField("wall",Private).GetValue(hostRadio);
   var guestWall=(AudioSource)guestRadio.GetType().GetField("wall",Private).GetValue(guestRadio);
   Assert.AreSame(catCall(catalog,"Line",27),hostWall.clip);Assert.AreSame(hostWall.clip,guestWall.clip);
   Call(hostRadio,"ResetNight");snapshot=Call(host,"Capture",.30f);Call(hostRadio,"Capture",snapshot);Call(guestRadio,"Apply",snapshot);
   Assert.AreEqual(0,Get<int>(guestRadio,"Cue"),"Do not replay a previous watch's subtitle at age zero.");
  }
  static object catCall(object catalog,string name,int cue)=>catalog.GetType().GetMethod(name).Invoke(catalog,new object[]{cue});
  [Test] public void WrongCodeHintIsDiscardedWhenTheCodeIsCorrectedBeforeItCanPlay()
  {
   Call(hostRadio,"UpdateSurvival");Call(host,"ObserveWater",0d,.30f);Call(hostRadio,"UpdateSurvival");Assert.AreEqual(27,Get<int>(hostRadio,"Cue"));
   var radio=Get<object>(host,"Radio");Call(radio,"SetPower",true);Assert.True((bool)Call(radio,"ToggleMain"));
   Call(radio,"Tune",Get<float>(radio,"TargetMHz"));Call(radio,"Tick",5d,true);
   int first=(int)Call(radio,"CodeSymbol",0);Assert.AreEqual(0,Call(radio,"PressCode",(first+1)%4));Call(hostRadio,"UpdateSurvival");
   var pending=(System.Collections.IList)hostRadio.GetType().GetField("pending",Private).GetValue(hostRadio);Assert.True(pending.Contains(91));
   for(int i=0;i<Get<int>(radio,"CodeLength");i++)Assert.AreEqual(1,Call(radio,"PressCode",Call(radio,"CodeSymbol",i)));
   Call(hostRadio,"UpdateSurvival");Assert.False(pending.Contains(91));Assert.AreEqual(27,Get<int>(hostRadio,"Cue"));
  }
 }
}
