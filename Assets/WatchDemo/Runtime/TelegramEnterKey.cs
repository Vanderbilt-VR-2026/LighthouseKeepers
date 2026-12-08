using UnityEngine;
using UnityEngine.XR;
using LighthouseKeepers.Gameplay.Interaction;
using LighthouseKeepers.Core;
namespace LighthouseKeepers.WatchDemo
{
    // Physical fingertip press; nearby trigger is a seated/controller fallback.
    // No select/grab handler: pressing this key must not force the pointing hand into a fist.
    public sealed class TelegramEnterKey : MonoBehaviour
    {
        CodeSource source;
        Transform key, keyLabel;
        Vector3 keyHome, keyDown;
        HandRig[] hands=System.Array.Empty<HandRig>();
        readonly bool[] armed=new bool[2], triggerWasDown=new bool[2];
        float nextScan,releaseAt;
        AudioSource audioSource;
        AudioClip click;
        Renderer keyRenderer;MaterialPropertyBlock glow;bool lit;
        public Transform Contact {get;private set;}
        public void Initialize(CodeSource owner,Transform contact,Transform movingKey,Transform label)
        {
            source=owner;Contact=contact;key=movingKey;keyLabel=label;
            if(key){keyHome=key.localPosition;keyDown=key.parent.InverseTransformVector(-Contact.up*.008f);}
            keyRenderer=key?key.GetComponent<Renderer>():null;glow=new MaterialPropertyBlock();
            audioSource=contact.gameObject.AddComponent<AudioSource>();audioSource.playOnAwake=false;audioSource.spatialBlend=1;audioSource.minDistance=.2f;audioSource.maxDistance=3;
            KeeperAudioMix.Route(audioSource,"SFX_World");click=Resources.Load<AudioClip>("S4Audio/bolt-clunk");
        }
        public static bool PressZone(Vector3 point)=>Mathf.Abs(point.x)<.075f&&Mathf.Abs(point.z)<.045f&&point.y>-.018f&&point.y<.016f;
        public void Depress(){releaseAt=Time.unscaledTime+.16f;if(click)audioSource.PlayOneShot(click,.22f);}
        bool ContactSample(int side,Vector3 tip,Vector3 palm,bool pointing,bool trigger)
        {
            var point=Contact.InverseTransformPoint(tip);
            bool nearby=Vector3.Distance(palm,Contact.position)<.17f;
            if(point.y>.04f||Mathf.Abs(point.x)>.11f||Mathf.Abs(point.z)>.09f)armed[side]=true;
            bool press=armed[side]&&pointing&&PressZone(point)||nearby&&trigger&&!triggerWasDown[side];
            triggerWasDown[side]=trigger;
            if(!press||Time.unscaledTime<=releaseAt)return false;
            armed[side]=false;
            if(!source.TryRead())return false;
            Depress();return true;
        }
        void Update()
        {
            if(!Contact||!source)return;
            if(keyRenderer&&lit!=source.NeedsRead){lit=source.NeedsRead;glow.Clear();glow.SetColor("_EmissionColor",lit?new Color(.32f,.19f,.025f):Color.black);keyRenderer.SetPropertyBlock(glow);}
            if(Time.unscaledTime>=nextScan){nextScan=Time.unscaledTime+2;hands=FindObjectsByType<HandRig>(FindObjectsSortMode.None);}
            foreach(var hand in hands) {
                if(!hand||!hand.isActiveAndEnabled||!hand.IndexTip)continue;
                int i=hand.Node==XRNode.LeftHand?0:1;
                var device=InputDevices.GetDeviceAtXRNode(hand.Node);device.TryGetFeatureValue(CommonUsages.triggerButton,out bool trigger);
                if(ContactSample(i,hand.IndexTip.position,hand.TrackedToolContact.position,hand.IsPointing,trigger))hand.Pulse(.18f,.045f);
            }
            float down=Time.unscaledTime<releaseAt?1:0,blend=1-Mathf.Exp(-30*Time.unscaledDeltaTime);
            if(key)key.localPosition=Vector3.Lerp(key.localPosition,keyHome+keyDown*down,blend);
            if(keyLabel)keyLabel.localPosition=Vector3.Lerp(keyLabel.localPosition,Vector3.up*(.002f-.008f*down),blend);
        }
    }
}
