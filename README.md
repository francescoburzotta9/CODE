# MAG - App Windows installabile

Questa repository contiene una base di app Windows Forms chiamata **MAG**, pensata per essere installabile su Windows con setup `.exe`.

## Funzioni incluse
- Interfaccia semplice per incollare testo/codice.
- Pulsante **Salva in locale**.
- Pulsante **Carica locale**.
- Pulsante **Crea download** (esporta il contenuto in un file scelto da te).
- Pulsante **Inserisci .ico** per impostare un'icona `.ico` personalizzata.
- Pulsante **Crea backup**.
- Salvataggio preferito in:
  - `C:\Program Files (x86)\MAG\mag-data.txt`
- Cartella backup preferita in:
  - `C:\Program Files (x86)\MAG\backup`
- Se non ci sono permessi amministratore, fallback automatico in:
  - `%LocalAppData%\MAG\...`

## Build veloce
Su Windows con .NET SDK 8:
```bash
dotnet build
```

## Esecuzione
```bash
dotnet run
```

## Pacchetto download + installer
Su Windows puoi usare:
```bat
build_download.bat
```

Lo script crea:
- `dist\MAG\` (file pubblicati)
- `dist\MAG-download.zip` (zip scaricabile)
- `dist\MAG-Installer.exe` (installer Inno Setup, se Inno Setup 6 è installato)

## Installer Inno Setup
È incluso lo script:
- `installer\MAG.iss`

Caratteristiche installer:
- installazione in `Program Files (x86)\MAG`
- opzione per creare l'icona sul desktop
- creazione cartella `Program Files (x86)\MAG\backup`

