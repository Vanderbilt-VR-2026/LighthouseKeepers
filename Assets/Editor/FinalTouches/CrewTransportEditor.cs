#if UNITY_EDITOR
using UnityEditor;using UnityEditor.SceneManagement;
namespace LighthouseKeepers.Editor
{
    // Explicit local verification entry only. Never launches an Android player.
    public static class CrewTransportEditor
    {
        public static void OpenLobby(){EditorUtility.audioMasterMute=true;UnityEngine.Application.runInBackground=true;
            EditorSceneManager.OpenScene("Assets/_LighthouseKeepers/Scenes/Development/LK_NetworkLobby.unity");
            EditorApplication.delayCall+=()=>{EditorUtility.audioMasterMute=true;EditorApplication.isPlaying=true;};}
    }
}
#endif
