using UnityEngine;
using Unity.XR.CoreUtils;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using LighthouseKeepers.Core;
using LighthouseKeepers.Core.Progression;
using LighthouseKeepers.Lobby;
namespace LighthouseKeepers.WatchDemo
{
    /// <summary>Three swing doors reuse the shell apertures. Physical leaves are also sound occluders.</summary>
    public sealed class KeeperDoors:MonoBehaviour
    {
        public static KeeperDoors Active{get;private set;}
        WatchDemoController watch;Transform head,left,right;CrewCompanion companion;PhysicalKeeperDoor[] doors;
        Material glass;float nextCompanion;
        public PhysicalKeeperDoor Door(int i)=>doors!=null&&i>=0&&i<doors.Length?doors[i]:null;
        public bool Locked=>watch.State.Scare.Paused||watch.State.Recovery.LessonActive;
        public static KeeperDoors Create(WatchDemoController w,Transform head){var d=w.gameObject.AddComponent<KeeperDoors>();d.watch=w;d.head=head;d.Build();Active=d;return d;}
        void Build()
        {
            glass=new Material(Resources.Load<Shader>("FinalTouches/ClearGlazing")){name="Clear gallery safety glass"};
            var all=Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include,FindObjectsSortMode.None);
            Material green=null,steel=null;
            foreach(var r in all){
                if(r.name=="SM_Door_Green")green=r.sharedMaterial;
                if(r.name=="SM_Door_Steel")steel=r.sharedMaterial;
                if(r.name.StartsWith("SM_Glass_Lantern_")) {r.sharedMaterial=glass;r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;}
                if(r.name=="SM_Door_Green"||r.name=="SM_Door_Steel"||r.name=="SM_Handle_Green"||r.name=="SM_Handle_Steel")r.enabled=false;
            }
            foreach(var c in Object.FindObjectsByType<Collider>(FindObjectsInactive.Include,FindObjectsSortMode.None))
                if(c.name.StartsWith("UCX_SM_Door_")||c.name.StartsWith("UCX_SM_Handle_"))c.enabled=false;
            doors=new[]{
                PhysicalKeeperDoor.Create(this,0,"House sea door",new Vector3(-.57f,.02f,-9.85f),0,1.14f,0,green,false),
                PhysicalKeeperDoor.Create(this,1,"Tower connecting door",new Vector3(-.57f,.02f,-3.85f),0,1.14f,-90,steel,false),
                PhysicalKeeperDoor.Create(this,2,"Glass gallery door",new Vector3(2.65686f,9.92f,.5805f),90,1.16f,0,steel,true)};
            var rig=head.GetComponentInParent<XROrigin>();if(rig)foreach(var t in rig.GetComponentsInChildren<Transform>(true)){if(t.name=="Left Controller")left=t;if(t.name=="Right Controller")right=t;}
        }
        public Material Glass=>glass;
        public bool Replica=>watch.State.ReadOnly;
        public void Send(int door,IXRSelectInteractor hand,bool held)
        {
            int side=hand!=null&&left&&hand.transform.IsChildOf(left)?0:1;
            if(watch.State.Coop!=null){watch.State.Coop.Send(CoopAction.SwingDoor,door*2+side,held);return;}
            if(hand!=null)Grip(1,door,hand.transform.position,held);
        }
        public bool Grip(int actor,int index,Vector3 point,bool held)=>!Replica&&!Locked&&Door(index)&&Door(index).Grip(actor,point,held);
        public void Release(int actor){foreach(var d in doors)d.State.Release(actor);}
        public void Touch(int actor,Vector3 body,Vector3 a,Vector3 b)
        {
            if(Replica||Locked)return;
            foreach(var d in doors){d.Push(body-Vector3.up*.5f,.31f);d.Push(a,.10f);d.Push(b,.10f);}
        }
        void Update()
        {
            if(!Replica&&!Locked){
                if(watch.State.Coop==null)Touch(1,head.position,left?left.position:head.position,right?right.position:head.position);
                if(Time.time>=nextCompanion){nextCompanion=Time.time+1;if(!companion)companion=GetComponent<CrewCompanion>();}
                if(companion&&companion.Active)foreach(var d in doors)d.Push(companion.Position+Vector3.up*1.1f,.43f);
            }
        }
        // Sound leaks through the aperture smoothly; closed windows remain acoustically solid.
        public float ExteriorLeak(Vector3 listener)
        {
            float leak=0;if(doors==null)return 0;
            for(int index=0;index<3;index+=2) {var d=doors[index];float proximity=Mathf.Clamp01(1-Vector3.Distance(listener,d.ClosedCentre+Vector3.up*.5f)/FinalTouchesTuning.Current.openDoorSoundRangeM);
                leak=Mathf.Max(leak,Mathf.Sin(Mathf.Min(90,Mathf.Abs(d.Angle))*Mathf.Deg2Rad)*proximity);}
            return leak;
        }
        public static float Exposure(Vector3 listener){var w=RainSoundscape.Weights(listener);return Mathf.Clamp01(w.x+(1-w.x)*(Active?Active.ExteriorLeak(listener):0));}
        void OnDestroy(){if(Active==this)Active=null;if(glass)Destroy(glass);}
    }
    public sealed class PhysicalKeeperDoor:MonoBehaviour
    {
        KeeperDoors group;int index;float width,visual;Transform leaf,handle;IXRSelectInteractor hand;float sendAt,lastSound=-10,previous;
        BoxCollider blocker;AudioSource creak;AudioClip latch;bool wasLocked;
        public HingedDoorState State{get;private set;}public float Angle=>visual;public Transform Handle=>handle;
        public Vector3 ClosedCentre=>transform.TransformPoint(new Vector3(width*.5f,1.02f,0));
        public Collider LeafCollider=>blocker;
        public static PhysicalKeeperDoor Create(KeeperDoors g,int index,string name,Vector3 hinge,float yaw,float width,float angle,Material material,bool glazed)
        {var o=new GameObject(name);o.transform.SetParent(g.transform,false);o.transform.SetPositionAndRotation(hinge,Quaternion.Euler(0,yaw,0));var d=o.AddComponent<PhysicalKeeperDoor>();d.group=g;d.index=index;d.width=width;d.State=new HingedDoorState(angle,FinalTouchesTuning.Current.maximumDoorAngle,FinalTouchesTuning.Current.doorHandDegreesPerSecond,FinalTouchesTuning.Current.doorPushDegreesPerSecond);d.visual=angle;d.Build(material,glazed);return d;}
        void Build(Material material,bool glazed)
        {
            var parts=gameObject.AddComponent<M2StationParts>();parts.Initialize();var brass=Resources.Load<Material>("FinalTouches/PumpBrassMat");if(!material)material=parts.Dark;
            leaf=M2StationParts.Root("Hinged door leaf",transform,Vector3.zero);leaf.localRotation=Quaternion.Euler(0,visual,0);
            var rb=leaf.gameObject.AddComponent<Rigidbody>();rb.isKinematic=true;rb.useGravity=false;// Leaf pose is smoothed per render frame; physics must not apply a second interpolation.
            if(glazed){
                parts.Part("Clear glazed door pane",leaf,new Vector3(width*.5f,1.06f,0),new Vector3(width-.14f,1.87f,.012f),group.Glass);
                foreach(float x in new[]{.035f,width-.035f})parts.Part("Glazed door vertical stile",leaf,new Vector3(x,1.025f,0),new Vector3(.07f,2.05f,.065f),material);
                foreach(float y in new[]{.045f,2.005f})parts.Part("Glazed door cross rail",leaf,new Vector3(width*.5f,y,0),new Vector3(width,.09f,.065f),material);
                parts.Part("Glass door lower kick rail",leaf,new Vector3(width*.5f,.19f,0),new Vector3(width,.20f,.065f),material);
            }else{
                parts.Part("Weathered solid door",leaf,new Vector3(width*.5f,1.025f,0),new Vector3(width,2.05f,.055f),material);
                foreach(float y in new[]{.45f,1.50f})parts.Part("Inset door panel",leaf,new Vector3(width*.5f,y,-.032f),new Vector3(width-.19f,.58f,.014f),material);
            }
            leaf.gameObject.AddComponent<DoorSoundOccluder>();blocker=leaf.gameObject.AddComponent<BoxCollider>();blocker.center=new Vector3(width*.5f,1.025f,0);blocker.size=new Vector3(width,2.05f,.065f);
            for(int i=0;i<3;i++)parts.Part("Brass door hinge",transform,new Vector3(0,.28f+i*.74f,0),new Vector3(.05f,.06f,.05f),brass,PrimitiveType.Cylinder);
            handle=M2StationParts.Root("Grip and swing handle",leaf,new Vector3(width-.15f,1.05f,0));
            foreach(float z in new[]{-.095f,.095f}) {
                parts.Part("Brass pull handle",handle,new Vector3(0,0,z),new Vector3(.030f,.22f,.030f),brass,PrimitiveType.Cylinder);
                foreach(float y in new[]{-.17f,.17f})parts.Part("Handle mounting foot",handle,new Vector3(0,y,z*.5f),new Vector3(.05f,.05f,.09f),brass);
            }
            var hc=handle.gameObject.AddComponent<BoxCollider>();hc.size=new Vector3(.11f,.43f,.25f);
            var grip=handle.gameObject.AddComponent<XRSimpleInteractable>();grip.colliders.Add(hc);
            grip.selectEntered.AddListener(e=>{if(group.Locked||Vector3.Distance(e.interactorObject.transform.position,handle.position)>.5f){e.manager.SelectExit(e.interactorObject,e.interactableObject);return;}hand=e.interactorObject;group.Send(index,hand,true);});
            grip.selectExited.AddListener(e=>{group.Send(index,e.interactorObject,false);hand=null;});
            handle.gameObject.AddComponent<LighthouseKeepers.Gameplay.Interaction.PhysicalGrip>().Configure(handle,LighthouseKeepers.Gameplay.Interaction.HandPose.WrapGrip);
            creak=gameObject.AddComponent<AudioSource>();creak.playOnAwake=false;creak.spatialBlend=1;creak.minDistance=.7f;creak.maxDistance=9;creak.volume=.22f;creak.dopplerLevel=0;
            creak.clip=Resources.Load<AudioClip>("AudioPass/impact_metal");latch=Resources.Load<AudioClip>("S4Audio/bolt-clunk");KeeperAudioMix.Route(creak,"SFX_World");
        }
        public bool Grip(int actor,Vector3 point,bool held)
        {
            if(held&&State.Holder==0&&Vector3.Distance(point,handle.position)>.48f)return false;
            return State.Grip(actor,transform.InverseTransformPoint(point),held,Time.unscaledTimeAsDouble,width);
        }
        public bool Push(Vector3 point,float radius)
        {
            var local=leaf.InverseTransformPoint(point);
            if(local.x<.1f||local.x>width+.08f||local.y<.25f||local.y>1.95f||Mathf.Abs(local.z)>radius)return false;
            return State.Push(local.z,Time.deltaTime,Time.unscaledTimeAsDouble);
        }
        void Update()
        {
            bool locked=group.Locked;
            // Campaign scare gates retain their own authority; normal doors get out of their way.
            if(wasLocked!=locked){leaf.gameObject.SetActive(!locked);wasLocked=locked;if(locked&&hand!=null){group.Send(index,hand,false);hand=null;}}
            if(locked)return;State.Expire(Time.unscaledTimeAsDouble);
            if(hand!=null&&Time.unscaledTime>=sendAt){sendAt=Time.unscaledTime+.05f;group.Send(index,hand,true);}
            visual=Mathf.MoveTowardsAngle(visual,State.Angle,FinalTouchesTuning.Current.doorHandDegreesPerSecond*Time.deltaTime);leaf.localRotation=Quaternion.Euler(0,visual,0);
            if(Mathf.Abs(visual)<2&&Mathf.Abs(previous)>=2&&Time.time-lastSound>.4f){if(latch)creak.PlayOneShot(latch,.5f);lastSound=Time.time;}
            else if(Mathf.Abs(Mathf.DeltaAngle(previous,visual))>.3f&&Time.time-lastSound>1.2f){if(creak.clip)creak.PlayOneShot(creak.clip,.25f);lastSound=Time.time;}
            previous=visual;
        }
    }
    public sealed partial class WatchDemoController:ICoopDoorView
    {
        public KeeperDoors Doors{get;private set;}
        public bool DoorCommand(int actor,int door,Vector3 hand,bool held)=>Doors&&Doors.Grip(actor,door,hand,held);
        public void DoorContact(int actor,Vector3 body,Vector3 left,Vector3 right){if(Doors)Doors.Touch(actor,body,left,right);}
        public void DoorActorLeft(int actor){if(Doors)Doors.Release(actor);}
    }
}
