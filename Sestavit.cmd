@echo off
setlocal
cd /d "%~dp0"
set "FX=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319"
if not exist "%FX%\csc.exe" set "FX=%WINDIR%\Microsoft.NET\Framework\v4.0.30319"
if not exist "%FX%\csc.exe" (
  echo .NET Framework C# compiler not found. > sestaveni.log
  type sestaveni.log
  exit /b 1
)
set "WPF=%FX%\WPF"
if not exist "%WPF%\PresentationFramework.dll" set "WPF=%FX%"
set "WB=%WPF%\WindowsBase.dll"
if not exist "%WB%" set "WB=%FX%\WindowsBase.dll"
"%FX%\csc.exe" /nologo /target:winexe /platform:anycpu /optimize+ /codepage:65001 /out:Bubbl.new.exe /win32icon:Bubbl.ico /resource:Theme.xaml,Bubbl.Theme.xaml /resource:lang\cs.json,Bubbl.lang.cs.json /resource:lang\en.json,Bubbl.lang.en.json /r:"%FX%\System.dll" /r:"%FX%\System.Core.dll" /r:"%FX%\System.Xaml.dll" /r:"%FX%\System.Windows.Forms.dll" /r:"%FX%\System.Drawing.dll" /r:"%FX%\System.Web.Extensions.dll" /r:"%WB%" /r:"%WPF%\PresentationCore.dll" /r:"%WPF%\PresentationFramework.dll" Bubbl.cs Localization.cs > sestaveni.log 2>&1
if errorlevel 1 (
  type sestaveni.log
  if exist Bubbl.new.exe del Bubbl.new.exe
  exit /b 1
)
move /y Bubbl.new.exe Bubbl.exe >nul
if errorlevel 1 exit /b 1
echo Bubbl.exe created.
exit /b 0
