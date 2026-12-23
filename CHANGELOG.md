# Changelog

All notable changes to this project are documented here. Format loosely follows
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

The history of the two tools this one replaces lives in their own repositories
(Snow Fixer up to 1.2.14, AutoBlend up to 1.2.12).

## [2.0.7] - 2026-12-23

- A small window shows when a generation succeeds. "Done" closes the app; the title bar cross or Escape only closes that window.
- German, Spanish, Italian, Portuguese and Turkish are now complete: card titles, buttons, status messages and counters were still in English.

## [2.0.6] - 2026-12-23

### Changed
- **The PBR box is now "I use a PBR landscape texture pack"** and sits in the Setup card, with a line that says when to tick it. If loose PBR landscape textures are in the load order and the box is not ticked, Generate asks first (an `--autostart` run only writes it in the log).
- **Snow options renamed, each with a plain explanation under it**: "Snow footstep sounds on snowy parts", "Hide small rocks that flicker with snow shaders", "No snow on glaciers and ice". The settings themselves are unchanged.

## [2.0.5] - 2026-12-20

### Fixed
- **The output folder is now emptied before each run.** Only the meshes and the plugin were removed: the generated textures, `PBRNifPatcher\LandscapeFixer_blend.json` and the `PBRTextureSets` json of an earlier run stayed there, so an old texture could still win over a new texture pack's, and PG Patcher still applied the old PBR json after "Generate PBR slots" was unticked. As before, nothing is deleted unless the folder holds the plugin or the log of a previous run.

## [2.0.4] - 2026-12-17

### Added
- **`--autostart`**: presses Generate with the saved settings as soon as the window opens, then closes, for unattended runs (e.g. a script that runs Landscape Fixer, PGPatcher and LOD generation in a row). Exit code 0 = done, 1 = stopped on an error, 2 = not started (a setting is missing or wrong); the messages go to `%APPDATA%\LandscapeFixer\autostart.log`. No message box is shown in this mode, the crash box included.

## [2.0.3] - 2026-12-06

### Fixed
- **The vanilla texture was not replaced by the PBR one on some shapes** (e.g. `rocks01` on the dirt cliffs with Vanaheimr). Those shapes now get the PBR texture. Checked with Vanaheimr + PGPatcher: shapes with the PBR flag but a vanilla diffuse went from 174 to 44 (the remaining ones are not in meshes written by this tool), and the three dirt cliff records that had no Alternate Texture on `TinyRocks` are fixed.

## [2.0.2] - 2026-11-22

### Changed
- The "Could not resolve existing TextureSet referenced by shape ..." warning is now one line in the log with a count, the plugins named by those references and the first examples, instead of one line per shape. It means a record's Alternate Texture points at a TextureSet that no plugin of the load order defines - typically a generated plugin (PGPatcher's `PG_*.esp`, an earlier Landscape Fixer output) left active while the plugin holding those TextureSets is not. The shapes are left untouched; disable the outputs of generated plugins before running (as the readme says).
- The package folder is always called `LandscapeFixer` (the .7z has it as its root folder), with the version only in the archive name, so the path of the executable set in the mod manager survives an update. The packaging script now writes the .zip and the .7z, with the one-word `LandscapeFixer.ini` that makes Mod Organizer 2 install the archive as a mod.

## [2.0.1] - 2026-11-07

### Fixed
- **Creation Club plugins are now part of the load order the tool works on.** They are loaded by the game from
  `Skyrim.ccc`, not `plugins.txt`, so the tool didn't see them at all: for every terrain cell it copied the
  record of the plugins it knew, and since `LandscapeFixer.esp` loads after the Creation Club plugins, that
  copy silently reverted what they changed. On the test load order 17 cells were affected - Myrwatch (its well
  and its platform ended up floating above the ground), Be a Farmer, Hearthstead, Zombies, Hall. With the
  Creation Club plugins in, 0 cells revert a Creation Club terrain edit (7505 terrain records processed).

### Changed
- The "Only process meshes inside a landscape folder" switch is gone: the tool only ever touches meshes in a
  landscape folder (plus the ones matching the **Additional Meshes** list), and there is no way to lift that
  limit any more. An old settings file that still carries the switch is read without any problem.

