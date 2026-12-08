using System.Collections.Generic;
using UnityEngine;
using LighthouseKeepers.Core;
namespace LighthouseKeepers.WatchDemo
{
    // One continuous pipe through the east wall to a screened sea intake. No extra water authority.
    public sealed class CoastalIntake : MonoBehaviour
    {
        readonly List<Mesh> owned=new();WatchDemoController watch;Transform gaugeNeedle;
        public Vector3 InteriorConnection{get;private set;}
        public Vector3 SeaConnection{get;private set;}
        public static void Create(WatchDemoController w){var c=new GameObject("Storm-fed seawater intake").AddComponent<CoastalIntake>();c.transform.SetParent(w.transform,false);c.watch=w;c.Build();}
        void Build()
        {
            Vector3 wall=PipeWallLayout.WallSurface(1.3f,out var inward);InteriorConnection=wall+inward*PipeWallLayout.WallInset;InteriorConnection=new Vector3(InteriorConnection.x,.90f,InteriorConnection.z);
            var outer=InteriorConnection-inward*.85f;SeaConnection=new Vector3(7.7f,-1.65f,outer.z);
            var corners=new[]{InteriorConnection,outer,new Vector3(outer.x,.20f,outer.z),new Vector3(7.7f,.20f,outer.z),SeaConnection};
            var smooth=new List<Vector3>{corners[0]};
            for(int i=1;i<corners.Length-1;i++) {
                float r=Mathf.Min(.25f,Mathf.Min(Vector3.Distance(corners[i-1],corners[i]),Vector3.Distance(corners[i],corners[i+1]))*.35f);
                var a=corners[i]+(corners[i-1]-corners[i]).normalized*r;var b=corners[i]+(corners[i+1]-corners[i]).normalized*r;smooth.Add(a);
                for(int j=1;j<=6;j++){float t=j/6f;smooth.Add((1-t)*(1-t)*a+2*t*(1-t)*corners[i]+t*t*b);}
            }
            smooth.Add(SeaConnection);Tube("Weathered seawater inlet",smooth,.085f,Resources.Load<Material>("FinalTouches/PumpEnamelMat"));
            var metal=Resources.Load<Material>("FinalTouches/PumpBrassMat");var parts=gameObject.AddComponent<M2StationParts>();parts.Initialize();
            // Compression collars show exactly where the indoor line continues through the wall.
            foreach(var position in new[]{InteriorConnection-inward*.04f,outer+Vector3.down*.2f,new Vector3(6.7f,.20f,outer.z)})
            {
                var collar=parts.Part("Sea pipe bolted collar",transform,position,new Vector3(.24f,.035f,.24f),metal,PrimitiveType.Cylinder);
                collar.transform.rotation=Quaternion.FromToRotation(Vector3.up,position.x<outer.x+.1f?-inward:Vector3.right);
            }
            for(int i=0;i<3;i++) {
                float x=Mathf.Lerp(outer.x+.3f,7.3f,i*.5f);
                parts.Part("Intake saddle foot",transform,new Vector3(x,.06f,outer.z),new Vector3(.22f,.12f,.28f),parts.Metal);
            }
            // Submerged strainer cage: slats, not an opaque box.
            for(int i=0;i<10;i++) {
                float a=i*Mathf.PI*.2f;var pos=SeaConnection+new Vector3(Mathf.Cos(a)*.15f,.16f,Mathf.Sin(a)*.15f);
                parts.Part("Sea intake strainer bar",transform,pos,new Vector3(.025f,.38f,.025f),metal);
            }
            var ring=new List<Vector3>();for(int i=0;i<=24;i++){float a=i*Mathf.PI/12;ring.Add(SeaConnection+new Vector3(Mathf.Cos(a)*.15f,.35f,Mathf.Sin(a)*.15f));}Tube("Intake cage rim",ring,.018f,metal);
            // Small local pressure tell at the repair line; no floating HUD or extra light.
            var panel=parts.Part("Sea pressure gauge back",transform,InteriorConnection+inward*.14f+Vector3.up*.27f,new Vector3(.16f,.16f,.025f),parts.Dark);panel.transform.rotation=Quaternion.LookRotation(-inward);
            var face=M2StationParts.Root("Sea pressure instrument",transform,panel.transform.position+inward*.02f);face.rotation=panel.transform.rotation;
            gaugeNeedle=parts.Part("Sea pressure needle",face,new Vector3(0,.025f,0),new Vector3(.008f,.055f,.009f),metal).transform;
            parts.Text("Intake identity","SEA INTAKE",transform,InteriorConnection+inward*.16f+Vector3.up*.42f,.0009f).transform.rotation=Quaternion.LookRotation(-inward);
        }
        void Tube(string title,List<Vector3> path,float radius,Material material)
        {
            const int sides=12;var v=new List<Vector3>();var uv=new List<Vector2>();var triangles=new List<int>();float distance=0;
            for(int i=0;i<path.Count;i++) {
                if(i>0)distance+=Vector3.Distance(path[i],path[i-1]);var forward=(path[Mathf.Min(i+1,path.Count-1)]-path[Mathf.Max(0,i-1)]).normalized;
                var right=Vector3.Cross(forward,Vector3.forward).normalized;if(right.sqrMagnitude<.01f)right=Vector3.right;var up=Vector3.Cross(right,forward).normalized;
                for(int j=0;j<=sides;j++){float a=j*2*Mathf.PI/sides;v.Add(path[i]+radius*(Mathf.Cos(a)*right+Mathf.Sin(a)*up));uv.Add(new Vector2(j/(float)sides,distance*2));
                    if(i>0&&j<sides){int n=i*(sides+1)+j,prev=n-(sides+1);triangles.AddRange(new[]{prev,n,n+1,prev,n+1,prev+1});}}
            }
            var mesh=new Mesh{name=title};mesh.SetVertices(v);mesh.SetUVs(0,uv);mesh.SetTriangles(triangles,0);mesh.RecalculateNormals();mesh.RecalculateBounds();owned.Add(mesh);
            var go=new GameObject(title);go.transform.SetParent(transform,false);go.AddComponent<MeshFilter>().sharedMesh=mesh;var r=go.AddComponent<MeshRenderer>();r.sharedMaterial=material;r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        }
        void Update()
        {
            if(!gaugeNeedle||watch.State==null)return;float pressure=StormSurgeModel.Swell(watch.State.Elapsed,FinalTouchesTuning.Current);
            gaugeNeedle.localRotation=Quaternion.Euler(0,0,Mathf.Lerp(55,-55,pressure));
        }
        void OnDestroy(){foreach(var mesh in owned)if(mesh)Destroy(mesh);}
    }
}
