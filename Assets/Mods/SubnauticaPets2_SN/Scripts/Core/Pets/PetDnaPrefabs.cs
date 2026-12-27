using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Utility;
using UnityEngine;
using UWE;
using static DaftAppleGames.SubnauticaPets.SubnauticaPetsPlugin;

namespace DaftAppleGames.SubnauticaPets.Pets
{
    /// <summary>
    /// Static class for creating the "Pet DNA" collectable objects
    /// </summary>
    internal class PetDnaPrefabs
    {
        private const string PrefabAssetName = "DNASampleTube.prefab";
        private const string EncKey = "PetDna";
        private const string EncPath = "Lifeforms/Fauna";
        private const string DatabankPopupImageAssetName = "PetDnaDataBankPopupImageTexture.png";
        private const string DatabankMainImageAssetName = "PetDnaDataBankMainImageTexture.png";

        private static readonly SpawnLocation[] NoFixedSpawns = new SpawnLocation[0];

        // Fixed DNA clusters are placed beside the existing SN fragment locations. The center
        // is offset from the fragment pivot so the samples do not obstruct scanning the fragment.
        private static readonly SpawnLocation[] AlienRobotFixedSpawns = CreateFixedSpawnClusters(
            Cluster(292.63f, -103.24f, 414.90f, 2),
            Cluster(-381.88f, -122.79f, 623.95f, 3),
            Cluster(-503.13f, -96.74f, -56.38f, 4),
            Cluster(16.01f, -26.85f, -243.06f, 5));

        private static readonly SpawnLocation[] BloodCrawlerFixedSpawns = CreateFixedSpawnClusters(
            Cluster(78.52f, -46.40f, 389.12f, 3),
            Cluster(-1599.49f, -353.97f, 79.63f, 4),
            Cluster(-628.11f, -109.64f, -37.28f, 2, 2));

        private static readonly SpawnLocation[] CaveCrawlerFixedSpawns = CreateFixedSpawnClusters(
            Cluster(-394.39f, -138.44f, 666.46f, 2),
            Cluster(-769.64f, -222.83f, -729.66f, 3),
            Cluster(-1448.19f, -346.24f, 768.21f, 4));

        private static readonly SpawnLocation[] CrabSquidFixedSpawns = CreateFixedSpawnClusters(
            Cluster(85.92f, -33.90f, 128.91f, 2),
            Cluster(-27.72f, -30.77f, -418.56f, 3),
            Cluster(396.70f, -26.90f, -175.90f, 4),
            Cluster(380.36f, -24.60f, -209.09f, 4));

        /// <summary>
        /// Register all prefabs
        /// </summary>
        internal static void RegisterAll()
        {
            // Get the DNA model prefab from the Asset Bundle
            GameObject dnaModelPrefab = ModAssetUtils.GetObjectFromAssetBundle<GameObject>(PrefabAssetName) as GameObject;
            MaterialUtils.ApplySNShaders(dnaModelPrefab);

            // Register DNA spawn prefabs
            AlienRobotDnaPrefab.Register(dnaModelPrefab);
            BloodCrawlerDnaPrefab.Register(dnaModelPrefab);
            CaveCrawlerDnaPrefab.Register(dnaModelPrefab);
            CrabSquidDnaPrefab.Register(dnaModelPrefab);

            ConfigureDataBank();
        }

        /// <summary>
        /// Alien Robot DNA
        /// </summary>
        internal static class AlienRobotDnaPrefab
        {
            internal static PrefabInfo Info;
            private const string TextureAssetName = "AlienRobotDnaStrandTexture.png";
            private const string ClassId = "AlienRobotPetDna";
            private const int FindCount = 1;
            private const float FindProbability = 0.03f;

