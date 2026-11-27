@echo off
cd /d "%~dp0"
dotnet run --project "src\SpeechApp\SpeechApp.csproj"
if errorlevel 1 pause
