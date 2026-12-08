using UnityEngine;
using LighthouseKeepers.Core;
using LighthouseKeepers.Core.Progression;
namespace LighthouseKeepers.WatchDemo
{
    // Adapted from parked ShipBeaconPresentation: light/beam/emission follow the existing day authority.
    public sealed class WatchBeacon:MonoBehaviour
    {
        public Transform rotor;
        public Renderer[] lenses;
        public Light lantern,beam;
        public AudioSource audioSource;
        public AudioClip powerDown,powerUp;
        [Min(.1f)] public float spinUpSeconds=1.5f;
        [Range(.05f,1),Tooltip("Lens glass opacity; the transparent FresnelAmber material keeps its emission tint.")] public float lensAlpha=.4f;
        public float degreesPerSecond=18;
        WatchState watch;bool powered,initialized;float speed;
        MaterialPropertyBlock block;
        Renderer visibleBeam,aimingLens;Material opticalGlass;float brightness=1;
        public bool Lit=>powered;
        public float SpinFraction=>speed;
        void Awake(){block=new MaterialPropertyBlock();Apply(false);}
        public void Bind(WatchState state){watch=state;BuildOptics();watch.Changed+=Changed;Changed();}
        void Changed()
        {
            brightness=watch.Beacon?.Brightness??1;bool next=watch.BeamEnergized&&(!watch.Immersion||!watch.Failed);if(initialized&&powered==next){if(watch.Beacon!=null)Apply(powered);return;}
            powered=next;Apply(powered);
            audioSource.PlayOneShot(powered?powerUp:powerDown,.35f);
            if(!powered)speed=0;
            initialized=true;
        }
        void Apply(bool on)
        {
            lantern.enabled=beam.enabled=on;
            if(visibleBeam)visibleBeam.enabled=on;
            block.Clear();block.SetColor("_BaseColor",on?new Color(.64f,.70f,.64f,lensAlpha):new Color(.07f,.075f,.07f,lensAlpha));
            block.SetColor("_EmissionColor",on?new Color(1,.75f,.40f)*(.045f*brightness):Color.black);
            foreach(var lens in lenses)lens.SetPropertyBlock(block);
            if(aimingLens){block.Clear();block.SetColor("_BaseColor",on?new Color(1,.90f,.61f)*Mathf.Lerp(.25f,1,brightness):new Color(.09f,.12f,.12f));aimingLens.SetPropertyBlock(block);}
            if(visibleBeam){block.Clear();block.SetColor("_BaseColor",new Color(1,.84f,.58f,FinalTouchesTuning.Current.beaconBeamOpacity*brightness));visibleBeam.SetPropertyBlock(block);}
        }
        void Update()
        {
            if(watch?.Beacon==null)return;
            float heading=ShipNavigation.Heading(watch.Beacon.Alignment),pitch=0;
            rotor.rotation=Quaternion.Euler(0,heading,0);
            if(watch.AimingShip>=0){
                var target=watch.ShipPoint(watch.AimingShip,watch.Elapsed);
                pitch=Mathf.Atan2(beam.transform.position.y-target.y,Vector3.ProjectOnPlane(target-beam.transform.position,Vector3.up).magnitude)*Mathf.Rad2Deg;
            }
            beam.transform.rotation=Quaternion.Euler(pitch,heading,0);
            speed=Mathf.MoveTowards(speed,powered?1:0,Time.deltaTime/spinUpSeconds);
            lantern.intensity=1.8f*speed*brightness;beam.intensity=6*speed*brightness;
            // The distant ship shader receives this one analytic cone. It uses the
            // actual wheel direction and tolerance, without adding a long-range
            // real-time light or changing host-owned guidance/pass/fail rules.
            var tune=FinalTouchesTuning.Current;
            Shader.SetGlobalVector("_LK_BeaconOrigin",new Vector4(beam.transform.position.x,beam.transform.position.y,beam.transform.position.z,tune.beaconReachM));
            Shader.SetGlobalVector("_LK_BeaconDirection",new Vector4(beam.transform.forward.x,beam.transform.forward.y,beam.transform.forward.z,Mathf.Cos(watch.BeamTolerance*Mathf.Deg2Rad)));
            Shader.SetGlobalFloat("_LK_BeaconAmount",powered?speed*brightness*tune.beaconHullLight:0);
        }
        void BuildOptics()
        {
            if(aimingLens)return;
            var parts=gameObject.AddComponent<M2StationParts>();parts.Initialize();
            var hood=parts.Part("Directional brass reflector housing",beam.transform,new Vector3(0,0,-.11f),new Vector3(.40f,.12f,.40f),parts.Dark,PrimitiveType.Cylinder);
            hood.transform.localRotation=Quaternion.Euler(90,0,0);
            var rim=parts.Part("Reflector brass rim",beam.transform,new Vector3(0,0,.018f),new Vector3(.365f,.018f,.365f),parts.Brass,PrimitiveType.Cylinder);rim.transform.localRotation=Quaternion.Euler(90,0,0);
            opticalGlass=new Material(Shader.Find("Universal Render Pipeline/Unlit")){name="Directional lighthouse optic"};
            var lens=parts.Part("Single forward aiming lens",beam.transform,new Vector3(0,0,.039f),new Vector3(.315f,.018f,.315f),opticalGlass,PrimitiveType.Cylinder);lens.transform.localRotation=Quaternion.Euler(90,0,0);aimingLens=lens.GetComponent<Renderer>();
            for(int i=0;i<8;i++){float angle=i*Mathf.PI/4;parts.Part("Optic rim fastening",beam.transform,new Vector3(Mathf.Cos(angle)*.176f,Mathf.Sin(angle)*.176f,.04f),Vector3.one*.015f,parts.Metal,PrimitiveType.Sphere);}
        }
        public void SetVisibleBeam(Renderer renderer){visibleBeam=renderer;Apply(powered);}
        void OnDestroy(){if(watch!=null)watch.Changed-=Changed;if(opticalGlass)Destroy(opticalGlass);Shader.SetGlobalFloat("_LK_BeaconAmount",0);}
    }
}
