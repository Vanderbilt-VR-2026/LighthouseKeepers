import os,sys,time,json
from pathlib import Path
sys.path.insert(0,'/Users/aneeshvasamreddy/LighthouseKeepers-Coop-Basics/artifacts/coop');from mac_pair import call
r=Path.cwd();out=Path(os.environ['LK_TEST_OUT']);out.mkdir(parents=True,exist_ok=False)
def ev(c):return call(r,'eval',{'code':c})['result']
def wait(f,label,seconds=120):
 end=time.monotonic()+seconds
 while time.monotonic()<end:
  try:
   if f():return
  except Exception:pass
  time.sleep(.5)
 raise RuntimeError(label)
def click(n):return ev('UnityEngine.GameObject.Find("'+n+'").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();return true;')
def log(k,v):print(k,json.dumps(v),flush=True);(out/(k+'.json')).write_text(json.dumps(v,indent=2))
def capture(transform,file):
 c='var b='+transform+';var c=new UnityEngine.GameObject("Survival evidence camera").AddComponent<UnityEngine.Camera>();c.transform.SetPositionAndRotation(b.position-b.forward*2,b.rotation);c.orthographic=true;c.orthographicSize=.60f;c.clearFlags=UnityEngine.CameraClearFlags.SolidColor;c.backgroundColor=UnityEngine.Color.black;var rt=new UnityEngine.RenderTexture(1500,1000,24);c.targetTexture=rt;c.Render();UnityEngine.RenderTexture.active=rt;var t=new UnityEngine.Texture2D(1500,1000,UnityEngine.TextureFormat.RGB24,false);t.ReadPixels(new UnityEngine.Rect(0,0,1500,1000),0,0);t.Apply();System.IO.File.WriteAllBytes("'+str(out/file)+'",t.EncodeToPNG());UnityEngine.RenderTexture.active=null;c.targetTexture=null;UnityEngine.Object.Destroy(c.gameObject);UnityEngine.Object.Destroy(rt);UnityEngine.Object.Destroy(t);return true;'
 ev(c)
