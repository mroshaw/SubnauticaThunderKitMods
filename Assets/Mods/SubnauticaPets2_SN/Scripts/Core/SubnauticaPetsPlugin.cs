using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using DaftAppleGames.ModTools;
using DaftAppleGames.SubnauticaPets.BaseParts;
using DaftAppleGames.SubnauticaPets.Pets;
using HarmonyLib;
using Nautilus.Handlers;
using Nautilus.Json;

namespace DaftAppleGames.SubnauticaPets
{
    [BepInDependency("com.snmodding.nautilus")]
    [BepInPlugin(MyGuid, PluginName, VersionString)]
    public class SubnauticaPetsPlugin : BaseUnityPlugin
    {
        private const string MyGuid = "com.daftapplegames.subnauticapets2";
        private const string PluginName = "SubnauticaPets2";
        internal const string VersionString = "2.15.0";

        private const string AssetBundleName = "subnauticapets2assetbundle";
        
        private static Version LatestSaveDataVersion = new Version(1, 0, 0, 0);

        internal static ManualLogSource Log = new ManualLogSource(PluginName);
        internal static ModAssetBundleUtils ModAssetUtils;
        
        // Public PetSaver as a persistent list of active pets
        internal static PetSaver PetSaver;

        // SaveData instance for managing loading of Pet config data
        internal static HashSet<PetSaver.PetDetails> LoadedPetDetailsHashSet;
        
        // Mod Options Config
        internal static ModConfigFile ConfigFile = OptionsPanelHandler.RegisterModOptions<ModConfigFile>();

        // Mod Debug Log
        internal static ModLog ModDebugLog;
        
        // Keep tabs on currently selected options
        internal static TechType SelectedCreaturePetType;
        
        private static readonly Harmony Harmony = new Harmony(MyGuid);
        
        private void Awake()
        {
            // Initialise Logger
            ModDebugLog =  new ModLog(Logger, ConfigFile.DetailedLogging);
            
            // Initialise AssetBundle
            ModAssetUtils = new ModAssetBundleUtils(AssetBundleName, Assembly.GetExecutingAssembly(),true, ModDebugLog);
            
            // Init Localisation
            LanguageHandler.RegisterLocalizationFolder();
            
            // Init custom commands
            PetCommands.RegisterAll();
            
            // Create PetSaver instance
            PetSaver = gameObject.AddComponent<PetSaver>();
            SaveData saveData = SaveDataHandler.RegisterSaveDataCache<SaveData>();
            // Save the HashSet
            saveData.OnStartedSaving += (object sender, JsonFileEventArgs e) =>
            {
                ModDebugLog.LogDebug("Started Saving Data...");
                SaveData data = e.Instance as SaveData;
                HashSet<PetSaver.PetDetails> petDetails = PetSaver.GetPetListAsHashSet();
                data.PetDetailsHashSet = petDetails;
                LoadedPetDetailsHashSet = petDetails;
                data.PetDnaResources = PetDnaResourceStore.GetCurrentResources();
                ModDebugLog.LogDebug("Started Saving Data... Done.");
            };
            // Load the HashSet
            saveData.OnFinishedLoading += (object sender, JsonFileEventArgs e) =>
            {
                ModDebugLog.LogDebug("Finished Loading Data...");
                SaveData data = e.Instance as SaveData;
                if (data.PetDetailsHashSet != null)
                {
                    LoadedPetDetailsHashSet = data.PetDetailsHashSet;
                }
                else
                {
                    LoadedPetDetailsHashSet = new HashSet<PetSaver.PetDetails>();
                }

                PetDnaResourceStore.SetLoadedResources(data.PetDnaResources);

                CraftData.PreparePrefabIDCache();
                PetSaver.Init();
                PetSaver.LoadData();
                ModDebugLog.LogDebug("Finished Loading Data... Done.");
            };
            // Apply all of our patches
            Logger.LogInfo($"PluginName: {PluginName}, VersionString: {VersionString} is loading...");
            Harmony.PatchAll();
            Logger.LogInfo($"PluginName: {PluginName}, VersionString: {VersionString} is loaded.");

            // Sets up our static Log, so it can be used elsewhere in code.
            Log = Logger;

            // Register our new prefabs
            PetDnaPrefabs.RegisterAll();
            PetPrefabs.RegisterAll();
            CustomPetPrefabs.RegisterAll();
            PetFabricatorPrefab.Register();
            PetConsolePrefab.Register();
            PetFabricatorFragmentPrefab.Register();
            PetConsoleFragmentPrefab.Register();

        }
    }
}
