@echo off
setlocal
cd /d "%~dp0"
dotnet build "src\SpeechApp\SpeechApp.csproj" --nologo -v quiet
if errorlevel 1 (
    pause
    exit /b 1
)
start "" "%~dp0src\SpeechApp\bin\Debug\net10.0-windows\SpeechApp.exe"
exit /b 0
