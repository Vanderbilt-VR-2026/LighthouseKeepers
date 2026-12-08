using System.Linq;
using UnityEngine;
using LighthouseKeepers.Core;
using LighthouseKeepers.Presentation.Environment;
namespace LighthouseKeepers.WatchDemo
{
 // A separate outer-channel vessel; this never mutates the playable convoy outcome.
 public sealed class WartimeSpectacle:MonoBehaviour
 {
  WartimeDirector owner;SteamerView tanker;LineRenderer[] wake=new LineRenderer[2];ParticleSystem burst,fire,smoke;Transform oil,sea;Material fireMat,smokeMat,oilMat;Mesh oilMesh;AudioSource boom;double lastAt=-1;bool exploded,sounded;int day;float shownAge;
  public static WartimeSpectacle Create(WartimeDirector d){var go=new GameObject("Outer-channel tanker and torpedo wake");go.transform.SetParent(d.transform,false);var v=go.AddComponent<WartimeSpectacle>();v.owner=d;v.Build();return v;}
  void Build(){
   tanker=Instantiate(Resources.Load<SteamerView>("Sprint5Ships/CoastalSteamer"),transform);tanker.Initialize("MERIDIAN");tanker.transform.localScale=Vector3.one*.85f;
   var ocean=GameObject.Find(StormSeascape.OceanName);if(ocean)sea=ocean.transform;
   fireMat=new Material(Resources.Load<Shader>("FlareGlow"));fireMat.SetFloat("_Radial",1);fireMat.SetColor("_BaseColor",Color.white);
   smokeMat=new Material(Resources.Load<Shader>("WartimeBillboard"));smokeMat.SetColor("_BaseColor",new Color(.08f,.095f,.11f,.65f));
   oilMat=new Material(smokeMat);oilMat.SetColor("_BaseColor",new Color(.025f,.032f,.035f,.85f));
   for(int i=0;i<2;i++){wake[i]=new GameObject("Torpedo foam wake "+i).AddComponent<LineRenderer>();wake[i].transform.SetParent(transform,false);wake[i].sharedMaterial=fireMat;wake[i].startColor=new Color(.65f,.78f,.82f,.75f);wake[i].endColor=new Color(.65f,.78f,.82f,0);wake[i].positionCount=2;wake[i].startWidth=.4f;wake[i].endWidth=1.6f;wake[i].enabled=false;}
   burst=Particles("Single tanker fireball",100,2.2f,9,3.5f,fireMat,new Color(1,.35f,.065f),false,0);
   fire=Particles("Burning oil flames",100,3,4,3,fireMat,new Color(1,.24f,.025f),true,14);
   smoke=Particles("Tanker smoke column",70,8,3,4,smokeMat,Color.white,true,7);
   oil=new GameObject("Burning oil on the sea").transform;oil.SetParent(transform,false);oil.gameObject.AddComponent<MeshFilter>().sharedMesh=oilMesh=OilMesh();oil.gameObject.AddComponent<MeshRenderer>().sharedMaterial=oilMat;
   boom=new GameObject("Delayed outer-channel explosion").AddComponent<AudioSource>();boom.transform.SetParent(transform,false);boom.playOnAwake=false;boom.spatialBlend=1;boom.dopplerLevel=0;boom.minDistance=50;boom.maxDistance=300;boom.rolloffMode=AudioRolloffMode.Linear;boom.volume=.45f;boom.clip=Resources.Load<AudioClip>("Wartime/mine");KeeperAudioMix.Route(boom,"SFX_Critical");
  }
  Mesh OilMesh(){var m=new Mesh{name="Irregular oil patch"};var v=new Vector3[33];var uv=new Vector2[33];var tri=new int[96];uv[0]=Vector2.one*.5f;for(int i=0;i<32;i++){float a=i*Mathf.PI/16;float r=9+Mathf.Sin(i*1.7f)*1.5f;v[i+1]=new Vector3(Mathf.Cos(a)*r,0,Mathf.Sin(a)*r);uv[i+1]=new Vector2(Mathf.Cos(a),Mathf.Sin(a))*.5f+Vector2.one*.5f;tri[i*3]=0;tri[i*3+1]=(i+1)%32+1;tri[i*3+2]=i+1;}m.vertices=v;m.uv=uv;m.triangles=tri;m.colors=System.Linq.Enumerable.Repeat(Color.white,33).ToArray();m.RecalculateNormals();m.RecalculateBounds();return m;}
  ParticleSystem Particles(string name,int count,float life,float speed,float size,Material mat,Color colour,bool loop,float rate){var ps=new GameObject(name).AddComponent<ParticleSystem>();ps.transform.SetParent(transform,false);ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);var m=ps.main;m.playOnAwake=false;m.loop=loop;m.maxParticles=count;m.startLifetime=life;m.startSpeed=new ParticleSystem.MinMaxCurve(speed*.4f,speed);m.startSize=new ParticleSystem.MinMaxCurve(size*.5f,size);m.startColor=colour;m.simulationSpace=ParticleSystemSimulationSpace.World;var e=ps.emission;e.rateOverTime=rate;var sh=ps.shape;sh.shapeType=ParticleSystemShapeType.Cone;sh.angle=25;sh.radius=loop?4:1;var r=ps.GetComponent<ParticleSystemRenderer>();r.sharedMaterial=mat;var cl=ps.colorOverLifetime;cl.enabled=true;var g=new Gradient();g.SetKeys(new[]{new GradientColorKey(Color.white,0),new GradientColorKey(Color.white,1)},new[]{new GradientAlphaKey(0,0),new GradientAlphaKey(.85f,.12f),new GradientAlphaKey(0,1)});cl.color=g;return ps;}
  void Update(){var f=owner.Frame;var t=WartimeTuning.Current;bool eligible=f.Has(4)&&(f.day==1||f.day%3==0);
   tanker.gameObject.SetActive(eligible);if(!eligible){Shader.SetGlobalVector("_LK_WarFire",Vector4.zero);foreach(var w in wake)w.enabled=false;oil.gameObject.SetActive(false);fire.Stop();smoke.Stop();return;}
   if(day!=f.day||lastAt!=f.attackAt||!f.attackStarted&&exploded){day=f.day;lastAt=f.attackAt;exploded=sounded=false;burst.Clear();fire.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);smoke.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);}
   float age=f.attackStarted?(float)(f.clock-f.attackAt):-1;shownAge=age;
   var p=t.tankerPosition;p.y=sea?sea.position.y:-.45f;
   tanker.Sample((float)f.clock,120,30,25,.8f,p.y);tanker.transform.SetPositionAndRotation(p,Quaternion.Euler(Mathf.Sin((float)f.clock*.3f),190,Mathf.Sin((float)f.clock*.4f)*2));
   bool incoming=age>=0&&age<t.torpedoSeconds;var start=t.torpedoStart;start.y=p.y;var direction=(p-start).normalized;var side=Vector3.Cross(Vector3.up,direction);var tip=Vector3.Lerp(start,p,Mathf.Clamp01(age/t.torpedoSeconds));
   for(int i=0;i<2;i++){wake[i].enabled=incoming;if(incoming){wake[i].SetPosition(0,tip+Vector3.up*.20f);wake[i].SetPosition(1,tip-direction*18+side*(i==0?-3:3)+Vector3.up*.15f);}}
   float fireAge=age-t.torpedoSeconds;bool burning=fireAge>=0&&fireAge<t.burnSeconds;
   if(fireAge>=0){tanker.transform.position+=Vector3.down*Mathf.Min(1.8f,fireAge*.035f);tanker.transform.rotation*=Quaternion.Euler(0,0,Mathf.Min(7,fireAge*.2f));}
   Shader.SetGlobalVector("_LK_WarFire",new Vector4(p.x,p.y+3,p.z,burning?(fireAge<2?2.2f:.65f+.06f*Mathf.Sin(age*3)):0));
   oil.gameObject.SetActive(burning);oil.position=p+Vector3.up*.12f;
   if(burning){fire.transform.SetPositionAndRotation(p+Vector3.up*1.5f,Quaternion.Euler(-90,0,0));smoke.transform.SetPositionAndRotation(p+Vector3.up*4,Quaternion.Euler(-90,0,0));if(!fire.isPlaying)fire.Play();if(!smoke.isPlaying)smoke.Play();}
   else{fire.Stop();smoke.Stop();}
   if(fireAge>=0&&!exploded){exploded=true;if(fireAge<1.5f){burst.transform.SetPositionAndRotation(p+Vector3.up*4,Quaternion.Euler(-90,0,0));burst.Emit(70);}}
   if(fireAge>=.35f&&!sounded){sounded=true;if(fireAge<2){boom.transform.position=p;boom.Play();}}
  }
  void OnDisable(){Shader.SetGlobalVector("_LK_WarFire",Vector4.zero);}
  void OnDestroy(){Destroy(fireMat);Destroy(smokeMat);Destroy(oilMat);Destroy(oilMesh);}
 }
}
