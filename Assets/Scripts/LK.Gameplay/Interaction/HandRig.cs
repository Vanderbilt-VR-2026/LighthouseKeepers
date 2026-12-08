using System;
using UnityEngine;
using UnityEngine.XR;
using UnityEngine.Rendering;
using Unity.XR.CoreUtils;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Readers;

namespace LighthouseKeepers.Gameplay.Interaction
{
    // Pose payloads are baked by author_hands.py; no Animator or vendor hand-tracking package.
    [DefaultExecutionOrder(-110)]
    public sealed class HandRig : MonoBehaviour
    {
        [Serializable] public sealed class Bone { public string name; public int parent; public Vector3 position; }
        [Serializable] public sealed class Pose { public string name; public Quaternion[] rotations; }
        [Serializable] public sealed class Model
        {
            public Bone[] bones; public Vector3[] vertices, normals; public int[] triangles, boneIndices;
            public float[] boneWeights; public Pose[] poses;
        }
        [SerializeField] TextAsset model;
        [SerializeField] Material gloveMaterial;
        [SerializeField] XRNode hand = XRNode.LeftHand;
        [SerializeField, Range(.06f, .09f)] float blendSeconds = .075f;
        [SerializeField] int actorId;
        [SerializeField, Tooltip("Fallback aim-to-grip pitch in degrees, used only without a tracked grip pose.")]
        float fallbackGripPitch = -60f;
        [SerializeField, Range(0,90), Tooltip("Mesh +Z finger axis to Touch Plus grip frame, in degrees. Combined with measured -60 degree grip/aim pitch, fingers slope 15 degrees down.")]
        float meshToGripPitch = 75f;
        [SerializeField, Range(0,90), Tooltip("Mirrored visual palm roll about the grip axis; tracked controller and interactors are unchanged.")]
        float palmRoll = 65f;
        Transform trackingSpace;
        Quaternion measuredGripCorrection = Quaternion.identity;
        bool hasGripMeasurement;
        public Quaternion VisualRotation => visual ? visual.localRotation : Quaternion.identity;
        Transform[] bones;
        Model data;
        Mesh mesh;
        Material ownedMaterial;
        Transform visual, constrainedGrip;
        Vector3 constrainedPoint = new Vector3(0, -.018f, .025f);
        // Centre of the space inside the authored WrapGrip fingers, not the palm surface.
        public static readonly Vector3 ToolGripPoint = new Vector3(0, -.048f, .055f);
        // Measured against the actual skinned glove, for the 44 mm pump handle
        // and 29 mm round wheel rim. These are inside the fingers, not the palm.
        public static readonly Vector3 PumpGripPoint = new(0,-.06605f,.05335f);
        public static readonly Vector3 WheelGripPoint = new(0,-.06371f,.05289f);
        static readonly float[] PumpAngles={75.51f,0,-30,10,51.43f,55,10,61.54f,55,10.09f,53.08f,55,87.70f,109.64f,55};
        static readonly float[] WheelAngles={67.20f,0,-30,10.22f,63.14f,55,17.13f,65,55,10.44f,65,55,75.61f,65.01f,55.20f};
        XRDirectInteractor direct;
        HandPose? selectedPose;
        UnityEngine.Object poseOwner;
        float gripBlend, triggerBlend;
        readonly Quaternion[] blendStart = new Quaternion[26];
        float poseTime;
        readonly AnalogButtonState gripButton = new AnalogButtonState(), triggerButton = new AnalogButtonState();
        
