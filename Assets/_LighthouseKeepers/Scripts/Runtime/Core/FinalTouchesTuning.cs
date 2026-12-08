using UnityEngine;
namespace LighthouseKeepers.Core
{
    [CreateAssetMenu(menuName="Lighthouse Keepers/Final touches")]
    public sealed class FinalTouchesTuning : ScriptableObject
    {
        [Min(.005f)] public float pumpDropPerCycleM = .035f;
        [Min(.3f)] public float minimumPumpCycleSeconds = .9f;
        [Min(.2f)] public float pumpLeaseSeconds = .65f;
        [Range(0,1)] public float pumpWarningFraction = .60f;
        [Range(0,1)] public float pumpSafeFraction = .22f;
        [Min(.5f)] public float companionPumpCycleSeconds = 1.6f;
        [Min(0)] public float poweredTowerFillIntensity = 12f;
        [Min(1)] public float poweredTowerFillRange = 8f;
        [Range(0,.1f)] public float poweredTowerSurfaceGlow = .045f;
        // Floor 2, away from the stairs and both generator operating positions.
        public Vector3 pumpPosition = new Vector3(2.007518f,4.35f,-2.867032f);
        public float pumpYaw = -35f;
        [Header("Physical doors")]
        [Range(90,100)] public float maximumDoorAngle=100f;
        [Range(30,120)] public float doorPushDegreesPerSecond=75f;
        [Range(90,360)] public float doorHandDegreesPerSecond=240f;
        [Range(2,6)] public float openDoorSoundRangeM=4f;
        [Header("Coastal surge")]
        [Min(5)] public float swellPeriodSeconds=14f;
        [Min(0)] public float maximumSeaRiseM=1.65f;
        [Min(0)] public float risingSeaSpeedMPerSecond=.06f;
        [Range(0,.25f)] public float swellLeakVariation=.10f;
        [Header("Finishing pass")]
        [Range(.2f,.8f),Tooltip("Small intentional hop; click the left stick. XRI retains collision and gravity.")] public float jumpHeightM=.55f;
        [Range(.025f,.2f)] public float beaconBeamOpacity=.09f;
        [Range(1,8)] public float beaconHullLight=4.5f;
        [Min(120)] public float beaconReachM=280f;
        [Range(.006f,.02f)] public float fuelStreamWidthM=.012f;
        [Range(4,30)] public float fuelDropletsPerSecond=18f;
        [Header("Helmet beam coverage")]
        [Range(1,1.5f)] public float headlampBeamScale=1.2f;
        [Range(1,1.3f)] public float headlampRangeScale=1.1f;
        static FinalTouchesTuning current;
        public static FinalTouchesTuning Current
        {
            get { if(!current)current=Resources.Load<FinalTouchesTuning>("FinalTouchesTuning");
                if(!current){current=CreateInstance<FinalTouchesTuning>();current.hideFlags=HideFlags.HideAndDontSave;}return current; }
        }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetCache()=>current=null;
    }
}
