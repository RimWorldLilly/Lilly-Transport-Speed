@echo off
setlocal
cd /d "%~dp0"

where dotnet >nul 2>&1
if errorlevel 1 (
    echo ERROR: .NET SDK 10 or newer is required to build this mod.
    set "BUILD_EXIT_CODE=1"
    goto :finish
)

dotnet --list-sdks | findstr /R "^10\." >nul
if not errorlevel 1 goto :sdk_ok
dotnet --list-sdks | findstr /R "^11\." >nul
if not errorlevel 1 goto :sdk_ok
dotnet --list-sdks | findstr /R "^12\." >nul
if errorlevel 1 (
    echo ERROR: .NET SDK 10 or newer was not found.
    set "BUILD_EXIT_CODE=1"
    goto :finish
)

:sdk_ok

rem Build paths are anchored to this script's folder, not the caller's current directory.
rem Normalize them to absolute paths before passing them to MSBuild. HintPath is evaluated
rem relative to Source\Mod.csproj, so passing "..\\.." directly would point to Mods\.
set "GAME_ROOT=%~dp0..\.."
for %%I in ("%GAME_ROOT%") do set "GAME_ROOT=%%~fI"

set "HARMONY_PATH=%GAME_ROOT%\..\..\workshop\content\294100\2009463077\1.7\Assemblies\0Harmony.dll"
for %%I in ("%HARMONY_PATH%") do set "HARMONY_PATH=%%~fI"

echo RimWorld root: "%GAME_ROOT%"
echo Harmony DLL:   "%HARMONY_PATH%"

if not exist "%GAME_ROOT%\Assembly-CSharp.dll" (
    echo ERROR: Could not find "%GAME_ROOT%\Assembly-CSharp.dll".
    echo Expected Assembly-CSharp.dll in the RimWorld game root.
    set "BUILD_EXIT_CODE=1"
    goto :finish
)

if not exist "%GAME_ROOT%\UnityStubs.dll" (
    echo ERROR: Could not find "%GAME_ROOT%\UnityStubs.dll".
    echo Check the UnityStubs.dll location required by RimWorldModBase.
    set "BUILD_EXIT_CODE=1"
    goto :finish
)

if not exist "%HARMONY_PATH%" (
    echo ERROR: Could not find "%HARMONY_PATH%".
    echo Check the Harmony 3.0 Workshop installation.
    set "BUILD_EXIT_CODE=1"
    goto :finish
)

dotnet build "Source\Mod.csproj" --configuration Release --nologo /p:GameRoot="%GAME_ROOT%" /p:HarmonyPath="%HARMONY_PATH%"
set "BUILD_EXIT_CODE=%ERRORLEVEL%"

if "%BUILD_EXIT_CODE%"=="0" (
    echo.
    echo Build succeeded: "Assemblies\Lilly.TransportSpeed.dll"
)

:finish
if exist "Source\bin" rmdir /s /q "Source\bin"
if exist "Source\obj" rmdir /s /q "Source\obj"
if not "%BUILD_EXIT_CODE%"=="0" echo Build failed with exit code %BUILD_EXIT_CODE%.
exit /b %BUILD_EXIT_CODE%