            /// <summary>
            /// Register Alien Robot DNA
            /// </summary>
            internal static void Register(GameObject dnaModelGameObject)
            {
                Info = RegisterDnaPrefab(ClassId, null, null, TextureAssetName, Color.grey,
                    new LootDistributionData.BiomeData[] {
                    new LootDistributionData.BiomeData { biome = BiomeType.ActiveLavaZone_Chamber_Floor_Far, count = FindCount, probability = FindProbability},
                    new LootDistributionData.BiomeData { biome = BiomeType.ActiveLavaZone_Falls_Floor, count = FindCount, probability = FindProbability},
                    new LootDistributionData.BiomeData { biome = BiomeType.ActiveLavaZone_Falls_Floor_Far, count = FindCount, probability = FindProbability},
                    new LootDistributionData.BiomeData { biome = BiomeType.BloodKelp_CaveFloor, count = FindCount, probability = FindProbability},
                    new LootDistributionData.BiomeData { biome = BiomeType.BloodKelp_TechSite_Scatter, count = FindCount, probability = FindProbability},
                    new LootDistributionData.BiomeData { biome = BiomeType.Dunes_TechSite, count = FindCount, probability = FindProbability},
                    new LootDistributionData.BiomeData { biome = BiomeType.Dunes_TechSite_Scatter, count = FindCount, probability = FindProbability},
                    new LootDistributionData.BiomeData { biome = BiomeType.GrandReef_TechSite_Barrier, count = FindCount, probability = FindProbability},
                    new LootDistributionData.BiomeData { biome = BiomeType.GrandReef_TechSite_Scattered, count = FindCount, probability = FindProbability},
                    new LootDistributionData.BiomeData { biome = BiomeType.GrassyPlateaus_TechSite, count = FindCount, probability = FindProbability},
                    new LootDistributionData.BiomeData { biome = BiomeType.GrassyPlateaus_TechSite_Scattered, count = FindCount, probability = FindProbability},
                    new LootDistributionData.BiomeData { biome = BiomeType.Kelp_CaveFloor, count = FindCount, probability = FindProbability},
                    new LootDistributionData.BiomeData { biome = BiomeType.Kelp_TechSite, count = FindCount, probability = FindProbability},
                    new LootDistributionData.BiomeData { biome = BiomeType.KooshZone_CaveFloor, count = FindCount, probability = FindProbability},
                    new LootDistributionData.BiomeData { biome = BiomeType.KooshZone_TechSite_Scatter, count = FindCount, probability = FindProbability},
                    new LootDistributionData.BiomeData { biome = BiomeType.LostRiverCorridor_LakeFloor, count = FindCount, probability = FindProbability},
                    new LootDistributionData.BiomeData { biome = BiomeType.LostRiverJunction_LakeFloor, count = FindCount, probability = FindProbability},
                    new LootDistributionData.BiomeData { biome = BiomeType.Mountains_TechSite_Scatter, count = FindCount, probability = FindProbability},
                    new LootDistributionData.BiomeData { biome = BiomeType.SafeShallows_TechSite_Scattered, count = FindCount, probability = FindProbability},
                    new LootDistributionData.BiomeData { biome = BiomeType.SparseReef_Techsite_Scatter, count = FindCount, probability = FindProbability},
                    new LootDistributionData.BiomeData { biome = BiomeType.CrashZone_Rock, count = FindCount, probability = FindProbability},
                    }, dnaModelGameObject);
            }
        }

        /// <summary>
        /// Blood Crawler DNA
        /// </summary>
        internal static class BloodCrawlerDnaPrefab
        {
            internal static PrefabInfo Info;
            private const string TextureAssetName = "BloodCrawlerDnaStrandTexture.png";
            private const string ClassId = "BloodCrawlerPetDna";
            private const int FindCount = 1;
            private const float FindProbability = 0.05f;

