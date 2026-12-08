using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;

namespace LighthouseKeepers.WatchDemo
{
    // Small secured wall stores. One-time placement against the actual wall,
    // combined meshes, shared existing textures, no lights or Update loop.
    public sealed class LighthouseRoomDetails : MonoBehaviour
    {
        Material enamel;
        public static LighthouseRoomDetails Create(WatchDemoController watch)
        {
            var root=new GameObject("Lighthouse room stores");root.transform.SetParent(watch.transform,false);
            var details=root.AddComponent<LighthouseRoomDetails>();details.Build();return details;
        }
        void Build()
        {
            enamel=new Material(Resources.Load<Material>("FinalTouches/PumpEnamelMat")){name="Worn cream stores enamel"};
            enamel.SetColor("_BaseColor",new Color(.72f,.71f,.60f));enamel.SetFloat("_Smoothness",.28f);
            Mount("PlumbingStores",new Vector3(0,1.5f,3.0f),Vector3.forward,.04f);
            Mount("EngineStores",new Vector3(2.1f,4.8f,2.1f),new Vector3(1,0,1).normalized,3.34f);
            Mount("BedroomStores",new Vector3(0,8.1f,-3.0f),Vector3.back,6.64f);
            Mount("HouseStores",new Vector3(3.0f,1.5f,-6.65f),Vector3.right,.04f);
        }
        void Mount(string asset,Vector3 origin,Vector3 outward,float floor)
        {
            var source=Resources.Load<GameObject>("FinalTouches/"+asset);if(!source)return;
            var hits=Physics.RaycastAll(origin,outward,2,~0,QueryTriggerInteraction.Ignore);
            System.Array.Sort(hits,(a,b)=>a.distance.CompareTo(b.distance));
            RaycastHit? wall=null;
            foreach(var hit in hits)if(hit.collider.name.Contains("Wall_")&&!hit.collider.name.Contains("Spandrel")){wall=hit;break;}
            // No floating fallback: leave the kit out if a future scene moves its wall.
            if(!wall.HasValue){Debug.LogWarning("No solid wall for lighthouse stores: "+asset);return;}
            var rack=new GameObject(asset+" secured wall rack");rack.transform.SetParent(transform,false);
            var point=wall.Value.point-outward*.035f;point.y=floor;
            rack.transform.SetPositionAndRotation(point,Quaternion.LookRotation(-outward));
            var model=Instantiate(source,rack.transform);model.transform.localScale=new Vector3(-1,1,1);
            bool first=true;var bounds=new Bounds();
            foreach(var renderer in model.GetComponentsInChildren<MeshRenderer>())
            {
                var materials=renderer.sharedMaterials;
                for(int i=0;i<materials.Length;i++){
                    string n=materials[i].name;
                    materials[i]=n.StartsWith("Enamel")?enamel:Resources.Load<Material>(n.StartsWith("Wood")?"VisualMaterials/Wood":n.StartsWith("Brass")?"FinalTouches/PumpBrassMat":"VisualMaterials/Iron");
                }
                renderer.sharedMaterials=materials;renderer.shadowCastingMode=ShadowCastingMode.Off;renderer.lightProbeUsage=LightProbeUsage.Off;
                var b=renderer.GetComponent<MeshFilter>().sharedMesh.bounds;
                for(int x=-1;x<=1;x+=2)for(int y=-1;y<=1;y+=2)for(int z=-1;z<=1;z+=2){
                    var p=rack.transform.InverseTransformPoint(renderer.transform.TransformPoint(b.center+Vector3.Scale(b.extents,new Vector3(x,y,z))));
                    if(first){bounds=new Bounds(p,Vector3.zero);first=false;}else bounds.Encapsulate(p);
                }
            }
            var collider=rack.AddComponent<BoxCollider>();collider.center=bounds.center;collider.size=bounds.size;
            var obstacle=rack.AddComponent<NavMeshObstacle>();obstacle.shape=NavMeshObstacleShape.Box;obstacle.center=bounds.center;obstacle.size=bounds.size;obstacle.carving=true;
        }
        void OnDestroy(){if(enamel)Destroy(enamel);}
    }
}
