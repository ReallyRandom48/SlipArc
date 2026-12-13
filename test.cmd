@echo off
cd /d "%~dp0"
if not exist Build\SlipArc.exe exit /b 2
start "" /wait "Build\SlipArc.exe" --test
set "result=%ERRORLEVEL%"
if exist Build\checks.txt type Build\checks.txt
exit /b %result%
