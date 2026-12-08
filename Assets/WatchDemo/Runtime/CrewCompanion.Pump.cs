using UnityEngine;
namespace LighthouseKeepers.WatchDemo
{
    public sealed partial class CrewCompanion
    {
        bool pumping;
        bool WorkEmergencyPump()
        {
            var s=watch.State;var pump=watch.EmergencyPump;
            bool needed=s.ManualPump.RecoveryNeeded&&pump&&!pump.Selected&&(s.ManualPump.Holder==0||s.ManualPump.Holder==WatchState.CompanionActor);
            if(!needed){if(pumping){s.ManualPump.Release(WatchState.CompanionActor);StopStationWork();pumping=false;}return false;}
            s.Pressure?.Hold(WatchState.CompanionActor,false);s.StartAssist.Hold(WatchState.CompanionActor,false);holding=false;
            if(!pumping){StopStationWork();pumping=true;nextPath=0;}
            statusKey="companion.pumpGoing";
            if(AtControl(KeeperStep.ManualPump,pump.Handle,pump.StandingPosition)){
                statusKey="companion.pumping";
                float phase=Mathf.PingPong((workFor/ LighthouseKeepers.Core.FinalTouchesTuning.Current.companionPumpCycleSeconds)*2,1);
                pump.CompanionSample(phase);workHand=pump.Handle.position;
            }
            return true;
        }
    }
}
