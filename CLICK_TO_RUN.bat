@echo off
cd /d "%~dp0"
where dotnet >nul 2>&1
if errorlevel 1 (
  echo The .NET 9 SDK is required. Please install it or use a school PC with .NET 9.
  pause
  exit /b 1
)
echo Starting MVC activity... Your browser will open when the server is ready.
echo Keep this window open. Press Ctrl+C to stop the website.
set "MVC_OPEN_BROWSER=1"
dotnet run --project "MyMVCMovieApp\MyMVCMovieApp.csproj" --no-launch-profile --urls "http://localhost:5075"
if errorlevel 1 (
  echo The app could not start. Read the error above.
  pause
)
