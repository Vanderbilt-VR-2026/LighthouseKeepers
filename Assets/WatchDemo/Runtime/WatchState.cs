using LighthouseKeepers.Core.Progression;
using System;
using System.Collections.Generic;
using UnityEngine;
using LighthouseKeepers.Core;

namespace LighthouseKeepers.WatchDemo
{
    public enum PowerState { Off, On }
    public sealed partial class WatchState
    {
        public ManualBilgePumpState ManualPump {get;} = new(FinalTouchesTuning.Current);
        public const string PipeStation = "STN_PIPE_LEAK", GeneratorStation = "STN_GENERATOR", RadioStation = "STN_RADIO_CONSOLE", BeaconStation="STN_BEACON_CONTROL";
        // Historical editor captures refer to this; physical M4 repair uses PipeRepairProfile.
        public const double RepairSeconds = 3.5;
        public const int RequiredStarterPulls = 3;
        readonly DayDefinition[] days;
        public KeeperGameMode Mode {get;}
        public bool Survival=>Mode==KeeperGameMode.Survival;
        public bool SurvivalPractice=>Survival&&Day==1&&SurvivalTuning.Current.firstDayPractice;
        public float FloodHeightCap=>SurvivalPractice?SurvivalTuning.Current.practiceWaterCap:Tutorial?Master.tutorialFloodCap:float.PositiveInfinity;
        public float BeamTolerance=>Survival?SurvivalTuning.Current.Beam(Day):Sprint5.BeamTolerance(Day);
        public S4Tuning Tuning {get;}
        public S4M2Tuning PowerTuning {get;}
        public ImmersionTuning Immersion {get;}
        public MasterPassTuning Master {get;}
        public ConnectedTasksTuning Connected {get;}
        public CrewRadioState CrewRadio {get;}
        public ObjectiveDirector Director {get;}
        public StormDirector Storm {get;}
        public PowerGrid Grid {get;}
        public WatchEngineState Engine {get;}
        public PressureValveState StartAssist {get;}=new PressureValveState(.6f);
        public bool RequiresStartAssist=>TimedStarter&&PairedCrew;
        int starterWorker=1;
        public bool HoldStartAssist(int actor,bool held){if(ReadOnly||Failed||Engine==null||Engine.Running)return false;StartAssist.SetCrew(RequiresStartAssist);return StartAssist.Hold(actor,held);}
        public bool PullStarterAs(int actor){int before=starterWorker;starterWorker=actor;try{return StarterPulled();}finally{starterWorker=before;}}
        public BeaconStationState Beacon {get;}
        public HouseFloodState HouseFlood {get;}
        bool resetting;
        public bool BeaconShining=>BeamTrackingMode?BeamEnergized:Beacon!=null?Beacon.Shining(HasPower(PowerCircuit.Beacon)):HasPower(PowerCircuit.Beacon);
        public bool IgniteBeacon(bool lit)=>!ReadOnly&&!Failed&&!IsPending(BeaconStation)&&Beacon!=null&&Engaged(Beacon.Ignite(lit,HasPower(PowerCircuit.Beacon)));
        public bool AlignBeacon(float angle)=>!ReadOnly&&!Failed&&!IsPending(BeaconStation)&&Beacon!=null&&Engaged(Beacon.Align(angle));
        public void WipeBeacon(float metres){if(!ReadOnly&&!Failed&&!IsPending(BeaconStation))Beacon?.Wipe(metres);}
        void BeaconChanged(){if(resetting)return;if(BeaconShining){BeaconDarkElapsed=0;if(!IsPending(BeaconStation))FinishJob(BeaconStation);}Changed?.Invoke();}
        public bool PrimeEngine()=>!TimedStarter&&!ReadOnly&&!Failed&&Engine!=null&&Engaged(Engine.Prime());
        public bool SetChoke(bool closed)=>!TimedStarter&&!ReadOnly&&!Failed&&Engine!=null&&Engaged(Engine.SetChoke(closed));
        public void PourFuel(float seconds){if(!ReadOnly&&!Failed&&Engine!=null){float before=Engine.Fuel;Engine.Pour(seconds);if(Engine.Fuel>before)EngageWatch();if(Campaign&&Engine.Settled&&!IsPending(GeneratorStation)&&!FuelJobPending)FinishJob(GeneratorStation);}}
        void EngineChanged()
        {
            if(resetting)return;
            ObserveTutorialFuelStop();
            bool wasPowered=Power==PowerState.On;
            if(Engine.Running)StartAssist.Reset();
            Power=Engine.Running?PowerState.On:PowerState.Off;
            if(Engine.Settled&&!IsPending(GeneratorStation)&&!FuelJobPending)FinishJob(GeneratorStation);
            else if(!Engine.Running&&Array.Exists(Definition.tasks,t=>t.stationId==GeneratorStation))faults.Add(GeneratorStation);
            if(Campaign&&!Engine.Running)AdvanceSchedule();
            if(Day3Balance)
            {
                if(!Engine.Running&&day3Stage==1){StartDay3Outage();return;}
                if(wasPowered&&!Engine.Running)day3GraceUntil=Elapsed+Day3GraceSeconds;
                if(Engine.Settled&&day3Stage==2)ActivateDay3UpperJobs();
            }
            StarterPulls=Math.Min(RequiredStarterPulls,Engine.Pulls);
            if(Grid!=null)Grid.SetEngine(Engine.Running);else Radio.SetPower(Engine.Running);
            Changed?.Invoke();
        }
        public bool HasPower(PowerCircuit circuit)=>Scare?.Dark!=true&&(Grid!=null?Grid.Powered(circuit):Power==PowerState.On);
        public bool SetCircuit(int circuit,bool selected)=>!ReadOnly&&!Failed&&Grid!=null&&Engaged(Grid.SetCircuit((PowerCircuit)circuit,selected));
        public bool ResetBreaker()=>!ReadOnly&&!Failed&&Grid!=null&&Engaged(Grid.ResetBreaker());
        void GridChanged(){if(resetting)return;Radio.SetPower(RadioAvailable);BeaconChanged();}
        public double HighWaterElapsed {get;private set;}
        public bool HighWaterFailed {get;private set;}
        public RadioAuthenticityState Authenticity {get;private set;}
        public CrewRecoveryState Recovery {get;private set;}
        public ScareSequenceState Scare {get;private set;}
        public bool RetryScare(){if(!Scare.Retry(HorrorTuning.Current.nightmareStart))return false;Recovery=new CrewRecoveryState(HorrorTuning.Current);Recovery.SetHumans(Scare.Participants);Changed?.Invoke();return true;}
        public void ResetSceneRecovery(){if(!ReadOnly){Recovery=new CrewRecoveryState(HorrorTuning.Current);Recovery.SetHumans(Scare.Participants);}}
        public SeaRecoveryState Sea {get;private set;}=new();
        public void ObserveSea(int a,Vector3 p,int b,Vector3 q,float dt){if(ReadOnly||Failed)return;Sea.Tick(a,p,b,q,dt,Survival);if(Sea.lost)Changed?.Invoke();}
        int keeperCount=1;
        public int HumanKeeperCount=>keeperCount;
        public void SetKeeperCount(int count){if(!ReadOnly){keeperCount=Math.Max(1,count);if(keeperCount>1)SetScriptedPartner(false);Pressure?.SetCrew(PairedCrew&&RequiresCrewValve);StartAssist.SetCrew(RequiresStartAssist);if(Elapsed==0)balanceCrew=keeperCount>1;}}
        readonly HashSet<string> faults = new HashSet<string>();
        int index;
        public bool NetworkRehearsal { get; private set; }
        public bool RemoteReplica { get; private set; }
        LighthouseKeepers.Lobby.ICoopWatchLink coop;
        public LighthouseKeepers.Lobby.ICoopWatchLink Coop
        {get=>coop;set{coop=value;}}
        public bool ReadOnly => NetworkRehearsal || RemoteReplica;
        public void SetRemoteReplica(bool value)
        { RemoteReplica=value;if(Scare!=null)Scare.ReadOnly=ReadOnly; if(Authenticity!=null)Authenticity.ReadOnly=ReadOnly;if(Recovery!=null)Recovery.ReadOnly=ReadOnly; if(Lanterns!=null)Lanterns.ReadOnly=ReadOnly;if(Flares!=null)Flares.ReadOnly=ReadOnly;if(Drowned!=null)Drowned.ReadOnly=ReadOnly;if(Sabotage!=null)Sabotage.ReadOnly=ReadOnly;if(Ships!=null)Ships.ReadOnly=ReadOnly;if(Tension!=null)Tension.ReadOnly=ReadOnly;if(Fear!=null)Fear.ReadOnly=ReadOnly; StartAssist.ReadOnly=ReadOnly;Pipe.ReadOnly=Radio.ReadOnly=ReadOnly;if(Pressure!=null)Pressure.ReadOnly=ReadOnly;if(CrewRadio!=null)CrewRadio.ReadOnly=ReadOnly;if(Grid!=null)Grid.ReadOnly=ReadOnly;if(Engine!=null)Engine.ReadOnly=ReadOnly;if(Beacon!=null)Beacon.ReadOnly=ReadOnly; }
        public void SetNetworkRehearsal(bool value)
        {NetworkRehearsal=value;if(Scare!=null)Scare.ReadOnly=ReadOnly;if(Authenticity!=null)Authenticity.ReadOnly=ReadOnly;if(Recovery!=null)Recovery.ReadOnly=ReadOnly;if(Lanterns!=null)Lanterns.ReadOnly=ReadOnly;if(Flares!=null)Flares.ReadOnly=ReadOnly;if(Drowned!=null)Drowned.ReadOnly=ReadOnly;if(Sabotage!=null)Sabotage.ReadOnly=ReadOnly;if(Ships!=null)Ships.ReadOnly=ReadOnly;if(Tension!=null)Tension.ReadOnly=ReadOnly;if(Fear!=null)Fear.ReadOnly=ReadOnly;StartAssist.ReadOnly=ReadOnly;Pipe.ReadOnly=Radio.ReadOnly=ReadOnly;if(Pressure!=null)Pressure.ReadOnly=ReadOnly;if(CrewRadio!=null)CrewRadio.ReadOnly=ReadOnly;if(Grid!=null)Grid.ReadOnly=ReadOnly;if(Engine!=null)Engine.ReadOnly=ReadOnly;if(Beacon!=null)Beacon.ReadOnly=ReadOnly;}
        public event Action Changed;
        public RadioState Radio {get;}
        public PipeRepairState Pipe {get;}
        public double BeaconDarkElapsed {get;private set;}
        public double BeaconDarkLimit=>Ships!=null?Ships.ThreatLimit(Elapsed):Definition.beaconDarkLimitSeconds*(Tuning&&Tuning.difficulty?Tuning.beaconLimitMultiplier:1);
        public double BeaconDarkRemaining=>Ships!=null?Ships.ThreatRemaining(Elapsed):Math.Max(0,BeaconDarkLimit-BeaconDarkElapsed)+BeaconGraceRemaining;
        public bool BeaconDarkFailed {get;private set;}
        public string FailureMessage=>Scare?.Failed==true?"The nightmare took you. Retry from the wake-up.":Recovery?.Failed==true?PlayerStrings.Get("loss.rescue"):Ships?.Lost==true?string.Format(PlayerStrings.Get("loss.ship"),PlayerStrings.Get(Scenario.ships[Ships.WreckIndex].nameKey)):Sea.lost?PlayerStrings.Get("loss.sea"):HighWaterFailed?LighthouseKeepers.Core.PlayerStrings.Get("legacy.WatchState.1"):BeaconDarkFailed?LighthouseKeepers.Core.PlayerStrings.Get("legacy.WatchState.2"):LighthouseKeepers.Core.PlayerStrings.Get("legacy.WatchState.3");
        int repairSeed=System.Environment.TickCount;
        public DayDefinition Definition => days[index];
        public int Day => Definition.day;
        public double Duration => Campaign ? (balanceCrew?Scenario.crewSeconds:Scenario.soloSeconds)+(Ships?.DepartureWait??0)+(Tutorial?Ships?.TutorialDelay??0:0) : Day3Balance ? (balanceCrew?Tuning.day3CrewSeconds:Tuning.day3SoloSeconds) : Definition.dayLengthSeconds*(Tuning&&Tuning.difficulty?Tuning.dayLengthMultiplier:1);
        public double Elapsed { get; private set; }
        public bool BriefingHeld {get;private set;}
        public void HoldBriefing(bool value){if(!ReadOnly)BriefingHeld=value;}
        public int StarterPulls { get; private set; }
        public bool Repaired => !faults.Contains(PipeStation);
        public PowerState Power { get; private set; }
        int replicaObjective;
        public int ObjectiveIndex
        {
            get
            {
                if(RemoteReplica)return replicaObjective;
                if(Complete)return HasNextDay?-1:-2;
                int first=-2,generator=-1,pipe=-1,beacon=-1;
                for(int i=0;i<Definition.tasks.Length;i++){var id=Definition.tasks[i].stationId;if(IsDone(id)||IsPending(id))continue;if(first<0)first=i;if(id==GeneratorStation)generator=i;if(id==PipeStation)pipe=i;if(id==BeaconStation)beacon=i;}
                if(Power==PowerState.Off&&generator>=0)return generator;
                if(beacon>=0&&!BeaconShining&&(Day3Balance||BeaconDarkRemaining<20))return beacon;
                return pipe>=0?pipe:first;
            }
        }
        public bool IsDone(string station) => !faults.Contains(station);
        public int CompletedTasks { get { int n = 0; foreach (var task in Definition.tasks) if (IsDone(task.stationId)) n++; return n; } }
        public bool Complete => Scare?.Paused!=true && Recovery?.LessonActive!=true && Recovery?.AnyDown!=true && CompletedTasks == Definition.tasks.Length && (schedule==null||schedule.Finished) && (Ships==null||Ships.Finished||Survival&&Ships.Lost);
        public bool HasNextDay => Survival || index + 1 < days.Length;
        public bool Failed => Survival?!SurvivalPractice&&HighWaterFailed:Scare?.Failed==true || Recovery?.Failed==true || Ships?.Lost==true || Sea.lost || !Tutorial&&(HighWaterFailed || BeaconDarkFailed || (Elapsed >= Duration && !Complete));
        public WatchState() : this(Resources.Load<DayCatalog>("WatchDays").days, 1) { }
        public WatchState(DayDefinition[] definitions, int firstDay):this(definitions,firstDay,null){}
        public WatchState(DayDefinition[] definitions, int firstDay,S4Tuning tuning):this(definitions,firstDay,tuning,null){}
        public WatchState(DayDefinition[] definitions, int firstDay,S4Tuning tuning,S4M2Tuning powerTuning)
            :this(definitions,firstDay,tuning,powerTuning,null){}
        public WatchState(DayDefinition[] definitions, int firstDay,S4Tuning tuning,S4M2Tuning powerTuning,ImmersionTuning immersion):this(definitions,firstDay,tuning,powerTuning,immersion,KeeperGameMode.Campaign){}
        public WatchState(DayDefinition[] definitions,int firstDay,S4Tuning tuning,S4M2Tuning powerTuning,ImmersionTuning immersion,KeeperGameMode mode)
        {
            Mode=mode;
            if(Survival)definitions=new[]{SurvivalTuning.Current.Day(firstDay)};
            if (definitions == null || definitions.Length == 0) throw new ArgumentException("No authored watch days");
            days = definitions;
            Tuning=tuning&&tuning.enabledForWatch?tuning:null;
            if(Tuning&&Tuning.houseDoorwayFlow)HouseFlood=new HouseFloodState(Tuning);
            Immersion=immersion&&immersion.enabledForWatch?immersion:null;
            Master=Immersion?MasterPassTuning.Current:null;
            Sprint5=Sprint5Tuning.Current;
            var connected=Master?ConnectedTasksTuning.Current:null;Connected=connected&&connected.enabledForWatch?connected:null;
            if(Master&&Master.objectiveDirector)Director=new ObjectiveDirector(this);
            if(Master&&Master.stormClock)Storm=new StormDirector(this);
            bool forgiving=Immersion&&Immersion.forgivingPipe;
            Pipe=new PipeRepairState(Resources.Load<PipeRepairProfile>(forgiving?"ImmersionPipeRepair":"PipeRepair"),forgiving);
            Pipe.PullTowardTightens=forgiving&&Immersion.leverPipe&&Immersion.pullTowardTightens;
            if(Tuning&&Tuning.difficulty)Pipe.RetainedPartialProgress=Tuning.slipRetainedFraction;
            Pipe.Changed+=()=>{if(Pipe.TurnsDone>0||Pipe.StrokeDegrees>0)EngageWatch();Changed?.Invoke();};Pipe.Completed+=()=>CompleteRepair();
            InitializePressure();if(Connected&&Connected.handheldRadios)CrewRadio=new CrewRadioState(Connected.holdTimeoutSeconds);
            Radio=new RadioState(Resources.Load<RadioProgram>("StormRadio"));
            Radio.BroadcastReady=()=>Campaign&&Scenario.radioClearance?Repaired&&Engine?.Settled!=false:!Connected||!Connected.dependencies||BeaconShining;
            Radio.BroadcastCompleted+=()=>FinishJob(RadioStation);
            PowerTuning=powerTuning&&powerTuning.enabledForWatch?powerTuning:null;
            if(PowerTuning&&PowerTuning.powerGrid){Grid=new PowerGrid(PowerTuning.pumpLoad,PowerTuning.beaconLoad,PowerTuning.radioLoad,PowerTuning.lightsLoad);Grid.Changed+=GridChanged;}
            if(PowerTuning&&PowerTuning.generatorSequence){Engine=new WatchEngineState(PowerTuning){IgnoreExtraPulls=Immersion&&Immersion.forgivingGenerator,Guided=Master&&Master.friendlyGenerator};Engine.Changed+=EngineChanged;}
            if(PowerTuning&&PowerTuning.beaconStation){Beacon=new BeaconStationState(PowerTuning);Beacon.Changed+=BeaconChanged;}
            index = Array.FindIndex(days, d => d.day == firstDay);
            if (index < 0) throw new ArgumentOutOfRangeException(nameof(firstDay));
            Reset();
        }
        public void Tick(double seconds)
        {
            if (seconds < 0 || double.IsNaN(seconds) || double.IsInfinity(seconds)) throw new ArgumentOutOfRangeException(nameof(seconds));
            bool wasFailed = Failed;
            if(wasFailed||ReadOnly||BriefingHeld||Scare.Paused)return;
            // Substep only the campaign so event time and grace do not depend on frame size.
            if(Campaign&&seconds>.25){while(seconds>.25&&!Failed){Tick(.25);seconds-=.25;}if(seconds>0&&!Failed)Tick(seconds);return;}
            if(Recovery.LessonActive){Recovery.Tick((float)seconds);Drowned?.Tick(Elapsed,false,true,false);return;}
            AdvanceSchedule();
            // Split only the scheduled Day 3 boundary; a long simulation tick must not skip the stage.
            if(Day3Balance&&day3Stage==1)
            {
                double until=Tuning.day3GeneratorFailureSeconds-Elapsed;
                if(until>0&&seconds>until){Tick(until);Tick(seconds-until);return;}
            }
            if(GeneratorTutorial&&!NightTwoOutage){double until=NightTwoFuelFailure?FuelRunoutRemaining:Master.nightTwoOutageSeconds-Elapsed;if(until>.00001&&seconds>until){Tick(until);Tick(seconds-until);return;}}
            double darkSeconds=Math.Max(0,seconds-BeaconGraceRemaining);
            Recovery?.Tick((float)seconds);StartAssist.Tick((float)seconds);Pressure?.Tick((float)seconds);if(!Tutorial&&!SurvivalPractice)Lanterns?.Tick((float)seconds);
            simulationSliceEnd=Elapsed+seconds;PaceArrivalFuel();WarnFuelSabotage();Engine?.Tick((float)seconds);
            Beacon?.Tick((float)seconds,HasPower(PowerCircuit.Beacon));
            if(Ships==null&&!Tutorial&&!BeaconShining && Definition.beaconDarkLimitSeconds>0)
            {BeaconDarkElapsed=Math.Min(BeaconDarkLimit,BeaconDarkElapsed+darkSeconds);BeaconDarkFailed=BeaconDarkElapsed>=BeaconDarkLimit;}
            double shipFrom=Elapsed;
            Elapsed = Survival?Elapsed+seconds:Math.Min(Duration, Elapsed + seconds);
            TickShips(shipFrom);
            if(Day3Balance&&day3Stage==1&&Elapsed>=Tuning.day3GeneratorFailureSeconds)StartDay3Outage();
            if(GeneratorTutorial&&!NightTwoFuelFailure&&!NightTwoOutage&&Elapsed>=Master.nightTwoOutageSeconds)TutorialOutage();
            AdvanceSchedule();
            Radio.Tick(seconds,!Failed);ObservePressure();TickDrowned();TickTension();Storm?.Tick();
            if (wasFailed != Failed) Changed?.Invoke();
        }
        public void AdvanceHouseFlood(float seconds,float height)
        {if(!ReadOnly&&!Failed)HouseFlood?.Step(seconds,height,Repaired&&HasPower(PowerCircuit.Pump));}
        public void ObserveWater(double seconds,float height)
        {
            if(BriefingHeld||Recovery.LessonActive||Scare.Paused)return;
            if(!double.IsFinite(seconds)||seconds<0||!float.IsFinite(height))throw new ArgumentOutOfRangeException();
            if(!ReadOnly){LatestWater=height;ManualPump.ObserveWater(height,Tuning?Tuning.failWaterHeightM:.55f,!SurvivalPractice&&!Failed);ObservePressure();}
            if(Tutorial||SurvivalPractice||ReadOnly||Failed||!Tuning||!Tuning.highWaterLoss)return;
            if(WatchStartHeld||StationGraceRemaining>0){HighWaterElapsed=0;return;}
            HighWaterElapsed=height>=Tuning.failWaterHeightM?Math.Min(Tuning.failWaterSustainSeconds,HighWaterElapsed+seconds):0;
            if(HighWaterElapsed>=Tuning.failWaterSustainSeconds){HighWaterFailed=true;Changed?.Invoke();}
        }
        public bool CompleteRepair()
        {
            if (ReadOnly || Failed || Repaired) return false;
            EngageWatch();FinishJob(PipeStation);if(Day3Balance&&day3Stage==1)StartDay3Outage();Changed?.Invoke(); return true;
        }
        // Called once per full stroke by the constrained interaction, never per frame.
        public bool TimedStarter=>Campaign&&PowerTuning&&PowerTuning.timedCampaignStarter;
        public float StarterPhase=>Mathf.PingPong((float)Elapsed*2/Mathf.Max(.5f,PowerTuning?PowerTuning.starterCycleSeconds:4.8f),1);
        public bool StarterInWindow=>Mathf.Abs(StarterPhase-.5f)<=PowerTuning.starterWindowWidth*.5f;
        public bool StarterPulled()
        {
            if(ReadOnly||Failed||RequiresStartAssist&&!StartAssist.Allows(starterWorker))return false;
            if(Engine!=null)return Engaged(TimedStarter?Engine.TimedPull(Mathf.Abs(StarterPhase-.5f)<=PowerTuning.starterWindowWidth*.5f+PowerTuning.starterNetworkTolerance):Engine.Pull());
            if (Power == PowerState.On) return false;
            StarterPulls++;
            if (StarterPulls >= RequiredStarterPulls) { faults.Remove(GeneratorStation); Power = PowerState.On; if(Grid!=null)Grid.SetEngine(true);else {BeaconDarkElapsed=0; Radio.SetPower(true);} }
            Changed?.Invoke(); return true;
        }
        public bool Sleep()
        {
            if (ReadOnly || Failed || !Complete || !HasNextDay) return false;
            nightStartSeenMask=seenStationMask;if(Survival){var old=days[0];days[0]=SurvivalTuning.Current.Day(checked(Day+1));ReleaseSurvivalDay(old);}else index++; Reset(); return true;
        }
        public void Retry()
        {
            if(ReadOnly)return;
            // A flood ends an endless Survival run. The next attempt starts fresh;
            // Campaign keeps its established retry-from-this-night behavior.
            if(Survival&&Failed)
            {
                var first=SurvivalTuning.Current.Day(1);var old=days[0];days[0]=first;ReleaseSurvivalDay(old);
                seenStationMask=nightStartSeenMask=0;
            }
            else seenStationMask=nightStartSeenMask;
            Reset();
        }
        public bool ReplayFromDayOne()
        {
            if (ReadOnly || Failed || !Complete || HasNextDay) return false;
            int first = Array.FindIndex(days, day => day.day == 1);
            if (first < 0) return false;
            seenStationMask=nightStartSeenMask=0;index = first; Reset(); return true;
        }
        public WatchSnapshot Capture(float waterHeight)
        {
            int done=0;
            for(int i=0;i<Definition.tasks.Length;i++)if(IsDone(Definition.tasks[i].stationId))done|=1<<i;
            return new WatchSnapshot { manualPump=ManualPump.Capture(), scare=Scare.Capture(), breathMask=BreathMask, assistActor=StartAssist.Holder, mode=(int)Mode, briefingHeld=BriefingHeld, authenticity=Authenticity.Capture(), recovery=Recovery?.Capture()??new RecoveryFrame(), scriptedPartner=ScriptedPartner,keepers=keeperCount,lanterns=Lanterns?.Capture()??new LanternFrame(),flares=Flares?.Capture()??new FlareFrame(), drowned=Drowned?.Capture()??new DrownedFrame(), sabotage=Sabotage?.Capture()??new SabotageFrame(), ships=Ships?.Capture()??new ShipFrame(), fear=Fear?.Capture()??new FearFrame(),tension=Tension?.Capture()??new TensionFrame(), campaignEnabled=Campaign,nightFaultMask=schedule?.FiredMask??0,nightSawPowerOff=schedule?.SawPowerOff??false,nightReliefUntil=schedule?.ReliefUntil??0,nightNextFaultAt=schedule?.NextFaultAt??0,nightGraceUntil=schedule?.GraceUntil??0,watchEngaged=watchEngaged,watchGateElapsed=watchGateElapsed,stationGraceUntil=stationGraceUntil,seenStationMask=seenStationMask,nightStartSeenMask=nightStartSeenMask, handheldEnabled=CrewRadio!=null,radioActor0=CrewRadio?.Actor(0)??0,radioActor1=CrewRadio?.Actor(1)??0, valveEnabled=Pressure!=null,valveCrew=Pressure?.CrewRequired??false,valveClamped=Pressure?.Clamped??false,valveActor=Pressure?.Holder??0, nightTwoOutage=NightTwoOutage,firstGeneratorGraceUntil=firstGeneratorGraceUntil,stormStage=Storm?.Stage??1,peakDanger=PeakDanger,previousCloseCall=PreviousCloseCall,directorEnabled=Director!=null,stepA=(int)(Director?.First??KeeperStep.None),stepB=(int)(Director?.Second??KeeperStep.None),actorA=Director?.FirstActor??0,actorB=Director?.SecondActor??0,houseWaterVolume=HouseFlood?.Volume??0,day3Stage=day3Stage,day3Crew=balanceCrew,day3GraceUntil=day3GraceUntil,objectiveIndex=ObjectiveIndex,day=Day,elapsed=Elapsed,water=waterHeight,power=(int)Power,doneMask=done,
                beaconStationEnabled=Beacon!=null,beaconIgnited=Beacon?.Ignited??false,beaconAlignment=Beacon?.Alignment??0,beaconTarget=Beacon?.Target??0,beaconSoot=Beacon?.Soot??0,
                engineConsumption=Engine?.Consumption??0,engineEnabled=Engine!=null,fuel=Engine?.Fuel??0,primer=Engine?.Primer??0,enginePulls=Engine?.Pulls??0,engineClosedPulls=Engine?.ClosedPulls??0,chokeClosed=Engine?.ChokeClosed??false,engineSettled=Engine?.Settled??false,chokeRemaining=Engine?.OpenRemaining??0,engineFloodRemaining=Engine?.FloodRemaining??0,coughSerial=Engine?.CoughSerial??0,
                gridEnabled=Grid!=null,gridCapacity=Grid?.Capacity??0,gridMask=Grid?.SelectedMask??0,gridTripped=Grid?.Tripped??false,
                beaconDarkElapsed=BeaconDarkElapsed,beaconDarkFailed=BeaconDarkFailed,starterPulls=StarterPulls,
                sea=Sea,highWaterElapsed=HighWaterElapsed,highWaterFailed=HighWaterFailed,
                bolts=Pipe.BoltsDone,activeBolt=Pipe.ActiveBolt,turns=Pipe.TurnsDone,stroke=Pipe.StrokeDegrees,
                seal=Pipe.SealElapsed,needsReturn=Pipe.NeedsReturn,
                order0=Pipe.Order(0),order1=Pipe.Order(1),order2=Pipe.Order(2),seat=Pipe.SeatElapsed,
                direction=Pipe.Direction,returned=Pipe.Returned,touching=Pipe.Touching,
                radioHeld=Radio.Held,radioTrigger=Radio.Trigger,
                radioMain=Radio.MainOn,radioLocked=Radio.Locked,radioDone=Radio.Completed,frequency=Radio.FrequencyMHz,
                lockElapsed=Radio.LockElapsed,transmitElapsed=Radio.TransmitElapsed,codeProgress=Radio.CodeProgress };
        }
        public bool ApplyRemote(WatchSnapshot snapshot)
        {
            if(!RemoteReplica || snapshot==null || snapshot.mode!=(int)Mode || !snapshot.Valid() || snapshot.day!=3&&snapshot.authenticity.stage!=0)return false;
            int next=Survival?0:Array.FindIndex(days,d=>d.day==snapshot.day);
            if(next<0)return false;
            var target=Survival&&snapshot.day!=Day?SurvivalTuning.Current.Day(snapshot.day):days[next];
            bool accepted=false;try {
            if(next<0 || snapshot.objectiveIndex>=target.tasks.Length || !Survival&&snapshot.elapsed>SnapshotDuration(target,snapshot.day3Crew)+snapshot.ships.departureWait+(target.scenario?.noFail==true?TutorialShipDelay(target,snapshot.ships):0)+.001 || (snapshot.doneMask>>target.tasks.Length)!=0)return false;
            if(snapshot.scare.scene!=0&&(Survival||snapshot.day!=2||!HorrorTuning.Current.nightmareEnabled))return false;
            if(snapshot.lanterns.enabled!=(NewLanterns(target)!=null))return false;
            if(snapshot.flares.enabled!=(NewFlares(target)!=null))return false;
            if(!ValidDrowned(target,snapshot)||!ValidSabotage(target,snapshot)||!ValidShipSnapshot(target,snapshot)||!ValidCampaignSnapshot(target,snapshot)||!ValidDay3Snapshot(target,snapshot)||!ValidGraceSnapshot(snapshot,target))return false;
            if(snapshot.firstGeneratorGraceUntil>snapshot.elapsed+(Master?Master.firstGeneratorGraceSeconds:0)+.01)return false;
            if(snapshot.fear.enabled!=(!Survival&&Master&&Sprint5&&Sprint5.fearFeedback&&target.scenario?.configured==true))return false;
            if(snapshot.directorEnabled!=(Director!=null)||snapshot.valveEnabled!=(Pressure!=null)||snapshot.handheldEnabled!=(CrewRadio!=null))return false;
            if(snapshot.gridEnabled!=(Grid!=null)||snapshot.engineEnabled!=(Engine!=null)||snapshot.beaconStationEnabled!=(Beacon!=null))return false;
            if(Grid!=null&&!Grid.ApplyReplica(snapshot.gridCapacity,snapshot.gridMask,snapshot.power==1,snapshot.gridTripped))return false;
            Beacon?.ApplyReplica(snapshot.beaconIgnited,snapshot.beaconAlignment,snapshot.beaconTarget,0,0);
            Engine?.ApplyReplica(snapshot.fuel,snapshot.primer,snapshot.enginePulls,snapshot.chokeClosed,snapshot.power==1,snapshot.engineSettled,snapshot.chokeRemaining,snapshot.engineFloodRemaining,snapshot.coughSerial,snapshot.engineConsumption,snapshot.engineClosedPulls);
            breathReplica=snapshot.breathMask;BriefingHeld=snapshot.briefingHeld;
            Authenticity=new RadioAuthenticityState(HorrorTuning.Current){ReadOnly=true};Authenticity.Apply(snapshot.authenticity);
            Recovery=new CrewRecoveryState(HorrorTuning.Current){ReadOnly=true};Recovery.Apply(snapshot.recovery);
            Scare=new ScareSequenceState(HorrorTuning.Current){ReadOnly=true};Scare.Apply(snapshot.scare);
            Fear=snapshot.fear.enabled?new KeeperFearState{ReadOnly=true}:null;Fear?.Apply(snapshot.fear);
            Ships=NewShips(target);Ships?.Apply(snapshot.ships,snapshot.elapsed);
            Tension=NewTension(target);if(Tension!=null)Tension.Apply(snapshot.tension,snapshot.elapsed);
            Sabotage=NewSabotage(target);Sabotage?.Apply(snapshot.sabotage,snapshot.nightFaultMask,snapshot.elapsed);
            Lanterns=NewLanterns(target);Lanterns?.Apply(snapshot.lanterns);
            Flares=NewFlares(target);Flares?.Apply(snapshot.flares,snapshot.elapsed);
            Drowned=NewDrowned(Sabotage,target);Drowned?.Apply(snapshot.drowned,snapshot.elapsed);
            if(snapshot.campaignEnabled){schedule=new NightSchedule(target.scenario,Tension,Sabotage);schedule.Apply(snapshot.nightFaultMask,snapshot.nightSawPowerOff,snapshot.nightReliefUntil,snapshot.nightNextFaultAt,snapshot.nightGraceUntil);}else schedule=null;
            if(Survival&&target!=days[0]){ReleaseSurvivalDay(days[0]);days[0]=target;}accepted=true;
            keeperCount=Math.Max(1,snapshot.keepers);ScriptedPartner=snapshot.scriptedPartner;day3Stage=snapshot.day3Stage;balanceCrew=snapshot.day3Crew;day3GraceUntil=snapshot.day3GraceUntil;replicaObjective=snapshot.objectiveIndex;index=next;Elapsed=snapshot.elapsed;Power=(PowerState)snapshot.power;StarterPulls=snapshot.starterPulls;
            BeaconDarkElapsed=snapshot.beaconDarkElapsed;BeaconDarkFailed=snapshot.beaconDarkFailed;
            ManualPump.Apply(snapshot.manualPump);Sea=snapshot.sea;HighWaterElapsed=snapshot.highWaterElapsed;HighWaterFailed=snapshot.highWaterFailed;
            watchEngaged=snapshot.watchEngaged;watchGateElapsed=snapshot.watchGateElapsed;stationGraceUntil=snapshot.stationGraceUntil;seenStationMask=snapshot.seenStationMask;nightStartSeenMask=snapshot.nightStartSeenMask;
            NightTwoOutage=snapshot.nightTwoOutage;firstGeneratorGraceUntil=snapshot.firstGeneratorGraceUntil;
            HouseFlood?.Apply(snapshot.houseWaterVolume);LatestWater=snapshot.water;PeakDanger=snapshot.peakDanger;PreviousCloseCall=snapshot.previousCloseCall;
            faults.Clear();for(int i=0;i<Definition.tasks.Length;i++)if((snapshot.doneMask&(1<<i))==0)faults.Add(Definition.tasks[i].stationId);
            StartAssist.Apply(RequiresStartAssist,false,snapshot.assistActor);CrewRadio?.Apply(snapshot.radioActor0,snapshot.radioActor1);Pressure?.Apply(snapshot.valveCrew,snapshot.valveClamped,snapshot.valveActor);Pipe.ApplyReplica(snapshot);Radio.SetNight(Campaign?Day:0);Radio.ApplyReplica(snapshot);Storm?.Apply(snapshot.stormStage);Director?.Apply(snapshot.stepA,snapshot.stepB,snapshot.actorA,snapshot.actorB);Changed?.Invoke();return true;
            }finally {if(!accepted&&Survival&&target!=days[0])ReleaseSurvivalDay(target);}
        }
        public void DisposeSurvival(){if(Survival)ReleaseSurvivalDay(days[0]);}
        static void ReleaseSurvivalDay(DayDefinition d){if(Application.isPlaying)UnityEngine.Object.Destroy(d);else UnityEngine.Object.DestroyImmediate(d);}

