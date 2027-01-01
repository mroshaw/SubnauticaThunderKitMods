# Nautilus `ThunderkitUtilities` deprecation review: Subnautica

Audit date: 31 December 2026
Scope: everything under `Assets\Mods` in the local `SubnauticaThunderKitMods` folder, including git-ignored folders. This is an audit only; no mod files were changed.

## Summary

- **7 of 16 mods are impacted**, through 35 component instances in 20 files (18 prefabs, 2 scenes).
- **12 of those prefabs ship in asset bundles** and hold 21 of the instances. The other 14 are in unshipped prefabs and set-up scenes.
- **No C# code is impacted.** No script references any of the deprecated types.
- Only three of the deprecated components are used: `ApplySNShaders` (18), `ApplySNFont` (13) and `ApplySNMaterial` (4). `ApplyMaterialModification`, `ApplySNLayer` and the `SetModes` enums are not used directly.

| Mod | `ApplySNFont` | `ApplySNShaders` | `ApplySNMaterial` | Total | Of which shipped |
|---|---:|---:|---:|---:|---:|
| AutoLockerLabels_SN | 2 | 0 | 0 | 2 | 2 |
| CuddleCam_SN | 2 | 0 | 0 | 2 | 1 |
| MoreAquariums_SN | 0 | 16 | 2 | 18 | 8 |
| MyFirstThunderKitMod_SN | 0 | 1 | 0 | 1 | 1 |
| StartupCommands_SN | 1 | 0 | 1 | 2 | 2 |
| SubnauticaPets2_SN | 5 | 1 | 0 | 6 | 4 |
| VehicleEnhancements_SN | 3 | 0 | 1 | 4 | 3 |
| **Total** | **13** | **18** | **4** | **35** | **21** |

"Shipped" means the prefab is listed in the mod's ThunderKit manifest (`<Mod>_SN.asset`).

**Not impacted:** AquaEclipseNow_SN, CuddlefishRecall_SN, DaftAppleModTools_SN, HoloDisplays_SN, OdysseyMaterialExport_SN, SaveMyEyesUltimateEdition_SN, SubnauticaCheater_SN, SubnauticaPetsTests_SN, TameCreatures_SN.

## What is changing in Nautilus

In the local Nautilus source (`Nautilus\Utility\ThunderkitUtilities`), every type in the namespace is marked:

```csharp
[AddComponentMenu("")]   // components only
[Obsolete("ThunderkitUtilities will be removed in a future Nautilus update", true)]
```

- The `true` makes any C# reference a compile **error**, not a warning.
- `[AddComponentMenu("")]` hides the components from Unity's Add Component menu.
- `Obsolete` does not affect components already saved in prefabs, so these should keep working until the types are removed. After removal, each instance becomes a missing script and its font, shader or material is no longer applied.
- The `Nautilus.dll` currently in `Assets\ThirdPartyAssets\Nautlius` (1.0.0-pre.57, commit `5ef106c`) does **not** carry these markers yet. The local source has the same version number but is newer.
- `SetModes` is a source file, not a component. It holds two enums, `GeneralSetMode` and `MaterialSetMode`, which the components use for their mode fields.

## Impacted assets

Paths are relative to each mod's folder. "Line" is where the component's block starts in the YAML file. "Include inactive" means the component acts on all children, including inactive ones.

### AutoLockerLabels_SN

| File | GameObject | Component | Settings | Line | Shipped |
|---|---|---|---|---:|---|
| `Prefabs\CategoryConfigUi.prefab` | `CategoryConfigUi/CategoryConfigPanel` | `ApplySNFont` | Include inactive | 1232 | Yes |
| `Prefabs\FreestandingLockerLabel.prefab` | `FreestandingLockerLabel` (root) | `ApplySNFont` | Include inactive | 479 | Yes |

### CuddleCam_SN

| File | GameObject | Component | Settings | Line | Shipped |
|---|---|---|---|---:|---|
| `Prefabs\CuddleCamMonitor.prefab` | `CuddleCamMonitor/CuddleCam Canvas` | `ApplySNFont` | Include inactive | 107 | Yes |
| `Prefabs\CuddleCamCanvas.prefab` | `CuddleCamCanvas` (root) | `ApplySNFont` | Include inactive | 1163 | No |

`CuddleCamCanvas.prefab` is not referenced by the manifest, any scene, any other prefab or any script.

### MoreAquariums_SN

