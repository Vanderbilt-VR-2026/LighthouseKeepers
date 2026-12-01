import json, os, sys, time
from pathlib import Path

sys.path.insert(0, '/Users/aneeshvasamreddy/LighthouseKeepers-Coop-Basics/artifacts/coop')
from mac_pair import call, status

ROOT = Path.cwd()
PEER = Path('/Users/aneeshvasamreddy/LighthouseKeepers-Hallway-QA')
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

def voice(root):
    return ev(root, """var n=UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.HarborRadio>();
var p=UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.PAIntercom>();
var a=p.GetComponentsInChildren<UnityEngine.AudioSource>();string clip="";bool playing=false;
foreach(var s in a)if(s.clip&&s.name.StartsWith("Harbor radio PA voice")){clip=s.clip.name;playing|=s.isPlaying;}
return new{cue=n.Cue,serial=n.Serial,caption=n.Subtitle,clip=clip,playing=playing,muted=UnityEditor.EditorUtility.audioMasterMute};""")

def same_voice(cue):
    h,g=voice(ROOT),voice(PEER)
    return h['cue']==cue and g['cue']==cue and not h['playing'] and not g['playing'] and h['muted'] and g['muted']

def record_voice(label):
    data={'event':label,'host':voice(ROOT),'guest':voice(PEER)}
    print(json.dumps(data),flush=True)
    with (OUT/'voice-events.jsonl').open('a') as f:f.write(json.dumps(data)+'\n')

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
    wait(fuel_pair, 'complementary fuel/assist instructions replicated', 35)
    record('initial fuel handoff')

    def radio_info(root,index):
        return ev(root,'''var o=UnityEngine.GameObject.Find("CREW_RADIO_%d");var r=o.GetComponent<LighthouseKeepers.WatchDemo.HandheldCrewRadio>();
var b=o.GetComponent<LighthouseKeepers.Net.FusionGrabBinding>();var belt=UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.KeeperToolBelt>();
return new{owner=b?b.Owner:0,carried=b&&b.IsCarried,localCarried=r.Carried,selected=r.Grab.isSelected,hipDistance=UnityEngine.Vector3.Distance(o.transform.position,belt.Position(LighthouseKeepers.Core.ToolBeltSlot.Radio))};'''%index)
    for root in (ROOT,PEER):
        wait(lambda: ev(root,'var a=UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.Net.FusionGrabAuthority>();return a&&a.CanInteract;'),'grab registry ready')
    for owner,observer,index in ((PEER,ROOT,0),(ROOT,PEER,1)):
        actor=facts(owner)['me']
        ev(owner,'''var o=UnityEngine.GameObject.Find("CREW_RADIO_%d");var rig=UnityEngine.Object.FindAnyObjectByType<Unity.XR.CoreUtils.XROrigin>();
rig.MoveCameraToWorldLocation(o.transform.position+new UnityEngine.Vector3(0,.7f,-.35f));
var hand=new UnityEngine.GameObject("QA walkie hand %d");hand.transform.position=o.transform.position;var sphere=hand.AddComponent<UnityEngine.SphereCollider>();sphere.isTrigger=true;sphere.radius=.05f;hand.AddComponent<UnityEngine.XR.Interaction.Toolkit.Interactors.XRDirectInteractor>();return true;'''%(index,index))
        time.sleep(1.5)
        ev(owner,'''var h=UnityEngine.GameObject.Find("QA walkie hand %d").GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactors.XRDirectInteractor>();var r=UnityEngine.GameObject.Find("CREW_RADIO_%d").GetComponent<LighthouseKeepers.WatchDemo.HandheldCrewRadio>();
UnityEngine.Object.FindAnyObjectByType<UnityEngine.XR.Interaction.Toolkit.XRInteractionManager>().SelectEnter((UnityEngine.XR.Interaction.Toolkit.Interactors.IXRSelectInteractor)h,(UnityEngine.XR.Interaction.Toolkit.Interactables.IXRSelectInteractable)r.Grab);return true;'''%(index,index))
        wait(lambda: radio_info(owner,index)['owner']==actor and radio_info(owner,index)['selected'] and radio_info(observer,index)['owner']==actor,'walkie ownership acquired',30)
        for attempt in range(2):
            if attempt:
                ev(owner,'''var h=UnityEngine.GameObject.Find("QA walkie hand %d").GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactors.XRDirectInteractor>();var r=UnityEngine.GameObject.Find("CREW_RADIO_%d").GetComponent<LighthouseKeepers.WatchDemo.HandheldCrewRadio>();h.transform.position=r.transform.position;
UnityEngine.Object.FindAnyObjectByType<UnityEngine.XR.Interaction.Toolkit.XRInteractionManager>().SelectEnter((UnityEngine.XR.Interaction.Toolkit.Interactors.IXRSelectInteractor)h,(UnityEngine.XR.Interaction.Toolkit.Interactables.IXRSelectInteractable)r.Grab);return true;'''%(index,index))
                wait(lambda: radio_info(owner,index)['selected'],'walkie regrab',15)
            ev(owner,'''var h=UnityEngine.GameObject.Find("QA walkie hand %d").GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactors.XRDirectInteractor>();var r=UnityEngine.GameObject.Find("CREW_RADIO_%d").GetComponent<LighthouseKeepers.WatchDemo.HandheldCrewRadio>();
UnityEngine.Object.FindAnyObjectByType<UnityEngine.XR.Interaction.Toolkit.XRInteractionManager>().SelectExit((UnityEngine.XR.Interaction.Toolkit.Interactors.IXRSelectInteractor)h,(UnityEngine.XR.Interaction.Toolkit.Interactables.IXRSelectInteractable)r.Grab);return true;'''%(index,index))
            wait(lambda: radio_info(owner,index)['localCarried'] and radio_info(owner,index)['hipDistance']<.05 and radio_info(observer,index)['owner']==actor and radio_info(observer,index)['carried'],'walkie clipped on both peers',30)
        time.sleep(2)
        a,b=radio_info(owner,index),radio_info(observer,index)
        if a['owner']!=actor or b['owner']!=actor or not a['localCarried'] or not b['carried']:raise RuntimeError('walkie lease did not persist on the belt')
        event={'event':'walkie grab, two releases and regrab','actor':actor,'index':index,'owner':a,'observer':b}
        print(json.dumps(event),flush=True)
        with (OUT/'walkie-events.jsonl').open('a') as f:f.write(json.dumps(event)+'\n')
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
    wait(lambda: same_voice(0), 'no engine narration on both peers', 20)
    record_voice('no engine-start narration')
    if facts(ROOT)['mode']!='Survival' or facts(PEER)['mode']!='Survival': raise RuntimeError('Mode was not shared')
    ev(ROOT, '''var w=UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.WatchDemoController>();
var s=w.State;s.OfferStationGrace(LighthouseKeepers.WatchDemo.KeeperStep.GrabWrench);s.Tick(120d);
UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.Flood.FloodController>().SetHeight(.56f);return true;''')
    wait(lambda: same_voice(0), 'no critical-flood narration on both peers', 15)
    record_voice('no critical-flood narration')
    wait(lambda: facts(ROOT)['failed'] and facts(PEER)['failed'], 'flood loss replicated', 30)
    record('flood result on both peers')
    wait(lambda: same_voice(0), 'no flood-loss narration on both peers', 15)
    record_voice('no flood-loss narration')
    if not ev(PEER, 'return UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.WatchDemoController>().RetryDay();'):
        raise RuntimeError('Guest retry command rejected')
    wait(lambda: facts(ROOT)['day']==1 and facts(PEER)['day']==1 and not facts(ROOT)['failed'] and not facts(PEER)['failed'], 'new run replicated', 30)
    record('new run on both peers')
    (OUT/'result.json').write_text(json.dumps({'passed': True, 'scope': 'Real Photon host/join, Survival Day 4 paired generator and pipe assignments, staged water threshold, replicated flood result and guest-requested new run; no Harbor Master narration on either peer, plus both peers each acquire and re-holster a walkie twice. Actions and flood were staged; not a physical-controller, complete-night, voice-chat or headset test.'}, indent=2))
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
