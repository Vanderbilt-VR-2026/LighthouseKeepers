using UnityEngine;using Unity.XR.CoreUtils;using LighthouseKeepers.Core;using LighthouseKeepers.Lobby;
namespace LighthouseKeepers.WatchDemo
{
 public sealed partial class WartimeDirector:MonoBehaviour
 {
  public WartimeDefense Defense {get;private set;}
  Transform ocean;int savedBest;
  WatchDemoController watch;WartimeState model;WartimeSky sky;Transform head;double lastProgress,nextReminder;string progressInstruction="";int progressStamp,shownDay;bool observedStrike;
  public WartimeFrame Frame=>model.Frame;public bool Active=>Frame.flags!=0;
  public static WartimeDirector Create(WatchDemoController w,Transform eyes)
  {
   if(!w.State.Survival)return null;var d=w.gameObject.AddComponent<WartimeDirector>();d.watch=w;d.head=eyes;
   d.model=new WartimeState(WartimeTuning.Current,w.State.Day,WartimeTuning.Current.Selected?WartimeTuning.Current.Flags:0,UnityEngine.Random.Range(1,int.MaxValue));
   d.model.Frame.bestScore=d.savedBest=PlayerPrefs.GetInt("LK.Wartime.Best",0);var sea=GameObject.Find(StormSeascape.OceanName);if(sea)d.ocean=sea.transform;
   d.shownDay=w.State.Day;d.sky=WartimeSky.Create(d);d.Defense=WartimeDefense.Create(d,w);d.Defense.gameObject.SetActive(d.Frame.Has(2));WartimeSpectacle.Create(d);WartimeMusic.Create(d);WartimeFlare.Create(d);d.nextReminder=WartimeTuning.Current.idleReminderSeconds;
   if(w.State.Coop==null&&w.GalleryArrival)d.PlaceArrival(true);return d;
  }
  public void PlaceArrival(bool gun)
  {
   var rig=head.GetComponentInParent<XROrigin>();if(!rig)return;var body=rig.GetComponent<CharacterController>();bool on=body&&body.enabled;if(body)body.enabled=false;
   rig.transform.SetPositionAndRotation(gun?WartimeTuning.Current.gunSpawn:WartimeTuning.Current.searchSpawn,Quaternion.Euler(0,-65,0));
   if(body)body.enabled=on;Physics.SyncTransforms();
  }
  public string Instruction {
   get {if(Frame.attackStarted&&Frame.clock-Frame.attackAt<WartimeTuning.Current.torpedoSeconds+5){
     if(Frame.clock-Frame.attackAt<WartimeTuning.Current.torpedoSeconds)return "Torpedo in the outer channel.\nOur convoy is still offshore.";
     if(!Tutorial)return "Restore power together.\nGo downstairs to FLOOR 2.";
    }
    if(Frame.Has(4)&&Frame.day==1&&Frame.lessonCleared&&!Frame.attackStarted&&Frame.clock<75)return "Look beyond the mine.\nWatch the tanker offshore.";
    if(Tutorial&&Frame.clock>=WartimeTuning.Current.firstMineSeconds){
     int actor=(watch.State.Coop as ICoopKeeperLocations)?.LocalActor??1;
     bool spot=Frame.searchActor==actor||Frame.gunActor!=actor&&watch.State.Coop!=null&&watch.CurrentDuty==CrewDuty.Lightkeeper;
     if(spot)return Frame.searchActor!=0?"Sweep the beam onto the mine.\nKeep it lit for your partner.":"Hold the searchlight handle.\nSqueeze a SIDE GRIP.";
     return Frame.gunActor!=0?"Aim the ring at the marked mine.\nHold an INDEX TRIGGER to fire.":"Hold BOTH gun handles.\nSqueeze the SIDE GRIPS.";}
    if(Frame.Has(2)&&Frame.lessonCleared&&Frame.day==1&&!watch.State.Engine.Running){if(ObjectiveHud.FloorAt(head.position.y)==2)return null;return "Restore power together.\nGo downstairs to FLOOR 2.";}
    if(model.LiveMines&&!Tutorial)return "Return to the FLOOR 4 GALLERY.\nClear the mines before guiding.";
    if(!Frame.Has(1)||Frame.day!=1||Frame.clock>WartimeTuning.Current.openingSeconds)return null;
    if(!Frame.struck)return "1942. Protect the supply convoy.\nMove with the LEFT STICK.";
    if(Frame.Has(2))return watch.State.Coop!=null&&watch.CurrentDuty==CrewDuty.Lightkeeper?"Power is out. Find the searchlight.\nPut a hand on its handle.":"Power is out. Find the deck gun.\nPut a hand on each handle.";
    return "Restore power together.\nGo downstairs to FLOOR 2.";}
  }
  bool WatchingTanker=>Frame.Has(4)&&Frame.day==1&&Frame.lessonCleared&&!Frame.attackStarted&&Frame.clock<75||Frame.attackStarted&&Frame.clock-Frame.attackAt<WartimeTuning.Current.torpedoSeconds;
  public int GuidanceFloor=>Instruction==null?-1:NeedsSpotter||!Frame.struck||WatchingTanker?4:2;
  public string Location=>GuidanceFloor==4?"FLOOR 4 • GALLERY":"DOWNSTAIRS • FLOOR 2";
  void Update()
  {
   var s=watch.State;if(!Active&&!s.RemoteReplica)return;
   if(!s.ReadOnly){
    if(shownDay!=s.Day){shownDay=s.Day;model.NextWatch(s.Day,UnityEngine.Random.Range(1,int.MaxValue));observedStrike=false;}
    if(ocean)Frame.seaLevel=ocean.position.y;model.ObserveShips(s.Ships?.PassedMask??0);
    if(model.Tick(Time.deltaTime,s.Coop==null||s.Coop.Ready,watch.Sleeping||s.Failed||s.BriefingHeld)){s.EngageWatch();s.Engine?.Reset(Mathf.Max(.8f,s.Engine.Fuel),0,false);}
   }
   if(!s.ReadOnly&&!watch.Sleeping&&!s.Failed&&!s.BriefingHeld&&(s.Coop==null||s.Coop.Ready)){
    model.TryAttack(LookingAt(WartimeTuning.Current.tankerPosition+Vector3.up*5));
    if(s.Ships!=null&&s.Ships.ClearanceGranted&&s.Ships.TrackingShip(s.Elapsed)>=0)model.StartWave();
    if(model.LiveMines&&s.Ships!=null)s.Ships.HoldForDefense(System.Math.Max(0,s.Elapsed-Time.deltaTime),s.Elapsed,20,90);
    var helper=watch.GetComponent<CrewCompanion>();if(s.Coop==null&&helper&&helper.Active&&Vector3.Distance(helper.Position,WartimeTuning.Current.searchSpawn)<1.4f)model.SoloSpot();
    if(s.Ships!=null&&model.ConvoyImpact(s.Ships.AnyWindow(s.Elapsed))&&Frame.impacts>=2)s.Ships.WreckFromMine(s.Elapsed);
   }
   if(Frame.struck&&!observedStrike){observedStrike=true;if(Frame.clock-WartimeTuning.Current.strikeSeconds<2)sky.Strike();}
   sky.Sample(Frame);
   if(Frame.Has(16)&&Frame.bestScore>savedBest){savedBest=Frame.bestScore;PlayerPrefs.SetInt("LK.Wartime.Best",savedBest);PlayerPrefs.Save();}
   if(!watch.ObjectivePresentationBlocked){
    int key=System.HashCode.Combine((int)watch.CurrentInstruction,s.Pipe.TurnsDone,s.Pipe.BoltsDone,(int)(s.Engine.Fuel*20),s.Engine.Pulls,s.Radio.CodeProgress,ObjectiveHud.FloorAt(head.position.y));string instruction=Instruction;
    if(progressStamp!=key||progressInstruction!=instruction){progressStamp=key;progressInstruction=instruction;lastProgress=Frame.clock;nextReminder=Frame.clock+WartimeTuning.Current.idleReminderSeconds;}
    if(Frame.clock>=nextReminder&&Frame.clock-lastProgress>=WartimeTuning.Current.idleReminderSeconds){watch.GetComponent<ObjectiveHud>()?.RevealFor(8);nextReminder=Frame.clock+WartimeTuning.Current.repeatReminderSeconds;}
   }
  }
  bool LookingAt(Vector3 point){if(Vector3.Angle(head.forward,point-head.position)<75)return true;var positions=watch.State.Coop as ICoopKeeperLocations;var views=watch.State.Coop as ICoopKeeperViews;if(positions!=null&&views!=null){positions.Locations(out int a,out var p,out int b,out var q);if(a!=0&&views.View(a,out var f)&&Vector3.Angle(f,point-p)<75)return true;if(b!=0&&views.View(b,out var g)&&Vector3.Angle(g,point-q)<75)return true;}return false;}
  public int Score=>model.Score;
  public string BoardScore=>Frame.Has(16)?$"SHIPS {Frame.shipsSaved} · MINES {Frame.totalMines} · WATCHES {Frame.watchesSurvived}\nSCORE {Score} · BEST {Frame.bestScore}":null;
  public string DawnSummary=>Frame.Has(16)?$"WATCH {Frame.lastWatchDay} COMPLETE\n{Frame.lastWatchShips} {(Frame.lastWatchShips==1?"ship":"ships")} guided\n{Frame.lastWatchMines} mines cleared\nCREW SCORE {Score} · BEST {Frame.bestScore}":null;
  public void FinishWatch(){if(!watch.State.ReadOnly){model.ObserveShips(watch.State.Ships?.PassedMask??0);model.FinishWatch();}}
  public bool FlareAvailable=>model.FlareAvailable;
  public bool FlareLoaded=>model.FlareLoaded;
  public float FlareLight=>model.FlareLight;
  public float FlareAge=>model.FlareAge;
  public Vector3 FlarePosition=>model.FlarePosition;
  public bool FireParachute(Vector3 point,Vector3 forward)=>!watch.State.ReadOnly&&!watch.State.Failed&&!watch.Sleeping&&model.FireFlare(point,forward);
  public bool Tutorial=>model.Tutorial;
  public bool NeedsSpotter=>model.LiveMines||Tutorial;
  public Vector3 MinePosition(int i)=>model.MinePosition(i);
  public bool CanSeeMine(int i)=>model.CanSeeMine(i);
  public bool Control(int actor,int tool,Vector3 l,Vector3 r,bool lg,bool rg,bool fire,bool held)=>!watch.State.ReadOnly&&!watch.State.Failed&&!watch.Sleeping&&!watch.State.BriefingHeld&&model.Control(actor,tool,l,r,lg,rg,fire,held);
  public void Release(int actor)=>model.Leave(actor);
  public bool Apply(WartimeFrame value){bool retry=value!=null&&value.day==1&&Frame.day==1&&value.clock+1<Frame.clock;if(!model.Apply(value))return false;Defense.gameObject.SetActive(value.Has(2));if(retry&&watch.GalleryArrival)PlaceArrival(watch.State.Coop==null||watch.CurrentDuty==CrewDuty.Machinist);return true;}
  public void ResetWatch(){model.NextWatch(watch.State.Day,UnityEngine.Random.Range(1,int.MaxValue));shownDay=watch.State.Day;observedStrike=false;progressInstruction="";progressStamp=0;if(watch.GalleryArrival)PlaceArrival(watch.State.Coop==null||watch.CurrentDuty==CrewDuty.Machinist);nextReminder=WartimeTuning.Current.idleReminderSeconds;}
 }
 public sealed partial class WatchDemoController:ICoopArrivalSpawn,ICoopWartimeView
 {
  public bool WarControl(int actor,int tool,Vector3 l,Vector3 r,bool lg,bool rg,bool trigger,bool held)=>War&&War.Control(actor,tool,l,r,lg,rg,trigger,held);
  public void WarActorLeft(int actor){if(War)War.Release(actor);}
  public WartimeDirector War {get;private set;}
  public void AdoptHostArrival(){GetComponent<InWorldBriefing>()?.AdoptHostArrival(GalleryArrival);}
  public bool GalleryArrival=>state!=null&&state.Survival&&state.Day==1&&(War?War.Frame.Has(1):WartimeTuning.Current.Selected&&WartimeTuning.Current.coldOpen);
 }
}
