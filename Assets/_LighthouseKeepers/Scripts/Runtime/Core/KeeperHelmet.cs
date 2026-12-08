using UnityEngine;
using UnityEngine.Rendering;
namespace LighthouseKeepers.Core
{
    // Cosmetic housing only. KeeperHeadlamps owns the existing two pooled beams.
    public sealed class KeeperHelmet : MonoBehaviour
    {
        public static readonly Vector3 LensOffset=new(0,.124f,.177f);
        Renderer lens;
        Material glass;
        MaterialPropertyBlock block;
        public bool Lit {get;private set;}
        public int Actor {get;set;}
        public Vector3 LensPosition=>transform.TransformPoint(LensOffset);
        public Renderer Lens=>lens;
        public static KeeperHelmet Create(Transform parent,Vector3 eyes,Quaternion rotation)
        {
            var asset=Resources.Load<GameObject>("FinalTouches/KeeperHardhat");
            if(!asset)return null;
            var root=new GameObject("Keeper hardhat and working lamp");root.transform.SetParent(parent,false);
            root.transform.SetLocalPositionAndRotation(eyes,rotation);
            var helmet=root.AddComponent<KeeperHelmet>();helmet.block=new MaterialPropertyBlock();var model=Instantiate(asset,root.transform);
            helmet.glass=new Material(Shader.Find("Universal Render Pipeline/Unlit")){name="Helmet reflector lens"};
            foreach(var r in model.GetComponentsInChildren<MeshRenderer>())
            {
                if(r.name=="HelmetLens"){helmet.lens=r;r.sharedMaterial=helmet.glass;}
                else {
                    var materials=r.sharedMaterials;
                    for(int i=0;i<materials.Length;i++) {
                        string name=materials[i].name;
                        materials[i]=Resources.Load<Material>(name.StartsWith("Enamel")?"FinalTouches/PumpEnamelMat":name.StartsWith("Brass")?"FinalTouches/PumpBrassMat":"VisualMaterials/Iron");
                    }
                    r.sharedMaterials=materials;
                }
                r.shadowCastingMode=ShadowCastingMode.Off;r.lightProbeUsage=LightProbeUsage.Off;
            }
            helmet.SetLit(false);return helmet;
        }
        public void SetLit(bool value)
        {
            Lit=value;if(!lens)return;
            block.SetColor("_BaseColor",value?new Color(1,.88f,.60f):new Color(.025f,.033f,.031f));
            lens.SetPropertyBlock(block);
        }
        void OnDestroy(){if(glass){if(Application.isPlaying)Destroy(glass);else DestroyImmediate(glass);}}
    }
}
