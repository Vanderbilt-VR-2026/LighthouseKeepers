using NUnit.Framework;
using UnityEngine;
using LighthouseKeepers.Core;
namespace LighthouseKeepers.Net.Tests
{
 public sealed class CrewPolishTests
 {
  [Test] public void TwoSeparateBerthsRequireTwoDifferentKeepersAndClearOnExit()
  {
   var beds=new CoopBedVotes();Assert.False(beds.Occupy(1,0,false));Assert.False(beds.Occupy(1,2,true));
   Assert.True(beds.Occupy(1,0,true));Assert.False(beds.AllReady(new[]{1,2}));Assert.False(beds.Occupy(2,0,true));
   Assert.True(beds.Occupy(1,1,true));Assert.Zero(beds.ActorAt(0));Assert.AreEqual(1,beds.Count);
   Assert.True(beds.Occupy(2,0,true));Assert.True(beds.AllReady(new[]{1,2}));beds.Remove(2);Assert.False(beds.AllReady(new[]{1,2}));Assert.Zero(beds.ActorAt(0));
   beds.Clear();Assert.Zero(beds.Count);Assert.Zero(beds.ActorAt(1));
  }
  [Test] public void CoastalRiseFollowsFloodButPressureDoesNotAccelerateTheWaveClock()
  {
   var t=ScriptableObject.CreateInstance<FinalTouchesTuning>();
   try {
    float dry=StormSurgeModel.SeaRise(90,2,0,t),wet=StormSurgeModel.SeaRise(90,2,.95f,t);Assert.Greater(wet,dry+.8f);
    for(int i=0;i<300;i++){Assert.That(StormSurgeModel.SeaRise(i,4,1,t),Is.InRange(0,t.maximumSeaRiseM));Assert.That(StormSurgeModel.InletPressure(i,t),Is.InRange(.899f,1.101f));}
    Assert.AreEqual(StormSurgeModel.Swell(10,t),StormSurgeModel.Swell(10+t.swellPeriodSeconds,t),.0001f);
    Assert.Greater(-1.2f+wet,0,"At high flood, the sea washes over the low island apron.");
   }finally{Object.DestroyImmediate(t);}
  }
  [Test] public void FittedRadioPoseSurvivesTheNetworkPacket()
  {
   var p=new KeeperPoseFrame{Actor=1,Sequence=1,Head=Vector3.up*1.6f,Left=Vector3.up,Right=Vector3.up,HeadRotation=Quaternion.identity,LeftRotation=Quaternion.identity,RightRotation=Quaternion.identity,LeftPose=5,RightPose=5};
   Assert.True(KeeperPoseFrame.TryDecode(p.Encode(),out var decoded));Assert.AreEqual(5,decoded.LeftPose);
   p.RightPose=6;Assert.False(p.Valid);
  }
 }
}
