using UnityEngine;
namespace LighthouseKeepers.Core
{
 [CreateAssetMenu(menuName="Lighthouse Keepers/Wartime opening")]
 public sealed class WartimeTuning:ScriptableObject
 {
  public bool enabledForSurvival=true,coldOpen=true,minesAndGun=false,submarineAttack=false,parachuteFlare=false,survivalScore=false;
  public bool typedOnly=true;
  [Min(3)] public float strikeSeconds=10,openingSeconds=30,idleReminderSeconds=10,repeatReminderSeconds=25;
  [Range(0,.3f)] public float warMusicVolume=.12f;
  public Vector3 gunMount=new(-3.40f,9.93f,2.10f),searchMount=new(-1.65f,9.93f,3.65f);
  public Vector3 gunSpawn=new(-2.95f,9.97f,1.90f),searchSpawn=new(-1.35f,9.97f,3.12f);
  public Vector3 city=new(-160,2,150);
  public int Flags=>(coldOpen?1:0)|(minesAndGun?2:0)|(submarineAttack?4:0)|(parachuteFlare?8:0)|(survivalScore?16:0);
  public const string Preference="LK.WartimePreview";
  public bool Selected=>enabledForSurvival&&PlayerPrefs.GetInt(Preference,1)!=0;
  static WartimeTuning current;
  public static WartimeTuning Current {get{if(!current)current=Resources.Load<WartimeTuning>("WartimeTuning");if(!current){current=CreateInstance<WartimeTuning>();current.hideFlags=HideFlags.HideAndDontSave;}return current;}}
  public static void TogglePreview(){PlayerPrefs.SetInt(Preference,Current.Selected?0:1);PlayerPrefs.Save();}
  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]static void ResetCache()=>current=null;
 }
}
