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
  [Min(1)] public float firstMineSeconds=20,mineDriftSeconds=65,minimumDriftSeconds=30,revealSeconds=12;
  [Range(1,10)] public float roundsPerSecond=6,searchHalfAngle=9;
  [Min(.1f)] public float toolLeaseSeconds=.45f,gripReach=.95f,mineHitRadius=1.8f,mountHeight=1.22f;
  [Min(1)] public float attackEarliestSeconds=28,torpedoSeconds=6,burnSeconds=65;
  public Vector3 tankerPosition=new(-100,-.45f,55),torpedoStart=new(-145,-.45f,-25);
  public Vector3 flareCradle=new(-2.7f,10.96f,2.7f);
  [Min(1)] public float flareSeconds=38,flareRiseSeconds=2.5f,flareAltitude=45,flareDescent=.8f;
  [Min(0)] public int pointsPerShip=100,pointsPerMine=10,pointsPerWatch=50;
  public float battleCueSeconds=30,musicFadeSeconds=4;
  public float mountYaw=-65,yawRange=65;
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
