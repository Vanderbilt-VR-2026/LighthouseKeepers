using UnityEngine;
using UnityEngine.XR;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using LighthouseKeepers.Core;
using LighthouseKeepers.Lobby;
using LighthouseKeepers.Gameplay.Interaction;
namespace LighthouseKeepers.WatchDemo
{
 public sealed class WartimeDefense:MonoBehaviour
 {
  WartimeDirector owner;WatchDemoController watch;M2StationParts parts;Transform gun,search,barrel;PhysicalGrip[] grips=new PhysicalGrip[3];Transform[] contacts=new Transform[3];
  TextMesh[] mineTags=new TextMesh[6];Transform[] mines=new Transform[6];Renderer[][] mineRenderers=new Renderer[6][];int[] states=new int[6];double[] born=new double[6];
  Material particles,glow,beam,metal,edge,rubber,brass,rust;MaterialPropertyBlock block;Mesh cone;Transform searchCone;TextMesh gunLabel,searchLabel;
  AudioSource shots,boom;AudioClip shotClip,boomClip;ParticleSystem spray,casings;LineRenderer tracer;double seenShot;int serial;float nextSend;bool lastGun,lastSearch;int localActor;
  public Transform Gun=>gun;public Transform Search=>search;public Vector3 LeftGrip=>contacts[0].position;public Vector3 RightGrip=>contacts[1].position;public Vector3 SearchGrip=>contacts[2].position;
  public static WartimeDefense Create(WartimeDirector d,WatchDemoController w){var g=new GameObject("Gallery defense stations");g.transform.SetParent(d.transform,false);var p=g.AddComponent<WartimeDefense>();p.owner=d;p.watch=w;p.Build();return p;}
  Material Mat(string name,Color color,float metallic){var m=new Material(Resources.Load<Material>("FinalTouches/PumpEnamelMat")){name=name};m.SetColor("_BaseColor",color);m.SetFloat("_Metallic",metallic);m.SetFloat("_Smoothness",.34f);m.SetTextureScale("_BaseMap",Vector2.one*3);m.SetTextureScale("_BumpMap",Vector2.one*3);if(name.Contains("rubber"))m.SetTexture("_BaseMap",Resources.Load<Texture2D>("FinalTouches/PumpRubber"));m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",color*.12f);return m;}
  void Build(){
   parts=gameObject.AddComponent<M2StationParts>();parts.Initialize();block=new MaterialPropertyBlock();
   metal=Mat("Worn naval grey green",new Color(.24f,.32f,.28f),.6f);edge=Mat("Machined wet steel",new Color(.40f,.44f,.41f),.8f);rubber=Mat("Moulded grip rubber",new Color(.03f,.035f,.03f),.05f);brass=Mat("Aged brass fasteners",new Color(.55f,.36f,.13f),.7f);rust=Mat("Rust at mine seam",new Color(.30f,.13f,.06f),.2f);
   glow=new Material(Resources.Load<Shader>("FlareGlow"));glow.SetColor("_BaseColor",new Color(1,.72f,.28f,1));glow.SetFloat("_Radial",1);
   particles=new Material(glow);particles.SetColor("_BaseColor",Color.white);
   beam=new Material(Resources.Load<Shader>("S4BeaconBeam"));beam.SetColor("_BaseColor",new Color(.8f,.87f,1,.007f));cone=WartimeSky.Cone(120,15);
   var t=WartimeTuning.Current;var stand=M2StationParts.Root("Bolted gun pedestal",transform,t.gunMount);Model("DeckGunBase",stand);
   gun=M2StationParts.Root("Gun azimuth and elevation",transform,t.gunMount+Vector3.up*t.mountHeight);gun.rotation=Quaternion.Euler(12,-65,0);
   barrel=M2StationParts.Root("Recoil receiver only",gun,Vector3.zero);Model("DeckGunBody",barrel);
   grips[0]=Grip("Left gun grip",gun,new Vector3(-.21f,0,-.42f),0);grips[1]=Grip("Right gun grip",gun,new Vector3(.21f,0,-.42f),1);
   gunLabel=parts.Text("Gun control plaque","DECK GUN\nHold BOTH grips\nTRIGGER fires",gun,new Vector3(0,-.19f,-.40f),.0026f);
   var baseSearch=M2StationParts.Root("Searchlight pedestal",transform,t.searchMount);parts.Part("Searchlight foot",baseSearch,Vector3.up*.035f,new Vector3(.36f,.07f,.36f),metal,PrimitiveType.Cylinder);parts.Part("Searchlight column",baseSearch,Vector3.up*.55f,new Vector3(.08f,.55f,.08f),metal,PrimitiveType.Cylinder);
   search=M2StationParts.Root("Battery searchlight gimbal",transform,t.searchMount+Vector3.up*t.mountHeight);search.rotation=gun.rotation;
   var housing=parts.Part("Weatherproof searchlight body",search,new Vector3(0,0,.10f),new Vector3(.35f,.18f,.35f),metal,PrimitiveType.Cylinder).transform;housing.localRotation=Quaternion.Euler(90,0,0);
   var lens=parts.Part("Convex glass lens",search,new Vector3(0,0,.29f),new Vector3(.30f,.30f,.025f),glow,PrimitiveType.Sphere);
   for(int side=-1;side<=1;side+=2)parts.Part("Searchlight trunnion",search,new Vector3(side*.20f,-.12f,.07f),new Vector3(.04f,.28f,.07f),edge);
   grips[2]=Grip("Searchlight steering handle",search,new Vector3(0,0,-.40f),2);parts.Part("Rubber searchlight handle",search,new Vector3(0,0,-.40f),new Vector3(.044f,.12f,.044f),rubber,PrimitiveType.Cylinder).transform.localRotation=Quaternion.Euler(0,0,90);
   searchLabel=parts.Text("Searchlight label","SEARCHLIGHT\nSIDE GRIP • aim at mines",search,new Vector3(0,-.20f,-.24f),.0025f);
   searchCone=M2StationParts.Root("Searchlight visible beam",search,new Vector3(0,0,.30f));searchCone.gameObject.AddComponent<MeshFilter>().sharedMesh=cone;searchCone.gameObject.AddComponent<MeshRenderer>().sharedMaterial=beam;
   var lightMount=M2StationParts.Root("Deck gun battery task lamp",stand,new Vector3(.26f,1.46f,-.22f));parts.Part("Bent lamp bracket",lightMount,new Vector3(0,-.13f,0),new Vector3(.025f,.26f,.025f),edge);parts.Part("Bronze lamp hood",lightMount,Vector3.up*.025f,new Vector3(.10f,.055f,.10f),brass,PrimitiveType.Cylinder);parts.Part("Battery lamp glass",lightMount,Vector3.zero,new Vector3(.06f,.055f,.06f),glow,PrimitiveType.Sphere);
   for(int i=0;i<6;i++){mines[i]=M2StationParts.Root("Drifting contact mine "+i,transform,Vector3.zero);Model("ContactMine",mines[i]);mineRenderers[i]=mines[i].GetComponentsInChildren<Renderer>();mineTags[i]=parts.Text("Mine location tag "+i,"MINE",mines[i],Vector3.up*2.3f,.055f);mineTags[i].color=new Color(1,.75f,.32f);mines[i].gameObject.SetActive(false);}
   shots=Audio("Deck gun report",gun,4,90,.28f);boom=Audio("Water explosion and cliff echo",transform,20,180,.48f);shotClip=Resources.Load<AudioClip>("Wartime/gun");boomClip=Resources.Load<AudioClip>("Wartime/mine");
   tracer=new GameObject("Pooled tracer streak").AddComponent<LineRenderer>();tracer.transform.SetParent(transform,false);tracer.sharedMaterial=glow;tracer.positionCount=2;tracer.widthMultiplier=.06f;tracer.enabled=false;
   spray=Particles("Mine water geyser",320,3,14,.45f,Color.white);casings=Particles("Pooled cartridge cases",48,1.5f,2,.025f,Color.white);var source=GameObject.CreatePrimitive(PrimitiveType.Cylinder);var renderer=casings.GetComponent<ParticleSystemRenderer>();renderer.renderMode=ParticleSystemRenderMode.Mesh;renderer.mesh=source.GetComponent<MeshFilter>().sharedMesh;renderer.sharedMaterial=brass;Destroy(source);var spin=casings.rotationOverLifetime;spin.enabled=true;spin.z=8;
  }
  void Model(string resource,Transform parent){var p=Resources.Load<GameObject>("Wartime/"+resource);if(!p){Debug.LogError("Missing defense mesh: "+resource);return;}var m=Instantiate(p,parent);m.transform.localScale=Vector3.Scale(m.transform.localScale,new Vector3(-1,1,1));foreach(var r in m.GetComponentsInChildren<MeshRenderer>()){var slots=r.sharedMaterials;for(int i=0;i<slots.Length;i++){string n=slots[i].name;slots[i]=n.Contains("Edge")?edge:n.Contains("Rubber")?rubber:n.Contains("Brass")?brass:n.Contains("Rust")?rust:metal;}r.sharedMaterials=slots;r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;}}
  PhysicalGrip Grip(string name,Transform parent,Vector3 position,int i){var root=M2StationParts.Root(name,parent,position);var sleeve=parts.Part("Reachable grip sleeve",root,Vector3.zero,new Vector3(.045f,.07f,.045f),rubber,PrimitiveType.Cylinder);sleeve.transform.localRotation=Quaternion.Euler(0,0,90);var c=root.gameObject.AddComponent<BoxCollider>();c.size=new Vector3(.17f,.10f,.11f);var x=root.gameObject.AddComponent<XRSimpleInteractable>();x.colliders.Add(c);var p=root.gameObject.AddComponent<PhysicalGrip>();p.Configure(root,HandPose.PumpHandle);contacts[i]=M2StationParts.Root("Measured palm contact",root,Vector3.zero);contacts[i].localRotation=Quaternion.Euler(0,180,0);return p;}
  AudioSource Audio(string name,Transform parent,float near,float far,float volume){var a=new GameObject(name).AddComponent<AudioSource>();a.transform.SetParent(parent,false);a.spatialBlend=1;a.playOnAwake=false;a.minDistance=near;a.maxDistance=far;a.rolloffMode=AudioRolloffMode.Linear;a.dopplerLevel=0;a.volume=volume;KeeperAudioMix.Route(a,"SFX_Critical");return a;}
  ParticleSystem Particles(string name,int max,float life,float speed,float size,Color color){var p=new GameObject(name).AddComponent<ParticleSystem>();p.transform.SetParent(transform,false);p.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);var m=p.main;m.playOnAwake=false;m.loop=false;m.maxParticles=max;m.startLifetime=new ParticleSystem.MinMaxCurve(life*.6f,life);m.startSpeed=new ParticleSystem.MinMaxCurve(speed*.6f,speed);m.startSize=new ParticleSystem.MinMaxCurve(size*.4f,size);m.startColor=color;m.gravityModifier=1;m.simulationSpace=ParticleSystemSimulationSpace.World;var e=p.emission;e.enabled=false;var sh=p.shape;sh.shapeType=ParticleSystemShapeType.Cone;sh.angle=18;sh.radius=.5f;var r=p.GetComponent<ParticleSystemRenderer>();r.sharedMaterial=particles;r.renderMode=ParticleSystemRenderMode.Billboard;var cl=p.colorOverLifetime;cl.enabled=true;var gradient=new Gradient();gradient.SetKeys(new[]{new GradientColorKey(color,0),new GradientColorKey(color,1)},new[]{new GradientAlphaKey(.85f,0),new GradientAlphaKey(0,1)});cl.color=gradient;return p;}
  void Update(){
   var f=owner.Frame;bool enabled=f.Has(2);if(gun.gameObject.activeSelf!=enabled){gun.gameObject.SetActive(enabled);search.gameObject.SetActive(enabled);}if(!enabled){foreach(var m in mines)m.gameObject.SetActive(false);return;}
   localActor=(watch.State.Coop as ICoopKeeperLocations)?.LocalActor??1;bool g=grips[0].HoldingHand&&grips[1].HoldingHand&&grips[0].HoldingHand!=grips[1].HoldingHand;bool s=grips[2].HoldingHand;
   if(Time.unscaledTime>=nextSend){nextSend=Time.unscaledTime+1/12f;Send(0,g);Send(1,s);lastGun=g;lastSearch=s;}
   float blend=1-Mathf.Exp(-Time.deltaTime/.06f);gun.rotation=Quaternion.Slerp(gun.rotation,Quaternion.Euler(f.gunPitch,f.gunYaw,0),blend);search.rotation=Quaternion.Slerp(search.rotation,Quaternion.Euler(f.searchPitch,f.searchYaw,0),blend);
   for(int i=0;i<3;i++)if(grips[i].HoldingHand)grips[i].HoldingHand.SetToolGrip(contacts[i],HandRig.PumpGripPoint);
   gunLabel.transform.localRotation=Quaternion.identity;searchLabel.transform.localRotation=Quaternion.identity;
   gunLabel.text=f.gunActor!=0&&f.gunActor!=localActor?"PARTNER AT GUN":g?"AIM THE RING AT THE MINE\nHold either TRIGGER to fire":"DECK GUN\nHold BOTH SIDE GRIPS\nThen TRIGGER fires";
   searchLabel.text=watch.State.Coop==null?"OWEN • SPOTTING MINES":"SEARCHLIGHT\nSIDE GRIP • sweep the sea";
   searchCone.gameObject.SetActive(f.searchActor!=0||owner.Tutorial);
   Vector3 beamDirection=WartimeState.Aim(f.searchYaw,f.searchPitch),beamOrigin=search.position;
   Shader.SetGlobalVector("_LK_SearchPos",new Vector4(beamOrigin.x,beamOrigin.y,beamOrigin.z,f.searchActor!=0?1:0));Shader.SetGlobalVector("_LK_SearchDir",new Vector4(beamDirection.x,beamDirection.y,beamDirection.z,Mathf.Cos(WartimeTuning.Current.searchHalfAngle*Mathf.Deg2Rad)));
   for(int i=0;i<6;i++){
    var m=f.mines[i];mines[i].gameObject.SetActive(m.status==1);if(m.status==1){mines[i].position=owner.MinePosition(i);mines[i].rotation=Quaternion.Euler(Mathf.Sin((float)f.clock*.7f+i)*7,i*37+Mathf.Sin((float)f.clock*.18f)*10,Mathf.Sin((float)f.clock*.5f+i)*6);float lit=owner.FlareLight>0?2:owner.CanSeeMine(i)?1:.025f;block.SetColor("_EmissionColor",new Color(.17f,.23f,.20f)*lit);foreach(var r in mineRenderers[i])r.SetPropertyBlock(block);mineTags[i].gameObject.SetActive(owner.CanSeeMine(i));if(Camera.main)mineTags[i].transform.rotation=Quaternion.LookRotation(mineTags[i].transform.position-Camera.main.transform.position);}
    if((states[i]!=m.status||born[i]!=m.born)&&m.status>=2&&f.clock-m.ended<1.5){var p=owner.MinePosition(i);spray.transform.SetPositionAndRotation(p,Quaternion.Euler(-90,0,0));spray.Emit(160);boom.transform.position=p;if(boomClip)boom.PlayOneShot(boomClip);}
    states[i]=m.status;born[i]=m.born;
   }
   if(serial!=f.shotSerial){serial=f.shotSerial;if(f.clock-f.lastShot<.35){seenShot=Time.unscaledTimeAsDouble;if(shotClip)shots.PlayOneShot(shotClip);casings.transform.SetPositionAndRotation(gun.TransformPoint(new Vector3(.15f,0,0)),gun.rotation*Quaternion.Euler(0,90,0));casings.Emit(1);foreach(var p in grips)if(p.HoldingHand)p.HoldingHand.Pulse(.5f,.045f);}}
   float age=(float)(Time.unscaledTimeAsDouble-seenShot);barrel.localPosition=Vector3.back*(age<.15f?.045f*Mathf.Sin(age/.15f*Mathf.PI):0);tracer.enabled=age<.12f&&serial>0;if(tracer.enabled){var start=gun.position+f.shotDirection*1.5f;tracer.SetPosition(0,start+f.shotDirection*(age*300));tracer.SetPosition(1,start+f.shotDirection*(age*300+12));}
  }
  void Send(int tool,bool held){bool previous=tool==0?lastGun:lastSearch;if(!held&&!previous)return;var link=watch.State.Coop;if(link!=null){int index=tool==1&&grips[2].HoldingHand&&grips[2].HoldingHand.Node==XRNode.RightHand?1:0;link.Send(tool==0?CoopAction.WarGun:CoopAction.WarSearch,index,held);return;}
   Vector3 left=default,right=default;bool lg=false,rg=false,trigger=false;int from=tool==0?0:2,to=tool==0?2:3;
   for(int i=from;i<to;i++)if(grips[i].HoldingHand){var h=grips[i].HoldingHand;if(h.Node==XRNode.LeftHand){left=h.transform.position;lg=true;}else{right=h.transform.position;rg=true;}InputDevices.GetDeviceAtXRNode(h.Node).TryGetFeatureValue(CommonUsages.triggerButton,out var fire);trigger|=fire;}
   owner.Control(localActor,tool,left,right,lg,rg,trigger,held);
  }
  void OnDisable(){Shader.SetGlobalVector("_LK_SearchPos",Vector4.zero);if(owner){owner.Release(localActor);}}
  void OnDestroy(){foreach(var m in new[]{particles,glow,beam,metal,edge,rubber,brass,rust})if(m)Destroy(m);if(cone)Destroy(cone);}
 }
}
