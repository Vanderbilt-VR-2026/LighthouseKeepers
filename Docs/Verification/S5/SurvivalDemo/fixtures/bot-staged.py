import os,sys,time,json
from pathlib import Path
sys.path.insert(0,'/Users/aneeshvasamreddy/LighthouseKeepers-Coop-Basics/artifacts/coop');from mac_pair import call
p=Path.cwd();o=Path(os.environ['LK_TEST_OUT']);o.mkdir(parents=True,exist_ok=False)
def ev(c):return call(p,'eval',{'code':c})['result']
def wait(f,label,seconds=120):
 end=time.monotonic()+seconds
 while time.monotonic()<end:
  try:
   if f():return
  except Exception:pass
  time.sleep(.5)
 raise RuntimeError(label)
original=ev('return new[]{UnityEngine.PlayerPrefs.HasKey("LK.Crew.Duty")?1:0,UnityEngine.PlayerPrefs.GetInt("LK.Crew.Duty",1),UnityEngine.PlayerPrefs.HasKey(LighthouseKeepers.Net.CrewBriefing.Preference)?1:0,UnityEngine.PlayerPrefs.GetInt(LighthouseKeepers.Net.CrewBriefing.Preference,0)};')
try:
 ev('UnityEditor.EditorUtility.audioMasterMute=true;UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/_LighthouseKeepers/Scenes/Development/LK_NetworkLobby.unity");return true;');call(p,'editor_play')
 wait(lambda:ev('UnityEditor.EditorUtility.audioMasterMute=true;UnityEngine.Application.runInBackground=true;return UnityEngine.GameObject.Find("Play")!=null;'),'lobby')
 ev('LighthouseKeepers.Net.CrewLobbyTransport.ForceOfflineForTests=true;LighthouseKeepers.StormWatch.WatchDayLaunch.RequestedDay=1;UnityEngine.GameObject.Find("Play").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();UnityEngine.GameObject.Find("HostPlay").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();return true;')
 ev('UnityEngine.GameObject.Find("StartCrew").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();return true;')
 wait(lambda:ev('return UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.InWorldBriefing>()!=null;'),'offline watch',150)
 ev('UnityEngine.Object.FindAnyObjectByType<LighthouseKeepers.WatchDemo.InWorldBriefing>().Folder.Skip();return true;')
 print(call(p,'run_script',{'file':'Docs/Verification/S5/SurvivalDemo/fixtures/SurvivalBotWorkPlay.cs','entry':'SurvivalBotWorkPlay.Run','args':[str(o)]}),flush=True)
 end=time.monotonic()+360;last=0
 while time.monotonic()<end and not (o/'result.json').exists():
  if time.monotonic()-last>20:
   if (o/'current.txt').exists():print('progress', (o/'current.txt').read_text(),flush=True)
   last=time.monotonic()
  time.sleep(1)
 if not (o/'result.json').exists():raise RuntimeError('bot fixture timed out')
 result=json.loads((o/'result.json').read_text());print('result',json.dumps(result),flush=True)
 if not result['passed']:raise RuntimeError('bot fixture failed: '+result['detail'])
finally:
 try:
  ev('''if(%d==0)UnityEngine.PlayerPrefs.DeleteKey("LK.Crew.Duty");else UnityEngine.PlayerPrefs.SetInt("LK.Crew.Duty",%d);
if(%d==0)UnityEngine.PlayerPrefs.DeleteKey(LighthouseKeepers.Net.CrewBriefing.Preference);else UnityEngine.PlayerPrefs.SetInt(LighthouseKeepers.Net.CrewBriefing.Preference,%d);UnityEngine.PlayerPrefs.Save();return true;'''%tuple(original))
  call(p,'editor_stop')
 except Exception:pass
