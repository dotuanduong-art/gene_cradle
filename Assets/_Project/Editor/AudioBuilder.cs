using System;
using System.Linq;
using System.Reflection;
using Gene.Audio;
using Gene.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Gene.Editor
{
    /// <summary>
    /// Gene/Build Audio: sets import settings on the clips in Audio/Clips, creates the mixer (Master + Music, SFX, Ambience, UI) and the AudioBank,
    /// then replaces the "Audio" root in Boot.unity with an AudioService. Idempotent. Snapshots and ducking (AudioDesign §4) are not built yet.
    /// </summary>
    public static class AudioBuilder
    {
        private const string Dir = "Assets/_Project/Audio";
        private const string ClipDir = Dir + "/Clips";
        private const string MixerPath = Dir + "/GeneMixer.mixer";
        private const string BankPath = "Assets/_Project/Data/Audio/AudioBank.asset";
        private const string BootPath = "Assets/_Project/Scenes/Boot.unity";
        private const string RootName = "Audio";

        // Volumes are mix tuning, not game balance; they live in the bank asset and are edited there.
        private static readonly (string id, string[] clips, float volume)[] Sounds =
        {
            ("swim", new[] { "swim" }, 0.35f),
            ("dash", new[] { "dash" }, 0.7f),
            ("bite_hit", new[] { "bite_hit" }, 0.85f),
            ("bite_miss", new[] { "bite_miss" }, 0.6f),
            ("creep_die", new[] { "creep_die" }, 0.8f),
            ("dna_pickup", new[] { "dna_pickup" }, 0.7f),
            ("player_hurt", new[] { "player_hurt" }, 0.9f),
            ("shadow_pass", new[] { "shadow_pass" }, 0.9f),
        };

        [MenuItem("Gene/Build Audio")]
        public static void Build()
        {
            ImportClips();
            var mixer = EnsureMixer();
            var bank = EnsureBank(mixer);
            PlaceInBoot(bank);
            Debug.Log("Audio built: mixer, bank and AudioService in Boot.unity.");
        }

        private static void ImportClips()
        {
            foreach (var guid in AssetDatabase.FindAssets("t:AudioClip", new[] { ClipDir }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var imp = (AudioImporter)AssetImporter.GetAtPath(path);
                var isLong = path.Contains("ambience") || path.Contains("music");
                var s = imp.defaultSampleSettings;
                s.loadType = isLong ? AudioClipLoadType.Streaming : AudioClipLoadType.DecompressOnLoad;
                s.compressionFormat = isLong ? AudioCompressionFormat.Vorbis : AudioCompressionFormat.ADPCM;
                imp.defaultSampleSettings = s;
                imp.forceToMono = !isLong;
                imp.SaveAndReimport();
            }
        }

        private static AudioMixer EnsureMixer()
        {
            var existing = AssetDatabase.LoadAssetAtPath<AudioMixer>(MixerPath);
            if (existing != null) return existing;

            // The mixer asset has no public creation API; AudioMixerController is editor-internal.
            var ctrl = typeof(UnityEditor.Editor).Assembly.GetType("UnityEditor.Audio.AudioMixerController", true);
            const BindingFlags All = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance;
            var mixer = ctrl.GetMethod("CreateMixerControllerAtPath", All).Invoke(null, new object[] { MixerPath });
            var master = ctrl.GetProperty("masterGroup", All).GetValue(mixer);
            foreach (var name in new[] { "Music", "SFX", "Ambience", "UI" })
            {
                var g = ctrl.GetMethod("CreateNewGroup", All).Invoke(mixer, new object[] { name, true });
                ctrl.GetMethod("AddChildToParent", All).Invoke(mixer, new[] { g, master });
            }

            AssetDatabase.SaveAssets();
            return AssetDatabase.LoadAssetAtPath<AudioMixer>(MixerPath);
        }

        private static AudioBank EnsureBank(AudioMixer mixer)
        {
            var bank = AssetDatabase.LoadAssetAtPath<AudioBank>(BankPath);
            if (bank == null)
            {
                System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(BankPath));
                bank = ScriptableObject.CreateInstance<AudioBank>();
                AssetDatabase.CreateAsset(bank, BankPath);
            }

            AudioClip Clip(string n) => AssetDatabase.LoadAssetAtPath<AudioClip>($"{ClipDir}/{n}.mp3");
            AudioMixerGroup Group(string n) => mixer.FindMatchingGroups(n).First(g => g.name == n);

            var so = new SerializedObject(bank);
            so.FindProperty("_sfx").objectReferenceValue = Group("SFX");
            so.FindProperty("_ambience").objectReferenceValue = Group("Ambience");
            so.FindProperty("_music").objectReferenceValue = Group("Music");
            so.FindProperty("_ambienceLoop").objectReferenceValue = Clip("ambience_v1");
            so.FindProperty("_musicLoop").objectReferenceValue = Clip("music_v1");
            so.FindProperty("_ambienceVolume").floatValue = 0.5f;
            so.FindProperty("_musicVolume").floatValue = 0.35f;
            so.FindProperty("_swimMinSpeed").floatValue = 1.5f;
            so.FindProperty("_swimInterval").floatValue = 0.45f;
            so.FindProperty("_fadeInTime").floatValue = 3f;

            var entries = so.FindProperty("_entries");
            entries.arraySize = Sounds.Length;
            for (var i = 0; i < Sounds.Length; i++)
            {
                var e = entries.GetArrayElementAtIndex(i);
                e.FindPropertyRelative("Id").stringValue = Sounds[i].id;
                e.FindPropertyRelative("Volume").floatValue = Sounds[i].volume;
                e.FindPropertyRelative("PitchJitter").floatValue = 0.05f;
                var clips = e.FindPropertyRelative("Clips");
                clips.arraySize = Sounds[i].clips.Length;
                for (var c = 0; c < Sounds[i].clips.Length; c++) clips.GetArrayElementAtIndex(c).objectReferenceValue = Clip(Sounds[i].clips[c]);
            }

            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(bank);
            AssetDatabase.SaveAssets();
            return bank;
        }

        private static void PlaceInBoot(AudioBank bank)
        {
            var wasOpen = SceneManager.GetSceneByPath(BootPath).isLoaded;
            var scene = wasOpen ? SceneManager.GetSceneByPath(BootPath) : EditorSceneManager.OpenScene(BootPath, OpenSceneMode.Additive);
            foreach (var old in scene.GetRootGameObjects())
                if (old.name == RootName) Object.DestroyImmediate(old);

            var root = new GameObject(RootName);
            SceneManager.MoveGameObjectToScene(root, scene);
            var player = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<PlayerController>(true)).FirstOrDefault()
                ?? throw new InvalidOperationException("No PlayerController in Boot.");
            var so = new SerializedObject(root.AddComponent<AudioService>());
            so.FindProperty("_bank").objectReferenceValue = bank;
            so.FindProperty("_player").objectReferenceValue = player;
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            if (!wasOpen) EditorSceneManager.CloseScene(scene, true);
        }
    }
}
