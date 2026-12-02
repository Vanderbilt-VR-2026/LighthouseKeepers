using System;
using UnityEngine;

namespace PosterCapture
{
    public enum ShotKind { Hero, Beacon, Pipe, Generator, Radio, Crew, Verticality, House }
    [Serializable] public sealed class AvatarPose
    {
        public string avatar = "PF_CompanionKeeper";
        public Vector3 position, headEuler, leftHand, rightHand;
        public Vector3 leftEuler = new(90, 0, 0), rightEuler = new(90, 0, 0);
        public string pose = "working", propInHand = "";
    }
    [CreateAssetMenu(menuName = "Lighthouse Keepers/Poster shot")]
    public sealed class PosterShot : ScriptableObject
    {
        public string shotName;
        public string scene = "Assets/Scenes/Lab/LK_Lab_Environment.unity";
        public ShotKind kind;
        public int night = 3, stormStage = 4;
        public float floodLevel = .3f;
        public bool powerState = true;
        public string timeOfDay = "storm night";
        public Vector3 cameraPosition, cameraRotation;
        public float focalLength = 50, fieldOfView = 56, focusDistance = 2, aperture = 3.5f;
        public float postExposureOverride = .4f;
        public bool dofEnabled = true, hideHighlights = true;
        public Vector2Int resolution = new(2560, 1440);
        [Range(1,3)] public int supersample = 2;
        public AvatarPose[] avatarPoses = Array.Empty<AvatarPose>();
        public Vector3 keyPosition, keyTarget, rimPosition;
        public float keyIntensity = 18, rimIntensity = 4;
        public Color keyColor = new(1f, .65f, .34f);
        public string notes;
    }
}
