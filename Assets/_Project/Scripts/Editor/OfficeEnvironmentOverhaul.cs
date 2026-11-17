using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace FiveDaysOfHaze.Editor
{
    /// <summary>
    /// Upgrades Office scene materials with real CC0 PBR textures and replaces
    /// primitive cube/cylinder environment props (excluding desk items) with
    /// open-source 3D models.
    /// </summary>
    public static class OfficeEnvironmentOverhaul
    {
        private const string ScenePath = "Assets/_Project/Scenes/Office.unity";
        private const string MatRoot = "Assets/_Project/Art/Materials/Office";
        private const string MaskRoot = "Assets/_Project/Art/GeneratedMasks";
        private const string PolyHavenTex = "Assets/_Project/Art/ThirdParty/PolyHaven";
        private const string AmbientCgTex = "Assets/_Project/Art/ThirdParty/AmbientCG";
        private const string PolyHavenMod = "Assets/_Project/Art/ThirdParty/PolyHavenModels";
        private const string PolyPizzaMod = "Assets/_Project/Art/ThirdParty/PolyPizza";
        private const string KenneyMod = "Assets/_Project/Art/ThirdParty/KenneyFurniture";

        private struct PbrSpec
        {
            public string MatName;
            public string DiffPath;
            public string NorPath;
            public string RoughPath;
            public string AoPath;
            public Color Tint;
            public Vector2 Tiling;
            public float BumpScale;
            public float Metallic;
            public float SmoothnessScale;
            public float AoStrength;
        }

        private struct AnchorPlacement
        {
            public string Name;
            public string AssetPath;
            public Vector3 Position;
            public Vector3 RotationEuler;
            public float TargetHeight;
            public float TargetWidth;
            public float TargetDepth;
            public bool AddCollider;
            public bool CastShadows;
            public string SnapMode; // "floor", "surface_y", "wall_z_plus", "wall_z_minus", "wall_x_plus", "wall_x_minus", "ceiling"
        }

        [MenuItem("Tools/Five Days of Haze/Apply Office PBR & Open-Source Props")]
        public static void ApplyAll()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogError("[OfficeOverhaul] Exit Play Mode before applying.");
                return;
            }

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            Directory.CreateDirectory(MaskRoot);

            ConfigureNormalMaps();
            ApplyPbrMaterials();
            ReplaceEnvironmentProps(scene);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[OfficeOverhaul] Applied PBR textures and open-source 3D props cleanly.");
        }

        private static void ConfigureNormalMaps()
        {
            string[] roots = { PolyHavenTex, AmbientCgTex, PolyHavenMod };
            var paths = new List<string>();
            foreach (string root in roots)
            {
                if (!Directory.Exists(root))
                {
                    continue;
                }

                foreach (string file in Directory.GetFiles(root, "*.*", SearchOption.AllDirectories))
                {
                    if (file.EndsWith(".meta", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    string lower = Path.GetFileName(file).ToLowerInvariant();
                    if (lower.Contains("_nor_") || lower.Contains("normalgl"))
                    {
                        paths.Add(file.Replace('\\', '/'));
                    }
                }
            }

            bool changed = false;
            foreach (string assetPath in paths)
            {
                var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
                if (importer != null && importer.textureType != TextureImporterType.NormalMap)
                {
                    importer.textureType = TextureImporterType.NormalMap;
                    importer.SaveAndReimport();
                    changed = true;
                }
            }

            if (changed)
            {
                AssetDatabase.Refresh();
            }
        }

        private static void ApplyPbrMaterials()
        {
            PbrSpec[] specs =
            {
                new PbrSpec
                {
                    MatName = "Office_Floor.mat",
                    DiffPath = PolyHavenTex + "/floor_tiles_06/floor_tiles_06_diff_1k.jpg",
                    NorPath = PolyHavenTex + "/floor_tiles_06/floor_tiles_06_nor_gl_1k.jpg",
                    RoughPath = PolyHavenTex + "/floor_tiles_06/floor_tiles_06_rough_1k.jpg",
                    AoPath = PolyHavenTex + "/floor_tiles_06/floor_tiles_06_ao_1k.jpg",
                    Tint = new Color(0.68f, 0.68f, 0.66f, 1f),
                    Tiling = new Vector2(8f, 7.5f),
                    BumpScale = 0.7f,
                    Metallic = 0f,
                    SmoothnessScale = 0.7f,
                    AoStrength = 0.7f
                },
                new PbrSpec
                {
                    MatName = "Office_Wall.mat",
                    DiffPath = PolyHavenTex + "/painted_plaster_wall/painted_plaster_wall_diff_2k.jpg",
                    NorPath = PolyHavenTex + "/painted_plaster_wall/painted_plaster_wall_nor_gl_2k.jpg",
                    RoughPath = PolyHavenTex + "/painted_plaster_wall/painted_plaster_wall_rough_2k.jpg",
                    AoPath = PolyHavenTex + "/painted_plaster_wall/painted_plaster_wall_ao_2k.jpg",
                    Tint = new Color(0.76f, 0.72f, 0.65f, 1f),
                    Tiling = new Vector2(2.6f, 1.4f),
                    BumpScale = 0.55f,
                    Metallic = 0f,
                    SmoothnessScale = 0.45f,
                    AoStrength = 0.6f
                },
                new PbrSpec
                {
                    MatName = "Office_WallDark.mat",
                    DiffPath = PolyHavenTex + "/painted_plaster_wall/painted_plaster_wall_diff_2k.jpg",
                    NorPath = PolyHavenTex + "/painted_plaster_wall/painted_plaster_wall_nor_gl_2k.jpg",
                    RoughPath = PolyHavenTex + "/painted_plaster_wall/painted_plaster_wall_rough_2k.jpg",
                    AoPath = PolyHavenTex + "/painted_plaster_wall/painted_plaster_wall_ao_2k.jpg",
                    Tint = new Color(0.42f, 0.41f, 0.38f, 1f),
                    Tiling = new Vector2(2.5f, 1.5f),
                    BumpScale = 0.55f,
                    Metallic = 0f,
                    SmoothnessScale = 0.45f,
                    AoStrength = 0.6f
                },
                new PbrSpec
                {
                    MatName = "Office_Ceiling.mat",
                    DiffPath = PolyHavenTex + "/white_stucco/white_stucco_diff_1k.jpg",
                    NorPath = PolyHavenTex + "/white_stucco/white_stucco_nor_gl_1k.jpg",
                    RoughPath = PolyHavenTex + "/white_stucco/white_stucco_rough_1k.jpg",
                    AoPath = PolyHavenTex + "/white_stucco/white_stucco_ao_1k.jpg",
                    Tint = new Color(0.68f, 0.68f, 0.66f, 1f),
                    Tiling = new Vector2(5f, 5f),
                    BumpScale = 0.45f,
                    Metallic = 0f,
                    SmoothnessScale = 0.35f,
                    AoStrength = 0.55f
                },
                new PbrSpec
                {
                    MatName = "Office_Wood.mat",
                    DiffPath = PolyHavenTex + "/wood_table_001/wood_table_001_diff_2k.jpg",
                    NorPath = PolyHavenTex + "/wood_table_001/wood_table_001_nor_gl_2k.jpg",
                    RoughPath = PolyHavenTex + "/wood_table_001/wood_table_001_rough_2k.jpg",
                    AoPath = PolyHavenTex + "/wood_table_001/wood_table_001_ao_2k.jpg",
                    Tint = new Color(0.72f, 0.64f, 0.56f, 1f),
                    Tiling = new Vector2(1.6f, 1.6f),
                    BumpScale = 0.65f,
                    Metallic = 0f,
                    SmoothnessScale = 0.85f,
                    AoStrength = 0.65f
                },
                new PbrSpec
                {
                    MatName = "Office_WoodDark.mat",
                    DiffPath = PolyHavenTex + "/dark_wood/dark_wood_diff_1k.jpg",
                    NorPath = PolyHavenTex + "/dark_wood/dark_wood_nor_gl_1k.jpg",
                    RoughPath = PolyHavenTex + "/dark_wood/dark_wood_rough_1k.jpg",
                    AoPath = PolyHavenTex + "/dark_wood/dark_wood_ao_1k.jpg",
                    Tint = new Color(0.58f, 0.50f, 0.44f, 1f),
                    Tiling = new Vector2(2f, 2f),
                    BumpScale = 0.6f,
                    Metallic = 0f,
                    SmoothnessScale = 0.8f,
                    AoStrength = 0.6f
                },
                new PbrSpec
                {
                    MatName = "Office_Rug.mat",
                    DiffPath = PolyHavenTex + "/poly_wool_herringbone/poly_wool_herringbone_diff_1k.jpg",
                    NorPath = PolyHavenTex + "/poly_wool_herringbone/poly_wool_herringbone_nor_gl_1k.jpg",
                    RoughPath = PolyHavenTex + "/poly_wool_herringbone/poly_wool_herringbone_rough_1k.jpg",
                    AoPath = PolyHavenTex + "/poly_wool_herringbone/poly_wool_herringbone_ao_1k.jpg",
                    Tint = new Color(0.38f, 0.21f, 0.19f, 1f),
                    Tiling = new Vector2(4.5f, 3.2f),
                    BumpScale = 0.75f,
                    Metallic = 0f,
                    SmoothnessScale = 0.35f,
                    AoStrength = 0.75f
                },
                new PbrSpec
                {
                    MatName = "Office_Fabric.mat",
                    DiffPath = PolyHavenTex + "/fabric_pattern_07/fabric_pattern_07_col_1_1k.jpg",
                    NorPath = PolyHavenTex + "/fabric_pattern_07/fabric_pattern_07_nor_gl_1k.jpg",
                    RoughPath = PolyHavenTex + "/fabric_pattern_07/fabric_pattern_07_rough_1k.jpg",
                    AoPath = PolyHavenTex + "/fabric_pattern_07/fabric_pattern_07_ao_1k.jpg",
                    Tint = new Color(0.45f, 0.50f, 0.56f, 1f),
                    Tiling = new Vector2(3f, 3f),
                    BumpScale = 0.6f,
                    Metallic = 0f,
                    SmoothnessScale = 0.35f,
                    AoStrength = 0.65f
                },
                new PbrSpec
                {
                    MatName = "Office_Metal.mat",
                    DiffPath = PolyHavenTex + "/metal_plate/metal_plate_diff_2k.jpg",
                    NorPath = PolyHavenTex + "/metal_plate/metal_plate_nor_gl_2k.jpg",
                    RoughPath = PolyHavenTex + "/metal_plate/metal_plate_rough_2k.jpg",
                    AoPath = PolyHavenTex + "/metal_plate/metal_plate_ao_2k.jpg",
                    Tint = new Color(0.62f, 0.64f, 0.66f, 1f),
                    Tiling = new Vector2(2f, 2f),
                    BumpScale = 0.45f,
                    Metallic = 0.78f,
                    SmoothnessScale = 0.9f,
                    AoStrength = 0.6f
                },
                new PbrSpec
                {
                    MatName = "Office_Plastic.mat",
                    DiffPath = null,
                    NorPath = PolyHavenTex + "/scuba_suede/scuba_suede_nor_gl_1k.jpg",
                    RoughPath = PolyHavenTex + "/scuba_suede/scuba_suede_rough_1k.jpg",
                    AoPath = null,
                    Tint = new Color(0.06f, 0.065f, 0.072f, 1f),
                    Tiling = new Vector2(4f, 4f),
                    BumpScale = 0.14f,
                    Metallic = 0.05f,
                    SmoothnessScale = 0.55f,
                    AoStrength = 0f
                },
                new PbrSpec
                {
                    MatName = "Office_LampShade.mat",
                    DiffPath = PolyHavenTex + "/scuba_suede/scuba_suede_diff_1k.jpg",
                    NorPath = PolyHavenTex + "/scuba_suede/scuba_suede_nor_gl_1k.jpg",
                    RoughPath = PolyHavenTex + "/scuba_suede/scuba_suede_rough_1k.jpg",
                    AoPath = null,
                    Tint = new Color(0.55f, 0.38f, 0.22f, 1f),
                    Tiling = new Vector2(2f, 2f),
                    BumpScale = 0.35f,
                    Metallic = 0f,
                    SmoothnessScale = 0.4f,
                    AoStrength = 0f
                },
                new PbrSpec
                {
                    MatName = "Office_Paper.mat",
                    DiffPath = AmbientCgTex + "/Paper001/Paper001_2K-JPG_Color.jpg",
                    NorPath = AmbientCgTex + "/Paper001/Paper001_2K-JPG_NormalGL.jpg",
                    RoughPath = AmbientCgTex + "/Paper001/Paper001_2K-JPG_Roughness.jpg",
                    AoPath = null,
                    Tint = new Color(0.84f, 0.81f, 0.73f, 1f),
                    Tiling = new Vector2(1f, 1f),
                    BumpScale = 0.25f,
                    Metallic = 0f,
                    SmoothnessScale = 0.3f,
                    AoStrength = 0f
                },
                new PbrSpec
                {
                    MatName = "Office_PaperOld.mat",
                    DiffPath = AmbientCgTex + "/Paper001/Paper001_2K-JPG_Color.jpg",
                    NorPath = AmbientCgTex + "/Paper001/Paper001_2K-JPG_NormalGL.jpg",
                    RoughPath = AmbientCgTex + "/Paper001/Paper001_2K-JPG_Roughness.jpg",
                    AoPath = null,
                    Tint = new Color(0.72f, 0.66f, 0.54f, 1f),
                    Tiling = new Vector2(1f, 1f),
                    BumpScale = 0.35f,
                    Metallic = 0f,
                    SmoothnessScale = 0.25f,
                    AoStrength = 0f
                }
            };

            foreach (PbrSpec spec in specs)
            {
                ApplyMaterialSpec(spec);
            }
        }

        private static void ApplyMaterialSpec(PbrSpec spec)
        {
            string matPath = MatRoot + "/" + spec.MatName;
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (mat == null)
            {
                Debug.LogWarning("[OfficeOverhaul] Missing material: " + matPath);
                return;
            }

            if (mat.HasProperty("_BaseColor"))
            {
                mat.SetColor("_BaseColor", spec.Tint);
            }

            Texture2D diff = LoadTexFallback(spec.DiffPath);
            if (mat.HasProperty("_BaseMap"))
            {
                mat.SetTexture("_BaseMap", diff);
                mat.SetTextureScale("_BaseMap", spec.Tiling);
            }

            Texture2D nor = LoadTexFallback(spec.NorPath);
            if (nor != null && mat.HasProperty("_BumpMap"))
            {
                mat.SetTexture("_BumpMap", nor);
                mat.SetTextureScale("_BumpMap", spec.Tiling);
                mat.SetFloat("_BumpScale", spec.BumpScale);
                mat.EnableKeyword("_NORMALMAP");
            }
            else if (mat.HasProperty("_BumpMap"))
            {
                mat.SetTexture("_BumpMap", null);
                mat.DisableKeyword("_NORMALMAP");
            }

            Texture2D ao = LoadTexFallback(spec.AoPath);
            if (ao != null && mat.HasProperty("_OcclusionMap"))
            {
                mat.SetTexture("_OcclusionMap", ao);
                mat.SetFloat("_OcclusionStrength", spec.AoStrength);
                mat.EnableKeyword("_OCCLUSIONMAP");
            }

            Texture2D mask = BuildUrpMetallicMask(Path.GetFileNameWithoutExtension(spec.MatName), spec.RoughPath, spec.Metallic, spec.SmoothnessScale);
            if (mask != null && mat.HasProperty("_MetallicGlossMap"))
            {
                mat.SetTexture("_MetallicGlossMap", mask);
                mat.SetFloat("_Metallic", 1f);
                mat.SetFloat("_Smoothness", 1f);
                if (mat.HasProperty("_SmoothnessTextureChannel"))
                {
                    mat.SetFloat("_SmoothnessTextureChannel", 0f);
                }
                mat.EnableKeyword("_METALLICSPECGLOSSMAP");
            }

            EditorUtility.SetDirty(mat);
        }

        private static Texture2D LoadTexFallback(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                return null;
            }

            Texture2D direct = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (direct != null)
            {
                return direct;
            }

            string dir = Path.GetDirectoryName(path);
            string baseFile = Path.GetFileNameWithoutExtension(path);
            if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir))
            {
                return null;
            }

            string stem = baseFile.Replace("_diff_1k", "").Replace("_col_1_1k", "");
            foreach (string candidate in Directory.GetFiles(dir, "*.jpg"))
            {
                string cLower = Path.GetFileName(candidate).ToLowerInvariant();
                if ((path.Contains("diff") || path.Contains("_col")) && (cLower.Contains("diff") || cLower.Contains("col")))
                {
                    return AssetDatabase.LoadAssetAtPath<Texture2D>(candidate.Replace('\\', '/'));
                }
                if (path.Contains("nor_gl") && cLower.Contains("nor_gl"))
                {
                    return AssetDatabase.LoadAssetAtPath<Texture2D>(candidate.Replace('\\', '/'));
                }
                if (path.Contains("rough") && cLower.Contains("rough"))
                {
                    return AssetDatabase.LoadAssetAtPath<Texture2D>(candidate.Replace('\\', '/'));
                }
                if (path.Contains("_ao_") && cLower.Contains("_ao_"))
                {
                    return AssetDatabase.LoadAssetAtPath<Texture2D>(candidate.Replace('\\', '/'));
                }
            }

            Debug.LogWarning("[OfficeOverhaul] Texture not found: " + path + " (stem=" + stem + ")");
            return null;
        }

        private static Texture2D BuildUrpMetallicMask(string name, string roughPath, float metallic01, float smoothnessScale)
        {
            string resolved = ResolveRoughPath(roughPath);
            if (string.IsNullOrEmpty(resolved) || !File.Exists(resolved))
            {
                return null;
            }

            var src = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            if (!src.LoadImage(File.ReadAllBytes(resolved)))
            {
                UnityEngine.Object.DestroyImmediate(src);
                return null;
            }

            int targetSize = Mathf.Min(512, src.width);
            Color32[] srcPixels = src.GetPixels32();
            int srcW = src.width;
            int srcH = src.height;
            UnityEngine.Object.DestroyImmediate(src);

            var dst = new Texture2D(targetSize, targetSize, TextureFormat.RGBA32, false);
            var outPixels = new Color32[targetSize * targetSize];
            byte metalB = (byte)Mathf.Clamp(Mathf.RoundToInt(metallic01 * 255f), 0, 255);

            for (int y = 0; y < targetSize; y++)
            {
                int sy = (y * srcH) / targetSize;
                for (int x = 0; x < targetSize; x++)
                {
                    int sx = (x * srcW) / targetSize;
                    Color32 p = srcPixels[sy * srcW + sx];
                    float rough = p.r / 255f;
                    float smooth = Mathf.Clamp01((1f - rough) * smoothnessScale);
                    byte smoothB = (byte)Mathf.RoundToInt(smooth * 255f);
                    outPixels[y * targetSize + x] = new Color32(metalB, metalB, metalB, smoothB);
                }
            }

            dst.SetPixels32(outPixels);
            dst.Apply();

            string outPath = MaskRoot + "/" + name + "_mask.png";
            File.WriteAllBytes(outPath, dst.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(dst);

            AssetDatabase.ImportAsset(outPath, ImportAssetOptions.ForceUpdate);
            var importer = AssetImporter.GetAtPath(outPath) as TextureImporter;
            if (importer != null && importer.sRGBTexture)
            {
                importer.sRGBTexture = false;
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Texture2D>(outPath);
        }

        private static string ResolveRoughPath(string roughPath)
        {
            if (string.IsNullOrEmpty(roughPath))
            {
                return null;
            }
            if (File.Exists(roughPath))
            {
                return roughPath;
            }

            string dir = Path.GetDirectoryName(roughPath);
            if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir))
            {
                foreach (string f in Directory.GetFiles(dir, "*.jpg"))
                {
                    if (f.ToLowerInvariant().Contains("rough"))
                    {
                        return f;
                    }
                }
            }

            return null;
        }

        private static void ReplaceEnvironmentProps(Scene scene)
        {
            GameObject room = FindRoot(scene, "Room");
            GameObject furniture = FindRoot(scene, "Furniture");
            GameObject props = FindRoot(scene, "Props");
            if (room == null || furniture == null || props == null)
            {
                Debug.LogError("[OfficeOverhaul] Missing Room, Furniture, or Props root.");
                return;
            }

            // Clean any previous run's Env_* container so re-running is idempotent
            DestroyChild(room.transform, "Ceiling_Panel_C");
            DestroyChild(room.transform, "Hall_PosterFrame");
            DestroyChild(room.transform, "Hall_Poster");
            DestroyMatchingPrefix(room.transform, "Env_");

            // Remove primitive non-desk Furniture items (keep Desk_*, Monitor_*, Keyboard*, Rug!)
            string[] keepFurniture =
            {
                "Rug", "Desk_Top", "Desk_Leg_FL", "Desk_Leg_FR", "Desk_Leg_BL", "Desk_Leg_BR", "Desk_Panel",
                "Monitor_Body", "Monitor_Screen", "Monitor_Stand", "Monitor_StandNeck", "Keyboard", "Keyboard_Keys"
            };
            RemoveExcept(furniture.transform, keepFurniture);

            // Remove primitive non-desk Props items (keep Document_*, Stamp_*, Phone_*, Lamp_*)
            string[] keepPropsPrefixes = { "Document_", "Stamp_", "Phone_", "Lamp_" };
            RemoveExceptPrefixes(props.transform, keepPropsPrefixes);

            // Create clean sub-containers
            Transform envFurniture = EnsureContainer(furniture.transform, "Env_OpenSourceFurniture");
            Transform envRoom = EnsureContainer(room.transform, "Env_OpenSourceFixtures");

            // 1. Lounge Sofa & Coffee Table (Right Side, facing -X into room)
            GameObject sofa = PlaceModel(envFurniture, new AnchorPlacement
            {
                Name = "Env_Sofa",
                AssetPath = PolyHavenMod + "/sofa_02/sofa_02_1k.gltf",
                Position = new Vector3(4.32f, 0f, -1.90f),
                RotationEuler = new Vector3(0f, -90f, 0f),
                TargetHeight = 0.78f,
                AddCollider = true,
                CastShadows = true,
                SnapMode = "floor"
            });

            GameObject coffeeTable = PlaceModel(envFurniture, new AnchorPlacement
            {
                Name = "Env_CoffeeTable",
                AssetPath = PolyHavenMod + "/modern_coffee_table_01/modern_coffee_table_01_1k.gltf",
                Position = new Vector3(3.15f, 0f, -1.90f),
                RotationEuler = new Vector3(0f, 0f, 0f),
                TargetHeight = 0.42f,
                AddCollider = true,
                CastShadows = true,
                SnapMode = "floor"
            });

            float coffeeTopY = coffeeTable != null ? GetBounds(coffeeTable).max.y : 0.42f;

            // Coffee Mug & Notepads resting flush on coffee table
            PlaceModel(envFurniture, new AnchorPlacement
            {
                Name = "Env_CoffeeMug",
                AssetPath = PolyPizzaMod + "/Coffee_Cup_PolyByGoogle.glb",
                Position = new Vector3(3.12f, coffeeTopY, -1.60f),
                RotationEuler = new Vector3(0f, 35f, 0f),
                TargetHeight = 0.11f,
                AddCollider = false,
                CastShadows = true,
                SnapMode = "surface_y"
            });

            PlaceModel(envFurniture, new AnchorPlacement
            {
                Name = "Env_CoffeeTable_Notepads",
                AssetPath = PolyHavenMod + "/office_notepads/office_notepads_1k.gltf",
                Position = new Vector3(3.18f, coffeeTopY, -2.18f),
                RotationEuler = new Vector3(0f, 22f, 0f),
                TargetWidth = 0.34f,
                AddCollider = false,
                CastShadows = true,
                SnapMode = "surface_y"
            });

            // Lounge Guest Armchair angled toward coffee table
            PlaceModel(envFurniture, new AnchorPlacement
            {
                Name = "Env_LoungeArmchair",
                AssetPath = PolyHavenMod + "/modern_arm_chair_01/modern_arm_chair_01_1k.gltf",
                Position = new Vector3(2.25f, 0f, -2.85f),
                RotationEuler = new Vector3(0f, 32f, 0f),
                TargetHeight = 0.96f,
                AddCollider = true,
                CastShadows = true,
                SnapMode = "floor"
            });

            // 2. Standing Fan (North-Right corner by window) & Ceiling Fan
            PlaceModel(envFurniture, new AnchorPlacement
            {
                Name = "Env_StandingFan",
                AssetPath = PolyPizzaMod + "/Standing_Fan_Neko.glb",
                Position = new Vector3(4.38f, 0f, 2.82f),
                RotationEuler = new Vector3(0f, -55f, 0f),
                TargetHeight = 1.40f,
                AddCollider = true,
                CastShadows = true,
                SnapMode = "floor"
            });

            PlaceModel(envRoom, new AnchorPlacement
            {
                Name = "Env_CeilingFan",
                AssetPath = PolyHavenMod + "/ceiling_fan/ceiling_fan_1k.gltf",
                Position = new Vector3(0.00f, 2.995f, -1.30f),
                RotationEuler = new Vector3(0f, 18f, 0f),
                TargetWidth = 1.32f,
                AddCollider = false,
                CastShadows = false,
                SnapMode = "ceiling"
            });

            // 3. Potted Plant in Window Corner
            PlaceModel(envFurniture, new AnchorPlacement
            {
                Name = "Env_PottedPlant",
                AssetPath = PolyHavenMod + "/potted_plant_02/potted_plant_02_1k.gltf",
                Position = new Vector3(3.32f, 0f, 2.86f),
                RotationEuler = new Vector3(0f, -25f, 0f),
                TargetHeight = 0.88f,
                AddCollider = true,
                CastShadows = true,
                SnapMode = "floor"
            });

            // 4. Right Wall Filing Cabinet (replaced Cube cabinet with Poly Haven drawer_cabinet)
            PlaceModel(envFurniture, new AnchorPlacement
            {
                Name = "Env_DrawerCabinet",
                AssetPath = PolyHavenMod + "/drawer_cabinet/drawer_cabinet_1k.gltf",
                Position = new Vector3(4.88f, 0f, 1.35f),
                RotationEuler = new Vector3(0f, -90f, 0f),
                TargetHeight = 1.85f,
                AddCollider = true,
                CastShadows = true,
                SnapMode = "wall_x_minus"
            });

            PlaceModel(envFurniture, new AnchorPlacement
            {
                Name = "Env_Cabinet_Books",
                AssetPath = PolyHavenMod + "/book_encyclopedia_set_01/book_encyclopedia_set_01_1k.gltf",
                Position = new Vector3(4.65f, 1.07f, 1.35f),
                RotationEuler = new Vector3(0f, -90f, 0f),
                TargetHeight = 0.24f,
                AddCollider = false,
                CastShadows = true,
                SnapMode = "surface_y"
            });

            // 5. Left Wall Bookshelf + Books & Archive Cardboard Boxes
            GameObject shelf = PlaceModel(envFurniture, new AnchorPlacement
            {
                Name = "Env_Bookshelf",
                AssetPath = PolyHavenMod + "/wooden_bookshelf_worn/wooden_bookshelf_worn_1k.gltf",
                Position = new Vector3(-4.88f, 0f, 0.45f),
                RotationEuler = new Vector3(0f, 90f, 0f),
                TargetHeight = 2.05f,
                AddCollider = true,
                CastShadows = true,
                SnapMode = "wall_x_plus"
            });

            // Place books inside the bookshelf cavity cleanly
            float[] shelfHeights = { 0.44f, 0.87f, 1.30f, 1.72f };
            for (int i = 0; i < shelfHeights.Length; i++)
            {
                PlaceModel(envFurniture, new AnchorPlacement
                {
                    Name = "Env_Books_Set_" + i,
                    AssetPath = PolyHavenMod + "/book_encyclopedia_set_01/book_encyclopedia_set_01_1k.gltf",
                    Position = new Vector3(-4.58f, shelfHeights[i], 0.15f + (i % 2) * 0.48f),
                    RotationEuler = new Vector3(0f, 90f, 0f),
                    TargetHeight = 0.24f,
                    AddCollider = false,
                    CastShadows = true,
                    SnapMode = "surface_y"
                });
            }

            PlaceModel(envFurniture, new AnchorPlacement
            {
                Name = "Env_Bookshelf_Binders",
                AssetPath = PolyHavenMod + "/binder_notebook/binder_notebook_1k.gltf",
                Position = new Vector3(-4.58f, 1.30f, 0.48f),
                RotationEuler = new Vector3(0f, 90f, 0f),
                TargetWidth = 0.26f,
                AddCollider = false,
                CastShadows = true,
                SnapMode = "surface_y"
            });

            // Stacked Archive Cardboard Boxes next to Bookshelf
            GameObject box0 = PlaceModel(envFurniture, new AnchorPlacement
            {
                Name = "Env_ArchiveBox_0",
                AssetPath = PolyHavenMod + "/cardboard_box_01/cardboard_box_01_1k.gltf",
                Position = new Vector3(-4.56f, 0f, -0.75f),
                RotationEuler = new Vector3(0f, 84f, 0f),
                TargetHeight = 0.36f,
                AddCollider = true,
                CastShadows = true,
                SnapMode = "floor"
            });
            float box0Top = box0 != null ? GetBounds(box0).max.y : 0.36f;

            PlaceModel(envFurniture, new AnchorPlacement
            {
                Name = "Env_ArchiveBox_1",
                AssetPath = PolyHavenMod + "/cardboard_box_01/cardboard_box_01_1k.gltf",
                Position = new Vector3(-4.56f, box0Top, -0.76f),
                RotationEuler = new Vector3(0f, 96f, 0f),
                TargetHeight = 0.34f,
                AddCollider = false,
                CastShadows = true,
                SnapMode = "surface_y"
            });

            PlaceModel(envFurniture, new AnchorPlacement
            {
                Name = "Env_ArchiveBox_2",
                AssetPath = PolyHavenMod + "/cardboard_box_01/cardboard_box_01_1k.gltf",
                Position = new Vector3(-4.54f, 0f, -1.30f),
                RotationEuler = new Vector3(0f, 92f, 0f),
                TargetHeight = 0.36f,
                AddCollider = true,
                CastShadows = true,
                SnapMode = "floor"
            });

            // 6. Front Wall Credenza + Standing Photo Frame + Notepads
            GameObject credenza = PlaceModel(envFurniture, new AnchorPlacement
            {
                Name = "Env_Credenza",
                AssetPath = PolyHavenMod + "/modern_wooden_cabinet/modern_wooden_cabinet_1k.gltf",
                Position = new Vector3(1.00f, 0f, -5.03f),
                RotationEuler = new Vector3(0f, 0f, 0f),
                TargetHeight = 0.78f,
                AddCollider = true,
                CastShadows = true,
                SnapMode = "wall_z_plus"
            });

            float credenzaTop = credenza != null ? GetBounds(credenza).max.y : 0.78f;

            PlaceModel(envFurniture, new AnchorPlacement
            {
                Name = "Env_Credenza_PhotoFrame",
                AssetPath = PolyHavenMod + "/standing_picture_frame_01/standing_picture_frame_01_1k.gltf",
                Position = new Vector3(1.75f, credenzaTop, -4.76f),
                RotationEuler = new Vector3(0f, -15f, 0f),
                TargetHeight = 0.26f,
                AddCollider = false,
                CastShadows = true,
                SnapMode = "surface_y"
            });

            PlaceModel(envFurniture, new AnchorPlacement
            {
                Name = "Env_Credenza_Notepads",
                AssetPath = PolyHavenMod + "/office_notepads/office_notepads_1k.gltf",
                Position = new Vector3(0.35f, credenzaTop, -4.74f),
                RotationEuler = new Vector3(0f, 6f, 0f),
                TargetWidth = 0.45f,
                AddCollider = false,
                CastShadows = true,
                SnapMode = "surface_y"
            });

            // 7. Printer Side Table + Office Printer/Copier (Front-Left corner)
            GameObject printerStand = PlaceModel(envFurniture, new AnchorPlacement
            {
                Name = "Env_PrinterStand",
                AssetPath = PolyHavenMod + "/side_table_01/side_table_01_1k.gltf",
                Position = new Vector3(-4.35f, 0f, -4.35f),
                RotationEuler = new Vector3(0f, 90f, 0f),
                TargetHeight = 0.68f,
                AddCollider = true,
                CastShadows = true,
                SnapMode = "floor"
            });

            float standTop = printerStand != null ? GetBounds(printerStand).max.y : 0.68f;
            PlaceModel(envFurniture, new AnchorPlacement
            {
                Name = "Env_Printer",
                AssetPath = PolyPizzaMod + "/Office_Printer_Copier__Bruno_Oliveira.glb",
                Position = new Vector3(-4.35f, standTop, -4.35f),
                RotationEuler = new Vector3(0f, 45f, 0f),
                TargetHeight = 0.46f,
                AddCollider = true,
                CastShadows = true,
                SnapMode = "surface_y"
            });

            // 8. Floor Lamp, Coat Rack & Trash Bin
            PlaceModel(envFurniture, new AnchorPlacement
            {
                Name = "Env_FloorLamp",
                AssetPath = PolyPizzaMod + "/Light_Floor_Quaternius.glb",
                Position = new Vector3(4.52f, 0f, -3.35f),
                RotationEuler = new Vector3(0f, -135f, 0f),
                TargetHeight = 1.65f,
                AddCollider = true,
                CastShadows = true,
                SnapMode = "floor"
            });

            PlaceModel(envFurniture, new AnchorPlacement
            {
                Name = "Env_CoatRack",
                AssetPath = KenneyMod + "/coatRackStanding.fbx",
                Position = new Vector3(-1.45f, 0f, -4.60f),
                RotationEuler = new Vector3(0f, 20f, 0f),
                TargetHeight = 1.75f,
                AddCollider = true,
                CastShadows = true,
                SnapMode = "floor"
            });

            PlaceModel(envFurniture, new AnchorPlacement
            {
                Name = "Env_TrashBin",
                AssetPath = KenneyMod + "/trashcan.fbx",
                Position = new Vector3(-1.55f, 0f, 1.45f),
                RotationEuler = new Vector3(0f, 0f, 0f),
                TargetHeight = 0.44f,
                AddCollider = true,
                CastShadows = true,
                SnapMode = "floor"
            });

            // 9. Wall Fixtures: Clock, Notice Cork Board, Framed Art, Wall Sconce, AC, Ceiling Lights
            PlaceModel(envRoom, new AnchorPlacement
            {
                Name = "Env_WallClock",
                AssetPath = PolyHavenMod + "/wall_clock/wall_clock_1k.gltf",
                Position = new Vector3(1.00f, 2.35f, -5.04f),
                RotationEuler = new Vector3(0f, 0f, 0f),
                TargetHeight = 0.38f,
                AddCollider = false,
                CastShadows = true,
                SnapMode = "wall_z_plus"
            });

            PlaceModel(envRoom, new AnchorPlacement
            {
                Name = "Env_NoticeBoard",
                AssetPath = PolyPizzaMod + "/Message_Board_PolyByGoogle.glb",
                Position = new Vector3(-4.89f, 1.72f, -2.35f),
                RotationEuler = new Vector3(0f, 0f, 0f),
                TargetHeight = 0.88f,
                AddCollider = false,
                CastShadows = true,
                SnapMode = "wall_x_plus"
            });

            PlaceModel(envRoom, new AnchorPlacement
            {
                Name = "Env_WallFrame_Right",
                AssetPath = PolyHavenMod + "/hanging_picture_frame_02/hanging_picture_frame_02_1k.gltf",
                Position = new Vector3(4.89f, 1.72f, -1.90f),
                RotationEuler = new Vector3(0f, -90f, 0f),
                TargetHeight = 0.62f,
                AddCollider = false,
                CastShadows = true,
                SnapMode = "wall_x_minus"
            });

            PlaceModel(envRoom, new AnchorPlacement
            {
                Name = "Env_WallFrame_Hall",
                AssetPath = PolyHavenMod + "/hanging_picture_frame_02/hanging_picture_frame_02_1k.gltf",
                Position = new Vector3(-2.60f, 1.72f, -7.04f),
                RotationEuler = new Vector3(0f, 0f, 0f),
                TargetWidth = 0.72f,
                AddCollider = false,
                CastShadows = true,
                SnapMode = "wall_z_plus"
            });

            PlaceModel(envRoom, new AnchorPlacement
            {
                Name = "Env_WallSconce",
                AssetPath = PolyHavenMod + "/industrial_wall_sconce/industrial_wall_sconce_1k.gltf",
                Position = new Vector3(-4.89f, 2.05f, 2.30f),
                RotationEuler = new Vector3(0f, 90f, 0f),
                TargetHeight = 0.36f,
                AddCollider = false,
                CastShadows = false,
                SnapMode = "wall_x_plus"
            });

            PlaceModel(envRoom, new AnchorPlacement
            {
                Name = "Env_AirConditioner",
                AssetPath = PolyPizzaMod + "/AC_5KohLH0xc8d.glb",
                Position = new Vector3(-2.25f, 2.58f, 3.29f),
                RotationEuler = Vector3.zero,
                TargetWidth = 1.15f,
                AddCollider = false,
                CastShadows = true,
                SnapMode = "wall_z_minus"
            });

            Vector3[] ceilingLightPos =
            {
                new Vector3(-1.10f, 2.995f, 0.45f),
                new Vector3(1.30f, 2.995f, 0.45f),
                new Vector3(0.00f, 2.995f, -3.25f)
            };

            for (int i = 0; i < ceilingLightPos.Length; i++)
            {
                PlaceModel(envRoom, new AnchorPlacement
                {
                    Name = "Env_CeilingLight_" + i,
                    AssetPath = PolyHavenMod + "/mounted_fluorescent_lights/mounted_fluorescent_lights_1k.gltf",
                    Position = ceilingLightPos[i],
                    RotationEuler = Vector3.zero,
                    TargetWidth = 1.35f,
                    AddCollider = false,
                    CastShadows = false,
                    SnapMode = "ceiling"
                });
            }
        }

        private static GameObject PlaceModel(Transform parent, AnchorPlacement cfg)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(cfg.AssetPath);
            if (prefab == null)
            {
                Debug.LogWarning("[OfficeOverhaul] Model not found: " + cfg.AssetPath);
                return null;
            }

            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            instance.name = cfg.Name;
            instance.transform.position = Vector3.zero;
            instance.transform.rotation = Quaternion.Euler(cfg.RotationEuler);
            instance.transform.localScale = Vector3.one;

            Bounds b = GetBounds(instance);
            float scale = 1f;
            if (cfg.TargetHeight > 0f && b.size.y > 0.0001f)
            {
                scale = cfg.TargetHeight / b.size.y;
            }
            else if (cfg.TargetWidth > 0f && b.size.x > 0.0001f)
            {
                scale = cfg.TargetWidth / b.size.x;
            }
            else if (cfg.TargetDepth > 0f && b.size.z > 0.0001f)
            {
                scale = cfg.TargetDepth / b.size.z;
            }

            instance.transform.localScale = Vector3.one * scale;
            b = GetBounds(instance);

            Vector3 offset = Vector3.zero;
            switch (cfg.SnapMode)
            {
                case "floor":
                    offset = new Vector3(cfg.Position.x - b.center.x, cfg.Position.y - b.min.y, cfg.Position.z - b.center.z);
                    break;
                case "surface_y":
                    offset = new Vector3(cfg.Position.x - b.center.x, cfg.Position.y - b.min.y, cfg.Position.z - b.center.z);
                    break;
                case "ceiling":
                    offset = new Vector3(cfg.Position.x - b.center.x, cfg.Position.y - b.max.y, cfg.Position.z - b.center.z);
                    break;
                case "wall_z_plus":
                    offset = new Vector3(cfg.Position.x - b.center.x, cfg.SnapMode == "wall_z_plus" && cfg.Position.y == 0f ? -b.min.y : (cfg.Position.y - b.center.y), cfg.Position.z - b.min.z);
                    break;
                case "wall_z_minus":
                    offset = new Vector3(cfg.Position.x - b.center.x, cfg.Position.y - b.center.y, cfg.Position.z - b.max.z);
                    break;
                case "wall_x_plus":
                    offset = new Vector3(cfg.Position.x - b.min.x, cfg.Position.y == 0f ? -b.min.y : (cfg.Position.y - b.center.y), cfg.Position.z - b.center.z);
                    break;
                case "wall_x_minus":
                    offset = new Vector3(cfg.Position.x - b.max.x, cfg.Position.y == 0f ? -b.min.y : (cfg.Position.y - b.center.y), cfg.Position.z - b.center.z);
                    break;
                default:
                    offset = cfg.Position - b.center;
                    break;
            }

            instance.transform.position += offset;

            if (!cfg.CastShadows)
            {
                foreach (Renderer r in instance.GetComponentsInChildren<Renderer>(true))
                {
                    r.shadowCastingMode = ShadowCastingMode.Off;
                }
            }

            if (cfg.AddCollider)
            {
                Bounds finalBounds = GetBounds(instance);
                BoxCollider col = instance.AddComponent<BoxCollider>();
                col.center = instance.transform.InverseTransformPoint(finalBounds.center);
                Vector3 ls = instance.transform.lossyScale;
                col.size = new Vector3(
                    finalBounds.size.x / Mathf.Max(0.001f, Mathf.Abs(ls.x)),
                    finalBounds.size.y / Mathf.Max(0.001f, Mathf.Abs(ls.y)),
                    finalBounds.size.z / Mathf.Max(0.001f, Mathf.Abs(ls.z)));
            }

            return instance;
        }

        private static Bounds GetBounds(GameObject go)
        {
            Renderer[] renderers = go.GetComponentsInChildren<Renderer>(true);
            var b = new Bounds(go.transform.position, Vector3.zero);
            bool any = false;
            foreach (Renderer r in renderers)
            {
                if (!any)
                {
                    b = r.bounds;
                    any = true;
                }
                else
                {
                    b.Encapsulate(r.bounds);
                }
            }
            return b;
        }

        private static GameObject FindRoot(Scene scene, string name)
        {
            foreach (GameObject r in scene.GetRootGameObjects())
            {
                if (r.name == name)
                {
                    return r;
                }
            }
            return null;
        }

        private static Transform EnsureContainer(Transform parent, string name)
        {
            Transform existing = parent.Find(name);
            if (existing != null)
            {
                UnityEngine.Object.DestroyImmediate(existing.gameObject);
            }

            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            return go.transform;
        }

        private static void DestroyChild(Transform parent, string name)
        {
            Transform t = parent.Find(name);
            if (t != null)
            {
                UnityEngine.Object.DestroyImmediate(t.gameObject);
            }
        }

        private static void DestroyMatchingPrefix(Transform parent, string prefix)
        {
            for (int i = parent.childCount - 1; i >= 0; i--)
            {
                Transform c = parent.GetChild(i);
                if (c.name.StartsWith(prefix, StringComparison.Ordinal))
                {
                    UnityEngine.Object.DestroyImmediate(c.gameObject);
                }
            }
        }

        private static void RemoveExcept(Transform parent, string[] keepNames)
        {
            var keep = new HashSet<string>(keepNames, StringComparer.Ordinal);
            for (int i = parent.childCount - 1; i >= 0; i--)
            {
                Transform c = parent.GetChild(i);
                if (!keep.Contains(c.name))
                {
                    UnityEngine.Object.DestroyImmediate(c.gameObject);
                }
            }
        }

        private static void RemoveExceptPrefixes(Transform parent, string[] keepPrefixes)
        {
            for (int i = parent.childCount - 1; i >= 0; i--)
            {
                Transform c = parent.GetChild(i);
                bool keep = false;
                foreach (string p in keepPrefixes)
                {
                    if (c.name.StartsWith(p, StringComparison.Ordinal))
                    {
                        keep = true;
                        break;
                    }
                }

                if (!keep)
                {
                    UnityEngine.Object.DestroyImmediate(c.gameObject);
                }
            }
        }
    }
}
