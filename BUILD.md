# Build and verification

For distribution run **release.cmd** and use **Release/Windows**. See [release checks](RELEASE.md).

## Windows development player

On Windows x64 install the Visual Studio C# build tools, .NET Framework 4.8 and desktop OpenGL drivers. The script uses Roslyn from Visual Studio Build Tools and the desktop framework assemblies. No NuGet download or Unity installation is required for this target.

From the project folder run the following in Command Prompt.

```bat
build.cmd
test.cmd
Build\SlipArc.exe
```

The build copies any missing WAVs from Assets/StreamingAssets/Weapons to Build/Weapons. Keep this directory beside the executable for sound editing. See AUDIO.md for the Audacity workflow.

The test process returns zero on success. It writes checks.txt, preview.png, course.png, race.png, impact.png and pit.png next to the executable. Run in a writable folder on a desktop session. It uses a temporary profile, a muted audio probe, and a hidden OpenGL window. It does not touch an existing player profile. A missing audio endpoint is logged separately. The measured render loop excludes window presentation pacing, input, audio playback and scene setup.

## Unity 6 LTS

1. Install a Unity 6000.0 LTS editor with Windows Build Support. The project version file targets 6000.0.40f1. A later 6000.0 patch can upgrade the project. Open the folder containing Assets, Packages and ProjectSettings from Unity Hub.
2. Allow package resolution and shader import. Packages include URP 17, the Input System and Unity UI with TextMeshPro. If prompted to switch input backends, enable the new Input System and restart the editor.
3. The first clean interactive import schedules automatic generation. If Bootstrap is absent or the editor is waiting on a package, run **Tools > AG Racing > Generate Complete Game** after import. If TMP prompts for essential resources, import them. The generator creates its own scenes and overwrites generated scenes, meshes and prefabs on regeneration. Save authored scenes under other names.
4. Open **Assets/Scenes/PhysicsTest.unity** to try one craft. The editor check **Tools > AG Racing > Verify Suspension** runs a flat-floor simulation in Edit Mode. Save any scene work first. The check opens a temporary scene, steps physics manually, logs its result and restores the previous saved scene.
5. Open **Bootstrap** and enter Play mode for the full flow. **Tools > AG Racing > Build Windows** generates assets and builds the x64 player in Build/Unity. Keep its data directory next to the executable.

Batch entry points from the project root in Command Prompt, with UNITY set to an absolute editor executable path.

```bat
"%UNITY%" -batchmode -quit -projectPath "%CD%" -executeMethod Slip.Editor.Generate.All -logFile generate.log
"%UNITY%" -batchmode -quit -projectPath "%CD%" -executeMethod Slip.Editor.Verify.Suspension -logFile suspension.log
"%UNITY%" -batchmode -quit -projectPath "%CD%" -executeMethod Slip.Editor.Generate.Windows -logFile unity-build.log
```

## Editing content

- Assets/Scripts/Core/Game.cs coordinates the user flow and fixed-step simulation. Windows/Player.cs and Assets/Scripts/Core/SlipRuntime.cs are the two host adapters.
- The generated Series asset links team profiles, procedural prefabs, tracks, items, material, audio output and race defaults. Tune suspension in the Team assets. Runtime settings are copied for each pilot.
- The generated Circuit assets store closed spline nodes. Width is a half-width in metres. Node Y is elevation. Bank is in degrees. Surface 1 adds a covered section. Use **Regenerate Selected Circuit** to reset the selected asset to its procedural layout. Runtime mesh construction reads the nodes directly.
- Layer 8 is the road, 9 is the wall and 10 is the vehicle. Suspension rays only sample the road. Preserve their collision matrix when changing project settings.
- The shared model uses metres, seconds and a 100 Hz physics step. World axes are X right, Y up and Z forward. The standalone adapter resolves four road probes analytically. Unity applies lift independently at four points on the body.
- Save and ghost JSON are local. No network service or account is needed to play the Windows build.



## External music

build.cmd seeds the catalog and two readmes under Build/StreamingAssets/Music on first build. Existing files are preserved. The release script embeds a separate blank catalog and excludes personal audio. Keep personal recordings out of Unity StreamingAssets when distributing a build. See [music setup](SOUNDTRACK.md).
