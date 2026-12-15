@echo off
setlocal
cd /d "%~dp0"
if not exist "Bubbl.exe" (
  echo Prvni spusteni: sestavuji Bubbl pomoci .NET Framework ve Windows...
  call "%~dp0Sestavit.cmd"
  if errorlevel 1 (
    echo Sestaveni selhalo. Podrobnosti jsou v sestaveni.log. Viz README.txt.
    pause
    exit /b 1
  )
)
start "" "%~dp0Bubbl.exe"
