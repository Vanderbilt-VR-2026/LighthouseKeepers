using System;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;

namespace PosterCapture.Tests
{
    public class PosterCaptureSafetyTests
    {
        [SetUp] public void MuteEditor()=>EditorUtility.audioMasterMute=true;

        [Test]
        public void CaptureQualityIsSeparateAndExcludedFromAndroid()
        {
            var quality=new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/QualitySettings.asset")[0]);
            var levels=quality.FindProperty("m_QualitySettings");int capture=-1;
            for(int n=0;n<levels.arraySize;n++)if(levels.GetArrayElementAtIndex(n).FindPropertyRelative("name").stringValue=="PosterCapture")capture=n;
            Assert.That(capture,Is.GreaterThanOrEqualTo(0));
            var level=levels.GetArrayElementAtIndex(capture);
            var excluded=level.FindPropertyRelative("excludedTargetPlatforms");
            Assert.IsTrue(Enumerable.Range(0,excluded.arraySize).Any(i=>excluded.GetArrayElementAtIndex(i).stringValue=="Android"));
            var defaults=quality.FindProperty("m_PerPlatformDefaultQuality");
            for(int n=0;n<defaults.arraySize;n++)
            {
                var entry=defaults.GetArrayElementAtIndex(n);
                if(entry.FindPropertyRelative("first").stringValue=="Android")Assert.That(entry.FindPropertyRelative("second").intValue,Is.Not.EqualTo(capture));
            }
            Assert.AreSame(PosterAssets.Pipeline,level.FindPropertyRelative("customRenderPipeline").objectReferenceValue);
            Assert.AreNotSame(PosterAssets.Pipeline,AssetDatabase.LoadAssetAtPath<Object>("Assets/_LighthouseKeepers/Settings/RenderPipeline/QuestPipeline.asset"));
            Assert.IsTrue(PosterAssets.Pipeline.supportsHDR);
            Assert.AreEqual(8,PosterAssets.Pipeline.msaaSampleCount);
        }

        [Test]
        public void ExceptionRestoresQualityLightsMaterialsTransformsAndTime()
        {
            Assert.IsFalse(Application.isPlaying);
            var cube=GameObject.CreatePrimitive(PrimitiveType.Cube);cube.name="wet floor restoration fixture";
            var material=new Material(Shader.Find("Universal Render Pipeline/Lit"));material.color=new Color(.35f,.45f,.55f);material.SetFloat("_Smoothness",.2f);
            var renderer=cube.GetComponent<Renderer>();renderer.sharedMaterial=material;
            var lamp=new GameObject("restoration test light").AddComponent<Light>();lamp.enabled=true;
            int quality=QualitySettings.GetQualityLevel();var pipeline=QualitySettings.renderPipeline;float scale=Time.timeScale;
            var color=material.color;var position=cube.transform.position;bool fog=RenderSettings.fog;float ambient=RenderSettings.ambientIntensity;
            var shot=ScriptableObject.CreateInstance<PosterShot>();shot.kind=ShotKind.Pipe;
            try
            {
                Assert.Throws<InvalidOperationException>(()=>
                {
                    using(var capture=new PosterCaptureSession(shot))
                    {
                        capture.WetMaterials();capture.Move(cube.transform,Vector3.one*8,Quaternion.Euler(20,30,40));
                        Assert.IsFalse(lamp.enabled);Assert.AreNotSame(material,renderer.sharedMaterial);
                        Assert.AreEqual(0,Time.timeScale);
                        throw new InvalidOperationException("deliberate interrupted capture");
                    }
                });
                Assert.AreEqual(quality,QualitySettings.GetQualityLevel());Assert.AreSame(pipeline,QualitySettings.renderPipeline);
                Assert.AreEqual(scale,Time.timeScale);Assert.IsTrue(lamp.enabled);Assert.AreSame(material,renderer.sharedMaterial);
                Assert.AreEqual(color,material.color);Assert.AreEqual(.2f,material.GetFloat("_Smoothness"));Assert.AreEqual(position,cube.transform.position);
                Assert.AreEqual(fog,RenderSettings.fog);Assert.AreEqual(ambient,RenderSettings.ambientIntensity);
                Assert.IsNull(GameObject.Find("[EDITOR ONLY] Poster capture session"));
                int captureLevel=Array.IndexOf(QualitySettings.names,"PosterCapture");
                QualitySettings.SetQualityLevel(captureLevel,false);Assert.AreSame(PosterAssets.Pipeline,QualitySettings.renderPipeline);
            }
            finally
            {
                PosterCaptureSession.RestoreActive();QualitySettings.SetQualityLevel(quality,false);QualitySettings.renderPipeline=pipeline;
                Object.DestroyImmediate(shot);Object.DestroyImmediate(cube);Object.DestroyImmediate(lamp.gameObject);Object.DestroyImmediate(material);
            }
        }
    }
}
