# Holo Displays: Design Document

| | |
|---|---|
| **Status** | The first iteration is built and compiles in Unity. The first game test, on 24 December 2026, led to changes to the console and the hologram shader. A second test the same day, with every entry unlocked, went well: all holograms looked right except the Crabsnake (section 4.3), whose fix has not been tried in the game yet. |
| **Target** | Subnautica (Oct-2025 83031), Unity 2019.4.36f1, Nautilus 1.0.0-pre.57 |
| **Decided** | 24 December 2026, see [section 10](#10-decisions) |
| **Mod folder** | `Assets/Mods/HoloDisplays_SN` |
| **Below Zero** | Later port, see [section 9](#9-below-zero) |

This design is based on the draft mod, its proof of concept scene, the exported game source in `GameFiles~`, the Nautilus source, and the other mods in this repository. Points that have not been tried in the game are marked **to verify**.

## 1. Summary

The mod adds one Habitat Builder item, the **Holo Display**. It is a projector base with a console beside it. The projector shows a slowly rotating hologram of an object the player has unlocked in the PDA Encyclopaedia. The console picks the object and controls the rotation.

The main design choices are:

- **The encyclopaedia entry is the unit of selection.** Each displayable, unlocked entry is one item in the Previous/Next cycle of its category.
- **Entries are matched to models using the game's own scanner data**, with two overrides: the Cyclops and the Sea Emperor.
- **A hologram is a stripped copy of the game prefab.** Only the visual parts and the `Animator` are kept, and everything else is removed before it can run.
- **No Harmony patches are expected.** The game and Nautilus already expose what is needed.

## 2. Specification

### 2.1 Building

| ID | Requirement |
|---|---|
| B1 | The Habitat Builder has one new item, "Holo Display", under Interior Modules. |
| B2 | It is placed on the floor inside a base or the Cyclops, and can be rotated during placement. |
| B3 | While it is a ghost or partly built, it shows no hologram and the console is off. |
| B4 | It can be deconstructed at any time, and refunds its materials like any other item. |
| B5 | A base or Cyclops can hold any number of Holo Displays, each with its own object, speed and scale. |
| B6 | It needs power but uses none. Without power, the hologram is hidden and the console is off. When power returns, it shows the same object at the same speed and scale. |

### 2.2 Choosing an object

| ID | Requirement |
|---|---|
| S0 | Any object that the game links to a prefab is offered. Section 4.2 has the rule. |
| S1 | Only objects whose encyclopaedia entry is unlocked in the current save are offered. |
| S2 | **Previous** and **Next** step through the objects in the current category and wrap around at the ends. |
| S2a | The category buttons step through the categories in the same way, and select the first object in the new one. They are disabled if there is only one category. |
| S3 | Categories are ordered by displayed name, and so are the objects in each. Section 4.2 lists the categories. |
| S4 | The console shows the names of the object and its category exactly as the PDA shows them, in the player's language. |
| S5 | An entry unlocked while the display exists becomes available without a reload. The current selection does not change. |
| S6 | Entries without a prefab, such as logs, are not offered. An object whose prefab turns out to have nothing to show is skipped when it is selected, and is not offered again in that session. |
| S7 | A newly built display selects the first available object. If there are none, the console says so and Previous/Next are disabled. |

### 2.3 Rotation

| ID | Requirement |
|---|---|
| R1 | **Rotate Right** raises the speed by one step and **Rotate Left** lowers it by one step. |
| R2 | Positive speeds rotate right, negative speeds rotate left, and 0 is stopped. |
| R3 | The speed stops at the maximum and minimum. The matching button is disabled there. |
| R4 | Rotation is around the vertical axis through the centre of the object. |
| R5 | Changing the object keeps the current speed. |

The values for now are a step of 10°/s, a range of -50 to +50°/s, and a default of +10°/s. These keep the default and maximum already set in the draft prefab.

"Right" means clockwise when seen from above, and "left" means anticlockwise. This matches a positive turn about the Y axis in Unity, so the speed is applied as it is. The first version turned the other way, which felt wrong in the game.

### 2.4 Hologram

| ID | Requirement |
|---|---|
| H1 | Every object is scaled to fit the same display volume, so a Peeper and a Reaper Leviathan are both readable. |
| H1a | **Scale Up** and **Scale Down** make the hologram larger or smaller than that fitted size, by one step at a time. The scale stops at the maximum and minimum, and the matching button is disabled there. Changing the object keeps the current scale. |
| H2 | The whole object uses the hologram material. It casts and receives no shadows. |
| H3 | Objects with an `Animator` play the idle animation the game gives them by default. No animation is added or tuned. The one exception is the Crabsnake (section 4.3). |
| H4 | The hologram has no gameplay effect: no collision, sound, AI, scanning, picking up, or saving. |

### 2.5 Saving

| ID | Requirement |
|---|---|
| P1 | Each display's object, speed and scale are stored with the save game and restored on load. |
| P2 | If a saved object is no longer available, for example because another mod was removed, the display falls back as in S7. |

### 2.6 Out of scope for version 1

- Choosing the colour or size of the hologram.
- Objects that the game doesn't link to a prefab, such as the alien artefacts and skeletons (section 4.2).
- Any animation beyond the default idle, except for the Crabsnake (section 4.3).
- Searching.
- Showing encyclopaedia text on the console.

## 3. The draft before the first iteration

This section records the draft that the first iteration was built on. Section 5 describes the mod as it is now.

### 3.1 Ready to build on

- `HoloDisplay.prefab` has the projector base, the console mesh, a `HologramTransform` anchor 1.65 m above the root, and a console screen with a name label and four buttons.
- The console screen already carries the game's `uGUI_GraphicRaycaster` and `uGUI_NavigableControlGrid`, copied from the Moonpool Upgrade Console.
- `HologramConsole.cs` has working speed buttons and replaces every material on the test Peeper with the hologram material. `PreviousObject`, `NextObject` and `RefreshKnownTechTypes` are empty.
- `HoloDisplaysPlugin.cs` sets up logging, options and the asset bundle, but registers no prefab.

### 3.2 Problems found in the draft

These would stop the mod from working or packaging correctly. Status is as of 24 December 2026, from reading the files. The scripts compile in Unity, but nothing has been tested in play mode or in the game.

| # | Where | Problem | Proposed fix | Status |
|---|---|---|---|---|
| 1 | `HoloDisplays_SN.asset` | The bundle is named `holodisplay`**`ss`**`assetbundle`, but the plugin loads `holodisplaysassetbundle`. | Correct the name in the manifest. | Fixed |
| 2 | `HoloDisplays_SN.asset` | The bundle has no assets assigned. | Add the prefab, icon and material. | Fixed |
| 3 | `HoloDisplays_SN.asset` | `AssemblyMergeSettings` still has the More Aquariums assembly as its primary assembly. | Point it at `HoloDisplays_SN`. | Fixed |
| 4 | `README.md`, `openmods.json` | Both are still the More Aquariums text, including the `more-aquariums-sn` slug. | Rewrite before the first release. | Fixed |
| 5 | `HologramConsole.cs` | The minimum speed is 0, and `UpdateRotation` returns when the speed is 0 or less, so it can never rotate left. | Apply section 2.3. | Fixed |
| 6 | `HologramConsole.cs` | `UpdateHologram` sets four global shader values every frame. Neither the shader in use nor the plain Hologram shader reads them. | Remove the method. | Fixed |
| 7 | `HologramConsole.cs` | It reads `Renderer.materials` repeatedly, which creates material copies that are never destroyed. | Use `sharedMaterials`. | Fixed |
| 8 | `HoloDisplay.prefab` | It has no colliders, no `ConstructableBounds`, and no input component to give the player a cursor. | Add them, see section 5. | Fixed |
| 9 | `HologramBase.prefab` | Its mesh and material belong to More Aquariums. | Copy both into this mod, so a change there cannot alter this one. | Fixed, with a new model, materials and textures |

The console screen position, dome collider and material, placement bounds and build ghost problems found in the new prefab are also fixed. `HologramConsole` and `HologramTransform` are direct children of the prefab root, as section 5.2 requires.

## 4. From encyclopaedia entry to model

An encyclopaedia entry holds a text key, a category path and artwork. It has no link to a `TechType` or a prefab, so the mod has to make that link.

### 4.1 How an entry is matched

The game's scanner table (`PDAScanner.EntryData`) links the two: each row has a `TechType`, the encyclopaedia key it unlocks, and the blueprint it unlocks. For each unlocked entry, the first rule that yields a prefab wins:

1. **Override**, for the Cyclops and the Sea Emperor (section 4.3).
2. **Scanner row that is not a fragment**: use its `TechType`. This covers the creatures.
3. **Scanner row that is a fragment**: use the *blueprint* `TechType`, so the entry shows a Seamoth rather than a Seamoth fragment.

4. **The entry's own key**, if it is also the name of a `TechType`. This covers objects that can't be scanned, such as the Scanner and the Solar Panel.

An entry with no match is not offered.

### 4.2 What is in scope

Eligibility is decided in two steps, so that the mod never has to load prefabs only to find out which are usable:

1. **When the list is built**, an unlocked entry is included if section 4.1 finds a prefab for it. This only reads the game's tables. No prefab is loaded.
2. **When the object is selected**, its prefab is loaded and prepared (section 5.5). If it has no mesh to show, the display moves on to the next object in the direction the player was going, or to the next category if nothing else in this one can be shown. The object is left out for the rest of the session, by every display.

**Categories** come from the encyclopaedia: an entry's category is its path in the PDA, and the label is the game's text for that path. There are three exceptions. The three kinds of flora (`Exploitable`, `Land` and `Sea`) are one category, with the game's own "Flora" label. "Power" is part of "Habitat Installations". The game's "Scan Data" is shown as "Alien Artefacts", which is the mod's own text. A category only appears once something in it is unlocked. In English, with everything unlocked, they are:

| Category | Path | Entries |
|---|---|---|
| Alien Artefacts | `DownloadedData/Precursor/Scan` | 5 |
| Carnivores | `Lifeforms/Fauna/Carnivores` | 14 |
| Coral | `Lifeforms/Coral` | 7 |
| Equipment | `Tech/Equipment` | 9 |
| Flora | `Lifeforms/Flora` and the paths under it | 47 |
| Geological Data | `PlanetaryGeology` | 12 |
| Habitat Installations | `Tech/Habitats` and `Tech/Power` | 18 |
| Herbivores - Large | `Lifeforms/Fauna/LargeHerbivores` | 7 |
| Herbivores - Small | `Lifeforms/Fauna/SmallHerbivores` | 14 |
| Leviathans | `Lifeforms/Fauna/Leviathans` | 8 |
| Scavengers & Parasites | `Lifeforms/Fauna/Scavengers` | 9 |
| Vehicles | `Tech/Vehicles` | 6 |

The counts, 156 in total, come from the exported `PDAData` and `EntTechData`. They are what step 1 includes. Of the base pieces, the Moonpool and Scanner Room have no mesh in their prefabs, because the game assembles them when they are built, so step 2 skips them. How the other new objects look as holograms is **to verify**.

The rest of the alien objects and the skeletons are scannable, but the game has no link from their `TechType` to a prefab, so step 1 leaves them out. They would need a list of prefabs written by hand. Objects added by other mods appear if they follow the same rules as the game's own.

### 4.3 Special cases

**Cyclops.** It is not in the prefab database, but it is easier to reach than my first draft said. The game loads the Cyclops at the start of every session and keeps it as an inactive object, available from `LightmappedPrefabs.main.GetScenePrefab("Cyclops")`.

The whole submarine has 476 renderers, including its interior, so copying it would be wasteful. However, it contains the small model used by its own holographic display on the bridge: `HolographicDisplay/HolographicDisplayVisuals/CyclopsMini_Mid`, with 14 renderers. The plan is to copy only that part. Whether it looks good at this size and in our material is **to verify**. The fallback is a chosen set of outer hull parts.

**Sea Emperor Leviathan.** No adult prefab is in the prefab database. `SeaEmperorJuvenile` is, and would stand in for it.

**Seaglide.** It matches a prefab, but only its `3rd Person Model` child should be shown. The prefab also has active objects for its map projection, which would clutter the hologram. The third person model has no `Animator`, so the Seaglide is static. The animated version is the inactive first person model, which is made to be seen from the player's view.

**Crabsnake.** Its default animation is not an idle but the pose for hiding in its mushroom: upright, motionless, and about 20 m behind and 13 m below the place where the model is measured. The hologram therefore looked like a pole circling far from the base. `CrabsnakeHologramAnimation` plays the game's own swim animation instead, which stays where the model is measured. That the Crabsnake now swims above the base is **to verify**.

## 5. Architecture

### 5.1 Components

| Type | Kind | Responsibility |
|---|---|---|
| `HoloDisplaysPlugin` | Plugin | Startup: logging, options, bundle, localisation, save data, prefab registration. |
| `HoloDisplayPrefab` | Static class | Registers the buildable: recipe, unlock, icon, placement and prefab setup. |
| `BuilderPatches` | Harmony patch | Makes the console face the player when they start to place a display (section 5.3). |
| `HoloDisplay` | Component on the root | Owns one display's selection, speed and scale. Reacts to construction and power, and connects the parts below. |
| `HologramConsole` | Component | The screen only. Raises events for the eight buttons, and shows the names and states it is given. |
| `HologramConsoleInput` | Component | Gives the player a cursor at the console and releases it on exit. |
| `HologramConsoleLift` | Component on the root | Raises the console when it is clicked, and retracts it when it is not in use (section 5.8). |
| `HologramConsoleClickTarget` | Component | The area around the retracted console that the player clicks to raise it. |
| `HologramProjector` | Component | Shows, scales, rotates and clears one display's copy of a hologram. |
| `HologramCache` | Component, one shared | Loads each object once per game session, and gives displays the finished template. |
| `HologramTemplateBuilder` | Static class | Strips, converts, measures and centres one object to make its template. |
| `CrabsnakeHologramAnimation` | Component on the Crabsnake hologram only | Plays its swim animation instead of its default pose (section 4.3). |
| `HologramTemplate` | Plain class | One finished template and its size. |
| `HologramCatalog` | Plain class, one shared | Builds the ordered list of available objects, and applies section 4. |
| `HologramEntry` | Plain class | One object in the catalogue: its key, category, category name, name and model. |
| `HoloDisplaySaveData`, `HoloDisplayState` | Nautilus `SaveDataCache`, and one record in it | Stores selection, speed and scale for each display. |

The draft `HologramConsole` mixed the screen, rotation and materials. Its rotation code moved to `HologramProjector`, its material code to `HologramTemplateBuilder`, and its speed settings to `HoloDisplay`. This is the only restructuring done, and it follows the separation of concerns rule in `AGENTS.md`.

```mermaid
flowchart LR
    Player -->|cursor| Input[HologramConsoleInput]
    Input --> Console[HologramConsole]
    Console -->|button events| Display[HoloDisplay]
    Display -->|name and states| Console
    Player -->|click| Lift[HologramConsoleLift]
    Display -->|power| Lift
    Lift -->|screen on or off| Console
    Lift -->|cursor| Input
    Display -->|next or previous| Catalog[HologramCatalog]
    Catalog -->|reads| PDA[(PDAEncyclopedia and PDAScanner)]
    Display -->|show, speed, scale| Projector[HologramProjector]
    Projector -->|asks for a copy| Cache[HologramCache]
    Cache -->|loads once| Prefabs[(Game prefabs)]
    Display <--> Save[(HoloDisplaySaveData)]
```

### 5.2 Prefab layout

```
HoloDisplay                 HoloDisplay, HologramConsole, HologramConsoleLift,
                            PowerConsumer, ConstructableBounds
                            + added at registration: PrefabIdentifier, TechTag,
                              LargeWorldEntity, SkyApplier, Constructable
├── HoloDisplayModel        everything solid; this is Constructable.model
│   ├── HologramBase        MeshCollider
│   │   └── BaseCover       MeshCollider
│   ├── HologramConsole     the stand; MeshCollider
│   └── HologramConsoleHead the frame and screen; MeshCollider
├── HologramConsoleClickTarget
│                           HologramConsoleClickTarget, trigger BoxCollider,
│                           on the Useable layer
├── HologramConsoleScreen
│   └── EditScreen          HologramConsoleInput, Canvas, raycaster, control grid
└── HologramTransform       HologramProjector; empty until an object is shown
```

The `HologramConsoleScreen` object and `HologramTransform` must stay outside `HoloDisplayModel`. The game copies `Constructable.model` to make the build ghost and changes the materials on that copy, so anything inside it would appear in the ghost.

`HoloDisplay` must be on the root. The game only sends `OnConstructedChanged` to components on the same object as `Constructable`.

### 5.3 Registration

Follow `CuddleCamMonitorPrefab`, the closest match in this repository. It loads its own prefab from the bundle, then calls `PrefabUtils.AddBasicComponents` and `PrefabUtils.AddConstructable`. Unlike CuddleCam, no vanilla mesh is borrowed at runtime.

This fits better than cloning a vanilla item as Pet Console does, since nothing from a clone would be kept.

**Placement.** The flags are `Ground | Base | Submarine | Rotatable`. `Submarine` sets the game's `allowedInSub`, which is what permits the Cyclops. An item built there becomes a child of the submarine, so it moves with it. The display is about 2.7 m square, so where it fits in the Cyclops is **to verify**.

**Power.** `PowerConsumer` finds the power supply of the base or Cyclops that the display is in, and `IsPowered()` says whether it is on. The mod never calls `ConsumePower`, so nothing is used. `HoloDisplay` responds only when the power state changes. Behaviour in the Cyclops is **to verify**.

**Meshes.** The model's meshes stay in the bundle, in `HoloDisplayModel.fbx`, and will be developed further in Blender. The console mesh started from the game's own, so for now the bundle contains a copy of a game asset.

**Starting direction.** The game turns an item's front (+Z) towards the player who is placing it, but the console is on the prefab's +X side. `BuilderPatches` starts the game's own placement rotation at -90 degrees for this item, so the console faces the player, who can still rotate it. The prefab is not turned, because that would also turn displays that are already built.

### 5.4 The catalogue

- It reads `PDAEncyclopedia.GetEntries()` for what is unlocked and `PDAScanner.GetAllEntriesData()` for the links.
- It is built when a display first needs it, then marked out of date by `PDAEncyclopedia.onAdd` and rebuilt on next use.
- Selection is held as the encyclopaedia **key**, never as a position, because positions move when entries unlock.
- The game clears its encyclopaedia and event handlers on returning to the main menu. The catalogue must reset and subscribe again for each loaded game.

### 5.5 Making a hologram safely

A creature prefab carries AI, physics, sound and save identifiers. The Reaper prefab has 41 script components. If any of them start, the display could spawn a live creature or write it into the save.

Each object is processed **once per game session** into a finished, inactive *template*:

1. Load the prefab, or take it from the override source.
2. Instantiate it under an **inactive** parent, so no `Awake` runs. Where section 4.3 names a part, copy only that part.
3. Keep only the most detailed level where the object has a `LODGroup`, and remove the group. Otherwise the game would choose a low-detail model, because the hologram is small on screen.
4. Destroy every component except transforms, mesh filters, mesh and skinned mesh renderers, and `Animator`. Some components require others, so removal needs more than one pass.
5. On each `Animator`, turn off `applyRootMotion` and `fireEvents`.
6. Replace all materials with the shared hologram material and turn off shadows.
7. Measure the combined bounds from the meshes, since the template is never active. Centre it, and record its size.
8. Store it in `HologramCache`, only once every step has finished.

A display then clones the template under its own `HologramTransform`, scales the clone to fit, and destroys its previous clone. The display volume is set on `HologramProjector` in the prefab: 2.0 m across, measured so that the object can turn within it, and 1.4 m high. Clones are needed because each display has its own rotation and animation. They share the template's meshes, animator controller and hologram material, so a clone is cheap.

The player's scale multiplies that fitted size. It starts at 1, and for now goes from 0.5 to 1.5 in steps of 0.1. All four values are on `HoloDisplay` in the prefab. The hologram grows from its centre, 1.5 m up. Above about 1.25, the tallest holograms dip into the projector and the widest ones reach past the base. Wide holograms can pass through the raised console at any scale from about 0.85.

Loading is asynchronous, so quick presses of Next can finish out of order. Each display numbers its requests and ignores any result that is not from its latest one. The template is still kept for next time. The old hologram stays visible until the new one is ready.

If a prefab fails to load or has no renderers, the cache logs one warning and remembers the failure for the session. The display then moves on to another object (section 4.2).

#### The shared cache

- **Key.** Templates are stored by encyclopaedia key, the same key used for selection and saving.
- **Shared loads.** If two displays ask for the same object while it is loading, both wait for the same load. The cache runs the load, not the display, so deconstructing a display does not cancel it for the others.
- **Lifetime.** Templates are kept until the player leaves the game session. Deconstructing a display destroys its clone, not the template. None are dropped earlier, so an object is never processed twice in a session.
- **Clearing.** The cache is an active object in the game scene, with the templates under an inactive child. The game destroys it on returning to the main menu, and its `OnDestroy` clears the list and releases the loaded prefabs. The next session starts empty.
- **Source prefabs.** `CraftData.GetPrefabForTechTypeAsync` never releases what it loads and gives no way to do so. The cache calls `PrefabDatabase.GetPrefabAsync` instead and keeps the request. It must not release it while the template exists, because the template uses the prefab's meshes.

**Memory.** The template adds little, since it has no meshes or textures of its own. The real cost is the source prefab, whose meshes and original textures stay in memory even though the hologram does not use the textures. That is also true for any copy of the creature already loaded in the world, so nothing is stored twice. The worst case is all 156 objects, and only if the player views every one. The total is measured in build stage 2 (**to verify**). If it is too high, the fallback is a limit that drops the least recently used templates that no display is showing.

### 5.6 Idle animation

The `Animator` is kept as it is, with no parameters set by the mod, except on the Crabsnake (section 4.3). This should give a calm idle without extra work. I checked seven controllers (Peeper, Stalker, Reaper Leviathan, Sea Dragon, Sea Treader, Seamoth and Prawn Suit):

- The five creatures start in their normal swim or walk state. The speed value defaults to 0, or to 1 for the Stalker and Sea Dragon.
- The Seamoth and Prawn Suit start in their "player out" state.
- Attacks, flinches and roars only start when a script asks for them, and those scripts have been removed.

No creature controller contains its own scripts. The two settings in step 5 are precautions, not tweaks. Root motion could move a hologram off its base, and some of the game's clips call functions on the scripts that were removed, which would log errors.

The Cyclops and Seaglide models are static. If an animation looks wrong on a particular object, we decide then whether to change it. Things to watch for are creatures drifting out of the display volume, since the fit is measured once, and poses that look odd without movement (**to verify**).

### 5.7 Shader and material

`HologramMaterial` uses the pack's **HologramFresnelColor** shader. The first game test showed that **HologramDepthFade** was hard to make out: its glow was a dark blue, and surfaces facing the player were almost clear.

The Unity project uses the Gamma colour space, but the game uses Linear. The hologram therefore looks much fainter in the game than in the editor, so its brightness must be judged in the game. The two colours are set well above 1 to make up for this. A `_Power` below 1 spreads the glow from the edges across the whole body.

- The pack's hologram shaders are transparent surface shaders for the built-in render pipeline, which suits Unity 2019.4.
- Rendering in the game's lighting, underwater and through base windows is **to verify**. This is the first thing to look at in the first iteration, because the look of the mod depends on it.
- One shared material instance serves every hologram.
- `SkyApplier` is given its renderer list at registration, before any hologram exists, so it will not touch the holograms.

**Licence.** The pack's source stays out of Git, which `.gitignore` already ensures for `Assets/ThirdPartyAssets`. The Asset Store's EULA FAQ allows assets that are embedded in a product with substantial original work. It does not mention mods, so please check the full terms before release. The compiled shader would ship inside the bundle.

### 5.8 Console interaction

`HologramConsoleInput` derives from the game's `uGUI_InputGroup`, as the vanilla `SubNameInput` on the Upgrade Console and this repository's `PetConsoleInput` both do. It gives:

- a hand prompt when the player looks at the screen, showing the item's name;
- a free cursor on click;
- release on the cancel button, on Escape, or beyond 3 m;
- gamepad navigation through `uGUI_NavigableControlGrid`.

The game exports the screen's font and image material in a form that does not display properly, so `HologramConsole` replaces both with the game's own when the display starts. This does not show in the editor.

The category is at the top of the screen, between its own **Prev** and **Next** buttons. The object's name is below it, with **Previous** and **Next** underneath. **Rotate Left**, **Rotate Right**, **Scale Down** and **Scale Up** are along the bottom.

The screen works in the same way as the vanilla Upgrade Console. Its background image is enabled, as it is there, so the whole screen responds to the pointer and not only the buttons.

#### Raising and retracting

The console rests low, so that it doesn't block the view of the hologram. It rises when the player clicks it, not when they come near, so that consoles don't move every time someone walks past. This part is built, but has not been tried in the game (**to verify**).

- **Clicking it while it is down.** The buttons are off then, so the player clicks `HologramConsoleClickTarget`, an invisible box around the retracted console. The game only lets the player click a trigger if it is on the `Useable` layer. The box is only there while the console is down or on its way down, and has power.
- **Rising.** The stand and the head move together over 0.5 s, and can reverse at any point. The head tilts back as it goes down, and the stand slides into the base. When the console is fully raised, the buttons appear and the player gets the cursor.
- **Retracting.** The console goes down 3 s after the player leaves the screen, and at once if the power goes. It also starts down when a save loads, so nothing about it is saved.
- **The names of the object and its category stay visible**, so that the player can see what is projected without raising the console. They go off only when there is no power. `HologramConsoleScreen` follows the head from code. It can't be a child of the head, because everything in `HoloDisplayModel` appears in the build ghost.
- **The buttons are only there while the console is fully raised**, so they can't be used while it moves. At other times a `CanvasGroup` stops the screen from responding to the pointer, so clicking the name on the lowered console raises it.
- **Colliders.** Those of the stand and head are off while they move, so that they can't push the player. When the console stops, each one stays off until the player is clear of it, because the game pushes the player out of any collider that they are inside. This has not been tried in the game (**to verify**).
- **Raised pose.** This is the pose in the model. The retracted pose is an offset from it in the Inspector, so exporting the model again does not need new numbers. A stand offset of zero keeps the stand still.

### 5.9 Localisation

- **Text files.** `Localization` holds one JSON file per language, named exactly as the game names it, such as `French.json`. Nautilus loads the whole folder, and the build copies all of it, so a new language needs only a new file. There are files for English, French, German and Spanish.
- **Missing text.** Nautilus uses the English text for any key, or any language, that has no translation. The game treats `Spanish` and `Spanish (Latin America)` as separate languages, so the second one shows English until it has its own file.
- **Buttons.** Each button's text has the game's own `TranslationLiveUpdate` component with a key, such as `HoloDisplay_RotateLeft`. It sets the text when the button appears, and again if the player changes language. The English text in the prefab is only for the editor.
- **Names.** Object and category names come from the game's own text, so the mod doesn't translate them. The exception is "Alien Artefacts", which has the key `HoloDisplay_AlienArtefacts`.
- **Length.** The text on a small button is cut off if a word is wider than the button at the smallest font size. About 9 letters fit.

### 5.10 Saving

`HoloDisplaySaveData` holds a dictionary from the display's `PrefabIdentifier.Id` to its encyclopaedia key, speed and scale. Displays saved before the scale was added load at 1. This is the pattern used by Subnautica Pets.

- A display writes its state whenever it changes, so saving does not depend on the display being loaded at that moment.
- Its record is removed when deconstruction starts, and written again if construction completes.
- On load, the display looks up its record by ID once the loading screen has finished, when the save data and the encyclopaedia should both be ready (**to verify**).
- If a saved object is not available, the first one is shown but the saved choice is kept until the player picks another.

### 5.10 Performance

- The per-frame work for each active display is one rotation and one `Animator`, with no allocations by the mod. Animators do not run while off screen if they keep the game's culling settings.
- The first time an object is viewed in a session, loading and stripping it may cause a short hitch for large models such as the Prawn Suit (**to verify**). After that, any display only makes a clone.
- Templates are inactive, so they cost memory but no per-frame time.
- Each display holds one clone, of its current object. Clones are not pooled, because each selection makes only one.

## 6. Recipe, unlock and options

| Item | Decision |
|---|---|
| Recipe | Titanium ×2, Glass ×1, Copper Wire ×1, Computer Chip ×1 |
| Unlock | Available from the start. The Computer Chip delays it naturally. |
| Localisation | `Localization`: English, French, German and Spanish (section 5.9) |
| Mod options | Detailed Logging only, which already exists |

## 7. Build order

The first iteration is a complete, playable version of the design, with no separate rendering test. Oli then tries it on existing test saves that have a small number of objects unlocked.

| Stage | Work | Done when |
|---|---|---|
| 1. First iteration (built, being tested) | The parts below. | Oli can build a display in the game, step through the unlocked objects, change the speed, and reload the save. |
| 2. Full check | Fixes from the first iteration, and for any object that looks wrong. | All 156 objects have been stepped through once, and memory use has been measured before and after. |
| 3. Release | README, `openmods.json`, images. | Packaged and installed from the zip. |

The parts of the first iteration:

| Part | Work | Check in the game |
|---|---|---|
| Buildable | Registration, recipe, icon, placement and power. | It places, builds, deconstructs and reloads cleanly in a base and in the Cyclops, and switches off and on with the power. |
| Catalogue | Matching rules, special cases and live updates. | Previous/Next covers every unlocked, supported entry. |
| Projector and cache | Load, strip, fit, cache, clone, animate, rotate. | The hologram looks right by day, at night and near windows, idle animations play, and no live creature appears. Two displays showing the same object process it once, and the cache is empty after returning to the main menu. |
| Console | Buttons, name, empty state. | It works with mouse and gamepad. |
| Saving | Save data. | Several displays restore after a reload. |

**Testing.** `PDAEncyclopedia.AddAllEntries()` unlocks everything, which makes stage 2 practical. Matching and ordering are plain C# and suit Edit Mode tests. The buttons on `HologramConsole` in the inspector now only raise the button events. `HoloDisplaysSetupScene` can still be used to lay out the prefab, but its test Peeper no longer rotates or changes material in play mode, because the display needs the running game.

## 8. Risks

| Risk | Effect | Response |
|---|---|---|
| The shader looks wrong in the game's lighting | The mod's main feature fails | Check it first in the first iteration. The pack has other hologram shaders to fall back on. |
| Stripping misses something | Live creatures, sounds or bad saves | Keep a list of allowed components, not a list of removed ones. Test with a throwaway save. |
| Cached templates use too much memory | Lower performance on modest PCs | Measure in stage 2. Add a limit if needed (section 5.5). |
| Bounds are misleading | Objects too small or off centre | Allow a scale and offset for a named entry. |
| Some prefabs include effect or damage meshes | Clutter in the hologram | Skip inactive objects, and allow named exclusions for an entry. |
| An idle animation looks wrong without its scripts | A creature looks odd or drifts | Review case by case in stage 2. The simplest fix is to disable the `Animator` for that object. |
| A game update changes the tables | Some objects disappear | Unmatched entries are skipped and logged, so the display still works. |

## 9. Below Zero

I compared the exported Below Zero source for the main classes this design relies on.

| Area | Effect on a port |
|---|---|
| `PDAEncyclopedia` | Entries can be **hidden** and later **revealed**. The catalogue must skip hidden ones and listen for those events. |
| `PDAScanner` | The key, blueprint and encyclopaedia fields are the same, so the matching rules carry over. |
| `uGUI_InputGroup` | No differences in its public members, so the console carries over. |
| Nautilus `AddConstructable` | Does not set the ghost material for Below Zero. The port must supply one. |
| Content | The overrides must be worked out again, and the matching checked. |

I recommend finishing the Subnautica version first, then porting to `HoloDisplays_BZ`, as the other mods do. The game-specific parts are the catalogue and its rules, so no shared layer is needed now.

## 10. Decisions

Oli answered these on 24 December 2026. "For now" marks an answer that may change later.

| # | Question | Decision |
|---|---|---|
| Q1 | Should the display need power? | **Yes, but it uses none.** See B6 and section 5.3. |
| Q2 | Where can it be built? | **Bases and the Cyclops.** See B2 and section 5.3. |
| Q3 | How should the Cyclops appear? | **Included, using the game's miniature model.** See section 4.3. |
| Q4 | Should alien artefacts be included? | **Not at the moment.** |
| Q5 | Should base pieces be included? | **Not at the moment.** |
| Q6 | Ship the console mesh in the bundle, or borrow it from the game at runtime? | **Keep the meshes in the bundle.** They will be developed further in Blender. See section 5.3. |
| Q7 | Available from the start, or unlocked by scanning? | **From the start.** |
| Q8 | Are the speed range and recipe right? | **Yes, for now.** See sections 2.3 and 6. |
| Q9 | Which PDA "Vehicles" entries count as vehicles? | **Seamoth, Prawn Suit, Cyclops and Seaglide, for now.** See section 4.2. |

Decided earlier the same day:

- Only creatures and vehicles are offered for now.
- Holograms keep their `Animator` for the default idle animation, with no further tuning.
- Each object is processed once per game session and shared by all displays (section 5.5).
- The console screen works like the vanilla Moonpool Upgrade Console, with no added behaviour (section 5.8).

Decided later that day:

- The console rises when the player clicks it, not when they come near, and retracts when it is not in use (section 5.8).
- Previous and Next are at the top of the screen, and new buttons change the hologram's scale between a minimum and a maximum (sections 2.4 and 5.5).
- The object's name stays visible while the console is lowered (section 5.8).

Decided on 27 December 2026:

- The console faces the player when they start to place a display (section 5.3). This has not been tried in the game (**to verify**).
- The flora categories are merged into one, "Power" is part of "Habitat Installations", and "Scan Data" is shown as "Alien Artefacts" (section 4.2). This has not been tried in the game (**to verify**).
- The buttons are localised with the game's own component, with French, Spanish and German added. More languages will follow (section 5.9). This has not been tried in the game (**to verify**).
- Any object with a prefab and a mesh is offered. This replaces the limit to creatures and vehicles, and the answers to Q4, Q5 and Q9. Eligibility stays a simple check, with anything more done when an object is selected (section 4.2). This is built, but has not been tried in the game (**to verify**).
- The player chooses a category, and Previous and Next stay within it. Categories come from the PDA encyclopaedia (sections 2.2 and 4.2). This is built, but has not been tried in the game (**to verify**).
