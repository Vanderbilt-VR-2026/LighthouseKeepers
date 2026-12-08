using System.Collections.Generic;
using Fusion;
using LighthouseKeepers.Networking;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.XR;

namespace LighthouseKeepers.Net
{
    [RequireComponent(typeof(FusionMessageChannel))]
    public sealed class CrewPoseStream : MonoBehaviour
    {
        const int SubmitKind = 10, StateKind = 11;
        readonly Dictionary<int, KeeperPoseBuffer> poses = new();
        readonly Dictionary<int, NetworkObject> players = new();
        FusionMessageChannel channel;
        FusionLobbyTransport lobby;
        XROrigin rig;
        Transform left, right;
        LighthouseKeepers.Gameplay.Interaction.HandRig leftHand,rightHand;
        float nextSend, nextScan;
        int serial;
        readonly KeeperStature stature=new();
        byte leftPose, rightPose;
        public static CrewPoseStream Active { get; private set; }
        public FusionMessageChannel Channel => channel;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() => Active = null;
        void Awake()
        {
            channel = GetComponent<FusionMessageChannel>(); lobby = GetComponent<FusionLobbyTransport>();
            channel.Received += Receive; channel.SessionChanged += Clear; channel.ActorLeft += Remove;
        }
        public void SetHandPose(bool isLeft, byte sharedHandPose)
        { if (sharedHandPose <= 6) { if (isLeft) leftPose = sharedHandPose; else rightPose = sharedHandPose; } }
        public string NameFor(int actor)
        {
            if (channel.TryPlayer(actor, out var peer))
                foreach (var player in lobby.Players) if (player.Id == peer.PlayerId.ToString(System.Globalization.CultureInfo.InvariantCulture)) return player.Duty==LighthouseKeepers.Lobby.CrewDuty.Machinist?"Machinist":"Keeper";
            return "Keeper";
        }
        public bool TryRoleFor(int actor, out CrewAvatarRole role)
        {
            role = CrewAvatarRole.Unknown;
            return lobby && channel.TryPlayer(actor, out var peer) &&
                CrewAvatarRoles.TryResolve(peer.PlayerId.ToString(System.Globalization.CultureInfo.InvariantCulture), lobby.Players, out role);
        }
        public bool Sample(int actor, out KeeperPoseFrame pose)
        { pose = default; return poses.TryGetValue(actor, out var buffer) && buffer.Sample(Time.unscaledTimeAsDouble, out pose); }
        // A brief network stall freezes the remote visual instead of blinking it.
        // Reach/lease validation still uses the fresh-only Sample method above.
        public bool SampleVisual(int actor,out KeeperPoseFrame pose)
        {pose=default;return poses.TryGetValue(actor,out var buffer)&&buffer.Sample(Time.unscaledTimeAsDouble,out pose,true);}
        public bool NearHand(int actor, Vector3 point, float metres)
        {
            if (!Sample(actor, out var p)) return false;
            return Mathf.Min((p.Left-point).sqrMagnitude,(p.Right-point).sqrMagnitude) <= metres*metres;
        }
        void Update()
        {
            // Fusion's default provider returns Retry while scene loading is busy;
            // synchronous Spawn would throw and leave prop binding half-complete.
            if (!channel.Connected || channel.Runner.SceneManager.IsBusy) return;
            Active = this;
            if (Time.unscaledTime < nextScan) return;
            nextScan = Time.unscaledTime + .5f;
            if (!rig)
            {
                rig = FindAnyObjectByType<XROrigin>();
                if (rig) foreach (var t in rig.GetComponentsInChildren<Transform>(true))
                { if (t.name == "Left Controller") left = t; if (t.name == "Right Controller") right = t; }
            }
            if(left&&!leftHand)leftHand=left.GetComponentInChildren<LighthouseKeepers.Gameplay.Interaction.HandRig>();
            if(right&&!rightHand)rightHand=right.GetComponentInChildren<LighthouseKeepers.Gameplay.Interaction.HandRig>();
            if (channel.IsHost && NetworkPrefabRegistry.Player)
                foreach (var peer in channel.Runner.ActivePlayers)
                    if (!players.TryGetValue(peer.RawEncoded,out var existing) || !existing || !existing.IsValid)
                    {
                        var player = channel.Runner.Spawn(NetworkPrefabRegistry.PlayerGuid, inputAuthority: peer);
                        if (player) { players[peer.RawEncoded] = player; channel.Runner.SetPlayerObject(peer, player); }
                    }
        }
        void LateUpdate()
        {
            if (!channel.Connected || !rig || !rig.Camera || Time.unscaledTime < nextSend) return;
            nextSend = Time.unscaledTime + .05f;
            var head = rig.Camera.transform;
            var l = left ? left : head; var r = right ? right : head;
            float floor=rig.Origin.transform.position.y;
            stature.Observe(head.position.y-floor,.05f);
            float standing=LocalKeeperBody.Current&&LocalKeeperBody.Current.StandingHeight>0?LocalKeeperBody.Current.StandingHeight:stature.Height>0?stature.Height:1.665f;
            var frame = new KeeperPoseFrame { Actor = channel.LocalActorId, Sequence = ++serial,
                Head = head.position, HeadRotation = head.rotation, FloorY=floor, StandingHeight=standing, LampMode=LighthouseKeepers.Core.KeeperLampControl.Mode, Left = l.position, LeftRotation = l.rotation,
                Right = r.position, RightRotation = r.rotation, LeftPose = leftHand?(byte)leftHand.CurrentPose:leftPose, RightPose = rightHand?(byte)rightHand.CurrentPose:rightPose };
#if UNITY_EDITOR
            if(!XRSettings.isDeviceActive)
            {
                if(!left||!left.gameObject.activeInHierarchy){frame.Left=head.TransformPoint(new Vector3(-.25f,-.35f,.35f));frame.LeftRotation=head.rotation;}
                if(!right||!right.gameObject.activeInHierarchy){frame.Right=head.TransformPoint(new Vector3(.25f,-.35f,.35f));frame.RightRotation=head.rotation;}
            }
#endif
            var ld = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand); var rd = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
            ld.TryGetFeatureValue(CommonUsages.grip,out frame.LeftGrip); ld.TryGetFeatureValue(CommonUsages.trigger,out frame.LeftTrigger);
            rd.TryGetFeatureValue(CommonUsages.grip,out frame.RightGrip); rd.TryGetFeatureValue(CommonUsages.trigger,out frame.RightTrigger);
            channel.SampleToHost(SubmitKind,frame.Encode());
        }
        void Receive(int sender, int kind, byte[] data)
        {
            if (kind != SubmitKind && kind != StateKind) return;
            if (!KeeperPoseFrame.TryDecode(data,out var pose)||pose.StandingHeight<=0) return;
            if (kind == SubmitKind)
            {
                if (!channel.IsHost || !channel.IsActorConnected(sender)) return;
                pose.Actor = sender; // Replace the untrusted payload's identity.
                if (Accept(pose)) channel.SampleBroadcast(StateKind,pose.Encode(),pose.Actor);
            }
            else if (sender == 0 && !channel.IsHost && channel.IsActorConnected(pose.Actor)) Accept(pose);
        }
        bool Accept(KeeperPoseFrame pose)
        {
            if (!poses.TryGetValue(pose.Actor, out var buffer)) poses[pose.Actor] = buffer = new KeeperPoseBuffer();
            return buffer.Add(pose,Time.unscaledTimeAsDouble);
        }
        void Remove(int actor)
        {
            poses.Remove(actor);
            if (players.TryGetValue(actor,out var obj) && obj && channel.IsHost) channel.Runner.Despawn(obj);
            players.Remove(actor);
        }
        void Clear() { poses.Clear(); players.Clear(); serial = 0; if (Active == this) Active = null; }
        void OnDestroy()
        { channel.Received -= Receive; channel.SessionChanged -= Clear; channel.ActorLeft -= Remove; Clear(); }
    }
}
