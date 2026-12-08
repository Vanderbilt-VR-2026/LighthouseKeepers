using System;
using UnityEngine;
namespace LighthouseKeepers.Core
{
 [Serializable] public sealed class SeaMineFrame
 {
  public int status; // 0 absent, 1 drifting, 2 destroyed, 3 hit the convoy
  public double born,ended,revealedUntil;public bool lesson;public Vector3 start,end;
  public bool Valid()=>status>=0&&status<=3&&WartimeFrame.Time(born)&&WartimeFrame.Time(ended)&&WartimeFrame.Time(revealedUntil)&&WartimeFrame.Point(start)&&WartimeFrame.Point(end);
 }
 [Serializable] public sealed class WartimeFrame
 {
  public int shipsSaved,totalMines,watchesSurvived,bestScore,countedShips,lastWatchShips,lastWatchMines,lastWatchDay;public bool watchCounted;public float seaLevel=-.45f;
  public int flags,day=1,seed=1;public double clock;public bool struck,lessonCleared,waveStarted,attackStarted;public double attackAt;public bool flareFired;public double flareAt;public Vector3 flareOrigin,flareDirection=Vector3.up;
  public int gunActor,searchActor,shotSerial,minesDestroyed,impacts,lastHit=-1;
  public double gunSeen,searchSeen,lastShot,lastImpact;
  public float gunYaw=-65,gunPitch=12,searchYaw=-65,searchPitch=12;
  public Vector3 shotDirection=Vector3.forward;
  public SeaMineFrame[] mines={new(),new(),new(),new(),new(),new()};
  public bool Has(int flag)=>(flags&flag)!=0;
  public static bool Time(double v)=>double.IsFinite(v)&&v>=0&&v<10000000;
  public static bool Point(Vector3 v)=>float.IsFinite(v.x)&&float.IsFinite(v.y)&&float.IsFinite(v.z)&&v.sqrMagnitude<10000000;
  public bool Valid(){
   if(shipsSaved<0||totalMines<0||watchesSurvived<0||bestScore<0||countedShips<0||countedShips>15||lastWatchShips<0||lastWatchMines<0||lastWatchDay<0||!float.IsFinite(seaLevel)||Math.Abs(seaLevel)>100||!Time(flareAt)||!Point(flareOrigin)||!Point(flareDirection)||!Time(attackAt)||flags<0||flags>31||seed<1||day<1||!Time(clock)||gunActor<0||searchActor<0||shotSerial<0||minesDestroyed<0||impacts<0||lastHit< -1||lastHit>5||!Time(gunSeen)||!Time(searchSeen)||!Time(lastShot)||!Time(lastImpact)||!Point(shotDirection))return false;
   if(!float.IsFinite(gunYaw)||!float.IsFinite(searchYaw)||!float.IsFinite(gunPitch)||!float.IsFinite(searchPitch)||Math.Abs(gunYaw)>180||Math.Abs(searchYaw)>180||Math.Abs(gunPitch)>90||Math.Abs(searchPitch)>90||mines==null||mines.Length!=6)return false;
   foreach(var m in mines)if(m==null||!m.Valid())return false;return true;
  }
 }
 // Pure host state. Inputs are fresh, authenticated hand poses; effects read snapshots.
 public sealed class WartimeState
 {
  public WartimeFrame Frame {get;private set;}=new();readonly WartimeTuning tuning;bool firing;
  public WartimeState(WartimeTuning t,int day,int flags,int seed=1){tuning=t;Frame.day=day;Frame.flags=flags;Frame.seed=Math.Max(1,seed);}
  public bool Tutorial=>Frame.Has(2)&&Frame.day==1&&!Frame.lessonCleared;
  public bool LiveMines {get{foreach(var m in Frame.mines)if(m.status==1)return true;return false;}}
  public Vector3 GunPivot=>tuning.gunMount+Vector3.up*tuning.mountHeight;
  public Vector3 SearchPivot=>tuning.searchMount+Vector3.up*tuning.mountHeight;
  public static Vector3 Aim(float yaw,float pitch)=>Quaternion.Euler(pitch,yaw,0)*Vector3.forward;
  public bool Tick(float dt,bool ready,bool paused)
  {
   if(!ready||paused||!float.IsFinite(dt)||dt<=0)return false;Frame.clock+=Math.Min(dt,.25f);
   bool strike=false;if(Frame.Has(1)&&Frame.day==1&&!Frame.struck&&Frame.clock>=tuning.strikeSeconds){Frame.struck=true;strike=true;}
   if(Frame.Has(2)){
    if(Tutorial&&Frame.clock>=tuning.firstMineSeconds&&Frame.mines[0].status==0)Spawn(0,true);
    if(Frame.clock-Frame.gunSeen>tuning.toolLeaseSeconds){Frame.gunActor=0;firing=false;}
    if(Frame.clock-Frame.searchSeen>tuning.toolLeaseSeconds)Frame.searchActor=0;
    if(Frame.gunActor!=0&&firing&&Frame.clock-Frame.lastShot>=1/tuning.roundsPerSecond)Fire();
    if(Frame.searchActor!=0)Reveal(SearchPivot,Aim(Frame.searchYaw,Frame.searchPitch),tuning.searchHalfAngle);
   }
   if(FlareLight>0)foreach(var m in Frame.mines)if(m.status==1)m.revealedUntil=Frame.clock+tuning.revealSeconds;
   UpdateBest();return strike;
  }
  void Spawn(int i,bool lesson){uint h=unchecked((uint)(Frame.seed+i*19349663));h^=h<<13;h^=h>>17;h^=h<<5;float offset=(h%1000)/1000f*12-6;Frame.mines[i]=new SeaMineFrame{status=1,born=Frame.clock,lesson=lesson,start=new Vector3(lesson?-58:-76-i*5,-.45f,lesson?20:40-i*18+offset),end=new Vector3(-42,-.45f,lesson?13:35-i*18+offset*.5f)};}
  public void StartWave(){if(!Frame.Has(2)||Frame.waveStarted||Tutorial||LiveMines)return;Frame.waveStarted=true;for(int i=0;i<Math.Min(6,Frame.day);i++)Spawn(i,false);}
  public Vector3 MinePosition(int i){var m=Frame.mines[i];float duration=Mathf.Max(tuning.minimumDriftSeconds,tuning.mineDriftSeconds-(Frame.day-1)*3);float a=(float)((m.status>=2?m.ended:Frame.clock)-m.born)/duration;var p=Vector3.Lerp(m.start,m.end,Mathf.Clamp(a,0,m.lesson?.75f:1));p.y=Frame.seaLevel+.22f*Mathf.Sin((float)(m.status>=2?m.ended:Frame.clock)*.9f+i*2);return p;}
  public bool CanSeeMine(int i)=>Frame.mines[i].lesson||Frame.mines[i].revealedUntil>Frame.clock;
  public void Reveal(Vector3 origin,Vector3 direction,float halfAngle){for(int i=0;i<6;i++)if(Frame.mines[i].status==1&&Vector3.Angle(direction,MinePosition(i)-origin)<=halfAngle)Frame.mines[i].revealedUntil=Frame.clock+tuning.revealSeconds;}
  public void SoloSpot(){if(!Frame.Has(2)||!LiveMines||Frame.searchActor!=0&&Frame.searchActor!=int.MaxValue-1)return;for(int i=0;i<6;i++)if(Frame.mines[i].status==1){var d=(MinePosition(i)-SearchPivot).normalized;Frame.searchYaw=Mathf.Atan2(d.x,d.z)*Mathf.Rad2Deg;Frame.searchPitch=-Mathf.Asin(d.y)*Mathf.Rad2Deg;Frame.searchActor=int.MaxValue-1;Frame.searchSeen=Frame.clock;break;}}
  // Every station lease belongs to one actor. Release cannot release another player's grip.
  public bool Control(int actor,int tool,Vector3 left,Vector3 right,bool leftGrip,bool rightGrip,bool trigger,bool held)
  {
   if(!Frame.Has(2)||actor<=0||tool<0||tool>1)return false;bool gun=tool==0;int owner=gun?Frame.gunActor:Frame.searchActor;
   if(!held){if(owner!=actor)return false;if(gun){Frame.gunActor=0;firing=false;}else Frame.searchActor=0;return true;}
   if(!WartimeFrame.Point(left)||!WartimeFrame.Point(right)||owner!=0&&owner!=actor&&Frame.clock-(gun?Frame.gunSeen:Frame.searchSeen)<=tuning.toolLeaseSeconds)return false;
   if(gun&&(!leftGrip||!rightGrip)||!gun&&!leftGrip&&!rightGrip)return false;
   var pivot=gun?GunPivot:SearchPivot;var point=gun?(left+right)*.5f:leftGrip?left:right;
   if(Vector3.Distance(point,pivot)>tuning.gripReach||Vector3.Distance(point,pivot)<.15f||gun&&(Vector3.Distance(left,pivot)>tuning.gripReach||Vector3.Distance(right,pivot)>tuning.gripReach||Vector3.Distance(left,right)<.12f||Vector3.Distance(left,right)>.9f))return false;
   var direction=(pivot-point).normalized;float yaw=Mathf.Atan2(direction.x,direction.z)*Mathf.Rad2Deg;
   yaw=tuning.mountYaw+Mathf.Clamp(Mathf.DeltaAngle(tuning.mountYaw,yaw),-tuning.yawRange,tuning.yawRange);float pitch=Mathf.Clamp(-Mathf.Asin(direction.y)*Mathf.Rad2Deg,-8,35);
   if(gun){Frame.gunActor=actor;Frame.gunSeen=Frame.clock;Frame.gunYaw=yaw;Frame.gunPitch=pitch;firing=trigger;}else{Frame.searchActor=actor;Frame.searchSeen=Frame.clock;Frame.searchYaw=yaw;Frame.searchPitch=pitch;}return true;
  }
  void Fire(){Frame.lastShot=Frame.clock;Frame.shotSerial++;Frame.shotDirection=Aim(Frame.gunYaw,Frame.gunPitch);Frame.lastHit=-1;int nearest=-1;float distance=float.PositiveInfinity;
   for(int i=0;i<6;i++)if(Frame.mines[i].status==1){var delta=MinePosition(i)-GunPivot;float along=Vector3.Dot(delta,Frame.shotDirection);if(along>0&&along<distance&&(delta-Frame.shotDirection*along).sqrMagnitude<=tuning.mineHitRadius*tuning.mineHitRadius){nearest=i;distance=along;}}
   if(nearest>=0){var mine=Frame.mines[nearest];mine.status=2;mine.ended=Frame.clock;Frame.lastHit=nearest;Frame.minesDestroyed++;if(Frame.Has(16))Frame.totalMines++;if(mine.lesson)Frame.lessonCleared=true;}
  }
  public bool ConvoyImpact(bool vulnerable){if(!vulnerable)return false;for(int i=0;i<6;i++){var m=Frame.mines[i];if(m.status!=1||m.lesson)continue;float duration=Mathf.Max(tuning.minimumDriftSeconds,tuning.mineDriftSeconds-(Frame.day-1)*3);if(Frame.clock-m.born>=duration){m.status=3;m.ended=Frame.clock;Frame.impacts++;Frame.lastImpact=Frame.clock;return true;}}return false;}
  public int Score=>!Frame.Has(16)?0:(int)Math.Clamp((long)Frame.shipsSaved*tuning.pointsPerShip+(long)Frame.totalMines*tuning.pointsPerMine+(long)Frame.watchesSurvived*tuning.pointsPerWatch,0,int.MaxValue);
  void UpdateBest(){if(Frame.Has(16))Frame.bestScore=Math.Max(Frame.bestScore,Score);}
  public void ObserveShips(int passed){if(!Frame.Has(16)||passed<0||passed>15)return;int added=passed&~Frame.countedShips;for(int i=0;i<4;i++)if((added&(1<<i))!=0)Frame.shipsSaved++;Frame.countedShips|=passed;UpdateBest();}
  public void FinishWatch(){if(!Frame.Has(16)||Frame.watchCounted)return;Frame.watchCounted=true;Frame.watchesSurvived++;Frame.lastWatchDay=Frame.day;Frame.lastWatchMines=Frame.minesDestroyed;Frame.lastWatchShips=0;for(int i=0;i<4;i++)if((Frame.countedShips&(1<<i))!=0)Frame.lastWatchShips++;UpdateBest();}
  public void NextWatch(int day,int seed){var old=Frame;bool advance=day>old.day;Frame=new WartimeFrame{day=day,flags=old.flags,seed=Math.Max(1,seed),bestScore=old.bestScore,shipsSaved=advance?old.shipsSaved:0,totalMines=advance?old.totalMines:0,watchesSurvived=advance?old.watchesSurvived:0,lastWatchDay=advance?old.lastWatchDay:0,lastWatchShips=advance?old.lastWatchShips:0,lastWatchMines=advance?old.lastWatchMines:0};firing=false;}
  public bool FlareAvailable=>Frame.Has(8)&&(Frame.day>1||Frame.lessonCleared||!Frame.Has(2));
  public bool FlareLoaded=>FlareAvailable&&!Frame.flareFired;
  public float FlareAge=>(float)(Frame.clock-Frame.flareAt);
  public float FlareLight=>!Frame.Has(8)||!Frame.flareFired?0:Mathf.Clamp01((FlareAge-.3f)/1.4f)*Mathf.Clamp01((tuning.flareSeconds-FlareAge)/3);
  public bool FireFlare(Vector3 origin,Vector3 direction){if(!FlareLoaded||!WartimeFrame.Point(origin)||!WartimeFrame.Point(direction)||direction.sqrMagnitude<.5f||direction.normalized.y<.25f||Vector3.Distance(origin,tuning.flareCradle)>5||origin.y<tuning.flareCradle.y-.7f||new Vector2(origin.x,origin.z).magnitude<3.1f)return false;Frame.flareFired=true;Frame.flareAt=Frame.clock;Frame.flareOrigin=origin;Frame.flareDirection=direction.normalized;return true;}
  public Vector3 FlarePosition {get{float age=Mathf.Max(0,FlareAge),rise=Mathf.Clamp01(age/tuning.flareRiseSeconds);var apex=Frame.flareOrigin+Frame.flareDirection*18+Vector3.up*tuning.flareAltitude;return age<tuning.flareRiseSeconds?Vector3.Lerp(Frame.flareOrigin,apex,1-(1-rise)*(1-rise)):apex+new Vector3(-.6f,-tuning.flareDescent,.3f)*(age-tuning.flareRiseSeconds);}}
  public bool TryAttack(bool visible){if(!Frame.Has(4)||Frame.attackStarted||Frame.day!=1&&Frame.day%3!=0||!visible||Frame.clock<tuning.attackEarliestSeconds||Tutorial&&!Frame.lessonCleared&&Frame.clock<75)return false;Frame.attackStarted=true;Frame.attackAt=Frame.clock;return true;}
  public void Leave(int actor){Control(actor,0,default,default,false,false,false,false);Control(actor,1,default,default,false,false,false,false);}
  public bool Apply(WartimeFrame f){if(f==null||!f.Valid())return false;Frame=f;return true;}
 }
}
