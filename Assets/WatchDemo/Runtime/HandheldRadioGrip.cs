using UnityEngine;
using UnityEngine.XR;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Transformers;
using LighthouseKeepers.Gameplay.Interaction;
namespace LighthouseKeepers.WatchDemo
{
    // Move the radio into the tracked, curled hand. Never move or rotate the wrist to the radio.
    public sealed class HandheldRadioGrip : XRBaseGrabTransformer
    {
        public static Pose RadioPose(Pose hand,bool left)
        {
            var contact=new Vector3(0,-.035f,0);
            var wrap=Quaternion.LookRotation(left?Vector3.left:Vector3.right,Vector3.back);
            var rotation=hand.rotation*Quaternion.Inverse(wrap);
            var fittedContact=new Vector3(0,-.051f,.035f);
            return new Pose(hand.position+hand.rotation*(fittedContact-HandRig.ToolGripPoint)-rotation*contact,rotation);
        }
        public override void Process(XRGrabInteractable grab,XRInteractionUpdateOrder.UpdatePhase phase,ref Pose targetPose,ref Vector3 localScale)
        {
            if(!grab.isSelected||grab.interactorsSelecting.Count!=1)return;
            var hand=grab.interactorsSelecting[0].transform.GetComponentInParent<HandRig>();
            if(!hand)return;
            targetPose=RadioPose(hand.TrackedToolContact,hand.Node==XRNode.LeftHand);
        }
    }
}
