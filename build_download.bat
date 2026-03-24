@echo off
setlocal

REM Crea la cartella publish e lo zip di download dell'app MAG
if not exist dist mkdir dist

echo [1/3] Build e publish...
dotnet publish MAG.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o dist\MAG
if errorlevel 1 (
  echo Errore durante dotnet publish.
  exit /b 1
)

echo [2/3] Creazione zip di download...
powershell -NoProfile -ExecutionPolicy Bypass -Command "Compress-Archive -Path 'dist\\MAG\\*' -DestinationPath 'dist\\MAG-download.zip' -Force"
if errorlevel 1 (
  echo Errore durante la creazione dello zip.
  exit /b 1
)

echo [3/3] Creazione installer (se Inno Setup e' installato)...
set ISCC_EXE=%ProgramFiles(x86)%\Inno Setup 6\ISCC.exe
if exist "%ISCC_EXE%" (
  "%ISCC_EXE%" installer\MAG.iss
  if errorlevel 1 (
    echo Errore durante la creazione dell'installer Inno Setup.
    exit /b 1
  )
) else (
  echo ISCC.exe non trovato. Installa Inno Setup 6 per generare MAG-Installer.exe
)

echo Completato: dist\MAG-download.zip
if exist dist\MAG-Installer.exe echo Completato: dist\MAG-Installer.exe
endlocal
