using UnityEngine;
using UnityEngine.SceneManagement;
using LighthouseKeepers.Core;
namespace LighthouseKeepers.WatchDemo
{
 // Host chooses transitions; guests consume snapshot mode/time. No day rules changed.
 public sealed class AdaptiveMusic:MonoBehaviour
 {
  WatchDemoController watch;AudioPassSettings settings;AudioSource[] deck;AudioSource stings;
  bool continuous,accentObserved,survivalScore;float calmCursor,fadeDuration=2;double safeSince=-1;int previousLesson;
  AudioClip mainLoop,intenseHit;readonly MusicAccentGate accentGate=new();
  public bool ContinuousScore=>continuous;public int OverlayCount {get;private set;}
  public bool OverlayPlaying=>continuous&&deck[1].isPlaying;public float MainTime=>continuous?deck[0].time:0;
  public string MainClip=>survivalScore&&clips!=null?clips[0]?.name:continuous?mainLoop.name:"legacy";
  AudioClip[] clips;AudioClip fixedClip,survivedClip,lostClip,drownedScore;bool horrorDeck;
  int passedShips;int mode=-1,pending=-1,active,day,tasks;double since,nextChange,lastElapsed;float restGain=1,bedOverlayGain=1;float fadeAge=100,nextSting;int pendingFixed;bool failed,sleeping,lobby;
  public int Mode=>mode;public double Since=>since;
  public static int Choose(bool fault,float waterFraction,double darkRemaining,bool dark,double timeRemaining)
   =>!fault?0:waterFraction>.7f||dark&&darkRemaining<20||timeRemaining<60?2:fault?1:0;
  public static int ChooseSurvival(float waterFraction,bool shipWindow,bool failed,float pressureWaterFraction=.58f,float crisisWaterFraction=.80f)
   =>failed||waterFraction>=crisisWaterFraction?2:shipWindow||waterFraction>=pressureWaterFraction?1:0;
  public static bool StormRest(int day,double elapsed,int mode)=>mode!=2&&(elapsed%180)>=140&&(elapsed%180)<140+20+(day*7%21);
  public static AdaptiveMusic Create(WatchDemoController w)
  {
   var s=AudioPassSettings.Current;if(!s||!s.adaptiveMusic)return null;
   var m=w.gameObject.AddComponent<AdaptiveMusic>();m.watch=w;m.Setup(s);return m;
  }
  void Setup(AudioPassSettings s)
  {
   settings=s;clips=new[]{Resources.Load<AudioClip>("AudioPass/calm"),Resources.Load<AudioClip>("AudioPass/tension"),Resources.Load<AudioClip>("AudioPass/crisis")};
   bool survival=lobby||watch&&watch.State.Survival;survivalScore=survival;
   if(survival){
    clips[0]=Resources.Load<AudioClip>("Aether/calm-watch")??clips[0];
    var pressure=Resources.Load<AudioClip>("WatchMusic/pressure");
    if(pressure)clips[1]=clips[2]=pressure;
   }
   fadeDuration=s.crossfadeSeconds;
   if(s.demoSoundtrack&&!survival)for(int i=0;i<3;i++)clips[i]=Resources.Load<AudioClip>("DemoHorror/"+new[]{"calm","tension","crisis"}[i])??clips[i];
   drownedScore=s.demoSoundtrack?clips[2]:Resources.Load<AudioClip>("S5Audio/DrownedHorror/score");
   deck=new[]{Source("Adaptive music A"),Source("Adaptive music B")};foreach(var d in deck){d.loop=true;d.priority=180;KeeperAudioMix.Route(d,"Music");}
   mainLoop=s.providedSoundtrack&&!survival?Resources.Load<AudioClip>("PlayerScore/main-loop"):null;intenseHit=s.providedSoundtrack&&!survival?Resources.Load<AudioClip>("PlayerScore/intense-hit"):null;
   continuous=mainLoop&&intenseHit;
   if(continuous){deck[0].clip=mainLoop;deck[1].clip=intenseHit;deck[1].loop=false;}
   stings=Source("Short watch stings");stings.priority=50;
   fixedClip=Resources.Load<AudioClip>("AudioPass/sting_fixed");survivedClip=Resources.Load<AudioClip>("AudioPass/sting_survived");lostClip=Resources.Load<AudioClip>("AudioPass/sting_lost");
  }
  AudioSource Source(string name){var g=new GameObject(name);g.transform.SetParent(transform,false);var a=g.AddComponent<AudioSource>();a.playOnAwake=false;a.spatialBlend=0;return a;}
  void Update()
  {
   if(lobby){if(!deck[0].isPlaying&&deck[0].clip)deck[0].Play();return;}
   var s=watch.State;if(s==null)return;
   if(day!=s.Day||s.Elapsed<lastElapsed-.01){day=s.Day;tasks=s.CompletedTasks;passedShips=s.Ships?.PassedMask??0;failed=sleeping=false;pendingFixed=0;pending=-1;since=s.Elapsed;safeSince=-1;if(!survivalScore){mode=-1;if(!continuous)foreach(var d in deck)d.Stop();}horrorDeck=false;accentObserved=false;}
   lastElapsed=s.Elapsed;
   if(!s.RemoteReplica)
   {
    float height=s.Tuning?s.Tuning.failWaterHeightM:.55f;
    int wanted=survivalScore?ChooseSurvival(Mathf.Max(0,watch.WaterHeight)/height,s.AimingShip>=0,s.Failed,settings.pressureWaterFraction,settings.crisisWaterFraction):Choose(!s.Complete,Mathf.Max(0,watch.WaterHeight)/height,s.BeaconDarkRemaining,!s.BeaconShining&&s.BeaconDarkLimit>0,s.Duration-s.Elapsed);
    if(survivalScore){
     // Calm work is not danger. Allow a clear recovery period before returning
     // to the long-form track, so a wavering gauge cannot flip songs repeatedly.
     if(wanted<mode){if(safeSince<0)safeSince=s.Elapsed;if(s.Elapsed-safeSince<settings.calmReturnSeconds)wanted=mode;}
     else safeSince=-1;
    }
    if(!survivalScore&&s.Storm!=null&&s.Storm.Stage==4&&!s.Complete)wanted=2;
    if(!survivalScore&&s.Tension!=null)wanted=s.Tension.MusicLayer;
    if(mode<0)Transition(wanted,s.Elapsed,0);
    if(wanted!=mode&&wanted!=pending)
    {
     pending=wanted;float bar=survivalScore?(wanted==0?settings.calmPhraseSeconds:2):settings.demoSoundtrack?2:settings.barSeconds[Mathf.Clamp(mode,0,2)];
     nextChange=survivalScore&&wanted==2?s.Elapsed:since+(System.Math.Floor((s.Elapsed-since)/bar)+1)*bar;
    }
    if(wanted==mode)pending=-1;
    if(pending>=0&&s.Elapsed>=nextChange){Transition(pending,nextChange,0);pending=-1;}
   }
   bool wantedHorror=!survivalScore&&!continuous&&drownedScore&&s.Drowned!=null&&DrownedHorror.ScoreWanted(s.Drowned.Phase,DrownedAppearance.Sightings,watch.Sleeping||s.Failed);
   if(wantedHorror!=horrorDeck){horrorDeck=wantedHorror;if(horrorDeck)SetDeck(drownedScore,(float)System.Math.Max(0,s.Elapsed-s.Drowned.Since));else if(mode>=0)SetDeck(clips[mode],(float)System.Math.Max(0,s.Elapsed-since));}
   if(continuous){if(!deck[0].isPlaying&&deck[0].clip)deck[0].Play();PollIntenseBeats();bedOverlayGain=Mathf.MoveTowards(bedOverlayGain,OverlayPlaying?.85f:1,Time.unscaledDeltaTime*(OverlayPlaying?2:.25f));deck[0].volume=settings.providedMusicVolume*bedOverlayGain;deck[1].volume=settings.intenseOverlayVolume;}
   else {
   fadeAge+=Time.unscaledDeltaTime;float t=Mathf.Clamp01(fadeAge/Mathf.Max(.1f,fadeDuration));
   // Survival keeps its score throughout the watch; the old storm-rest window
   // otherwise muted it for 20+ seconds every three minutes.
   float restTarget=!survivalScore&&!horrorDeck&&StormRest(s.Day,s.Elapsed,mode)?(settings.demoSoundtrack?.3f:0):1;restGain=Mathf.MoveTowards(restGain,restTarget,Time.unscaledDeltaTime/(mode==2?.5f:2));float rest=restGain;
   if(mode>=0&&!deck[active].isPlaying&&deck[active].clip)deck[active].Play();
   deck[active].volume=rest*Gain(deck[active].clip)*Mathf.Sin(t*Mathf.PI*.5f);deck[1-active].volume=rest*Gain(deck[1-active].clip)*Mathf.Cos(t*Mathf.PI*.5f);
   if(t>=1)deck[1-active].Stop();
   }
   int shipMask=s.Ships?.PassedMask??0;
   if((shipMask&~passedShips)!=0&&survivedClip){stings.Stop();stings.PlayOneShot(survivedClip,settings.stingVolume);nextSting=Time.unscaledTime+survivedClip.length;}
   passedShips=shipMask;
   if(s.CompletedTasks>tasks)pendingFixed+=s.CompletedTasks-tasks;tasks=s.CompletedTasks;
   if(pendingFixed>0&&Time.unscaledTime>=nextSting&&fixedClip){pendingFixed--;stings.PlayOneShot(fixedClip,settings.stingVolume);nextSting=Time.unscaledTime+fixedClip.length;}
   if(s.Failed&&!failed&&lostClip)stings.PlayOneShot(lostClip,settings.stingVolume);failed=s.Failed;
  }
  void Transition(int next,double at,float age)
  {
   if(!clips[next]&&!continuous)return;fadeDuration=survivalScore?(next==2?settings.crisisCrossfadeSeconds:settings.calmCrossfadeSeconds):settings.crossfadeSeconds;mode=next;since=at;
   if(!horrorDeck){bool unchanged=deck[active].clip==clips[next]&&deck[active].isPlaying;SetDeck(clips[next],age);if(!unchanged)fadeAge=age;}
  }
  float Gain(AudioClip clip)=>survivalScore?(clip==clips[0]?settings.calmWatchVolume:settings.survivalPressureVolume):settings.musicVolume;
  void SetDeck(AudioClip clip,float age)
  {
   if(continuous){if(!deck[0].isPlaying){deck[0].time=age%mainLoop.length;deck[0].Play();}return;}if(!clip)return;
   if(deck[active].clip==clip&&deck[active].isPlaying)return;
   if(survivalScore&&deck[active].clip==clips[0])calmCursor=deck[active].time;
   active=1-active;var a=deck[active];a.Stop();a.clip=clip;
   a.time=survivalScore?(clip==clips[0]?calmCursor%clip.length:(settings.survivalPressureCueSeconds+age)%clip.length):age%clip.length;a.volume=0;a.Play();fadeAge=0;
  }
  // The second existing deck is the five-second accent, never another looping song.
  public bool RequestAccent(double eventAge=0)
  {
   if(!continuous||lobby||!accentGate.Try(Time.unscaledTime,eventAge,settings.intenseOverlaySpacing,deck[1].isPlaying))return false;
   deck[1].time=(float)eventAge;deck[1].volume=settings.intenseOverlayVolume;deck[1].Play();OverlayCount++;return true;
  }
  void PollIntenseBeats()
  {
   var s=watch.State;int lesson=s.Recovery.Lesson;
   if(accentObserved){
    if(lesson==3&&previousLesson!=3&&DrownedAppearance.Sightings)RequestAccent(s.Recovery.LessonAge);
   }
   // Routine faults, ship windows, mistakes and task completions are not jump scares.
   // DrownedHorror explicitly requests the other accepted accent: a visible reveal.
   accentObserved=true;previousLesson=lesson;
  }
  public void Capture(WatchSnapshot s)
  {
   s.musicMode=Mathf.Max(0,mode);s.musicSince=System.Math.Clamp(since,0,s.elapsed);
   if(s.sleeping&&!sleeping&&survivedClip)stings.PlayOneShot(survivedClip,settings.stingVolume);sleeping=s.sleeping;
  }
  public void Apply(WatchSnapshot s)
  {
   if(day!=s.day||s.elapsed<lastElapsed-.01)passedShips=watch.State.Ships?.PassedMask??0;
   day=s.day;lastElapsed=s.elapsed;
   if(s.musicMode!=mode||System.Math.Abs(s.musicSince-since)>.01)Transition(s.musicMode,s.musicSince,(float)System.Math.Max(0,s.elapsed-s.musicSince));
   if(s.sleeping&&!sleeping&&survivedClip)stings.PlayOneShot(survivedClip,settings.stingVolume);sleeping=s.sleeping;
  }
  // Solo also gets the survived sting without requiring a network Capture call.
  public void Survived(){if(!sleeping&&survivedClip)stings.PlayOneShot(survivedClip,settings.stingVolume);sleeping=true;}
  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]static void InstallLobby()
  {SceneManager.sceneLoaded-=Lobby;SceneManager.sceneLoaded+=Lobby;Lobby(SceneManager.GetActiveScene(),LoadSceneMode.Single);}
  static void Lobby(Scene scene,LoadSceneMode unused)
  {
   var s=AudioPassSettings.Current;if(!s||!s.adaptiveMusic||scene.name!="LK_NetworkLobby")return;
   var m=new GameObject("Quiet lobby calm drone").AddComponent<AdaptiveMusic>();m.lobby=true;m.Setup(s);
   var a=m.deck[0];a.clip=m.continuous?m.mainLoop:m.clips[0];a.volume=m.survivalScore?s.calmLobbyVolume:s.lobbyVolume;a.Play();
  }
 }
}
