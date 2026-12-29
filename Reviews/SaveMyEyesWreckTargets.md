# Additional wreck visual-effect targets

Source investigation: 26 October 2026. Reference assets under `GameFiles~` were not modified.

## Confirmed missing shared wreck effect — implemented

`xUnderwaterElecSource_medium`

- Class ID: `ff8e782e-e6f3-40a6-9837-d5b6dcce92bc`.
- Source: `GameFiles~/ExportedProject/Assets/AddressableResources/WorldEntities/VFX/xUnderwaterElecSource_medium.prefab`.
- Root name at line 20; two `xElec` children at lines 39/58; `ElecLight` at line 76; root PrefabIdentifier class ID at line 2325. There are three particle systems in total and a LightAnimator controlling the light.
- The patch covered `xUnderwaterElecSource_aurora_Small`, `_aurora_medium` and `_aurora_far`, but omitted this non-Aurora-specific variant.
- Added its ID to the existing `UniqueIdentifier.Awake` switch branch that attaches both the AuroraSparks particle controller and light controller. No new hook or whole-wreck particle scan is needed. Existing Aurora Sparks options also govern this shared effect.

The ripped prefabs contain 43 placeholders for this effect across 15 explorable-wreck prefab files:

| Wreck prefab suffix (all prefixed ExplorableWreck_) | Placements |
| --- | ---: |
| BloodKelp_8 | 4 |
| Dunes_6 | 2 |
| Dunes_a1 | 1 |
| Dunes_a2 | 1 |
| GrandReef_10 | 7 |
| GrandReef_11 | 4 |
| Grassy_1 | 3 |
| Grassy_2 | 4 |
| KooshZone_1 | 1 |
| KooshZone_3 | 4 |
| Mountains_5 | 1 |
| Mountains_19 | 2 |
| MushroomForest_9 | 5 |
| TreaderPath_7 | 1 |
| UnderwaterIslands_4 | 3 |

These are serialized prefab references, not a count of all instances in a running save. For an example, `ExplorableWreck_GrandReef_10.prefab:15726` references this exact class ID.

`PrefabPlaceholder.Spawn` creates a virtual identifier, whose asynchronous loading subsequently instantiates the actual prefab. The existing `PrefabIdentifier` filter ignores the virtual identifier and attaches controllers to the loaded effect. This is why targeting the effect's class ID covers these placements without adding the 15 wreck-root IDs.

The six independent blue/orange/electrical spark variants are already targeted. Dunes a1/a2 contain placeholders for these existing IDs as well as the newly added shared electrical source; their names alone do not imply another missing target.

## Other confirmed candidates — not implemented in this fix

| Prefab | Effects and targeting implications |
| --- | --- |
| `AbandonedBase1` | Six embedded `xFabricatorSparks(Clone)` hierarchies, with children including `xSpark`, `xSparkDot` and `xSparks`. Root class ID `a1e2f322-7080-48ca-8eaf-a05afff8585d`. Example effect root at line 7570. These are base/fabricator effects, distinct from scattered-wreck electrical sources. A future extension should select the complete intended effect hierarchy and verify its playback state, rather than scale every particle system in the base or just one named spark child. |
| `AbandonedBase2` | Two embedded fabricator-spark hierarchies; root class ID `8f20a08c-c981-4fad-a57b-2de2106b8abf`. Example effect root at line 14198. Same caveat as AbandonedBase1. |
| `Ship_Exterior_CrashedFX` | Aurora exterior particle flames `xFireHuge1`, `xFireHuge2`, `xFireHuge3` and embedded `xSprks`. Missing from the current interior-root whitelist. `SubmarineScenes/Aurora.unity:179896–179908` references it through a PrefabSpawn with spawnType 0, which is **OnStart**, not OnAwake. Adding only its name to the current Awake-only whitelist would miss it. Its flame hierarchies also contain glow/smoke/explosion children requiring deliberate classification to avoid incomplete suppression or double scaling. |
| `Ship_Exterior_ExplodedFX` | Post-explosion Aurora exterior `x_FirePlane` objects, beginning at prefab line 50, are **MeshRenderers**, not particle systems (e.g. line 668). The scene spawns this root through OnAwake (`Aurora.unity:179996–180008`), but particle-controller attachment alone cannot control those flames. A separate material/shader investigation is needed. |

These additional flame prefabs belong to the main Aurora exterior. No distinct additional flame-effect prefab was found in the inspected scattered-wreck prefabs. Extinguishers, fire-suppression databoxes and similarly named items are not flame effects.

## Validation

- C# 7.3 build passed with `AllowUnsafeBlocks=true`; five existing unreachable-code warnings remain in shared ModLog editor branches.
- The mod assembly definition retains `allowUnsafeCode: true`, required for this project's publicized-reference workflow.
- Independent read-only review confirmed the new ID, hierarchy, streaming boundary and absence of duplicate controller attachment through the existing hooks.
- Whitespace check passed for the changed mod files.
- Not deployed or tested in-game. Test a Grand Reef, Mushroom Forest or Blood Kelp wreck with Aurora Sparks light/particle settings at zero, an intermediate value and one; leave and return to exercise streaming, and change sliders with an effect visible. Exact confirmation of the player's reported location still needs a live reproduction.
