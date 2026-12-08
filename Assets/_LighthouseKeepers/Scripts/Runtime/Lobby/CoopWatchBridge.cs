using System;
using UnityEngine;
namespace LighthouseKeepers.Lobby
{
    public enum CoopAction { Starter, RadioPower, RadioTune, RadioCode, Microphone, Bed, Retry, Replay, GridCircuit, GridReset, EnginePrime, EngineChoke, BeaconIgnition, BeaconAlign, WrenchClutch, PAReplay, StatusRequest, PressureValve, HandheldRadio, FlareFire, LanternWick, RecoveryGrip, RecoveryDrill, AuthenticateCall, BriefingComplete, EngineAssist, KeeperBreath, ScareDoor, ManualPump, SwingDoor, WarGun, WarSearch }
    public interface ICoopWartimeView {bool WarControl(int actor,int tool,Vector3 left,Vector3 right,bool leftGrip,bool rightGrip,bool trigger,bool held);void WarActorLeft(int actor);}
    public interface ICoopArrivalSpawn {bool GalleryArrival {get;}void AdoptHostArrival();}
    public interface ICoopDoorView {
        bool DoorCommand(int actor,int door,Vector3 hand,bool held);
        void DoorContact(int actor,Vector3 head,Vector3 left,Vector3 right);
        void DoorActorLeft(int actor);
    }
    public interface ICoopManualPumpView { bool ManualPumpCommand(int actor,Vector3 hand,bool held); void ManualPumpActorLeft(int actor); }
    public interface ICoopBreathView { bool BreathCommand(int actor,bool held); }
    public interface ICoopBriefingView { bool BriefingHeld {get;} void HoldBriefing(bool held); }
    public interface ILobbyReadyPolicy { bool RequiresReady {get;} }
    public interface ICoopWatchView
    {
        Component Owner {get;}
        int Revision {get;}
        bool CanSleep {get;}
        Vector3 BedPosition {get;}
        Component Target(CoopAction action, float value);
        int ApplyCommand(CoopAction action,float value,bool pressed);
        void CommandResult(CoopAction action,int result);
        void BeginSharedSleep();
        void CrewStatus(int beds,int keepers,string notice);
        void ContinueAlone(string notice);
        void SetNetworkMode(bool practice,bool replica);
        string CaptureState();
        bool ApplyState(string json);
        string DescribeState();
    }
    public interface ICoopKeeperLocations {
        int LocalActor {get;}
        void Locations(out int first,out Vector3 firstHead,out int second,out Vector3 secondHead);
    }
    public interface ICoopKeeperDuties { CrewDuty Duty(int actor); }
    public interface ICoopKeeperViews { bool View(int actor,out Vector3 forward); }
    public interface ICoopRecoveryHands { bool HandForDuty(CrewDuty duty,out Vector3 hand); }
    public interface ICoopRecoveryView {
        float PossessionRiseSpeed {get;}
        bool KeeperDown(int actor);
        bool PossessionView(int actor,out float progress,out float maxLift);
        bool RescueDrill(int actor);
        bool RecoveryCommand(int actor,int victim,bool held,Vector3 left,Vector3 right);
    }
    public interface ICoopRadioView
    {
        bool RadioCommand(int actor,int index,bool active);
        bool IsRadioTransmission(int actor);
        void RadioActorLeft(int actor);
        Transform LocalRadio {get;}
    }
    public interface ICoopEngineAssistView {bool EngineAssistCommand(int actor,bool held);int EnginePullCommand(int actor);void EngineActorLeft(int actor);}
    public interface ICoopPressureView
    {
        bool PressureCommand(int actor,bool held);
        void PressureWorker(int actor);
        void PressureActorLeft(int actor);
    }
    public interface ICoopBedPresentation { void SetBedMask(int mask); }
    public interface ICoopBunkView
    {
        bool BunkReach(int berth,Vector3 head,Vector3 left,Vector3 right);
        void SetBunkOccupants(int lower,int upper);
    }
    public interface ICoopWrenchClutch
    {
        bool RemoteWrenchTrigger(Component prop);
        bool RemoteWrenchKeeper(Component prop,out Vector3 head);
    }
    public interface ICoopWatchLink
    {
        bool Ready {get;}
        bool Send(CoopAction action,float value=0,bool pressed=false);
        bool RemoteHeld(Component prop);
        bool RemoteMicrophone(Component prop,out bool trigger);
    }
    // Gameplay has no dependency on Fusion. Only an online crew installs a link.
    public static class CoopWatchBridge
    {
        public static Func<ICoopWatchView,ICoopWatchLink> Attach;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset()=>Attach=null;
    }
}
