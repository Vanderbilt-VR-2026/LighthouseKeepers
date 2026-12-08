using NUnit.Framework;using UnityEngine;using LighthouseKeepers.Core;
namespace LighthouseKeepers.Net.Tests
{
 public sealed class WartimeTests
 {
  [Test]public void ColdOpenWaitsForCrewThenStrikesExactlyOnce(){var t=ScriptableObject.CreateInstance<WartimeTuning>();var s=new WartimeState(t,1,1);for(int i=0;i<100;i++)Assert.False(s.Tick(.1f,false,false));Assert.Zero(s.Frame.clock);int strikes=0;for(int i=0;i<400;i++)if(s.Tick(.1f,true,false))strikes++;Assert.AreEqual(1,strikes);Assert.True(s.Frame.struck);Object.DestroyImmediate(t);}
  [Test]public void FlagsAndLaterNightsCannotReplayTheColdOpen(){var t=ScriptableObject.CreateInstance<WartimeTuning>();foreach(var s in new[]{new WartimeState(t,1,0),new WartimeState(t,2,1)}){for(int i=0;i<400;i++)Assert.False(s.Tick(.1f,true,false));Assert.False(s.Frame.struck);}Object.DestroyImmediate(t);}
  [Test]public void InvalidOrPausedTimeCannotAdvanceOrPoisonReplica(){var t=ScriptableObject.CreateInstance<WartimeTuning>();var s=new WartimeState(t,1,1);Assert.False(s.Tick(float.NaN,true,false));s.Tick(1,true,true);Assert.Zero(s.Frame.clock);Assert.False(s.Apply(new WartimeFrame{clock=double.NaN}));Assert.False(s.Apply(new WartimeFrame{flags=32}));Assert.True(s.Apply(new WartimeFrame{flags=1,clock=22,struck=true}));Assert.False(s.Tick(.1f,true,false));Object.DestroyImmediate(t);}
 }
}
