@echo off
setlocal
set "EDITOR=C:\Unity\6000.7.0f1\Editor\Unity.exe"
if not exist "%EDITOR%" (
    echo Unity nao encontrado em "%EDITOR%".
    pause
    exit /b 1
)
if exist "%~dp0Temp\UnityLockfile" (
    echo Feche o editor deste projeto antes de rodar o laboratorio.
    pause
    exit /b 1
)
start "" "%EDITOR%" -projectPath "%~dp0." -executeMethod Urbanworks.Editor.Workspace.PlayRoadExamples -uw-road-examples
