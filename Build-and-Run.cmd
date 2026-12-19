@echo off
setlocal
cd /d "%~dp0"
set "CSC=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%SystemRoot%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist "%CSC%" (
    echo The Windows .NET Framework 4.x compiler was not found.
    echo Enable or install .NET Framework 4.8 and try again.
    pause
    exit /b 1
)
"%CSC%" /nologo /target:winexe /platform:anycpu /optimize+ /reference:System.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /out:X2M.exe X2M.cs
if errorlevel 1 (
    echo Build failed.
    pause
    exit /b 1
)
start "" "%~dp0X2M.exe" %*