            /// <summary>
            /// Register Blood Crawler DNA
            /// </summary>
            /// <param name="dnaModelGameObject"></param>
            internal static void Register(GameObject dnaModelGameObject)
            {
                Info = RegisterDnaPrefab(ClassId, null, null, TextureAssetName, Color.red,
                    new LootDistributionData.BiomeData[] {
                        new LootDistributionData.BiomeData { biome = BiomeType.BloodKelp_TrenchFloor, count = FindCount, probability = FindProbability},
                        new LootDistributionData.BiomeData { biome = BiomeType.BloodKelp_CaveFloor, count = FindCount, probability = FindProbability},
                        new LootDistributionData.BiomeData { biome = BiomeType.BonesField_LakePit_Floor, count = FindCount, probability = FindProbability},
                        new LootDistributionData.BiomeData { biome = BiomeType.BonesField_Lake_Floor, count = FindCount, probability = FindProbability},
                        new LootDistributionData.BiomeData { biome = BiomeType.Canyon_Lake_Floor, count = FindCount, probability = FindProbability},
                        new LootDistributionData.BiomeData { biome = BiomeType.Dunes_CaveFloor, count = FindCount, probability = FindProbability},
                        new LootDistributionData.BiomeData { biome = BiomeType.GrandReef_CaveFloor, count = FindCount, probability = FindProbability},
                        new LootDistributionData.BiomeData { biome = BiomeType.GrandReef_TechSite_Scattered, count = FindCount, probability = FindProbability},
                        new LootDistributionData.BiomeData { biome = BiomeType.GrandReef_TechSite_Scattered_Crate_Obsolete, count = FindCount, probability = FindProbability},
                        new LootDistributionData.BiomeData { biome = BiomeType.KooshZone_TechSite, count = FindCount, probability = FindProbability},
                        new LootDistributionData.BiomeData { biome = BiomeType.LostRiverCorridor_LakeFloor, count = FindCount, probability = FindProbability},
                        new LootDistributionData.BiomeData { biome = BiomeType.Mountains_CaveFloor, count = FindCount, probability = FindProbability},
                        new LootDistributionData.BiomeData { biome = BiomeType.Mountains_IslandCaveFloor, count = FindCount, probability = FindProbability},
                        new LootDistributionData.BiomeData { biome = BiomeType.Mountains_TechSite, count = FindCount, probability = FindProbability},
                        new LootDistributionData.BiomeData { biome = BiomeType.MushroomForest_CaveFloor, count = FindCount, probability = FindProbability},
                        new LootDistributionData.BiomeData { biome = BiomeType.MushroomForest_GiantTreeInteriorFloor, count = FindCount, probability = FindProbability},
                        new LootDistributionData.BiomeData { biome = BiomeType.SafeShallows_TechSite_Scattered_Crate_Obsolete, count = FindCount, probability = FindProbability},
                        new LootDistributionData.BiomeData { biome = BiomeType.SkeletonCave_Lake_Floor, count = FindCount, probability = FindProbability},
                        new LootDistributionData.BiomeData { biome = BiomeType.CrashZone_TrenchSand, count = FindCount, probability = FindProbability},
                    }, dnaModelGameObject);
            }
        }

