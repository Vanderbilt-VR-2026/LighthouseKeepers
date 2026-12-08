using UnityEngine;using Unity.XR.CoreUtils;using LighthouseKeepers.Core;using LighthouseKeepers.Lobby;
namespace LighthouseKeepers.WatchDemo
{
 public sealed partial class WartimeDirector:MonoBehaviour
 {
  WatchDemoController watch;WartimeState model;WartimeSky sky;Transform head;double lastProgress,nextReminder;string progress="";int shownDay;bool observedStrike;
  public WartimeFrame Frame=>model.Frame;public bool Active=>Frame.flags!=0;
  public static WartimeDirector Create(WatchDemoController w,Transform eyes)
  {
   if(!w.State.Survival)return null;var d=w.gameObject.AddComponent<WartimeDirector>();d.watch=w;d.head=eyes;
   d.model=new WartimeState(WartimeTuning.Current,w.State.Day,WartimeTuning.Current.Selected?WartimeTuning.Current.Flags:0);
   d.shownDay=w.State.Day;d.sky=WartimeSky.Create(d);d.nextReminder=WartimeTuning.Current.idleReminderSeconds;
   if(w.State.Coop==null&&w.GalleryArrival)d.PlaceArrival(true);return d;
  }
  public void PlaceArrival(bool gun)
  {
   var rig=head.GetComponentInParent<XROrigin>();if(!rig)return;var body=rig.GetComponent<CharacterController>();bool on=body&&body.enabled;if(body)body.enabled=false;
   rig.transform.SetPositionAndRotation(gun?WartimeTuning.Current.gunSpawn:WartimeTuning.Current.searchSpawn,Quaternion.Euler(0,-65,0));
   if(body)body.enabled=on;Physics.SyncTransforms();
  }
  public string Instruction {
   get {if(!Frame.Has(1)||Frame.day!=1||Frame.clock>WartimeTuning.Current.openingSeconds)return null;
    if(!Frame.struck)return "NIGHT WATCH • Stay on the gallery.\nLEFT STICK walks. SIDE GRIP holds a control.";
    return "POWER LOST • Stay together.\nGo downstairs to FLOOR 2. Restart the generator.";}
  }
  public string Location=>!Frame.struck?"FLOOR 4 • GALLERY":"DOWNSTAIRS • FLOOR 2";
  void Update()
  {
   var s=watch.State;if(!Active&&!s.RemoteReplica)return;
   if(!s.ReadOnly){
    if(shownDay!=s.Day){shownDay=s.Day;model=new WartimeState(WartimeTuning.Current,s.Day,Frame.flags);observedStrike=false;}
    if(model.Tick(Time.deltaTime,s.Coop==null||s.Coop.Ready,watch.Sleeping||s.Failed||s.BriefingHeld)){s.EngageWatch();s.Engine?.Reset(Mathf.Max(.8f,s.Engine.Fuel),0,false);}
   }
   if(Frame.struck&&!observedStrike){observedStrike=true;if(Frame.clock-WartimeTuning.Current.strikeSeconds<2)sky.Strike();}
   sky.Sample(Frame);
   if(!watch.ObjectivePresentationBlocked){
    string key=watch.CurrentInstruction+"/"+s.Pipe.TurnsDone+"/"+s.Pipe.BoltsDone+"/"+(int)(s.Engine.Fuel*20)+"/"+s.Engine.Pulls+"/"+s.Radio.CodeProgress+"/"+ObjectiveHud.FloorAt(head.position.y)+"/"+Instruction;
    if(progress!=key){progress=key;lastProgress=Frame.clock;nextReminder=Frame.clock+WartimeTuning.Current.idleReminderSeconds;}
    if(Frame.clock>=nextReminder&&Frame.clock-lastProgress>=WartimeTuning.Current.idleReminderSeconds){watch.GetComponent<ObjectiveHud>()?.RevealFor(8);nextReminder=Frame.clock+WartimeTuning.Current.repeatReminderSeconds;}
   }
  }
  public bool Apply(WartimeFrame value)=>model.Apply(value);
  public void ResetWatch(){model=new WartimeState(WartimeTuning.Current,watch.State.Day,Frame.flags);shownDay=watch.State.Day;observedStrike=false;progress="";nextReminder=WartimeTuning.Current.idleReminderSeconds;}
 }
 public sealed partial class WatchDemoController:ICoopArrivalSpawn
 {
  public WartimeDirector War {get;private set;}
  public bool GalleryArrival=>state!=null&&state.Survival&&state.Day==1&&WartimeTuning.Current.Selected&&WartimeTuning.Current.coldOpen;
 }
}