| File | GameObject | Component | Settings | Line | Shipped |
|---|---|---|---|---:|---|
| `Prefabs\Aquariums\CornerAquariumPrefab.prefab` | `CornerAquariumPrefab/Rocks` | `ApplySNShaders` | Applies to itself | 1664 | Yes |
| `Prefabs\Aquariums\DoubleAquariumPrefab.prefab` | `DoubleAquariumPrefab/Rocks` | `ApplySNShaders` | Applies to itself | 43 | Yes |
| `Prefabs\Aquariums\SphericalAquariumPrefab.prefab` | `SphericalAquariumPrefab/Rocks` | `ApplySNShaders` | Applies to itself | 17046 | Yes |
| `Prefabs\Aquariums\ObservatoryAquariumPrefab.prefab` | `BaseRoomObservatory` (model) | `ApplySNShaders` | Applies to itself | 1906 | Yes |
| | `ObservatoryAquariumPrefab/NewModel/Rocks` | `ApplySNShaders` | Applies to itself | 2034 | Yes |
| | `GlassPanel` (model) | `ApplySNMaterial` | Single object, `Glass`, index 0, runs at start | 2280 | Yes |
| | `Sand` (model) | `ApplySNShaders` | Applies to itself | 4761 | Yes |
| | `BaseRoomObservatoryInterior` (model) | `ApplySNShaders` | Applies to itself | 9606 | Yes |
| `Prefabs\Aquariums\ObservatoryAquariumPrefab_BZ.prefab` | `BaseRoomObservatory` (model) | `ApplySNShaders` | Applies to itself | 1906 | No |
| | `GlassPanel` (model) | `ApplySNMaterial` | Single object, `ShinyGlass`, index 0, runs at start | 2266 | No |
| | `Sand` (model) | `ApplySNShaders` | Applies to itself | 4735 | No |
| | `BaseRoomObservatoryInterior` (model) | `ApplySNShaders` | Applies to itself | 9580 | No |
| `Prefabs\Aquariums\In Progress\CurvedAquariumPrefab.prefab` | None (orphaned) | `ApplySNShaders` | None saved | 3536 | No |
| `Prefabs\Aquariums\In Progress\LShapedAquariumPrefab.prefab` | None (orphaned) | `ApplySNShaders` | None saved | 3534 | No |
| `Prefabs\Aquariums\In Progress\UShapedAquariumPrefab.prefab` | None (orphaned) | `ApplySNShaders` | None saved | 3534 | No |
| `Scenes\MoreAquariumsSetUpScene.unity` | `DoubleAquariumPrefabTEST/Rocks` | `ApplySNShaders` | Applies to itself | 79660 | No |
| | `CornerAquariumPrefabTEST/Rocks` | `ApplySNShaders` | Applies to itself | 80365 | No |
| | `CustomFishTest/Rocks` | `ApplySNShaders` | Applies to itself | 86522 | No |

- "(model)" objects come from `Models\ObservatoryAquariumModel2.fbx`. The components are added to them in the prefab.
- `ObservatoryAquariumPrefab_BZ.prefab` points at the Nautilus DLL from the Below Zero project (GUID `e28e9c1a8dd4b6e4b8e394caa04f171a`), which does not exist in this project. Its four components should therefore **already** show as missing scripts here.
- The three "In Progress" entries are leftover component blocks attached to no GameObject.

### MyFirstThunderKitMod_SN

| File | GameObject | Component | Settings | Line | Shipped |
|---|---|---|---|---:|---|
| `Prefabs\MyFirstPrefab.prefab` | `MyFirstPrefab/Cube` | `ApplySNShaders` | Applies to itself | 112 | Yes |

### StartupCommands_SN

| File | GameObject | Component | Settings | Line | Shipped |
|---|---|---|---|---:|---|
| `Prefabs\CommandConfigUi.prefab` | `CommandConfigUi/Canvas/StartupConfigPanel` | `ApplySNFont` | Include inactive | 547 | Yes |
| | `CommandConfigUi/Canvas/StartupConfigPanel` | `ApplySNMaterial` | All child graphics, `HolographicUI`, does **not** run at start | 560 | Yes |

The `ApplySNMaterial` instance appears to do nothing today: it does not run at start, and nothing in the mod calls its `AssignMaterials()` method.

### SubnauticaPets2_SN

