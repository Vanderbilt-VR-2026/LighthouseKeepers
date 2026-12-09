using System;
using NUnit.Framework;
using UnityEngine;
using LighthouseKeepers.Core;
using LighthouseKeepers.Lobby;
namespace LighthouseKeepers.Net.Tests
{
    public sealed class FinalTouchesTests
    {
        FinalTouchesTuning tuning;ManualBilgePumpState pump;
        [SetUp] public void Setup(){tuning=ScriptableObject.CreateInstance<FinalTouchesTuning>();pump=new ManualBilgePumpState(tuning);}
        [TearDown] public void Cleanup()=>UnityEngine.Object.DestroyImmediate(tuning);
        [Test] public void OnlyOneCompleteReturnCycleRemovesWater(){Assert.Zero(pump.Sample(1,0,true,0));Assert.Zero(pump.Sample(1,.5f,true,.3));Assert.Zero(pump.Sample(1,1,true,.6));Assert.Zero(pump.Sample(1,1,true,.8));Assert.AreEqual(1,pump.Sample(1,0,true,1));Assert.AreEqual(1,pump.Cycles);for(int i=0;i<10;i++)Assert.Zero(pump.Sample(1,0,true,1.1+i*.1));Assert.AreEqual(1,pump.Cycles);}
        [Test] public void FastPartialRegripAndStaleCyclesDoNotDrain(){pump.Sample(1,0,true,0);pump.Sample(1,1,true,.1);Assert.Zero(pump.Sample(1,0,true,.2));pump.Sample(1,1,true,.5);pump.Release(1);pump.Sample(1,0,true,.8);pump.Sample(1,1,true,1.1);Assert.Zero(pump.Sample(1,0,true,2));Assert.Zero(pump.Cycles);}
        [Test] public void CompetingKeeperCannotStealOrDoubleCount(){pump.Sample(3,0,true,0);Assert.AreEqual(-1,pump.Sample(4,1,true,.3));pump.Release(4);Assert.AreEqual(3,pump.Holder);pump.Sample(3,1,true,.5);Assert.AreEqual(1,pump.Sample(3,0,true,1));Assert.AreEqual(1,pump.Cycles);pump.Expire(1.7);Assert.Zero(pump.Holder);Assert.Zero(pump.Sample(4,0,true,1.8));}
        [Test] public void WaterRecoveryHysteresisBuysARepairWindow(){pump.ObserveWater(.34f,.55f,true);Assert.True(pump.RecoveryNeeded);pump.ObserveWater(.30f,.55f,true);Assert.True(pump.RecoveryNeeded);pump.ObserveWater(.12f,.55f,true);Assert.False(pump.RecoveryNeeded);pump.ObserveWater(.30f,.55f,true);Assert.False(pump.RecoveryNeeded);pump.ObserveWater(.55f,.55f,false);Assert.False(pump.RecoveryNeeded);}
        [TestCase(float.NaN)][TestCase(float.PositiveInfinity)][TestCase(-.01f)][TestCase(1.01f)] public void InvalidStrokeRejected(float phase){Assert.AreEqual(-1,pump.Sample(1,phase,true,0));Assert.Zero(pump.Cycles);Assert.Zero(pump.Holder);}
        [Test] public void SnapshotCarriesWaterRecoveryAndRetryDropsOwnership(){pump.ObserveWater(.4f,.55f,true);pump.Sample(2,0,true,0);pump.Sample(2,1,true,.5);pump.Sample(2,0,true,1);var f=pump.Capture();Assert.True(f.Valid);var replica=new ManualBilgePumpState(tuning);replica.Apply(f);Assert.AreEqual(2,replica.Holder);Assert.AreEqual(1,replica.Cycles);Assert.True(replica.RecoveryNeeded);replica.Reset();Assert.Zero(replica.Holder);Assert.Zero(replica.Cycles);Assert.False(replica.RecoveryNeeded);f.phase=float.NaN;Assert.False(f.Valid);}
        [Test] public void NetworkPumpCommandsCannotReplayOrCrossAWatch(){var w=new CoopCommandWindow();Assert.True(w.Accept(2,1,4,4,CoopAction.ManualPump,0));Assert.False(w.Accept(2,1,4,4,CoopAction.ManualPump,0));Assert.False(w.Accept(2,2,3,4,CoopAction.ManualPump,0));Assert.False(w.Accept(2,2,4,4,CoopAction.ManualPump,float.NaN));}
        [Test] public void StarterMovesAtHalfReleaseSpeed(){Assert.AreEqual(4.8f,Resources.Load<S4M2Tuning>("S4M2Tuning").starterCycleSeconds,.001f);}
        [Test] public void HandPumpCanOutrunEarlyWatchInflowButCannotRepairThePipe(){float drainage=tuning.pumpDropPerCycleM/tuning.companionPumpCycleSeconds;var s=Resources.Load<S4Tuning>("S4Tuning");Assert.Greater(drainage,s.unpoweredRiseMPerSecond*1.2f);Assert.Less(tuning.pumpSafeFraction,tuning.pumpWarningFraction);Assert.Greater(s.failWaterSustainSeconds,tuning.companionPumpCycleSeconds*3);}
    }
}
