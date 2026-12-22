; Özel Okul Otomasyon Sistemi - Inno Setup Script
; Bu dosyayı Inno Setup Compiler ile derleyerek Setup.exe oluşturabilirsiniz

#define MyAppName "Okul Otomasyon Sistemi"
#define MyAppVersion "1.0.0"
#define MyAppPublisher "Özel Okul"
#define MyAppURL "https://www.okulotomasyon.com"
#define MyAppExeName "SchoolAutomation.UI.exe"

[Setup]
; Uygulama bilgileri
AppId={{B8F5E2A1-4C3D-4E5F-9A8B-1C2D3E4F5A6B}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppPublisherURL={#MyAppURL}
AppSupportURL={#MyAppURL}
AppUpdatesURL={#MyAppURL}

; Kurulum klasör ayarları
DefaultDirName={autopf}\{#MyAppName}
DefaultGroupName={#MyAppName}
DisableProgramGroupPage=yes

; Çıktı dosyası ayarları
OutputDir=installer
OutputBaseFilename=OkulOtomasyon_Setup_v{#MyAppVersion}
; SetupIconFile=app.ico  ; İkon dosyası varsa buraya ekleyin

; Sıkıştırma ayarları
Compression=lzma2/ultra64
SolidCompression=yes
LZMAUseSeparateProcess=yes

; Görsel ayarlar
WizardStyle=modern
WindowVisible=no

; Yönetici yetkisi gerekli
PrivilegesRequired=admin

; Minimum Windows sürümü
MinVersion=10.0

; Lisans ve bilgi dosyaları (opsiyonel - dosya varsa aktif edin)
; LicenseFile=LICENSE.txt
; InfoBeforeFile=README.txt

[Languages]
Name: "turkish"; MessagesFile: "compiler:Languages\Turkish.isl"
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked
Name: "quicklaunchicon"; Description: "{cm:CreateQuickLaunchIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked; OnlyBelowVersion: 6.1; Check: not IsAdminInstallMode

[Files]
; Tüm publish klasörünü kopyala
Source: "publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
; NOT: Aşağıdaki satırı kullanmayın:
;   Flags: ignoreversion
; bu satır paylaşılan sistem dosyaları için

[Icons]
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{group}\{cm:UninstallProgram,{#MyAppName}}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon
Name: "{userappdata}\Microsoft\Internet Explorer\Quick Launch\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: quicklaunchicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "{cm:LaunchProgram,{#StringChange(MyAppName, '&', '&&')}}"; Flags: nowait postinstall skipifsilent

[UninstallDelete]
; Kurulum sırasında oluşturulan ek dosyaları temizle
Type: filesandordirs; Name: "{app}\logs"
Type: filesandordirs; Name: "{app}\temp"

[Code]
// SQL Server LocalDB kontrolü (opsiyonel)
function IsSqlLocalDbInstalled: Boolean;
var
  ResultCode: Integer;
begin
  Result := Exec('sqllocaldb', 'info', '', SW_HIDE, ewWaitUntilTerminated, ResultCode) and (ResultCode = 0);
end;

procedure InitializeWizard;
begin
  // Kurulum sihirbazı başlatıldığında çalışır
  WizardForm.WelcomeLabel2.Caption := 
    'Bu sihirbaz ' + '{#MyAppName}' + ' uygulamasını bilgisayarınıza kuracaktır.' + #13#10 + #13#10 +
    'Kuruluma devam etmeden önce diğer uygulamaları kapatmanız önerilir.' + #13#10 + #13#10 +
    'Devam etmek için İleri''ye tıklayın.';
end;

function NextButtonClick(CurPageID: Integer): Boolean;
begin
  Result := True;
  
  // Kurulum öncesi kontroller
  if CurPageID = wpReady then
  begin
    // SQL Server LocalDB kontrolü (uyarı)
    if not IsSqlLocalDbInstalled then
    begin
      if MsgBox('SQL Server LocalDB kurulu değil gibi görünüyor. ' +
                'Uygulama düzgün çalışmayabilir.' + #13#10 + #13#10 +
                'Yine de kuruluma devam etmek istiyor musunuz?', 
                mbConfirmation, MB_YESNO) = IDNO then
      begin
        Result := False;
      end;
    end;
  end;
end;

procedure CurStepChanged(CurStep: TSetupStep);
begin
  if CurStep = ssPostInstall then
  begin
    // Kurulum sonrası işlemler
    // Örneğin: appsettings.json dosyasını kopyalama
  end;
end;
