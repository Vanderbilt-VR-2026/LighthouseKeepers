using UnityEngine;
namespace LighthouseKeepers.Core
{
 [CreateAssetMenu(menuName="Lighthouse/Audio pass settings")]
 public sealed class AudioPassSettings:ScriptableObject
 {
  public bool objectiveHud=true,paSpeakers=true;
  public bool demoSoundtrack=false;
  public bool providedSoundtrack=false;
  [Range(0,1)] public float providedMusicVolume=.32f,intenseOverlayVolume=.55f;
  [Min(5)] public float intenseOverlaySpacing=8;
  public bool adaptiveMusic=true,layeredRain=true,audioMix=true;
  [Min(.1f)]public float crossfadeSeconds=2;
  public float[] barSeconds={3.3436735f,1.6718367f,3.3436735f};
  [Range(0,1)]public float musicVolume=.23f,lobbyVolume=.025f,stingVolume=.45f;
  [Header("Calm Survival score")]
  public bool survivalTypedOnly=true;
  [Range(0,1)] public float survivalPressureVolume=.18f;
  [Min(0)] public float survivalPressureCueSeconds=30;
  [Range(0,1)] public float calmWatchVolume=.32f,calmLobbyVolume=.20f;
  [Min(.1f)] public float calmCrossfadeSeconds=4f,crisisCrossfadeSeconds=.8f;
  [Range(0,1)] public float pressureWaterFraction=.58f,crisisWaterFraction=.80f;
  [Min(1)] public float calmReturnSeconds=10f,calmPhraseSeconds=8f;
  public Vector3 rainGains=new Vector3(.65f,.45f,.55f);
  public float zoneFadeSeconds=1.5f;
  public static AudioPassSettings Current=>Resources.Load<AudioPassSettings>("AudioPassSettings");
 }
}
