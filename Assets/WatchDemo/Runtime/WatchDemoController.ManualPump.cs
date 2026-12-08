using UnityEngine;
using LighthouseKeepers.Core;
using LighthouseKeepers.Lobby;
namespace LighthouseKeepers.WatchDemo
{
    public sealed partial class WatchDemoController : ICoopManualPumpView
    {
        ManualBilgePump manualPump;
        public ManualBilgePump EmergencyPump=>manualPump;
        public bool ManualPumpCommand(int actor,Vector3 hand,bool held)
        {
            if(!manualPump||state==null||state.ReadOnly)return false;
            if(!held){state.ManualPump.Release(actor);return true;}
            if(!float.IsFinite(hand.x)||!float.IsFinite(hand.y)||!float.IsFinite(hand.z)||Vector3.Distance(hand,manualPump.transform.position)>.85f)return false;
            return ManualPumpSample(actor,manualPump.PhaseAt(hand),true)>=0;
        }
        public int ManualPumpSample(int actor,float phase,bool held)
        {
            if(state==null||state.ReadOnly||state.Failed||sleeping||state.BriefingHeld||state.Scare.Paused||actor==WatchState.CompanionActor&&!state.ScriptedPartner)return -1;
            int result=state.ManualPump.Sample(actor,phase,held,Time.unscaledTimeAsDouble);
            if(result>=0&&held)state.EngageWatch();
            if(result==1){
                flood.SetHeight(Mathf.Max(flood.MinimumHeight,flood.Height-FinalTouchesTuning.Current.pumpDropPerCycleM));
                // Clear an uncompleted high-water countdown immediately after a real recovery stroke.
                state.ObserveWater(0,flood.Height);
            }
            return result;
        }
        public void ManualPumpActorLeft(int actor)=>state.ManualPump.Release(actor);
    }
}
