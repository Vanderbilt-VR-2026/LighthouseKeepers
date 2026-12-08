"""Two muted Editors, actual Photon transport, staged poses. Not a headset test."""
import argparse,json,time,urllib.request
from pathlib import Path
p=argparse.ArgumentParser();p.add_argument('--project',type=Path,required=True);p.add_argument('--peer',type=Path,required=True);a=p.parse_args();H=a.project.resolve();G=a.peer.resolve();OUT=H/'Docs/Verification/Wartime';OUT.mkdir(parents=True,exist_ok=True)
assert H!=G
P='LighthouseKeepers.Editor.WartimeTransportProbe.'
def ev(root,code):
 d=json.loads((root/'Library/Pipeline/.unity-pipeline-port').read_text());q=urllib.request.Request('http://127.0.0.1:'+str(d['port'])+'/api/exec',data=json.dumps({'command':'eval','parameters':{'code':code}}).encode(),headers={'Authorization':'Bearer '+d['evalToken'],'Content-Type':'application/json'})
 with urllib.request.urlopen(q,timeout=55) as r:v=json.load(r)
 if not v.get('success'):raise RuntimeError(str(v))
 r=v['result']
 if not r.get('success'):raise RuntimeError(str(r))
 return r['result']
def wait(fn,label,seconds=150):
 end=time.monotonic()+seconds;last=''
 while time.monotonic()<end:
  try:
   v=fn()
   if v:return v
  except Exception as e:last=str(e)[:300]
  time.sleep(.5)
 raise RuntimeError(label+' '+last)
def click(r,n):return ev(r,'UnityEngine.GameObject.Find("'+n+'").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();return true;')
def status(r):return ev(r,'var t=UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.Net.CrewLobbyTransport>();var w=UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.WatchDemoController>();return new{online=t&&t.IsOnline,code=t?t.SessionName:"",players=t?t.Players.Count:0,ready=w&&w.State.Coop!=null&&w.State.Coop.Ready};')
def facts(r):return ev(r,'var w=UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.WatchDemoController>();var s=LighthouseKeepers.Net.CrewPoseStream.Active;return new{frame=UnityEngine.JsonUtility.ToJson(w.War.Frame),score=w.War.Score,own=s.Channel.LocalActorId,head=UnityEngine.Camera.main.transform.position.ToString(),rootY=UnityEngine.Object.FindAnyObjectByType<Unity.XR.CoreUtils.XROrigin>().transform.position.y,briefing=UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.InWorldBriefing>().IsOpen,shipLost=w.State.Ships.Lost,stateBytes=System.Text.Encoding.UTF8.GetByteCount(w.CaptureState()),power=w.State.Power.ToString(),poseActors=System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Select(s.Channel.Runner.ActivePlayers,p=>s.Sample(p.RawEncoded,out var pose)?pose.Actor:0))};')
def frame(r):return json.loads(facts(r)['frame'])
def probe(r,code):return ev(r,P+code+';return true;')
events=[]
def record(name):
 e={'event':name,'host':facts(H),'guest':facts(G)};events.append(e);(OUT/'transport-events.json').write_text(json.dumps(events,indent=2)+'\n');print(name,flush=True)