        internal static class CaveCrawlerDnaPrefab
        {
            internal static PrefabInfo Info;
            private const string TextureAssetName = "CaveCrawlerDnaStrandTexture.png";
            private const string ClassId = "CaveCrawlerPetDna";
            private const int FindCount = 1;
            private const float FindProbability = 0.06f;
            internal static void Register(GameObject dnaModelGameObject)
            {
                Info = RegisterDnaPrefab(ClassId, null, null, TextureAssetName, Color.cyan,
                    new LootDistributionData.BiomeData[] {
                        new LootDistributionData.BiomeData { biome = BiomeType.Dunes_CaveFloor, count = FindCount, probability = FindProbability},
                        new LootDistributionData.BiomeData { biome = BiomeType.BloodKelp_CaveFloor, count = FindCount, probability = FindProbability},
                        new LootDistributionData.BiomeData { biome = BiomeType.GhostTree_LakePit_Floor, count = FindCount, probability = FindProbability},
                        new LootDistributionData.BiomeData { biome = BiomeType.GhostTree_Lake_Floor, count = FindCount, probability = FindProbability},
                        new LootDistributionData.BiomeData { biome = BiomeType.GrandReef_CaveFloor, count = FindCount, probability = FindProbability},
                        new LootDistributionData.BiomeData { biome = BiomeType.GrassyPlateaus_CaveFloor, count = FindCount, probability = FindProbability},
                        new LootDistributionData.BiomeData { biome = BiomeType.GrassyPlateaus_TechSite_Scattered, count = FindCount, probability = FindProbability},
                        new LootDistributionData.BiomeData { biome = BiomeType.Kelp_TechSite_Scattered, count = FindCount, probability = FindProbability},
                        new LootDistributionData.BiomeData { biome = BiomeType.KooshZone_CaveFloor, count = FindCount, probability = FindProbability},
                        new LootDistributionData.BiomeData { biome = BiomeType.Mountains_IslandCaveFloor, count = FindCount, probability = FindProbability},
                        new LootDistributionData.BiomeData { biome = BiomeType.MushroomForest_TechSite, count = FindCount, probability = FindProbability},
                        new LootDistributionData.BiomeData { biome = BiomeType.PrisonAquarium_CaveFloor, count = FindCount, probability = FindProbability},
                        new LootDistributionData.BiomeData { biome = BiomeType.SafeShallows_CaveFloor, count = FindCount, probability = FindProbability},
                        new LootDistributionData.BiomeData { biome = BiomeType.SafeShallows_TechSite, count = FindCount, probability = FindProbability},
                        new LootDistributionData.BiomeData { biome = BiomeType.SeaTreaderPath_CaveFloor, count = FindCount, probability = FindProbability},
                        new LootDistributionData.BiomeData { biome = BiomeType.SeaTreaderPath_TechSite_Scatter, count = FindCount, probability = FindProbability},
                        new LootDistributionData.BiomeData { biome = BiomeType.SkeletonCave_Lake_Floor, count = FindCount, probability = FindProbability},
                        new LootDistributionData.BiomeData { biome = BiomeType.UnderwaterIslands_IslandCaveFloor, count = FindCount, probability = FindProbability},
                        new LootDistributionData.BiomeData { biome = BiomeType.CrashZone_Rock, count = FindCount, probability = FindProbability},
                        new LootDistributionData.BiomeData { biome = BiomeType.CrashZone_TrenchRock, count = FindCount, probability = FindProbability},
                    }, dnaModelGameObject);
            }
        }

        /// <summary>
        /// Crab Squid DNA
        /// </summary>
        internal static class CrabSquidDnaPrefab
        {
            internal static PrefabInfo Info;
            private const string TextureAssetName = "CrabSquidDnaStrandTexture.png";
            private const string ClassId = "CrabSquidPetDna";
            private const int FindCount = 1;
            private const float FindProbability = 0.04f;

            /// <summary>
            /// Register Crab Squid DNA
            /// </summary>
            /// <param name="dnaModelGameObject"></param>
            internal static void Register(GameObject dnaModelGameObject)
            {
                Info = RegisterDnaPrefab(ClassId, null, null, TextureAssetName, Color.blue,
                new LootDistributionData.BiomeData[] {
                    new LootDistributionData.BiomeData { biome = BiomeType.InactiveLavaZone_CastleChamber_Floor, count = FindCount, probability = FindProbability},
                    new LootDistributionData.BiomeData { biome = BiomeType.InactiveLavaZone_CastleTunnel_Floor, count = FindCount, probability = FindProbability},
                    new LootDistributionData.BiomeData { biome = BiomeType.InactiveLavaZone_Chamber_Floor, count = FindCount, probability = FindProbability},
                    new LootDistributionData.BiomeData { biome = BiomeType.InactiveLavaZone_Chamber_Floor_Far, count = FindCount, probability = FindProbability},
                    new LootDistributionData.BiomeData { biome = BiomeType.BloodKelp_CaveFloor, count = FindCount, probability = FindProbability},
                    new LootDistributionData.BiomeData { biome = BiomeType.BonesField_Lake_Floor, count = FindCount, probability = FindProbability},
                    new LootDistributionData.BiomeData { biome = BiomeType.GrandReef_CaveFloor, count = FindCount, probability = FindProbability},
                    new LootDistributionData.BiomeData { biome = BiomeType.GrandReef_TechSite_Scattered, count = FindCount, probability = FindProbability},
                    new LootDistributionData.BiomeData { biome = BiomeType.KooshZone_TechSite_Scatter, count = FindCount, probability = FindProbability},
                    new LootDistributionData.BiomeData { biome = BiomeType.Mountains_TechSite_Scatter, count = FindCount, probability = FindProbability},
                    new LootDistributionData.BiomeData { biome = BiomeType.LostRiverCorridor_LakeFloor, count = FindCount, probability = FindProbability},
                    new LootDistributionData.BiomeData { biome = BiomeType.LostRiverJunction_LakeFloor, count = FindCount, probability = FindProbability},
                    new LootDistributionData.BiomeData { biome = BiomeType.SeaTreaderPath_TechSite, count = FindCount, probability = FindProbability},
                    new LootDistributionData.BiomeData { biome = BiomeType.SparseReef_CaveFloor, count = FindCount, probability = FindProbability},
                    new LootDistributionData.BiomeData { biome = BiomeType.SparseReef_DeepFloor, count = FindCount, probability = FindProbability},
                    new LootDistributionData.BiomeData { biome = BiomeType.SparseReef_Techsite, count = FindCount, probability = FindProbability},
                    new LootDistributionData.BiomeData { biome = BiomeType.SparseReef_Techsite_Scatter, count = FindCount, probability = FindProbability},
                    new LootDistributionData.BiomeData { biome = BiomeType.TreeCove_LakeFloor, count = FindCount, probability = FindProbability},
                    new LootDistributionData.BiomeData { biome = BiomeType.UnderwaterIslands_IslandCaveFloor, count = FindCount, probability = FindProbability},
                    new LootDistributionData.BiomeData { biome = BiomeType.CrashZone_TechSite_Obsolete, count = FindCount, probability = FindProbability},
                }, dnaModelGameObject);
            }
        }

