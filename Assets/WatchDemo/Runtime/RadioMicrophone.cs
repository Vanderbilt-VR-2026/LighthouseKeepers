using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using LighthouseKeepers.Gameplay.Interaction;
using LighthouseKeepers.Interaction;
namespace LighthouseKeepers.WatchDemo
{
    // Tapan's activated/deactivated lifecycle, with explicit held/release cancellation.
    [RequireComponent(typeof(XRGrabInteractable))]
    public sealed class RadioMicrophone : MonoBehaviour,IHandPoseTarget
    {
        // The 45 mm round handle uses the measured 44 mm pump grip, not a fist
        // centred on the microphone capsule. The tracked wrist never moves.
        public HandPose RequiredPose=>HandPose.PumpHandle;
        public bool TriggerHeld {get;private set;}
        public bool Held=>grab&&grab.isSelected;
        public Transform cordSocket;
        public LineRenderer cord;
        XRGrabInteractable grab;Vector3 home;Quaternion rotation;
        HandRig holdingHand;
        INetworkPropStatus network;
        readonly Vector3[] cordPoints=new Vector3[81];
        public void RebaseHome(){home=transform.position;rotation=transform.rotation;}
        void Awake()
        {
            grab=GetComponent<XRGrabInteractable>();home=transform.position;rotation=transform.rotation;
            grab.activated.AddListener(Activate);grab.deactivated.AddListener(Deactivate);grab.selectEntered.AddListener(Select);grab.selectExited.AddListener(Release);
            cord.positionCount=cordPoints.Length;
        }
        void Activate(ActivateEventArgs e){if(Held)TriggerHeld=true;}
        void Select(SelectEnterEventArgs e){holdingHand=e.interactorObject.transform.GetComponentInParent<HandRig>();if(holdingHand)holdingHand.SetPose(RequiredPose,this);}
        void Start()
        {
            // The console is authored at 70% scale. Its loose microphone must
            // retain real metre dimensions when it leaves that scaled parent.
            var scale=transform.lossyScale;
            transform.localScale=Vector3.Scale(transform.localScale,new Vector3(1/scale.x,1/scale.y,1/scale.z));
            grab.useDynamicAttach=false;grab.throwOnDetach=false;
            grab.movementType=XRBaseInteractable.MovementType.Instantaneous;
            grab.smoothPosition=false;grab.smoothRotation=false;
            if(!GetComponent<RadioMicrophoneGrip>())gameObject.AddComponent<RadioMicrophoneGrip>();
        }
        void Deactivate(DeactivateEventArgs e)=>TriggerHeld=false;
        void Release(SelectExitEventArgs e)
        {TriggerHeld=false;if(holdingHand)holdingHand.ClearPose();holdingHand=null;if(network==null || network.CanSimulateReleased)transform.SetPositionAndRotation(home,rotation);}
        void LateUpdate()
        {
            if(network==null)network=GetComponent<INetworkPropStatus>();
            if(!Held && (network==null || network.CanSimulateReleased))transform.SetPositionAndRotation(home,rotation);
            var start=cordSocket.position;var end=transform.TransformPoint(new Vector3(0,-.12f,0));var axis=(end-start).normalized;
            var side=Vector3.Cross(axis,Vector3.up);if(side.sqrMagnitude<.01f)side=Vector3.right;side.Normalize();var other=Vector3.Cross(axis,side);
            for(int i=0;i<cordPoints.Length;i++)
            {float t=(float)i/(cordPoints.Length-1),a=t*Mathf.PI*24;cordPoints[i]=Vector3.Lerp(start,end,t)+Vector3.down*(Mathf.Sin(t*Mathf.PI)*.16f)+(side*Mathf.Cos(a)+other*Mathf.Sin(a))*.014f*Mathf.Sin(t*Mathf.PI);}
            cord.SetPositions(cordPoints);
        }
        void OnDisable(){TriggerHeld=false;if(holdingHand)holdingHand.ClearPose();holdingHand=null;}
        void OnDestroy(){if(grab){grab.activated.RemoveListener(Activate);grab.deactivated.RemoveListener(Deactivate);grab.selectEntered.RemoveListener(Select);grab.selectExited.RemoveListener(Release);}}
    }
}
