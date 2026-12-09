using System;using System.Collections;using System.IO;using System.Reflection;using NUnit.Framework;using UnityEngine;using UnityEngine.AI;using UnityEngine.SceneManagement;using UnityEngine.TestTools;using Unity.XR.CoreUtils;using LighthouseKeepers.Core;using LighthouseKeepers.Lobby;
namespace LighthouseKeepers.Net.Tests
{
 public sealed class CrewTraversalDoorTests
 {
  const BindingFlags F=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance;Component view,doors,helper;object state;XROrigin rig;KeeperGameMode mode;CrewDuty duty;
  static object Call(object o,string name,params object[] a)=>o.GetType().GetMethod(name,F).Invoke(o,a);static T Get<T>(object o,string n)=>(T)o.GetType().GetProperty(n,F).GetValue(o);
  static Component Find(string n){foreach(var c in UnityEngine.Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))if(c.GetType().Name==n)return c;return null;}
  Component Door(int i)=>(Component)Call(doors,"Door",i);
  [UnitySetUp]public IEnumerator Setup(){UnityEditor.EditorUtility.audioMasterMute=true;mode=WatchModeSelection.Selected;duty=CrewDuties.Preference;WatchModeSelection.Selected=KeeperGameMode.Survival;CrewDuties.Preference=CrewDuty.Lightkeeper;LighthouseKeepers.StormWatch.WatchDayLaunch.RequestedDay=1;
   yield return SceneManager.LoadSceneAsync("LK_Lab_Environment");yield return new WaitForSeconds(2);view=Find("WatchDemoController");doors=Find("KeeperDoors");helper=Find("CrewCompanion");state=Get<object>(view,"State");rig=UnityEngine.Object.FindAnyObjectByType<XROrigin>();Assert.NotNull(doors);
   Call(Get<object>(Find("InWorldBriefing"),"Folder"),"Skip");Call(state,"HoldBriefing",false);((Behaviour)helper).enabled=false;}
  [UnityTearDown]public IEnumerator End(){WatchModeSelection.Selected=mode;CrewDuties.Preference=duty;Time.timeScale=1;yield return null;}
  [UnityTest]public IEnumerator EveryDoorGripsSwingsRegripsClosesAndBlocksWhenClosed(){
   for(int i=0;i<3;i++){var d=Door(i);var s=Get<HingedDoorState>(d,"State");s.Apply(0);yield return new WaitForSeconds(.45f);var handle=Get<Transform>(d,"Handle");
    Assert.False((bool)Call(view,"DoorCommand",1,i,handle.position+Vector3.up*3,true));Assert.True((bool)Call(view,"DoorCommand",1,i,handle.position,true));
    var start=d.transform.InverseTransformPoint(handle.position);
    for(int frame=1;frame<=36;frame++){var point=d.transform.TransformPoint(Quaternion.Euler(0,-frame*2.2f,0)*start);Assert.True((bool)Call(view,"DoorCommand",1,i,point,true));yield return new WaitForSeconds(.02f);}
    Assert.Less(s.Angle,-70);Call(view,"DoorCommand",1,i,Vector3.zero,false);yield return new WaitForSeconds(.15f);
    Assert.True((bool)Call(view,"DoorCommand",2,i,handle.position,true));start=d.transform.InverseTransformPoint(handle.position);
    for(int frame=1;frame<=36;frame++){Call(view,"DoorCommand",2,i,d.transform.TransformPoint(Quaternion.Euler(0,frame*2.2f,0)*start),true);yield return new WaitForSeconds(.02f);}
    Call(view,"DoorCommand",2,i,Vector3.zero,false);yield return new WaitForSeconds(.1f);Assert.That(Get<float>(d,"Angle"),Is.EqualTo(0).Within(3));
    var center=Get<Vector3>(d,"ClosedCentre");Physics.SyncTransforms();Assert.True(Get<Collider>(d,"LeafCollider").Raycast(new Ray(center-d.transform.forward,d.transform.forward),out _,2),"A closed door is solid.");
    float until=Time.time+.6f;while(Time.time<until){Call(d,"Push",d.transform.Find("Hinged door leaf").TransformPoint(new Vector3(.6f,1,-.15f)),.25f);yield return null;}Assert.Less(s.Angle,-20,"A palm or body pushes without pressing Grip.");
   }
  }
  [UnityTest]public IEnumerator GalleryGlassStaysTransparentAndOpenDoorLetsStormIn(){var d=Door(2);var s=Get<HingedDoorState>(d,"State");var inside=new Vector3(1.6f,11.35f,0);rig.MoveCameraToWorldLocation(inside);s.Apply(0);yield return new WaitForSeconds(.8f);float shut=(float)Call(doors,"ExteriorLeak",inside);Assert.Less(shut,.01f);
   var pane=GameObject.Find("Clear glazed door pane").GetComponent<Renderer>();Assert.That(pane.sharedMaterial.GetFloat("_Opacity"),Is.LessThan(.04f));Assert.True(pane.sharedMaterial.shader.isSupported);
   Capture("gallery-door-closed",new Vector3(.9f,11.35f,-1),new Vector3(2.65f,11,0));s.Apply(-90);yield return new WaitForSeconds(.8f);
   Assert.Greater((float)Call(doors,"ExteriorLeak",inside),.6f);Capture("gallery-door-open",new Vector3(.9f,11.35f,-1),new Vector3(2.65f,11,0));
   var snapshot=(string)Call(view,"CaptureState");StringAssert.Contains("\"doorGallery\":-90",snapshot);Call(view,"SetNetworkMode",false,true);Assert.True((bool)Call(view,"ApplyState",snapshot));Assert.False((bool)Call(view,"ApplyState",snapshot.Replace("\"doorGallery\":-90","\"doorGallery\":500")));
  }
  [UnityTest]public IEnumerator BothUniformsHaveDistinctFacesAndFittedWorkingHelmets(){
   var prefab=UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Avatars/PF_HarborKeeper.prefab");var keeper=UnityEngine.Object.Instantiate(prefab).GetComponent<CrewHumanoidAvatar>();var machinist=UnityEngine.Object.Instantiate(Resources.Load<GameObject>("PF_HarborMachinist")).GetComponent<CrewHumanoidAvatar>();
   Assert.True(keeper.TryInitialize(out var error),error);Assert.True(machinist.TryInitialize(out error),error);Assert.Greater(keeper.Skin.sharedMesh.vertexCount,machinist.Skin.sharedMesh.vertexCount,"Only Keeper has the full beard shell.");
   Assert.AreEqual(keeper.Skin.sharedMaterial,machinist.Skin.sharedMaterial,"Both uniforms share one texture atlas.");
   keeper.ApplyPose(Pose(new Vector3(-.5f,0,-8f),1.665f),.016f);machinist.ApplyPose(Pose(new Vector3(.5f,0,-8f),1.665f),.016f);yield return null;
   Assert.NotNull(keeper.Helmet);Assert.NotNull(machinist.Helmet);var actor=Get<Transform>(helper,"ActorTransform");if(actor)actor.gameObject.SetActive(false);
   Call(Get<object>(state,"Engine"),"Reset",1f,0f,false);yield return null;
   // Neutral inspection light exposes mesh/cloth defects; this is not a shipping-lighting claim.
   var key=new GameObject("Uniform inspection light").AddComponent<Light>();key.type=LightType.Point;key.range=7;key.intensity=8;key.transform.position=new Vector3(0,2,-6.5f);
   Capture("keeper-and-machinist",new Vector3(0,1.4f,-5.9f),new Vector3(0,1.1f,-8f));UnityEngine.Object.Destroy(key.gameObject);
   UnityEngine.Object.Destroy(keeper.gameObject);UnityEngine.Object.Destroy(machinist.gameObject);
  }
  static KeeperPoseFrame Pose(Vector3 floor,float height)=>new KeeperPoseFrame{Actor=2,Sequence=1,FloorY=floor.y,StandingHeight=height,Head=floor+Vector3.up*height,HeadRotation=Quaternion.identity,Left=floor+new Vector3(-.28f,height-.55f,.12f),Right=floor+new Vector3(.28f,height-.55f,.12f),LeftRotation=Quaternion.Euler(90,0,0),RightRotation=Quaternion.Euler(90,0,0)};
  [UnityTest]public IEnumerator RemoteKeeperTraversesAllStairsAtTwoPlayerHeights(){
   var prefab=UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Avatars/PF_HarborKeeper.prefab");var avatar=UnityEngine.Object.Instantiate(prefab).GetComponent<CrewHumanoidAvatar>();Assert.True(avatar.TryInitialize(out var error),error);
   Assert.True(NavMesh.SamplePosition(new Vector3(0,0,-6.2f),out var start,1,NavMesh.AllAreas));Assert.True(NavMesh.SamplePosition(new Vector3(1.2f,9.9f,-1),out var end,1,NavMesh.AllAreas));var route=new NavMeshPath();Assert.True(NavMesh.CalculatePath(start.position,end.position,NavMesh.AllAreas,route));Assert.AreEqual(NavMeshPathStatus.PathComplete,route.status);
   int samples=0;float worst=0;var skin=new Mesh();using(var guard=new CrewBodyClearance())foreach(float height in new[]{1.40f,1.90f})for(int direction=0;direction<2;direction++){
    var corners=route.corners;if(direction==1)Array.Reverse(corners);
    for(int segment=1;segment<corners.Length;segment++){var a=corners[segment-1];var b=corners[segment];int count=Mathf.CeilToInt(Vector3.Distance(a,b)/.025f);
     for(int n=0;n<=count;n++){var floor=Vector3.Lerp(a,b,n/(float)Mathf.Max(1,count));var pose=Pose(floor,height);pose.HeadRotation=Quaternion.LookRotation(Vector3.ProjectOnPlane(b-a,Vector3.up).normalized);var constrained=guard.Constrain(pose);avatar.ApplyPose(constrained,1f/60);
      foreach(string foot in new[]{"LeftFoot","RightFoot"}){float delta=avatar.Joint(foot).position.y-floor.y;worst=Mathf.Max(worst,Mathf.Abs(delta));Assert.That(delta,Is.InRange(-.48f,.75f),foot+" guessed wrong floor at "+floor);}
      Assert.Less(avatar.EyePosition.y-floor.y,height+.02f,"The remote head cannot rise above its tracked eye position.");
      if(++samples%100==0)yield return null;
     }
    }
   }
   File.WriteAllText("/tmp/lk-crew-polish/traversal.json","{\"samples\":"+samples+",\"maxAnkleOffset\":"+worst.ToString(System.Globalization.CultureInfo.InvariantCulture)+",\"heights\":[1.4,1.9],\"routeFloors\":[1,2,3,4]}");
   UnityEngine.Object.Destroy(skin);UnityEngine.Object.Destroy(avatar.gameObject);
  }
  static void Capture(string name,Vector3 position,Vector3 target){if(SystemInfo.graphicsDeviceType==UnityEngine.Rendering.GraphicsDeviceType.Null)return;
   string path=Path.GetFullPath("Docs/Verification/FinalTouches/DoorsAndCrew");Directory.CreateDirectory(path);var o=new GameObject("Verification camera");var c=o.AddComponent<Camera>();c.CopyFrom(Camera.main);c.enabled=false;c.stereoTargetEye=StereoTargetEyeMask.None;c.nearClipPlane=.025f;c.fieldOfView=60;c.transform.SetPositionAndRotation(position,Quaternion.LookRotation(target-position));
   Camera.main.transform.SetPositionAndRotation(position,c.transform.rotation);Call(Find("KeeperHeadlamps"),"LateUpdate");Call(Find("LanternRoomLighting"),"LateUpdate");
   var rt=new RenderTexture(1600,1000,24);var im=new Texture2D(1600,1000,TextureFormat.RGB24,false);var previous=RenderTexture.active;
   try{c.targetTexture=rt;c.Render();RenderTexture.active=rt;im.ReadPixels(new Rect(0,0,1600,1000),0,0);im.Apply();File.WriteAllBytes(Path.Combine(path,name+".png"),im.EncodeToPNG());}
   finally{RenderTexture.active=previous;c.targetTexture=null;rt.Release();UnityEngine.Object.Destroy(rt);UnityEngine.Object.Destroy(im);UnityEngine.Object.Destroy(o);}
  }
 }
}