        void Reset()
        {
            ManualPump.Reset();PreviousCloseCall=Complete&&PeakDanger>.8f;PeakDanger=0;LatestWater=0;
            breathLease[0]=breathLease[1]=0;breathReplica=0;resetting=true;ResetWatchGate();NightTwoOutage=false;firstGeneratorGraceUntil=0;HouseFlood?.Reset();Director?.Reset();Storm?.Reset();
            Pressure?.SetCrew(PairedCrew&&RequiresCrewValve);Pressure?.Reset();StartAssist.SetCrew(RequiresStartAssist);StartAssist.Reset();CrewRadio?.Clear();PipeWorkerActor=0;
            Elapsed = simulationSliceEnd = 0; BeaconDarkElapsed=0; BeaconDarkFailed=false; StarterPulls = 0; faults.Clear();
            Authenticity=new RadioAuthenticityState(HorrorTuning.Current){ReadOnly=ReadOnly};
            Scare=new ScareSequenceState(HorrorTuning.Current){ReadOnly=ReadOnly};
            Recovery=new CrewRecoveryState(HorrorTuning.Current){ReadOnly=ReadOnly};Sea=new();HighWaterElapsed=0;HighWaterFailed=false;
            foreach (var fault in Definition.startingFaults) faults.Add(fault);
            Ships=NewShips(Definition);
            Tension=NewTension(Definition);
            Fear=!Survival&&Master&&Sprint5&&Sprint5.fearFeedback&&Campaign?new KeeperFearState{ReadOnly=ReadOnly}:null;shipFear=0;
            Sabotage=NewSabotage(Definition);
            Lanterns=NewLanterns(Definition);
            Flares=NewFlares(Definition);
            Drowned=NewDrowned(Sabotage,Definition);
            schedule=Campaign?new NightSchedule(Scenario,Tension,Sabotage):null;
            if(Campaign){faults.Clear();foreach(var task in Definition.tasks)faults.Add(task.stationId);}
            day3Stage=Day3Balance?1:0;day3GraceUntil=0;balanceCrew=keeperCount>1;
            Power = !Campaign&&!GeneratorTutorial&&!Day3Balance&&faults.Contains(GeneratorStation) ? PowerState.Off : PowerState.On;
            Beacon?.Reset(Campaign||Day3Balance||Definition.beaconInitiallyLit,Campaign||Day3Balance?Definition.beaconTargetAlignment:Definition.beaconInitialAlignment,Definition.beaconTargetAlignment,0,0);
            Engine?.Reset(Campaign?Scenario.arrivalFuelFraction:Day3Balance?Tuning.day3ArrivalFuel:Definition.initialFuelFraction,Day3Balance?Tuning.day3FuelDrainPerSecond:NightTwoFuelFailure?TutorialFuelDrain:Definition.fuelDrainPerSecond,Power==PowerState.On);
            if(Grid!=null)Grid.Reset(Definition.powerCapacity,Definition.initialCircuitMask,Power==PowerState.On);
            Radio.SetNight(Campaign?Day:0);Radio.Reset(RadioAvailable);
            Pipe.Reset(unchecked(++repairSeed),Repaired);
            resetting=false;
            AdvanceSchedule();TickTension();Storm?.Tick();
            // Day 1 begins with a healthy engine. It is not a separate visit or
            // repair objective, and the existing completion mask shares that fact.
            if(Survival&&Day==1&&Engine?.Settled==true)faults.Remove(GeneratorStation);
            Changed?.Invoke();
        }
    }
}
