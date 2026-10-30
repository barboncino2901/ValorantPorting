# Changelog

What changed in each version. The app shows the new version's section when an update is available and once after
updating; the release workflow puts the same text on the GitHub release. Add a `## <version>` section before
running the release workflow with that version.

## 1.17.0

**After this update: close Blender and open it again** (the Blender add-on updates itself).

### Flexes
New **Flexes** tab: every flex (Airhorn, Cookie, Fidget Spinner, Snake, Duck...) with its model. Send one while an
agent is selected and it goes in their hand, like a gun. Their animations are in the Animations tab, named "Flex".

### Finishers
New **Finishers** tab: the finishers' own models, by skin line (Prime, Elderflame, Neptune, Protocol 781-A,
Blackthorn, Champions 2026...).
- Each model is placed like in game around where the victim falls (the world origin) and plays its own animation:
  Prime's wolf pounces, Elderflame's dragon head bites, Neptune's chains swing. Press play.
- Glowing see-through models (Prime's wolf, Protocol's red hologram mech) glow like in game instead of looking like glass.
- Pick a chroma's version where a finisher has them.
- Finishers made only of particles (Ruination, Oni, Ion, Sovereign...) aren't listed yet: they come with the effects.
- The victims' animations are in the Animations tab: search the skin line's name.

### Improvements
- Finisher animations kept outside the usual folders are now listed (Radiant Crisis 001, Phaseguard and Magepunk
  victims; Singularity, Ion, CYRAX and Arcane props).
- Flex animations were titled "Knife": now "Flex".

## 1.16.2

**After this update: close Blender and open it again** (the Blender add-on updates itself).

### Fixes
- **Hush's hair** no longer has black, shiny strands sticking through it (a second hairstyle the game keeps invisible).
- **Character select model** imports again for the newer agents (Hush, Veto, Clove, Vyse, Waylay, Tejo and others): the
  collection came in empty.

### Improvements
- **When Valorant's files can't be read** (no agents in the Agents tab, empty exports) the app says why and what to do:
  check the game folder, update Valorant in the Riot Client, or repair Valorant if its last update didn't install
  properly. It also spots missing or empty game files by itself.
- **Blender 5.1**: imports are much slower there and some fail. Blender now says so once and recommends Blender 5.2.

## 1.16.1

**After this update: close Blender and open it again** (the Blender add-on updates itself).

### Improvements
- **Additive animations are marked** in the list (an "Additive" badge). They only add movement on top of another
  animation: apply a normal animation first, then send them with "Add on top". Sending one on its own now asks first,
  and Blender warns when one is put on a model with no animation.
- **After a Valorant update**, if game files can't be read (agents exporting empty), the app checks for new mappings
  right away and uses them without a restart, or tells you they aren't out yet.

## 1.16.0

**After this update: close Blender and open it again** (the Blender add-on updates itself).

### Agent VFX
Ult and ability looks are rebuilt from the game's own shaders and particles. Each one has a slider on the armature
(keyframe it), in 3rd and 1st person.
- **Reyna**: heart, eyes and tattoos glow; ult wisps and eye trail; Dismiss as a see-through ghost.
- **Neon**: suit lights up when sprinting, with glowing footprints left behind and electricity at her feet; ult with
  lightning over her body.
- **Jett**: wind on her arms in her ult; Blade Storm knives with wind and glow.
- **Phoenix**: fire crawling over his body; flames on his arms, chest and legs.
- **KAY/O**: panels and face screen per ability; ult lightning.
- **Omen**: ult cast (turns to shadow and fades), ghost form, shadow smoke.
- **Yoru**: ult as a glitching hologram with his mask; the rift he tears open.
- **Viper**: ult mask; heavy green gas from her hands.
- **Veto**: symbiote form spreading over him.
- **Clove**: ghost form, ult glow, butterflies.
- **Chamber, Waylay, Iso**: tattoos, crystals and outfit glows.

