using UnityEngine;
using UnityEngine.AI;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using TMPro;
using LighthouseKeepers.Core;
using LighthouseKeepers.Lobby;
using LighthouseKeepers.Gameplay.Interaction;
namespace LighthouseKeepers.WatchDemo
{
    // Two physical berths; readiness is host-owned. Never changes the tracked camera.
    public sealed class KeeperBunks : MonoBehaviour
    {
        WatchDemoController watch;Transform head;
        readonly Transform[] grips=new Transform[2];readonly TextMeshPro[] labels=new TextMeshPro[2];
        readonly int[] occupants=new int[2];
        Material blanket,linen,leather,enamel;int localRequest=-1;float nextText;
        public Vector3 SleepCentre=>transform.position+Vector3.up*1.3f;
        public bool SoloWaiting=>localRequest>=0&&watch.State.HumanKeeperCount==1&&!watch.Sleeping;
        public Vector3 CompanionStanding=>transform.TransformPoint(new Vector3(-1.03f,0,localRequest==0?.72f:-.55f));
        public int LocalRequest=>localRequest;
        public Transform Grip(int berth)=>berth>=0&&berth<2?grips[berth]:null;
        public int Occupant(int berth)=>berth>=0&&berth<2?occupants[berth]:0;
        int Me=>Mathf.Max(1,(watch.State.Coop as ICoopKeeperLocations)?.LocalActor??0);
        public static KeeperBunks Create(WatchDemoController owner,Transform oldBed,Transform eyes)
        {
            foreach(var name in new[]{"Third-floor bed frame","Mattress and blanket","Pillow"}) {
                var old=GameObject.Find(name);if(old){foreach(var r in old.GetComponents<Renderer>())r.enabled=false;foreach(var c in old.GetComponents<Collider>())c.enabled=false;old.name="Retired "+name;}
            }
            var root=new GameObject("Two keeper bunk alcove");root.transform.SetParent(owner.transform,false);root.transform.position=new Vector3(2.65f,6.64f,0);
            var result=root.AddComponent<KeeperBunks>();result.watch=owner;result.head=eyes;result.Build();return result;
        }
        Material Cloth(string name,Color color)
        {
            var m=new Material(Shader.Find("Universal Render Pipeline/Lit")){name=name};m.SetColor("_BaseColor",color);
            m.SetTexture("_BaseMap",Resources.Load<Texture2D>("FinalTouches/BerthFabric"));m.SetFloat("_Smoothness",.12f);return m;
        }
        void Build()
        {
            blanket=Cloth("Berth wool",new Color(.19f,.28f,.28f));linen=Cloth("Berth linen",new Color(.65f,.61f,.51f));
            var model=Instantiate(Resources.Load<GameObject>("FinalTouches/KeeperBunks"),transform);
            // Blender FBX converts the lateral axis. Keep the ladder and wardrobe facing the room.
            model.transform.localScale=new Vector3(-1,1,1);
            foreach(var r in model.GetComponentsInChildren<MeshRenderer>()) {
                var materials=r.sharedMaterials;
                for(int i=0;i<materials.Length;i++) {
                    string n=materials[i].name;
                    materials[i]=n.StartsWith("Blanket")?blanket:n.StartsWith("Linen")?linen:Resources.Load<Material>(n.StartsWith("Wood")?"VisualMaterials/Wood":n.StartsWith("Brass")?"FinalTouches/PumpBrassMat":"VisualMaterials/Iron");
                }
                r.sharedMaterials=materials;r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
                if(r.name=="LowerMattress")r.name="Mattress and blanket";
                var collision=r.gameObject.AddComponent<MeshCollider>();collision.sharedMesh=r.GetComponent<MeshFilter>().sharedMesh;
            }
            // Keep pathfinding out of solid furniture; the standing strip remains clear.
            var obstacle=gameObject.AddComponent<NavMeshObstacle>();obstacle.shape=NavMeshObstacleShape.Box;
            obstacle.center=new Vector3(0,1.32f,-.24f);obstacle.size=new Vector3(1.20f,2.64f,2.76f);obstacle.carving=true;
            for(int i=0;i<2;i++) {
                int slot=i;var root=new GameObject(i==0?"Lower bunk rest rail":"Upper bunk ladder rest rail");grips[i]=root.transform;root.transform.SetParent(transform,false);
                root.transform.localPosition=new Vector3(-.61f,i==0?.72f:1.50f,i==0?-.40f:.65f);
                var collider=root.AddComponent<BoxCollider>();collider.size=new Vector3(.12f,.18f,.28f);collider.isTrigger=false;
                var interact=root.AddComponent<XRSimpleInteractable>();interact.colliders.Add(collider);
                interact.selectEntered.AddListener(e=>{watch.TrySleepAt(slot);e.interactorObject.transform.GetComponentInParent<HandRig>()?.Pulse(.22f,.08f);});
                labels[i]=new GameObject("Berth brass instruction").AddComponent<TextMeshPro>();labels[i].transform.SetParent(root.transform,false);
                labels[i].transform.localPosition=new Vector3(-.012f,0,0);labels[i].transform.localRotation=Quaternion.Euler(0,90,0);
                labels[i].rectTransform.sizeDelta=new Vector2(.36f,.14f);labels[i].fontSize=.34f;labels[i].alignment=TextAlignmentOptions.Center;labels[i].color=new Color(.91f,.79f,.48f);
                var plate=GameObject.CreatePrimitive(PrimitiveType.Cube);plate.name="Fitted bunk nameplate";plate.transform.SetParent(root.transform,false);plate.transform.localScale=new Vector3(.016f,.16f,.39f);
                plate.GetComponent<Renderer>().sharedMaterial=Resources.Load<Material>("VisualMaterials/Iron");Destroy(plate.GetComponent<Collider>());
            }
            DressAlcove();
        }
        void DressAlcove()
        {
            var asset=Resources.Load<GameObject>("FinalTouches/WatchBelongings");if(!asset)return;
            var model=Instantiate(asset,transform);model.name="Two keepers' belongings";
            model.transform.localScale=new Vector3(-1,1,1);
            leather=new Material(Shader.Find("Universal Render Pipeline/Lit")){name="Worn boot leather"};leather.SetColor("_BaseColor",new Color(.26f,.16f,.085f));leather.SetFloat("_Smoothness",.27f);
            enamel=new Material(Shader.Find("Universal Render Pipeline/Lit")){name="Old cream enamel"};enamel.SetColor("_BaseColor",new Color(.70f,.72f,.60f));enamel.SetFloat("_Smoothness",.52f);
            foreach(var r in model.GetComponentsInChildren<MeshRenderer>()){
                var materials=r.sharedMaterials;
                for(int i=0;i<materials.Length;i++){
                    string n=materials[i].name;
                    materials[i]=n.StartsWith("Wool")?blanket:n.StartsWith("Leather")?leather:n.StartsWith("Enamel")?enamel:Resources.Load<Material>(n.StartsWith("Wood")?"VisualMaterials/Wood":n.StartsWith("Brass")?"FinalTouches/PumpBrassMat":"VisualMaterials/Iron");
                }
                r.sharedMaterials=materials;r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
                r.gameObject.AddComponent<MeshCollider>().sharedMesh=r.GetComponent<MeshFilter>().sharedMesh;
            }
        }
        public bool CanReach(int slot,Vector3 eyes,Vector3 left,Vector3 right)
        {
            var point=Grip(slot);return point&&Vector3.Distance(eyes,SleepCentre)<2.1f&&
                Mathf.Min(Vector3.Distance(left,point.position),Vector3.Distance(right,point.position))<.50f;
        }
        public void SetOccupants(int a,int b){occupants[0]=a;occupants[1]=b;nextText=0;}
        public void RequestSolo(int slot){localRequest=slot;watch.SetBunkOccupants(slot==0?Me:0,slot==1?Me:0);watch.SetBedMask(1<<slot);}
        public void ResetRequest(){localRequest=-1;SetOccupants(0,0);}
        void Update()
        {
            if(!watch||watch.State==null)return;
            if(SoloWaiting) {
                if(!watch.CanSleep||Vector3.Distance(head.position,SleepCentre)>2.1f){watch.CancelBunkRest();return;}
                var helper=watch.GetComponent<CrewCompanion>();
                bool partnerReady=!watch.State.ScriptedPartner||helper&&helper.Active&&Vector3.Distance(helper.Position,CompanionStanding)<.75f;
                if(partnerReady){int other=WatchState.CompanionActor;watch.SetBunkOccupants(localRequest==0?Me:other,localRequest==1?Me:other);watch.SetBedMask(3);watch.BeginSharedSleep();}
            }
            if(Time.unscaledTime<nextText)return;nextText=Time.unscaledTime+.25f;
            int ready=(occupants[0]>0?1:0)+(occupants[1]>0?1:0);
            for(int i=0;i<2;i++) {
                string hint=!watch.CanSleep&&!watch.Sleeping?"Finish the watch first":occupants[i]==Me?"RESTING • "+ready+" OF 2\nGrip again to get up":occupants[i]>0?"PARTNER RESTING":"GRIP RAIL TO REST";
                labels[i].text=(i==0?"LOWER BUNK":"UPPER BUNK")+"\n"+hint;
            }
        }
        void OnDestroy(){if(blanket)Destroy(blanket);if(linen)Destroy(linen);if(leather)Destroy(leather);if(enamel)Destroy(enamel);}
    }
}
