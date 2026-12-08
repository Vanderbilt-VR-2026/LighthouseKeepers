using UnityEngine;
using TMPro;
using LighthouseKeepers.Core;
namespace LighthouseKeepers.WatchDemo
{
    // One quiet landmark at the next stair entrance, never a breadcrumb path.
    public sealed class ObjectiveRouteMarkers : MonoBehaviour
    {
        WatchDemoController watch;
        Transform head, marker;
        DirectorPresentation director;
        TextMeshPro label;
        Material material;
        Mesh ring;
        float next;
        public int VisibleCount => marker && marker.gameObject.activeSelf ? 1 : 0;
        public Vector3 MarkerPosition => marker ? marker.position : Vector3.zero;
        public string MarkerText => label ? label.text : "";
        public static void Create(WatchDemoController w, Transform h)
        {
            var c=w.gameObject.AddComponent<ObjectiveRouteMarkers>(); c.watch=w; c.head=h;
        }
        void Start()
        {
            director=GetComponent<DirectorPresentation>();
            marker=new GameObject("Next staircase objective marker").transform;
            marker.SetParent(transform,false);
            material=new Material(Shader.Find("Universal Render Pipeline/Unlit")){name="Quiet brass stair marker"};
            material.SetColor("_BaseColor",new Color(1,.72f,.23f));
            ring=new Mesh{name="Small objective ring"};
            var vertices=new Vector3[32];var triangles=new int[96];
            for(int i=0;i<16;i++) {
                float angle=i*Mathf.PI/8;var p=new Vector3(Mathf.Cos(angle),Mathf.Sin(angle),0);
                vertices[i*2]=p*.065f;vertices[i*2+1]=p*.052f;
                int j=i*6,a=i*2,b=((i+1)%16)*2;
                triangles[j]=a;triangles[j+1]=b+1;triangles[j+2]=b;
                triangles[j+3]=a;triangles[j+4]=a+1;triangles[j+5]=b+1;
            }
            ring.vertices=vertices;ring.triangles=triangles;ring.RecalculateBounds();ring.RecalculateNormals();
            marker.gameObject.AddComponent<MeshFilter>().sharedMesh=ring;
            var renderer=marker.gameObject.AddComponent<MeshRenderer>();renderer.sharedMaterial=material;
            renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;renderer.receiveShadows=false;
            label=new GameObject("Next staircase floor label").AddComponent<TextMeshPro>();
            label.transform.SetParent(marker,false);label.transform.localPosition=Vector3.down*.12f;
            label.fontSize=.40f;label.color=new Color(1,.78f,.36f);label.alignment=TextAlignmentOptions.Center;
            label.rectTransform.sizeDelta=new Vector2(.6f,.12f);label.textWrappingMode=TextWrappingModes.NoWrap;
            Hide();
        }
        // Measured against the existing stair foot and landing meshes, not the player's route.
        public static bool TryTransition(int room,int destination,out Vector3 point,out int nextFloor)
        {
            point=default;nextFloor=destination;
            if(room==destination||room<0||room>4||destination<0||destination>4)return false;
            if(room==0){point=new Vector3(0,.98f,-4.65f);nextFloor=1;return true;}
            if(room==1&&destination==0){point=new Vector3(0,.98f,-3.65f);nextFloor=0;return true;}
            bool up=destination>room;nextFloor=room+(up?1:-1);
            point=up?(room==3?new Vector3(-.70f,7.55f,1.10f):new Vector3(-1.55f,(room-1)*3.3f+.95f,2.10f)):
                room==4?new Vector3(1.05f,10.85f,-.85f):new Vector3(-1.50f,(room-1)*3.3f+.95f,-2.15f);
            return true;
        }
        int CurrentRoom()
        {
            // Use the same feet-based floor boundary as the objective HUD.
            var body=head.GetComponentInParent<CharacterController>();
            var feet=head.position-Vector3.up*1.5f;
            if(body&&body.enabled&&body.gameObject.activeInHierarchy)feet.y=body.bounds.min.y;
            return ObjectiveHud.NavigationFloor(feet);
        }
        void Update()
        {
            if(!marker||!watch||watch.State==null||!director)return;
            if(watch.ObjectivePresentationBlocked||watch.State.Scare.Paused||watch.State.Failed){Hide();return;}
            if(Time.unscaledTime<next)return;next=Time.unscaledTime+.25f;
            int target=watch.War&&watch.War.GuidanceFloor>=0?watch.War.GuidanceFloor:watch.InstructionFloor(watch.CurrentInstruction);
            ShowTransition(CurrentRoom(),target);
        }
        public void ShowTransition(int room,int destination)
        {
            if(!marker||!TryTransition(room,destination,out var point,out var floor)){Hide();return;}
            marker.position=point;label.text=floor==0?"HOUSE":(destination>room?"UP · ":"DOWN · ")+"FLOOR "+floor;
            marker.gameObject.SetActive(true);
        }
        void LateUpdate()
        {
            if(VisibleCount==0||!head)return;
            var direction=Vector3.ProjectOnPlane(marker.position-head.position,Vector3.up);
            if(direction.sqrMagnitude>.01f)marker.rotation=Quaternion.LookRotation(direction);
        }
        void Hide(){if(marker)marker.gameObject.SetActive(false);}
        void OnDisable()=>Hide();
        void OnDestroy(){if(material)Destroy(material);if(ring)Destroy(ring);if(marker)Destroy(marker.gameObject);}
    }
}
