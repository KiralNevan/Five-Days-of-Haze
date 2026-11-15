using System;
using System.Collections.Generic;
using System.Linq;
using FiveDaysOfHaze.Core;
using FiveDaysOfHaze.Documents;
using FiveDaysOfHaze.Gameplay;
using FiveDaysOfHaze.Meters;
using FiveDaysOfHaze.Phone;
using FiveDaysOfHaze.UI;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace FiveDaysOfHaze.Editor
{
    public static class W1SceneSetup
    {
        private const string ScenePath = "Assets/_Project/Scenes/Office.unity";
        private const string SettingsFolder = "Assets/_Project/Settings";
        private const string ConfigFolder = "Assets/_Project/Data/Config";
        private const string DocumentsFolder = "Assets/_Project/Data/Documents";
        private const string CallsFolder = "Assets/_Project/Data/Calls";

        private static readonly string[] TabNames = { "Tab_ALOKASI", "Tab_HOTSPOT", "Tab_REALISASI", "Tab_PENGAJUAN" };
        private static readonly string[] TabLabelNames = { "Tab_Label_ALOKASI", "Tab_Label_HOTSPOT", "Tab_Label_REALISASI", "Tab_Label_PENGAJUAN" };
        private static readonly string[] ChoiceNames = { "Choice_Terima", "Choice_Tolak", "Choice_Laporkan" };

        [MenuItem("Tools/Five Days of Haze/Setup W1 Session")]
        public static void SetupFromMenu()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogError("Exit Play mode before running the W1 setup.");
                return;
            }

            Setup();
            Debug.Log("[W1Setup] Scene wired. Enter Play mode to test.");
        }

        [MenuItem("Tools/Five Days of Haze/Add Crosshair")]
        public static void AddCrosshairToActiveScene()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogError("Exit Play mode before adding the crosshair.");
                return;
            }

            var hudRoot = RequireRoot("HUD_Canvas");
            EnsureCrosshair(hudRoot);

            var scene = SceneManager.GetActiveScene();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[W1Setup] Crosshair added to " + scene.name + ".");
        }

        public static void RunBatch()
        {
            try
            {
                Setup();
                Debug.Log("[W1Setup] Completed");
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                EditorApplication.Exit(1);
            }
        }

        private static void Setup()
        {
            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            var hudRoot = RequireRoot("HUD_Canvas");
            var documentRoot = RequireRoot("Document_Canvas");
            var phoneRoot = RequireRoot("Phone_Canvas");
            var monitorRoot = RequireRoot("Monitor_Canvas");
            var playerRoot = RequireRoot("Player");

            var player = playerRoot.GetComponent<FiveDaysOfHaze.Player.FirstPersonController>();
            if (player == null)
            {
                throw new InvalidOperationException("FirstPersonController is missing on Player.");
            }

            var gameRoot = Ensure<GameRoot>(FindOrCreateRoot("GameRoot"));
            var gameRootSerialized = new SerializedObject(gameRoot);
            SetReference(gameRootSerialized, "meterRules", AssetDatabase.LoadAssetAtPath<MeterRuleCatalog>(ConfigFolder + "/MeterConfig.asset"));
            SetReference(gameRootSerialized, "gameConfig", AssetDatabase.LoadAssetAtPath<GameConfig>(ConfigFolder + "/GameConfig.asset"));
            RequireProperty(gameRootSerialized, "autoStart").boolValue = true;
            RequireProperty(gameRootSerialized, "startDay").intValue = 1;
            gameRootSerialized.ApplyModifiedPropertiesWithoutUndo();

            var hud = Ensure<OfficeHud>(hudRoot.gameObject);
            var hudSerialized = new SerializedObject(hud);
            SetReference(hudSerialized, "dateLabel", FindText(hudRoot, "Date_Label"));
            SetReference(hudSerialized, "timeLabel", FindText(hudRoot, "Time_Label"));
            SetReference(hudSerialized, "objectiveDay", FindText(hudRoot, "Objective_Day"));
            SetReference(hudSerialized, "objectiveText", FindText(hudRoot, "Objective_Text"));
            SetReference(hudSerialized, "corruptionValue", FindText(hudRoot, "Corruption_Value"));
            SetReference(hudSerialized, "suspicionValue", FindText(hudRoot, "Suspicion_Value"));
            SetReference(hudSerialized, "corruptionFill", FindRect(hudRoot, "Corruption_Fill"));
            SetReference(hudSerialized, "suspicionFill", FindRect(hudRoot, "Suspicion_Fill"));
            hudSerialized.ApplyModifiedPropertiesWithoutUndo();

            EnsureCrosshair(hudRoot);

            var documentView = Ensure<DocumentView>(documentRoot.gameObject);
            var documentSerialized = new SerializedObject(documentView);
            SetReference(documentSerialized, "title", FindText(documentRoot, "Doc_Title"));
            SetReference(documentSerialized, "body", FindText(documentRoot, "Doc_Body"));
            SetReference(documentSerialized, "meta1", FindText(documentRoot, "Doc_Meta1"));
            SetReference(documentSerialized, "meta2", FindText(documentRoot, "Doc_Meta2"));
            SetReference(documentSerialized, "foot", FindText(documentRoot, "Doc_Foot"));
            SetReference(documentSerialized, "approveConsequence", FindText(documentRoot, "Btn_Setuju_Consequence"));
            SetReference(documentSerialized, "rejectConsequence", FindText(documentRoot, "Btn_Tolak_Consequence"));
            SetReference(documentSerialized, "approveButton", FindButton(documentRoot, "Btn_Setuju"));
            SetReference(documentSerialized, "rejectButton", FindButton(documentRoot, "Btn_Tolak"));
            SetReference(documentSerialized, "closeButton", FindButton(documentRoot, "Btn_Tutup"));
            documentSerialized.ApplyModifiedPropertiesWithoutUndo();

            var phoneView = Ensure<PhoneView>(phoneRoot.gameObject);
            var phoneSerialized = new SerializedObject(phoneView);
            SetReference(phoneSerialized, "callLabel", FindText(phoneRoot, "Call_Label"));
            SetReference(phoneSerialized, "nameLabel", FindText(phoneRoot, "Call_Name"));
            SetReference(phoneSerialized, "subLabel", FindText(phoneRoot, "Call_Sub"));
            SetReference(phoneSerialized, "timeLabel", FindText(phoneRoot, "Call_Time"));
            SetReference(phoneSerialized, "quoteLabel", FindText(phoneRoot, "Call_Quote"));
            SetArray(phoneSerialized, "choiceButtons", ChoiceNames.Select(name => FindButton(phoneRoot, name)).ToArray());
            SetArray(phoneSerialized, "choiceLabels", ChoiceNames.Select(name => FindText(phoneRoot, name + "_Main")).ToArray());
            SetArray(phoneSerialized, "choiceSubLabels", ChoiceNames.Select(name => FindText(phoneRoot, name + "_Sub")).ToArray());
            SetArray(phoneSerialized, "choiceNumberLabels", ChoiceNames.Select(name => FindText(phoneRoot, name + "_Num")).ToArray());
            phoneSerialized.ApplyModifiedPropertiesWithoutUndo();

            var monitorShell = Ensure<MonitorShell>(monitorRoot.gameObject);
            var monitorSerialized = new SerializedObject(monitorShell);
            SetArray(monitorSerialized, "tabButtons", TabNames.Select(name => FindButton(monitorRoot, name)).ToArray());
            SetArray(monitorSerialized, "tabLabels", TabLabelNames.Select(name => FindText(monitorRoot, name)).ToArray());
            SetReference(monitorSerialized, "contentTitle", FindText(monitorRoot, "Content_Title"));
            SetReference(monitorSerialized, "contentSub", FindText(monitorRoot, "Content_Sub"));
            SetArray(
                monitorSerialized,
                "alokasiPanels",
                new[] { FindDeep(monitorRoot, "Table_Panel"), FindDeep(monitorRoot, "Summary_Panel") }
                    .Where(transform => transform != null)
                    .Select(transform => transform.gameObject)
                    .ToArray());
            monitorSerialized.ApplyModifiedPropertiesWithoutUndo();

            var officeSession = Ensure<OfficeSession>(FindOrCreateRoot("OfficeSession"));
            var sessionSerialized = new SerializedObject(officeSession);
            SetReference(sessionSerialized, "gameRoot", gameRoot);
            SetArray(sessionSerialized, "documents", LoadAll<DocumentDefinition>(DocumentsFolder));
            SetArray(sessionSerialized, "calls", LoadAll<PhoneCallDefinition>(CallsFolder));
            SetReference(sessionSerialized, "hud", hud);
            SetReference(sessionSerialized, "documentView", documentView);
            SetReference(sessionSerialized, "phoneView", phoneView);
            SetReference(sessionSerialized, "monitorShell", monitorShell);
            SetReference(sessionSerialized, "player", player);
            SetReference(sessionSerialized, "documentCanvas", documentRoot.gameObject);
            SetReference(sessionSerialized, "phoneCanvas", phoneRoot.gameObject);
            sessionSerialized.ApplyModifiedPropertiesWithoutUndo();

            ClearPersistentListeners(documentRoot, "Btn_Setuju", "Btn_Tolak");
            ClearPersistentListeners(phoneRoot, ChoiceNames);
            ClearPersistentListeners(monitorRoot, TabNames);

            EnsureVolume();
            EnsureBuildSettings();

            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene))
            {
                throw new InvalidOperationException("Failed to save " + ScenePath);
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("[W1Setup] Documents=" + LoadAll<DocumentDefinition>(DocumentsFolder).Length
                + " Calls=" + LoadAll<PhoneCallDefinition>(CallsFolder).Length
                + " Source=" + scene.name);
        }

        private static void EnsureCrosshair(GameObject hudRoot)
        {
            var existing = FindDeep(hudRoot, "Crosshair");
            GameObject root;
            if (existing != null)
            {
                root = existing.gameObject;
            }
            else
            {
                root = new GameObject("Crosshair", typeof(RectTransform), typeof(CanvasGroup));
                root.transform.SetParent(hudRoot.transform, false);
                root.transform.SetAsLastSibling();
            }

            var rect = (RectTransform)root.transform;
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(10f, 10f);

            var group = Ensure<CanvasGroup>(root);
            group.alpha = 1f;
            group.blocksRaycasts = false;

            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_Project/UI/Office/Circle_Filled.asset");
            var shadow = EnsureCrosshairDot(root.transform, "Crosshair_Shadow", sprite, new Vector2(10f, 10f), new Color(0f, 0f, 0f, 0.4f));
            var dot = EnsureCrosshairDot(root.transform, "Crosshair_Dot", sprite, new Vector2(6f, 6f), new Color(1f, 1f, 1f, 0.95f));
            shadow.SetAsFirstSibling();
            dot.SetAsLastSibling();

            var crosshair = Ensure<Crosshair>(root);
            var serialized = new SerializedObject(crosshair);
            SetReference(serialized, "documentCanvas", RequireRoot("Document_Canvas").gameObject);
            SetReference(serialized, "phoneCanvas", RequireRoot("Phone_Canvas").gameObject);
            SetReference(serialized, "monitorCanvas", RequireRoot("Monitor_Canvas").gameObject);
            SetReference(serialized, "group", group);
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static RectTransform EnsureCrosshairDot(Transform parent, string name, Sprite sprite, Vector2 size, Color color)
        {
            var existing = FindDeep(parent, name);
            GameObject dot;
            if (existing != null)
            {
                dot = existing.gameObject;
            }
            else
            {
                dot = new GameObject(name, typeof(RectTransform), typeof(Image));
                dot.transform.SetParent(parent, false);
            }

            var rect = (RectTransform)dot.transform;
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = size;

            var image = Ensure<Image>(dot);
            image.sprite = sprite;
            image.color = color;
            image.raycastTarget = false;

            return rect;
        }

        private static void EnsureVolume()
        {
            var volumeRoot = RequireRoot("Global_Volume");
            var volume = Ensure<Volume>(volumeRoot);
            volume.isGlobal = true;
            volume.priority = 1f;

            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(SettingsFolder + "/OfficeVolumeProfile.asset");
            if (profile == null)
            {
                throw new InvalidOperationException("OfficeVolumeProfile.asset is missing.");
            }

            if (!profile.TryGet(out ColorAdjustments colorAdjustments))
            {
                colorAdjustments = profile.Add<ColorAdjustments>(true);
            }

            colorAdjustments.contrast.Override(8f);
            colorAdjustments.saturation.Override(-10f);
            colorAdjustments.colorFilter.Override(new Color(0.90f, 0.95f, 1f));

            if (!profile.TryGet(out Tonemapping tonemapping))
            {
                tonemapping = profile.Add<Tonemapping>(true);
            }

            tonemapping.mode.Override(TonemappingMode.ACES);

            if (!profile.TryGet(out Bloom bloom))
            {
                bloom = profile.Add<Bloom>(true);
            }

            bloom.intensity.Override(0.25f);
            bloom.threshold.Override(1.1f);

            if (!profile.TryGet(out Vignette vignette))
            {
                vignette = profile.Add<Vignette>(true);
            }

            vignette.intensity.Override(0.22f);
            vignette.smoothness.Override(0.4f);

            volume.sharedProfile = profile;
            EditorUtility.SetDirty(profile);
            EditorUtility.SetDirty(volume);
        }

        private static void EnsureBuildSettings()
        {
            var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            if (scenes.Any(scene => scene.path == ScenePath))
            {
                return;
            }

            scenes.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }

        private static GameObject RequireRoot(string name)
        {
            var root = FindRoot(name);
            if (root == null)
            {
                throw new InvalidOperationException("Scene root " + name + " is missing.");
            }

            return root;
        }

        private static GameObject FindRoot(string name)
        {
            foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
            {
                if (root.name == name)
                {
                    return root;
                }
            }

            return null;
        }

        private static GameObject FindOrCreateRoot(string name)
        {
            return FindRoot(name) ?? new GameObject(name);
        }

        private static T Ensure<T>(GameObject host) where T : Component
        {
            var component = host.GetComponent<T>();
            return component != null ? component : host.AddComponent<T>();
        }

        private static Transform FindDeep(Transform root, string name)
        {
            if (root.name == name)
            {
                return root;
            }

            for (var i = 0; i < root.childCount; i++)
            {
                var found = FindDeep(root.GetChild(i), name);
                if (found != null)
                {
                    return found;
                }
            }

            return null;
        }

        private static Transform FindDeep(GameObject root, string name)
        {
            return FindDeep(root.transform, name);
        }

        private static Text FindText(Transform root, string name)
        {
            return FindComponent<Text>(root, name);
        }

        private static Text FindText(GameObject root, string name)
        {
            return FindText(root.transform, name);
        }

        private static Button FindButton(Transform root, string name)
        {
            return FindComponent<Button>(root, name);
        }

        private static Button FindButton(GameObject root, string name)
        {
            return FindButton(root.transform, name);
        }

        private static RectTransform FindRect(Transform root, string name)
        {
            return FindComponent<RectTransform>(root, name);
        }

        private static RectTransform FindRect(GameObject root, string name)
        {
            return FindRect(root.transform, name);
        }

        private static T FindComponent<T>(Transform root, string name) where T : Component
        {
            var transform = FindDeep(root, name);
            if (transform == null)
            {
                return null;
            }

            return transform.GetComponent<T>();
        }

        private static T[] LoadAll<T>(string folder) where T : UnityEngine.Object
        {
            var assets = new List<T>();
            foreach (var guid in AssetDatabase.FindAssets("t:" + typeof(T).Name, new[] { folder }))
            {
                var asset = AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guid));
                if (asset != null)
                {
                    assets.Add(asset);
                }
            }

            assets.Sort((left, right) => string.CompareOrdinal(left.name, right.name));
            return assets.ToArray();
        }

        private static void ClearPersistentListeners(Transform root, params string[] names)
        {
            foreach (var name in names)
            {
                var button = FindButton(root, name);
                if (button == null)
                {
                    continue;
                }

                for (var i = button.onClick.GetPersistentEventCount() - 1; i >= 0; i--)
                {
                    UnityEventTools.RemovePersistentListener(button.onClick, i);
                    EditorUtility.SetDirty(button);
                }
            }
        }

        private static void ClearPersistentListeners(GameObject root, params string[] names)
        {
            ClearPersistentListeners(root.transform, names);
        }

        private static SerializedProperty RequireProperty(SerializedObject serialized, string name)
        {
            var property = serialized.FindProperty(name);
            if (property == null)
            {
                throw new InvalidOperationException("Missing serialized field " + name + " on " + serialized.targetObject.GetType().Name);
            }

            return property;
        }

        private static void SetReference(SerializedObject serialized, string name, UnityEngine.Object value)
        {
            RequireProperty(serialized, name).objectReferenceValue = value;
        }

        private static void SetArray<T>(SerializedObject serialized, string name, T[] values) where T : UnityEngine.Object
        {
            var property = RequireProperty(serialized, name);
            property.arraySize = values != null ? values.Length : 0;
            for (var i = 0; i < property.arraySize; i++)
            {
                property.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            }
        }
    }
}
