using UnityEngine;using LighthouseKeepers.Core;
namespace LighthouseKeepers.WatchDemo {
 public sealed class WartimeFlare:MonoBehaviour {
  WartimeDirector owner;Transform canopy,glow,rig;Mesh cloth,lines;Material fabric,rope,light;
  public static void Create(WartimeDirector d){var v=new GameObject("White parachute signal over the sea").AddComponent<WartimeFlare>();v.transform.SetParent(d.transform,false);v.owner=d;v.Build();}
  void Build(){
   rig=new GameObject("Drifting parachute").transform;rig.SetParent(transform,false);canopy=new GameObject("Cloth canopy and eight suspension lines").transform;canopy.SetParent(rig,false);canopy.localPosition=Vector3.up*2;
   fabric=new Material(Shader.Find("Universal Render Pipeline/Unlit"));fabric.SetColor("_BaseColor",new Color(.65f,.71f,.68f));fabric.SetFloat("_Smoothness",.05f);fabric.EnableKeyword("_EMISSION");fabric.SetColor("_EmissionColor",new Color(.20f,.23f,.19f));fabric.SetInt("_Cull",0);
   rope=new Material(Shader.Find("Universal Render Pipeline/Unlit"));rope.SetColor("_BaseColor",new Color(.60f,.65f,.57f));
   light=new Material(Resources.Load<Shader>("WartimeGlow"));light.SetColor("_BaseColor",new Color(.95f,1,.85f,.85f));
   const int rings=7,segments=24;var vertices=new Vector3[(rings+1)*(segments+1)];var uv=new Vector2[vertices.Length];var triangles=new int[rings*segments*6];
   for(int r=0;r<=rings;r++)for(int i=0;i<=segments;i++){float a=i*Mathf.PI*2/segments,b=r*Mathf.PI*.5f/rings;vertices[r*(segments+1)+i]=new Vector3(Mathf.Cos(a)*Mathf.Sin(b)*2.4f,Mathf.Cos(b)*1.2f,Mathf.Sin(a)*Mathf.Sin(b)*2.4f);uv[r*(segments+1)+i]=new Vector2((float)i/segments,(float)r/rings);if(r<rings&&i<segments){int k=(r*segments+i)*6,j=r*(segments+1)+i;triangles[k]=j;triangles[k+1]=j+1;triangles[k+2]=j+segments+1;triangles[k+3]=j+1;triangles[k+4]=j+segments+2;triangles[k+5]=j+segments+1;}}
   cloth=new Mesh{name="Stitched parachute canopy"};cloth.vertices=vertices;cloth.uv=uv;cloth.triangles=triangles;cloth.RecalculateNormals();cloth.RecalculateBounds();canopy.gameObject.AddComponent<MeshFilter>().sharedMesh=cloth;canopy.gameObject.AddComponent<MeshRenderer>().sharedMaterial=fabric;
   var lv=new Vector3[8*8];var lt=new int[8*24];for(int i=0;i<8;i++){float a=i*Mathf.PI/4;var top=new Vector3(Mathf.Cos(a)*2.4f,0,Mathf.Sin(a)*2.4f);var bottom=new Vector3(0,-1.8f,0);var direction=(top-bottom).normalized;var right=Vector3.Cross(direction,Vector3.up).normalized*.012f;var up=Vector3.Cross(direction,right.normalized)*.012f;for(int n=0;n<4;n++){var off=n==0?right:n==1?up:n==2?-right:-up;lv[i*8+n]=bottom+off;lv[i*8+4+n]=top+off;int k=i*24+n*6,j=i*8+n,q=i*8+(n+1)%4;lt[k]=j;lt[k+1]=q;lt[k+2]=j+4;lt[k+3]=j+4;lt[k+4]=q;lt[k+5]=q+4;}}
   lines=new Mesh{name="Eight thin suspension ropes"};lines.vertices=lv;lines.triangles=lt;lines.RecalculateNormals();lines.RecalculateBounds();var ropes=new GameObject("Suspension ropes");ropes.transform.SetParent(canopy,false);ropes.AddComponent<MeshFilter>().sharedMesh=lines;ropes.AddComponent<MeshRenderer>().sharedMaterial=rope;
   var card=GameObject.CreatePrimitive(PrimitiveType.Quad);Destroy(card.GetComponent<Collider>());card.name="White magnesium flare glow";glow=card.transform;glow.SetParent(rig,false);glow.localScale=Vector3.one*3.4f;card.GetComponent<Renderer>().sharedMaterial=light;
   foreach(var r in rig.GetComponentsInChildren<Renderer>())r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
  }
  void Update(){float amount=owner.FlareLight;rig.gameObject.SetActive(amount>0);var p=owner.FlarePosition;Shader.SetGlobalVector("_LK_WarFlare",new Vector4(p.x,p.y,p.z,amount));if(amount<=0)return;rig.position=p;float age=owner.FlareAge;canopy.gameObject.SetActive(age>=WartimeTuning.Current.flareRiseSeconds);canopy.localScale=Vector3.one*Mathf.Clamp01((age-WartimeTuning.Current.flareRiseSeconds)*2);canopy.localRotation=Quaternion.Euler(Mathf.Sin(age*.6f)*4,age*2,Mathf.Sin(age*.4f)*5);if(Camera.main)glow.rotation=Camera.main.transform.rotation;}
  void OnDisable(){Shader.SetGlobalVector("_LK_WarFlare",Vector4.zero);}
  void OnDestroy(){Destroy(cloth);Destroy(lines);Destroy(fabric);Destroy(rope);Destroy(light);}
 }
}
