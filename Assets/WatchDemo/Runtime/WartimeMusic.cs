using UnityEngine;using LighthouseKeepers.Core;
namespace LighthouseKeepers.WatchDemo {
 public sealed class WartimeMusic:MonoBehaviour {
  WartimeDirector owner;AdaptiveMusic calm;AudioSource war;float gain;bool battle;int day;double lastClock;
  public static void Create(WartimeDirector d){var m=d.gameObject.AddComponent<WartimeMusic>();m.owner=d;m.calm=d.GetComponent<AdaptiveMusic>();var g=new GameObject("Restrained wartime score");g.transform.SetParent(d.transform,false);m.war=g.AddComponent<AudioSource>();m.war.playOnAwake=false;m.war.spatialBlend=0;m.war.loop=true;m.war.priority=200;m.war.clip=Resources.Load<AudioClip>("Wartime/battle");KeeperAudioMix.Route(m.war,"Music");}
  void Update(){if(!war.clip)return;var f=owner.Frame;var t=WartimeTuning.Current;bool opening=f.Has(1)&&f.day==1&&f.clock<t.openingSeconds;bool intense=owner.NeedsSpotter&&f.clock>=t.firstMineSeconds||f.attackStarted&&f.clock-f.attackAt<t.torpedoSeconds+18||opening&&f.struck;bool wanted=owner.Active&&(opening||intense);
   if(day!=f.day||f.clock+1<lastClock){day=f.day;battle=false;war.Stop();}lastClock=f.clock;if(wanted&&!war.isPlaying){war.time=intense?t.battleCueSeconds:0;war.Play();}
   if(intense&&!battle&&war.isPlaying)war.time=Mathf.Min(t.battleCueSeconds,war.clip.length-.1f);battle=intense;
   gain=Mathf.MoveTowards(gain,wanted?1:0,Time.unscaledDeltaTime/Mathf.Max(.5f,t.musicFadeSeconds));war.volume=t.warMusicVolume*gain;if(calm)calm.ExternalDuck=1-gain;if(!wanted&&gain<=0&&war.isPlaying)war.Stop();
  }
  void OnDisable(){if(calm)calm.ExternalDuck=1;if(war)war.Stop();}
 }
}