        /// <summary>
        /// Generic method to set up the DNA prefabs
        /// </summary>
        private static PrefabInfo RegisterDnaPrefab(string classId, string displayName, string description, string textureName,
            Color color, LootDistributionData.BiomeData[] lootBiome, GameObject dnaModelPrefab)
        {
            ModDebugLog.LogDebug( $"PetDnaPrefab: Register Prefab for {classId}...");

            PrefabInfo prefabInfo = PrefabInfo
                .WithTechType(classId, displayName, description, unlockAtStart: true)
                .WithIcon(ModAssetUtils.GetObjectFromAssetBundle<Sprite>(textureName) as Sprite);

            CustomPrefab clonePrefab = new CustomPrefab(prefabInfo);

            CloneTemplate cloneTemplate = new CloneTemplate(clonePrefab.Info, TechType.Quartz)
            {
                ModifyPrefab = obj =>
                {
                    obj.SetActive(false);
                    // Disable the old model
                    GameObject modelGameObject = obj.GetComponentInChildren<MeshRenderer>(true).gameObject;
                    modelGameObject.SetActive(false);

                    GameObject newModel = Object.Instantiate(dnaModelPrefab);
                    newModel.name = "newmodel";
                    // Add new model
                    newModel.transform.SetParent(obj.transform);
                    newModel.transform.localPosition = new Vector3(0, 0, 0);
                    newModel.transform.localRotation = Quaternion.identity;

                    // obj.FindChild("Quartz_small").SetActive(false);

                    MaterialUtils.ApplySNShaders(newModel);

                    // Configure Prefab
                    PrefabUtils.AddBasicComponents(obj, clonePrefab.Info.ClassID, clonePrefab.Info.TechType, LargeWorldEntity.CellLevel.Near);
                    PrefabUtils.AddResourceTracker(obj, TechType.None);
                    PetPrefabConfigUtils.SetMeshRenderersColor(newModel, "Ends", color);
                    PetPrefabConfigUtils.AddRotateModel(newModel, "DNA");
                    // PrefabConfigUtils.AddRigidBody(obj);
                    // PrefabConfigUtils.AddFreezeOnSettle(obj);
                    // PrefabConfigUtils.AddDnaCapsuleCollider(obj);
                    PetPrefabConfigUtils.AddScaleOnStart(obj, 0.4f);
                    obj.AddComponent<PetDna>();
                }
            };
            WorldEntityInfo entityInfo = new WorldEntityInfo
            {
                classId = clonePrefab.Info.ClassID,
                techType = clonePrefab.Info.TechType,
                localScale = Vector3.one,
                cellLevel = LargeWorldEntity.CellLevel.Near,
                slotType = EntitySlot.Type.Small
            };

            clonePrefab.SetGameObject(cloneTemplate);
            clonePrefab.SetSpawns(entityInfo, lootBiome);
            SpawnLocation[] fixedSpawns = GetFixedSpawns(classId);
            if (fixedSpawns.Length > 0)
            {
                clonePrefab.SetSpawns(fixedSpawns);
            }
            clonePrefab.Register();
            return prefabInfo;
        }

