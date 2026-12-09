using System;
namespace LighthouseKeepers.Core
{
    [Serializable] public struct ManualPumpFrame
    {
        public int holder, cycles;
        public float phase;
        public bool recovery;
        public bool Valid => holder>=0 && cycles>=0 && cycles<=1000000 && float.IsFinite(phase) && phase>=0 && phase<=1;
    }
    // Host-only stroke accounting. A complete top -> bottom -> top cycle removes water.
    // Release, disconnect and a stale hand sample discard a partial cycle.
    public sealed class ManualBilgePumpState
    {
        readonly FinalTouchesTuning tuning;
        double seen, cycleStarted;
        bool armed, bottom;
        public int Holder {get;private set;}
        public int Cycles {get;private set;}
        public float Phase {get;private set;}
        public bool RecoveryNeeded {get;private set;}
        public ManualBilgePumpState(FinalTouchesTuning settings){tuning=settings;}
        public void ObserveWater(float metres,float limit,bool enabled)
        {
            if(!enabled){RecoveryNeeded=false;return;}
            if(metres>=limit*tuning.pumpWarningFraction)RecoveryNeeded=true;
            else if(metres<=limit*tuning.pumpSafeFraction)RecoveryNeeded=false;
        }
        public void Expire(double now){if(Holder!=0 && now-seen>tuning.pumpLeaseSeconds)Release(Holder);}
        public void Release(int actor){if(Holder!=actor)return;Holder=0;armed=bottom=false;}
        public int Sample(int actor,float phase,bool held,double now)
        {
            if(actor<=0||!float.IsFinite(phase)||phase<0||phase>1||!double.IsFinite(now)||now<0)return -1;
            Expire(now);
            if(!held){if(Holder!=actor)return -1;Release(actor);return 0;}
            if(Holder!=0&&Holder!=actor)return -1;
            if(Holder==0){Holder=actor;armed=bottom=false;seen=now;}
            if(now<seen)return -1;
            seen=now;Phase=phase;
            if(!armed && phase<=.12f){armed=true;bottom=false;cycleStarted=now;}
            if(armed && phase>=.88f)bottom=true;
            if(armed && bottom && phase<=.12f){
                double duration=now-cycleStarted;armed=true;bottom=false;cycleStarted=now;
                if(duration<tuning.minimumPumpCycleSeconds)return 0;
                Cycles++;return 1;
            }
            return 0;
        }
        public void Reset(){Holder=Cycles=0;Phase=0;RecoveryNeeded=armed=bottom=false;seen=cycleStarted=0;}
        public ManualPumpFrame Capture()=>new(){holder=Holder,cycles=Cycles,phase=Phase,recovery=RecoveryNeeded};
        public void Apply(ManualPumpFrame f){Holder=f.holder;Cycles=f.cycles;Phase=f.phase;RecoveryNeeded=f.recovery;}
    }
}
