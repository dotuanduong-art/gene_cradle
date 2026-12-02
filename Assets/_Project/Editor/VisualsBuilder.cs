using System.Linq;
using Gene.Player;
using Gene.Visuals;
using Gene.World;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Gene.Editor
{
    /// <summary>
    /// Gene/Build Visuals: dresses the Boot scene for D59/D60. The hero's drawn frames and animator, the glow around it, the FX service and its
    /// particle pool, and the post-processing volume. Idempotent. Values here are art direction (timing, counts, colours), not balance.
    /// </summary>
    public static class VisualsBuilder
    {
        private const string Art = "Assets/_Project/Art/_Placeholder";
        private const string BootPath = "Assets/_Project/Scenes/Boot.unity";
        private const string ProfilePath = "Assets/_Project/Data/Visual/PostProfile.asset";

        // Hero clips: name, frame count, fps, loops.
        private static readonly (string Name, int Frames, float Fps, bool Loop)[] HeroClips =
        {
            ("Idle", 4, 6f, true), ("Swim", 6, 12f, true), ("Dash", 3, 14f, false), ("Bite", 4, 20f, false), ("Hurt", 2, 12f, false), ("Die", 4, 8f, false),
        };

        [MenuItem("Gene/Build Visuals")]
        public static void Build()
        {
            var wasOpen = SceneManager.GetSceneByPath(BootPath).isLoaded;
            var scene = wasOpen ? SceneManager.GetSceneByPath(BootPath) : EditorSceneManager.OpenScene(BootPath, OpenSceneMode.Additive);
            var roots = scene.GetRootGameObjects();
            var player = roots.SelectMany(g => g.GetComponentsInChildren<PlayerController>(true)).First().gameObject;

            DressPlayer(player);
            BuildFx(scene, player.transform, roots.First(g => g.name == "HitFeedback").GetComponent<CinemachineImpulseSource>());
            BuildPost(scene, roots.First(g => g.name == "Main Camera"));

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            if (!wasOpen) EditorSceneManager.CloseScene(scene, true);
            Debug.Log("Visuals built in Boot.unity.");
        }

        private static Sprite Sprite(string name) => AssetDatabase.LoadAssetAtPath<Sprite>($"{Art}/{name}.png") ?? throw new System.IO.FileNotFoundException(name);

        private static void DressPlayer(GameObject player)
        {
            var sr = player.GetComponent<SpriteRenderer>();
            sr.sprite = Sprite("PH_Hero_Idle_00");

            var book = player.GetComponent<SpriteFlipbook>() ?? player.AddComponent<SpriteFlipbook>();
            var so = new SerializedObject(book);
            var clips = so.FindProperty("_clips");
            clips.arraySize = HeroClips.Length;
            for (var i = 0; i < HeroClips.Length; i++)
            {
                var (name, count, fps, loop) = HeroClips[i];
                var clip = clips.GetArrayElementAtIndex(i);
                clip.FindPropertyRelative("Name").stringValue = name;
                clip.FindPropertyRelative("Fps").floatValue = fps;
                clip.FindPropertyRelative("Loop").boolValue = loop;
                var frames = clip.FindPropertyRelative("Frames");
                frames.arraySize = count;
                for (var f = 0; f < count; f++) frames.GetArrayElementAtIndex(f).objectReferenceValue = Sprite($"PH_Hero_{name}_{f:00}");
            }
            so.ApplyModifiedPropertiesWithoutUndo();

            var animator = player.GetComponent<PlayerAnimator>() ?? player.AddComponent<PlayerAnimator>();
            Put(animator, ("_player", player.GetComponent<PlayerController>()), ("_book", book), ("_renderer", sr), ("_swimSpeed", 0.8f), ("_hurtTime", 0.25f),
                ("_biteTime", 0.2f), ("_blinkHz", 8f), ("_blinkAlpha", 0.35f), ("_hurtTint", new Color(1f, 0.29f, 0.29f, 1f)));

            // The smear now draws the bite; the grey bite box placeholder stays invisible (it keeps its collider).
            var box = player.transform.Find("BiteHitbox");
            if (box && box.TryGetComponent<SpriteRenderer>(out var boxSprite)) boxSprite.sprite = null;

            // The light that always makes the hero the brightest thing on screen.
            var old = player.transform.Find("Glow");
            if (old) Object.DestroyImmediate(old.gameObject);
            var glow = new GameObject("Glow");
            glow.transform.SetParent(player.transform, false);
            var light = glow.AddComponent<Light2D>();
            light.lightType = Light2D.LightType.Point;
            light.color = new Color32(0xFF, 0xDF, 0xC4, 0xFF);
            light.intensity = 1.1f;
            light.pointLightInnerRadius = 1.5f;
            light.pointLightOuterRadius = 10f;
            light.falloffIntensity = 0.55f;
        }

        private static void BuildFx(Scene scene, Transform player, CinemachineImpulseSource template)
        {
            foreach (var old in scene.GetRootGameObjects().Where(g => g.name == "Fx")) Object.DestroyImmediate(old);
            var root = new GameObject("Fx");
            SceneManager.MoveGameObjectToScene(root, scene);

            var particles = root.AddComponent<SpriteParticles>();
            Put(particles, ("_poolSize", 320), ("_material", RoomDecor.Unlit()));

            var fx = root.AddComponent<FxService>(); // brings its own CinemachineImpulseSource
            var impulse = root.GetComponent<CinemachineImpulseSource>();
            EditorUtility.CopySerialized(template, impulse); // the same shake shape as the hit feedback

            Sprite[] Frames(string prefix, int n) => Enumerable.Range(0, n).Select(i => Sprite($"{prefix}_{i:00}")).ToArray();
            Put(fx,
                ("_particles", particles), ("_player", player), ("_impulse", impulse),
                ("_smearRight", Frames("PH_Fx_SmearRight", 3)), ("_smearUp", Frames("PH_Fx_SmearUp", 3)), ("_smearDown", Frames("PH_Fx_SmearDown", 3)),
                ("_bubbles", Enumerable.Range(0, 3).Select(i => Sprite($"PH_Fx_Bubble_{i}")).ToArray()),
                ("_pixel", Sprite("PH_Fx_Pixel")), ("_dna", Sprite("PH_Fx_Dna")),
                ("_fxOrder", 5), ("_dustOrder", 4), ("_drag", 2f),
                ("_biteShake", 0.25f), ("_smearFps", 30f), ("_smearOffset", 1.1f),
                ("_debrisCount", 7), ("_debrisSpeed", 5f), ("_debrisLife", 0.45f), ("_debrisGravity", 14f), ("_debrisColor", new Color32(0xF2, 0xE6, 0xB1, 0xFF)),
                ("_dashBubbles", 5), ("_dashBubbleSpacing", 0.5f), ("_bubbleRise", 1.5f), ("_bubbleLife", 1.1f), ("_bubbleColor", new Color(1f, 1f, 1f, 0.9f)),
                ("_swimBubbleInterval", 0.35f), ("_swimBubbleSpeed", 3f),
                ("_deathBurst", 10), ("_deathSpeed", 4.5f), ("_deathLife", 0.5f), ("_deathColor", new Color32(0xA8, 0xE6, 0xCF, 0xFF)),
                ("_dnaSparks", 4), ("_dnaBurstSpeed", 3f), ("_dnaBurstTime", 0.35f), ("_dnaFlySpeed", 14f),
                ("_dustArea", new Vector2(44f, 26f)), ("_dustInterval", 0.06f), ("_dustSpeed", 0.35f), ("_dustLife", 7f), ("_dustColor", new Color(0.66f, 0.9f, 0.81f, 0.45f)),
                ("_floorMask", 1 << 0), ("_floorProbe", 0.9f), ("_sandInterval", 0.12f), ("_sandSpeed", 1.5f), ("_sandCount", 2), ("_sandPuffSpeed", 1.5f),
                ("_sandLife", 0.35f), ("_sandGravity", 4f), ("_sandColor", new Color32(0xD9, 0xB3, 0x6C, 0xFF)));
        }

        // Light bloom, a soft vignette, shadows pulled toward purple and highlights toward warm (D59). Pixel perfect is untouched: it only upscales the result.
        private static void BuildPost(Scene scene, GameObject camera)
        {
            camera.GetComponent<UniversalAdditionalCameraData>().renderPostProcessing = true;

            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(ProfilePath));
            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(ProfilePath);
            if (!profile)
            {
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, ProfilePath);
            }
            T Get<T>() where T : VolumeComponent => profile.TryGet<T>(out var found) ? found : profile.Add<T>(true);

            var bloom = Get<Bloom>();
            bloom.threshold.value = 0.75f;
            bloom.intensity.value = 0.35f;
            bloom.scatter.value = 0.5f;
            var vignette = Get<Vignette>();
            vignette.intensity.value = 0.3f;
            vignette.smoothness.value = 0.45f;
            var smh = Get<ShadowsMidtonesHighlights>();
            smh.shadows.value = new Vector4(0.85f, 0.8f, 1.1f, 0f);
            smh.highlights.value = new Vector4(1.1f, 1.04f, 0.9f, 0f);
            var adjust = Get<ColorAdjustments>();
            adjust.saturation.value = 6f;
            adjust.contrast.value = 6f;
            EditorUtility.SetDirty(profile);
            AssetDatabase.SaveAssets();

            foreach (var old in scene.GetRootGameObjects().Where(g => g.name == "Post Volume")) Object.DestroyImmediate(old);
            var go = new GameObject("Post Volume");
            SceneManager.MoveGameObjectToScene(go, scene);
            var volume = go.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.sharedProfile = profile;
        }

        // Sets serialized fields by name: string, bool, int, float, Vector2, Color, Object, arrays of Object.
        private static void Put(Object target, params (string field, object value)[] values)
        {
            var so = new SerializedObject(target);
            foreach (var (field, value) in values)
            {
                var p = so.FindProperty(field) ?? throw new System.MissingFieldException(target.GetType().Name, field);
                switch (value)
                {
                    case int i: p.intValue = i; break;
                    case float f: p.floatValue = f; break;
                    case bool b: p.boolValue = b; break;
                    case string s: p.stringValue = s; break;
                    case Vector2 v: p.vector2Value = v; break;
                    case Color c: p.colorValue = c; break;
                    case Color32 c32: p.colorValue = c32; break;
                    case Object o: p.objectReferenceValue = o; break;
                    case Object[] arr:
                        p.arraySize = arr.Length;
                        for (var k = 0; k < arr.Length; k++) p.GetArrayElementAtIndex(k).objectReferenceValue = arr[k];
                        break;
                    default: throw new System.NotSupportedException($"{field}: {value.GetType()}");
                }
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
