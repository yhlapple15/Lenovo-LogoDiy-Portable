@echo off
setlocal
cd /d "%~dp0" || exit /b 1
set "FW=%SystemRoot%\Microsoft.NET\Framework\v4.0.30319"
if exist "Portable" goto existing
"%FW%\csc.exe" /nologo /platform:x86 /target:winexe /win32manifest:app.manifest /out:LauncherBuild.exe /lib:"%FW%\WPF" /r:PresentationFramework.dll,PresentationCore.dll,WindowsBase.dll,System.Xaml.dll Launcher.cs || goto failed
"%FW%\csc.exe" /nologo /platform:x86 /out:PrepareBuild.exe /r:System.IO.Compression.dll Prepare.cs || goto failed
".\PrepareBuild.exe" %* || goto failed
goto done
:existing
echo Portable already exists. Use Portable\OpenLogo.exe or extract a fresh copy.
goto done
:failed
echo Preparation failed. See README.md.
if not defined LOGODIY_TEST pause
exit /b 1
:done
if not defined LOGODIY_TEST pause
exit /b 0
