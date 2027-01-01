@echo off
cd /d "%~dp0AmalMahboubi_MVC"
echo SmartStock : https://localhost:7086 (certificat de developpement requis)
echo ou http://localhost:5107
dotnet run --launch-profile https
pause
