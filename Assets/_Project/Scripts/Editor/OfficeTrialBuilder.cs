using System;
using FiveDaysOfHaze.Player;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace FiveDaysOfHaze.Editor
{
    public static class OfficeTrialBuilder
    {
        private const string UiFolder = "Assets/_Project/UI/Office";
        private const string ScenePath = "Assets/_Project/Scenes/Office.unity";

        private sealed class HudRefs
        {
            public GameObject Prompt;
            public Text PromptText;
        }

        [MenuItem("Tools/Five Days of Haze/Build Office Trial")]
        public static void Build()
        {
            Scene scene = SceneManager.GetActiveScene();
            if (scene.name != "Office")
            {
                Debug.LogError("Office scene is not active.");
                return;
            }

            EnsureUiFolder();

            Sprite panel = CreateRoundedPanel("Panel_Rounded", 64, 64, 16f, new Vector4(20, 20, 20, 20), false);
            Sprite panelSmall = CreateRoundedPanel("Panel_Small", 32, 32, 6f, new Vector4(8, 8, 8, 8), false);
            Sprite outline = CreateRoundedPanel("Panel_Outline", 64, 64, 16f, new Vector4(20, 20, 20, 20), true);
            Sprite bar = CreateBar("Bar_Rounded", 32, 8, 4f, new Vector4(6, 0, 6, 0));
            Sprite circle = CreateCircle("Circle_Filled", 32, 15.5f);
            Sprite diamond = CreateDiamond("Diamond_Filled", 32, 14f);
            Sprite calendar = CreateCalendar("Icon_Calendar", 64);
            Sprite clock = CreateClock("Icon_Clock", 64);
            Sprite money = CreateMoney("Icon_Money", 64);
            Sprite mouse = CreateMouse("Icon_Mouse", 64);

            Font semiBold = AssetDatabase.LoadAssetAtPath<Font>("Assets/_Project/UI/Fonts/Barlow-SemiBold.ttf");
            Font regular = AssetDatabase.LoadAssetAtPath<Font>("Assets/_Project/UI/Fonts/Barlow-Regular.ttf");
            if (semiBold == null)
            {
                semiBold = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            }
            if (regular == null)
            {
                regular = semiBold;
            }

            HudRefs hud = BuildHud(panel, panelSmall, outline, bar, circle, diamond, calendar, clock, money, mouse, semiBold, regular);
            BuildMonitorWorldUi(panelSmall, circle, semiBold, regular);
            GameObject player = BuildPlayer(hud, semiBold, regular);
            WireOverlayButtons(player.GetComponent<FirstPersonController>());

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            Selection.activeGameObject = player;
            Debug.Log("Office trial UI and player built.");
        }

        private static HudRefs BuildHud(Sprite panel, Sprite panelSmall, Sprite outline, Sprite bar, Sprite circle, Sprite diamond, Sprite calendar, Sprite clock, Sprite money, Sprite mouse, Font semiBold, Font regular)
        {
            GameObject hud = GameObject.Find("HUD_Canvas");
            if (hud == null)
            {
                throw new InvalidOperationException("HUD_Canvas not found.");
            }
            for (int i = hud.transform.childCount - 1; i >= 0; i--)
            {
                UnityEngine.Object.DestroyImmediate(hud.transform.GetChild(i).gameObject);
            }

            Transform root = hud.transform;
            Color panelColor = new Color(0.055f, 0.065f, 0.078f, 0.88f);
            Color textColor = new Color(0.96f, 0.96f, 0.96f);
            Color secondary = new Color(0.62f, 0.65f, 0.70f);
            Color muted = new Color(0.42f, 0.45f, 0.50f);
            Color accent = new Color(0.95f, 0.77f, 0.06f);
            Color red = new Color(0.94f, 0.27f, 0.27f);
            Color amber = new Color(0.96f, 0.62f, 0.04f);
            Color track = new Color(0.16f, 0.18f, 0.21f, 0.95f);

            GameObject datePanel = CreatePanel(root, "Date_Time_Panel", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(24f, -24f), new Vector2(380f, 58f), panelColor, true, panel, outline);
            CreateImage(datePanel.transform, "Calendar_Icon", new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(16f, 0f), new Vector2(24f, 24f), calendar, textColor);
            CreateText(datePanel.transform, "Date_Label", new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(50f, 0f), new Vector2(210f, 28f), "Senin, 14 Juli 2025", 18, semiBold, textColor, TextAnchor.MiddleLeft);
            CreateSolid(datePanel.transform, "Date_Divider", new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(274f, 0f), new Vector2(1f, 30f), new Color(1f, 1f, 1f, 0.14f));
            CreateImage(datePanel.transform, "Clock_Icon", new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(286f, 0f), new Vector2(22f, 22f), clock, textColor);
            CreateText(datePanel.transform, "Time_Label", new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(314f, 0f), new Vector2(52f, 28f), "09:15", 18, semiBold, textColor, TextAnchor.MiddleLeft);

            GameObject objective = CreatePanel(root, "Objective_Panel", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(24f, -94f), new Vector2(420f, 100f), panelColor, true, panel, outline);
            CreateText(objective.transform, "Objective_Title", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(18f, -12f), new Vector2(300f, 20f), "Tujuan Hari Ini:", 13, semiBold, secondary, TextAnchor.MiddleLeft);
            CreateImage(objective.transform, "Objective_Diamond", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(18f, -46f), new Vector2(14f, 14f), diamond, accent);
            Text objectiveText = CreateText(objective.transform, "Objective_Text", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(42f, -32f), new Vector2(360f, 38f), "Alokasikan anggaran penanganan Karhutla.", 16, regular, textColor, TextAnchor.UpperLeft);
            objectiveText.horizontalOverflow = HorizontalWrapMode.Wrap;
            CreateText(objective.transform, "Objective_Day", new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(18f, 14f), new Vector2(240f, 14f), "HARI 1 DARI 5", 9, semiBold, muted, TextAnchor.MiddleLeft);

            GameObject corruptionPanel = CreatePanel(root, "Corruption_Panel", new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-24f, -24f), new Vector2(320f, 68f), panelColor, true, panel, outline);
            CreateText(corruptionPanel.transform, "Corruption_Title", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(16f, -10f), new Vector2(220f, 20f), "Meteran Korupsi", 13, semiBold, secondary, TextAnchor.MiddleLeft);
            CreateText(corruptionPanel.transform, "Corruption_Value", new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-16f, -8f), new Vector2(80f, 22f), "23%", 18, semiBold, textColor, TextAnchor.MiddleRight);
            CreateBar(corruptionPanel.transform, "Corruption_Track", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(16f, -40f), new Vector2(288f, 10f), bar, track);
            CreateBar(corruptionPanel.transform, "Corruption_Fill", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(16f, -40f), new Vector2(66f, 10f), bar, red);

            GameObject suspicionPanel = CreatePanel(root, "Suspicion_Panel", new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-24f, -102f), new Vector2(320f, 92f), panelColor, true, panel, outline);
            CreateText(suspicionPanel.transform, "Suspicion_Title", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(16f, -10f), new Vector2(240f, 20f), "Meteran Kecurigaan", 13, semiBold, secondary, TextAnchor.MiddleLeft);
            CreateText(suspicionPanel.transform, "Suspicion_Value", new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-16f, -8f), new Vector2(80f, 22f), "18%", 18, semiBold, textColor, TextAnchor.MiddleRight);
            CreateBar(suspicionPanel.transform, "Suspicion_Track", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(16f, -40f), new Vector2(288f, 10f), bar, track);
            CreateBar(suspicionPanel.transform, "Suspicion_Fill", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(16f, -40f), new Vector2(52f, 10f), bar, amber);
            CreateSolid(suspicionPanel.transform, "Suspicion_Threshold", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(217.6f, -37f), new Vector2(2f, 16f), red);
            CreateText(suspicionPanel.transform, "Suspicion_Threshold_Label", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(206f, -56f), new Vector2(26f, 12f), "70", 9, semiBold, red, TextAnchor.MiddleCenter);
            CreateText(suspicionPanel.transform, "Suspicion_Foot", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(16f, -74f), new Vector2(288f, 14f), "AMBANG PENYELIDIKAN 70%", 9, regular, muted, TextAnchor.MiddleLeft);

            GameObject budget = CreatePanel(root, "Budget_Panel", new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(24f, 24f), new Vector2(320f, 74f), panelColor, true, panel, outline);
            CreateImage(budget.transform, "Budget_Icon", new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(18f, 0f), new Vector2(28f, 28f), money, textColor);
            CreateText(budget.transform, "Budget_Value", new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(56f, 38f), new Vector2(240f, 26f), "Rp 10.000.000.000", 19, semiBold, textColor, TextAnchor.MiddleLeft);
            CreateText(budget.transform, "Budget_Label", new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(56f, 18f), new Vector2(200f, 16f), "(Anggaran BTT)", 11, regular, secondary, TextAnchor.MiddleLeft);

            GameObject controls = CreatePanel(root, "Controls_Panel", new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-24f, 24f), new Vector2(320f, 74f), panelColor, true, panel, outline);
            CreateImage(controls.transform, "Mouse_Icon", new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(18f, 44f), new Vector2(20f, 20f), mouse, textColor);
            CreateText(controls.transform, "Interact_Text", new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(44f, 44f), new Vector2(100f, 22f), "Interaksi", 13, semiBold, textColor, TextAnchor.MiddleLeft);
            GameObject tabKey = CreatePanel(controls.transform, "Tab_Key", new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(166f, 40f), new Vector2(46f, 26f), track, false, panelSmall, null);
            CreateText(tabKey.transform, "Tab_Label", Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, "TAB", 11, semiBold, textColor, TextAnchor.MiddleCenter);
            CreateText(controls.transform, "Menu_Text", new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(220f, 44f), new Vector2(80f, 22f), "Menu", 13, semiBold, textColor, TextAnchor.MiddleLeft);
            CreateText(controls.transform, "Move_Hint", new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(18f, 16f), new Vector2(284f, 14f), "WASD  Gerak     E / Klik Kiri  Interaksi     ESC  Jeda", 9, regular, muted, TextAnchor.MiddleLeft);

            GameObject prompt = CreatePanel(root, "Interact_Prompt", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 120f), new Vector2(340f, 44f), panelColor, false, panelSmall, null);
            Text promptText = CreateText(prompt.transform, "Prompt_Text", Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, "E   BUKA MONITOR", 14, semiBold, textColor, TextAnchor.MiddleCenter);
            prompt.SetActive(false);

            return new HudRefs { Prompt = prompt, PromptText = promptText };
        }

        private static void BuildMonitorWorldUi(Sprite panelSmall, Sprite circle, Font semiBold, Font regular)
        {
            GameObject existing = GameObject.Find("Monitor_WorldUI");
            if (existing != null)
            {
                UnityEngine.Object.DestroyImmediate(existing);
            }

            GameObject root = new GameObject("Monitor_WorldUI", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
            root.transform.position = new Vector3(0f, 1.14f, 0.735f);
            root.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            root.transform.localScale = new Vector3(-0.001f, 0.001f, 0.001f);
            RectTransform rootRect = (RectTransform)root.transform;
            rootRect.sizeDelta = new Vector2(700f, 500f);
            Canvas canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.worldCamera = Camera.main;
            canvas.sortingOrder = 5;
            CanvasScaler scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            scaler.scaleFactor = 1f;

            Transform t = root.transform;
            Color ink = new Color(0.11f, 0.16f, 0.22f);
            Color soft = new Color(0.42f, 0.45f, 0.50f);
            Color line = new Color(0.90f, 0.91f, 0.93f);
            Color red = new Color(0.94f, 0.27f, 0.27f);
            Color amber = new Color(0.96f, 0.62f, 0.04f);
            Color green = new Color(0.09f, 0.64f, 0.29f);
            Color blue = new Color(0.23f, 0.51f, 0.96f);

            CreateSolid(t, "Background", Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, new Color(0.95f, 0.96f, 0.97f));
            CreateSolid(t, "Header", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(0f, 64f), new Color(0.118f, 0.227f, 0.373f));
            CreateText(t, "Header_Title", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(24f, -18f), new Vector2(520f, 30f), "E-BUDGETING KARHUTLA", 20, semiBold, Color.white, TextAnchor.MiddleLeft);
            CreateText(t, "Header_Close", new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-24f, -18f), new Vector2(30f, 28f), "X", 18, semiBold, new Color(1f, 1f, 1f, 0.85f), TextAnchor.MiddleCenter);
            CreateText(t, "Header_Sub", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(24f, -44f), new Vector2(430f, 16f), "SISTEM INFORMASI PENGALOKASIAN ANGGARAN", 9, regular, new Color(1f, 1f, 1f, 0.65f), TextAnchor.MiddleLeft);

            CreateSolid(t, "Subheader", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -64f), new Vector2(0f, 80f), Color.white);
            CreateText(t, "Anggaran_Label", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(24f, -76f), new Vector2(300f, 16f), "Anggaran BTT", 11, regular, soft, TextAnchor.MiddleLeft);
            CreateText(t, "Anggaran_Value", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(24f, -98f), new Vector2(420f, 32f), "Rp 10.000.000.000", 24, semiBold, ink, TextAnchor.MiddleLeft);
            GameObject status = CreatePanel(t, "Status_Pill", new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-24f, -86f), new Vector2(110f, 26f), new Color(0.86f, 0.99f, 0.91f), false, panelSmall, null);
            CreateText(status.transform, "Status_Text", Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, "TERSEDIA", 10, semiBold, green, TextAnchor.MiddleCenter);

            CreateSolid(t, "Divider", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -146f), new Vector2(0f, 1f), line);
            CreateText(t, "Section_Label", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(24f, -158f), new Vector2(380f, 16f), "ALOKASI POS ANGGARAN", 10, semiBold, soft, TextAnchor.MiddleLeft);

            string[] names = { "Water Bombing", "Tim Damkar", "Logistik Kesehatan", "Lain-lain" };
            string[] subs = { "Pemadaman udara", "Personel lapangan", "Masker & obat", "Operasional" };
            string[] amounts = { "Rp 4.000.000.000", "Rp 3.000.000.000", "Rp 2.000.000.000", "Rp 1.000.000.000" };
            Color[] colors = { red, amber, green, blue };
            for (int i = 0; i < 4; i++)
            {
                float top = -184f - (i * 62f);
                CreateImage(t, "Row_Icon_" + i, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(24f, top - 4f), new Vector2(14f, 14f), circle, colors[i]);
                CreateText(t, "Row_Title_" + i, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(48f, top - 2f), new Vector2(220f, 20f), names[i], 13, semiBold, ink, TextAnchor.MiddleLeft);
                CreateText(t, "Row_Sub_" + i, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(48f, top - 20f), new Vector2(220f, 16f), subs[i], 9, regular, soft, TextAnchor.MiddleLeft);
                CreateText(t, "Row_Amount_" + i, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-24f, top - 2f), new Vector2(140f, 20f), amounts[i], 12, semiBold, ink, TextAnchor.MiddleRight);
                if (i < 3)
                {
                    CreateSolid(t, "Row_Line_" + i, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(24f, top - 36f), new Vector2(380f, 1f), line);
                }
            }

            GameObject map = CreatePanel(t, "Map_Panel", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(420f, -158f), new Vector2(256f, 300f), new Color(0.87f, 0.91f, 0.89f), false, panelSmall, null);
            CreateText(map.transform, "Map_Title", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(14f, -12f), new Vector2(228f, 16f), "PETA HOTSPOT", 10, semiBold, new Color(0.12f, 0.30f, 0.23f), TextAnchor.MiddleLeft);
            CreatePanel(map.transform, "Map_Land", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(14f, -36f), new Vector2(228f, 190f), new Color(0.18f, 0.42f, 0.31f), false, panelSmall, null);
            CreatePanel(map.transform, "Map_Land_2", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(40f, -64f), new Vector2(70f, 50f), new Color(0.24f, 0.49f, 0.36f), false, panelSmall, null);
            CreatePanel(map.transform, "Map_Land_3", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(130f, -120f), new Vector2(90f, 60f), new Color(0.24f, 0.49f, 0.36f), false, panelSmall, null);
            CreateImage(map.transform, "Hotspot_Glow_0", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(52f, -88f), new Vector2(22f, 22f), circle, new Color(red.r, red.g, red.b, 0.25f));
            CreateImage(map.transform, "Hotspot_0", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(58f, -94f), new Vector2(10f, 10f), circle, red);
            CreateImage(map.transform, "Hotspot_1", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(112f, -122f), new Vector2(9f, 9f), circle, red);
            CreateImage(map.transform, "Hotspot_2", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(172f, -82f), new Vector2(9f, 9f), circle, red);
            CreateImage(map.transform, "Hotspot_3", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(88f, -166f), new Vector2(9f, 9f), circle, red);
            CreateImage(map.transform, "Hotspot_4", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(188f, -178f), new Vector2(9f, 9f), circle, red);
            CreateText(map.transform, "Map_Label", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -238f), new Vector2(0f, 16f), "KALIMANTAN TENGAH", 9, semiBold, new Color(0.12f, 0.30f, 0.23f), TextAnchor.MiddleCenter);
            CreateImage(map.transform, "Legend_Dot", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(14f, -266f), new Vector2(8f, 8f), circle, red);
            CreateText(map.transform, "Legend_Text", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(30f, -262f), new Vector2(150f, 14f), "Hotspot aktif", 9, regular, soft, TextAnchor.MiddleLeft);

            CreateSolid(t, "Footer_Line", new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 40f), new Vector2(0f, 1f), line);
            CreateText(t, "Footer_Text", new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(24f, 16f), new Vector2(500f, 14f), "SINKRON 09:00  //  OPERATOR 03", 9, regular, soft, TextAnchor.MiddleLeft);
        }

        private static GameObject BuildPlayer(HudRefs hud, Font semiBold, Font regular)
        {
            GameObject existing = GameObject.Find("Player");
            GameObject cameraObject = null;
            if (existing != null)
            {
                Transform child = existing.transform.Find("Main Camera");
                if (child != null)
                {
                    cameraObject = child.gameObject;
                    cameraObject.transform.SetParent(null, false);
                }
            }
            if (cameraObject == null)
            {
                cameraObject = GameObject.Find("Main Camera");
            }
            if (existing != null)
            {
                UnityEngine.Object.DestroyImmediate(existing);
            }

            GameObject player = new GameObject("Player");
            player.layer = 2;
            player.transform.position = new Vector3(0f, 0f, -0.85f);
            player.transform.rotation = Quaternion.identity;
            BoxCollider box = player.AddComponent<BoxCollider>();
            box.size = new Vector3(0.6f, 1.7f, 0.6f);
            box.center = new Vector3(0f, 0.85f, 0f);

            Rigidbody body = player.AddComponent<Rigidbody>();
            body.mass = 70f;
            body.useGravity = false;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode.Continuous;
            body.constraints = RigidbodyConstraints.FreezeRotation;

            FirstPersonController controller = player.AddComponent<FirstPersonController>();

            if (cameraObject == null)
            {
                cameraObject = new GameObject("Main Camera");
                cameraObject.tag = "MainCamera";
                cameraObject.AddComponent<Camera>();
                cameraObject.AddComponent<AudioListener>();
            }
            cameraObject.transform.SetParent(player.transform, false);
            cameraObject.transform.localPosition = new Vector3(0f, 1.52f, 0f);
            cameraObject.transform.localRotation = Quaternion.Euler(6f, 0f, 0f);
            cameraObject.transform.localScale = Vector3.one;

            InputActionAsset input = AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/InputSystem_Actions.inputactions");
            GameObject monitor = FindSceneRoot("Monitor_Canvas");
            GameObject document = FindSceneRoot("Document_Canvas");
            GameObject phone = FindSceneRoot("Phone_Canvas");

            SerializedObject serialized = new SerializedObject(controller);
            serialized.FindProperty("inputActions").objectReferenceValue = input;
            serialized.FindProperty("cameraPivot").objectReferenceValue = cameraObject.transform;
            serialized.FindProperty("monitorCanvas").objectReferenceValue = monitor;
            serialized.FindProperty("documentCanvas").objectReferenceValue = document;
            serialized.FindProperty("phoneCanvas").objectReferenceValue = phone;
            serialized.FindProperty("interactPrompt").objectReferenceValue = hud.Prompt;
            serialized.FindProperty("interactPromptText").objectReferenceValue = hud.PromptText;
            serialized.FindProperty("interactMask").intValue = ~(1 << 2);
            serialized.ApplyModifiedPropertiesWithoutUndo();

            return player;
        }

        private static void WireOverlayButtons(FirstPersonController controller)
        {
            if (controller == null)
            {
                return;
            }
            UnityAction close = new UnityAction(controller.CloseOverlay);
            GameObject document = FindSceneRoot("Document_Canvas");
            GameObject phone = FindSceneRoot("Phone_Canvas");
            WireButton(document, "Btn_Setuju", close);
            WireButton(document, "Btn_Tolak", close);
            WireButton(document, "Btn_Tutup", close);
            WireButton(phone, "Choice_Terima", close);
            WireButton(phone, "Choice_Tolak", close);
            WireButton(phone, "Choice_Laporkan", close);
        }

        private static void WireButton(GameObject root, string name, UnityAction action)
        {
            if (root == null)
            {
                return;
            }
            Transform target = FindDeep(root.transform, name);
            if (target == null)
            {
                return;
            }
            Button button = target.GetComponent<Button>();
            if (button == null)
            {
                return;
            }
            for (int i = button.onClick.GetPersistentEventCount() - 1; i >= 0; i--)
            {
                UnityEventTools.RemovePersistentListener(button.onClick, i);
            }
            UnityEventTools.AddPersistentListener(button.onClick, action);
        }

        private static GameObject FindSceneRoot(string name)
        {
            foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
            {
                if (root.name == name)
                {
                    return root;
                }
            }
            return null;
        }

        private static Transform FindDeep(Transform root, string name)
        {
            if (root.name == name)
            {
                return root;
            }
            for (int i = 0; i < root.childCount; i++)
            {
                Transform found = FindDeep(root.GetChild(i), name);
                if (found != null)
                {
                    return found;
                }
            }
            return null;
        }

        private static GameObject CreatePanel(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPos, Vector2 size, Color color, bool withOutline, Sprite panelSprite, Sprite outlineSprite)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            RectTransform rect = (RectTransform)go.transform;
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = size;
            Image image = go.GetComponent<Image>();
            image.sprite = panelSprite;
            image.type = Image.Type.Sliced;
            image.color = color;
            image.raycastTarget = false;
            if (withOutline && outlineSprite != null)
            {
                GameObject outlineObject = new GameObject("Outline", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                outlineObject.transform.SetParent(go.transform, false);
                RectTransform outlineRect = (RectTransform)outlineObject.transform;
                outlineRect.anchorMin = Vector2.zero;
                outlineRect.anchorMax = Vector2.one;
                outlineRect.offsetMin = Vector2.zero;
                outlineRect.offsetMax = Vector2.zero;
                Image outlineImage = outlineObject.GetComponent<Image>();
                outlineImage.sprite = outlineSprite;
                outlineImage.type = Image.Type.Sliced;
                outlineImage.color = new Color(1f, 1f, 1f, 0.10f);
                outlineImage.raycastTarget = false;
            }
            return go;
        }

        private static Image CreateSolid(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPos, Vector2 size, Color color)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            RectTransform rect = (RectTransform)go.transform;
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = size;
            Image image = go.GetComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        private static Image CreateBar(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPos, Vector2 size, Sprite barSprite, Color color)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            RectTransform rect = (RectTransform)go.transform;
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = size;
            Image image = go.GetComponent<Image>();
            image.sprite = barSprite;
            image.type = Image.Type.Sliced;
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        private static Image CreateImage(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPos, Vector2 size, Sprite sprite, Color color)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            RectTransform rect = (RectTransform)go.transform;
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = size;
            Image image = go.GetComponent<Image>();
            image.sprite = sprite;
            image.color = color;
            image.preserveAspect = true;
            image.raycastTarget = false;
            return image;
        }

        private static Text CreateText(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPos, Vector2 size, string content, int fontSize, Font font, Color color, TextAnchor alignment)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            go.transform.SetParent(parent, false);
            RectTransform rect = (RectTransform)go.transform;
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = size;
            Text text = go.GetComponent<Text>();
            text.text = content;
            text.font = font;
            text.fontSize = fontSize;
            text.color = color;
            text.alignment = alignment;
            text.raycastTarget = false;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.supportRichText = false;
            return text;
        }

        private static void EnsureUiFolder()
        {
            if (AssetDatabase.IsValidFolder(UiFolder))
            {
                AssetDatabase.DeleteAsset(UiFolder);
            }
            if (!AssetDatabase.IsValidFolder("Assets/_Project/UI"))
            {
                AssetDatabase.CreateFolder("Assets/_Project", "UI");
            }
            AssetDatabase.CreateFolder("Assets/_Project/UI", "Office");
        }

        private static Sprite CreateRoundedPanel(string name, int width, int height, float radius, Vector4 border, bool outline)
        {
            return CreateSprite(name, width, height, border, (x, y) =>
            {
                float d = RoundedRectDistance(x, y, 0f, 0f, width - 1f, height - 1f, radius);
                float alpha = outline ? Mathf.Clamp01(1f - Mathf.Abs(d + 1f)) : Mathf.Clamp01(0.5f - d);
                return new Color(1f, 1f, 1f, alpha);
            });
        }

        private static Sprite CreateBar(string name, int width, int height, float radius, Vector4 border)
        {
            return CreateSprite(name, width, height, border, (x, y) =>
            {
                float d = RoundedRectDistance(x, y, 0f, 0f, width - 1f, height - 1f, radius);
                float alpha = Mathf.Clamp01(0.5f - d);
                return new Color(1f, 1f, 1f, alpha);
            });
        }

        private static Sprite CreateCircle(string name, int size, float radius)
        {
            float center = (size - 1) * 0.5f;
            return CreateSprite(name, size, size, Vector4.zero, (x, y) =>
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(center, center)) - radius;
                float alpha = Mathf.Clamp01(0.5f - d);
                return new Color(1f, 1f, 1f, alpha);
            });
        }

        private static Sprite CreateDiamond(string name, int size, float radius)
        {
            float center = (size - 1) * 0.5f;
            return CreateSprite(name, size, size, Vector4.zero, (x, y) =>
            {
                float d = (Mathf.Abs(x - center) + Mathf.Abs(y - center)) / radius - 1f;
                float alpha = Mathf.Clamp01(0.5f - d * radius);
                return new Color(1f, 1f, 1f, alpha);
            });
        }

        private static Sprite CreateCalendar(string name, int size)
        {
            return CreateSprite(name, size, size, Vector4.zero, (x, y) =>
            {
                bool body = InsideRoundedRect(x, y, 10f, 12f, 54f, 54f, 6f);
                bool interior = InsideRoundedRect(x, y, 15f, 18f, 49f, 48f, 3f);
                bool topBar = InsideRoundedRect(x, y, 10f, 44f, 54f, 54f, 3f);
                bool tabs = InsideRoundedRect(x, y, 17f, 50f, 23f, 61f, 2f) || InsideRoundedRect(x, y, 41f, 50f, 47f, 61f, 2f);
                bool dots = InsideCircle(x, y, 22f, 25f, 1.6f) || InsideCircle(x, y, 32f, 25f, 1.6f) || InsideCircle(x, y, 42f, 25f, 1.6f)
                         || InsideCircle(x, y, 22f, 35f, 1.6f) || InsideCircle(x, y, 32f, 35f, 1.6f) || InsideCircle(x, y, 42f, 35f, 1.6f);
                bool filled = (body && !interior) || topBar || tabs || dots;
                return new Color(1f, 1f, 1f, filled ? 1f : 0f);
            });
        }

        private static Sprite CreateClock(string name, int size)
        {
            float center = (size - 1) * 0.5f;
            return CreateSprite(name, size, size, Vector4.zero, (x, y) =>
            {
                float distance = Vector2.Distance(new Vector2(x, y), new Vector2(center, center));
                bool ring = Mathf.Abs(distance - 21f) <= 2.2f;
                bool handV = x >= 30f && x <= 34f && y >= 32f && y <= 47f;
                bool handH = y >= 30f && y <= 34f && x >= 32f && x <= 47f;
                bool dot = distance <= 3.2f;
                bool filled = ring || handV || handH || dot;
                return new Color(1f, 1f, 1f, filled ? 1f : 0f);
            });
        }

        private static Sprite CreateMoney(string name, int size)
        {
            return CreateSprite(name, size, size, Vector4.zero, (x, y) =>
            {
                bool filled = false;
                int[] offsets = { 12, 24, 36 };
                foreach (int offset in offsets)
                {
                    bool bill = InsideRoundedRect(x, y, 12f, offset, 52f, offset + 12f, 3f) && !InsideRoundedRect(x, y, 15f, offset + 3f, 49f, offset + 9f, 2f);
                    bool coin = InsideCircle(x, y, 32f, offset + 6f, 3f);
                    if (bill || coin)
                    {
                        filled = true;
                        break;
                    }
                }
                return new Color(1f, 1f, 1f, filled ? 1f : 0f);
            });
        }

        private static Sprite CreateMouse(string name, int size)
        {
            return CreateSprite(name, size, size, Vector4.zero, (x, y) =>
            {
                bool body = InsideRoundedRect(x, y, 20f, 8f, 44f, 56f, 12f) && !InsideRoundedRect(x, y, 23f, 11f, 41f, 53f, 9f);
                bool divider = x >= 30f && x <= 34f && y >= 32f && y <= 53f;
                bool wheel = InsideRoundedRect(x, y, 29f, 18f, 35f, 28f, 3f);
                bool filled = body || divider || wheel;
                return new Color(1f, 1f, 1f, filled ? 1f : 0f);
            });
        }

        private static Sprite CreateSprite(string name, int width, int height, Vector4 border, Func<int, int, Color> pixel)
        {
            Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            texture.name = name;
            texture.filterMode = FilterMode.Bilinear;
            texture.wrapMode = TextureWrapMode.Clamp;
            Color[] colors = new Color[width * height];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    colors[y * width + x] = pixel(x, y);
                }
            }
            texture.SetPixels(colors);
            texture.Apply();
            string path = UiFolder + "/" + name + ".asset";
            AssetDatabase.CreateAsset(texture, path);
            Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, width, height), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, border);
            sprite.name = name;
            AssetDatabase.AddObjectToAsset(sprite, texture);
            AssetDatabase.SaveAssets();
            return sprite;
        }

        private static float RoundedRectDistance(float x, float y, float minX, float minY, float maxX, float maxY, float radius)
        {
            float cx = Mathf.Clamp(x, minX + radius, maxX - radius);
            float cy = Mathf.Clamp(y, minY + radius, maxY - radius);
            return Vector2.Distance(new Vector2(x, y), new Vector2(cx, cy)) - radius;
        }

        private static bool InsideRoundedRect(float x, float y, float minX, float minY, float maxX, float maxY, float radius)
        {
            return RoundedRectDistance(x, y, minX, minY, maxX, maxY, radius) <= 0f;
        }

        private static bool InsideCircle(float x, float y, float cx, float cy, float radius)
        {
            float dx = x - cx;
            float dy = y - cy;
            return (dx * dx) + (dy * dy) <= radius * radius;
        }
    }
}
