; 휴한글 설치 마법사 (Inno Setup 6) — ISCC setup.iss   (한국어 · English · 中文)
#define Ver "1.2"

[Setup]
AppId={{7B2E4D90-5C1A-4F83-9E66-2A0D17C3B5F4}
AppName={cm:AppTitle}
AppVersion={#Ver}
AppVerName={cm:AppTitle} {#Ver}
AppPublisher=Hurom
VersionInfoVersion={#Ver}.0.0
VersionInfoCompany=Hurom
VersionInfoDescription=HuHangul Setup
DefaultDirName={localappdata}\Programs\HuHangul
DefaultGroupName={cm:AppTitle}
PrivilegesRequired=lowest
OutputDir=out
OutputBaseFilename=HuHangul_Setup
SetupIconFile=..\icon\huhangul.ico
UninstallDisplayIcon={app}\HuHangul.exe
UninstallDisplayName={cm:AppTitle}
WizardStyle=modern
Compression=lzma2
SolidCompression=yes
CloseApplications=force
DisableProgramGroupPage=yes
ShowLanguageDialog=auto

[Languages]
Name: "ko"; MessagesFile: "compiler:Languages\Korean.isl"
Name: "en"; MessagesFile: "compiler:Default.isl"
Name: "zh"; MessagesFile: "i18n\zh.isl"

[CustomMessages]
ko.AppTitle=휴한글
en.AppTitle=HuHangul
zh.AppTitle=休韩文
ko.TaskDesktop=바탕화면에 바로가기 만들기
en.TaskDesktop=Create a desktop shortcut
zh.TaskDesktop=创建桌面快捷方式
ko.RunNow=휴한글 바로 실행
en.RunNow=Launch HuHangul now
zh.RunNow=立即运行休韩文

[Tasks]
Name: "desktopicon"; Description: "{cm:TaskDesktop}"

[Files]
Source: "..\HuHangul.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\site\*"; DestDir: "{app}\site"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "..\오픈소스 정보.txt"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{autoprograms}\{cm:AppTitle}"; Filename: "{app}\HuHangul.exe"
Name: "{autodesktop}\{cm:AppTitle}"; Filename: "{app}\HuHangul.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\HuHangul.exe"; Description: "{cm:RunNow}"; Flags: nowait postinstall skipifsilent
