# SLIP ARC

An original single-player anti-gravity racing game for Windows. Fly a suspended craft through elevated ribbons, split viaducts and tunnels. Maintain momentum through a bank with one airbrake, or trade speed for stability with both. Follow the amber PIT + sign on the right before the timing bridge. A separate covered service deck repairs shields and rejoins after the line.

## Music

Open **Soundtrack** to import local MP3, WAV or OGG songs, choose a set and adjust crossfades. Three synthesized tracks play when no music is installed. See [Soundtrack and controls](SOUNDTRACK.md).

## Play now

Extract the Windows archive and run **SlipArc.exe**. In the source tree the executable is under **Build** after running **build.cmd**. No external game files are required. Use Windows x64, .NET Framework 4.8 and a desktop OpenGL driver.

Press **Enter three times** to start the default Arcade event. Hold **W** when the countdown ends. Steer with **A/D** and tap **Q/E** to tighten a turn. Release thrust before a sharp corner. Press **Backspace** to recover or **Esc** to pause. For an easier introduction select **Flight lab**. For all environments and layouts, use **Custom race**.

![Slip Arc race](QA/race.png)

[Item and damage preview](QA/impact.png) | [Pit approach](QA/pit.png)

- [Weapon effects and Audacity editing](AUDIO.md)
- [Controls and track guide](CONTROLS.md)
- [Build and test instructions](BUILD.md)
- [Development status](DEVELOPMENT_STATUS.md)
- [Known issues](KNOWN_ISSUES.md)
- [Research and scope](REFERENCE.md)

## Modes

| Mode | Rules |
| --- | --- |
| Arcade | Choose 2 to 16 craft, difficulty and 1 to 9 laps. Three venues start open. Qualifying runs unlock the rest. |
| Flight lab | Unlimited practice with live hover height, angular velocity and surface contact. |
| League | Three rounds with increasing AI skill. Overall podiums earn an extra 500 credits and advance the cup rotation. Progress is saved between events. The last three teams require qualifying runs for league entry. |
| Time trial | Three solo laps on a stock craft. Improve your best total to replace the recorded ghost. |
| Zone | Automatic throttle and higher target speed every ten seconds. Survive until energy runs out. |
| Challenge | Select a time, placing, survival, specific team or energy objective in the hangar. |
| Custom race | All tracks, direction, class, items toggle, grid size, laps and difficulty. |

## Progress

Spend credits in the upgrade bay. Six attributes have five levels per team. Time trial and Zone use stock settings. Records cycle through each combination of venue, layout and direction. Personal best runs are recorded every 50 ms in Time trial.

Windows saves JSON under **%LOCALAPPDATA%\SlipArc**. Unity uses **Application.persistentDataPath**. Profiles use a version field, temporary writes, a backup and validation on load. The two builds have separate save directories. Exiting a race discards the current lap.

## Project

The Unity 6 source includes an editor generator and a runtime that applies forces to Rigidbody components. The included executable is a separate C# Windows build with an OpenGL renderer and a standalone vehicle integrator. Both use the same circuit, vehicle settings, racing, item, UI, AI, audio synthesis and progression code. Handling and performance may differ between the builds.

All circuit, ship and effect geometry is generated from code. The electronic score is synthesized while playing. The Windows build uses system fonts and optional system speech. No proprietary reference assets, commercial recordings, Unity binaries or third-party game files are bundled.
