# Known issues and limits

- No Unity editor was available during development. Unity import, package resolution, editor commands, shader rendering, actual Rigidbody behaviour, Input System hardware, Mixer creation, scene transitions and a Unity standalone build remain unverified. Generated Unity scenes and prefab assets are created on local first import. They are not pre-baked into the archive.
- The Windows executable uses its own physics integrator and legacy desktop OpenGL. Feedback from a human pilot is still needed for steering balance, difficulty, camera comfort and real controller calibration. Hardware frame pacing and sustained 60 FPS have not been demonstrated. The hidden loop is a throughput check.
- Windows audio synthesis and silent buffer submission were exercised. No listening test was performed. The Audacity executable path and launch arguments were checked. Interactive editing and export inside Audacity were not exercised. Speech depends on an available Windows system voice. Unity uses tonal signals. Its master mixer creation uses an editor-only reflection hook and falls back to direct audio output if unavailable. Opponent and item panning are approximate stereo cues.
- The shared road uses continuous splines. Alternate lines are paired lanes around a common divider, jumps come from launch strips, and damage zones are static. No route graph, deformable scenery or extensive off-track driving is included.
- Some items share the same track-distance simulation, and team specials vary burst count, strength, colour and guidance. Physics and racing priorities are tuned for a playable first version. Nearby opponents can overlap briefly, scenery may clip in some viewpoints, and stationary track recovery may be abrupt.
- Results freeze at the player's finish or elimination. Rivals still racing are ordered by validated progress and show distance instead of speculative times. Team unlocks apply to League and venue unlocks to Arcade. Tracks are accessible immediately in Custom race.
- Ghost samples store position and orientation at 20 Hz for up to 30 minutes. There is one best ghost per trial configuration. No multiplayer, mid-race save or cross-host save migration.
- Visuals use flat-coloured procedural meshes and system typography. Detailed physical reflections, motion blur, automatic mesh LOD, extensive particle work, bespoke typography and cinematic presentation are unfinished. Detail changes apply on the next circuit generation.
- The Windows HUD uses a 16:9 layout and stretches on other aspect ratios. The Unity UI has not been checked on ultrawide or high-DPI displays. Menus support keyboard and gamepad, not pointer navigation.


## Local audio

OGG Vorbis requires a compatible Audacity installation or Windows decoder. Filename matching cannot verify the recording or remix. Unity playback has not been tested in the Editor.