        private static SpawnLocation[] GetFixedSpawns(string classId)
        {
            if (classId == "AlienRobotPetDna")
            {
                return AlienRobotFixedSpawns;
            }

            if (classId == "BloodCrawlerPetDna")
            {
                return BloodCrawlerFixedSpawns;
            }

            if (classId == "CaveCrawlerPetDna")
            {
                return CaveCrawlerFixedSpawns;
            }

            if (classId == "CrabSquidPetDna")
            {
                return CrabSquidFixedSpawns;
            }

            return NoFixedSpawns;
        }

        private static FixedSpawnCluster Cluster(float x, float y, float z, int count)
        {
            return Cluster(x, y, z, count, 0);
        }

        private static FixedSpawnCluster Cluster(float x, float y, float z, int count, int firstOffsetIndex)
        {
            return new FixedSpawnCluster(new Vector3(x, y, z), count, firstOffsetIndex);
        }

        private static SpawnLocation[] CreateFixedSpawnClusters(params FixedSpawnCluster[] clusters)
        {
            Vector3[] offsets =
            {
                Vector3.zero,
                new Vector3(3.0f, 0.0f, 0.0f),
                new Vector3(-1.5f, 0.0f, 2.6f),
                new Vector3(-1.5f, 0.0f, -2.6f),
                new Vector3(0.0f, 0.0f, 4.5f)
            };

            int spawnCount = 0;
            foreach (FixedSpawnCluster cluster in clusters)
            {
                spawnCount += cluster.Count;
            }

            SpawnLocation[] spawns = new SpawnLocation[spawnCount];
            int spawnIndex = 0;
            foreach (FixedSpawnCluster cluster in clusters)
            {
                for (int offsetIndex = 0; offsetIndex < cluster.Count; offsetIndex++)
                {
                    spawns[spawnIndex++] =
                        new SpawnLocation(cluster.Center + offsets[cluster.FirstOffsetIndex + offsetIndex]);
                }
            }

            return spawns;
        }

        private struct FixedSpawnCluster
        {
            internal readonly Vector3 Center;
            internal readonly int Count;
            internal readonly int FirstOffsetIndex;

            internal FixedSpawnCluster(Vector3 center, int count, int firstOffsetIndex)
            {
                Center = center;
                Count = count;
                FirstOffsetIndex = firstOffsetIndex;
            }
        }

        /// <summary>
        /// Adds all DataBank entries
        /// </summary>
        private static void ConfigureDataBank()
        {
            PetPrefabConfigUtils.ConfigureDatabankEntry(EncKey, EncPath, DatabankMainImageAssetName, DatabankPopupImageAssetName);
            Nautilus.Handlers.StoryGoalHandler.RegisterItemGoal(EncKey, Story.GoalType.Encyclopedia, AlienRobotDnaPrefab.Info.TechType);
            Nautilus.Handlers.StoryGoalHandler.RegisterItemGoal(EncKey, Story.GoalType.Encyclopedia, BloodCrawlerDnaPrefab.Info.TechType);
            Nautilus.Handlers.StoryGoalHandler.RegisterItemGoal(EncKey, Story.GoalType.Encyclopedia, CaveCrawlerDnaPrefab.Info.TechType);
            Nautilus.Handlers.StoryGoalHandler.RegisterItemGoal(EncKey, Story.GoalType.Encyclopedia, CrabSquidDnaPrefab.Info.TechType);
        }
    }
}
