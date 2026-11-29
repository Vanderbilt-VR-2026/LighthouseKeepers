import json, os, sys, time
from pathlib import Path

sys.path.insert(0, '/Users/aneeshvasamreddy/LighthouseKeepers-Coop-Basics/artifacts/coop')
from mac_pair import call, status

ROOT = Path.cwd()
PEER = Path('/Users/aneeshvasamreddy/LighthouseKeepers-S5-Peer')
OUT = Path(os.environ['LK_TEST_OUT'])
OUT.mkdir(parents=True, exist_ok=False)

def ev(root, code):
    result = call(root, 'eval', {'code': code})
    if not result.get('success'):
        raise RuntimeError(str(result.get('diagnostics')))
    return result['result']

def wait(test, description, seconds=90):
    until = time.monotonic() + seconds
    while time.monotonic() < until:
        try:
            if test():
                return
        except (OSError, RuntimeError, KeyError, ValueError):
            pass
        time.sleep(.3)
    raise RuntimeError('Timed out: ' + description)

def click(root, name):
    ev(root, 'UnityEngine.GameObject.Find("' + name + '").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();return true;')

def facts(root):
    return ev(root, '''var w=UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.WatchDemoController>();
var s=w.State;var d=s.Director;var id=UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.Net.WatchCoopSession>().LocalActor;
return new{day=s.Day,me=id,firstActor=d.FirstActor,secondActor=d.SecondActor,first=d.First.ToString(),second=d.Second.ToString(),
mine=d.ForActor(id).ToString(),partner=d.Partner(id).ToString(),fuel=s.Engine.Fuel,pulls=s.Engine.Pulls,running=s.Engine.Running,
helper=s.StartAssist.Holder,failed=s.Failed,mode=s.Mode.ToString(),water=w.WaterHeight,valid=s.Capture(w.WaterHeight).Valid()};''')

def record(event):
    data = {'event': event, 'host': facts(ROOT), 'guest': facts(PEER)}
    print(json.dumps(data), flush=True)
    with (OUT/'events.jsonl').open('a') as f:
        f.write(json.dumps(data) + '\n')

