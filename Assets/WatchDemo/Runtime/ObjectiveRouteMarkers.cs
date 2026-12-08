using UnityEngine;
using UnityEngine.AI;
using TMPro;
using LighthouseKeepers.Core;
namespace LighthouseKeepers.WatchDemo
{
    // Local pooled directions on the same baked floor/stair navigation used by Owen.
    // A failed route hides the trail; never draw a straight arrow through a wall.
    public sealed class ObjectiveRouteMarkers : MonoBehaviour
    {
        const int Capacity=24;
        WatchDemoController watch;Transform head;DirectorPresentation director;FinalTouchesTuning tuning;
        readonly Vector3[] corners=new Vector3[96];readonly Transform[] arrows=new Transform[Capacity];
        readonly RaycastHit[] hits=new RaycastHit[32];NavMeshPath path;NavMeshDataInstance navigation;
        Material material;Mesh mesh;TextMeshPro sign;float next;int visible;
        public int VisibleCount=>visible;
        public bool HasCompleteRoute {get;private set;}
        public static void Create(WatchDemoController w,Transform h){var c=w.gameObject.AddComponent<ObjectiveRouteMarkers>();c.watch=w;c.head=h;}
        void Start()
        {
            tuning=FinalTouchesTuning.Current;director=GetComponent<DirectorPresentation>();path=new NavMeshPath();
            var data=Resources.Load<NavMeshData>("HunterNavigation");if(data)navigation=NavMesh.AddNavMeshData(data);
            var shader=Shader.Find("Universal Render Pipeline/Unlit");material=new Material(shader){name="Warm yellow route arrows"};material.SetColor("_BaseColor",new Color(1f,.69f,.14f));material.SetFloat("_Cull",0);
            mesh=new Mesh{name="Flat direction chevron"};mesh.vertices=new[]{new Vector3(-.16f,0,-.15f),new Vector3(0,0,-.035f),new Vector3(.16f,0,-.15f),new Vector3(.16f,0,-.055f),new Vector3(0,0,.10f),new Vector3(-.16f,0,-.055f)};mesh.triangles=new[]{0,1,5,5,1,4,1,2,4,2,3,4};mesh.RecalculateNormals();mesh.RecalculateBounds();
            for(int i=0;i<Capacity;i++){var go=new GameObject("Yellow floor route "+i);go.transform.SetParent(transform,false);go.AddComponent<MeshFilter>().sharedMesh=mesh;var r=go.AddComponent<MeshRenderer>();r.sharedMaterial=material;r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;r.receiveShadows=false;arrows[i]=go.transform;go.SetActive(false);}
            sign=new GameObject("Next floor route sign").AddComponent<TextMeshPro>();sign.transform.SetParent(transform,false);sign.fontSize=1.15f;sign.color=new Color(1,.77f,.30f);sign.alignment=TextAlignmentOptions.Center;sign.rectTransform.sizeDelta=new Vector2(1.4f,.3f);sign.textWrappingMode=TextWrappingModes.NoWrap;sign.gameObject.SetActive(false);
        }
        public bool FloorPoint(Vector3 point,out Vector3 result)
        {
            result=default;int count=Physics.RaycastNonAlloc(point+Vector3.up*.15f,Vector3.down,hits,3,~0,QueryTriggerInteraction.Ignore);float best=float.NegativeInfinity;
            if(count==hits.Length)return false;
            for(int i=0;i<count;i++){
                var h=hits[i];if(h.normal.y<.5f||h.collider.attachedRigidbody||h.collider.GetComponentInParent<Unity.XR.CoreUtils.XROrigin>())continue;
                if(h.point.y<=best||!NavMesh.SamplePosition(h.point,out var n,.65f,NavMesh.AllAreas)||Mathf.Abs(n.position.y-h.point.y)>.35f)continue;
                best=h.point.y;result=n.position;
            }return best>float.NegativeInfinity;
        }
        bool ReachableDestination(Vector3 start,Vector3 point)
        {
            bool Try(Vector3 p)=>FloorPoint(p,out var floor)&&NavMesh.CalculatePath(start,floor,NavMesh.AllAreas,path)&&path.status==NavMeshPathStatus.PathComplete;
            if(Try(point))return true;
            // A bed or console top can be a disconnected NavMesh island. Approach
            // the station from its accessible floor, never draw a route onto furniture.
            for(int ring=1;ring<=6;ring++)for(int i=0;i<8;i++){float angle=i*Mathf.PI/4;var p=point+new Vector3(Mathf.Cos(angle),0,Mathf.Sin(angle))*(ring*.35f);if(Try(p))return true;}
            return false;
        }
        void Update()
        {
            if(!watch||watch.State==null||!director)return;
            if(watch.ObjectivePresentationBlocked||watch.State.Scare.Paused){Hide();return;}
            if(Time.unscaledTime<next)return;next=Time.unscaledTime+tuning.routeRefreshSeconds;
            DrawTo(director.HintPosition(watch.CurrentInstruction));
        }
        public void DrawTo(Vector3 destination)
        {
            Hide();if(!float.IsFinite(destination.x)||!FloorPoint(head.position,out var start)||!ReachableDestination(start,destination))return;
            HasCompleteRoute=true;int count=path.GetCornersNonAlloc(corners);if(count<2)return;
            float distance=0,nextMark=.7f;
            for(int i=1;i<count&&visible<Capacity;i++){
                var a=corners[i-1];var delta=corners[i]-a;float length=delta.magnitude;if(length<.01f)continue;var direction=delta/length;
                // Every path corner (including door/stair landings), plus a chevron every six feet.
                if(i>1&&distance<tuning.routeVisibleM)Arrow(a,direction);
                while(nextMark<=distance+length&&nextMark<=tuning.routeVisibleM&&visible<Capacity){Arrow(a+direction*(nextMark-distance),direction);nextMark+=tuning.routeSpacingM;}
                distance+=length;if(distance>tuning.routeVisibleM)break;
            }
            if(visible>0){int floor=watch.InstructionFloor(watch.CurrentInstruction);sign.text=floor==0?"HOUSE · FLOOR 1":floor>0?"FLOOR "+floor:"FOLLOW YOUR PARTNER";sign.transform.position=arrows[0].position+Vector3.up*.25f;sign.transform.rotation=Quaternion.LookRotation(sign.transform.position-head.position);sign.gameObject.SetActive(true);}
        }
        void Arrow(Vector3 at,Vector3 direction){if(visible>=Capacity||visible>0&&Vector3.Distance(arrows[visible-1].position,at+Vector3.up*.065f)<.55f)return;var a=arrows[visible++];a.SetPositionAndRotation(at+Vector3.up*.065f,Quaternion.LookRotation(direction,Vector3.up));a.gameObject.SetActive(true);}
        void Hide(){HasCompleteRoute=false;visible=0;foreach(var a in arrows)if(a)a.gameObject.SetActive(false);if(sign)sign.gameObject.SetActive(false);}
        void OnDisable()=>Hide();
        void OnDestroy(){if(navigation.valid)navigation.Remove();if(material)Destroy(material);if(mesh)Destroy(mesh);}
    }
}
