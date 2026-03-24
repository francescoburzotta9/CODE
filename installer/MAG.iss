; Inno Setup script per installazione MAG su Windows
#define MyAppName "MAG"
#define MyAppVersion "1.0.0"
#define MyAppPublisher "MAG"
#define MyAppExeName "MAG.exe"

[Setup]
AppId={{8E9FCA53-3D2B-44FD-8F65-8CC5FCF0B7A3}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={pf32}\MAG
DefaultGroupName=MAG
OutputDir=..\dist
OutputBaseFilename=MAG-Installer
Compression=lzma
SolidCompression=yes
ArchitecturesAllowed=x86 x64
ArchitecturesInstallIn64BitMode=x64
WizardStyle=modern
PrivilegesRequired=admin

[Languages]
Name: "italian"; MessagesFile: "compiler:Languages\Italian.isl"

[Tasks]
Name: "desktopicon"; Description: "Crea icona sul desktop"; GroupDescription: "Icone aggiuntive:"; Flags: unchecked

[Files]
Source: "..\dist\MAG\*"; DestDir: "{app}"; Flags: recursesubdirs createallsubdirs ignoreversion

[Dirs]
Name: "{pf32}\MAG\backup"; Permissions: users-modify

[Icons]
Name: "{group}\MAG"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\MAG"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "Avvia MAG"; Flags: nowait postinstall skipifsilent
