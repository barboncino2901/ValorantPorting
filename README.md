# ValorantPorting [![Discord](https://img.shields.io/badge/Discord-join-5865F2?logo=discord&logoColor=white)](https://discord.gg/rzXpJP9bB7)
A free and open-source tool that automates porting Valorant agents, weapon skins, gun buddies, animations and maps
to Blender.

This is a community-updated fork of [Ka1serM/ValorantPorting](https://github.com/Ka1serM/ValorantPorting)
(the UE5 version by catxa2018), updated for current Valorant builds and **Blender 5**.

## What's new in this fork
- **Works with current Valorant (UE5)**: up-to-date CUE4Parse; mappings and the AES key download automatically at
  startup (from [uedb.dev](https://uedb.dev)), so the app keeps working after game patches.
- **Blender 5 support**: new PSK/PSA importer for Blender 5.x (the old add-ons broke in Blender 4.1+).
- **Animations tab**: every animation in the game, with readable names (agent, gun, skin, ability). Select an armature
  in Blender and double-click an animation to apply it. The list follows your Blender selection (3rd person,
  1st person, character select or gun). Agents keep their own face and body proportions.
- **Guns in hand**: select an agent in Blender, then send a gun - it snaps into the right hand and follows the
  animations (reloads included). Select a gun, then send a buddy - it hangs on the gun's buddy point.
  Guns have their own animations too (reload, equip, inspect), in sync with the agent's.
- **Scenes**: "Add to scene" an agent, a gun skin and animations (one for the agent, one for the gun), then
  "Send scene to Blender": the agent comes in with the gun in their hand and both animated, in one go (3rd or 1st person).
- **Animation presets**: save the scene bar as a preset (Presets tab) and send it again in one click.
- **Rename animations**: give any animation your own name (right-click > Rename); search still finds the original.
- **Sounds tab**: the game's ~21,000 sound effects and voice lines with readable, searchable names ("vandal reload",
  "jett dash"): listen, save as .wav, or put them on Blender's timeline.
- **Animation sounds**: animations that make sounds in game (equips, reloads, inspects, ability casts) bring them into
  Blender's Video Sequencer, each at its moment.
- **1st person camera**: exporting an agent's 1st person arms can add a camera at the player's eyes, with Valorant's
  field of view, that follows the animations.
- **Maps tab** (experimental): exports a whole map (USD) and imports it into Blender with Valorant's environment
  shaders rebuilt (two-layer blends, tints, painted vertex colors), the map's sun and a sky light.
- **Abilities tab**: ability models (Skye's dog, Raze's Boom Bot and grenade, Killjoy's turret, ...) with their in-game
  names, keys and icons. Models made of several parts come in assembled as in game (Chamber's trap), and rigs come with
  what hangs on them (Jett's Blade Storm knives on their bones). Their animations follow the Blender selection in the
  Animations tab. Abilities that are only effects (smokes, walls, fire) have no model, and models the game draws
  entirely with effects (Fade's Haunt orb) aren't listed.
- **Upgrade levels and models**: export a skin as it looks at any upgrade level (e.g. the Level 1 Neo Frontier
  model), and pick which agent models to export (3rd person, 1st person arms, character select).
- **Upper + lower body animations**: Riot splits many 3rd person animations into `_UB` and `_LB` halves; each pair
  also has a "(full body)" entry that applies both at once. You can also combine any two (e.g. an equip over a run: right-click >
  "Use as upper body" / "Use as lower body"), with warnings for combinations that don't fit.
- **Repeat loops**: runs, walks and idles can play several times in a row (Repeat ×2, ×3, ...).
- **Tidier animation list**: each entry shows which model it's for (3rd person, 1st person, gun, ...); ~5,000 montages
  that only repeated another animation are hidden, and montages that play several animations in a row (e.g. a
  character select intro, then its idle) come through as one "(sequence)".
- **Smarter animation search**: the best match comes first ("run forward", "vandal upper body"), and Riot's
  internal names and small typos are understood ("RunN", "vandl").
- **Updates from the app**: when a new release is out, a bar offers to update and shows what's new; the app downloads
  it from GitHub, swaps itself and restarts (Help > Check for updates checks by hand). Changes are listed in
  [CHANGELOG.md](CHANGELOG.md).
- **Favorites and recent**: right-click anything to favorite it; the "Show:" filter switches every tab between
  All, Favorites and Recent (what you sent to Blender).
- Skin fixes: chroma variants, scopes and silencers get the right materials; effect-only parts (liquids, dissolve
  shells) no longer cover the gun; hidden leftover geometry on agents (e.g. Neon, Miks) is removed.
- Default gun attachments (e.g. the Warden's scope), much lower memory use (~0.6 GB instead of 5 GB),
  faster map imports, and many smaller fixes.

## Installation

### Requirements
* Windows 10/11 x64
* [Blender 5.2](https://www.blender.org/download/) recommended (Blender 5.1 is slow and some imports fail on it)
* [.NET 10 Desktop Runtime x64](https://dotnet.microsoft.com/en-us/download/dotnet/10.0) (the **Windows Desktop x64** installer)
* [Visual C++ Redistributable x64](https://learn.microsoft.com/en-us/cpp/windows/latest-supported-vc-redist)
* A local Valorant installation

### ValorantPorting (the app)
1. Download `ValorantPorting.exe` from the latest [release](../../releases) and put it in its own folder, somewhere
   programs can write to (not Program Files). Everything else it needs is built in. (The release also lists
   `CUE4Parse-Natives.dll`: that's only for older versions' updaters, you don't need it.)
2. Run `ValorantPorting.exe` and point it to your Valorant folder
   (usually `C:\Riot Games\VALORANT\live\ShooterGame\Content\Paks`). Close Valorant while you use the app.

### Blender add-on
Once: **Help > Install / update the Blender add-on** in the app copies it into Blender 5; then in Blender, Edit >
Preferences > Add-ons, search "Valorant" and tick it. (Or by hand: download `ValorantPortingBlender.zip` from the
release, **don't extract it**, and in Blender use Edit > Preferences > Add-ons > Install from Disk.)

### Updates
The app tells you when a new version is out and updates itself in one click. It also updates the add-on in Blender
by itself: **after an update, close Blender and open it again** (Blender only loads add-ons when it starts). If
Blender is still running an older add-on, the app shows a bar saying so.

`valorant_psk_psa_b5.py` (optional, also in the release) is a standalone importer for .psk/.psa files by hand
(File > Import > Valorant PSA/PSK [Blender 5]). The add-on already contains it.

## Usage
- **Abilities**: pick a model and send it (double-click works too).
- **Agents / Weapon Skins / Gun Buddies**: pick an item (and a chroma), then send it to Blender. Skins with upgrades
  show an "Upgrade level" choice; agents show a "Models" choice.
- **Animations**: select the agent's or gun's armature in Blender, pick an animation and apply it (or double-click).
  Gun animations: `GN_` = 1st person, `GNTP_` = 3rd person. "(full body)" entries apply an upper + lower body pair.
- **Guns in hand**: select the agent (3rd or 1st person) before sending a gun. To detach, delete the
  "Valorant Porting attach" constraint on the gun.
- **Maps**: pick a map and export it. The first export of a map takes a while and a few GB of disk space;
  Blender is busy for 10-30 seconds while it imports.
- **Favorites**: right-click > Add to favorites; use the "Show:" dropdown next to Search.
- **Sounds**: search, click to listen, then Save as .wav or Send to Blender (it goes in the Video Sequencer at the
  current frame). To hear sounds in a render, pick an audio codec in Output Properties > Encoding.

## Building from source
Clone the repository with its submodules:
```
git clone https://github.com/barboncino2901/ValorantPorting --recursive
```
Build the app (needs the [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)):
```
dotnet publish ValorantPorting -c Release --no-self-contained -r win-x64 -f net10.0-windows -o "./Release" -p:PublishSingleFile=true -p:DebugType=None -p:DebugSymbols=false
```
Build `CUE4Parse-Natives.dll` (animation decompression; needs CMake and Visual Studio Build Tools with C++), then copy
it next to `ValorantPorting.exe`:
```
cmake -S CUE4Parse/CUE4Parse-Natives -B natives-build -A x64
cmake --build natives-build --config Release
```
The Blender add-on is the `ValorantPortingBlender` folder; zip the folder itself to install it.

The GitHub Actions workflow ("ValorantPorting Builder", run manually) builds all of this and creates a release. Add a
`## <version>` section to [CHANGELOG.md](CHANGELOG.md) first: it becomes the release text, which the app shows as
"What's new".

## Credits
* Valorant [live] code: [FModel](https://github.com/4sval/FModel) & [MercuryCommons](https://github.com/FortniteCentral/MercuryCommons)
* [CUE4Parse](https://github.com/FabianFG/CUE4Parse) by FabianFG and contributors
* https://github.com/halfuwu
* https://github.com/djhaled
* https://github.com/KaiserM21
* https://github.com/Bmarquez1997
* https://github.com/catxa2018-hub
* PSK/PSA importer based on [blender3d_import_psk_psa](https://github.com/Befzz/blender3d_import_psk_psa)
  by Darknet, flufy3d, camg188 and befzz (GPL 2.0 or later)
* Game data names from [valorant-api.com](https://valorant-api.com); mappings from [uedb.dev](https://uedb.dev)
* Sound conversion by [vgmstream](https://github.com/vgmstream/vgmstream) (ISC license), built into the app

Valorant and all its assets belong to Riot Games. This project isn't affiliated with or endorsed by Riot Games.
