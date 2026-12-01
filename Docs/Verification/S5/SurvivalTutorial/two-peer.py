import json, os, sys, time
from pathlib import Path
sys.path.insert(0, '/Users/aneeshvasamreddy/LighthouseKeepers-Coop-Basics/artifacts/coop')
from mac_pair import call, status
ROOT=Path.cwd(); PEER=Path('/Users/aneeshvasamreddy/LighthouseKeepers-Tutorial-QA'); OUT=Path(os.environ['LK_TEST_OUT']); OUT.mkdir(parents=True,exist_ok=False)
def ev(root, code):
 result=call(root,'eval',{'code':code})
 if not result.get('success'):raise RuntimeError(str(result.get('diagnostics')))
 return result['result']
def wait(test,label,seconds=60):
 end=time.monotonic()+seconds; last=''
 while time.monotonic()<end:
  try:
   if test():return
  except Exception as error:last=str(error)
  time.sleep(.3)
 raise RuntimeError('Timed out: '+label+' '+last)
def click(root,name):ev(root,'UnityEngine.GameObject.Find("'+name+'").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();return true;')
def facts(root):
 return ev(root,'''var w=UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.WatchDemoController>();var s=w.State;var d=s.Director;var n=UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.HarborRadio>();return new{day=s.Day,engine=s.Engine.Running,pipe=s.Repaired,visit=s.NeedsGeneratorIntroduction,radio=s.Radio.Completed,complete=s.Complete,failed=s.Failed,first=d.First.ToString(),second=d.Second.ToString(),cue=n.Cue,serial=n.Serial,muted=UnityEditor.EditorUtility.audioMasterMute,ship=s.Ships.PassedMask,keeperCount=s.HumanKeeperCount};''')
def record(label):
 value={'event':label,'host':facts(ROOT),'guest':facts(PEER)};print(json.dumps(value),flush=True)
 with (OUT/'events.jsonl').open('a') as f:f.write(json.dumps(value)+'\n')
def move(root,offset):
 return ev(root,'''var g=UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.WatchGenerator>();var rig=UnityEngine.Object.FindAnyObjectByType<Unity.XR.CoreUtils.XROrigin>();rig.MoveCameraToWorldLocation(g.transform.position+new UnityEngine.Vector3(%s,1.5f,-.5f));UnityEngine.Physics.SyncTransforms();return true;'''%offset)
def stage_start():
 return ev(ROOT,'''var s=UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.WatchDemoController>().State;s.EngageWatch();for(int i=0;i<160;i++)s.PourFuel(.1f);for(int i=0;i<3;i++){for(int j=0;j<100&&!s.StarterInWindow;j++)s.Tick(.05);s.HoldStartAssist(2,true);if(!s.PullStarterAs(1))return false;s.Tick(.4);}return s.Engine.Running;''')
def stage_radio_ship():
 return ev(ROOT,'''var s=UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.WatchDemoController>().State;var r=s.Radio;if(!r.MainOn)r.ToggleMain();r.Tune(r.TargetMHz);s.Tick(3);for(int i=0;i<r.CodeLength;i++)r.PressCode(r.CodeSymbol(i));r.SetMicrophone(true,true);s.Tick(5);if(!r.Completed)return new{ok=false,phase="radio",step=r.Step};s.IgniteBeacon(true);for(int i=0;i<2400&&!s.Complete;i++){if(s.AimingShip>=0)s.AlignBeacon(s.ShipWheelTarget);s.Tick(.1);}return new{ok=s.Complete&&!s.Failed,phase="ship",step=r.Step};''')
def sleep_to(day):
 wait(lambda:facts(PEER)['complete'],'guest completion')
 for root in (ROOT,PEER):ev(root,'''var w=UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.WatchDemoController>();var rig=UnityEngine.Object.FindAnyObjectByType<Unity.XR.CoreUtils.XROrigin>();rig.MoveCameraToWorldLocation(w.BedPosition);UnityEngine.Physics.SyncTransforms();return true;''')
 time.sleep(1)
 for root in (ROOT,PEER):
  if not ev(root,'return UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.WatchDemoController>().TrySleep();'):raise RuntimeError(root.name+' could not vote to sleep')
 wait(lambda:facts(ROOT)['day']==day and facts(PEER)['day']==day,'both woke on day '+str(day),45);record('shared sleep to day '+str(day))