try:
 for root in [H,G]:
  wait(lambda:ev(root,'return UnityEditor.EditorApplication.isPlaying&&UnityEngine.GameObject.Find("Play")!=null;'),'lobby ready')
  ev(root,'UnityEditor.EditorUtility.audioMasterMute=true;LighthouseKeepers.Core.WatchModeSelection.Selected=LighthouseKeepers.Core.KeeperGameMode.Survival;UnityEngine.PlayerPrefs.SetInt(LighthouseKeepers.Core.WartimeTuning.Preference,'+('1' if root==H else '0')+');LighthouseKeepers.Lobby.CrewDuties.Preference=LighthouseKeepers.Lobby.CrewDuty.'+('Lightkeeper' if root==H else 'Machinist')+';return true;')
 click(H,'Play');click(H,'HostPlay');wait(lambda:status(H)['online'],'host');code=status(H)['code'];click(G,'Play');click(G,'JoinChoice');ev(G,'UnityEngine.GameObject.Find("CrewCodeInput").GetComponent<TMPro.TMP_InputField>().text="'+code+'";return true;');click(G,'JoinCrewCode');wait(lambda:status(H)['players']==2,'join')
 click(H,'StartCrew');wait(lambda:status(H)['ready'] and status(G)['ready'],'watch ready')
 wait(lambda:frame(H)['flags']==31 and frame(G)['flags']==31,'host feature policy')
 for root in [H,G]:
  f=facts(root);assert f['rootY']>9.7 and not f['briefing'],f
 record('host preview policy overrides guest local preference and places both on gallery')
 for root in [H,G]:probe(root,'Begin()')
 probe(H,'Hold(1,true,false,false,true)');probe(G,'Hold(0,true,false,true,true)')
 wait(lambda:frame(G)['struck'],'replicated lightning and outage',45)
 assert facts(H)['power']==facts(G)['power']=='Off'
 wait(lambda:frame(G)['mines'][0]['status']==1,'first mine',40)
 time.sleep(1);assert frame(H)['shotSerial']==0,'One hand fired gun'
 record('single-hand fire rejected; cold strike and first mine agree')
 probe(G,'Hold(0,true,true,false,true)');wait(lambda:frame(H)['gunActor']==facts(G)['own'],'guest lease')
 probe(H,'Hold(0,true,true,false,true)');time.sleep(.8);assert frame(H)['gunActor']==facts(G)['own'],'Host stole held gun'
 probe(H,'Release()');probe(H,'Hold(1,true,false,false,true)')
 probe(G,'Hold(0,true,true,true,true)');wait(lambda:frame(H)['lessonCleared'] and frame(G)['lessonCleared'],'guest hit replicated')
 assert facts(H)['score']==facts(G)['score']==10
 record('guest aimed hit and score replicated; authenticated actors replace packet identity')
 probe(G,'Release()');wait(lambda:frame(H)['gunActor']==0 and frame(G)['gunActor']==0,'release')
 probe(H,'Release()');probe(H,'Hold(0,true,true,false,true)');wait(lambda:frame(G)['gunActor']==facts(H)['own'],'other keeper regrips')
 probe(H,'Hold(0,true,true,false,false)');wait(lambda:frame(G)['gunActor']==0,'lease expires without commands')
 record('release role exchange and lost-input lease expiry')
 probe(G,'ReachForFlare()');time.sleep(.8);probe(G,'GripFlare()')
 wait(lambda:ev(H,'var g=UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.WatchFlareGun>();return g.GetComponent<LighthouseKeepers.Net.FusionGrabBinding>().Owner;')==facts(G)['own'],'guest pistol lease')
 time.sleep(.6);probe(G,'FireFlare()');wait(lambda:frame(H)['flareFired'] and frame(G)['flareFired'],'shared parachute flare')
 probe(G,'DropFlare()');time.sleep(3)
 assert frame(H)['flareAt']==frame(G)['flareAt'];assert ev(G,'return UnityEngine.Shader.GetGlobalVector("_LK_WarFlare").w;')>.9
 record('guest XRI pistol selection shoots one shared parachute signal and releases')
 ev(H,'var w=UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.WatchDemoController>();w.War.FinishWatch();return true;')
 wait(lambda:frame(G)['watchesSurvived']==1,'dawn score sync')
 assert facts(H)['score']==facts(G)['score']==60
 wait(lambda:frame(G)['attackStarted'],'separate tanker event',60);assert not facts(H)['shipLost'] and not facts(G)['shipLost']
 record('host dawn totals and outer-channel attack replicated without convoy loss')
 # A disconnected keeper cannot retain a mounted station.
 probe(G,'Hold(0,true,true,false,true)');wait(lambda:frame(H)['gunActor']==facts(G)['own'],'guest gun before disconnect')
 ev(G,'UnityEditor.EditorApplication.isPlaying=false;return true;');wait(lambda:frame(H)['gunActor']==0,'disconnect clears gun',30)
 result={'passed':True,'scope':'Live two-Editor Photon host/join, mismatched local preview settings, synchronized cold strike, mine, two-hand validation, guest hit, exclusive mount/release/timeout, actual XRI pistol lease and shared flare, score and attack snapshots, disconnect. Staged poses, not natural headset use or latency stress. Dawn callback explicitly invoked; not a complete physical watch.','events':len(events)}
 (OUT/'transport-result.json').write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result),flush=True)
except Exception as e:
 (OUT/'transport-result.json').write_text(json.dumps({'passed':False,'error':str(e)},indent=2)+'\n');raise
finally:
 for r in [H,G]:
  try:ev(r,'UnityEngine.PlayerPrefs.SetInt(LighthouseKeepers.Core.WartimeTuning.Preference,1);return true;')
  except Exception:pass
