[Setup]
AppId=Taithai.FreshDeck
AppName=FreshDeck
AppVersion=1.5
AppMutex=Local\taithaiFreshDeck
AppPublisher=taithai.app
AppPublisherURL=https://taithai.app/freshdeck/
DefaultDirName={localappdata}\Programs\FreshDeck
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
WizardStyle=modern
OutputDir=dist
OutputBaseFilename=FreshDeckSetup
UninstallDisplayIcon={app}\FreshDeck.exe
Compression=lzma2
[Files]
Source: "release\FreshDeck.exe"; DestDir: "{app}"
[Icons]
Name: "{userprograms}\FreshDeck"; Filename: "{app}\FreshDeck.exe"
[Run]
Filename: "{app}\FreshDeck.exe"; Description: "Open FreshDeck"; Flags: nowait postinstall skipifsilent
[Code]
procedure CurUninstallStepChanged(Step: TUninstallStep);
var cmd: String;
begin
  if Step = usUninstall then
    if RegQueryStringValue(HKCU, 'Software\Microsoft\Windows\CurrentVersion\Run', 'taithaiFreshDeck', cmd) then
      if cmd = ExpandConstant('"{app}\FreshDeck.exe" --update') then
        RegDeleteValue(HKCU, 'Software\Microsoft\Windows\CurrentVersion\Run', 'taithaiFreshDeck');
end;
