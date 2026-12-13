@echo off
cd /d "%~dp0"
if not exist Build mkdir Build
set "CSC=%ProgramFiles(x86)%\Microsoft Visual Studio\18\BuildTools\MSBuild\Current\Bin\Roslyn\csc.exe"
if not exist "%CSC%" for /f "delims=" %%i in ('where /r "%ProgramFiles%\Microsoft Visual Studio" csc.exe 2^>nul ^| findstr /i Roslyn') do set "CSC=%%i"
"%CSC%" /nologo /langversion:9 /optimize+ /target:winexe /out:Build\SlipArc.exe /r:"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\WPF\System.Speech.dll" /r:System.Numerics.dll /r:System.Numerics.Vectors.dll /r:System.Runtime.Serialization.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll /recurse:Assets\Scripts\*.cs Windows\*.cs Checks\*.cs
if errorlevel 1 exit /b 1
if not exist Build\Weapons mkdir Build\Weapons
for %%f in (Assets\StreamingAssets\Weapons\*.wav) do if not exist "Build\Weapons\%%~nxf" copy /Y "%%f" "Build\Weapons\%%~nxf" >nul
set "M=StreamingAssets\Music"
for %%d in (Original Custom) do (
    if not exist "Build\%M%\%%d" mkdir "Build\%M%\%%d"
    if not exist "Build\%M%\%%d\README.txt" copy "Assets\%M%\%%d\README.txt" "Build\%M%\%%d\" >nul
)
if not exist "Build\%M%\soundtrack.json" copy "Assets\%M%\soundtrack.json" "Build\%M%\" >nul
exit /b 0
