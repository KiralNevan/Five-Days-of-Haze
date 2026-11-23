using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FiveDaysOfHaze.Editor
{
    /// <summary>
    /// Opens the main Office scene once per Editor session when Unity starts on an empty Untitled scene
    /// (for example after batchmode test runs clear Library/LastSceneManagerSetup.txt).
    /// </summary>
    [InitializeOnLoad]
    public static class DefaultSceneAutoLoader
    {
        private const string DefaultScenePath = "Assets/_Project/Scenes/Office.unity";
        private const string SessionKey = "FiveDaysOfHaze.DefaultSceneChecked";

        static DefaultSceneAutoLoader()
        {
            if (Application.isBatchMode || SessionState.GetBool(SessionKey, false))
            {
                return;
            }

            EditorApplication.delayCall += OpenDefaultSceneIfEmpty;
        }

        private static void OpenDefaultSceneIfEmpty()
        {
            if (Application.isBatchMode || EditorApplication.isPlayingOrWillChangePlaymode)
            {
                return;
            }

            SessionState.SetBool(SessionKey, true);

            if (SceneManager.sceneCount != 1)
            {
                return;
            }

            var active = SceneManager.GetActiveScene();
            if (!string.IsNullOrEmpty(active.path) || active.isDirty)
            {
                return;
            }

            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(DefaultScenePath) == null)
            {
                return;
            }

            EditorSceneManager.OpenScene(DefaultScenePath, OpenSceneMode.Single);
        }
    }
}
