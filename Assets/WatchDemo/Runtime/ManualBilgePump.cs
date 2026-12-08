using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using LighthouseKeepers.Core;
using LighthouseKeepers.Lobby;
using LighthouseKeepers.Gameplay.Interaction;
namespace LighthouseKeepers.WatchDemo
{
    public sealed class ManualBilgePump : MonoBehaviour
    {
        WatchDemoController watch;FinalTouchesTuning tuning;Transform lever,handle,hand;XRSimpleInteractable grab;
        PhysicalGrip physical;TextMesh label;Transform needle;AudioSource sound;AudioClip gulp,click;float nextSend;
        Material[] materials;int serial;bool selected;
        public Transform Handle=>handle;
        public Vector3 StandingPosition=>transform.position-Vector3.up*1.05f+transform.forward*.68f;
        public bool Selected=>selected;
        public static ManualBilgePump Create(WatchDemoController w)
        {
            var go=new GameObject("STN_MANUAL_BILGE_PUMP");go.SetActive(false);go.transform.SetParent(w.transform,false);
            var p=go.AddComponent<ManualBilgePump>();p.watch=w;p.tuning=FinalTouchesTuning.Current;p.Build();go.SetActive(true);return p;
        }
        void Build()
        {
            var legacy=GameObject.Find("STN_BILGE_PUMP_MANUAL");if(legacy)legacy.SetActive(false);
            transform.SetPositionAndRotation(tuning.pumpPosition,Quaternion.Euler(0,tuning.pumpYaw,0));
            var parts=gameObject.AddComponent<M2StationParts>();parts.Initialize();
            var source=Resources.Load<GameObject>("FinalTouches/ManualBilgePump");
            if(!source){Debug.LogError("Manual bilge pump model missing",this);enabled=false;return;}
            var model=Instantiate(source,transform);model.name="Cast iron emergency bilge pump";
            materials=new[]{parts.Metal,parts.Brass,parts.Dark};
            parts.Metal.SetColor("_BaseColor",new Color(.10f,.19f,.17f));parts.Metal.SetFloat("_Metallic",.42f);parts.Metal.SetFloat("_Smoothness",.32f);
            foreach(var r in model.GetComponentsInChildren<MeshRenderer>()){
                var slots=r.sharedMaterials;for(int i=0;i<slots.Length;i++){string n=slots[i]?slots[i].name:"";slots[i]=n.Contains("brass")?parts.Brass:n.Contains("rubber")?parts.Dark:parts.Metal;}r.sharedMaterials=slots;
                r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
                if(r.name=="PumpLever")lever=r.transform;
            }
            if(!lever){Debug.LogError("PumpLever import missing",this);enabled=false;return;}
            // Keep the interaction pivot in Unity metres. FBX mesh nodes may carry
            // a centimetre conversion scale; never parent a metre-sized grip to them.
            var importedLever=lever;
            lever=M2StationParts.Root("Pump lever pivot",transform,new Vector3(0,.065f,.14f));
            importedLever.SetParent(lever,true);
            handle=M2StationParts.Root("Manual pump hand contact",lever,new Vector3(0,.27f,.24f));
            var col=handle.gameObject.AddComponent<BoxCollider>();col.size=new Vector3(.24f,.08f,.08f);
            grab=handle.gameObject.AddComponent<XRSimpleInteractable>();grab.colliders.Add(col);
            physical=handle.gameObject.AddComponent<PhysicalGrip>();physical.Configure(handle,HandPose.PumpHandle);physical.IncludeVisuals(importedLever);
            grab.selectEntered.AddListener(Grab);grab.selectExited.AddListener(Release);
            var back=parts.Part("Bilge instructions plate",transform,new Vector3(0,.61f,-.045f),new Vector3(.46f,.20f,.018f),parts.Dark);
            label=parts.Text("Manual pump instructions","EMERGENCY HAND PUMP\nGRIP — down, then back up\nNo power needed; drain to GREEN",transform,new Vector3(0,.61f,-.032f),.0036f);
            parts.Part("Sump gauge brass housing",transform,new Vector3(.31f,.10f,.01f),new Vector3(.12f,.33f,.04f),parts.Brass);
            parts.Part("Sump gauge face",transform,new Vector3(.31f,.10f,.036f),new Vector3(.10f,.30f,.009f),parts.Dark);
            needle=parts.Part("Sump water pointer",transform,new Vector3(.31f,-.02f,.046f),new Vector3(.085f,.01f,.006f),parts.Brass).transform;
            parts.Part("Sump danger marker",transform,new Vector3(.31f,.22f,.046f),new Vector3(.085f,.012f,.008f),parts.Red);
            parts.Part("Safe water marker",transform,new Vector3(.31f,Mathf.Lerp(-.02f,.22f,tuning.pumpSafeFraction),.046f),new Vector3(.085f,.009f,.006f),parts.Green);
            parts.Text("Sump gauge heading","SUMP",transform,new Vector3(.31f,.30f,.04f),.003f);
            parts.Text("Sump danger label","DANGER",transform,new Vector3(.31f,.25f,.04f),.0027f);
            // Intake descends through a collared floor penetration; outlet goes through the wall.
            Tube(parts,"Suction elbow",new Vector3(-.23f,-.075f,-.01f),new Vector3(-.30f,-.18f,-.01f),.055f);
            Tube(parts,"Sump suction riser",new Vector3(-.30f,-.18f,-.01f),new Vector3(-.30f,-tuning.pumpPosition.y+.08f,-.01f),.055f);
            for(float y=-.45f;y> -tuning.pumpPosition.y+.1f;y-=.7f)parts.Part("Pipe wall strap",transform,new Vector3(-.30f,y,-.022f),new Vector3(.095f,.025f,.10f),parts.Brass);
            parts.Part("Floor penetration collar",transform,new Vector3(-.30f,3.3f-tuning.pumpPosition.y,-.01f),new Vector3(.12f,.018f,.12f),parts.Metal,PrimitiveType.Cylinder);
            Tube(parts,"Overboard discharge elbow",new Vector3(.23f,-.075f,-.01f),new Vector3(.24f,-.075f,-.25f),.055f);
            var collar=parts.Part("Overboard wall collar",transform,new Vector3(.24f,-.075f,-.12f),new Vector3(.105f,.02f,.105f),parts.Brass,PrimitiveType.Cylinder);collar.transform.localRotation=Quaternion.Euler(90,0,0);
            sound=new GameObject("Bilge diaphragm and water sound").AddComponent<AudioSource>();sound.transform.SetParent(transform,false);sound.spatialBlend=1;sound.minDistance=.4f;sound.maxDistance=5;sound.playOnAwake=false;KeeperAudioMix.Route(sound,"SFX_World");
            gulp=Resources.Load<AudioClip>("FinalTouches/pump-water");click=Resources.Load<AudioClip>("S4Audio/bolt-clunk");
        }
        void Start(){if(physical&&lever)physical.IncludeVisuals(lever);}
        void Tube(M2StationParts p,string name,Vector3 a,Vector3 b,float diameter){var t=p.Part(name,transform,(a+b)*.5f,new Vector3(diameter,(b-a).magnitude*.5f,diameter),p.Dark,PrimitiveType.Cylinder).transform;t.localRotation=Quaternion.FromToRotation(Vector3.up,b-a);}
        void Grab(SelectEnterEventArgs e){hand=e.interactorObject.transform;selected=true;nextSend=0;Send(true);}
        void Release(SelectExitEventArgs e){selected=false;Send(false);hand=null;}
        void Send(bool held){if(watch.State.Coop!=null)watch.State.Coop.Send(CoopAction.ManualPump,hand&&hand.GetComponentInParent<HandRig>()?.Node==UnityEngine.XR.XRNode.LeftHand?0:1,held);else watch.ManualPumpCommand(1,hand?hand.position:handle.position,held);}
        public float PhaseAt(Vector3 point)
        {
            var p=transform.InverseTransformPoint(point)-new Vector3(0,.065f,.14f);
            float angle=Mathf.Atan2(p.y,p.z)*Mathf.Rad2Deg;
            return Mathf.Clamp01((83.366f-angle)/70f);
        }
        public bool CompanionSample(float phase){if(selected)return false;return watch.ManualPumpSample(WatchState.CompanionActor,phase,true)>=0;}
        void Update()
        {
            if(!lever||watch.State==null)return;var s=watch.State;
            if(!s.ReadOnly)s.ManualPump.Expire(Time.unscaledTimeAsDouble);
            if(selected&&Time.unscaledTime>=nextSend){nextSend=Time.unscaledTime+.08f;Send(true);}
            lever.localRotation=Quaternion.Euler(Mathf.Lerp(-35,35,s.ManualPump.Phase),0,0);
            if(physical.HoldingHand)physical.HoldingHand.SetConstrainedGrip(handle);
            float limit=s.Tuning?s.Tuning.failWaterHeightM:.55f;
            needle.localPosition=new Vector3(.31f,Mathf.Lerp(-.02f,.22f,Mathf.Clamp01(watch.WaterHeight/limit)),.046f);
            label.text=s.ManualPump.Holder!=0&&s.ManualPump.Holder!=(s.Coop as ICoopKeeperLocations)?.LocalActor&& !selected?"PARTNER PUMPING\nWater drains each full stroke\nRestore power together":"EMERGENCY HAND PUMP\nGRIP — down, then back up\nNo power needed; drain to GREEN";
            if(serial!=s.ManualPump.Cycles){serial=s.ManualPump.Cycles;if(gulp)sound.PlayOneShot(gulp,.30f);if(click)sound.PlayOneShot(click,.18f);if(physical.HoldingHand)physical.HoldingHand.Pulse(.3f,.07f);}
        }
        void OnDisable(){if(selected&&watch)Send(false);selected=false;}
    }
}
