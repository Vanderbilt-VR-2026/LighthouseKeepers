using UnityEngine;using LighthouseKeepers.Core;using LighthouseKeepers.Gameplay.Interaction;
namespace LighthouseKeepers.WatchDemo
{
 public sealed class WartimeSky:MonoBehaviour
 {
  WartimeDirector owner;Transform[] sweeps=new Transform[3],flak=new Transform[3];LineRenderer bolt;Material beamMat,flashMat;Mesh cone;AudioSource siren,crack;ParticleSystem sparks;bool sirenStarted;double lastClock;
  public static WartimeSky Create(WartimeDirector d){var o=new GameObject("Wartime city and tower strike");o.transform.SetParent(d.transform,false);var f=o.AddComponent<WartimeSky>();f.owner=d;f.Build();return f;}
  public static Mesh Cone(float length,float radius)
  {
   const int n=16;var v=new Vector3[n*2];var colors=new Color[v.Length];var indices=new int[n*6];
   for(int i=0;i<n;i++){float a=i*Mathf.PI*2/n;v[i*2]=new Vector3(Mathf.Cos(a),Mathf.Sin(a),0)*.12f;v[i*2+1]=new Vector3(Mathf.Cos(a)*radius,Mathf.Sin(a)*radius,length);colors[i*2]=Color.white;colors[i*2+1]=new Color(1,1,1,0);int j=(i+1)%n;int k=i*6;indices[k]=i*2;indices[k+1]=j*2;indices[k+2]=i*2+1;indices[k+3]=i*2+1;indices[k+4]=j*2;indices[k+5]=j*2+1;}
   var m=new Mesh{name="Bounded searchlight cone"};m.vertices=v;m.colors=colors;m.triangles=indices;m.RecalculateNormals();m.RecalculateBounds();return m;
  }
  void Build()
  {
   beamMat=new Material(Resources.Load<Shader>("S4BeaconBeam"));beamMat.SetColor("_BaseColor",new Color(.72f,.85f,1,.035f));
   flashMat=new Material(Resources.Load<Shader>("FlareGlow"));flashMat.SetColor("_BaseColor",new Color(1,.75f,.35f,1));cone=Cone(200,15);
   for(int i=0;i<3;i++){
    var b=new GameObject("City cloud searchlight "+i);b.transform.SetParent(transform,false);b.transform.position=WartimeTuning.Current.city+Vector3.right*(i-1)*24;b.AddComponent<MeshFilter>().sharedMesh=cone;b.AddComponent<MeshRenderer>().sharedMaterial=beamMat;sweeps[i]=b.transform;
    var f=GameObject.CreatePrimitive(PrimitiveType.Sphere);f.name="Distant isolated flak "+i;Destroy(f.GetComponent<Collider>());f.transform.SetParent(transform,false);f.transform.position=b.transform.position+new Vector3(-10+i*20,45+i*12,0);f.GetComponent<Renderer>().sharedMaterial=flashMat;flak[i]=f.transform;
   }
   bolt=new GameObject("Single tower lightning strike").AddComponent<LineRenderer>();bolt.transform.SetParent(transform,false);bolt.sharedMaterial=flashMat;bolt.positionCount=7;bolt.widthMultiplier=.18f;bolt.useWorldSpace=true;bolt.SetPositions(new[]{new Vector3(-15,80,15),new(-7,63,10),new(-11,51,9),new(-2,39,2),new(-5,28,4),new(0,19,0),new(0,14,0)});bolt.enabled=false;
   siren=Sound("City air raid siren",WartimeTuning.Current.city,"Wartime/siren",.42f,240);crack=Sound("Tower strike crack",new Vector3(0,14,0),"Wartime/strike",.52f,160);
   var g=new GameObject("Tower conductor sparks");g.transform.SetParent(transform,false);g.transform.position=new Vector3(0,13.8f,0);sparks=g.AddComponent<ParticleSystem>();sparks.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);var m=sparks.main;m.playOnAwake=false;m.loop=false;m.startLifetime=1.2f;m.startSpeed=5;m.startSize=.025f;m.gravityModifier=1;m.maxParticles=96;var e=sparks.emission;e.enabled=false;var shape=sparks.shape;shape.shapeType=ParticleSystemShapeType.Sphere;shape.radius=.3f;var renderer=sparks.GetComponent<ParticleSystemRenderer>();renderer.sharedMaterial=flashMat;renderer.renderMode=ParticleSystemRenderMode.Stretch;renderer.lengthScale=3;
  }
  AudioSource Sound(string name,Vector3 point,string resource,float volume,float range){var s=new GameObject(name).AddComponent<AudioSource>();s.transform.SetParent(transform,false);s.transform.position=point;s.playOnAwake=false;s.spatialBlend=1;s.rolloffMode=AudioRolloffMode.Linear;s.minDistance=35;s.maxDistance=range;s.volume=volume;s.dopplerLevel=0;s.clip=Resources.Load<AudioClip>(resource);KeeperAudioMix.Route(s,"SFX_Critical");return s;}
  public void Strike(){crack.Play();sparks.Emit(64);foreach(var h in Object.FindObjectsByType<HandRig>(FindObjectsSortMode.None))h.Pulse(.16f,.08f);owner.GetComponent<ImmersionAtmosphere>()?.ShipPassageLightning();}
  public void Sample(WartimeFrame f)
  {
   if(f.clock<lastClock){sirenStarted=false;siren.Stop();crack.Stop();sparks.Clear();}lastClock=f.clock;
   bool opening=f.Has(1)&&f.day==1&&f.clock<WartimeTuning.Current.openingSeconds;
   if(opening&&!sirenStarted&&f.clock>0&&f.clock<5){sirenStarted=true;siren.Play();}
   if(!opening&&siren.isPlaying)siren.Stop();
   for(int i=0;i<3;i++){sweeps[i].gameObject.SetActive(opening);sweeps[i].rotation=Quaternion.Euler(-62+8*Mathf.Sin((float)f.clock*.19f+i),-40+25*Mathf.Sin((float)f.clock*.13f+i),0);
    float age=(float)f.clock-(5+i*5);bool visible=opening&&age>=0&&age<.7f;flak[i].gameObject.SetActive(visible);if(visible)flak[i].localScale=Vector3.one*(1+3*Mathf.Sin(age/.7f*Mathf.PI));}
   float strikeAge=(float)f.clock-WartimeTuning.Current.strikeSeconds;bolt.enabled=f.Has(1)&&f.day==1&&f.struck&&strikeAge>=0&&strikeAge<.32f;
  }
  void OnDestroy(){Destroy(beamMat);Destroy(flashMat);Destroy(cone);}
 }
}
