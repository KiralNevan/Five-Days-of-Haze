using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace FiveDaysOfHaze.Editor
{
    public static class AssistantAssetBuilder
    {
        private const string Root = "Assets/_Project/Art/Characters/Assistant";
        private const string ModelPath = Root + "/source/Standing W_Briefcase Idle.fbx";
        private const string SitIdlePath = Root + "/Animation/Sitting Idle.fbx";
        private const string SitTalkingPath = Root + "/Animation/Sitting Talking.fbx";
        private const string StandUpPath = Root + "/Animation/Stand Up.fbx";
        private const string WalkPath = Root + "/Animation/Walking.fbx";
        private const string ClipsFolder = Root + "/Animation/Clips";
        private const string PrefabPath = Root + "/AssistantModel.prefab";
        private const string ControllerPath = Root + "/AssistantAnimator.controller";
        private const string BodyMaterialPath = Root + "/Assistant_Body.mat";
        private const string HairMaterialPath = Root + "/Assistant_Hair.mat";
        private const string DefinitionPath = "Assets/_Project/Data/Assistant/SO_Assistant_Ratna.asset";

        private sealed class Clips
        {
            public AnimationClip StandingIdle;
            public AnimationClip SittingIdle;
            public AnimationClip SittingTalking;
            public AnimationClip Walk;
            public AnimationClip StandUp;
            public AnimationClip SitDown;
        }

        [MenuItem("Tools/Five Days of Haze/Build Assistant Assets")]
        public static void Build()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogWarning("Exit Play mode before building assistant assets.");
                return;
            }

            ConfigureHumanoid(ModelPath);
            ConfigureHumanoid(SitIdlePath);
            ConfigureHumanoid(SitTalkingPath);
            ConfigureHumanoid(StandUpPath);
            ConfigureHumanoid(WalkPath);
            ConfigureNormalMap(Root + "/textures/Ch07_1001_Normal.png");
            ConfigureNormalMap(Root + "/textures/Ch07_1002_Normal.png");

            var bodySource = LoadEmbeddedMaterial("Ch07_body");
            var hairSource = LoadEmbeddedMaterial("Ch07_hair");
            var bodyTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(Root + "/textures/Ch07_1001_Diffuse.png");
            var bodyNormal = AssetDatabase.LoadAssetAtPath<Texture2D>(Root + "/textures/Ch07_1001_Normal.png");
            var hairTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(Root + "/textures/Ch07_1002_Diffuse.png");
            var hairNormal = AssetDatabase.LoadAssetAtPath<Texture2D>(Root + "/textures/Ch07_1002_Normal.png");

            var bodyMaterial = CreateMaterial(BodyMaterialPath, bodySource, bodyTexture, bodyNormal, 0.15f);
            var hairMaterial = CreateMaterial(HairMaterialPath, hairSource, hairTexture, hairNormal, 0.25f);
            var clips = BuildClips();
            VerifyLooping(clips);
            var controller = BuildController(clips);
            var prefab = BuildPrefab(controller, bodyMaterial, hairMaterial);
            WireDefinition(prefab);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Assistant assets built: " + PrefabPath);
        }

        private static void ConfigureHumanoid(string path)
        {
            var importer = AssetImporter.GetAtPath(path) as ModelImporter;
            if (importer == null)
            {
                Debug.LogWarning("Missing model importer: " + path);
                return;
            }

            importer.animationType = ModelImporterAnimationType.Human;
            importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            importer.importAnimation = true;
            importer.SaveAndReimport();
        }

        private static void ConfigureNormalMap(string path)
        {
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
            {
                return;
            }

            importer.textureType = TextureImporterType.NormalMap;
            importer.SaveAndReimport();
        }

        private static Material LoadEmbeddedMaterial(string name)
        {
            return AssetDatabase.LoadAllAssetsAtPath(ModelPath)
                .OfType<Material>()
                .FirstOrDefault(material => material.name == name);
        }

        private static Material CreateMaterial(
            string path,
            Material source,
            Texture2D diffuse,
            Texture2D normal,
            float smoothness)
        {
            var material = source != null ? new Material(source) : new Material(Shader.Find("Universal Render Pipeline/Lit"));
            material.name = Path.GetFileNameWithoutExtension(path);
            material.SetTexture("_BaseMap", diffuse);
            material.SetTexture("_MainTex", diffuse);
            material.SetTexture("_BumpMap", normal);
            material.SetFloat("_Metallic", 0f);
            material.SetFloat("_Smoothness", smoothness);
            if (material.HasProperty("_BaseColor"))
            {
                material.SetColor("_BaseColor", Color.white);
            }

            if (AssetDatabase.LoadAssetAtPath<Material>(path) != null)
            {
                AssetDatabase.DeleteAsset(path);
            }

            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        private static Clips BuildClips()
        {
            EnsureFolder(ClipsFolder);
            var sourceStanding = LoadClip(ModelPath);
            var sourceSitIdle = LoadClip(SitIdlePath);
            var sourceSitTalking = LoadClip(SitTalkingPath);
            var sourceWalk = LoadClip(WalkPath);
            var sourceStandUp = LoadClip(StandUpPath);

            var clips = new Clips
            {
                StandingIdle = CreateClipCopy(sourceStanding, "StandingIdle", WrapMode.Loop, true),
                SittingIdle = CreateClipCopy(sourceSitIdle, "SittingIdle", WrapMode.Loop, true),
                SittingTalking = CreateClipCopy(sourceSitTalking, "SittingTalking", WrapMode.Loop, true),
                Walk = CreateClipCopy(sourceWalk, "Walk", WrapMode.Loop, true),
                StandUp = CreateClipCopy(sourceStandUp, "StandUp", WrapMode.Clamp, false),
                SitDown = CreateReversedClip(sourceStandUp, "SitDown")
            };

            Debug.Log("Assistant clips: sitting idle curves=" + AnimationUtility.GetCurveBindings(clips.SittingIdle).Length +
                      " sit down curves=" + AnimationUtility.GetCurveBindings(clips.SitDown).Length);
            return clips;
        }

        private static AnimationClip LoadClip(string path)
        {
            return AssetDatabase.LoadAllAssetsAtPath(path)
                .OfType<AnimationClip>()
                .FirstOrDefault(clip => clip.name == "mixamo.com");
        }

        private static AnimationClip CreateClipCopy(AnimationClip source, string name, WrapMode wrapMode, bool looping)
        {
            var copy = Object.Instantiate(source);
            copy.name = name;
            SetLooping(copy, wrapMode, looping);
            var path = ClipsFolder + "/" + name + ".anim";
            if (AssetDatabase.LoadAssetAtPath<AnimationClip>(path) != null)
            {
                AssetDatabase.DeleteAsset(path);
            }

            AssetDatabase.CreateAsset(copy, path);
            return copy;
        }

        private static void SetLooping(AnimationClip clip, WrapMode wrapMode, bool looping)
        {
            clip.wrapMode = wrapMode;
            var settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = looping;
            AnimationUtility.SetAnimationClipSettings(clip, settings);
        }

        private static void VerifyLooping(Clips clips)
        {
            var looped = new[] { clips.StandingIdle, clips.SittingIdle, clips.SittingTalking, clips.Walk };
            for (var i = 0; i < looped.Length; i++)
            {
                if (!AnimationUtility.GetAnimationClipSettings(looped[i]).loopTime)
                {
                    Debug.LogError("Assistant clip is not looping: " + looped[i].name);
                }
            }
        }

        private static AnimationClip CreateReversedClip(AnimationClip source, string name)
        {
            var clip = new AnimationClip
            {
                name = name,
                frameRate = source.frameRate
            };
            SetLooping(clip, WrapMode.Clamp, false);

            var bindings = AnimationUtility.GetCurveBindings(source);
            for (var i = 0; i < bindings.Length; i++)
            {
                var curve = AnimationUtility.GetEditorCurve(source, bindings[i]);
                if (curve == null)
                {
                    continue;
                }

                var keys = curve.keys;
                var reversed = new Keyframe[keys.Length];
                for (var k = 0; k < keys.Length; k++)
                {
                    var key = keys[keys.Length - 1 - k];
                    reversed[k] = new Keyframe(source.length - key.time, key.value);
                }

                AnimationUtility.SetEditorCurve(clip, bindings[i], new AnimationCurve(reversed));
            }

            var path = ClipsFolder + "/" + name + ".anim";
            if (AssetDatabase.LoadAssetAtPath<AnimationClip>(path) != null)
            {
                AssetDatabase.DeleteAsset(path);
            }

            AssetDatabase.CreateAsset(clip, path);
            return clip;
        }

        private static AnimatorController BuildController(Clips clips)
        {
            if (AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath) != null)
            {
                AssetDatabase.DeleteAsset(ControllerPath);
            }

            var controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
            var machine = controller.layers[0].stateMachine;
            var states = new (string name, AnimationClip clip, Vector3 position)[]
            {
                ("StandingIdle", clips.StandingIdle, new Vector3(0f, 120f, 0f)),
                ("SittingIdle", clips.SittingIdle, new Vector3(260f, 0f, 0f)),
                ("SittingTalking", clips.SittingTalking, new Vector3(260f, 120f, 0f)),
                ("Walk", clips.Walk, new Vector3(520f, 120f, 0f)),
                ("StandUp", clips.StandUp, new Vector3(520f, 240f, 0f)),
                ("SitDown", clips.SitDown, new Vector3(780f, 0f, 0f))
            };

            AnimatorState sittingIdle = null;
            for (var i = 0; i < states.Length; i++)
            {
                var state = machine.AddState(states[i].name, states[i].position);
                state.motion = states[i].clip;
                if (states[i].name == "SittingIdle")
                {
                    sittingIdle = state;
                }
            }

            machine.defaultState = sittingIdle;
            AssetDatabase.SaveAssets();
            return controller;
        }

        private static GameObject BuildPrefab(
            AnimatorController controller,
            Material bodyMaterial,
            Material hairMaterial)
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath);
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(model);
            instance.name = "AssistantModel";

            var animator = instance.GetComponent<Animator>();
            if (animator == null)
            {
                animator = instance.AddComponent<Animator>();
            }

            animator.runtimeAnimatorController = controller;
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;

            foreach (var renderer in instance.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                var isHair = renderer.name.IndexOf("Hair", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                             renderer.name.IndexOf("Eyelash", System.StringComparison.OrdinalIgnoreCase) >= 0;
                renderer.sharedMaterial = isHair ? hairMaterial : bodyMaterial;
                renderer.updateWhenOffscreen = true;
            }

            if (AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath) != null)
            {
                AssetDatabase.DeleteAsset(PrefabPath);
            }

            PrefabUtility.SaveAsPrefabAsset(instance, PrefabPath);
            Object.DestroyImmediate(instance);
            return AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
        }

        private static void WireDefinition(GameObject prefab)
        {
            var definition = AssetDatabase.LoadAssetAtPath<FiveDaysOfHaze.Documents.AssistantDefinition>(DefinitionPath);
            if (definition == null)
            {
                Debug.LogWarning("Assistant definition missing: " + DefinitionPath);
                return;
            }

            var serialized = new SerializedObject(definition);
            var property = serialized.FindProperty("modelPrefab");
            if (property != null)
            {
                property.objectReferenceValue = prefab;
                serialized.ApplyModifiedProperties();
                EditorUtility.SetDirty(definition);
            }
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
            {
                return;
            }

            var parent = Path.GetDirectoryName(path)?.Replace('\\', '/');
            var name = Path.GetFileName(path);
            if (!string.IsNullOrEmpty(parent) && !string.IsNullOrEmpty(name))
            {
                AssetDatabase.CreateFolder(parent, name);
            }
        }
    }
}
