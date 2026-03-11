@echo off
setlocal

dotnet build src\RoSS\RoSS.csproj -c Debug
if errorlevel 1 exit /b %errorlevel%

src\RoSS\bin\Debug\net10.0\RoSS.exe %*

