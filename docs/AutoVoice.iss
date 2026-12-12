#ifndef Payload
  #error Supply Payload via instalador.ps1
#endif
#ifndef AppVersion
  #error Supply AppVersion via instalador.ps1
#endif
[Setup]
AppId={{B4059207-974D-4F3E-BC1F-9DB9024440E9}
AppName=AutoVoice
AppVersion={#AppVersion}
AppPublisher=AutoVoice
VersionInfoVersion={#AppVersion}.0
VersionInfoDescription=AutoVoice Setup
DefaultDirName={localappdata}\Programs\AutoVoice
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
MinVersion=10.0
AppMutex=Local\AutoVoice.Main.1
CloseApplications=no
RestartApplications=no
UninstallDisplayIcon={app}\AutoVoice.exe
SetupIconFile=..\src\voice.ico
WizardStyle=modern
DisableWelcomePage=yes
DisableDirPage=yes
DisableProgramGroupPage=yes
DisableReadyPage=yes
ShowLanguageDialog=auto
LanguageDetectionMethod=uilanguage
OutputDir=..\releases
OutputBaseFilename=AutoVoice-Setup-{#AppVersion}-x64
Compression=lzma2/normal
SolidCompression=yes

[Languages]
Name: "en"; MessagesFile: "compiler:Default.isl"
Name: "ptbr"; MessagesFile: "compiler:Languages\BrazilianPortuguese.isl"

[CustomMessages]
ptbr.Desktop=Criar um atalho na Área de Trabalho
en.Desktop=Create a desktop shortcut
ptbr.Import=Usar minhas configurações do AutoVoice portátil
en.Import=Use my portable AutoVoice settings
[Messages]
ptbr.SelectTasksDesc=Como você quer instalar o AutoVoice?
en.SelectTasksDesc=How would you like to set up AutoVoice?
ptbr.SelectTasksLabel2=O AutoVoice ficará disponível no menu Iniciar. Escolha suas opções e clique em Instalar.
en.SelectTasksLabel2=AutoVoice will be available in the Start menu. Choose your options and click Install.

[Tasks]
Name: "desktopicon"; Description: "{cm:Desktop}"
Name: "importprefs"; Description: "{cm:Import}"; Check: CanImport

[Files]
Source: "{#Payload}\*"; DestDir: "{app}"; Excludes: "preferencias.json,preferencias.json.tmp,*.log,*.pdb"; Flags: ignoreversion recursesubdirs
Source: "{userdesktop}\AutoVoice\releases\AutoVoice-win-x64\preferencias.json"; DestDir: "{app}"; Flags: external onlyifdoesntexist skipifsourcedoesntexist uninsneveruninstall; Tasks: importprefs; Check: CanImport

[Icons]
Name: "{userprograms}\AutoVoice"; Filename: "{app}\AutoVoice.exe"; WorkingDir: "{app}"
Name: "{userdesktop}\AutoVoice"; Filename: "{app}\AutoVoice.exe"; WorkingDir: "{app}"; Tasks: desktopicon

[Run]
Filename: "{app}\AutoVoice.exe"; Description: "{cm:LaunchProgram,AutoVoice}"; WorkingDir: "{app}"; Flags: nowait postinstall skipifsilent

[Code]
function CanImport: Boolean;
begin
  Result := not WizardSilent and
    not FileExists(ExpandConstant('{app}\preferencias.json')) and
    FileExists(ExpandConstant('{userdesktop}\AutoVoice\releases\AutoVoice-win-x64\preferencias.json'));
end;

procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
var
  Command: String;
begin
  if CurUninstallStep = usUninstall then
    if RegQueryStringValue(HKCU, 'Software\Microsoft\Windows\CurrentVersion\Run', 'AutoVoice', Command) then
      if CompareText(Command, '"' + ExpandConstant('{app}\AutoVoice.exe') + '"') = 0 then
        RegDeleteValue(HKCU, 'Software\Microsoft\Windows\CurrentVersion\Run', 'AutoVoice');
end;