try:
 for root in (ROOT,PEER):
  ev(root,'UnityEditor.EditorUtility.audioMasterMute=true;UnityEditor.AssetDatabase.Refresh();return true;')
  wait(lambda:ev(root,'UnityEditor.EditorUtility.audioMasterMute=true;UnityEngine.Application.runInBackground=true;return !UnityEditor.EditorApplication.isCompiling&&!UnityEditor.EditorUtility.scriptCompilationFailed;'),'compile',120)
  if ev(root,'return UnityEditor.EditorApplication.isPlaying;'):call(root,'editor_stop');wait(lambda:not ev(root,'return UnityEditor.EditorApplication.isPlaying;'),'stop')
  ev(root,'LighthouseKeepers.Net.CrewLobbyTransport.ForceOfflineForTests=false;UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/_LighthouseKeepers/Scenes/Development/LK_NetworkLobby.unity");return true;')
  call(root,'editor_play');wait(lambda:ev(root,'UnityEditor.EditorUtility.audioMasterMute=true;return UnityEngine.GameObject.Find("Play")!=null;'),'lobby')
 click(ROOT,'Play');click(ROOT,'HostPlay');wait(lambda:status(ROOT)['online'],'host online');code=status(ROOT)['code']
 click(PEER,'Play');click(PEER,'JoinChoice');ev(PEER,'UnityEngine.GameObject.Find("CrewCodeInput").GetComponent<TMPro.TMP_InputField>().text="'+code+'";return true;');click(PEER,'JoinCrewCode')
 wait(lambda:len(status(ROOT)['players'])==2,'guest joined');ev(ROOT,'LighthouseKeepers.StormWatch.WatchDayLaunch.RequestedDay=1;return true;');click(ROOT,'StartCrew')
 wait(lambda:bool(status(ROOT)['snapshot']) and bool(status(PEER)['snapshot']),'both entered',120)
 for root in (ROOT,PEER):
  ev(root,'''UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.InWorldBriefing>().Folder.Skip();var kit=UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.ArrivalEquipment>();typeof(LighthouseKeepers.WatchDemo.ArrivalEquipment).GetField("radioTaken",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).SetValue(kit,true);return true;''')
 wait(lambda:not ev(ROOT,'return UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.WatchDemoController>().State.BriefingHeld;'),'briefing')
 wait(lambda:facts(ROOT)['keeperCount']==2 and facts(PEER)['keeperCount']==2 and sorted([facts(ROOT)['first'],facts(ROOT)['second']])==['GrabWrench','HoldValve'],'paired pipe instructions',60)
 record('day 1 starts powered with paired pipe')
 for root in (ROOT,PEER):ev(root,'var v=LighthouseKeepers.Lobby.CrewVoiceBridge.Current;if(v is LighthouseKeepers.Lobby.ICrewVoiceCapture c&&c.MicrophoneAllowed&&!c.Muted)v.ToggleMute();return true;')
 wait(lambda:all(ev(root,'var m=LighthouseKeepers.Core.KeeperAudioMix.Instance;return !m||!m.VoiceActive;') for root in (ROOT,PEER)),'editor microphones quiet',20)
 time.sleep(2) # allow the first host frame to initialise narration before staging repair
 if not facts(ROOT)['engine'] or not facts(PEER)['engine'] or facts(ROOT)['pipe']:raise RuntimeError('incorrect starting state')
 ev(ROOT,'var s=UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.WatchDemoController>().State;return s.CompleteRepair();')
 wait(lambda:facts(ROOT)['visit'] and facts(PEER)['visit'] and facts(ROOT)['first']=='CheckFuel' and facts(PEER)['first']=='CheckFuel','shared generator lesson')
 wait(lambda:facts(ROOT)['cue']==20 and facts(PEER)['cue']==20,'pipe recording on both peers',30);record('pipe repair, voice and generator lesson')
 move(ROOT,'-.5f');move(PEER,'.5f')
 wait(lambda:not facts(ROOT)['visit'] and not facts(PEER)['visit'],'both visit generator',45);record('generator lesson complete')
 result=stage_radio_ship();print('day1 staged radio and ship',result,flush=True)
 if not result['ok']:raise RuntimeError('day1 '+str(result))
 sleep_to(2)
 if facts(ROOT)['engine'] or facts(ROOT)['pipe']:raise RuntimeError('day2 did not begin with engine and pipe out')
 if not stage_start():raise RuntimeError('day2 paired generator did not start')
 ev(ROOT,'return UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.WatchDemoController>().State.CompleteRepair();')
 result=stage_radio_ship();print('day2 staged radio and ship',result,flush=True)
 if not result['ok']:raise RuntimeError('day2 '+str(result))
 sleep_to(3)
 if facts(ROOT)['engine'] or facts(ROOT)['pipe']:raise RuntimeError('day3 faults missing')
 record('day 3 starts with full station set')
 (OUT/'result.json').write_text(json.dumps({'passed':True,'scope':'Two muted Editors joined over Photon; scripted repair, shared visit to running generator, matching recorded pipe cue, staged radio and ship, bunk votes and day 2, staged generator/pipe/radio/ship and shared sleep into day 3. Physical controller actions and headset acceptance were not tested.'},indent=2))
except Exception as e:
 (OUT/'result.json').write_text(json.dumps({'passed':False,'error':str(e)},indent=2));raise
finally:
 for root in (ROOT,PEER):
  try:
   if ev(root,'return UnityEditor.EditorApplication.isPlaying;'):call(root,'editor_stop')
  except Exception:pass
