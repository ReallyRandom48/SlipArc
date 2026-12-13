# Slip Arc | development handoff

## Soundtrack update

The shared C# mixer streams local music and a procedural fallback through the Windows player and Unity SoundBus. The external manifest contains 20 metadata entries. See SOUNDTRACK.md for import, playback, codec requirements and saves.

Windows tests cover filename matching, copy safety, generated WAV/OGG fixtures, a local MP3 fixture when present, rotation, preferences, menu input, mode continuity, mute, measured crossfade samples and corrupt files. QA/music.png shows the empty-install menu. The Unity runtime reference compile is partial. Unity Editor, Unity audio playback and manual listening checks remain unverified.

## Current deliverables

The Windows C# player builds and runs using .NET Framework and OpenGL. The Unity 6 project is source plus an editor generator. These are distinct validation targets. No Unity executable is represented as tested.

| Gate | Implemented | Evidence and remaining work |
| --- | --- | --- |
| 1 | Four hover probes, lift and damping, response curves, grip, yaw, pitch, bank, airbrakes, collision, recovery, two cameras | Standalone hover, launch, braking, directional response, landing and recovery checks. Run the Unity suspension check next. |
| 2 | Arc-length resampling, generated ribbon and walls, split section, twelve ordered gates, timed laps, surge strips | Reverse, skip and lap checks. Scripted discrete keyboard lap completed without driver AI. |
| 3 | 2 to 16 pilots, adaptive racing line, pass offsets, difficulty, local recovery, finish ranking | AI circuit and 16-craft three-lap simulation. Ties resolve by grid ID. |
| 4 | Pooled item effects, ten inventory types, shield, damage, elimination, repair lane | Automated collection, impact, defence, expiry and repair checks. |
| 5 | Main, hangar, route preview, HUD, results, pause, records, garage and settings | Key and virtual gamepad paths, countdown pause and restart exercised. See captured screens. |
| 6 | Eight team profiles, seven environments, three layouts in both directions, procedural ships and landmarks | Solo AI completed 42 route variants using the standalone model. Sampled scenery clearance only. |
| 7 | Arcade, League, Time trial, Zone, Challenges, Custom and Flight lab. Credits, upgrades, records, unlocks and JSON backups | Three-round season, survival objective, replay sampling, playback, profile recovery and purchases checked. |
| 8 | Procedural score, effects, HUD, Windows player and Unity rendering adapters | Windows OpenGL smoke and muted audio probe. Unity build, live profiling and presentation polish pending. |

## Speed and pit update

Revised base thrust, speed, steering, chase height and field of view. The shared HUD adds ten item glyphs, hit feedback and a low-energy smoke effect. The right-hand pit fork uses separate road and wall geometry with a common timing station. Standalone checks cover entry, restoration, lap credit and rejoining on all 42 variants. QA/impact.png shows a scripted hit and QA/pit.png shows the approach. Recheck the new collision mesh and fast corner balance in Unity. Existing Unity team assets preserve inspector overrides, so apply the revised team defaults from Teams.cs when upgrading a generated project.

## Resume here

1. Follow BUILD.md to generate and verify the Unity assets. Address any console errors before additional features. The project was authored without an installed Unity editor.
2. Test PhysicsTest with a physical controller, compare equilibrium at 1.45 metres, brake yaw direction, landing and bank transitions. Validate the airborne branch and divider against the generated MeshColliders.
3. Run a visible 16-pilot race in both builds. Record CPU, GPU, physics, UI allocation and frame-time percentiles. Profile before tuning mesh batching, LOD, UI pooling and AI updates.
4. Balance three classes and all teams against human lap recordings. Check scoring, unlock pace and every cockpit view. Expand alternate routes, specialised effects, accessibility and audio after the stability pass.

## Verification boundary

The project includes a rerunnable Windows test harness under Checks. The exact run output is in QA/Windows-checks.txt. Unity runtime code was partially type-checked against locally available Unity 6 runtime assemblies with C# 9. The editor, URP and Input System assemblies were unavailable and are excluded from that partial check. The Unity editor test lives under Assets/Tests/Editor. No external binary references are shipped. See KNOWN_ISSUES.md for limitations.


## Cannon update

The former Scatter pickup now holds 30 rounds. The top-centre display shows the remaining shots. Windows tests cover pickup, single shots, release, sustained fire, depletion and the HUD counter.

## Missile update

Missile replaces Seeker in the same inventory slot. Shared targeting state drives the HUD, lock tone and launch. See QA/missile.png. Unity play testing remains pending.

## Audio update

Ten editable WAVs, overlapping playback, quieter opponent cues, a weapon sound browser and explicit pickup names. Audacity 4.0.2 was located. Automated checks exercise the WAV parser, game activation routing, preview, replacement, failure recovery and editor launch configuration. Verify an interactive Audacity export on the desktop and repeat playback in Unity.
