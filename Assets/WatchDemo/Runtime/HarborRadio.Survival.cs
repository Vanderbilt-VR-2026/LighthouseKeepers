using UnityEngine;
using LighthouseKeepers.Core;

namespace LighthouseKeepers.WatchDemo
{
    public sealed partial class HarborRadio
    {
        bool survivalPipeRepaired,survivalBeaconLit,survivalValveTaught;

        // These are the existing human recordings, not the story TTS catalogue.
        // Retired primer/choke, timed-dawn, pole, horror and wreck lines are excluded.
        public static bool SurvivalRecordedCue(int id)=>id==12||id==16||id==18||id==20||id==21||id==22||id==27||id==29||id==82||id==83||id==91||id==96||id==98;

        void BeginSurvivalNarration()
        {
            var s=watch.State;day=s.Day;dangerMask=0;pending.Clear();queuedAt.Clear();spoken.Clear();
            complete=failed=false;ordinaryBurstCount=0;quietSince=Time.time;
            ResetSituationalLines();survivalPipeRepaired=s.Repaired;survivalBeaconLit=s.BeaconShining;
            shipSeen=s.Ships?.SeenMask??0;shipPassed=s.Ships?.PassedMask??0;
        }

        void UpdateSurvival()
        {
            var s=watch.State;if(day!=s.Day)BeginSurvivalNarration();
            bool voiceChat=KeeperAudioMix.Instance&&KeeperAudioMix.Instance.VoiceActive;
            if(s.Failed)
            {
                if(!failed&&!voiceChat){failed=true;pending.Clear();Play(18,Serial+1,0);}
                return;
            }

            bool running=s.Engine?.Running==true;
            if(!engineWasRunning&&running)Enqueue(21);
            engineWasRunning=running;
            if(!survivalPipeRepaired&&s.Repaired)Enqueue(20);
            survivalPipeRepaired=s.Repaired;
            if(!survivalBeaconLit&&s.BeaconShining)Enqueue(22);
            survivalBeaconLit=s.BeaconShining;

            bool valve=s.Pressure?.CrewRequired==true&&!s.Repaired;
            int holder=s.Pressure?.Holder??0;
            if(valve&&!survivalValveTaught&&AtStation(7))Enqueue(82);
            if(valve&&priorValve>0&&holder==0&&(s.Pipe.BoltsDone>0||s.Pipe.TurnsDone>0||s.Pipe.StrokeDegrees>0))Enqueue(83);
            priorValve=holder;
            if(wrongCodePending)Enqueue(91);
            wrongCodePending=false;

            var ships=s.Ships;
            if(ships!=null&&ships.ClearanceGranted)
            {
                if((ships.SeenMask&~shipSeen)!=0&&!pending.Contains(96))AddPending(96);
                if((ships.PassedMask&~shipPassed)!=0&&!pending.Contains(98))AddPending(98);
                shipSeen=ships.SeenMask;shipPassed=ships.PassedMask;
            }
            if(s.Complete&&!complete)
            {
                complete=true;pending.RemoveAll(id=>id!=98&&id!=27&&id!=29);
                Enqueue(12);
            }

            // Critical flooding may interrupt a radio line, but never a teammate.
            if(s.PressureEnabled&&s.WaterDanger>=.9f&&(dangerMask&2)==0&&!voiceChat)
            {
                dangerMask|=2;pending.RemoveAll(id=>id==27);Play(29,Serial+1,0);
            }
            else if(s.PressureEnabled&&s.WaterDanger>=.5f&&(dangerMask&1)==0)
            {
                dangerMask|=1;Enqueue(27);
            }

            for(int i=pending.Count-1;i>=0;i--)
            {
                int id=pending[i];
                bool expired=id!=12&&queuedAt.TryGetValue(id,out float at)&&Time.time-at>20;
                if(expired||!SurvivalRelevant(id)){pending.RemoveAt(i);queuedAt.Remove(id);}
            }
            if(pending.Count==0||voiceChat)return;
            int index=pending.FindIndex(id=>id==27||id==96||id==98);if(index<0)index=0;
            int next=pending[index];
            if(!CanPlaySurvival(next))return;
            pending.RemoveAt(index);queuedAt.Remove(next);
            if(next>=76&&next<=93&&!cueRules.Allows(next,Time.time))return;
            spoken.Add(next);if(next==82)survivalValveTaught=true;
            Play(next,Serial+1,0);
        }

        bool SurvivalRelevant(int id)
        {
            var s=watch.State;
            switch(id)
            {
                case 12:return s.Complete;
                case 16:return !s.Complete;
                case 20:return s.Repaired;
                case 21:return s.Engine?.Running==true;
                case 22:return s.BeaconShining;
                case 27:return s.WaterDanger>=.5f;
                case 82:return s.Pressure?.CrewRequired==true&&!s.Repaired&&AtStation(7);
                case 83:return s.Pressure?.CrewRequired==true&&!s.Repaired&&s.Pressure.Holder==0;
                case 91:return !s.Radio.CodeAccepted&&!s.Radio.Completed;
                case 96:return s.Ships!=null&&s.Ships.ClearanceGranted&&!s.Ships.Finished;
                case 98:return s.Ships!=null&&s.Ships.PassedMask!=0;
                default:return false;
            }
        }

        bool CanPlaySurvival(int id)
        {
            if(watch.State.SuppressBackgroundNarration&&!HarborCueRules.Danger(id))return false;
            if(Cue==0)return true;
            float silence=Age-PresentationSeconds(Cue)-Extra;
            bool transition=id==12||id==20||id==21||id==22||id==98;
            return HarborCueRules.CanSpeak(ordinaryBurstCount,silence,transition,8,8);
        }
    }
}
