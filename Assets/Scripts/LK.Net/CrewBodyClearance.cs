using UnityEngine;
namespace LighthouseKeepers.Net
{
    /// <summary>Observer-only skin clearance. Never writes the tracked rig or authoritative reach poses.</summary>
    public sealed class CrewBodyClearance : System.IDisposable
    {
        readonly Collider[] overlaps=new Collider[32];readonly RaycastHit[] hits=new RaycastHit[32];
        readonly GameObject probe;readonly CapsuleCollider capsule;
        public CrewBodyClearance(){probe=new GameObject("Observer body clearance probe"){hideFlags=HideFlags.HideAndDontSave,layer=2};probe.transform.position=new Vector3(900,-100,900);capsule=probe.AddComponent<CapsuleCollider>();capsule.isTrigger=true;capsule.radius=.22f;}
        static bool Solid(Collider c)=>c&&!c.isTrigger&&(!c.attachedRigidbody||c.attachedRigidbody.isKinematic&&c.attachedRigidbody.name=="Hinged door leaf")&&!c.GetComponentInParent<Unity.XR.CoreUtils.XROrigin>()&&!c.GetComponent<CharacterController>()&&c.gameObject.name!="Observer body clearance probe";
        public KeeperPoseFrame Constrain(KeeperPoseFrame pose)
        {
            if(pose.StandingHeight<=0)return pose;
            var root=new Vector3(pose.Head.x,pose.FloorY,pose.Head.z);var original=root;
            float height=Mathf.Clamp(pose.Head.y-pose.FloorY-.18f,.65f,2.05f);capsule.height=height;capsule.center=Vector3.up*(height*.5f+.12f);
            for(int pass=0;pass<3;pass++) {
                int count=Physics.OverlapCapsuleNonAlloc(root+Vector3.up*.34f,root+Vector3.up*(height-.10f),.22f,overlaps,257,QueryTriggerInteraction.Ignore);bool moved=false;
                for(int i=0;i<count;i++)if(Solid(overlaps[i])&&Physics.ComputePenetration(capsule,root,Quaternion.identity,overlaps[i],overlaps[i].transform.position,overlaps[i].transform.rotation,out var direction,out float distance)&&Mathf.Abs(direction.y)<.5f) {
                    var offset=Vector3.ProjectOnPlane(direction,Vector3.up).normalized*Mathf.Min(distance+.004f,.2f);root+=offset;moved=true;
                }
                if(!moved)break;
            }
            var shift=root-original;pose.Head+=shift;pose.Left+=shift;pose.Right+=shift;
            var chest=root+Vector3.up*Mathf.Min(1.1f,Mathf.Max(.35f,pose.Head.y-root.y-.35f));
            pose.Head=Clear(chest,pose.Head+Vector3.up*.06f,.16f)-Vector3.up*.06f;
            var right=Vector3.ProjectOnPlane(pose.HeadRotation*Vector3.right,Vector3.up).normalized;
            pose.Left=Clear(chest-right*.14f,pose.Left,.055f);pose.Right=Clear(chest+right*.14f,pose.Right,.055f);
            return pose;
        }
        Vector3 Clear(Vector3 from,Vector3 to,float radius)
        {
            var delta=to-from;float length=delta.magnitude;if(length<.001f)return to;
            int count=Physics.SphereCastNonAlloc(from,radius,delta/length,hits,length,257,QueryTriggerInteraction.Ignore);float stop=length;
            for(int i=0;i<count;i++)if(Solid(hits[i].collider)&&hits[i].distance>.001f)stop=Mathf.Min(stop,Mathf.Max(0,hits[i].distance-.008f));
            return from+delta/length*stop;
        }
        public void Dispose(){if(probe){if(Application.isPlaying)Object.Destroy(probe);else Object.DestroyImmediate(probe);}}
    }
}
