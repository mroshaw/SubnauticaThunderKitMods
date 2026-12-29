# Save My Eyes Ultimate Edition SN — independent source review

> **Correction, 25 October 2026:** The optional recommendation below to disable `allowUnsafeCode` was incorrect and has been withdrawn. This project compiles against publicized game references; Unity's Mono runtime needs unsafe compilation for direct access to the original non-public members, even without `unsafe` blocks in the source. Disabling it removed the assembly's verification-bypass metadata and is consistent with the reported `LightAnimator.lightComponent` FieldAccessExceptions. The assembly definition has been restored to `allowUnsafeCode: true`. See the [AssemblyPublicizer documentation](https://github.com/CabbageCrow/AssemblyPublicizer) and the implementation record for verification.

Reviewed 8 October 2026, before implementation. This report records the original source, not the subsequently corrected implementation. Line numbers below refer to that original source. All paths are relative to the repository root.

## Scope and evidence

Reviewed every C# file in `Assets/Mods/SaveMyEyesUltimateEdition_SN/Scripts` (17 files), its assembly definition, README, ThunderKit manifest and publishing metadata; all seven source files in the three `GameFiles~/ExternalMods` directories; the relevant ripped game scripts and serialized prefabs in `GameFiles~/ExportedProject/Assets`; and local Nautilus options implementation. No previous understanding of this mod was used.

Read-only investigations were delegated for reference parity and game execution paths. The main reviewer independently read the complete mod source, reconciled the investigations, and rejected an unsupported property-block defect claim (see uncertainties). Implementation is assigned separately after this review.

Baseline validation: Unity 2019.4.36f1 bundled Roslyn successfully compiled the runtime mod with `/langversion:7.3`, without `UNITY_EDITOR`, using references from `SaveMyEyesUltimateEdition.csproj` and the existing `DaftAppleModTools_SN.Core.dll`. Response file: `Temp/SaveMyEyesReview/Runtime.rsp`. This is a compile check, not an in-game visual test or a ThunderKit release build.

`AGENTS.md` already had user changes when the review began. It must remain untouched. `GameFiles~` is reference-only. Full git status initially encountered an inaccessible unrelated submodule; `git status --short --ignore-submodules=all` worked.

## Overall assessment

1. **Accessibility goal: partially delivered.** The mod provides useful, independent reductions for selected lights, particles, trails and laser-door glow. Its target selection is deliberate and limited. However, a zero-density lifecycle escape, uncontrolled laser-door completion particles and unscaled burst counts undermine the controls, and flare flicker suppression from the reference is absent. Reducing intensity alone does not remove flicker.
2. **Reference equivalence: incomplete.** Flare flicker removal is a substantive missing capability. Laser controls can suppress more than the reference, although the default preset and exact legacy trail/fading behavior differ. Filtration beam suppression is correctly adapted to the current game API.
3. **Simplicity: mostly appropriate, with localized opportunities.** Shared effect settings, one change event and small controllers are reasonable. Game-aware lifecycle hooks are necessary where the game rewrites effects. Avoid replacing them with a global visual-effects manager, broad scene searches, reflection, or copied game methods. Several repeated state writes and one-field wrapper state can be simplified.
4. **Consistency: needs a focused pass within this mod.** Patch visibility, private-field naming, configuration fields, comments and runtime-only serialized state are inconsistent with the repository guidance. These are secondary to correctness.

This is a review of selected visual-effects controls, not evidence that every photosensitivity trigger in Subnautica is covered. Untargeted effects and clinical suitability are outside the implementation's established scope.

## Reference capability matrix

| Reference | Actual reference behavior | Current implementation | Verdict |
| --- | --- | --- | --- |
| SME Flares | Replaces vanilla Perlin flicker with deterministic energy-based light intensity: initial 0.2–2 ramp, steady 2, then 1–2 late-life fade. | Multiplies the original game light; keeps Perlin flicker. Default 0.5 times prefab intensity 6 permits intensity up to 3. | Missing flicker-removal capability; see R1. |
| SME Laser Cutter: tool | Disables tool light, stops the VFX controller, retains sound, skips original StartLaserCuttingFX. | Configurable light and particle suppression, preserving vanilla gameplay/sound. | Protective capability is available at zero, subject to R2. Default 0.5 is not the reference preset. |
| SME Laser Cutter: door | Attempts to stop child particles, narrows/fades streak, repeatedly divides post-cut material glow by ten. | Independent density/size/speed/brightness, streak density scaling, static baseline glow multiplier. | Broader adjustable suppression; exact legacy trail dimensions and exponential glow fade are absent. Zero can hide these effects. Do not copy the legacy whole-method behavior merely for fidelity. |
| SME Water Machine | Deactivates left/right beams and skips the obsolete StartFabricating method. | Overrides current UpdateVisuals beam state and supports restoration. Default disables beams. | Equivalent beam intent on the present game build. Sparks, fabLight and item scan are separate effects, outside the stated beam toggle. |

Reference evidence: `GameFiles~/ExternalMods/SME_Flares_Src/Flare_intensity_Patch.cs:13`; `SME_LaserCutter_Src/Laser_Light_Initial_emmitter_patch.cs:12`; `SME_LaserCutter_Src/Laser_Particle_Fix_Patch.cs:13`; `SME_WaterMachine_Src/Filtration_Machine_Anim_stopper.cs:7`. The older code is a behavioral reference, not a standard for current Harmony API usage or architecture.

## Findings and implementation recommendations

### R1 — P1: add the missing flare flicker-removal capability

Evidence: `Scripts/SaveMyEyes/SaveMyEyesFlareController.cs:46–75` stores and multiplies vanilla light intensity. `Scripts/Patches/FlarePatches.cs:26–42` wraps UpdateLight but does not replace its noise-driven output. Ripped `Scripts/Assembly-CSharp/Flare.cs:77–100` computes Perlin flicker; the reference replaces this with an energy envelope. Ripped `AddressableResources/WorldEntities/Tools/Flare.prefab:194` sets energy to 1800 and `:406` sets intensity to 6.

Recommendation: provide a clearly labeled flicker-reduction option with a deterministic reference-equivalent envelope, while retaining the intensity control and a way to restore original game behavior. Preserve flare energy, throwing, sound, range and lifetime. Do not change the persistent plugin identifier. Explain the mode/default and how it relates to the intensity slider. Use the actual energy values from the prefab rather than the misleading default field initializer of 10 in Flare.cs.

Acceptance: held/thrown/reloaded flares; initial, middle and late lifetime; original mode; smooth mode; zero intensity; live changes; game flashes option both ways. The selected mode must not accidentally compound its multiplier each frame.

### R2 — P1: enforce particle suppression after all relevant play paths

Evidence: `Scripts/Patches/LaserCutterPatches.cs:21–35` attaches at SpawnFX and reapplies only after StartLaserCuttingFX. Ripped `LaserCutter.cs:186–193` starts emitter 2 directly from OnDraw for the first-use animation. Its prefab marks all three emitters `lateTime: 1` (`AddressableResources/WorldEntities/Tools/LaserCutter.prefab:593–624`). Ripped `VFXController.cs:71–87` broadcasts Play; `VFXLateTimeParticles.cs:15–24` restarts simulation and unconditionally enables child emissions, overriding the controller's zero setting. Existing Exosuit Play handling does not cover this laser path.

Recommendation: reapply state at the precise VFX play boundary for supported tools, including the first-use emitter; ensure any simulation/restart before that boundary cannot leave visible particles at zero. Account for stop/destroy and the game flashes option. Avoid another per-frame global sweep. Preserve the deliberate inactive state of the drill's pre-spawned emitter. Test the repair tool's analogous late-time playback too.

Acceptance: a fresh Laser Cutter's first equip at density zero; first use above/below water; normal cutting; repeated draw/holster; stop then change settings; repair tool; Prawn start/stop with no contact and each contact type. At density one, original effects must still play normally.

### R3 — P1: scale burst emissions as well as continuous rates

Evidence: `Scripts/SaveMyEyes/SaveMyParticleSystemsController.cs:240–251` scales only rateOverTimeMultiplier and rateOverDistanceMultiplier. At nonzero fractional density, original burst counts remain. Ripped `GameObject/xLaserCutterSparks.prefab:564–571` contains a ten-particle burst; other managed burst sources include `xLaserCutterFirstUseBeam`, Aurora electrical sparks and interior FX, and the Prawn drill surface effect prefabs. This is observable serialized behavior, not speculation about particle APIs.

Recommendation: capture each system's original bursts once and derive configured counts from that baseline, preserving timing, cycles, repeat intervals, probability and count-curve mode. Decide/document integer rounding so very small positive settings do not silently retain the full flash. Restore original burst state at one, and disable emission/clear existing particles at zero. Do not allocate/rebuild burst arrays in Update or repeatedly scale already-scaled values.

Acceptance: continuous-only, burst-only and mixed effects at 0, 0.1, 0.5 and 1; repeated settings changes; no cumulative reduction; zero-to-one restoration; Aurora and drill target prefabs.

### R4 — P2: reduce redundant state writes and particle-buffer allocations

Evidence: `Scripts/Patches/WelderPatches.cs:19–45` iterates emitters every Update; `SaveMyParticleSystemsController.cs:191–208` rewrites emissions unconditionally. Laser-door Update similarly needs enforcement because vanilla writes emissions, so a blanket early-return on unchanged state would be incorrect there. `SaveMyParticleSystemsController.cs:395–499` allocates a new particle array for each retained-particle size/speed/brightness operation; a settings application can perform all three passes.

Recommendation: use the actual supported tool play/stop boundaries where possible; retain enforcement at genuine game overwrite sites. Reuse a per-controller particle buffer, preferably handling live-particle changes in one read/write pass per system. Keep a compact state model; do not introduce a pooling framework or manager for slider-change work. These allocations occur during configuration/spawn, not every frame, so classify their severity accordingly.

Acceptance: idle tools do no repeated particle-module writes solely for this mod; changing settings updates existing effects promptly; stop/holster never revives an effect; no new per-frame allocations.

### R5 — P2: explicitly address live-particle restoration limits

Evidence: `SaveMyParticleSystemsController.cs:460–503` rescales existing Color32 values using new/old ratios. Byte quantization loses information; lowering and restoring brightness does not exactly restore a surviving particle's original channels. The baseline-derived startColor for newly emitted particles is correct. Zero-to-positive size/speed/brightness clears surviving particles because their original values were lost (`:400–405`, `:436–441`, `:472–477`).

Recommendation: use a simple, explicit policy for already-emitted particles rather than claiming exact restoration. Preserve baseline values for future emission; keep zero suppression immediate. Do not introduce a particle identity/cache subsystem to recover byte precision. Document any necessary clearing/restart behavior, and validate that changes cannot create a flash or revive a stopped effect. The README/tooltips should distinguish original emitter settings from the fate of existing particles.

### R6 — P2: bring public surface, naming and comments into repository convention

Evidence and scope:

- Most controllers use underscore-prefixed private fields; `AGENTS.md` requires camelCase. Rename within this mod only.
- Water, flare, laser-tool and laser-door patch callbacks are public, while drill, Aurora, LightAnimator and Welder use private static. Harmony callbacks need not be public. Standardize to private static, explicit method attributes and `nameof` targets. The existing `[HarmonyPatch]` plus method-level target form is valid; do not call it a functional error.
- `ModConfigFile.cs:20–129` exposes mutable public fields. Local Nautilus `Options/Attributes/ConfigFileMetadata.cs:59–72` discovers public properties as well as fields. Prefer same-named public configuration properties with preserved JSON keys and defaults, subject to checking serialization compatibility. Its public config type/default constructor are needed by RegisterModOptions<T>'s new() constraint.
- Serialized useCase/includeChildren fields are dynamically assigned implementation state, not a meaningful editor configuration surface. Remove unnecessary serialization or explain/validate an actual inspector use, using Odin only where inspector wiring adds value.
- `SaveMyEyesLightController.LightSettings` wraps a single float; a direct stored intensity is simpler. Keep the material's two-value state where useful.
- Comments such as “List of lights” on a dictionary, “Patch in our MOD”, and the flare comment referring to an Update patch rather than UpdateLight are misleading or redundant. Prefer short purpose/lifecycle explanations. Public methods remaining after the access pass require the prescribed multiline XML summary; internal/private trivial helpers do not need comment boilerplate.
- `SaveMyEyesUltimateEditionPlugin.cs:8` places the plugin attribute and declaration together; format consistently. ConfigFile can be readonly if never reassigned. Preserve the existing GUID despite its spelling typo because it is persistent identity.

Runtime scripts currently live directly under Scripts rather than the documented Scripts/Core layout; this is a pre-existing folder-structure departure, with no editor code mixed in. Flag it for a separate organizational change rather than moving every asset during these fixes. Do not rename folders/assemblies or refactor the shared ModTools library as part of this pass. C# 7.3 is already sufficient for the current code; no unsupported language feature was found in this mod.

### R7 — P2: make documented scope and release information accurate

The README says all features can be toggled but most are sliders, and omits the supported Repair Tool, Prawn drill and Aurora categories. It does not distinguish reference preset from the current 0.5 defaults, or clarify that flare light, filtration beams and particle movement controls are limited to their stated channels. Particle speed is initial speed, not all velocity/force/noise modules; the tooltip appropriately says initial movement and should retain that distinction.

`openmods.json` contains a dot description and placeholder/unrelated media; ThunderKit manifest describes generic “sight impairment.” Update descriptive text to the actual mod purpose. Flag incomplete publishing media rather than invent URLs or remove user assets. No release or publishing is authorized by this review.

### R8 — P1: include the laser-door completion flash in the supported laser controls

Evidence: `LaserCutObjectPatches.cs:13–30` attaches particle controllers to laserCutFX and laserCutStreak, but only a material controller to cutObject. Ripped `LaserCutObject.CutOpenDoor` activates cutObject. In `AddressableResources/WorldEntities/Environment/Wrecks/Wrecks_Starship_doors_sealed.prefab`, cutObject is the inactive HOLE parent (`:220–238`, serialized reference `:1232`). Its children include HoleMesh with embers/bubbles and Wrecks_DoorOpen (`:17410`, `:22251–22265`); the latter contains an xFlash ParticleSystem with playOnAwake enabled (`:22280–22300`) and a burst (`:22680`). Nested bubbles, blobs and molten drips also have bursts. These systems are outside laserCutFX/streak and therefore never receive the particle settings. Completing a cut can still produce an unmodified flash even with laser particle density/brightness zero.

Recommendation: include the known cutObject particle hierarchy in the laser controller attachment before activation. Preserve its one-shot lifecycle and the detachable/destroyed float-away object's lifetime. Do not make a whole-wreck or world-level particle scan. This closes a concrete gap within an already supported action, rather than adding an unrelated effect category.

Acceptance: finish a sealed-door cut above/below water at zero density and zero brightness; check completion flash, embers and float-away particles, then repeat at one to preserve original completion behavior; save/load after cutting and after float-away cleanup.

## Sound design choices to retain

- Shared EffectUseCase and readonly ParticleSettings keep configuration mapping explicit without reflection or a registry.
- Per-object controllers subscribe on enable and unsubscribe on disable, then reapply settings on enable; this is appropriate for streamed/inactive game objects.
- Light intensity baselines and prefix/postfix wrapping avoid repeated multiplier compounding when Fire and LightAnimator write light values. The game intensity-smoothing behavior requires examining the original value, so do not delete restore/capture hooks as “unnecessary.”
- Aurora attachment delays fire particle handling to VFXExtinguishableFire.Start; Fire creates those visuals after its own startup path. Known prefab IDs and exact supported interior-FX roots constrain the scope.
- Drill OnHit's temporary emission restoration exists because game logic uses emission.enabled as state; removing it without changing that interaction can break effect playback.
- Unity-object truth/null checks are required for destroyed native objects. Plain managed dictionaries use pattern null checks; no broad removal of checks is warranted.
- The mod avoids LINQ/closures in its hot paths and uses publicized game members directly. No abstraction-heavy rewrite is needed.

## File-by-file audit coverage

All script paths in this table are within the mod's `Scripts` directory.

| File | Review conclusion |
| --- | --- |
| SaveMyEyesUltimateEditionPlugin.cs | Conventional startup/patch registration; minimize mutable shared state, format declaration, preserve GUID. Editor config is a separate limitation. |
| ModConfigFile.cs | Clear explicit settings mapping and scoped change events; property/API consistency, flare mode and accurate scope need attention. |
| SaveMyEyes/EffectUseCase.cs | Small explicit routing enum is appropriate. No registry or interface hierarchy needed. |
| SaveMyEyes/ParticleSettings.cs | Readonly value type is appropriate; no allocation for each GetParticleSettings result. |
| SaveMyEyes/SaveMyEyesFlareController.cs | Baseline preservation is appropriate; missing reference flicker-removal behavior. |
| SaveMyEyes/SaveMyEyesLightController.cs | Correct baseline ownership concept, including inactive attachment; simplify one-float wrapper and field names. |
| SaveMyEyes/SaveMyEyesMaterialController.cs | Recursively covers cutObject including initial HoleMesh child; runtime property-block interaction and material ownership need observation before redesign. |
| SaveMyEyes/SaveMyEyesWaterFiltrationController.cs | Correct retained game-requested beam state and live restoration; repeated enforcement can be made cheaper without losing overwrite handling. |
| SaveMyEyes/SaveMyParticleSystemsController.cs | Reusable core is justified, but bursts are omitted and live-particle processing can be simpler and allocate less. Retained-particle restoration is approximate. |
| Patches/FlarePatches.cs | Correct game method, including pre-Awake attachment; standardize visibility and implement deterministic mode without affecting gameplay. |
| Patches/LaserCutterPatches.cs | RandomizeIntensity is the actual game target; light control remains intentional. Spawn/start hooks miss the first-use Play overwrite. |
| Patches/LaserCutObjectPatches.cs | Known game-owned references give targeted attachment. Update emission enforcement has a real reason: vanilla rewrites it. Avoid falsely treating every Update patch as redundant. |
| Patches/BaseFiltrationMachineGeometryPatches.cs | Uses the correct current API and restores beam intent after UpdateVisuals; reference StartFabricating does not exist in this build. |
| Patches/WelderPatches.cs | Correct spawned hierarchy, but update polling/state writes should be replaced by precise playback enforcement where possible. |
| Patches/ExosuitDrillArmPatches.cs | Covers attached and surface effects, late-time stop and game emission-state coupling; retain that coupling fix, improve shared play handling carefully. |
| Patches/AuroraParticleEffectsPatches.cs | Constrained prefab IDs and streamed-root names are appropriate; delayed fire attachment matches game creation. Broader explosion coverage is not implied. |
| Patches/LightAnimatorPatches.cs | Restore/capture around animation is justified, especially when game flashing reduction integrates from current intensity. Do not merely scale the already-scaled value. |

The assembly definition ships runtime code only; this mod adds no editor scripts mixed into its runtime assembly. Its ThunderKit manifest stages this assembly and the existing shared ModTools assembly, with no new asset-bundle machinery. Imported reference prefabs are review aids; their existence alone does not establish runtime use or protection. Publishing metadata remains partly placeholder content (R7).

## Uncertainties and deferred verification

Independent architecture review found no additional blocker. It confirmed that the `includeChildren: false` choice on Aurora `xFireHuge3` avoids also scaling the separately managed nested `xSprks`. Two optional small cleanups are a hard Nautilus BepInDependency attribute (existing local plugin precedents use `com.snmodding.nautilus`) and disabling unused `allowUnsafeCode` in the assembly definition. No namespace-wide rename is justified. The architect also successfully ran `dotnet build SaveMyEyesUltimateEdition.csproj --no-restore` with zero warnings/errors; the similarly named `_SN.csproj` is stale generated metadata and is not the current product project.

- **Laser-door material property blocks:** ripped LaserCutObject.Update reads/writes _GlowStrength through a MaterialPropertyBlock, whereas this controller changes instance materials. A property block would override material values, but the game creates an empty block and no independent nonzero producer was found in the ripped source. Also, cutObject is the parent of HoleMesh, so the material controller's recursive scan includes both renderers initially. Consequently this is a runtime inspection case, not a confirmed unscaled-glow defect. Do not redesign this path based only on the presence of a property block. Validate zero and restoration before/after cutting, after streaming/reload, and during any active property-block fade.
- **Material ownership:** Renderer.materials creates instances and the controller has no explicit cleanup. Inspect actual ownership before destroying materials that another game component may use; favor targeted property-block changes only if they preserve game-owned fading. Avoid an unproven lifecycle refactor.
- **Aurora scope:** known spark/fire IDs and four streamed damage FX roots are covered; this does not prove all Aurora lights, explosion sequences, arbitrary environment flashes or damage overlays are covered. Record limits rather than expanding to unrelated systems.
- **Editor preview:** ConfigFile is uninitialized under UNITY_EDITOR. Runtime compilation passes; inspector-driven play-mode use of these components needs an explicit initialized config if it becomes a supported workflow. Do not claim it currently works or expand the review into editor tooling.
- No in-game or Unity play-mode visual test was performed during the independent review. Successful source compilation cannot establish shader output, visual comfort, execution-order completeness or third-party compatibility.

## Implementation and validation order

1. Fix R1–R3 with focused game-aware changes, preserving settings compatibility and original behavior at the restoration settings.
2. Apply R4–R7 within this mod. Keep optional visual-policy choices explicit and avoid unnecessary abstractions.
3. Compile runtime and editor configurations with C# 7.3. Use meaningful checks for burst scaling and flare envelope boundaries where practical; do not add tests merely mirroring assignments.
4. Have a separate reviewer inspect the implementation for regressions, especially play/stop/first-use, emissions initially disabled in a prefab, live zero restoration, and game flashes settings.
5. Report separately which compile/static checks passed and which in-game scenarios still require validation. Preserve this report as the original review; record implementation outcomes separately.
