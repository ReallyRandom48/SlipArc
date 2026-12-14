# Windows release candidate

Run **release.cmd** on a Windows x64 desktop with the build tools listed in BUILD.md. The script runs the development suite, builds a separate x64 player without checks or export tools, verifies the embedded sounds and rendering, and checks the ZIP against the build. It stops if extra files appear in the output folder. Packaging/New-Icon.ps1 regenerates the checked-in application icon.

## Distribution

Use **Release/Windows** as the installation root and **SlipArc.exe** as the Windows launch executable. No launch arguments are required. The standalone ZIP and SHA-256 checksum are one directory above the installation root. Keep Build, DevArtifacts, QA and the source tree out of the upload.

The shipping executable seeds editable audio under %LOCALAPPDATA%\SlipArc on first launch. Existing profiles and controls use the same location as the development build. Previously imported development music and edited development WAVs stay in Build. The shipping version uses the ten files under Assets/StreamingAssets/Weapons and a blank music catalog.

## Before publication

- Test the extracted ZIP under a fresh standard Windows account, including a read-only install folder, audio playback, controller navigation, pause, Alt+Enter, progress restoration and exit.
- Confirm the .NET Framework 4.8 prerequisite and desktop OpenGL support on the target machines. Verify controller mappings and frame pacing on real hardware.
- Set the final version in Windows/ReleaseFiles.cs. If signing the executable, sign before archiving and regenerate the checksum.
- Configure the actual app and depot in the publishing account. Test a private installation, updates, offline launch, overlay interaction and uninstall before publishing.
- The current build is offline and single-player. Steam-specific achievements, cloud sync and SDK integration are not included. Keep local music, edited audio and logs out of any future cloud configuration.
