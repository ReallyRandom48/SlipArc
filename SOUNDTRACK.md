# Soundtrack

Open **Soundtrack** from the main menu. **All** plays your enabled local songs first. With no usable imports it plays Glass Horizon, Switchyard and Last Transit, three original synthesized Slip Arc tracks. Choose **Slip Arc** to hear them at any time. A deliberately empty selection stays silent.

![Soundtrack menu](QA/music.png)

## Add local music

Use **Import audio files** in the standalone Windows player. Select one or more MP3, WAV or OGG files. It copies files into the game directory, leaves the source files alone and skips existing filenames. Extract the game to a writable location first.

The importer compares filenames with the supplied 20-entry catalog, ignoring case and punctuation. Use a track number alone, a title, or artist and title with optional remix. For example, **01.mp3**, **Neuro.wav** and **BT - Smartbomb (Plump DJs Remix).ogg** match entries 1, 2 and 4. Matching uses filenames, so check the version of a song yourself. Select **Custom** before importing to bypass matching.

You can also add files by hand. The Windows player reads **StreamingAssets/Music** beside SlipArc.exe. The Unity player reads **StreamingAssets/Music** inside the player data directory. Use **Open music folder** in Unity. Rescan after changing files.

- **Original/** holds files matching soundtrack.json. An unmatched name or extra copy appears as a custom entry.
- **Custom/** accepts any supported filename. Use **Artist - Title** for the display credits. A subfolder such as **Custom/Night Drive/** creates another selectable set.
- **soundtrack.json** holds metadata only. Keep stable numeric IDs when editing it. Missing entries stay visible and are skipped. If a file shows ERROR, replace it and rescan.

Only use music you have permission to use. No original commercial recordings are supplied. Keep personal files outside the Unity source tree for release builds because Unity copies StreamingAssets to the output.

## Controls

Move up or down through the controls and then the song list. Up from the first control wraps to the last track. Use left or right to change the set, order, crossfade (0–10 seconds) or independent music volume. Press Enter or gamepad A to play a song, enabling it if needed. Space or gamepad X toggles the selected track. Esc or gamepad B returns. **Page Up / Page Down** skip backward or forward even during races.

Shuffle creates a random rotation that can be traversed in both directions. Selecting a different set or changing the enabled tracks rebuilds the rotation. Long crossfades shorten for brief clips. The player keeps its stream across menus, races and pause. Artist and title appear for five seconds when playback starts.

The Windows player stores set, order, fade and disabled entries in **%LOCALAPPDATA%/SlipArc/music.json**. Volume uses the existing profile. Unity uses its persistent data directory. Renaming a custom file changes its preference key.

## Audio support

The Windows player uses Media Foundation for MP3 and WAV. For OGG Vorbis it can use the local Audacity 4 installation's [libsndfile](https://libsndfile.github.io/libsndfile/api.html) and otherwise tries the installed Windows decoder. No codec DLL is bundled. On systems without a compatible decoder, export to PCM WAV in Audacity. The player reads mono or the first stereo pair at 8–192 kHz.
