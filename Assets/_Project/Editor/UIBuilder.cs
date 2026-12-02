using System.IO;
using Gene.Combat;
using System.Linq;
using Gene.Combat;
using Gene.Core;
using Gene.Player;
using Gene.UI;
using Gene.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace Gene.Editor
{
    /// <summary>
    /// Gene/Build UI: creates the shared PanelSettings (and its theme) if missing, then replaces the "UI" root in Boot.unity with the router,
    /// the scaler and one GameObject per screen (UIDocument + controller). Safe to run again: the root is rebuilt from scratch.
    /// A new screen = one BuildXxx method (a call to AddScreen) and one line in Build().
    /// </summary>
    public static class UIBuilder
    {
        private const string UiDir = "Assets/_Project/UI";
        private const string BootPath = "Assets/_Project/Scenes/Boot.unity";
        private const string PanelPath = UiDir + "/PanelSettings_Game.asset";
        private const string ThemePath = UiDir + "/GameTheme.tss";
        private const string ControlsPath = "Assets/_Project/Player/GameControls.inputactions";
        private const string RootName = "UI";
        private const string AssistPath = "Assets/_Project/Data/Settings/AssistRules.asset";

        // Sorting order of the UIDocuments sharing the panel (higher draws on top).
        public const int OrderHud = 0, OrderMenu = 10, OrderPause = 20, OrderSettings = 30, OrderTitle = 40;

        // Geometry for a new game; the room scene name and its gene cradle Id.
        private const string StartRoom = "Room_V1_01";
        private const string StartCradle = "C1";

        [MenuItem("Gene/Build UI")]
        public static void Build()
        {
            var panel = EnsurePanelSettings();
            var wasOpen = SceneManager.GetSceneByPath(BootPath).isLoaded;
            var scene = wasOpen ? SceneManager.GetSceneByPath(BootPath) : EditorSceneManager.OpenScene(BootPath, OpenSceneMode.Additive);

            foreach (var old in scene.GetRootGameObjects())
                if (old.name == RootName) Object.DestroyImmediate(old);

            var root = new GameObject(RootName);
            SceneManager.MoveGameObjectToScene(root, scene);
            Set(root.AddComponent<UIRouter>(), ("_controls", AssetDatabase.LoadAssetAtPath<InputActionAsset>(ControlsPath)));
            Set(root.AddComponent<UIScaler>(), ("_panelSettings", panel));

            BuildTitleFlow(root.transform, panel);
            BuildPause(root.transform, panel);
            BuildChapterEnd(root.transform, panel);
            // UI-2 (HUD), UI-3 (Map, Evolution), UI-4 (Settings): add BuildXxx(root.transform, panel) here.
            BuildHud(root.transform, panel);
            BuildMapMenus(root.transform, panel);
            BuildSettings(root, panel, scene);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            if (!wasOpen) EditorSceneManager.CloseScene(scene, true);
            Debug.Log("UI built in Boot.unity.");
        }

        private static void BuildTitleFlow(Transform root, PanelSettings panel)
        {
            AddScreen<TitleScreen>(root, panel, "TitleScreen", OrderTitle);
            var slots = AddScreen<SlotSelectScreen>(root, panel, "SlotSelectScreen", OrderTitle);
            Set(slots, ("_startRoom", StartRoom), ("_startCradle", StartCradle));
        }

        private static void BuildPause(Transform root, PanelSettings panel) => AddScreen<PauseScreen>(root, panel, "PauseScreen", OrderPause);

        // The settings service (applies options to the player, feedback and time) and the Settings screen.
        private static void BuildSettings(GameObject root, PanelSettings panel, Scene scene)
        {
            var player = scene.GetRootGameObjects().Select(g => g.GetComponentInChildren<PlayerController>(true)).FirstOrDefault(c => c)
                ?? throw new System.InvalidOperationException("No PlayerController in Boot.");
            var feedback = scene.GetRootGameObjects().Select(g => g.GetComponentInChildren<HitFeedback>(true)).FirstOrDefault(c => c)
                ?? throw new System.InvalidOperationException("No HitFeedback in Boot.");
            Set(root.AddComponent<SettingsService>(),
                ("_controls", AssetDatabase.LoadAssetAtPath<InputActionAsset>(ControlsPath)), ("_feedback", feedback.Settings), ("_assist", EnsureAssistRules()),
                ("_playerHealth", player.GetComponent<Health>()), ("_playerOxygen", player.GetComponent<PlayerOxygen>()));
            AddScreen<SettingsScreen>(root.transform, panel, "SettingsScreen", OrderSettings);
        }

        // Values from UIUX section 4: damage taken 50%, game speed 70%. Written once; later edits to the asset are kept.
        private static AssistRules EnsureAssistRules()
        {
            var rules = AssetDatabase.LoadAssetAtPath<AssistRules>(AssistPath);
            if (rules) return rules;
            rules = ScriptableObject.CreateInstance<AssistRules>();
            var so = new SerializedObject(rules);
            so.FindProperty("_damageTakenScale").floatValue = 0.5f;
            so.FindProperty("_slowGameScale").floatValue = 0.7f;
            so.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.CreateAsset(rules, AssistPath);
            return rules;
        }

        private static void BuildChapterEnd(Transform root, PanelSettings panel) => AddScreen<ChapterEndScreen>(root, panel, "ChapterEndScreen", OrderMenu);

        // The HUD is not a router screen: a UIDocument plus HudController, wired to the player and camera already in Boot.
        private static void BuildHud(Transform root, PanelSettings panel)
        {
            var uxml = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>($"{UiDir}/Hud/Hud.uxml") ?? throw new FileNotFoundException($"{UiDir}/Hud/Hud.uxml");
            var go = new GameObject("Hud");
            go.transform.SetParent(root, false);
            var doc = go.AddComponent<UIDocument>();
            doc.panelSettings = panel;
            doc.visualTreeAsset = uxml;
            doc.sortingOrder = OrderHud;
            var scene = root.gameObject.scene;
            var icons = HudIcons.Ensure();
            Set(go.AddComponent<HudController>(),
                ("_camera", FindIn<Camera>(scene)), ("_oxygen", FindIn<PlayerOxygen>(scene)), ("_playerHealth", FindIn<PlayerOxygen>(scene).GetComponent<Health>()),
                ("_heartIcon", icons[0]), ("_dnaIcon", icons[1]), ("_lockIcon", icons[2]), ("_arrowIcon", icons[3]), ("_abilityIcon", icons[4]));
        }

        private static T FindIn<T>(Scene scene) where T : Component
        {
            foreach (var r in scene.GetRootGameObjects())
                if (r.GetComponentInChildren<T>(true) is { } found) return found;
            throw new System.InvalidOperationException($"No {typeof(T).Name} in {scene.name}");
        private static void BuildMapMenus(Transform root, PanelSettings panel)
        {
            AddScreen<MapScreen>(root, panel, "MapScreen", OrderMenu);
            AddScreen<EvolutionScreen>(root, panel, "EvolutionScreen", OrderMenu);
            var bestiary = AddScreen<BestiaryScreen>(root, panel, "BestiaryScreen", OrderMenu + 1);
            Set(bestiary, ("_catalog", BestiaryCatalogBuilder.Ensure()));
        }

        /// <summary>One child GameObject with a UIDocument (shared panel, Screens/&lt;name&gt;.uxml) and the controller T.</summary>
        public static T AddScreen<T>(Transform root, PanelSettings panel, string name, int sortingOrder) where T : UIScreen
        {
            var uxml = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>($"{UiDir}/Screens/{name}.uxml")
                ?? throw new FileNotFoundException($"{UiDir}/Screens/{name}.uxml");
            var go = new GameObject(name);
            go.transform.SetParent(root, false);
            var doc = go.AddComponent<UIDocument>();
            doc.panelSettings = panel;
            doc.visualTreeAsset = uxml;
            doc.sortingOrder = sortingOrder;
            return go.AddComponent<T>();
        }

        private static PanelSettings EnsurePanelSettings()
        {
            var panel = AssetDatabase.LoadAssetAtPath<PanelSettings>(PanelPath);
            if (!panel)
            {
                panel = ScriptableObject.CreateInstance<PanelSettings>();
                AssetDatabase.CreateAsset(panel, PanelPath);
            }
            // Whole-number scale chosen at runtime by UIScaler so UI pixels match game pixels.
            panel.scaleMode = PanelScaleMode.ConstantPixelSize;
            panel.scale = 1f;
            panel.referenceResolution = new Vector2Int(UIScaler.ReferenceWidth, UIScaler.ReferenceHeight);
            if (!panel.themeStyleSheet) panel.themeStyleSheet = EnsureTheme();
            EditorUtility.SetDirty(panel);
            AssetDatabase.SaveAssets();
            return panel;
        }

        private static ThemeStyleSheet EnsureTheme()
        {
            if (!File.Exists(ThemePath)) File.WriteAllText(ThemePath, "@import url(\"unity-theme://default\");\n");
            AssetDatabase.ImportAsset(ThemePath);
            return AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>(ThemePath);
        }

        /// <summary>Sets serialized fields by name: strings and object references.</summary>
        public static void Set(Object target, params (string field, object value)[] values)
        {
            var so = new SerializedObject(target);
            foreach (var (field, value) in values)
            {
                var prop = so.FindProperty(field) ?? throw new System.MissingFieldException(target.GetType().Name, field);
                if (value is string s) prop.stringValue = s;
                else prop.objectReferenceValue = (Object)value;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
