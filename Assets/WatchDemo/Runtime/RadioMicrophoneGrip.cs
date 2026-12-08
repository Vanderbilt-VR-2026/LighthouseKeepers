using LighthouseKeepers.Gameplay.Interaction;
using UnityEngine;
using UnityEngine.XR;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Transformers;

namespace LighthouseKeepers.WatchDemo
{
    // Fit the existing microphone's handle inside the curled fingers. Its grille
    // stays outside the thumb; neither the controller nor the visual wrist snaps.
    public sealed class RadioMicrophoneGrip : XRBaseGrabTransformer
    {
        public static readonly Vector3 HandleCentre = new(0,-.075f,0);
        public static Pose FittedPose(Pose hand, bool left)
        {
            var rotation=hand.rotation*Quaternion.Euler(0,0,left?-90:90);
            return new Pose(hand.position+hand.rotation*(HandRig.PumpGripPoint-HandRig.ToolGripPoint)
                -rotation*HandleCentre,rotation);
        }
        public override void Process(XRGrabInteractable grab,XRInteractionUpdateOrder.UpdatePhase phase,ref Pose pose,ref Vector3 scale)
        {
            if(!grab.isSelected||grab.interactorsSelecting.Count!=1)return;
            var hand=grab.interactorsSelecting[0].transform.GetComponentInParent<HandRig>();
            if(hand)pose=FittedPose(hand.TrackedToolContact,hand.Node==XRNode.LeftHand);
        }
    }
}
