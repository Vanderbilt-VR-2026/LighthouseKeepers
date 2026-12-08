using UnityEngine;
using UnityEngine.Rendering;
using LighthouseKeepers.Core;
namespace LighthouseKeepers.WatchDemo
{
    // Bounded cosmetic effect. Fill eligibility and fuel accounting remain in
    // WatchEngineControls/WatchState and are identical for both keepers.
    public sealed class FuelPourPresentation : MonoBehaviour
    {
        const int Segments=18;
        readonly Vector3[] points=new Vector3[Segments];
        LineRenderer stream;ParticleSystem droplets;Material liquid,spray;float remainder;
        public LineRenderer Stream=>stream;
        public ParticleSystem Droplets=>droplets;
        void Awake()
        {
            var shader=Resources.Load<Shader>("FuelLiquid");
            liquid=new Material(shader){name="Warm translucent fuel"};spray=new Material(shader){name="Fuel droplets"};spray.SetFloat("_Droplet",1);
            stream=gameObject.AddComponent<LineRenderer>();stream.sharedMaterial=liquid;stream.useWorldSpace=true;
            stream.positionCount=Segments;stream.numCornerVertices=2;stream.numCapVertices=3;stream.enabled=false;
            stream.shadowCastingMode=ShadowCastingMode.Off;stream.receiveShadows=false;
            stream.widthCurve=new AnimationCurve(new Keyframe(0,.7f),new Keyframe(.18f,1),new Keyframe(.6f,.73f),new Keyframe(1,.35f));
            var root=new GameObject("Fuel sputter and filler splash");root.transform.SetParent(transform,false);droplets=root.AddComponent<ParticleSystem>();
            var main=droplets.main;main.playOnAwake=false;main.loop=false;main.maxParticles=32;main.startLifetime=.25f;main.startSize=.012f;main.startSpeed=0;main.gravityModifier=.7f;main.simulationSpace=ParticleSystemSimulationSpace.World;
            var emission=droplets.emission;emission.enabled=false;var shape=droplets.shape;shape.enabled=false;
            var renderer=droplets.GetComponent<ParticleSystemRenderer>();renderer.sharedMaterial=spray;renderer.renderMode=ParticleSystemRenderMode.Stretch;renderer.lengthScale=1.3f;renderer.velocityScale=.13f;renderer.shadowCastingMode=ShadowCastingMode.Off;
            droplets.Play();
        }
        public void Sample(bool pouring,Vector3 tip,Vector3 filler,float seconds)
        {
            stream.enabled=pouring;if(!pouring){remainder=0;return;}
            var tune=FinalTouchesTuning.Current;float clock=Time.time;
            var side=Vector3.Cross(filler-tip,Vector3.up).normalized;if(side.sqrMagnitude<.1f)side=Vector3.right;
            for(int i=0;i<Segments;i++){
                float t=(float)i/(Segments-1),arc=4*t*(1-t);
                points[i]=Vector3.Lerp(tip,filler,t)+Vector3.down*(.026f*arc)+side*(Mathf.Sin(t*12-clock*19)*.0035f*arc);
            }
            stream.SetPositions(points);stream.widthMultiplier=tune.fuelStreamWidthM*(.88f+.12f*Mathf.Sin(clock*13));
            remainder+=Mathf.Min(seconds,.1f)*tune.fuelDropletsPerSecond;
            while(remainder>=1){
                remainder-=1;float a=clock*13+remainder;
                var splash=new ParticleSystem.EmitParams{position=filler+Vector3.up*.014f,velocity=new Vector3(Mathf.Sin(a)*.18f,.21f,Mathf.Cos(a)*.18f),startSize=.010f,startLifetime=.20f,startColor=new Color(1,.74f,.29f,.75f)};
                droplets.Emit(splash,1);
                var drop=new ParticleSystem.EmitParams{position=points[Segments/2]+side*.007f*Mathf.Sin(a),velocity=(filler-tip).normalized*.25f+Vector3.down*.4f,startSize=.009f,startLifetime=.18f,startColor=new Color(1,.78f,.37f,.8f)};
                droplets.Emit(drop,1);
            }
        }
        void OnDestroy(){if(liquid)Destroy(liquid);if(spray)Destroy(spray);}
    }
}
