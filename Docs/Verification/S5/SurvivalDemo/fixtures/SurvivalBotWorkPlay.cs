using System;using System.IO;using System.Collections;using UnityEngine;using UnityEditor;using Unity.XR.CoreUtils;using LighthouseKeepers.WatchDemo;using LighthouseKeepers.Lobby;
public sealed class SurvivalBotWorkPlay:MonoBehaviour {
 string folder,stage;WatchDemoController w;CrewCompanion bot;float start;public static object Run(string path){EditorUtility.audioMasterMute=true;var p=new GameObject("Automatic station helper check").AddComponent<SurvivalBotWorkPlay>();p.folder=path;return "started";}
 IEnumerator Start(){Directory.CreateDirectory(folder);w=FindAnyObjectByType<WatchDemoController>();bot=w.GetComponent<CrewCompanion>();var s=w.State;s.HoldBriefing(false);s.EngageWatch();start=Time.realtimeSinceStartup;
 CrewDuties.Preference=CrewDuty.Lightkeeper;bot.SetCommand(CompanionCommand.Work);stage="engine";
 float until=Time.realtimeSinceStartup+100;while(!s.Engine.Settled&&Time.realtimeSinceStartup<until){w.EngineAssistCommand(1,true);yield return null;}
 if(!s.Engine.Settled){End(false,"Could not fuel/start: "+bot.Position+" "+bot.Status);yield break;}Capture("engine");stage="pipe";
 var valve=FindAnyObjectByType<WatchPressureValve>();FindAnyObjectByType<XROrigin>().MoveCameraToWorldLocation(valve.transform.position+Vector3.up*.6f+valve.transform.forward*.8f);
 until=Time.realtimeSinceStartup+90;while(!s.Repaired&&Time.realtimeSinceStartup<until){w.PressureCommand(1,true);yield return null;}
 if(!s.Repaired){End(false,"Pipe failed: "+bot.Position+" turns="+s.Pipe.TurnsDone+" holder="+s.Pressure.Holder);yield break;}Capture("pipe");stage="radio";
 CrewDuties.Preference=CrewDuty.Machinist;bot.SetCommand(CompanionCommand.Work);s.SetCircuit(2,true);s.ResetBreaker();
 until=Time.realtimeSinceStartup+100;while(s.Radio.Step!=3&&Time.realtimeSinceStartup<until)yield return null;
 if(s.Radio.Step!=3){End(false,"Radio preparation failed: "+bot.Position+" "+bot.Status+" step="+s.Radio.Step);yield break;}
 yield return new WaitForSeconds(2);if(s.Ships.ClearanceGranted){End(false,"Bot launched ships without permission");yield break;}
 bot.RequestReport();stage="clearance";until=Time.realtimeSinceStartup+15;while(!s.Radio.Completed&&Time.realtimeSinceStartup<until)yield return null;
 if(!s.Radio.Completed){End(false,"Bot microphone failed");yield break;}Capture("radio");
 stage="beacon";until=Time.realtimeSinceStartup+50;while(!s.ShipGuidanceDue&&Time.realtimeSinceStartup<until)yield return null;
 until=Time.realtimeSinceStartup+50;while((!s.ShipOnBeam||bot.WorkingStep!=KeeperStep.KeepLight||Vector3.Distance(bot.Position+Vector3.up,FindAnyObjectByType<WatchBeaconStation>().Wheel.transform.position)>1.4f)&&Time.realtimeSinceStartup<until)yield return null;
 if(!s.ShipOnBeam||bot.WorkingStep!=KeeperStep.KeepLight||Vector3.Distance(bot.Position+Vector3.up,FindAnyObjectByType<WatchBeaconStation>().Wheel.transform.position)>1.4f){End(false,"Bot beam failed: "+bot.Position);yield break;}yield return new WaitForSeconds(10);if(!s.ShipOnBeam){End(false,"Beam was not maintained");yield break;}Capture("beacon");
 s.SetKeeperCount(2);yield return null;yield return null;End(!bot.Active&&!s.ScriptedPartner,"Automatic actual travel: fuel/start, pipe while human holds valve, clue fetch/radio, explicit clearance, beam; handoff to human. No worn headset acceptance.");}
 void Update(){if(bot&&w)File.WriteAllText(folder+"/current.txt",stage+" | "+bot.Position+" | "+bot.WorkingStep+" | "+bot.Status+" | fuel="+w.State.Engine.Fuel+" pulls="+w.State.Engine.Pulls);}
 void Capture(string name){var c=new GameObject("Helper evidence").AddComponent<Camera>();var a=GameObject.Find("Owen — scripted keeper").transform;c.transform.position=a.position+a.right*1.4f-a.forward*.4f+Vector3.up*1.45f;c.transform.LookAt(a.position+Vector3.up*1.1f);var rt=new RenderTexture(1280,960,24);c.targetTexture=rt;c.Render();RenderTexture.active=rt;var t=new Texture2D(1280,960,TextureFormat.RGB24,false);t.ReadPixels(new Rect(0,0,1280,960),0,0);t.Apply();File.WriteAllBytes(folder+"/"+name+".png",t.EncodeToPNG());RenderTexture.active=null;Destroy(t);rt.Release();Destroy(rt);Destroy(c.gameObject);}
 void End(bool ok,string detail){File.WriteAllText(folder+"/result.json",JsonUtility.ToJson(new Result{passed=ok,detail=detail,seconds=Time.realtimeSinceStartup-start},true));Destroy(gameObject);}[Serializable]class Result{public bool passed;public string detail;public float seconds;}
}