## [2.0.0] - 2026-11-06

### Changed
- **New window**, dark and flat like TreeLODGen's, in place of the wxWidgets launcher: Setup, Landscape, Blend
  and Snow are collapsible cards (Blend and Snow unfold when ticked), the help texts are tooltips, the panel
  on the right shows what the run changed (blend meshes, TextureSets, snow records and
  meshes, terrain and meshes cleaned, ...) next to the messages of the run. Language is under the gear.
  The tool is now one self-contained exe plus the texture tools - no .NET runtime folder, no native shell.
- **Settings are kept per Mod Organizer 2 instance.** The tool finds the instance it is installed in
  (`<instance>\mods\...`, from the real process path - the module path is the virtual one under MO2) and
  reads/writes `%APPDATA%\LandscapeFixer\instances\<instance>.json`, with that instance's MO2 path, profile,
  game folder and output folder. Before, one shared file carried the last modlist's paths, so a run started
  from one modlist could read another one's profile. Outside MO2 the shared `settings.json` is used as before.
- Generate PBR slots is switched off and explained (not just greyed) on Legendary Edition.

### Fixed
- **A run with a Game Location that doesn't hold the game** (no `Data\Skyrim.esm`) used to go on and wipe every
  reference to Skyrim.esm from the output - regions, locations, ingredients all null (reported on Discord).
  It now stops with a clear error, and the official plugins are never treated as missing.

### Added
- First merged version: the blend pass (AutoBlend 1.2.12) and the snow pass (Snow Fixer 1.2.14) in one
  run, one output folder and one ESL-flagged plugin, `LandscapeFixer.esp`.
- Landscape scope: only meshes with a `landscape` folder in their path are processed; an
  "Additional Meshes" list adds wildcard patterns for the rest.
- Passes can be switched on and off, and the blend pass has its own card (PBR slots, auto-generate
  allowlist, blacklists).

### Fixed
- **A straight seam along a cell border (one side lighter) when "Clear on all terrain" was on.** Since Snow
  Fixer 1.2.11 a terrain cell was skipped as "deliberately repainted by a mod" as soon as its vertex
  colors differed from vanilla by a single value - but a mod that merely re-saves a cell (a grass fix, a
  seam fix) nudges a few colors by a few levels out of 255. On the test load order 15 cells (all from one
  grass-fix mod, 1.1/255 on average, 8.2/255 at most) stayed tinted while every neighbour was cleared.
  Only a mean difference above 16/255 per channel now counts as a mod's own paint job and is kept.
- **`MissingModException` ("A referenced mod was not present on the load order being sorted against") when
  writing the plugin**, e.g. with a Creation Club plugin loaded through Skyrim.ccc rather than plugins.txt
  (reported on Nexus against Snow Fixer 1.2.14). Masters outside the active plugin list are slotted in right
  after the game's base masters and the write is retried; if sorting is still impossible the plugin is
  written with the default master order instead.

### Changed
- A snow record only gets a mesh copy (and a plugin override) when one of the snow fixes actually
  changed something in its mesh; otherwise the copy is dropped and the record is left alone. On the
  test load order with collision remapping and decal hiding on, 126 copies instead of 232.
- The default mesh blacklists were trimmed to what exists under the landscape folders (blend: trees,
  ice, icebergs, glaciers, roads, plants; snow: trees, ice, icebergs, glaciers, wet, lod).
  The blend EditorID keywords lose `glass`, `cave`, `mine`, `unique` and `wet` (ice, frozen, road remain).
- "Clear vertex colors on all landscape meshes" is now done in place, once per mesh, on the winning
  mesh at its own vanilla path - no more one copy per record (1166 fewer meshes on the test load
  order). "Only on the generated snow meshes" still uses the snow copies.
- A snow copy is taken from the blend-patched mesh when the blend pass patched it, so both fixes end up
  in the same file.
- The default snow mesh blacklist no longer lists `clutter`, `architecture` and `dungeons`: the
  landscape scope replaces them.

### Verified
- Blend pass alone, scope unrestricted: byte-identical meshes and textures to AutoBlend 1.2.12 on a
  real load order. Snow pass alone: byte-identical meshes to Snow Fixer 1.2.14.