        public int ActorId { get => actorId; set => actorId = value; }
        public XRNode Node => hand;
        public Transform IndexTip => bones != null ? bones[10] : null;
        public HandPose CurrentPose => selectedPose ?? HandPose.Open;
        public bool IsPointing => !selectedPose.HasValue && gripBlend > .5f && triggerBlend < .4f;
        // Contact uses the visible joints, so an open palm, fist or fingertip all work.
        public bool Touches(Transform space, Bounds volume)
        {
            if (bones == null || !space) return false;
            foreach (var joint in bones)
                if (joint && volume.Contains(space.InverseTransformPoint(joint.position))) return true;
            return false;
        }
        public static float FreeFingerCurl(int bone, float grip, float trigger)
            => Mathf.Clamp01(bone >= 2 && bone <= 10 ? trigger : grip);
        public XRDirectInteractor Direct => direct;
        public UnityEngine.Pose TrackedToolContact
        {
            get {
                var rotation=transform.rotation*NaturalVisualRotation();
                var wrist=data!=null?data.bones[0].position:Vector3.zero;
                var origin=transform.TransformPoint(wrist)-rotation*wrist;
                return new UnityEngine.Pose(origin+rotation*ToolGripPoint,rotation);
            }
        }
        Quaternion NaturalVisualRotation()
        {
            var device=InputDevices.GetDeviceAtXRNode(hand);
            bool tracked=trackingSpace&&device.TryGetFeatureValue(CommonUsages.isTracked,out bool valid)&&valid&&device.TryGetFeatureValue(CommonUsages.deviceRotation,out _);
            var correction=Quaternion.Euler(fallbackGripPitch,0,0);
            if(tracked){device.TryGetFeatureValue(CommonUsages.deviceRotation,out Quaternion q);correction=Quaternion.Inverse(transform.rotation)*trackingSpace.rotation*q;}
            return correction*Quaternion.Euler(meshToGripPitch,0,0)*Quaternion.Euler(0,0,hand==XRNode.LeftHand?palmRoll:-palmRoll);
        }

