using UnityEngine;
namespace LighthouseKeepers.Core
{
    // A local preference, carried with the existing head pose. The shared power
    // state still determines automatic backup; no extra gameplay authority.
    public static class KeeperLampControl
    {
        public const byte Auto=0, On=1, Off=2;
        public static byte Mode {get;private set;}
        static bool knownPower,previousPower;
        public static bool IsLit(bool roomPower,byte mode)=>mode==On||(mode==Auto&&!roomPower);
        public static void ObservePower(bool roomPower)
        {
            if(knownPower&&roomPower!=previousPower)Mode=Auto;
            knownPower=true;previousPower=roomPower;
        }
        public static void Toggle(bool roomPower)=>Mode=IsLit(roomPower,Mode)?Off:On;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Reset(){Mode=Auto;knownPower=false;}
    }
}
