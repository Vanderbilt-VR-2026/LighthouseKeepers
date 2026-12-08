using System;using UnityEngine;
namespace LighthouseKeepers.Core
{
 [Serializable] public sealed class WartimeFrame
 {
  public int flags,day=1;public double clock;public bool struck;
  public bool Has(int flag)=>(flags&flag)!=0;
  public bool Valid()=>flags>=0&&flags<=31&&day>0&&double.IsFinite(clock)&&clock>=0&&clock<10000000;
 }
 // Host clock; time is independent of the old first-tool watch gate.
 public sealed class WartimeState
 {
  public WartimeFrame Frame {get;private set;}=new();readonly WartimeTuning tuning;
  public WartimeState(WartimeTuning t,int day,int flags){tuning=t;Frame.day=day;Frame.flags=flags;}
  public bool Tick(float dt,bool ready,bool paused)
  {
   if(!ready||paused||!float.IsFinite(dt)||dt<=0)return false;
   Frame.clock+=Math.Min(dt,.25f);
   if(Frame.Has(1)&&Frame.day==1&&!Frame.struck&&Frame.clock>=tuning.strikeSeconds){Frame.struck=true;return true;}
   return false;
  }
  public bool Apply(WartimeFrame f){if(f==null||!f.Valid())return false;Frame=f;return true;}
 }
}
