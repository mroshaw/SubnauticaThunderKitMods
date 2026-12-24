using System;
using System.Collections.Generic;
using static DaftAppleGames.HoloDisplays.HoloDisplaysPlugin;

namespace DaftAppleGames.HoloDisplays
{
    /// <summary>
    /// The ordered list of unlocked creatures and vehicles, shared by all Holo Displays
    /// </summary>
    internal class HologramCatalog
    {
        private const string CreaturesPath = "Lifeforms/Fauna";
        private const string RemainsPath = "Lifeforms/Fauna/Deceased";
        private const string StalkerToothKey = "StalkerTooth";
        private const string CyclopsKey = "Cyclops";
        private const string SeaEmperorKey = "SeaEmperorLeviathan";
        private const string CyclopsModelPath = "HolographicDisplay/HolographicDisplayVisuals/CyclopsMini_Mid";
        private const string SeaglideModelPath = "3rd Person Model";

        private static readonly HashSet<string> VehicleKeys =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "Seamoth", "Exo", CyclopsKey, "Seaglide" };

        private readonly List<HologramEntry> entries = new List<HologramEntry>();
        private Dictionary<string, PDAEncyclopedia.Entry> sessionEntries;
        private bool isOutOfDate;

        internal static HologramCatalog Main { get; } = new HologramCatalog();

        /// <summary>
        /// Goes up each time the list may have changed, so that displays know when to look again
        /// </summary>
        internal int Version { get; private set; }

        /// <summary>
        /// Finds an available entry by its encyclopaedia key
        /// </summary>
        internal bool TryGetEntry(string key, out HologramEntry entry)
        {
            Refresh();
            int index = IndexOf(key);
            entry = index < 0 ? null : entries[index];
            return index >= 0;
        }

        /// <summary>
        /// Returns the first available entry, or null if there are none
        /// </summary>
        internal HologramEntry GetFirst()
        {
            Refresh();
            return entries.Count == 0 ? null : entries[0];
        }

        /// <summary>
        /// Returns the entry before (-1) or after (1) the given one, wrapping at the ends, or null if there are none
        /// </summary>
        internal HologramEntry GetAdjacent(string key, int direction)
        {
            Refresh();
            int index = IndexOf(key);
            if (index < 0)
            {
                return GetFirst();
            }
            return entries[(index + direction + entries.Count) % entries.Count];
        }

        private int IndexOf(string key)
        {
            return entries.FindIndex(entry => string.Equals(entry.Key, key, StringComparison.OrdinalIgnoreCase));
        }

        private void Refresh()
        {
            // The game creates a new collection, and drops all event handlers, for each loaded game
            if (!ReferenceEquals(sessionEntries, PDAEncyclopedia.entries))
            {
                sessionEntries = PDAEncyclopedia.entries;
                PDAEncyclopedia.onAdd += OnEntryAdded;
                Language.OnLanguageChanged -= MarkOutOfDate;
                Language.OnLanguageChanged += MarkOutOfDate;
                isOutOfDate = true;
            }

            if (isOutOfDate)
            {
                isOutOfDate = false;
                Build();
            }
        }

        private void OnEntryAdded(CraftNode node, bool verbose)
        {
            MarkOutOfDate();
        }

        private void MarkOutOfDate()
        {
            isOutOfDate = true;
            Version++;
        }

        private void Build()
        {
            entries.Clear();
            Dictionary<string, TechType> scannerTechTypes = GetScannerTechTypes();

            Dictionary<string, PDAEncyclopedia.Entry>.Enumerator unlockedEntries = PDAEncyclopedia.GetEntries();
            while (unlockedEntries.MoveNext())
            {
                if (!PDAEncyclopedia.GetEntryData(unlockedEntries.Current.Key, out PDAEncyclopedia.EntryData entryData) ||
                    !IsInScope(entryData))
                {
                    continue;
                }

                if (TryCreateEntry(entryData, scannerTechTypes, out HologramEntry entry))
                {
                    entries.Add(entry);
                }
                else
                {
                    ModDebugLog.LogDebug($"No model found for encyclopaedia entry '{entryData.key}'.");
                }
            }

            entries.Sort(CompareEntries);
            ModDebugLog.LogDebug($"Hologram catalogue built with {entries.Count} entries.");
        }

        private static bool IsInScope(PDAEncyclopedia.EntryData entryData)
        {
            if (VehicleKeys.Contains(entryData.key))
            {
                return true;
            }

            return entryData.path.StartsWith(CreaturesPath, StringComparison.OrdinalIgnoreCase) &&
                   !entryData.path.StartsWith(RemainsPath, StringComparison.OrdinalIgnoreCase) &&
                   !string.Equals(entryData.key, StalkerToothKey, StringComparison.OrdinalIgnoreCase);
        }

        private static bool TryCreateEntry(PDAEncyclopedia.EntryData entryData,
            Dictionary<string, TechType> scannerTechTypes, out HologramEntry entry)
        {
            entry = null;
            string modelPath = null;
            TechType techType;

            if (string.Equals(entryData.key, CyclopsKey, StringComparison.OrdinalIgnoreCase))
            {
                techType = TechType.Cyclops;
                modelPath = CyclopsModelPath;
            }
            else if (string.Equals(entryData.key, SeaEmperorKey, StringComparison.OrdinalIgnoreCase))
            {
                // The adult has no prefab
                techType = TechType.SeaEmperorJuvenile;
            }
            else if (!scannerTechTypes.TryGetValue(entryData.key, out techType))
            {
                return false;
            }

            if (techType == TechType.Seaglide)
            {
                modelPath = SeaglideModelPath;
            }

            string name = Language.main.Get($"Ency_{entryData.key}");
            entry = new HologramEntry(entryData.key, entryData.path, name, techType, modelPath);
            return true;
        }

        /// <summary>
        /// Links each encyclopaedia key to a TechType that has a prefab. Whole objects are preferred to fragments.
        /// </summary>
        private static Dictionary<string, TechType> GetScannerTechTypes()
        {
            Dictionary<string, TechType> techTypes = new Dictionary<string, TechType>(StringComparer.OrdinalIgnoreCase);
            AddScannerTechTypes(techTypes, false);
            AddScannerTechTypes(techTypes, true);
            return techTypes;
        }

        private static void AddScannerTechTypes(Dictionary<string, TechType> techTypes, bool fragments)
        {
            Dictionary<TechType, PDAScanner.EntryData>.Enumerator scannerEntries = PDAScanner.GetAllEntriesData();
            while (scannerEntries.MoveNext())
            {
                PDAScanner.EntryData scannerEntry = scannerEntries.Current.Value;
                if (scannerEntry.isFragment != fragments || string.IsNullOrEmpty(scannerEntry.encyclopedia) ||
                    techTypes.ContainsKey(scannerEntry.encyclopedia))
                {
                    continue;
                }

                TechType techType = fragments ? scannerEntry.blueprint : scannerEntry.key;
                if (!string.IsNullOrEmpty(CraftData.GetClassIdForTechType(techType)))
                {
                    techTypes.Add(scannerEntry.encyclopedia, techType);
                }
            }
        }

        private static int CompareEntries(HologramEntry first, HologramEntry second)
        {
            int result = string.Compare(first.Category, second.Category, StringComparison.OrdinalIgnoreCase);
            return result != 0
                ? result
                : string.Compare(first.Name, second.Name, StringComparison.CurrentCultureIgnoreCase);
        }
    }
}
