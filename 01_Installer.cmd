@echo off
setlocal
cd /d "%~dp0AmalMahboubi_MVC"
echo.
echo SmartStock - installation locale (.NET 10 et SQL Server LocalDB)
echo Fermez l'application avant de continuer. Conservez une sauvegarde de votre base.
echo.
choice /c ON /n /m "Continuer l'installation ? (O/N) "
if errorlevel 2 exit /b 0

dotnet --version
if errorlevel 1 goto :error

dotnet restore
if errorlevel 1 goto :error

dotnet tool restore
if errorlevel 1 goto :error

dotnet build --no-restore
if errorlevel 1 goto :error

if not exist "Migrations\*_AddIdentity.cs" (
    echo Creation de la migration Identity...
    dotnet ef migrations add AddIdentity --context ApplicationDbContext
    if errorlevel 1 goto :error
)

rem Refuser une migration Identity contenant une operation destructive dans Up().
powershell -NoProfile -Command "$f = Get-ChildItem 'Migrations\*_AddIdentity.cs' | Select-Object -First 1; if (-not $f) { exit 1 }; $s = Get-Content $f.FullName -Raw; $up = ($s -split 'protected override void Down',2)[0]; if ($up -match 'migrationBuilder\.(Drop|Alter|Rename|DeleteData|Sql)') { Write-Error 'Migration inattendue : verifier Up() avant de continuer.'; exit 1 }; exit 0"
if errorlevel 1 goto :error

echo Application des migrations...
dotnet ef database update --context ApplicationDbContext
if errorlevel 1 goto :error

echo Configuration du premier administrateur...
dotnet run --no-launch-profile -- --create-admin
if errorlevel 1 goto :error

echo.
echo Installation terminee. Lancez 02_Lancer.cmd.
pause
exit /b 0

:error
echo.
echo Installation interrompue. Copiez le message d'erreur pour diagnostic.
pause
exit /b 1
