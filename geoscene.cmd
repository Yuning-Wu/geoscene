@echo off
setlocal
cd /d "%~dp0"
set "GEO_DATA=D:\data\geoscene"
set "GEO_UNITY=D:\software\unity\6000.7.1f1\Editor\Unity.exe"
set "GEOSCENE_BLENDER=D:\software\creative\blender\5.3.1\blender.exe"
set "GEO_QGIS=D:\software\devtool\gis\qgis\4.4.1"
set "GEO_SDK=%GEO_DATA%\packages\plateau-4.3.0-unity67\package.json"
set "UPM_CACHE_ROOT=%GEO_DATA%\cache\upm"
set "UV_CACHE_DIR=%GEO_DATA%\cache\uv"
set "TEMP=%GEO_DATA%\cache\tmp"
set "TMP=%TEMP%"
set "UV_PYTHON_INSTALL_DIR=D:\software\devtool\runtime\python"
set "PATH=%CD%\.venv\Scripts;D:\software\devtool\engine\unity\cli;%PATH%"
if not exist "%TEMP%" mkdir "%TEMP%"
if not exist "%UPM_CACHE_ROOT%" mkdir "%UPM_CACHE_ROOT%"
if /i "%~1"=="game" goto game
if /i "%~1"=="license" goto license
if /i "%~1"=="hub" goto hub
if /i "%~1"=="check" goto check
if /i "%~1"=="unity" goto unity
if /i "%~1"=="qgis" goto qgis
if /i "%~1"=="blender" goto blender
if /i "%~1"=="shell" goto shell
echo.
echo  geoscene  ^|  %CD%
echo  1  Unity + PLATEAU
echo  2  Blender
echo  3  QGIS
echo  4  Python / PowerShell
echo  5  Data folder
echo  6  Check installation
echo  7  Unity Hub - sign in / manage licenses
echo  8  Unity license check
echo  9  Shinjuku West
echo  0  Exit
choice /c 1234567890 /n /m "  Select: "
if errorlevel 10 exit /b
if errorlevel 9 goto game
if errorlevel 8 goto license
if errorlevel 7 goto hub
if errorlevel 6 goto check
if errorlevel 5 goto data
if errorlevel 4 goto shell
if errorlevel 3 goto qgis
if errorlevel 2 goto blender
if errorlevel 1 goto unity
exit /b
:hub
start "" explorer.exe "shell:AppsFolder\UnityTechnologies.UnityHub_2vrhnee42bhxm!UnityHub"
exit /b
:license
call :lictest
if errorlevel 1 (
    echo No active license detected. Sign in via Unity Hub - option 7.
    if "%~1"=="" pause
    exit /b 1
)
echo Active Unity license detected.
if "%~1"=="" pause
exit /b 0
:lictest
"D:\software\devtool\engine\unity\cli\unity.exe" --non-interactive --json license status >nul 2>&1
exit /b %errorlevel%
:unity
if not exist "%GEO_UNITY%" goto missing
if not exist "%GEO_SDK%" goto missing
if not exist "unity\Packages\manifest.json" goto missing
call :lictest
if errorlevel 1 goto hub
start "" "%GEO_UNITY%" -projectPath "%CD%\unity"
exit /b
:blender
start "" "%GEOSCENE_BLENDER%"
exit /b
:qgis
start "" "%GEO_QGIS%\bin\qgis-bin.exe"
exit /b
:shell
pwsh.exe -NoLogo -NoProfile
exit /b
:data
start "" explorer.exe "%GEO_DATA%"
exit /b
:check
for %%F in ("%GEO_UNITY%" "%GEO_SDK%" "%GEOSCENE_BLENDER%" "%GEO_QGIS%\bin\qgis-bin.exe" ".venv\Scripts\python.exe" "unity\Packages\manifest.json") do (
    if not exist "%%~F" (
        echo Missing: %%~F
        goto missing
    )
)
uv pip check || goto missing
".venv\Scripts\python.exe" tools\check.py || goto missing
echo Project files and GIS-Blender pipeline OK. Use option 8 to check the license.
if "%~1"=="" pause
exit /b 0
:missing
echo Check readme.md for paths and setup.
if "%~1"=="" pause
exit /b 1

:game
if not exist "%GEO_DATA%\exports\shinjuku-west\shinjuku-west.exe" goto missing
start "" /D "%GEO_DATA%\exports\shinjuku-west" "%GEO_DATA%\exports\shinjuku-west\shinjuku-west.exe" -silent -noaudio -force-d3d11 -screen-fullscreen 0
exit /b