try:
    for root in (ROOT, PEER):
        ev(root, 'UnityEditor.EditorUtility.audioMasterMute=true;UnityEditor.AssetDatabase.Refresh();return true;')
        wait(lambda: ev(root, 'UnityEditor.EditorUtility.audioMasterMute=true;UnityEngine.Application.runInBackground=true;return !UnityEditor.EditorApplication.isCompiling&&!UnityEditor.EditorUtility.scriptCompilationFailed;'), 'compile')
        if ev(root, 'return UnityEditor.EditorApplication.isPlaying;'):
            call(root, 'editor_stop')
            wait(lambda: not ev(root, 'return UnityEditor.EditorApplication.isPlaying;'), 'stop')
        ev(root, 'LighthouseKeepers.Net.CrewLobbyTransport.ForceOfflineForTests=false;UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/_LighthouseKeepers/Scenes/Development/LK_NetworkLobby.unity");return true;')
        call(root, 'editor_play')
        wait(lambda: ev(root, 'UnityEditor.EditorUtility.audioMasterMute=true;return UnityEngine.GameObject.Find("Play")!=null;'), 'lobby')
    click(ROOT, 'Play'); click(ROOT, 'HostPlay')
    wait(lambda: status(ROOT)['online'], 'host online')
    code = status(ROOT)['code']
    click(PEER, 'Play'); click(PEER, 'JoinChoice')
    ev(PEER, 'UnityEngine.GameObject.Find("CrewCodeInput").GetComponent<TMPro.TMP_InputField>().text="' + code + '";return true;')
    click(PEER, 'JoinCrewCode')
    wait(lambda: len(status(ROOT)['players']) == 2, 'guest joined')
    ev(ROOT, 'LighthouseKeepers.StormWatch.WatchDayLaunch.RequestedDay=4;return true;')
    click(ROOT, 'StartCrew')
    wait(lambda: bool(status(ROOT)['snapshot']) and bool(status(PEER)['snapshot']), 'both entered watch', 120)
    for root in (ROOT, PEER):
        ev(root, 'UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.InWorldBriefing>().Folder.Skip();return true;')
    wait(lambda: not ev(ROOT, 'return UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.WatchDemoController>().State.BriefingHeld;'), 'briefing')
    def fuel_pair():
        h, g = facts(ROOT), facts(PEER)
        return sorted([h['first'],h['second']]) == ['Fuel','HoldStarterAssist'] and h['first']==g['first'] and h['second']==g['second']
    wait(fuel_pair, 'complementary fuel/assist instructions replicated')
    record('initial fuel handoff')
    ev(ROOT, 'var s=UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.WatchDemoController>().State;s.EngageWatch();for(int i=0;i<160;i++)s.PourFuel(.1f);return true;')
    def assigned():
        h, g = facts(ROOT), facts(PEER)
        return h['day'] == g['day'] == 4 and sorted([h['first'],h['second']]) == ['HoldStarterAssist','Starter'] and h['first'] == g['first'] and h['second'] == g['second'] and h['firstActor'] == g['firstActor'] and h['secondActor'] == g['secondActor']
    wait(assigned, 'complementary assignments replicated')
    record('paired instructions')
    # Stage the physical actions on the host; this fixture tests the real transport
    # and replicated objectives, not human hand reach or XRI input.
    r = ev(ROOT, '''var w=UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.WatchDemoController>();var s=w.State;var d=s.Director;
int worker=d.First==LighthouseKeepers.WatchDemo.KeeperStep.Starter?d.FirstActor:d.SecondActor;
int helper=worker==d.FirstActor?d.SecondActor:d.FirstActor;
for(int i=0;i<3;i++){for(int j=0;j<100&&!s.StarterInWindow;j++)s.Tick(.05);s.HoldStartAssist(helper,true);if(!s.PullStarterAs(worker))return false;s.Tick(.4);}
return s.Engine.Running;''')
    if not r: raise RuntimeError('staged paired start failed')
    wait(lambda: facts(PEER)['running'] and facts(ROOT)['running'], 'engine replicated')
    def pipe_pair():
        h, g = facts(ROOT), facts(PEER)
        return sorted([h['first'],h['second']]) == ['GrabWrench','HoldValve'] and h['first'] == g['first'] and h['second'] == g['second'] and h['firstActor'] == g['firstActor'] and h['secondActor'] == g['secondActor']
    wait(pipe_pair, 'complementary pipe instructions replicated')
    record('pipe instructions after engine')
    if facts(ROOT)['mode']!='Survival' or facts(PEER)['mode']!='Survival': raise RuntimeError('Mode was not shared')
    log = ev(ROOT, """var s=UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.WatchDemoController>().State;
s.CompleteRepair();var r=s.Radio;r.ToggleMain();r.Tune(r.TargetMHz);s.Tick(3);return new{r.Step,r.MainOn,r.Locked,s.Repaired};""")
    print('radio preparation',json.dumps(log),flush=True)
    if log['Step']!=2: raise RuntimeError('Radio did not reach the code step')
    def code_pair():
        h, g = facts(ROOT), facts(PEER)
        return sorted([h['first'],h['second']]) == ['RadioCode','ReadCode'] and h['first']==g['first'] and h['second']==g['second']
    wait(code_pair, 'split radio instructions replicated',30)
    record('radio reader and operator')
    sent=ev(ROOT, """var s=UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.WatchDemoController>().State;
var r=s.Radio;for(int i=0;i<r.CodeLength;i++)r.PressCode(r.CodeSymbol(i));r.SetMicrophone(true,true);s.Tick(5);return r.Completed;""")
    if not sent: raise RuntimeError('Staged radio transmission failed')
    passed=ev(ROOT, """var s=UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.WatchDemoController>().State;
s.IgniteBeacon(true);for(int i=0;i<2400&&!s.Complete;i++){if(s.AimingShip>=0)s.AlignBeacon(s.ShipWheelTarget);s.Tick(.1);}
return new{s.Complete,s.Failed,passed=s.Ships.PassedMask};""")
    print('ship passage',json.dumps(passed),flush=True)
    if not passed['Complete'] or passed['Failed']: raise RuntimeError('Staged ship passage did not complete')
    wait(lambda:ev(PEER,'return UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.WatchDemoController>().State.Complete;'),'completed watch replicated',30)
    for root in (ROOT,PEER):
        ev(root, """var w=UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.WatchDemoController>();
var rig=UnityEngine.Object.FindAnyObjectByType<Unity.XR.CoreUtils.XROrigin>();rig.MoveCameraToWorldLocation(w.BedPosition);UnityEngine.Physics.SyncTransforms();return true;""")
    wait(lambda: all(ev(p,"""var w=UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.WatchDemoController>();var r=UnityEngine.Object.FindAnyObjectByType<Unity.XR.CoreUtils.XROrigin>();return UnityEngine.Vector3.Distance(r.Camera.transform.position,w.BedPosition)<1.8f;""") for p in (ROOT,PEER)), 'both test rigs at bunk',30)
    time.sleep(1)
    for root in (ROOT,PEER):
        if not ev(root,'return UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.WatchDemoController>().TrySleep();'): raise RuntimeError(root.name+' could not vote to sleep')
    wait(lambda: facts(ROOT)['day']==5 and facts(PEER)['day']==5,'shared sleep advances day on both peers',45)
    record('both wake on next day')
    (OUT/'result.json').write_text(json.dumps({'passed':True,'scope':'Live Photon crew: distinct radio reader/operator objective, staged code/transmission/ship passage, test-teleported bunk votes and shared sleep into Day 5. No physical-grip, voice, complete human session or headset acceptance.'},indent=2))

except Exception as error:
    (OUT/'result.json').write_text(json.dumps({'passed': False, 'error': str(error)}, indent=2))
    raise
finally:
    for root in (ROOT, PEER):
        try:
            if ev(root, 'return UnityEditor.EditorApplication.isPlaying;'):
                call(root, 'editor_stop')
        except Exception:
            pass
