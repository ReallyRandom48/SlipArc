# SLIP ARC

An original single-player anti-gravity racing game for Windows. Fly a suspended craft through elevated ribbons, split viaducts and tunnels. Maintain momentum through a bank with one airbrake, or trade speed for stability with both. Follow the amber PIT + sign on the right before the timing bridge. A separate covered service deck repairs shields and rejoins after the line.

## Music

Open **Soundtrack** to import local MP3, WAV or OGG songs, choose a set and adjust crossfades. Three synthesized tracks play when no music is installed. See [Soundtrack and controls](SOUNDTRACK.md).

## Play now

Extract **Release/SlipArc-Windows-x64.zip** and run **SlipArc.exe**, or run **Release/Windows/SlipArc.exe** directly. Press **Alt+Enter** to toggle fullscreen. Build the distribution with **release.cmd**. See the [release guide](RELEASE.md). The **Build** folder is for development and tests. No external game files are required. Use Windows x64, .NET Framework 4.8 and a desktop OpenGL driver.

Press **Enter three times** to start the default Arcade event. Hold **W** when the countdown ends. Steer with **A/D** and tap **Q/E** to tighten a turn. Release thrust before a sharp corner. Press **Backspace** to recover or **Esc** to pause. For an easier introduction select **Flight lab**. For all environments and layouts, use **Custom race**.

![Slip Arc race](QA/race.png)

[Item and damage preview](QA/impact.png) | [Pit approach](QA/pit.png)

- [Weapon effects and Audacity editing](AUDIO.md)
- [Controls and track guide](CONTROLS.md)
- [Build and test instructions](BUILD.md)
- [Development status](DEVELOPMENT_STATUS.md)
- [Known issues](KNOWN_ISSUES.md)
- [Design notes](REFERENCE.md)

## New circuits

Choose **Custom race** and change **Layout** to try any of the five new courses at all seven venues. Each runs in either direction. Arcade and Custom race support 1 to 30 laps.

| Layout | Driving guide |
| --- | --- |
| 04 Switchback | Set up early for the alternating bends before each long turn. |
| 05 Skybridge | Cross the figure-eight on the upper deck at the timing line and pass underneath halfway around. |
| 06 Caldera | Follow five banked outer turns linked by uphill and downhill bends. |
| 07 Narrows | Brake before each broad loop tightens into the central waist. |
| 08 Highline | Line up for the next bend before cresting the ridge. |

### Long circuits

Layouts 09–11 are available in all seven environments and both directions.

| Layout | Driving guide |
| --- | --- |
| 09 Slipstream | Brake before the opening chicane. Carry speed through the long right turn and unwind the steering on the final sweeping bend. |
| 10 Overpass | Link the opening esses, slow for the hairpin, then take the elevated return straight over the lower deck. |
| 11 Ridgeline | Slow for the first hairpin, climb through the uphill esses and prepare for the long double bend after the downhill section. |

## Modes

| Mode | Rules |
| --- | --- |
| Arcade | Choose 2 to 16 craft, difficulty and 1 to 30 laps. Three venues start open. Qualifying runs unlock the rest. |
| Flight lab | Unlimited practice with live hover height, angular velocity and surface contact. |
| League | Three rounds with increasing AI skill. Overall podiums earn an extra 500 credits and advance the cup rotation. Progress is saved between events. The last three teams require qualifying runs for league entry. |
| Time trial | Three solo laps on a stock craft. Improve your best total to replace the recorded ghost. |
| Zone | Automatic throttle and higher target speed every ten seconds. Survive until energy runs out. |
| Challenge | Select a time, placing, survival, specific team or energy objective in the hangar. |
| Custom race | All tracks, direction, items toggle, grid size, laps and difficulty. |

## Progress

Spend credits in the upgrade bay. Six attributes have five levels per team. Time trial and Zone use stock settings. Records cycle through each combination of venue, layout and direction. Personal best runs are recorded every 50 ms in Time trial.

Windows saves JSON under **%LOCALAPPDATA%\SlipArc**. Unity uses **Application.persistentDataPath**. Profiles use a version field, temporary writes, a backup and validation on load. The two builds have separate save directories. Exiting a race discards the current lap.

## Project

The Unity 6 source includes an editor generator and a runtime that applies forces to Rigidbody components. The included executable is a separate C# Windows build with an OpenGL renderer and a standalone vehicle integrator. Both use the same circuit, vehicle settings, racing, item, UI, AI, audio synthesis and progression code. Handling and performance may differ between the builds.

All circuit, ship and effect geometry is generated from code. The electronic score is synthesized while playing. The Windows build uses system fonts and optional system speech. No proprietary reference assets, commercial recordings, Unity binaries or third-party game files are bundled.
