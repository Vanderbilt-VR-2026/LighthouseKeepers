import json,time,urllib.request,sys,math
from pathlib import Path
import argparse
parser=argparse.ArgumentParser(description="Two already-open, muted Editors with Pipeline enabled; this stages tracked transforms, not headset play.")
parser.add_argument('--project',type=Path,default=Path(__file__).resolve().parents[2])
parser.add_argument('--peer',type=Path,required=True)
args=parser.parse_args()
H=args.project.resolve();G=args.peer.resolve();OUT=H/'Docs/Verification/FinalTouches/DoorsAndCrew';OUT.mkdir(parents=True,exist_ok=True)
assert H!=G,'Use an isolated peer project.'
def call(root,name,params=None):
 d=json.loads((root/'Library/Pipeline/.unity-pipeline-port').read_text());q=urllib.request.Request('http://127.0.0.1:'+str(d['port'])+'/api/exec',data=json.dumps({'command':name,'parameters':params or {}}).encode(),headers={'Authorization':'Bearer '+d['evalToken'],'Content-Type':'application/json'})
 with urllib.request.urlopen(q,timeout=40) as r:v=json.load(r)
 if not v.get('success'):raise RuntimeError(str(v))
 r=v.get('result')
 if isinstance(r,dict) and r.get('success') is False:raise RuntimeError(str(r))
 return r

def ev(root,code):return call(root,'eval',{'code':code})['result']
def wait(fn,label,seconds=100):
 until=time.monotonic()+seconds;last=''
 while time.monotonic()<until:
  try:
   v=fn()
   if v:return v
  except Exception as e:last=str(e)[:250]
  time.sleep(.25)
 raise RuntimeError('Timeout '+label+' '+last)
def click(root,key):return ev(root,'UnityEngine.GameObject.Find("'+key+'").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();return true;')
def status(root):return ev(root,'''var t=UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.Net.CrewLobbyTransport>();var w=UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.WatchDemoController>();return new{online=t&&t.IsOnline,code=t?t.SessionName:"",error=t?t.LastError:"",players=t?t.Players.Count:0,watch=w!=null,ready=w!=null&&w.State.Coop!=null&&w.State.Coop.Ready};''')
def facts(root):return ev(root,'''var w=UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.WatchDemoController>();var s=LighthouseKeepers.Net.CrewPoseStream.Active;return new{day=w.State.Day,power=w.State.Power.ToString(),door=w.Doors.Door(2).State.Angle,visual=w.Doors.Door(2).Angle,holder=w.Doors.Door(2).State.Holder,bunks=UnityEngine.JsonUtility.FromJson<LighthouseKeepers.WatchDemo.WatchSnapshot>(w.CaptureState()).bedMask,poses=System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Select(s.Channel.Runner.ActivePlayers,p=>s.Sample(p.RawEncoded,out var pose)?new{actor=p.RawEncoded,floor=pose.FloorY,height=pose.StandingHeight,name=s.NameFor(p.RawEncoded),head=pose.Head.y}:null)),own=s.Channel.LocalActorId,helmets=System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Select(UnityEngine.Object.FindObjectsByType<LighthouseKeepers.Core.KeeperHelmet>(UnityEngine.FindObjectsSortMode.None),h=>h.Lit))};''')
def record(label):
 r={'event':label,'host':facts(H),'guest':facts(G)};print(json.dumps(r),flush=True)
 with (OUT/'transport-events.jsonl').open('a') as f:f.write(json.dumps(r)+'\n')
