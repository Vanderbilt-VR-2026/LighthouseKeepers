using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.XR;
using LighthouseKeepers.Net;
using LighthouseKeepers.Gameplay.Interaction;
using LighthouseKeepers.Presentation.Environment;
using Object=UnityEngine.Object;

namespace PosterCapture
{
    internal static class PosterStaging
    {
        public static void Apply(PosterCaptureSession s)
        {
            s.WetMaterials();
            if(s.Shot.kind==ShotKind.Hero){Exterior(s);return;}
            s.Light("Practical warm key",s.Shot.keyPosition,s.Shot.keyTarget,s.Shot.keyColor,s.Shot.keyIntensity,9,105);
            var rim=s.Light("Cool window rim",s.Shot.rimPosition,s.Shot.keyTarget,new Color(.38f,.57f,.72f),s.Shot.rimIntensity,8,70);
            rim.cookie=WindowCookie(s);
            Beam(s,s.Shot.rimPosition,s.Shot.keyTarget+Vector3.down*.35f,.12f,.7f,new Color(.38f,.57f,.72f,.006f));
            s.Light("Very low bounced fill",s.Camera.transform.position+Vector3.up*.8f,s.Shot.keyTarget,new Color(.45f,.63f,.8f),s.Shot.kind==ShotKind.Generator?2.2f:.7f,7,100);
            switch(s.Shot.kind)
            {
                case ShotKind.Pipe:Pipe(s);break;
                case ShotKind.Generator:Generator(s);break;
                case ShotKind.Radio:Radio(s);break;
                case ShotKind.Beacon:Beacon(s);break;
                case ShotKind.Crew:Crew(s);break;
                case ShotKind.Verticality:Verticality(s);break;
                case ShotKind.House:House(s);break;
            }
            while(s.StagedPoses.Count<s.Shot.avatarPoses.Length)Actor(s,Vector3.zero,0,Vector3.zero,Vector3.zero);
        }
        static Texture2D WindowCookie(PosterCaptureSession s)
        {
            const int size=128;var texture=s.Own(new Texture2D(size,size,TextureFormat.RGBA32,false,true){name="Capture window mullions",wrapMode=TextureWrapMode.Clamp});var pixels=new Color[size*size];
            for(int y=0;y<size;y++)for(int x=0;x<size;x++)
            {
                float u=(x+.5f)/size,v=(y+.5f)/size;float edge=Mathf.Min(Mathf.Min(u,1-u),Mathf.Min(v,1-v));float light=Mathf.SmoothStep(0,1,Mathf.InverseLerp(0,.09f,edge));
                light*=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.018f,.028f,Mathf.Abs(u-.5f)));
                light*=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.012f,.022f,Mathf.Abs(v-.5f)));pixels[y*size+x]=new Color(light,light,light,1);
            }
            texture.SetPixels(pixels);texture.Apply();return texture;
        }
        static void Actor(PosterCaptureSession s,Vector3 feet,float yaw,Vector3 left,Vector3 right,Vector3 le=default,Vector3 re=default)
        {
            int index=s.StagedPoses.Count;
            var configured=index<s.Shot.avatarPoses.Length?s.Shot.avatarPoses[index]:null;
            var pose=configured??new AvatarPose{avatar="PF_CompanionKeeper",position=feet,headEuler=new Vector3(0,yaw,0),leftHand=left,rightHand=right,leftEuler=le==default?new Vector3(70,yaw,0):le,rightEuler=re==default?new Vector3(70,yaw,0):re,pose="WrapGrip",propInHand=s.Shot.kind==ShotKind.Crew?(index==0?"starter T-handle":"start-assist lever"):s.Shot.kind.ToString()};
            feet=pose.position;left=pose.leftHand;right=pose.rightHand;
            s.StagedPoses.Add(pose);
            var prefab=Resources.Load<GameObject>(pose.avatar);
            if(!prefab)throw new Exception("Missing avatar resource "+pose.avatar);
            var go=Object.Instantiate(prefab,s.Root.transform);go.name="Staged keeper — actual game avatar";
            var model=go.GetComponent<CrewAvatarModel>();
            // The game initializer can adjust shared cloth properties; clone the source before it runs.
            var rig=model.FullBody;var surface=(Material)GameAccess.Get(rig,"surface");GameAccess.Set(rig,"surface",s.Own(new Material(surface)));
            if(!model.PrepareVisualOnly(out var error))throw new Exception(error);
            var q=Quaternion.Euler(pose.headEuler);byte handPose=pose.pose=="Open"?(byte)0:(byte)2;
            var frame=new KeeperPoseFrame{Actor=100,Sequence=1,Head=feet+Vector3.up*rig.ReferenceEyeHeight,HeadRotation=q,Left=left,Right=right,LeftRotation=Quaternion.Euler(pose.leftEuler),RightRotation=Quaternion.Euler(pose.rightEuler),LeftPose=handPose,RightPose=handPose,LeftGrip=handPose==0?0:1,RightGrip=handPose==0?0:1};
            for(int i=0;i<20;i++)rig.ApplyPose(frame,.05f,feet.y);
            rig.Skin.shadowCastingMode=ShadowCastingMode.On;rig.Skin.receiveShadows=true;rig.Skin.lightProbeUsage=LightProbeUsage.Off;
            foreach(var c in go.GetComponentsInChildren<MonoBehaviour>(true))c.enabled=false;
        }
        static GameObject Hand(PosterCaptureSession s,Vector3 grip,Quaternion rotation,bool right=true)
        {
            var source=Object.FindObjectsByType<HandRig>(FindObjectsInactive.Include,FindObjectsSortMode.None).First(h=>h.Node==(right?XRNode.RightHand:XRNode.LeftHand));
            var data=JsonUtility.FromJson<HandRig.Model>(((TextAsset)GameAccess.Get(source,"model")).text);
            var go=new GameObject("Staged 26-joint "+(right?"right":"left")+" hand");go.transform.SetParent(s.Root.transform,false);
            go.transform.SetPositionAndRotation(grip-rotation*HandRig.ToolGripPoint,rotation);
            var bones=new Transform[data.bones.Length];var bind=new Matrix4x4[bones.Length];
            for(int i=0;i<bones.Length;i++){bones[i]=new GameObject(data.bones[i].name).transform;bones[i].SetParent(data.bones[i].parent<0?go.transform:bones[data.bones[i].parent],false);bones[i].localPosition=data.bones[i].position;bind[i]=bones[i].worldToLocalMatrix*go.transform.localToWorldMatrix;}
            var weights=new BoneWeight[data.vertices.Length];for(int i=0;i<weights.Length;i++)weights[i]=new BoneWeight{boneIndex0=data.boneIndices[i*2],boneIndex1=data.boneIndices[i*2+1],weight0=data.boneWeights[i],weight1=1-data.boneWeights[i]};
            var mesh=s.Own(new Mesh{name="Original 26-joint hand in WrapGrip pose",vertices=data.vertices,normals=data.normals,triangles=data.triangles,boneWeights=weights,bindposes=bind});mesh.RecalculateBounds();
            var skin=go.AddComponent<SkinnedMeshRenderer>();skin.sharedMesh=mesh;skin.bones=bones;skin.rootBone=bones[0];skin.localBounds=new Bounds(Vector3.zero,Vector3.one);skin.updateWhenOffscreen=true;
            for(int i=0;i<bones.Length;i++)bones[i].localRotation=data.poses[2].rotations[i];
            var material=(Material)GameAccess.Get(source,"gloveMaterial");skin.sharedMaterial=material?s.Own(new Material(material)):s.Lit("keeper's hand",new Color(.60f,.36f,.23f),0,.28f);
            skin.sharedMaterial.SetColor("_BaseColor",new Color(.38f,.24f,.16f));skin.sharedMaterial.SetColor("_EmissionColor",Color.black);
            skin.shadowCastingMode=ShadowCastingMode.On;skin.receiveShadows=true;skin.lightProbeUsage=LightProbeUsage.Off;return go;
        }
        static void Pipe(PosterCaptureSession s)
        {
            var pipe=GameAccess.Find("WatchPipeRepair");var wrench=(Component)GameAccess.Get(pipe,"wrench");var jaw=(Transform)GameAccess.Get(pipe,"jaw");
            // Use the nearest real bolt, independent of the random first-bolt ordering.
            var boltTransform=((Transform[])GameAccess.Get(pipe,"bolts")).OrderBy(t=>(t.position-s.Camera.transform.position).sqrMagnitude).First();
            var bolt=boltTransform.position+boltTransform.forward*.033f;
            s.Move(wrench.transform,wrench.transform.position,Quaternion.LookRotation(new Vector3(.9f,0,.35f),boltTransform.forward));s.Move(wrench.transform,wrench.transform.position+bolt-jaw.position,wrench.transform.rotation);
            var grab=wrench.GetComponent(GameAccess.Type("LighthouseKeepers.WatchDemo.WatchWrenchGrab"));var attach=(Transform)GameAccess.Get(grab,"rightAttach");
            Actor(s,new Vector3(bolt.x-.8f,0,bolt.z-.2f),90,bolt+new Vector3(-.16f,-.1f,.35f),attach.position-attach.rotation*new Vector3(0,-.052f,.022f),new Vector3(80,90,0),attach.rotation.eulerAngles);

            foreach(var p in pipe.GetComponentsInChildren<ParticleSystem>())
            {var emission=p.emission;float old=emission.rateOverTime.constant;s.Restore(()=>{if(p){var e=p.emission;e.rateOverTime=old;}});emission.rateOverTime=100;p.Simulate(1.3f,true,true,true);p.Pause();}
            // Uses the existing scene water renderer; only its height is staged.
            foreach(var r in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None).Where(r=>(r.name.IndexOf("water",StringComparison.OrdinalIgnoreCase)>=0||r.name=="Visible first-floor flood")&&r.bounds.size.x>4&&r.bounds.size.x<20&&r.bounds.center.y<1))
                s.Move(r.transform,new Vector3(r.transform.position.x,s.Shot.floodLevel,r.transform.position.z),r.transform.rotation);
            s.Light("Cool water reflection",new Vector3(1.7f,1.2f,.7f),new Vector3(3.2f,.24f,-.7f),new Color(.28f,.55f,.7f),3,4,85);
        }
        static void Generator(PosterCaptureSession s)
        {
            var engine=GameAccess.Find("WatchEngineControls");var handle=(Transform)GameAccess.Get(engine,"starterHandle");
            s.Move(handle,handle.position+handle.forward*.22f,handle.rotation);
            Actor(s,new Vector3(1.05f,3.3f,1.30f),10,handle.position+new Vector3(-.3f,-.25f,-.1f),handle.position,new Vector3(80,0,0),(handle.rotation*Quaternion.Euler(0,180,0)).eulerAngles);

            var cord=(LineRenderer)GameAccess.Get(engine,"starterCord");if(cord){var old=new Vector3[cord.positionCount];cord.GetPositions(old);s.Restore(()=>{if(cord)cord.SetPositions(old);});cord.SetPosition(1,handle.position);}
        }
        static void Radio(PosterCaptureSession s)
        {
            var radio=GameAccess.Find("WatchRadioConsole");var controls=(Array)GameAccess.Get(radio,"controls");var dial=((Component)controls.GetValue(Math.Min(1,controls.Length-1))).transform;
            Actor(s,new Vector3(-.72f,9.9f,.91f),0,new Vector3(-.95f,10.94f,1.62f),dial.position+radio.transform.forward*.03f,new Vector3(90,0,0),new Vector3(0,0,25));
            foreach(var r in radio.GetComponentsInChildren<Renderer>())if(r.name.ToLowerInvariant().Contains("lamp"))
            {
                var old=r.sharedMaterials;s.Restore(()=>{if(r)r.sharedMaterials=old;});r.SetPropertyBlock(null);r.sharedMaterial=s.Lit("radio valve lens",new Color(.27f,.14f,.065f),.15f,.9f,new Color(1.1f,.36f,.06f));
            }
        }
        static SteamerView Ship(PosterCaptureSession s)
        {
            foreach(var view in Object.FindObjectsByType<SteamerView>(FindObjectsSortMode.None))s.SetActive(view.gameObject,false);
            var viewPrefab=Resources.Load<SteamerView>("Sprint5Ships/CoastalSteamer");var ship=Object.Instantiate(viewPrefab,s.Root.transform);ship.Initialize("NORTHERN STAR");ship.Sample(58,45,30,25,.9f,-.45f);ship.GetComponent<LODGroup>().ForceLOD(0);return ship;
        }
        static void Beacon(PosterCaptureSession s)
        {
            var station=GameAccess.Find("WatchBeaconStation");var wheel=((Component)GameAccess.Get(station,"Wheel")).transform;
            Actor(s,new Vector3(-3.12f,9.9f,.18f),-90,wheel.position+Vector3.up*.08f+Vector3.forward*.2f,wheel.position+Vector3.up*.08f-Vector3.forward*.2f,new Vector3(10,180,90),new Vector3(-10,0,-90));
            var ship=Ship(s);var beacon=GameAccess.Find("WatchBeacon");var beam=(Light)GameAccess.Get(beacon,"beam");
            var origin=beam?beam.transform.position:new Vector3(0,11.6f,0);
            Beam(s,origin,ship.transform.position+Vector3.up*5,1.4f,6,new Color(1,.78f,.48f,.035f));
            s.Light("Fresnel practical",origin,ship.transform.position+Vector3.up*5,new Color(1,.71f,.37f),35,110,28);
        }
        static void Crew(PosterCaptureSession s)
        {
            var engine=GameAccess.Find("WatchEngineControls");var handle=(Transform)GameAccess.Get(engine,"starterHandle");
            Actor(s,new Vector3(.95f,3.3f,1.7f),0,new Vector3(1.6f,4.55f,2.3f),handle.position);
            Actor(s,new Vector3(-.36f,3.3f,2.0f),35,new Vector3(-.35f,4.2f,2.4f),new Vector3(.35f,4.4f,2.4f));
        }
        static void House(PosterCaptureSession s)
        {
            Actor(s,new Vector3(-2.60f,0,-6.88f),180,new Vector3(-3.1f,.94f,-7.75f),new Vector3(-2.85f,1.02f,-7.7f),new Vector3(60,180,0),new Vector3(80,180,0));
        }
        static void Verticality(PosterCaptureSession s)
        {
            for(int floor=0;floor<4;floor++)s.Light("Receding stair practical "+floor,new Vector3(-1.8f,2.7f+floor*3.3f,1.2f),new Vector3(-2,1+floor*3.3f,0),new Color(1,.64f,.32f),8,5,80);
            s.Light("Landing lamp",new Vector3(-1.6f,9.5f,0),new Vector3(-1.3f,7.4f,.2f),new Color(1,.68f,.40f),5,5,100,LightType.Point);
            Actor(s,new Vector3(-1.3f,7.35f,.2f),180,new Vector3(-1.55f,8.40f,.2f),new Vector3(-1.0f,8.45f,.1f));
        }
        static void Exterior(PosterCaptureSession s)
        {
            var originalSky=RenderSettings.skybox;var sky=s.Own(new Material(originalSky));RenderSettings.skybox=sky;s.Restore(()=>RenderSettings.skybox=originalSky);
            sky.SetColor("_ZenithColor",new Color(.045f,.075f,.105f));sky.SetColor("_HorizonColor",new Color(.11f,.16f,.20f));sky.SetColor("_CloudDark",new Color(.032f,.05f,.07f));sky.SetColor("_CloudLit",new Color(.18f,.23f,.30f));sky.SetFloat("_FlashStrength",.7f);
            foreach(var key in new[]{"_LK_StormIntensity","_LK_Lightning","_LK_OceanWaves"}){float old=Shader.GetGlobalFloat(key);s.Restore(()=>Shader.SetGlobalFloat(key,old));Shader.SetGlobalFloat(key,1);}
            var oldDir=Shader.GetGlobalVector("_LK_LightningDir");s.Restore(()=>Shader.SetGlobalVector("_LK_LightningDir",oldDir));Shader.SetGlobalVector("_LK_LightningDir",new Vector4(-.4f,.5f,.7f,0));
            var oceanObject=GameObject.Find("Original storm ocean presentation");
            var ocean=oceanObject.GetComponent<Renderer>().sharedMaterial;
            var filter=oceanObject.GetComponent<MeshFilter>();var oldMesh=filter.sharedMesh;
            s.Restore(()=>{if(filter)filter.sharedMesh=oldMesh;});filter.sharedMesh=s.Own(DenseOcean());
            ocean.SetColor("_DeepColor",new Color(.016f,.048f,.061f));ocean.SetColor("_CrestColor",new Color(.08f,.20f,.24f));ocean.SetColor("_SkyTint",new Color(.07f,.12f,.16f));ocean.SetColor("_HorizonColor",new Color(.11f,.16f,.20f));ocean.SetColor("_FoamColor",new Color(.42f,.55f,.60f));ocean.SetFloat("_FoamAmount",.65f);ocean.SetFloat("_WaveAmplitude",.5f);ocean.SetFloat("_RingRatio",Mathf.Pow(320/2.5f,1/335f)-1);
            s.Light("Storm moon key",new Vector3(35,40,-30),new Vector3(0,8,0),new Color(.47f,.63f,.82f),.8f,120,90,LightType.Directional);
            s.Light("Lightning cloud rim",new Vector3(-25,25,15),new Vector3(0,8,0),new Color(.52f,.68f,1),.5f,120,90,LightType.Directional);
            for(int i=0;i<4;i++)s.Light("Tower window glow "+i,new Vector3(0,1.7f+i*3.3f,0),new Vector3(2,1+i*3.3f,-2),new Color(1,.58f,.23f),12,7,90,LightType.Point);
            var ship=Ship(s);ship.transform.position=new Vector3(-90,-.4f,20);ship.transform.rotation=Quaternion.Euler(0,45,0);
            var beacon=GameAccess.Find("WatchBeacon");var light=(Light)GameAccess.Get(beacon,"beam");var origin=light?light.transform.position:new Vector3(0,12,0);
            Beam(s,origin,new Vector3(-105,3,-28),.65f,9,new Color(1,.78f,.49f,.055f));
            s.Light("Beacon searching the storm",origin,new Vector3(-90,2,-30),new Color(1,.75f,.42f),100,140,15);
            // Copies the game's rain renderer; more density and near-camera sea spray only.
            var rain=GameObject.Find("Bounded exterior rain");if(rain)
            {
                for(int i=0;i<2;i++){var copy=Object.Instantiate(rain,s.Root.transform);copy.name="Capture rain layer "+i;copy.transform.position=s.Camera.transform.position+new Vector3(i*.3f,0,0);}
            }
            var mist=s.Own(new Material(Shader.Find("Hidden/PosterCapture/Mist")));mist.SetColor("_BaseColor",new Color(.40f,.59f,.72f,.09f));
            for(int i=0;i<8;i++)
            {
                var near=s.Camera.transform.position+s.Camera.transform.forward*(4+i*2)+s.Camera.transform.right*((i%3-1)*5)-Vector3.up*(1+i*.05f);
                var card=s.Primitive("Sea spray veil",PrimitiveType.Quad,near,new Vector3(9,2.3f,1),mist);card.transform.rotation=s.Camera.transform.rotation;
            }
            for(int i=0;i<5;i++)
            {
                float x=(i==0?-.39f:.41f)+i*.008f,y=-.28f+i*.13f;
                var card=s.Primitive("Lens edge rain droplet",PrimitiveType.Quad,s.Camera.ViewportToWorldPoint(new Vector3(.5f+x,.5f+y,.15f)),new Vector3(.003f,.008f,1),mist);card.transform.rotation=s.Camera.transform.rotation;
            }
        }
        static Mesh DenseOcean()
        {
            // Same radial footprint and shader as the game, with capture-only sampling density.
            const int rings=336,segments=512;var v=new Vector3[1+rings*segments];var n=new Vector3[v.Length];var t=new int[(segments+(rings-1)*segments*2)*3];int k=0;
            for(int r=0;r<rings;r++){float radius=2.5f*Mathf.Pow(320/2.5f,(float)r/(rings-1));for(int a=0;a<segments;a++){float angle=(a+(r%2)*.5f)*2*Mathf.PI/segments;int i=1+r*segments+a;v[i]=new Vector3(Mathf.Sin(angle)*radius,0,Mathf.Cos(angle)*radius);n[i]=Vector3.up;}}
            n[0]=Vector3.up;for(int a=0;a<segments;a++){t[k++]=0;t[k++]=1+a;t[k++]=1+(a+1)%segments;}
            for(int r=0;r<rings-1;r++)for(int a=0;a<segments;a++){int x=1+r*segments+a,y=1+r*segments+(a+1)%segments,z=x+segments,w=y+segments;t[k++]=x;t[k++]=z;t[k++]=w;t[k++]=x;t[k++]=w;t[k++]=y;}
            return new Mesh{name="Capture-sampled original ocean",indexFormat=IndexFormat.UInt32,vertices=v,normals=n,triangles=t,bounds=new Bounds(Vector3.zero,new Vector3(650,8,650))};
        }
        static void Beam(PosterCaptureSession s,Vector3 start,Vector3 end,float r0,float r1,Color color)
        {
            const int sides=64,rings=24;var vertices=new Vector3[(sides+1)*(rings+1)];var uv=new Vector2[vertices.Length];var triangles=new int[sides*rings*6];float length=Vector3.Distance(start,end);int index=0;
            for(int j=0;j<=rings;j++)for(int i=0;i<=sides;i++){float f=(float)j/rings,a=(float)i/sides*Mathf.PI*2;int k=j*(sides+1)+i;vertices[k]=new Vector3(Mathf.Cos(a)*Mathf.Lerp(r0,r1,f),Mathf.Sin(a)*Mathf.Lerp(r0,r1,f),f*length);uv[k]=new Vector2((float)i/sides,f);if(i<sides&&j<rings){triangles[index++]=k;triangles[index++]=k+1;triangles[index++]=k+sides+1;triangles[index++]=k+1;triangles[index++]=k+sides+2;triangles[index++]=k+sides+1;}}
            var mesh=s.Own(new Mesh{name="Capture volume cone",vertices=vertices,uv=uv,triangles=triangles});mesh.RecalculateNormals();mesh.RecalculateBounds();
            var material=s.Own(new Material(Shader.Find("Hidden/PosterCapture/Beam")));material.SetColor("_BaseColor",color);
            var go=new GameObject("Rain-lit beacon volume");go.transform.SetParent(s.Root.transform,false);go.transform.SetPositionAndRotation(start,Quaternion.LookRotation(end-start));go.AddComponent<MeshFilter>().sharedMesh=mesh;go.AddComponent<MeshRenderer>().sharedMaterial=material;
        }
    }
}
