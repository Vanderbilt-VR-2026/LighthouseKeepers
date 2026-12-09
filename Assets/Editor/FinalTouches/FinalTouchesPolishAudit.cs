using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;

namespace LighthouseKeepers.FinalTouches.Editor
{
    public static class FinalTouchesPolishAudit
    {
        public static void Inspect()
        {
            EditorUtility.audioMasterMute=true;
            EditorSceneManager.OpenScene("Assets/Scenes/Lab/LK_Lab_Environment.unity");
            var text=new StringBuilder();
            foreach(var t in UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsInactive.Include,FindObjectsSortMode.None))
            {
                var name=t.name.ToLowerInvariant();
                if(name.Contains("wrench table")||name.Contains("stair")&&!name.Contains("step")||name.Contains("mains fixture")||name.Contains("code source"))
                {
                    text.AppendLine(t.name+" | "+t.position.ToString("F3")+" | rotation "+t.eulerAngles.ToString("F1"));
                    var r=t.GetComponent<Renderer>();if(r)text.AppendLine("  bounds "+r.bounds);
                    var l=t.GetComponent<Light>();if(l)text.AppendLine("  light enabled="+l.enabled+" intensity="+l.intensity+" range="+l.range+" type="+l.lightmapBakeType);
                }
            }
            var data=Resources.Load<NavMeshData>("HunterNavigation");var nav=NavMesh.AddNavMeshData(data);
            var goals=new[]{new Vector3(0,0,0),new Vector3(0,3.3f,0),new Vector3(0,6.6f,0),new Vector3(0,9.9f,0)};
            NavMesh.SamplePosition(new Vector3(0,0,-7),out var start,1,NavMesh.AllAreas);
            foreach(var goal in goals){NavMesh.SamplePosition(goal,out var end,2,NavMesh.AllAreas);var path=new NavMeshPath();NavMesh.CalculatePath(start.position,end.position,NavMesh.AllAreas,path);text.AppendLine("PATH "+goal+" "+path.status);foreach(var p in path.corners)text.AppendLine(p.ToString("F3"));}
            nav.Remove();
            Directory.CreateDirectory("artifacts/final-touches-polish");File.WriteAllText("artifacts/final-touches-polish/scene-audit.txt",text.ToString());
            Debug.Log("FINAL_TOUCHES_SCENE_AUDIT_DONE");
        }
    }
}
