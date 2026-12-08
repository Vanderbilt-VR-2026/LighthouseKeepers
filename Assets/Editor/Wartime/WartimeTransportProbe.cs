#if UNITY_EDITOR
using LighthouseKeepers.Core;
using LighthouseKeepers.Lobby;
using LighthouseKeepers.Net;
using LighthouseKeepers.WatchDemo;
using UnityEditor;
using UnityEngine;
using Unity.XR.CoreUtils;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace LighthouseKeepers.Editor
{
    // Explicit two-Editor transport fixture. Staged tracking and XRI selection,
    // never a claim about physical reach, grip comfort or device latency.
    public static class WartimeTransportProbe
    {
        static CrewPoseStream stream;
        static WatchDemoController watch;
        static XROrigin rig;
        static int sequence = 100000, tool = -1;
        static bool leftGrip, rightGrip, trigger, commands;
        static double nextPose, nextCommand;
        static XRDirectInteractor flareHand;
        static WatchFlareGun flare;

        public static void Begin()
        {
            stream = CrewPoseStream.Active;
            watch = Object.FindAnyObjectByType<WatchDemoController>();
            rig = Object.FindAnyObjectByType<XROrigin>();
            if (!stream || !watch || !rig) throw new System.InvalidOperationException("Start a live crew watch first.");
            stream.enabled = false; // Receive callbacks remain subscribed; only replace device sampling.
            var cc = rig.GetComponent<CharacterController>();
            if (cc) cc.enabled = false;
            foreach (var b in rig.GetComponentsInChildren<Behaviour>(true))
            {
                string n = b.GetType().Name;
                if (n.Contains("MoveProvider") || n.Contains("TurnProvider") || n == "GravityProvider" || n == "DesktopPreview" || n == "TrackedPoseDriver") b.enabled = false;
            }
            EditorApplication.update -= Tick;
            EditorApplication.update += Tick;
        }

        public static void Hold(int station, bool left, bool right, bool fire, bool send)
        { tool = station; leftGrip = left; rightGrip = right; trigger = fire; commands = send; }

        static void Tick()
        {
            if (!Application.isPlaying || !watch || !stream || !stream.Channel.Connected)
            { EditorApplication.update -= Tick; return; }
            double now = EditorApplication.timeSinceStartup;
            if (now < nextPose) return;
            nextPose = now + .04;
            var tuning = WartimeTuning.Current;
            Vector3 root = tool == 1 ? tuning.searchSpawn : tuning.gunSpawn;
            Vector3 pivot = (tool == 1 ? tuning.searchMount : tuning.gunMount) + Vector3.up * tuning.mountHeight;
            Vector3 target = pivot + WartimeState.Aim(-65,12) * 60;
            for (int i = 0; i < 6; i++) if (watch.War.Frame.mines[i].status == 1) { target = watch.War.MinePosition(i); break; }
            var direction = (target - pivot).normalized;
            var side = Vector3.Cross(Vector3.up,direction).normalized;
            Vector3 mid = pivot - direction * .42f;
            Vector3 left = mid-side*.21f, right = mid+side*.21f;
            if (tool == 1) left = mid;
            if (tool == 2)
            {
                root = tuning.flareCradle - Vector3.up * .99f + new Vector3(.1f,0,-.4f);
                left = tuning.flareCradle + Vector3.up * .25f;
                right = left + Vector3.right * .35f;
                if (flareHand) flareHand.transform.SetPositionAndRotation(left,Quaternion.LookRotation(Vector3.up,Vector3.forward));
                if (flare && flare.Grab.isSelected) flare.transform.SetPositionAndRotation(left,Quaternion.LookRotation(Vector3.up,Vector3.forward));
            }
            rig.transform.SetPositionAndRotation(root,Quaternion.identity);
            rig.CameraFloorOffsetObject.transform.localPosition = Vector3.zero;
            rig.Camera.transform.localPosition = Vector3.up * 1.65f;
            rig.Camera.transform.rotation = Quaternion.LookRotation(target-rig.Camera.transform.position);
            var f = new KeeperPoseFrame
            {
                Actor = 123456, // Host must replace untrusted packet identity.
                Sequence = ++sequence, Head = rig.Camera.transform.position,
                HeadRotation = rig.Camera.transform.rotation, FloorY = root.y, StandingHeight = 1.65f,
                Left = left, Right = right, LeftRotation = Quaternion.identity, RightRotation = Quaternion.identity,
                LeftGrip = leftGrip ? 1 : 0, RightGrip = rightGrip ? 1 : 0,
                LeftTrigger = trigger ? 1 : 0, RightTrigger = 0, LeftPose = 4, RightPose = 4
            };
            stream.Channel.SampleToHost(10,f.Encode());
            if (commands && tool <= 1 && now >= nextCommand)
            {
                nextCommand = now + .09;
                watch.State.Coop.Send(tool == 0 ? CoopAction.WarGun : CoopAction.WarSearch,0,true);
            }
        }

        public static void Release()
        {
            if (watch && tool <= 1) watch.State.Coop.Send(tool == 0 ? CoopAction.WarGun : CoopAction.WarSearch,0,false);
            commands = trigger = false;
        }

        public static void ReachForFlare()
        {
            tool = 2; commands = trigger = false; leftGrip = true;
            flare = Object.FindAnyObjectByType<WatchFlareGun>();
            var go = new GameObject("Editor fixture signal hand");
            var c = go.AddComponent<SphereCollider>(); c.isTrigger = true; c.radius = .04f;
            flareHand = go.AddComponent<XRDirectInteractor>();
        }
        public static void GripFlare()
        {
            flare.Grab.trackPosition = false; flare.Grab.trackRotation = false;
            Object.FindAnyObjectByType<XRInteractionManager>().SelectEnter((IXRSelectInteractor)flareHand,(IXRSelectInteractable)flare.Grab);
        }
        public static bool FireFlare() => watch.State.Coop.Send(CoopAction.FlareFire,0,true);
        public static void DropFlare()
        {
            Object.FindAnyObjectByType<XRInteractionManager>().SelectExit((IXRSelectInteractor)flareHand,(IXRSelectInteractable)flare.Grab);
            if (flareHand) Object.Destroy(flareHand.gameObject);
            flareHand = null; tool = -1;
        }
    }
}
#endif
