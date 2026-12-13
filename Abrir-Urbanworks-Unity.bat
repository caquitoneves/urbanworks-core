@echo off
setlocal
set "ROOT=C:\Unity\6000.7.0f1\Editor"
if not exist "%ROOT%\Unity.exe" goto missing
if not exist "%ROOT%\Data\Resources\PackageManager\Server\UnityPackageManager.exe" goto missing
start "" "%ROOT%\Unity.exe" -projectPath "%~dp0."
exit /b
:missing
echo Confira o Editor e o Package Manager em "%ROOT%" ou abra a pasta pelo Unity Hub.
pause
exit /b 1