        void Awake()
        {
            if (!model) { Debug.LogError("Hand rig has no baked mesh/pose payload.", this); enabled = false; return; }
            var origin = GetComponentInParent<XROrigin>();
            if (origin && origin.CameraFloorOffsetObject) trackingSpace = origin.CameraFloorOffsetObject.transform;
            data = JsonUtility.FromJson<Model>(model.text);
            if (data.bones.Length != 26 || data.poses.Length != 4) throw new InvalidOperationException("Expected OpenXR 26 joints and four baked poses.");
            visual = transform.Find("Skinned glove");
            if (!visual) { visual = new GameObject("Skinned glove").transform; visual.SetParent(transform, false); }
            bones = new Transform[26];
            var bind = new Matrix4x4[26];
            for (int i = 0; i < bones.Length; i++)
            {
                var parent = data.bones[i].parent < 0 ? visual : bones[data.bones[i].parent];
                bones[i] = parent.Find(data.bones[i].name);
                if (!bones[i]) { bones[i] = new GameObject(data.bones[i].name).transform; bones[i].SetParent(parent, false); }
                bones[i].localPosition = data.bones[i].position;
                bind[i] = bones[i].worldToLocalMatrix * visual.localToWorldMatrix;
                blendStart[i] = Quaternion.identity;
            }
            var weights = new BoneWeight[data.vertices.Length];
            for (int i = 0; i < weights.Length; i++) weights[i] = new BoneWeight
            { boneIndex0 = data.boneIndices[i * 2], boneIndex1 = data.boneIndices[i * 2 + 1], weight0 = data.boneWeights[i], weight1 = 1 - data.boneWeights[i] };
            mesh = new Mesh { name = "Glove / 26 joint skin", vertices = data.vertices, normals = data.normals,
                triangles = data.triangles, boneWeights = weights, bindposes = bind };
            mesh.RecalculateBounds();
            var skin = visual.gameObject.AddComponent<SkinnedMeshRenderer>();
            skin.sharedMesh = mesh; skin.bones = bones; skin.rootBone = bones[0];
            skin.localBounds = new Bounds(new Vector3(0, -.035f, .025f), new Vector3(.3f, .3f, .3f));
            skin.shadowCastingMode = ShadowCastingMode.Off;
            // The restored shell has overbright baked probes (measured irradiance >170 at House).
            // Keep the skin Lit by ambient/realtime lights without clipping it to white near fixtures.
            skin.lightProbeUsage = LightProbeUsage.Off;
            if (!gloveMaterial)
            {
                ownedMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                ownedMaterial.SetColor("_BaseColor", new Color(198f/255, 142f/255, 106f/255));
                ownedMaterial.SetFloat("_Smoothness", .22f); gloveMaterial = ownedMaterial;
            }
            skin.sharedMaterial = gloveMaterial;
            ConfigureInteractor();
            LogVisualDiagnostics("awake");
        }
        [System.Diagnostics.Conditional("DEVELOPMENT_BUILD"), System.Diagnostics.Conditional("UNITY_EDITOR")]
        public void LogVisualDiagnostics(string phase)
        {
            var device = InputDevices.GetDeviceAtXRNode(hand);
            device.TryGetFeatureValue(CommonUsages.deviceRotation, out Quaternion grip);
            device.TryGetFeatureValue(CommonUsages.isTracked, out bool tracked);
            Debug.Log($"HAND_DIAG {phase} {hand} device={device.name} tracked={tracked} grip={grip.eulerAngles} controllerLocal={transform.parent.localEulerAngles} gripCorrection={measuredGripCorrection.eulerAngles} measured={hasGripMeasurement} rootLocal={transform.localEulerAngles} visualLocal={(visual ? visual.localEulerAngles : Vector3.zero)} fingerInController={(visual ? visual.localRotation * Vector3.forward : Vector3.zero)} pipeline={GraphicsSettings.currentRenderPipeline} graphics={SystemInfo.graphicsDeviceType}");
            var skin = visual ? visual.GetComponent<SkinnedMeshRenderer>() : null;
            if (skin)
            {
                Debug.Log($"HAND_LIGHT {phase} {hand} probeUsage={skin.lightProbeUsage} center={skin.bounds.center}");
            }
            foreach (var r in transform.parent.GetComponentsInChildren<Renderer>(true))
                foreach (var m in r.sharedMaterials)
                    Debug.Log($"HAND_DIAG {hand} renderer={r.name} type={r.GetType().Name} enabled={r.enabled} active={r.gameObject.activeInHierarchy} material={(m ? m.name : "NULL")} shader={(m && m.shader ? m.shader.name : "NULL")} supported={(m && m.shader && m.shader.isSupported)} base={(m && m.HasProperty("_BaseColor") ? m.GetColor("_BaseColor").ToString("F3") : "none")} color={(m && m.HasProperty("_Color") ? m.GetColor("_Color").ToString("F3") : "none")} propertyBlock={r.HasPropertyBlock()} keywords={(m ? string.Join(",", m.shaderKeywords) : "none")}");
        }
#if DEVELOPMENT_BUILD || UNITY_EDITOR
        bool loggedTracked;
        System.Collections.IEnumerator Start()
        {
            yield return new WaitForSeconds(1.5f);
            LogVisualDiagnostics("settled");
        }
#endif
        void ConfigureInteractor()
        {
            // The trigger follows tracking, while only the skinned visual follows a constrained handle.
            var go = new GameObject("Palm direct grab"); go.SetActive(false); go.transform.SetParent(transform, false);
            go.transform.localPosition = new Vector3(0, -.018f, .025f);
            var sphere = go.AddComponent<SphereCollider>(); sphere.radius = .08f; sphere.isTrigger = true;
            var body = go.AddComponent<Rigidbody>(); body.isKinematic = true; body.useGravity = false;
            direct = go.AddComponent<XRDirectInteractor>();
            direct.handedness = hand == XRNode.LeftHand ? InteractorHandedness.Left : InteractorHandedness.Right;
            direct.selectActionTrigger = XRBaseInputInteractor.InputTriggerType.StateChange;
            direct.selectInput = new XRInputButtonReader("Physical grip", inputSourceMode: XRInputButtonReader.InputSourceMode.ManualValue);
            direct.activateInput = new XRInputButtonReader("Physical trigger", inputSourceMode: XRInputButtonReader.InputSourceMode.ManualValue);
            direct.selectEntered.AddListener(Selected); direct.selectExited.AddListener(Released);
            go.SetActive(true);
        }
        void Update()
        {
            var device = InputDevices.GetDeviceAtXRNode(hand);
            bool tracked = device.TryGetFeatureValue(CommonUsages.isTracked, out bool isTracked) && isTracked;
#if DEVELOPMENT_BUILD || UNITY_EDITOR
            if (tracked && !loggedTracked) { loggedTracked = true; LogVisualDiagnostics("first-tracked"); }
#endif
            device.TryGetFeatureValue(CommonUsages.grip, out float g);
            device.TryGetFeatureValue(CommonUsages.trigger, out float t);
            g = tracked ? Mathf.Clamp01(g) : 0; t = tracked ? Mathf.Clamp01(t) : 0;
            WriteButton(direct.selectInput, gripButton, g);
            WriteButton(direct.activateInput, triggerButton, t);
            // Exponential response has 90% settling in the requested 75ms, independent of refresh rate.
            float blend = 1 - Mathf.Exp(-2.303f * Time.unscaledDeltaTime / blendSeconds);
            gripBlend = Mathf.Lerp(gripBlend, g, blend); triggerBlend = Mathf.Lerp(triggerBlend, t, blend);
            if (selectedPose.HasValue && !poseOwner) ClearPose();
            RenderFingerPose();
        }
        void RenderFingerPose()
        {
            poseTime += Time.unscaledDeltaTime;
            float eased = Mathf.SmoothStep(0, 1, Mathf.Clamp01(poseTime / blendSeconds));
            for (int i = 0; i < bones.Length; i++)
            {
                Quaternion rotation;
                if (selectedPose.HasValue)
                    rotation = Quaternion.Slerp(blendStart[i], PoseRotation(selectedPose.Value, i), eased);
                else
                {
                    // Grip curls the three outer fingers. Index and thumb follow trigger,
                    // leaving a useful pointing gesture until both controls are squeezed.
                    var closed = i >= 2 && i <= 10
                        ? Quaternion.Slerp(data.poses[3].rotations[i], data.poses[1].rotations[i], gripBlend)
                        : data.poses[1].rotations[i];
                    rotation = Quaternion.Slerp(data.poses[0].rotations[i], closed, FreeFingerCurl(i,gripBlend,triggerBlend));
                    rotation = Quaternion.Slerp(blendStart[i], rotation, eased);
                }
                bones[i].localRotation = rotation;
            }
        }
        static void WriteButton(XRInputButtonReader reader, AnalogButtonState state, float value)
        {
            state.Update(value, Time.frameCount);
            reader.manualValue = value; reader.manualPerformed = state.Pressed;
            reader.manualFramePerformed = state.PressedFrame; reader.manualFrameCompleted = state.ReleasedFrame;
        }
        // Fitted to the radio case; the wrist and the accepted wrench pose stay unchanged.
        public static Quaternion RadioFingerRotation(int index)
        {
            if(index==2)return Quaternion.Euler(90,0,0);
            if(index==3)return Quaternion.Euler(0,0,0);
            if(index==4)return Quaternion.Euler(-30,0,0);
            int finger=index>=21?21:index>=16?16:index>=11?11:index>=6?6:-1;
            if(finger<0)return Quaternion.identity;
            var angles=finger==6?new Vector3(60,40,50):finger==11?new Vector3(55,60,50):finger==16?new Vector3(60,40,60):new Vector3(35,45,20);
            int joint=index-finger;
            return Quaternion.Euler(joint==1?angles.x:joint==2?angles.y:joint==3?angles.z:0,0,0);
        }
        public static Quaternion RoundHandleFingerRotation(int index,bool wheel,bool left)
        {
            var angles=wheel?WheelAngles:PumpAngles;
            // Oppose the thumb across the handle, instead of leaving it sticking
            // out along the bar. Mirror only yaw/roll for the left glove.
            if(index==2){float side=left?-1:1;return Quaternion.AngleAxis((wheel?57.59f:59.36f)*side,Vector3.forward)*Quaternion.AngleAxis((wheel?9.82f:10.01f)*side,Vector3.up)*Quaternion.AngleAxis(wheel?65.09f:75.91f,Vector3.right);}
            if(index==3)return Quaternion.Euler(-15,0,0);
            if(index==4)return Quaternion.Euler(wheel?34.11f:29.77f,0,0);
            if(index>=6){int finger=(index-6)/5,joint=(index-6)%5;if(finger<4&&joint>=1&&joint<=3)return Quaternion.Euler(angles[3+finger*3+joint-1],0,0);}
            return Quaternion.identity;
        }
        Quaternion PoseRotation(HandPose pose,int index) => pose==HandPose.RadioGrip?RadioFingerRotation(index):pose==HandPose.PumpHandle||pose==HandPose.WheelGrip?RoundHandleFingerRotation(index,pose==HandPose.WheelGrip,hand==XRNode.LeftHand):data.poses[(int)pose].rotations[index];
        void LateUpdate()
        {
            if (!visual) return;
            if (constrainedGrip) visual.SetPositionAndRotation(constrainedGrip.position - constrainedGrip.rotation * constrainedPoint, constrainedGrip.rotation);
            else
            {
                var device = InputDevices.GetDeviceAtXRNode(hand);
                hasGripMeasurement = trackingSpace && device.TryGetFeatureValue(CommonUsages.isTracked, out bool tracked) && tracked
                    && device.TryGetFeatureValue(CommonUsages.deviceRotation, out _);
                if (hasGripMeasurement)
                {
                    device.TryGetFeatureValue(CommonUsages.deviceRotation, out Quaternion gripRotation);
                    // Starter Assets tracks pointer/aim. Convert the actual OpenXR grip into the
                    // visual parent's coordinates; never rotate the tracked controller or its rays.
                    measuredGripCorrection = Quaternion.Inverse(transform.rotation) * trackingSpace.rotation * gripRotation;
                }
                else measuredGripCorrection = Quaternion.Euler(fallbackGripPitch,0,0);
                // The baked fingers extend along +Z, not the grip frame's handle axis.
                // Apply this pitch before mirrored palm roll so both finger axes slope down.
                visual.localRotation = measuredGripCorrection * Quaternion.Euler(meshToGripPitch,0,0)
                    * Quaternion.Euler(0,0,hand == XRNode.LeftHand ? palmRoll : -palmRoll);
                // Rotate around the baked wrist, keeping it attached to the same tracking anchor.
                Vector3 wrist = data.bones[0].position;
                visual.localPosition = wrist - visual.localRotation * wrist;
            }
        }
        void Selected(SelectEnterEventArgs args)
        {
            var target = args.interactableObject.transform.GetComponent<IHandPoseTarget>();
            SetPose(target?.RequiredPose ?? HandPose.WrapGrip, args.interactableObject.transform);
        }
        void Released(SelectExitEventArgs args) { ClearPose(); }
        public void SetPose(HandPose pose, UnityEngine.Object owner, Transform grip = null)
        { Capture(); selectedPose = pose; poseOwner = owner; SetConstrainedGrip(grip); }
        public void SetConstrainedGrip(Transform grip) { constrainedGrip = grip; constrainedPoint = new Vector3(0, -.018f, .025f); }
        public void SetToolGrip(Transform grip, Vector3 localContact) { constrainedGrip = grip; constrainedPoint = localContact; }
        public void ClearPose() { Capture(); selectedPose = null; poseOwner = null; constrainedGrip = null; }
        void Capture() { if (bones != null) for (int i = 0; i < bones.Length; i++) blendStart[i] = bones[i].localRotation; poseTime = 0; }
        public void Pulse(float amplitude, float seconds)
        { var device = InputDevices.GetDeviceAtXRNode(hand); if (device.TryGetHapticCapabilities(out var h) && h.supportsImpulse) device.SendHapticImpulse(0, amplitude, seconds); }
        void OnDisable() { if (direct) { WriteButton(direct.selectInput, gripButton, 0); WriteButton(direct.activateInput, triggerButton, 0); direct.enabled = false; } ClearPose(); }
        void OnEnable() { if (direct) direct.enabled = true; }
        void OnDestroy() { if (mesh) Destroy(mesh); if (ownedMaterial) Destroy(ownedMaterial); }
    }
}