original=ev('return new[]{UnityEngine.PlayerPrefs.HasKey("LK.Crew.Duty")?1:0,UnityEngine.PlayerPrefs.GetInt("LK.Crew.Duty",1),UnityEngine.PlayerPrefs.HasKey(LighthouseKeepers.Net.CrewBriefing.Preference)?1:0,UnityEngine.PlayerPrefs.GetInt(LighthouseKeepers.Net.CrewBriefing.Preference,0)};')
try:
 ev('UnityEditor.EditorUtility.audioMasterMute=true;UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/_LighthouseKeepers/Scenes/Development/LK_NetworkLobby.unity");return true;')
 call(r,'editor_play')
 wait(lambda:ev('UnityEditor.EditorUtility.audioMasterMute=true;UnityEngine.Application.runInBackground=true;return UnityEngine.GameObject.Find("Play")!=null;'),'lobby')
 capture('UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.Lobby.LobbyScreen>().BoardCanvas.transform','lobby.png')
 click('Play');capture('UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.Lobby.LobbyScreen>().BoardCanvas.transform','crew-choice.png')
 ev('LighthouseKeepers.Net.CrewLobbyTransport.ForceOfflineForTests=true;return true;');click('HostPlay');click('StartCrew')
 wait(lambda:ev('return UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.InWorldBriefing>()!=null;'),'offline watch',150)
 log('arrival',ev('var w=UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.WatchDemoController>();return new{mode=w.State.Mode.ToString(),w.State.Day,w.State.BriefingHeld,owen=w.GetComponent<LighthouseKeepers.WatchDemo.CrewCompanion>().Active,w.State.ScriptedPartner,w.State.SurvivalPractice};'))
 ev('UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.InWorldBriefing>().Folder.Skip();return true;')
 wait(lambda:ev('return !UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.WatchDemoController>().State.BriefingHeld;'),'briefing dismissed')
 log('prepared',ev('''var w=UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.WatchDemoController>();var s=w.State;
w.GetComponent<LighthouseKeepers.WatchDemo.CrewCompanion>().enabled=false;UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.WatchRadioConsole>().enabled=false;
s.EngageWatch();for(int i=0;i<160;i++)s.PourFuel(.1f);
for(int i=0;i<3;i++){for(int n=0;n<100&&!s.StarterInWindow;n++)s.Tick(.05);s.HoldStartAssist(LighthouseKeepers.WatchDemo.WatchState.CompanionActor,true);if(!s.PullStarterAs(1))return new{ok=false,stage="starter",i};s.Tick(.5);}
s.CompleteRepair();s.IgniteBeacon(true);var radio=s.Radio;radio.ToggleMain();radio.Tune(radio.TargetMHz);s.Tick(3);
for(int i=0;i<radio.CodeLength;i++)radio.PressCode(radio.CodeSymbol(i));radio.SetMicrophone(true,true);s.Tick(5);
return new{ok=radio.Completed,stage="radio",s.Repaired,engine=s.Engine.Running,radio=radio.Completed,s.Day};'''))
 log('pass',ev('''var w=UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.WatchDemoController>();var s=w.State;
for(int i=0;i<2400&&!s.Complete;i++){if(s.AimingShip>=0)s.AlignBeacon(s.ShipWheelTarget);s.Tick(.1);}
return new{ok=s.Complete,s.Day,s.Failed,ship=s.Ships.PassedMask};'''))
 assert ev('return UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.WatchDemoController>().State.Complete;')
 assert ev('var w=UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.WatchDemoController>();UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.Flood.FloodController>().SetHeight(.18f);return w.State.HasPower(LighthouseKeepers.Core.PowerCircuit.Pump);')
 time.sleep(2)
 drained=ev('return UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.WatchDemoController>().WaterHeight;')
 log('drain',{'start':.18,'after_two_seconds':drained});assert drained<.17
 log('sleep',ev('''var w=UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.WatchDemoController>();var rig=UnityEngine.Object.FindAnyObjectByType<Unity.XR.CoreUtils.XROrigin>();
rig.MoveCameraToWorldLocation(w.BedPosition);UnityEngine.Physics.SyncTransforms();return new{accepted=w.TrySleep(),w.CanSleep};'''))
 wait(lambda:ev('var w=UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.WatchDemoController>();return w.State.Day==2&&!w.State.Failed;'),'day 2')
 log('day2',ev('var s=UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.WatchDemoController>().State;return new{s.Day,s.SurvivalPractice,s.FloodRiseMultiplier,s.BeamTolerance};'))
 ev('''var w=UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.WatchDemoController>();var s=w.State;s.EngageWatch();s.OfferStationGrace(LighthouseKeepers.WatchDemo.KeeperStep.Fuel);s.Tick(120d);
UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.Flood.FloodController>().SetHeight(.33f);return true;''')
 time.sleep(7)
 warning=ev('''var tracker=UnityEngine.GameObject.Find("Transient objective tracker");var danger=tracker.transform.Find("Danger cause");
return new{active=danger.gameObject.activeSelf,text=danger.GetComponent<TMPro.TMP_Text>().text,alpha=tracker.GetComponent<UnityEngine.CanvasGroup>().alpha,objective=tracker.transform.Find("Objective content").GetComponent<UnityEngine.CanvasGroup>().alpha};''')
 log('warning',warning);assert warning['active'] and warning['text']=='HIGH WATER' and warning['alpha']>.9 and warning['objective']<.05
 capture('UnityEngine.GameObject.Find("Transient objective tracker").transform','high-water-warning.png')
 ev('UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.Flood.FloodController>().SetHeight(.02f);return true;');time.sleep(.2)
 assert not ev('return UnityEngine.GameObject.Find("Transient objective tracker").transform.Find("Danger cause").gameObject.activeSelf;')
 ev('''var w=UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.WatchDemoController>();var s=w.State;s.EngageWatch();s.OfferStationGrace(LighthouseKeepers.WatchDemo.KeeperStep.Fuel);s.Tick(120d);
UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.Flood.FloodController>().SetHeight(.56f);return true;''')
 wait(lambda:ev('var w=UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.WatchDemoController>();return w.State.Failed&&w.GetComponent<LighthouseKeepers.WatchDemo.WatchMenu>().IsOpen;'),'flood result',30)
 assert ev('var m=UnityEngine.GameObject.Find("Watch action menu").transform;return !m.Find("DevRescueDrill").gameObject.activeSelf&&!m.Find("CompanionOrders").gameObject.activeSelf;')
 capture('UnityEngine.GameObject.Find("Watch action menu").transform','flood-result.png')
 log('flood',ev('''var w=UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.WatchDemoController>();var m=UnityEngine.GameObject.Find("Watch action menu");
return new{w.State.Day,w.State.Failed,status=m.transform.Find("Status").GetComponent<UnityEngine.UI.Text>().text,retry=m.transform.Find("RetryWatchDay").GetComponentInChildren<UnityEngine.UI.Text>().text};'''))
 click('RetryWatchDay');wait(lambda:ev('var w=UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.WatchDemoController>();return w.State.Day==1&&!w.State.Failed;'),'retry')
 log('result',{'passed':True,'scope':'Muted live offline lobby, Owen spawn, staged station/ship actions, physical bed proximity through test teleport, staged flood level and retry UI. Not an unstaged Owen run or headset test.'})
finally:
 try:
  ev('''if(%d==0)UnityEngine.PlayerPrefs.DeleteKey("LK.Crew.Duty");else UnityEngine.PlayerPrefs.SetInt("LK.Crew.Duty",%d);
if(%d==0)UnityEngine.PlayerPrefs.DeleteKey(LighthouseKeepers.Net.CrewBriefing.Preference);else UnityEngine.PlayerPrefs.SetInt(LighthouseKeepers.Net.CrewBriefing.Preference,%d);UnityEngine.PlayerPrefs.Save();return true;'''%tuple(original))
  call(r,'editor_stop')
 except Exception:pass