### Improvements
- Glowing parts of every agent's outfit (screens, lights, trims) now actually glow.
- Animations bring their particle effects (e.g. character select intros).
- Sage's orbs are no longer black.
- Agents list is in alphabetical order.
- Large exports no longer lose pieces on the way to Blender.

### Fixes
- Removed a duplicate KAY/O from the agents list.

## 1.15.0

**After this update: close Blender and open it again** (the Blender add-on updates itself).

### New
- **Save what's in Blender as a preset** (Presets tab): click the agent in Blender and save it with every animation
  you applied (mixed, on top, after each other) and the gun or ability in its hands. Sending the preset plays them
  all again in order.
- **Additive animations work**: about 5,000 more animations can be sent (upper body runs and walks, 1st person
  idles, walks and jumps, e.g. Neon's High Gear). With "Add on top" only their movement goes onto the current animation.
- **The spike**: Weapon Skins > Other > Spike, with the defuser. With an agent selected in Blender it goes in their hands;
  its animations (search "spike") unfold it as when planted.
- Knife and spike animations are named as such ("Knife (Arcane): Equip", "Spike: Plant Intro").

### Fixes
- Blend spaces and other entries that can't be exported are no longer in the Animations list.

## 1.14.0

**After this update: close Blender and open it again** (the Blender add-on updates itself).

### New
- **Add on top**: put an animation over the one a model already has; only the bones it moves change. E.g. a face
  animation ("Breach face", "Reyna face") over a body animation.
- **Play after**: chain animations one after another (an ultimate's equip, then its cast). Choose the blend between
  them, or start at Blender's current frame to cut the previous one short (quick follow-up attacks).
- Pick **Replace / Add on top / Play after** above "Apply in Blender" in the Animations tab.

### Fixes
- Face animations show their real expressions (death and hit-react faces looked neutral or weak).
- Some bones could spin between frames (e.g. Breach's ultimate), visible with motion blur or other frame rates.
- When chaining, earlier looping sounds stop where the next animation starts; voice lines play on.

## 1.13.0

### New
- **New look**: a sidebar for all sections and new colours. Weapon Skins has a gun list, so you can pick a gun
  (Vandal, Phantom, ...) and see only its skins.

### Fixes
- Skin and buddy names on the tiles are no longer cut off: they wrap onto two lines.

## 1.12.0

**After this update: close Blender and open it again.** Nothing to install: the sound converter is built into the
app and the Blender add-on updates itself.

### New
- **Sounds tab**: every sound effect and voice line in the game (~21,000), sorted by weapons and skins, kill sounds
  and finishers, agent abilities, voice lines, maps and more. Search in plain words ("vandal reload", "elderflame kill
  5"), listen, **Save as .wav** or **Send to Blender**.
- **Animations bring their sounds**: gun handling, ability equips, casts, attacks and ultimates come with their game
  sounds in Blender's Video Sequencer, at the right moments; loops repeat for the whole animation. Tick **Sound
  effects** and/or **Voice lines** (the agent's line when using an ultimate or ability) in the Animations tab.
- **Abilities in scenes and presets**: add an ability model and its animation to the scene bar and save it as a
  preset; the agent holds it where the game does. Sending an ability with an agent selected in Blender also puts it
  in their hands.
- **Scene bar**: remove a single piece (✕) instead of clearing everything.

### Fixes
- Ability animations now show the right ability and current key (some were named after the wrong ability or an old
  keybind), and their sounds and voice lines match.
- Search: an agent no longer finds another's animations (Astra / Yoru), and Kuronami animations are found.
- Astra's 1st person arms look right again; empty animations that couldn't be exported are hidden; Blender says when
  textures are missing instead of showing them purple without a word.
- A gun skin added to a scene could land in the agent's slot.

To hear sounds in a render: Output Properties > Encoding, pick an audio codec.

## 1.11.0

- **Animation presets**: fill the scene bar (agent, gun skin, animations), click **Save as preset...** and give it
  a name. It's then in the new **Presets** tab: double-click (or **Send to Blender**) brings the whole
  thing in with one click; you can also load it back into the scene bar to change it, rename it or delete it. Search
  works there too, and presets stay after restarts and updates.
- **Rename animations**: right-click an animation > **Rename...** to give it your own name (any language, or a short
  one that's quick to search). The original name and Riot's file name stay underneath, and search finds all of
  them. **Reset name** brings the original back.

## 1.10.1

**After this update: close Blender and open it again.** The app now updates the Blender add-on by itself, and
Blender only loads add-ons when it starts.

### Updates and install
- **The Blender add-on updates itself**: the app carries the add-on and puts it into Blender 5 for you whenever the
  app updates (the old one goes to the Recycle Bin). If Blender is still running an older add-on, a bar in the app
  says so. (An outdated add-on was why some people got errors with scenes, or animations arriving as empty
  collections.)
- **One download**: `CUE4Parse-Natives.dll` is built into the app now; `ValorantPorting.exe` is all you need.
- **First install of the add-on**: Help > Install / update the Blender add-on, then tick it in Blender's add-on list.

### Fixes
- **Animations play at their real speed**, so an agent's animation and the gun's stay in sync. Valorant stores them
  at different frame rates (about 30 fps for 3rd person, 43-50 for 1st person, 60 for guns); before, the gun's
  equip lagged behind by about a second.
- **Maps**: no more white "Albedo" placeholder texture on map surfaces (very visible on Corrode, present on every
  map). Corrode's "overlay" walls now get their grime texture as in game.
- **Agents' eyes** no longer get a white film over them.
- **"Object reference not set to an instance of an object"** when sending things quickly one after another, or
  clicking another item while an export was still running: exports now take turns and remember what you clicked.

### Scenes and gun animations
- Gun animations in a scene always land on the gun, and each step goes to the right model without depending on
  what's selected in Blender.
- Gun animations are labelled **"Gun 1st person"** / **"Gun 3rd person"**.
- If a gun has no 3rd person animation for what you picked, the scene explains it (in game the gun then just
  follows the hands), lists the guns that do have one, and offers to send the scene without it.

## 1.10.0

- **Scenes**: pick an agent, a gun skin and animations with "Add to scene", then "Send scene to Blender" imports the
  agent, puts the gun in their hand and plays the animations on each, all in one go. Works with combined upper +
  lower body animations and with 1st person arms.
- **1st person camera**: when exporting an agent's 1st person arms, tick "Add a 1st person camera" to get a camera
  where the player's eyes are, with Valorant's field of view. It follows the animations.
- **Clearer layout**: the Animations, Abilities and Maps tabs show their controls in the right column, so the lists get
  the full height. In the Animations tab, "Apply in Blender" applies the selected animation; "Use as upper body" /
  "Use as legs" build a mix of two. The log at the bottom is visible again, and tile names no longer get cut off.
- **What's new**: the update banner and the first start after an update now show what changed (this list).
- **Faster**: the Animations tab remembers how it sorted the montages, so it's ready right away after the first start
  (until the game updates). The Abilities tab no longer freezes the window while it loads.
- **Fix**: standard gun animations (equip, reload, ...) now apply to skins whose gun has fewer bones.
- **Fix**: things sent to Blender while it was still busy importing could get lost; now every one is imported, in order.
- **Fix**: models and textures in very deep folders (paths over 260 characters) now load in Blender.

## 1.9.0

- **Abilities tab**: ability models (Skye's dog, Raze's Boom Bot, Chamber's trap, ...) with their in-game names,
  keys and icons. Models made of several parts come in assembled, rigs come with what hangs on them (Jett's Blade
  Storm knives), and models drawn only with effects aren't listed.
- Help > Discord points to the project's Discord server.

## 1.8.0

- **Search** ranks the best matches first and understands "forward", "upper body", gun and agent names, and small typos.
- **Update from the app**: a banner shows when a new version is out; "Update now" installs it and restarts.
- **Animations tab**: "(full body)" entries for upper + lower body pairs, duplicate montages hidden, montages that play
  several animations in a row shown as "(sequence)", and a badge for which model each animation is for.
- **Combine any two animations** (right-click: use as upper body / lower body) and **Repeat** for runs, walks and idles.