| File | GameObject | Component | Settings | Line | Shipped |
|---|---|---|---|---:|---|
| `Prefabs\BaseParts\PetConsole\PetConsoleUI.prefab` | `PetConsoleUI/Active` | `ApplySNFont` | Include inactive | 645 | Yes |
| | `PetConsoleUI/Inactive` | `ApplySNFont` | Include inactive | 2525 | Yes |
| `Prefabs\UI\AboutCanvas.prefab` | `AboutCanvas` (root) | `ApplySNFont` | Include inactive | 1804 | Yes |
| | `AboutCanvas/About Panel` | `ApplySNFont` | Include inactive | 2043 | Yes |
| `Prefabs\BaseParts\PetConsole\PetConsole.prefab` | `PetConsole` (root) | `ApplySNFont` | Single object | 653 | No |
| | `PetConsole` (root) | `ApplySNShaders` | Applies to itself | 666 | No |

- In `AboutCanvas.prefab` the root component already covers `About Panel`, so the second one is redundant.
- `PetConsole.prefab` is not referenced by the manifest, any scene, any other prefab or any script.

### VehicleEnhancements_SN

| File | GameObject | Component | Settings | Line | Shipped |
|---|---|---|---|---:|---|
| `Prefabs\EnhancedIndicators.prefab` | `EnhancedIndicators/Speedometer` | `ApplySNFont` | Include inactive | 2043 | Yes |
| | `EnhancedIndicators/Time And Weather` | `ApplySNFont` | Include inactive | 2293 | Yes |
| | `EnhancedIndicators/Horizontal Situation Indicator` | `ApplySNFont` | Include inactive | 2787 | Yes |
| `Scenes\VehicleEnhancementsSetupScene.unity` | `EnhancedIndicators` (prefab instance) | `ApplySNMaterial` | All child objects, `HolographicUI`, does **not** run at start | 5257 | No |

The scene's `ApplySNMaterial` is added to the prefab instance in that scene only. It is not part of the prefab.

## Scenes that inherit the impact

These scenes contain instances of impacted prefabs. They need no edits of their own, because fixing the prefab fixes them.

| Scene | Impacted prefabs used |
|---|---|
| `AutoLockerLabels_SN\Scenes\SetupScene.unity` | CategoryConfigUi, FreestandingLockerLabel |
| `CuddleCam_SN\Scenes\CuddleCamSetupScene.unity` | CuddleCamMonitor |
| `MoreAquariums_SN\Scenes\MoreAquariumsSetUpScene.unity` | Corner, Double, Spherical and Observatory, plus the three In Progress prefabs |
| `MyFirstThunderKitMod_SN\Scenes\PrefabSetupScene.unity` | MyFirstPrefab |
| `StartupCommands_SN\Scenes\UiSetupScene.unity` | CommandConfigUi |
| `SubnauticaPets2_SN\Scenes\Models Scene.unity` | AboutCanvas and PetConsoleUI, plus the Spherical, Curved and LShaped prefabs from MoreAquariums_SN |
| `SubnauticaPets2_SN\Scenes\UI Scene.unity` | AboutCanvas |
| `VehicleEnhancements_SN\Scenes\VehicleEnhancementsSetupScene.unity` | EnhancedIndicators |

## Code: similar names that are not impacted

These scripts call `MaterialUtils.ApplySNShaders(...)`. That is a static method on `Nautilus.Utility.MaterialUtils`, which is not marked obsolete, and not the deprecated component of the same name.

| Script | Line |
|---|---:|
| `HoloDisplays_SN\Scripts\HoloDisplays\HoloDisplayPrefab.cs` | 51 |
| `MoreAquariums_SN\Scripts\MoreAquariums\RoomAquariumConfigurator.cs` | 228 |
| `SubnauticaPets2_SN\Scripts\Core\BaseParts\PetConsoleFragmentPrefab.cs` | 74 |
| `SubnauticaPets2_SN\Scripts\Core\Pets\PetDnaPrefabs.cs` | 55, 261 |
| `SubnauticaPets2_SN\Scripts\Core\Pets\PetPrefabConfigUtils.cs` | 484 |

## How the audit was done

Unity saves a component from a DLL as the DLL's GUID plus a file ID derived from the class's full name, so searching for class names does not find them. The file IDs were calculated from the class names and searched for in every `.prefab`, `.unity` and `.asset` file.

| Component | `fileID` | Found |
|---|---:|---:|
| `ApplyMaterialModification` | -405614582 | 0 |
| `ApplySNFont` | 1413667307 | 13 |
| `ApplySNLayer` | -775140904 | 0 |
| `ApplySNMaterial` | 287337470 | 4 |
| `ApplySNShaders` | 1730975643 | 18 |

- This project's Nautilus DLL GUID is `b35933d85230a204b91c2454a36698f8`.
- C# files were searched for the namespace and all the type names.
- The findings come from reading the files. Nothing was opened in Unity or run in the game.
