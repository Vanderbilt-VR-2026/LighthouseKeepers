using System;
using UnityEngine;
namespace LighthouseKeepers.Core
{
    // Driven by the host watch clock. Wave frequency is constant; only sea level/pressure vary.
    public static class StormSurgeModel
    {
        public static float Swell(double seconds,FinalTouchesTuning tuning)=>.5f+.5f*(float)Math.Sin(seconds*2*Math.PI/Math.Max(5,tuning.swellPeriodSeconds));
        public static float SeaRise(double seconds,int stage,float floodDanger,FinalTouchesTuning tuning)
        {
            float weather=Mathf.Clamp01((stage-1)/3f);
            float front=Mathf.SmoothStep(0,1,Mathf.Clamp01((float)seconds/90));
            return Mathf.Min(tuning.maximumSeaRiseM,.18f+.28f*weather+.28f*front+Mathf.Clamp01(floodDanger)*.9f+.12f*Swell(seconds,tuning));
        }
        public static float InletPressure(double seconds,FinalTouchesTuning tuning)=>1+tuning.swellLeakVariation*(2*Swell(seconds,tuning)-1);
    }
}
