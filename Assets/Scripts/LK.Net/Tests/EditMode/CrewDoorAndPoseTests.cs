using NUnit.Framework;using UnityEngine;using LighthouseKeepers.Core;using LighthouseKeepers.Lobby;
namespace LighthouseKeepers.Net.Tests
{
 public sealed class CrewDoorAndPoseTests
 {
  [Test]public void DoorGripIsExclusiveExpiresAndClosesAgain(){var d=new HingedDoorState();Assert.True(d.Grip(1,new Vector3(.9f,1,0),true,0,1.14f));Assert.False(d.Grip(2,new Vector3(.9f,1,0),true,.1,1.14f));
   for(int i=1;i<=20;i++){float a=-i*4*Mathf.Deg2Rad;Assert.True(d.Grip(1,new Vector3(.9f*Mathf.Cos(a),1,-.9f*Mathf.Sin(a)),true,i*.05,1.14f));}Assert.That(d.Angle,Is.EqualTo(-80).Within(.1));
   Assert.False(d.Grip(2,Vector3.zero,false,1.1,1.14f));Assert.True(d.Grip(1,Vector3.zero,false,1.1,1.14f));
   Assert.True(d.Grip(2,new Vector3(.9f*Mathf.Cos(-80*Mathf.Deg2Rad),1,-.9f*Mathf.Sin(-80*Mathf.Deg2Rad)),true,1.2,1.14f));
   for(int i=1;i<=20;i++){float a=(-80+i*4)*Mathf.Deg2Rad;d.Grip(2,new Vector3(.9f*Mathf.Cos(a),1,-.9f*Mathf.Sin(a)),true,1.2+i*.05,1.14f);}Assert.That(d.Angle,Is.EqualTo(0).Within(.1));d.Expire(3);Assert.Zero(d.Holder);
   Assert.False(d.Grip(3,Vector3.one*10,true,4,1.14f));Assert.False(d.Grip(3,new Vector3(float.NaN,1,0),true,4,1.14f));}
  [Test]public void BothSidesPushAndCannotExceedHingeStops(){var d=new HingedDoorState();for(int i=0;i<200;i++)d.Push(.2f,.02f,i*.02);Assert.AreEqual(100,d.Angle);for(int i=0;i<200;i++)d.Push(-.2f,.02f,5+i*.02);Assert.AreEqual(-100,d.Angle);}
  static KeeperPoseFrame Pose(int seq,Vector3 p)=>new KeeperPoseFrame{Actor=1,Sequence=seq,FloorY=p.y,StandingHeight=1.85f,Head=p+Vector3.up*1.85f,Left=p+new Vector3(-.2f,1.1f,.2f),Right=p+new Vector3(.2f,1.1f,.2f),HeadRotation=Quaternion.identity,LeftRotation=Quaternion.identity,RightRotation=Quaternion.identity};
  [Test]public void PoseCarriesFloorAndHeightAndNeverInterpolatesAcrossAWholeFloor(){var p=Pose(1,new Vector3(0,3.3f,0));p.LeftPose=5;Assert.True(KeeperPoseFrame.TryDecode(p.Encode(),out var r));Assert.AreEqual(p.FloorY,r.FloorY);Assert.AreEqual(p.StandingHeight,r.StandingHeight);Assert.AreEqual(5,r.LeftPose);
   var b=new KeeperPoseBuffer();b.Add(p,0);b.Add(Pose(2,new Vector3(0,6.6f,0)),.05);Assert.True(b.Sample(.125,out r));Assert.AreEqual(6.6f,r.FloorY,"Do not blend a reset through the intervening ceiling.");
   p.StandingHeight=float.NaN;Assert.False(p.Valid);p=Pose(3,Vector3.zero);p.FloorY=3.3f;Assert.False(p.Valid);}
  [Test]public void ObserverClearanceKeepsSkinOutOfWallAndCeilingWithoutMutatingInput(){var wall=GameObject.CreatePrimitive(PrimitiveType.Cube);var roof=GameObject.CreatePrimitive(PrimitiveType.Cube);var origin=new Vector3(120,0,120);wall.transform.position=origin+new Vector3(.18f,1,0);wall.transform.localScale=new Vector3(.1f,3,3);roof.transform.position=origin+new Vector3(0,1.96f,0);roof.transform.localScale=new Vector3(3,.1f,3);Physics.SyncTransforms();
   using(var guard=new CrewBodyClearance()){var pose=Pose(1,origin);var limited=guard.Constrain(pose);Assert.Less(limited.Head.x,pose.Head.x-.05f);Assert.Less(limited.Head.y,1.72f);Assert.AreEqual(1.85f,pose.Head.y);Assert.AreEqual(origin.x,pose.Head.x);}
   Object.DestroyImmediate(wall);Object.DestroyImmediate(roof);}
 }
}
