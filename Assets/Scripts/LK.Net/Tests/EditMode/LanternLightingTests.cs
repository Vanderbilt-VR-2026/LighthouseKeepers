using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using LighthouseKeepers.Core.Progression;
using LighthouseKeepers.Core;
using LighthouseKeepers.Lobby;
namespace LighthouseKeepers.Net.Tests
{
 public sealed class LanternLightingTests
 {
  readonly List<object> watches=new();
  static Type T(string n)=>Type.GetType("LighthouseKeepers.WatchDemo."+n+", Assembly-CSharp",true);
  static object Call(object o,string n,params object[] a)=>o.GetType().GetMethod(n).Invoke(o,a);
  static V Get<V>(object o,string n)=>(V)o.GetType().GetProperty(n).GetValue(o);
  object New(int day,KeeperGameMode mode){var c=Resources.Load("M3Campaign");var s=Activator.CreateInstance(T("WatchState"),c.GetType().GetField("nights").GetValue(c),day,Resources.Load("S4Tuning"),Resources.Load("S4M2Tuning"),Resources.Load("ImmersionTuning"),mode);watches.Add(s);return s;}
  [TearDown]public void Cleanup(){foreach(var s in watches)Call(s,"DisposeSurvival");watches.Clear();}
  [TestCase(KeeperGameMode.Campaign)][TestCase(KeeperGameMode.Survival)]
  public void EveryNightEquipsBothBackupHeadlampsAndReplicasKeepThem(KeeperGameMode mode){
   for(int day=1;day<=5;day++){
    var host=New(day,mode);var lamps=Get<LanternState>(host,"Lanterns");Assert.NotNull(lamps);Assert.True(lamps.UnlimitedOil);Assert.True(lamps.FocusOnly);
    Assert.AreEqual(LanternWick.High,lamps.Wick(0));Assert.AreEqual(LanternWick.High,lamps.Wick(1));
    Assert.False((bool)Call(host,"CycleLantern",0));lamps.Tick(3600);Assert.AreEqual(1,lamps.Oil(0));
    var guest=New(day,mode);Call(guest,"SetRemoteReplica",true);Assert.True((bool)Call(guest,"ApplyRemote",Call(host,"Capture",.1f)));
    var remote=Get<LanternState>(guest,"Lanterns");Assert.True(remote.UnlimitedOil);Assert.AreEqual(LanternWick.High,remote.Wick(0));Assert.False(remote.Cycle(0));
   }
  }
  [Test]public void BackupBulbsStayOnUpperBulbsRequireMainsAndPatternNeverStrobes(){
   var t=T("LanternRoomLighting");var power=t.GetMethod("Powered");var pulse=t.GetMethod("Filament");
   for(int room=0;room<5;room++){
    Assert.AreEqual(room<=1,power.Invoke(null,new object[]{room,false}));Assert.True((bool)power.Invoke(null,new object[]{room,true}));
    float previous=(float)pulse.Invoke(null,new object[]{0f,room});
    for(int i=1;i<6000;i++){float v=(float)pulse.Invoke(null,new object[]{i*.01f,room});Assert.That(v,Is.InRange(room==0?.6f:room<=2?.28f:.06f,1));Assert.Less(Mathf.Abs(v-previous),.15f,"Soft edges, no square flashes");previous=v;}
   }
  }
  [Test]public void SurvivalPoweredBulbsStayBrighterWithoutChangingBlackoutOrCampaignPatterns(){
   var t=T("LanternRoomLighting");var old=t.GetMethod("Filament");var brighter=t.GetMethod("SurvivalFilament");
   var tuning=Resources.Load("SurvivalTuning");float minimum=(float)tuning.GetType().GetField("poweredBulbMinimum").GetValue(tuning);
   Assert.That(minimum,Is.InRange(.5f,.9f));
   for(int room=1;room<=4;room++)for(int i=0;i<1000;i++){
    float time=i*.03f;float original=(float)old.Invoke(null,new object[]{time,room});float value=(float)brighter.Invoke(null,new object[]{time,room,minimum});
    Assert.GreaterOrEqual(value,minimum-.0001f);Assert.GreaterOrEqual(value,original-.0001f);Assert.LessOrEqual(value,1);
   }
   Assert.AreEqual(old.Invoke(null,new object[]{1f,0}),brighter.Invoke(null,new object[]{1f,0,minimum}),"The House backup stays unchanged.");
  }
  [Test]public void BeamModesHaveDifferentReachAndWidthWithoutShadows(){
   var t=Sprint5Tuning.Current;var h=HorrorTuning.Current;Assert.Greater(t.lanternHighRange,t.lanternLowRange*2);
   Assert.Greater(t.lanternHighIntensity,t.lanternLowIntensity*4);Assert.Less(h.lanternHighBeamAngle,h.lanternBeamAngle*.5f);
   Assert.Less(h.lanternHighBeamInner,h.lanternHighBeamAngle);Assert.Less(h.lanternBeamInner,h.lanternBeamAngle);
   Assert.IsNull(Resources.Load<Shader>("RoomFilamentLit"),"Unsupported runtime replacement must not ship in Resources");
  }
  [Test]public void HeadlampUsesFocused35PercentBrighterBeam(){
   Assert.That(Sprint5Tuning.Current.lanternHighIntensity,Is.EqualTo(36f*1.35f).Within(.001f));
   var aim=T("KeeperHeadlamps").GetMethod("InBeam");
   bool In(Vector3 p,Vector3 f,Vector3 target)=>(bool)aim.Invoke(null,new object[]{p,f,target,9f,16f});
   Assert.True(In(Vector3.zero,Vector3.forward,new Vector3(0,0,4)));
   Assert.False(In(Vector3.zero,Vector3.forward,new Vector3(2,0,4)));
   Assert.False(In(Vector3.zero,Vector3.forward,new Vector3(0,0,10)));
   Assert.False(In(Vector3.zero,Vector3.zero,new Vector3(0,0,4)));
  }
 }
}