def stage(root,x,y,z,height=1.65):
 return ev(root,'''var r=UnityEngine.Object.FindAnyObjectByType<Unity.XR.CoreUtils.XROrigin>();var cc=r.GetComponent<UnityEngine.CharacterController>();if(cc)cc.enabled=false;foreach(var b in r.GetComponentsInChildren<UnityEngine.Behaviour>(true)){var n=b.GetType().Name;if(n.Contains("MoveProvider")||n.Contains("TurnProvider")||n=="GravityProvider"||n=="DesktopPreview"||n=="TrackedPoseDriver")b.enabled=false;}
 r.transform.SetPositionAndRotation(new UnityEngine.Vector3(Xf,Yf,Zf),UnityEngine.Quaternion.identity);r.CameraFloorOffsetObject.transform.localPosition=UnityEngine.Vector3.zero;r.Camera.transform.localPosition=new UnityEngine.Vector3(0,HEIGHTf,0);
 foreach(var t in r.GetComponentsInChildren<UnityEngine.Transform>(true))if(t.name=="Left Controller"||t.name=="Right Controller"){t.gameObject.SetActive(true);t.localPosition=new UnityEngine.Vector3(t.name.StartsWith("Left")?-.27f:.27f,HEIGHTf-.5f,.15f);t.localRotation=UnityEngine.Quaternion.identity;}return true;'''.replace('Xf',str(x)+'f').replace('Yf',str(y)+'f').replace('Zf',str(z)+'f').replace('HEIGHTf',str(height)+'f'))
def hand(root,point):
 return ev(root,'''var r=UnityEngine.Object.FindAnyObjectByType<Unity.XR.CoreUtils.XROrigin>();foreach(var t in r.GetComponentsInChildren<UnityEngine.Transform>(true))if(t.name=="Right Controller")t.position=new UnityEngine.Vector3(Xf,Yf,Zf);return true;'''.replace('Xf',str(point[0])+'f').replace('Yf',str(point[1])+'f').replace('Zf',str(point[2])+'f'))
