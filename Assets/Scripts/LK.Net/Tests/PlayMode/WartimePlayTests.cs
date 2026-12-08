using System.Collections;using System.Reflection;using NUnit.Framework;using UnityEngine;using UnityEngine.SceneManagement;using UnityEngine.TestTools;using Unity.XR.CoreUtils;using LighthouseKeepers.Core;using LighthouseKeepers.Lobby;
namespace LighthouseKeepers.Net.Tests {
 public sealed class WartimePlayTests {
  const BindingFlags F=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance;
  static Component Find(string type){foreach(var b in Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))if(b.GetType().Name==type)return b;return null;}
  static T Get<T>(object o,string n)=>(T)o.GetType().GetProperty(n,F).GetValue(o);
  [UnityTest]public IEnumerator ColdOpenUsesActualGalleryAndCutsPowerWithoutCameraMotion(){
#if UNITY_EDITOR
   UnityEditor.EditorUtility.audioMasterMute=true;
#endif
   int old=PlayerPrefs.GetInt(WartimeTuning.Preference,1);PlayerPrefs.SetInt(WartimeTuning.Preference,1);var mode=WatchModeSelection.Selected;WatchModeSelection.Selected=KeeperGameMode.Survival;
   LighthouseKeepers.StormWatch.WatchDayLaunch.RequestedDay=1;
   yield return SceneManager.LoadSceneAsync("LK_Lab_Environment");yield return new WaitForSeconds(1);
   var rig=Object.FindAnyObjectByType<XROrigin>();Assert.Greater(rig.transform.position.y,9.7f);
   Assert.False(Get<bool>(Find("InWorldBriefing"),"IsOpen"));var watch=Find("WatchDemoController");var war=Find("WartimeDirector");Assert.NotNull(war);var before=rig.Camera.transform.rotation;
   yield return new WaitForSeconds(11);Assert.True(Get<WartimeFrame>(war,"Frame").struck);Assert.AreEqual("Off",Get<object>(Get<object>(watch,"State"),"Power").ToString());
   Assert.Less(Quaternion.Angle(before,rig.Camera.transform.rotation),.1f);Assert.Greater(rig.transform.position.y,9.7f);
   Assert.True(UnityEngine.JsonUtility.FromJson<WartimeFrame>(UnityEngine.JsonUtility.ToJson(Get<WartimeFrame>(war,"Frame"))).Valid());
   Capture();PlayerPrefs.SetInt(WartimeTuning.Preference,old);WatchModeSelection.Selected=mode;
  }
  void Capture(){var c=Camera.main;var rt=new RenderTexture(1600,1000,24);var t=new Texture2D(1600,1000,TextureFormat.RGB24,false);var prior=RenderTexture.active;c.targetTexture=rt;c.Render();RenderTexture.active=rt;t.ReadPixels(new Rect(0,0,1600,1000),0,0);t.Apply();System.IO.Directory.CreateDirectory("Docs/Verification/Wartime");System.IO.File.WriteAllBytes("Docs/Verification/Wartime/cold-gallery.png",t.EncodeToPNG());c.targetTexture=null;RenderTexture.active=prior;rt.Release();Object.Destroy(rt);Object.Destroy(t);}
 }
}
