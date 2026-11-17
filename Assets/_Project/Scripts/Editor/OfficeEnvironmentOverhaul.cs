using System;
using System.Collections.Generic;
using System.IO;
using FiveDaysOfHaze.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace FiveDaysOfHaze.Editor
{
    /// <summary>
    /// Upgrades Office scene materials with dark-themed CC0 PBR textures, replaces
    /// primitive environment props (excluding desk items) with open-source 3D models,
    /// aligns lighting to 3D fixtures, and wires fan rotation & government frame art.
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
        private const string GarudaSealPath = "Assets/_Project/UI/Generated/GovSeal_Garuda.png";
        private const string GovStampCirclePath = "Assets/_Project/UI/Generated/GovStamp_Circle.png";
        private const string SignaturePath = "Assets/_Project/UI/Generated/Signature.png";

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
            public string SnapMode;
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
            SyncLightingToFixtures(scene);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[OfficeOverhaul] Applied dark-themed PBR textures, aligned lights, spinning fans, and government frames.");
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
            // Darker, moody noir bureaucracy palette matching Five Days of Haze
            PbrSpec[] specs =
            {
                new PbrSpec
                {
                    MatName = "Office_Floor.mat",
                    DiffPath = PolyHavenTex + "/floor_tiles_06/floor_tiles_06_diff_1k.jpg",
                    NorPath = PolyHavenTex + "/floor_tiles_06/floor_tiles_06_nor_gl_1k.jpg",
                    RoughPath = PolyHavenTex + "/floor_tiles_06/floor_tiles_06_rough_1k.jpg",
                    AoPath = PolyHavenTex + "/floor_tiles_06/floor_tiles_06_ao_1k.jpg",
                    Tint = new Color(0.34f, 0.33f, 0.31f, 1f),
                    Tiling = new Vector2(8f, 7.5f),
                    BumpScale = 0.7f,
                    Metallic = 0f,
                    SmoothnessScale = 0.62f,
                    AoStrength = 0.75f
                },
                new PbrSpec
                {
                    MatName = "Office_Wall.mat",
                    DiffPath = PolyHavenTex + "/painted_plaster_wall/painted_plaster_wall_diff_2k.jpg",
                    NorPath = PolyHavenTex + "/painted_plaster_wall/painted_plaster_wall_nor_gl_2k.jpg",
                    RoughPath = PolyHavenTex + "/painted_plaster_wall/painted_plaster_wall_rough_2k.jpg",
                    AoPath = PolyHavenTex + "/painted_plaster_wall/painted_plaster_wall_ao_2k.jpg",
                    Tint = new Color(0.42f, 0.39f, 0.34f, 1f),
                    Tiling = new Vector2(2.6f, 1.4f),
                    BumpScale = 0.55f,
                    Metallic = 0f,
                    SmoothnessScale = 0.35f,
                    AoStrength = 0.65f
                },
                new PbrSpec
                {
                    MatName = "Office_WallDark.mat",
                    DiffPath = PolyHavenTex + "/painted_plaster_wall/painted_plaster_wall_diff_2k.jpg",
                    NorPath = PolyHavenTex + "/painted_plaster_wall/painted_plaster_wall_nor_gl_2k.jpg",
                    RoughPath = PolyHavenTex + "/painted_plaster_wall/painted_plaster_wall_rough_2k.jpg",
                    AoPath = PolyHavenTex + "/painted_plaster_wall/painted_plaster_wall_ao_2k.jpg",
                    Tint = new Color(0.24f, 0.23f, 0.21f, 1f),
                    Tiling = new Vector2(2.5f, 1.5f),
                    BumpScale = 0.55f,
                    Metallic = 0f,
                    SmoothnessScale = 0.35f,
                    AoStrength = 0.65f
                },
                new PbrSpec
                {
                    MatName = "Office_Ceiling.mat",
                    DiffPath = PolyHavenTex + "/white_stucco/white_stucco_diff_1k.jpg",
                    NorPath = PolyHavenTex + "/white_stucco/white_stucco_nor_gl_1k.jpg",
                    RoughPath = PolyHavenTex + "/white_stucco/white_stucco_rough_1k.jpg",
                    AoPath = PolyHavenTex + "/white_stucco/white_stucco_ao_1k.jpg",
                    Tint = new Color(0.26f, 0.26f, 0.25f, 1f),
                    Tiling = new Vector2(5f, 5f),
                    BumpScale = 0.45f,
                    Metallic = 0f,
                    SmoothnessScale = 0.28f,
                    AoStrength = 0.6f
                },
                new PbrSpec
                {
                    MatName = "Office_Wood.mat",
                    DiffPath = PolyHavenTex + "/wood_table_001/wood_table_001_diff_2k.jpg",
                    NorPath = PolyHavenTex + "/wood_table_001/wood_table_001_nor_gl_2k.jpg",
                    RoughPath = PolyHavenTex + "/wood_table_001/wood_table_001_rough_2k.jpg",
                    AoPath = PolyHavenTex + "/wood_table_001/wood_table_001_ao_2k.jpg",
                    Tint = new Color(0.50f, 0.39f, 0.30f, 1f),
                    Tiling = new Vector2(1.6f, 1.6f),
                    BumpScale = 0.65f,
                    Metallic = 0f,
                    SmoothnessScale = 0.78f,
                    AoStrength = 0.7f
                },
                new PbrSpec
                {
                    MatName = "Office_WoodDark.mat",
                    DiffPath = PolyHavenTex + "/dark_wood/dark_wood_diff_1k.jpg",
                    NorPath = PolyHavenTex + "/dark_wood/dark_wood_nor_gl_1k.jpg",
                    RoughPath = PolyHavenTex + "/dark_wood/dark_wood_rough_1k.jpg",
                    AoPath = PolyHavenTex + "/dark_wood/dark_wood_ao_1k.jpg",
                    Tint = new Color(0.32f, 0.24f, 0.18f, 1f),
                    Tiling = new Vector2(2f, 2f),
                    BumpScale = 0.6f,
                    Metallic = 0f,
                    SmoothnessScale = 0.72f,
                    AoStrength = 0.65f
                },
                new PbrSpec
                {
                    MatName = "Office_Rug.mat",
                    DiffPath = PolyHavenTex + "/poly_wool_herringbone/poly_wool_herringbone_diff_1k.jpg",
                    NorPath = PolyHavenTex + "/poly_wool_herringbone/poly_wool_herringbone_nor_gl_1k.jpg",
                    RoughPath = PolyHavenTex + "/poly_wool_herringbone/poly_wool_herringbone_rough_1k.jpg",
                    AoPath = PolyHavenTex + "/poly_wool_herringbone/poly_wool_herringbone_ao_1k.jpg",
                    Tint = new Color(0.28f, 0.15f, 0.14f, 1f),
                    Tiling = new Vector2(4.5f, 3.2f),
                    BumpScale = 0.75f,
                    Metallic = 0f,
                    SmoothnessScale = 0.28f,
                    AoStrength = 0.75f
                },
                new PbrSpec
                {
                    MatName = "Office_Fabric.mat",
                    DiffPath = PolyHavenTex + "/fabric_pattern_07/fabric_pattern_07_col_1_1k.jpg",
                    NorPath = PolyHavenTex + "/fabric_pattern_07/fabric_pattern_07_nor_gl_1k.jpg",
                    RoughPath = PolyHavenTex + "/fabric_pattern_07/fabric_pattern_07_rough_1k.jpg",
                    AoPath = PolyHavenTex + "/fabric_pattern_07/fabric_pattern_07_ao_1k.jpg",
                    Tint = new Color(0.32f, 0.36f, 0.40f, 1f),
                    Tiling = new Vector2(3f, 3f),
                    BumpScale = 0.6f,
                    Metallic = 0f,
                    SmoothnessScale = 0.3f,
                    AoStrength = 0.65f
                },
                new PbrSpec
                {
                    MatName = "Office_Metal.mat",
                    DiffPath = PolyHavenTex + "/metal_plate/metal_plate_diff_2k.jpg",
                    NorPath = PolyHavenTex + "/metal_plate/metal_plate_nor_gl_2k.jpg",
                    RoughPath = PolyHavenTex + "/metal_plate/metal_plate_rough_2k.jpg",
                    AoPath = PolyHavenTex + "/metal_plate/metal_plate_ao_2k.jpg",
                    Tint = new Color(0.44f, 0.46f, 0.48f, 1f),
                    Tiling = new Vector2(2f, 2f),
                    BumpScale = 0.45f,
                    Metallic = 0.78f,
                    SmoothnessScale = 0.82f,
                    AoStrength = 0.65f
                },
                new PbrSpec
                {
                    MatName = "Office_Plastic.mat",
                    DiffPath = null,
                    NorPath = PolyHavenTex + "/scuba_suede/scuba_suede_nor_gl_1k.jpg",
                    RoughPath = PolyHavenTex + "/scuba_suede/scuba_suede_rough_1k.jpg",
                    AoPath = null,
                    Tint = new Color(0.055f, 0.060f, 0.068f, 1f),
                    Tiling = new Vector2(4f, 4f),
                    BumpScale = 0.14f,
                    Metallic = 0.05f,
                    SmoothnessScale = 0.5f,
                    AoStrength = 0f
                },
                new PbrSpec
                {
                    MatName = "Office_LampShade.mat",
                    DiffPath = PolyHavenTex + "/scuba_suede/scuba_suede_diff_1k.jpg",
                    NorPath = PolyHavenTex + "/scuba_suede/scuba_suede_nor_gl_1k.jpg",
                    RoughPath = PolyHavenTex + "/scuba_suede/scuba_suede_rough_1k.jpg",
                    AoPath = null,
                    Tint = new Color(0.52f, 0.35f, 0.20f, 1f),
                    Tiling = new Vector2(2f, 2f),
                    BumpScale = 0.35f,
                    Metallic = 0f,
                    SmoothnessScale = 0.35f,
                    AoStrength = 0f
                },
                new PbrSpec
                {
                    MatName = "Office_Paper.mat",
                    DiffPath = AmbientCgTex + "/Paper001/Paper001_2K-JPG_Color.jpg",
                    NorPath = AmbientCgTex + "/Paper001/Paper001_2K-JPG_NormalGL.jpg",
                    RoughPath = AmbientCgTex + "/Paper001/Paper001_2K-JPG_Roughness.jpg",
                    AoPath = null,
                    Tint = new Color(0.80f, 0.77f, 0.69f, 1f),
                    Tiling = new Vector2(1f, 1f),
                    BumpScale = 0.25f,
                    Metallic = 0f,
                    SmoothnessScale = 0.28f,
                    AoStrength = 0f
                },
                new PbrSpec
                {
                    MatName = "Office_PaperOld.mat",
                    DiffPath = AmbientCgTex + "/Paper001/Paper001_2K-JPG_Color.jpg",
                    NorPath = AmbientCgTex + "/Paper001/Paper001_2K-JPG_NormalGL.jpg",
                    RoughPath = AmbientCgTex + "/Paper001/Paper001_2K-JPG_Roughness.jpg",
                    AoPath = null,
                    Tint = new Color(0.66f, 0.60f, 0.49f, 1f),
                    Tiling = new Vector2(1f, 1f),
                    BumpScale = 0.35f,
                    Metallic = 0f,
                    SmoothnessScale = 0.22f,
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
            if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir))
            {
                return null;
            }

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

            DestroyChild(room.transform, "Ceiling_Panel_C");
            DestroyChild(room.transform, "Hall_PosterFrame");
            DestroyChild(room.transform, "Hall_Poster");
            DestroyMatchingPrefix(room.transform, "Env_");

            string[] keepFurniture =
            {
                "Rug", "Desk_Top", "Desk_Leg_FL", "Desk_Leg_FR", "Desk_Leg_BL", "Desk_Leg_BR", "Desk_Panel",
                "Monitor_Body", "Monitor_Screen", "Monitor_Stand", "Monitor_StandNeck", "Keyboard", "Keyboard_Keys"
            };
            RemoveExcept(furniture.transform, keepFurniture);

            string[] keepPropsPrefixes = { "Document_", "Stamp_", "Phone_", "Lamp_" };
            RemoveExceptPrefixes(props.transform, keepPropsPrefixes);
            ApplyDeskDocumentMaterials(props.transform);

            Transform envFurniture = EnsureContainer(furniture.transform, "Env_OpenSourceFurniture");
            Transform envRoom = EnsureContainer(room.transform, "Env_OpenSourceFixtures");

            Material darkWoodMat = AssetDatabase.LoadAssetAtPath<Material>(MatRoot + "/Office_WoodDark.mat");
            Material metalMat = AssetDatabase.LoadAssetAtPath<Material>(MatRoot + "/Office_Metal.mat");
            Material fanBodyMat = CreateSolidOrTexturedMaterial("Office_FanDarkMetal.mat", new Color(0.18f, 0.20f, 0.22f, 1f), 0.72f, 0.55f);
            Material fanBladeMat = CreateSolidOrTexturedMaterial("Office_FanBladeMetal.mat", new Color(0.28f, 0.30f, 0.33f, 1f), 0.80f, 0.65f);
            Material copierBodyMat = CreateSolidOrTexturedMaterial("Office_CopierDarkBody.mat", new Color(0.32f, 0.31f, 0.29f, 1f), 0.12f, 0.38f);
            Material fluorescentTubeMat = CreateEmissiveMaterial("Office_FluorescentTube.mat", new Color(0.82f, 0.88f, 0.96f, 1f), new Color(1.35f, 1.50f, 1.75f, 1f));
            Material invisibleGlassMat = CreateInvisibleCutoutMaterial("Office_InvisibleGlass.mat");

            Material govPlaqueMat = CreateFrameArtworkMaterial("Office_GovPlaqueArt.mat", GenerateGovPlaqueTexture());
            Material credenzaPhotoMat = CreateFrameArtworkMaterial("Office_CredenzaPhotoArt.mat", GenerateCredenzaPhotoTexture());
            Material wallRightArtMat = CreateFrameArtworkMaterial("Office_WallRightArt.mat", GenerateWallRightChartTexture());
            Material wallHallArtMat = CreateFrameArtworkMaterial("Office_WallHallArt.mat", GenerateWallHallMapTexture());

            // 1. Lounge Sofa & Coffee Table (No transparent paper clutter!)
            PlaceModel(envFurniture, new AnchorPlacement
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

            PlaceModel(envFurniture, new AnchorPlacement
            {
                Name = "Env_CoffeeMug",
                AssetPath = PolyPizzaMod + "/Coffee_Cup_PolyByGoogle.glb",
                Position = new Vector3(3.14f, coffeeTopY, -1.65f),
                RotationEuler = new Vector3(0f, 35f, 0f),
                TargetHeight = 0.11f,
                AddCollider = false,
                CastShadows = true,
                SnapMode = "surface_y"
            });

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

            // 2. Dark Industrial Standing Fan (Spinning!) & Ceiling Fan (Spinning!)
            GameObject standingFan = PlaceModel(envFurniture, new AnchorPlacement
            {
                Name = "Env_StandingFan",
                AssetPath = PolyPizzaMod + "/Standing_Fan_Neko.glb",
                Position = new Vector3(4.38f, 0f, 2.82f),
                RotationEuler = new Vector3(0f, 138f, 0f),
                TargetHeight = 1.40f,
                AddCollider = true,
                CastShadows = true,
                SnapMode = "floor"
            });
            ConfigureStandingFan(standingFan, fanBodyMat, fanBladeMat);

            GameObject ceilingFan = PlaceModel(envRoom, new AnchorPlacement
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
            ConfigureCeilingFan(ceilingFan);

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

            // 4. Right Wall Filing Cabinet + Books on exact shelf heights (1.08m & 1.43m)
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
                Name = "Env_Cabinet_Books_0",
                AssetPath = PolyHavenMod + "/book_encyclopedia_set_01/book_encyclopedia_set_01_1k.gltf",
                Position = new Vector3(4.65f, 1.08f, 1.32f),
                RotationEuler = new Vector3(0f, -90f, 0f),
                TargetHeight = 0.23f,
                AddCollider = false,
                CastShadows = true,
                SnapMode = "surface_y"
            });

            PlaceModel(envFurniture, new AnchorPlacement
            {
                Name = "Env_Cabinet_Books_1",
                AssetPath = PolyHavenMod + "/book_encyclopedia_set_01/book_encyclopedia_set_01_1k.gltf",
                Position = new Vector3(4.65f, 1.43f, 1.42f),
                RotationEuler = new Vector3(0f, -90f, 0f),
                TargetHeight = 0.22f,
                AddCollider = false,
                CastShadows = true,
                SnapMode = "surface_y"
            });

            // 5. Left Wall Bookshelf + Books seated at EXACT wooden shelf board heights (NO open notebook underneath!)
            PlaceModel(envFurniture, new AnchorPlacement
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

            float[] exactShelfBoardY = { 0.375f, 0.65f, 0.94f, 1.25f, 1.64f };
            float[] shelfZOffsets = { 0.22f, 0.62f, 0.28f, 0.58f, 0.35f };
            for (int i = 0; i < exactShelfBoardY.Length; i++)
            {
                PlaceModel(envFurniture, new AnchorPlacement
                {
                    Name = "Env_Books_Set_" + i,
                    AssetPath = PolyHavenMod + "/book_encyclopedia_set_01/book_encyclopedia_set_01_1k.gltf",
                    Position = new Vector3(-4.58f, exactShelfBoardY[i], shelfZOffsets[i]),
                    RotationEuler = new Vector3(0f, 90f, 0f),
                    TargetHeight = 0.23f,
                    AddCollider = false,
                    CastShadows = true,
                    SnapMode = "surface_y"
                });
            }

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

            // 6. Front Wall Credenza + Standing Photo Frame (with BPBD Satgas photo, facing into room, NO transparent paper!)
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

            GameObject standingFrame = PlaceModel(envFurniture, new AnchorPlacement
            {
                Name = "Env_Credenza_PhotoFrame",
                AssetPath = PolyHavenMod + "/standing_picture_frame_01/standing_picture_frame_01_1k.gltf",
                Position = new Vector3(1.68f, credenzaTop, -4.74f),
                RotationEuler = new Vector3(0f, 108f, 0f),
                TargetHeight = 0.27f,
                AddCollider = false,
                CastShadows = true,
                SnapMode = "surface_y"
            });
            ReplaceFrameMaterials(standingFrame, credenzaPhotoMat, invisibleGlassMat);

            // Closed archival book set on the left side of Credenza (replaces transparent office_notepads)
            PlaceModel(envFurniture, new AnchorPlacement
            {
                Name = "Env_Credenza_Books",
                AssetPath = PolyHavenMod + "/book_encyclopedia_set_01/book_encyclopedia_set_01_1k.gltf",
                Position = new Vector3(0.32f, credenzaTop, -4.74f),
                RotationEuler = new Vector3(0f, 0f, 0f),
                TargetHeight = 0.21f,
                AddCollider = false,
                CastShadows = true,
                SnapMode = "surface_y"
            });

            // 7. Full-Size Floor-Standing Office Photocopier in Front-Left Corner (NO miniature copier on side table!)
            GameObject copier = PlaceModel(envFurniture, new AnchorPlacement
            {
                Name = "Env_Printer",
                AssetPath = PolyPizzaMod + "/Office_Printer_Copier__Bruno_Oliveira.glb",
                Position = new Vector3(-4.32f, 0f, -4.25f),
                RotationEuler = new Vector3(0f, 50f, 0f),
                TargetHeight = 1.06f,
                AddCollider = true,
                CastShadows = true,
                SnapMode = "floor"
            });
            TintModelMaterials(copier, copierBodyMat);

            // 8. Floor Lamp, Dark Wood Coat Rack & Dark Metal Trash Bin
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

            GameObject coatRack = PlaceModel(envFurniture, new AnchorPlacement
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
            TintModelMaterials(coatRack, darkWoodMat);

            GameObject trashBin = PlaceModel(envFurniture, new AnchorPlacement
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
            TintModelMaterials(trashBin, metalMat);

            // 9. Wall Fixtures: Clock, Official Government Wall Plaque (Left Wall), Framed BPBD Chart (Right Wall), Hallway Map, Wall Sconce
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

            // Official Government Wall Plaque (Lambang Pemerintah Daerah & BPBD Kalteng) on Left Wall
            GameObject govPlaque = PlaceModel(envRoom, new AnchorPlacement
            {
                Name = "Env_GovWallPlaque",
                AssetPath = PolyHavenMod + "/hanging_picture_frame_02/hanging_picture_frame_02_1k.gltf",
                Position = new Vector3(-4.89f, 1.76f, -2.20f),
                RotationEuler = new Vector3(0f, 90f, 0f),
                TargetHeight = 0.78f,
                AddCollider = false,
                CastShadows = true,
                SnapMode = "wall_x_plus"
            });
            ReplaceFrameMaterials(govPlaque, govPlaqueMat, invisibleGlassMat);

            GameObject rightFrame = PlaceModel(envRoom, new AnchorPlacement
            {
                Name = "Env_WallFrame_Right",
                AssetPath = PolyHavenMod + "/hanging_picture_frame_02/hanging_picture_frame_02_1k.gltf",
                Position = new Vector3(4.89f, 1.72f, -1.90f),
                RotationEuler = new Vector3(0f, -90f, 0f),
                TargetHeight = 0.64f,
                AddCollider = false,
                CastShadows = true,
                SnapMode = "wall_x_minus"
            });
            ReplaceFrameMaterials(rightFrame, wallRightArtMat, invisibleGlassMat);

            GameObject hallFrame = PlaceModel(envRoom, new AnchorPlacement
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
            ReplaceFrameMaterials(hallFrame, wallHallArtMat, invisibleGlassMat);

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

            // 10. Ceiling Fluorescent Lights aligned 1:1 with Lighting/Ceiling_Fluorescent & Ceiling_Fluorescent_2
            Vector3[] ceilingLightPos =
            {
                new Vector3(0.00f, 2.995f, 0.20f),
                new Vector3(0.00f, 2.995f, -2.80f)
            };

            for (int i = 0; i < ceilingLightPos.Length; i++)
            {
                GameObject cl = PlaceModel(envRoom, new AnchorPlacement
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
                ConfigureFluorescentTubes(cl, fluorescentTubeMat);
            }
        }

        private static void SyncLightingToFixtures(Scene scene)
        {
            GameObject lighting = FindRoot(scene, "Lighting");
            if (lighting == null)
            {
                return;
            }

            // Align ceiling lights directly beneath the 2 ceiling fixtures and tone down for moody dark atmosphere
            SetLight(lighting.transform, "Ceiling_Fluorescent", new Vector3(0.00f, 2.86f, 0.20f), 1.15f, new Color(0.66f, 0.75f, 0.88f, 1f));
            SetLight(lighting.transform, "Ceiling_Fluorescent_2", new Vector3(0.00f, 2.86f, -2.80f), 1.35f, new Color(0.66f, 0.75f, 0.88f, 1f));
            SetLight(lighting.transform, "Shelf_Glow", new Vector3(-4.15f, 1.55f, 0.45f), 1.25f, new Color(1.00f, 0.58f, 0.32f, 1f));
            SetLight(lighting.transform, "Notice_Glow", new Vector3(-4.35f, 1.82f, -2.20f), 0.95f, new Color(1.00f, 0.74f, 0.46f, 1f));
            SetLight(lighting.transform, "Wall_Sconce_Glow", new Vector3(-4.62f, 2.02f, 2.30f), 1.25f, new Color(1.00f, 0.65f, 0.35f, 1f));
            SetLight(lighting.transform, "FloorLamp_Glow", new Vector3(4.52f, 1.52f, -3.35f), 1.45f, new Color(1.00f, 0.68f, 0.40f, 1f));
        }

        private static void SetLight(Transform lightingRoot, string name, Vector3 pos, float intensity, Color color)
        {
            Transform t = lightingRoot.Find(name);
            if (t == null)
            {
                return;
            }

            t.position = pos;
            Light l = t.GetComponent<Light>();
            if (l != null)
            {
                l.intensity = intensity;
                l.color = color;
                EditorUtility.SetDirty(l);
            }
            EditorUtility.SetDirty(t);
        }

        private static void ConfigureStandingFan(GameObject fan, Material bodyMat, Material bladeMat)
        {
            if (fan == null)
            {
                return;
            }

            foreach (MeshRenderer mr in fan.GetComponentsInChildren<MeshRenderer>(true))
            {
                bool isBlade = mr.name.IndexOf("blade", StringComparison.OrdinalIgnoreCase) >= 0;
                mr.sharedMaterial = isBlade ? bladeMat : bodyMat;
                if (isBlade)
                {
                    MeshFilter mf = mr.GetComponent<MeshFilter>();
                    Vector3 pivot = mf != null && mf.sharedMesh != null ? mf.sharedMesh.bounds.center : Vector3.zero;
                    PropSpinController spinner = mr.gameObject.GetComponent<PropSpinController>();
                    if (spinner == null)
                    {
                        spinner = mr.gameObject.AddComponent<PropSpinController>();
                    }
                    spinner.Configure(pivot, Vector3.right, 540f);
                }
            }
        }

        private static void ConfigureCeilingFan(GameObject ceilingFan)
        {
            if (ceilingFan == null)
            {
                return;
            }

            Transform blades = ceilingFan.transform.Find("ceiling_fan_blades");
            if (blades != null)
            {
                PropSpinController spinner = blades.gameObject.GetComponent<PropSpinController>();
                if (spinner == null)
                {
                    spinner = blades.gameObject.AddComponent<PropSpinController>();
                }
                spinner.Configure(Vector3.zero, Vector3.up, 180f);
            }
        }

        private static void ConfigureFluorescentTubes(GameObject fixture, Material tubeMat)
        {
            if (fixture == null || tubeMat == null)
            {
                return;
            }

            foreach (MeshRenderer mr in fixture.GetComponentsInChildren<MeshRenderer>(true))
            {
                if (!mr.name.EndsWith("_a", StringComparison.OrdinalIgnoreCase))
                {
                    mr.sharedMaterial = tubeMat;
                }
            }
        }

        private static void TintModelMaterials(GameObject target, Material mat)
        {
            if (target == null || mat == null)
            {
                return;
            }

            foreach (MeshRenderer mr in target.GetComponentsInChildren<MeshRenderer>(true))
            {
                var mats = mr.sharedMaterials;
                for (int i = 0; i < mats.Length; i++)
                {
                    mats[i] = mat;
                }
                mr.sharedMaterials = mats;
            }
        }

        private static void ReplaceFrameMaterials(GameObject frame, Material artworkMat, Material clearGlassMat)
        {
            if (frame == null || artworkMat == null)
            {
                return;
            }

            foreach (MeshRenderer mr in frame.GetComponentsInChildren<MeshRenderer>(true))
            {
                Material[] mats = mr.sharedMaterials;
                for (int i = 0; i < mats.Length; i++)
                {
                    if (mats[i] == null)
                    {
                        continue;
                    }

                    string mName = mats[i].name.ToLowerInvariant();
                    if (mName.Contains("artwork"))
                    {
                        mats[i] = artworkMat;
                    }
                    else if (mName.Contains("glass") && clearGlassMat != null)
                    {
                        mats[i] = clearGlassMat;
                    }
                }
                mr.sharedMaterials = mats;
            }
        }

        private static Material CreateSolidOrTexturedMaterial(string fileName, Color baseColor, float metallic, float smoothness)
        {
            string path = MatRoot + "/" + fileName;
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                Shader sh = Shader.Find("Universal Render Pipeline/Lit");
                mat = new Material(sh);
                AssetDatabase.CreateAsset(mat, path);
            }

            mat.SetColor("_BaseColor", baseColor);
            mat.SetFloat("_Metallic", metallic);
            mat.SetFloat("_Smoothness", smoothness);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material CreateEmissiveMaterial(string fileName, Color baseColor, Color emissionColor)
        {
            Material mat = CreateSolidOrTexturedMaterial(fileName, baseColor, 0.1f, 0.7f);
            mat.EnableKeyword("_EMISSION");
            if (mat.HasProperty("_EmissionColor"))
            {
                mat.SetColor("_EmissionColor", emissionColor);
            }
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material CreateInvisibleCutoutMaterial(string fileName)
        {
            string path = MatRoot + "/" + fileName;
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                Shader sh = Shader.Find("Universal Render Pipeline/Lit");
                mat = new Material(sh);
                AssetDatabase.CreateAsset(mat, path);
            }

            mat.SetColor("_BaseColor", new Color(0f, 0f, 0f, 0f));
            mat.SetFloat("_AlphaClip", 1f);
            mat.SetFloat("_Cutoff", 0.99f);
            mat.EnableKeyword("_ALPHATEST_ON");
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material CreateFrameArtworkMaterial(string fileName, Texture2D tex)
        {
            Material mat = CreateSolidOrTexturedMaterial(fileName, Color.white, 0f, 0.22f);
            if (mat.HasProperty("_BaseMap"))
            {
                mat.SetTexture("_BaseMap", tex);
            }
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Texture2D GenerateGovPlaqueTexture()
        {
            // Mapped into hanging_picture_frame_02_artwork: u = 0.01..0.99, v = 0.20..0.78
            const int w = 512;
            const int h = 512;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var bg = new Color32(18, 24, 34, 255);
            var gold = new Color32(198, 162, 78, 255);
            var goldDim = new Color32(142, 114, 54, 255);
            var ivory = new Color32(218, 212, 196, 255);

            FillRect(tex, 0, 0, w, h, bg);

            int yMin = Mathf.RoundToInt(0.20f * h);
            int yMax = Mathf.RoundToInt(0.78f * h);
            int uPad = 24;
            int vPad = 16;

            // Double official brass border inside the visible UV window
            DrawBorder(tex, uPad, yMin + vPad, w - uPad * 2, (yMax - yMin) - vPad * 2, 4, gold);
            DrawBorder(tex, uPad + 8, yMin + vPad + 8, w - (uPad + 8) * 2, (yMax - yMin) - (vPad + 8) * 2, 2, goldDim);

            // Stamp Garuda seal in the top-center of the UV window
            StampGarudaCrest(tex, w / 2, yMin + Mathf.RoundToInt((yMax - yMin) * 0.66f), 112);

            // Official title bars ("PEMERINTAH PROVINSI KALIMANTAN TENGAH / BPBD / SATGAS KARHUTLA")
            FillRect(tex, w / 2 - 150, yMin + 86, 300, 10, gold);
            FillRect(tex, w / 2 - 120, yMin + 68, 240, 8, ivory);
            FillRect(tex, w / 2 - 170, yMin + 52, 340, 3, goldDim);
            FillRect(tex, w / 2 - 95, yMin + 36, 190, 6, goldDim);

            return SaveGeneratedTex(tex, "GovPlaque_Art.png");
        }

        private static Texture2D GenerateCredenzaPhotoTexture()
        {
            // Mapped into standing_picture_frame_01_artwork: u = 0.165..0.835, v = 0.002..0.998
            const int w = 512;
            const int h = 512;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);

            for (int y = 0; y < h; y++)
            {
                float t = y / (float)h;
                // Smoky orange-amber dusk sky over dark Kalimantan peat forest silhouette
                Color sky = Color.Lerp(new Color(0.38f, 0.21f, 0.12f), new Color(0.14f, 0.12f, 0.13f), Mathf.Clamp01((t - 0.35f) / 0.65f));
                if (t < 0.38f)
                {
                    // Dark gedung posko & treeline silhouette
                    sky = new Color(0.08f, 0.07f, 0.07f);
                }
                Color32 c = sky;
                for (int x = 0; x < w; x++)
                {
                    tex.SetPixel(x, y, c);
                }
            }

            // Gedung BPBD / Command Post silhouette + watchtower in center (u = 0.165..0.835 -> x = 84..427)
            FillRect(tex, 130, 90, 175, 135, new Color32(28, 26, 25, 255));
            FillRect(tex, 118, 220, 199, 14, new Color32(46, 36, 28, 255));
            // Warm lit windows in the BPBD building
            for (int row = 0; row < 3; row++)
            {
                for (int col = 0; col < 4; col++)
                {
                    Color32 winCol = ((row + col) % 2 == 0) ? new Color32(215, 148, 72, 255) : new Color32(55, 48, 42, 255);
                    FillRect(tex, 146 + col * 38, 115 + row * 34, 22, 18, winCol);
                }
            }

            // Radio/fire watchtower on the right
            FillRect(tex, 345, 90, 8, 195, new Color32(22, 20, 20, 255));
            FillRect(tex, 365, 90, 8, 195, new Color32(22, 20, 20, 255));
            FillRect(tex, 338, 275, 42, 18, new Color32(36, 30, 26, 255));
            FillRect(tex, 355, 293, 6, 32, new Color32(180, 60, 40, 255));

            // Archival photo mat border & bottom brass nameplate
            DrawBorder(tex, 96, 18, 320, 476, 6, new Color32(175, 148, 92, 255));
            FillRect(tex, 110, 28, 292, 52, new Color32(18, 22, 28, 255));
            FillRect(tex, 140, 56, 232, 8, new Color32(204, 172, 94, 255));
            FillRect(tex, 168, 38, 176, 6, new Color32(160, 154, 140, 255));
            StampGarudaCrest(tex, 256, 432, 54);

            return SaveGeneratedTex(tex, "CredenzaPhoto_Art.png");
        }

        private static Texture2D GenerateWallRightChartTexture()
        {
            // Bagan Struktur Komando Satgas Karhutla BPBD Kalteng (u = 0.01..0.99, v = 0.20..0.78)
            const int w = 512;
            const int h = 512;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var bg = new Color32(22, 26, 32, 255);
            var boxFill = new Color32(34, 42, 54, 255);
            var gold = new Color32(196, 160, 82, 255);
            var lineCol = new Color32(130, 112, 68, 255);

            FillRect(tex, 0, 0, w, h, bg);
            int yMin = Mathf.RoundToInt(0.20f * h);
            int yMax = Mathf.RoundToInt(0.78f * h);

            DrawBorder(tex, 20, yMin + 14, w - 40, (yMax - yMin) - 28, 3, gold);
            StampGarudaCrest(tex, w / 2, yMax - 48, 48);

            // Top commander node
            FillRect(tex, w / 2 - 75, yMax - 102, 150, 28, boxFill);
            DrawBorder(tex, w / 2 - 75, yMax - 102, 150, 28, 2, gold);
            FillRect(tex, w / 2 - 55, yMax - 91, 110, 6, gold);

            // Connector lines
            FillRect(tex, w / 2 - 1, yMax - 134, 3, 32, lineCol);
            FillRect(tex, 108, yMax - 134, w - 216, 3, lineCol);

            // 3 Division nodes (PPK BTT, Operasi Darurat, Logistik)
            int[] xs = { 108, w / 2, w - 108 };
            foreach (int cx in xs)
            {
                FillRect(tex, cx - 1, yMax - 154, 3, 20, lineCol);
                FillRect(tex, cx - 58, yMax - 190, 116, 36, boxFill);
                DrawBorder(tex, cx - 58, yMax - 190, 116, 36, 2, gold);
                FillRect(tex, cx - 42, yMax - 174, 84, 6, gold);

                FillRect(tex, cx - 1, yMax - 214, 3, 24, lineCol);
                FillRect(tex, cx - 52, yMax - 246, 104, 32, boxFill);
                DrawBorder(tex, cx - 52, yMax - 246, 104, 32, 1, lineCol);
                FillRect(tex, cx - 36, yMax - 232, 72, 5, lineCol);
            }

            return SaveGeneratedTex(tex, "WallFrameRight_Art.png");
        }

        private static Texture2D GenerateWallHallMapTexture()
        {
            // Peta Zona Rawan Karhutla Kalimantan Tengah (u = 0.01..0.99, v = 0.20..0.78)
            const int w = 512;
            const int h = 512;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var bg = new Color32(20, 24, 28, 255);
            var land = new Color32(38, 46, 38, 255);
            var gold = new Color32(184, 148, 76, 255);
            var red = new Color32(205, 58, 42, 255);

            FillRect(tex, 0, 0, w, h, bg);
            int yMin = Mathf.RoundToInt(0.20f * h);
            int yMax = Mathf.RoundToInt(0.78f * h);

            DrawBorder(tex, 20, yMin + 14, w - 40, (yMax - yMin) - 28, 3, gold);
            FillRect(tex, 95, yMin + 55, 320, 175, land);
            DrawBorder(tex, 95, yMin + 55, 320, 175, 2, gold);

            // Hotspot markers
            FillRect(tex, 165, yMin + 120, 18, 18, red);
            FillRect(tex, 235, yMin + 150, 22, 22, red);
            FillRect(tex, 310, yMin + 95, 16, 16, red);
            FillRect(tex, 280, yMin + 165, 14, 14, red);

            return SaveGeneratedTex(tex, "WallFrameHall_Art.png");
        }

        private static void ApplyDeskDocumentMaterials(Transform propsRoot)
        {
            if (propsRoot == null)
            {
                return;
            }

            Texture2D letterTex = GenerateDeskLetterTexture();
            Texture2D paperNor = AssetDatabase.LoadAssetAtPath<Texture2D>(AmbientCgTex + "/Paper001/Paper001_2K-JPG_NormalGL.jpg");
            Material topLetterMat = CreateFrameArtworkMaterial("Office_DeskLetterTop.mat", letterTex);
            topLetterMat.SetColor("_BaseColor", new Color(0.88f, 0.85f, 0.78f, 1f));
            topLetterMat.SetFloat("_Smoothness", 0.16f);
            if (paperNor != null && topLetterMat.HasProperty("_BumpMap"))
            {
                topLetterMat.SetTexture("_BumpMap", paperNor);
                topLetterMat.SetFloat("_BumpScale", 0.22f);
                topLetterMat.EnableKeyword("_NORMALMAP");
            }
            EditorUtility.SetDirty(topLetterMat);

            Material underSheetMat = CreateFrameArtworkMaterial("Office_DeskLetterUnder.mat", letterTex);
            underSheetMat.SetColor("_BaseColor", new Color(0.76f, 0.71f, 0.60f, 1f));
            underSheetMat.SetFloat("_Smoothness", 0.12f);
            if (paperNor != null && underSheetMat.HasProperty("_BumpMap"))
            {
                underSheetMat.SetTexture("_BumpMap", paperNor);
                underSheetMat.SetFloat("_BumpScale", 0.28f);
                underSheetMat.EnableKeyword("_NORMALMAP");
            }
            EditorUtility.SetDirty(underSheetMat);

            for (int i = 0; i < propsRoot.childCount; i++)
            {
                Transform c = propsRoot.GetChild(i);
                if (!c.name.StartsWith("Document_", StringComparison.Ordinal))
                {
                    continue;
                }

                MeshRenderer mr = c.GetComponent<MeshRenderer>();
                if (mr != null)
                {
                    bool isTop = c.name == "Document_6" || c.name == "Document_5" || c.name == "Document_3" || c.name == "Document_1";
                    mr.sharedMaterial = isTop ? topLetterMat : underSheetMat;
                    EditorUtility.SetDirty(mr);
                }
            }
        }

        private static Texture2D GenerateDeskLetterTexture()
        {
            const int w = 768;
            const int h = 1080;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);

            // Warm off-white archival paper base with subtle fiber variation
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float n = Mathf.PerlinNoise(x * 0.045f, y * 0.045f) * 0.025f;
                    float edge = Mathf.Min(Mathf.Min(x, w - 1 - x), Mathf.Min(y, h - 1 - y)) / 36f;
                    float vig = Mathf.Lerp(0.94f, 1f, Mathf.Clamp01(edge));
                    var c = new Color((0.965f - n) * vig, (0.952f - n) * vig, (0.915f - n) * vig, 1f);
                    tex.SetPixel(x, y, c);
                }
            }

            var ink = new Color32(26, 30, 38, 255);
            var inkBody = new Color32(42, 46, 56, 235);
            var inkMuted = new Color32(68, 74, 86, 215);

            // 1. Top-center Garuda Emblem (Pict 3 style)
            StampSpriteAt(tex, GarudaSealPath, w / 2, h - 92, 82, 82, Color.white);

            // 2. Centered Institution Header ("PEMERINTAH PROVINSI KALIMANTAN TENGAH / BPBD / PALANGKA RAYA")
            DrawSimulatedTextLine(tex, w / 2 - 175, h - 156, 350, 8, ink, 11);
            DrawSimulatedTextLine(tex, w / 2 - 148, h - 172, 296, 8, ink, 9);
            DrawSimulatedTextLine(tex, w / 2 - 64, h - 194, 128, 7, ink, 4);

            // 3. Left-aligned Nomor & Perihal (with underlined Perihal)
            int marginL = 88;
            DrawSimulatedTextLine(tex, marginL, h - 242, 68, 6, inkBody, 2);
            FillRect(tex, marginL + 84, h - 242, 4, 6, inkBody);
            DrawSimulatedTextLine(tex, marginL + 102, h - 242, 186, 6, inkBody, 6);

            DrawSimulatedTextLine(tex, marginL, h - 260, 68, 6, inkBody, 2);
            FillRect(tex, marginL + 84, h - 260, 4, 6, inkBody);
            DrawSimulatedTextLine(tex, marginL + 102, h - 260, 224, 6, ink, 7);
            DrawSimulatedTextLine(tex, marginL + 102, h - 275, 198, 6, ink, 6);
            FillRect(tex, marginL + 102, h - 281, 202, 2, ink);

            // 4. Kepada Yth. Block
            DrawSimulatedTextLine(tex, marginL, h - 314, 92, 6, ink, 3);
            DrawSimulatedTextLine(tex, marginL, h - 330, 218, 6, inkBody, 7);
            DrawSimulatedTextLine(tex, marginL, h - 346, 246, 6, inkBody, 8);
            DrawSimulatedTextLine(tex, marginL, h - 362, 134, 6, inkBody, 4);

            // 5. Opening Paragraph (indented first line, 4 lines)
            int bodyW = w - marginL * 2;
            DrawSimulatedTextLine(tex, marginL + 48, h - 404, bodyW - 48, 6, inkBody, 16);
            DrawSimulatedTextLine(tex, marginL, h - 422, bodyW, 6, inkBody, 18);
            DrawSimulatedTextLine(tex, marginL, h - 440, bodyW - 12, 6, inkBody, 17);
            DrawSimulatedTextLine(tex, marginL, h - 458, bodyW - 140, 6, inkBody, 13);

            // 6. Indented Tabular Details Block (Hari/Tanggal, Pengaju, Nilai, Uraian)
            int tabL = marginL + 48;
            int[] rowY = { h - 494, h - 512, h - 530, h - 548, h - 566 };
            int[] valWidths = { 184, 168, 152, 290, 245 };
            for (int r = 0; r < rowY.Length; r++)
            {
                if (r < 4)
                {
                    DrawSimulatedTextLine(tex, tabL, rowY[r], 96, 6, inkBody, 3);
                    FillRect(tex, tabL + 116, rowY[r], 4, 6, inkBody);
                }
                DrawSimulatedTextLine(tex, tabL + 134, rowY[r], valWidths[r], 6, r == 2 ? ink : inkBody, 7);
            }

            // 7. Closing Paragraph (2 lines)
            DrawSimulatedTextLine(tex, marginL + 48, h - 606, bodyW - 48, 6, inkBody, 16);
            DrawSimulatedTextLine(tex, marginL, h - 624, 210, 6, inkBody, 7);

            // 8. Right-aligned Signature Block + Handwritten Signature + Overlapping Circular Wet-Ink Stamp
            int sigL = w / 2 + 28;
            DrawSimulatedTextLine(tex, sigL, h - 684, 176, 6, inkBody, 6);
            DrawSimulatedTextLine(tex, sigL, h - 700, 192, 6, ink, 6);

            // Handwritten signature & overlapping circular wet-ink stamp
            StampSpriteAt(tex, SignaturePath, sigL + 95, h - 748, 190, 56, new Color(0.06f, 0.12f, 0.28f, 0.92f));
            StampSpriteAt(tex, GovStampCirclePath, sigL - 12, h - 742, 148, 148, new Color(0.24f, 0.16f, 0.54f, 0.78f));

            // Underlined Signer Name & Title
            DrawSimulatedTextLine(tex, sigL, h - 784, 178, 7, ink, 6);
            FillRect(tex, sigL, h - 790, 182, 2, ink);
            DrawSimulatedTextLine(tex, sigL, h - 804, 164, 6, inkBody, 5);
            DrawSimulatedTextLine(tex, sigL - 24, h - 820, 228, 6, inkMuted, 8);

            // 9. Bottom-left Tembusan Block (underlined header + 4 numbered items)
            DrawSimulatedTextLine(tex, marginL, h - 882, 78, 6, ink, 2);
            FillRect(tex, marginL, h - 887, 80, 2, ink);
            DrawSimulatedTextLine(tex, marginL, h - 902, 248, 5, inkMuted, 9);
            DrawSimulatedTextLine(tex, marginL, h - 916, 196, 5, inkMuted, 7);
            DrawSimulatedTextLine(tex, marginL, h - 930, 214, 5, inkMuted, 8);
            DrawSimulatedTextLine(tex, marginL, h - 944, 162, 5, inkMuted, 6);

            // Rotate 180 degrees to match Unity Cube top-face UV orientation on Document_1..6 (rot.y ~ 180)
            Color32[] pixels = tex.GetPixels32();
            Color32[] rotated = new Color32[pixels.Length];
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    rotated[y * w + x] = pixels[(h - 1 - y) * w + (w - 1 - x)];
                }
            }
            tex.SetPixels32(rotated);

            return SaveGeneratedTex(tex, "DeskSuratDinas_Albedo.png");
        }

        private static void DrawSimulatedTextLine(Texture2D tex, int x, int y, int totalWidth, int height, Color32 col, int wordCount)
        {
            int curX = x;
            int endX = x + totalWidth;
            int step = Mathf.Max(14, totalWidth / Mathf.Max(1, wordCount));
            for (int i = 0; i < wordCount && curX < endX; i++)
            {
                int wLen = Mathf.Min(endX - curX, step - 5 + ((i * 7 + y) % 5));
                if (wLen > 3)
                {
                    FillRect(tex, curX, y, wLen, height, col);
                }
                curX += wLen + 5;
            }
        }

        private static void StampSpriteAt(Texture2D dst, string path, int centerX, int centerY, int width, int height, Color tint)
        {
            if (!File.Exists(path))
            {
                return;
            }

            var src = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            if (!src.LoadImage(File.ReadAllBytes(path)))
            {
                UnityEngine.Object.DestroyImmediate(src);
                return;
            }

            int x0 = centerX - width / 2;
            int y0 = centerY - height / 2;
            for (int y = 0; y < height; y++)
            {
                float v = y / (float)height;
                for (int x = 0; x < width; x++)
                {
                    float u = x / (float)width;
                    Color sc = src.GetPixelBilinear(u, v) * tint;
                    if (sc.a > 0.04f)
                    {
                        int dx = x0 + x;
                        int dy = y0 + y;
                        if (dx >= 0 && dx < dst.width && dy >= 0 && dy < dst.height)
                        {
                            Color bg = dst.GetPixel(dx, dy);
                            dst.SetPixel(dx, dy, Color.Lerp(bg, new Color(sc.r, sc.g, sc.b, 1f), sc.a));
                        }
                    }
                }
            }

            UnityEngine.Object.DestroyImmediate(src);
        }

        private static void StampGarudaCrest(Texture2D dst, int centerX, int centerY, int size)
        {
            if (!File.Exists(GarudaSealPath))
            {
                return;
            }

            var seal = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            if (!seal.LoadImage(File.ReadAllBytes(GarudaSealPath)))
            {
                UnityEngine.Object.DestroyImmediate(seal);
                return;
            }

            int x0 = centerX - size / 2;
            int y0 = centerY - size / 2;
            for (int y = 0; y < size; y++)
            {
                float v = y / (float)size;
                for (int x = 0; x < size; x++)
                {
                    float u = x / (float)size;
                    Color sc = seal.GetPixelBilinear(u, v);
                    if (sc.a > 0.05f)
                    {
                        int dx = x0 + x;
                        int dy = y0 + y;
                        if (dx >= 0 && dx < dst.width && dy >= 0 && dy < dst.height)
                        {
                            Color bg = dst.GetPixel(dx, dy);
                            dst.SetPixel(dx, dy, Color.Lerp(bg, sc, sc.a));
                        }
                    }
                }
            }

            UnityEngine.Object.DestroyImmediate(seal);
        }

        private static void FillRect(Texture2D tex, int x, int y, int w, int h, Color32 col)
        {
            int xMax = Mathf.Min(tex.width, x + w);
            int yMax = Mathf.Min(tex.height, y + h);
            int xMin = Mathf.Max(0, x);
            int yMin = Mathf.Max(0, y);
            for (int py = yMin; py < yMax; py++)
            {
                for (int px = xMin; px < xMax; px++)
                {
                    tex.SetPixel(px, py, col);
                }
            }
        }

        private static void DrawBorder(Texture2D tex, int x, int y, int w, int h, int thickness, Color32 col)
        {
            FillRect(tex, x, y, w, thickness, col);
            FillRect(tex, x, y + h - thickness, w, thickness, col);
            FillRect(tex, x, y, thickness, h, col);
            FillRect(tex, x + w - thickness, y, thickness, h, col);
        }

        private static Texture2D SaveGeneratedTex(Texture2D tex, string fileName)
        {
            tex.Apply();
            string outPath = MaskRoot + "/" + fileName;
            File.WriteAllBytes(outPath, tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(outPath, ImportAssetOptions.ForceUpdate);
            return AssetDatabase.LoadAssetAtPath<Texture2D>(outPath);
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

            Vector3 offset;
            switch (cfg.SnapMode)
            {
                case "floor":
                case "surface_y":
                    offset = new Vector3(cfg.Position.x - b.center.x, cfg.Position.y - b.min.y, cfg.Position.z - b.center.z);
                    break;
                case "ceiling":
                    offset = new Vector3(cfg.Position.x - b.center.x, cfg.Position.y - b.max.y, cfg.Position.z - b.center.z);
                    break;
                case "wall_z_plus":
                    offset = new Vector3(cfg.Position.x - b.center.x, cfg.Position.y == 0f ? -b.min.y : (cfg.Position.y - b.center.y), cfg.Position.z - b.min.z);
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
