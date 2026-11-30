using System.IO;
using FiveDaysOfHaze.Core;
using UnityEditor;
using UnityEngine;

namespace FiveDaysOfHaze.Editor
{
    public static class FiveDaysDemoTools
    {
        [MenuItem("Tools/Five Days/Reset Save")]
        public static void ResetSave()
        {
            var path = SaveSystem.DefaultPath;
            if (File.Exists(path))
            {
                File.Delete(path);
            }

            Debug.Log("Five Days save reset: " + path);
        }

        [MenuItem("Tools/Five Days/Show Save Path")]
        public static void ShowSavePath()
        {
            Debug.Log("Five Days save path: " + SaveSystem.DefaultPath);
        }
    }
}
