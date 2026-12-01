using System.Collections.Generic;
namespace LighthouseKeepers.WatchDemo
{
 // Local UI state only. No commands, authority changes or replicated fields.
 public sealed class ObjectiveRecallState
 {
  public bool Held {get;private set;}
  public float Until {get;private set;}=float.NegativeInfinity;
  float lastTap=float.NegativeInfinity;
  public int Input(bool held,float now)
  {
   int result=0;
   if(held&&!Held){result=now-lastTap<=.35f?2:1;lastTap=result==2?float.NegativeInfinity:now;}
   if(held||Held)Until=now+ObjectiveHudSettings.Duration;
   Held=held;return result;
  }
  public bool Visible(float now)=>Held||now<Until;
 }
 // Local presentation history: a complete instruction is animated only the first
 // time this player sees it. It is never part of the authoritative watch state.
 public sealed class ObjectiveTypewriter
 {
  readonly HashSet<string> seen=new();
  string text="";float elapsed,duration;
  public int Visible {get;private set;}
  public bool Revealing=>Visible<text.Length;
  public void Begin(string value)
  {
   text=value??"";elapsed=0;
   duration=System.Math.Min(1.8f,System.Math.Max(.35f,text.Length/42f));
   Visible=seen.Contains(text)?text.Length:0;
  }
  public int Advance(float seconds,bool shown)
  {
   if(!shown||!Revealing)return Visible;
   if(!float.IsNaN(seconds)&&!float.IsInfinity(seconds)&&seconds>0)elapsed+=seconds;
   Visible=System.Math.Min(text.Length,(int)(text.Length*System.Math.Min(1,elapsed/duration)));
   if(!Revealing)seen.Add(text);
   return Visible;
  }
  public void RevealImmediately(){Visible=text.Length;seen.Add(text);}
 }
 public sealed class HarborRecallHistory
 {
  readonly List<int> cues=new(3);
  public IReadOnlyList<int> Cues=>cues;
  public int Latest=>cues.Count>0?cues[0]:0;
  public void Remember(int cue){if(cue<=0)return;cues.Insert(0,cue);if(cues.Count>3)cues.RemoveAt(3);}
 }
}