def command(root,held):return ev(root,'return UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.WatchDemoController>().State.Coop.Send(LighthouseKeepers.Lobby.CoopAction.SwingDoor,5,'+str(held).lower()+');')
try:
 for root in (H,G):
  ev(root,'UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/_LighthouseKeepers/Scenes/Development/LK_NetworkLobby.unity");return true;')
  call(root,'editor_play')
 for root in (H,G):
  wait(lambda:ev(root,'UnityEditor.EditorUtility.audioMasterMute=true;return UnityEngine.GameObject.Find("Play")!=null;'),'lobby '+root.name,180)
  ev(root,'LighthouseKeepers.Lobby.CrewDuties.Preference=LighthouseKeepers.Lobby.CrewDuty.'+('Lightkeeper' if root==H else 'Machinist')+';return true;')
 click(H,'Play');click(H,'HostPlay');wait(lambda:status(H)['online'],'host');code=status(H)['code'];click(G,'Play');click(G,'JoinChoice');ev(G,'UnityEngine.GameObject.Find("CrewCodeInput").GetComponent<TMPro.TMP_InputField>().text="'+code+'";return true;');click(G,'JoinCrewCode');wait(lambda:status(H)['players']==2,'join')
 click(H,'StartCrew');wait(lambda:status(H)['ready'] and status(G)['ready'],'watch',150)
 for root in (H,G):ev(root,'UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.InWorldBriefing>().Folder.Skip();return true;')
 wait(lambda:ev(H,'return !UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.WatchDemoController>().State.BriefingHeld;'),'briefing')
 stage(H,0,3.3,1,1.85);stage(G,1,3.3,1,1.65);time.sleep(2);record('two heights on Floor 2')
 for root in (H,G):
  f=facts(root);assert len(f['poses'])==2 and all(p and abs(p['floor']-3.3)<.08 for p in f['poses']),f
  assert sorted(p['name'] for p in f['poses'])==['Keeper','Machinist'],f
 stage(H,1.1,9.9,0,1.85);stage(G,2.0,9.9,0,1.65);time.sleep(1);record('Floor 4 reset carries support plane')
 # The guest supplies a command and fresh authenticated hand, not an angle.
 for root in (H,G):assert all(abs(p['floor']-9.9)<.08 for p in facts(root)['poses'])
 before=facts(H)['door'];command(G,True);time.sleep(.3);assert abs(facts(H)['door']-before)<1,'Distant grip moved door'
 start=ev(G,'var d=UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.WatchDemoController>().Doors.Door(2);var p=d.transform.InverseTransformPoint(d.Handle.position);return new[]{p.x,p.y,p.z};')
 def point(root,a):return ev(root,'var d=UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.WatchDemoController>().Doors.Door(2);var p=d.transform.TransformPoint(UnityEngine.Quaternion.Euler(0,'+str(a)+'f,0)*new UnityEngine.Vector3('+','.join(str(x)+'f' for x in start)+'));return new[]{p.x,p.y,p.z};')
 hand(G,point(G,0));time.sleep(.2);command(G,True);time.sleep(.1);assert facts(H)['holder']==facts(G)['own'],'Guest grip never obtained authority'
 for i in range(1,31):hand(G,point(G,-i*2.8));time.sleep(.065);command(G,True)
 command(G,False);wait(lambda:facts(H)['door']< -75 and facts(G)['door']< -75,'guest swing replicated');hand(G,[1.27,11.0,.15]);time.sleep(.5);record('guest opens glass door; both agree')
 # Closing from the other client exercises release and new ownership.
 start=ev(H,'var d=UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.WatchDemoController>().Doors.Door(2);var p=d.transform.InverseTransformPoint(d.Handle.position);return new[]{p.x,p.y,p.z};')
 hand(H,point(H,0));time.sleep(.2);command(H,True);time.sleep(.1);assert facts(H)['holder']==facts(H)['own'],'Host grip never obtained authority'
 closeArc=-facts(H)['door'];print('Closing arc after grip',closeArc,flush=True)
 for i in range(1,41):
  hand(H,point(H,closeArc*i/40));time.sleep(.065);command(H,True)
  if i%10==0:record('closing swing '+str(i))
 for i in range(10):command(H,True);time.sleep(.05)
 command(H,False);hand(H,[1.37,11.0,.15]);time.sleep(.5);record('released closed door');wait(lambda:abs(facts(H)['door'])<4 and abs(facts(G)['door'])<4,'host closes');record('host closes after guest release')
 ev(H,'UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.WatchDemoController>().State.Engine.Reset(1,0,false);return true;');time.sleep(1.5);record('outage headlamp state')
 assert all(facts(r)['helmets'] and all(facts(r)['helmets']) for r in (H,G))
 ev(H,'UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.WatchDemoController>().State.Engine.Reset(1,0,true);return true;');time.sleep(1.5);assert all(not any(facts(r)['helmets']) for r in (H,G));record('restored generator extinguishes helmet lamps')
 # A synthetic playback source exercises the real voice filter with live remote poses.
 stage(H,2.0,9.9,0,1.85);stage(G,3.4,9.9,0,1.65);time.sleep(.5)
 ev(H,'var o=new UnityEngine.GameObject("Door audio verification probe");o.AddComponent<UnityEngine.AudioSource>();o.AddComponent<LighthouseKeepers.Net.CrewSpatialVoice>().Actor='+str(facts(G)['own'])+';return true;');time.sleep(.7)
 def audio():return ev(H,'var v=UnityEngine.GameObject.Find("Door audio verification probe").GetComponent<LighthouseKeepers.Net.CrewSpatialVoice>();return new{occluded=v.Occluded,gain=v.TargetGain,cutoff=v.Cutoff};')
 closed=audio();assert closed['occluded'],'Closed glass door did not muffle voice'
 ev(H,'UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.WatchDemoController>().Doors.Door(2).State.Apply(-90);return true;');time.sleep(.8)
 opened=audio();assert not opened['occluded'] and opened['gain']>closed['gain'] and opened['cutoff']>closed['cutoff'],'Opening door did not restore voice'
 (OUT/'door-audio-routing.json').write_text(json.dumps({'closed':closed,'open':opened,'syntheticPlaybackSource':True,'heardByTester':False},indent=2)+'\n')
 (OUT/'transport-result.json').write_text(json.dumps({'passed':True,'scope':'Live Photon two-Editor join, role names, floor/stature packets, distant hand rejection, guest open/host close, replicated helmet power; proximity-voice filter on a synthetic playback source. Staged tracked transforms, not headset ergonomics, full night or latency stress.'},indent=2)+'\n')
except Exception as e:
 (OUT/'transport-result.json').write_text(json.dumps({'passed':False,'error':str(e)},indent=2)+'\n');raise
finally:
 for root in (H,G):
  try:call(root,'editor_stop')
  except Exception:pass
