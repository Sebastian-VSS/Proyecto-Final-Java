; Instalador del Sistema de Gestión para Taller Mecánico (Inno Setup 6).
;
; No se compila a mano: construir-instalador.ps1 publica la aplicación (autocontenida, con .NET
; incluido) y luego llama a ISCC con AppVersion y PublishDir.
;
; Instalación desatendida (por ejemplo, para pruebas):
;   TallerMecanico-Setup-1.0.0.exe /VERYSILENT /SUPPRESSMSGBOXES /CURRENTUSER
;       /SERVIDOR="(localdb)\MSSQLLocalDB" /CREARBD=0
; /SERVIDOR fija el servidor de SQL Server y /CREARBD=0 omite la creación de la base de datos.

#ifndef AppVersion
  #define AppVersion "1.0.0"
#endif
#ifndef PublishDir
  #define PublishDir "publish"
#endif

#define AppName "Taller Mecánico"
#define AppFullName "Sistema de Gestión para Taller Mecánico"
#define AppExe "TallerMecanico.exe"
#define Authors "Sebastian, Samuel y Valeria"

[Setup]
AppId={{3046D808-A9FF-49F8-9ABA-436E8F1CA7F0}
AppName={#AppFullName}
AppVersion={#AppVersion}
AppVerName={#AppName} {#AppVersion}
AppPublisher={#Authors}
AppCopyright=© 2026 {#Authors}
VersionInfoVersion={#AppVersion}
VersionInfoProductName={#AppFullName}
VersionInfoDescription=Instalador de {#AppFullName}
UninstallDisplayName={#AppFullName}
UninstallDisplayIcon={app}\{#AppExe}
; "Para todos los usuarios" instala en Archivos de programa (pide permisos de administrador);
; "Solo para mí" instala en la carpeta del usuario sin pedirlos.
PrivilegesRequired=admin
PrivilegesRequiredOverridesAllowed=dialog commandline
DefaultDirName={autopf}\TallerMecanico
DefaultGroupName={#AppName}
DisableProgramGroupPage=yes
; La aplicación incluye .NET para x64, así que solo se instala en Windows de 64 bits.
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0
; Cierra la aplicación si está abierta durante una actualización o desinstalación.
CloseApplications=yes
WizardStyle=modern
WizardImageFile=imagenes\asistente-grande-164.png,imagenes\asistente-grande-328.png
WizardSmallImageFile=imagenes\asistente-pequena-55.png,imagenes\asistente-pequena-83.png,imagenes\asistente-pequena-110.png
SetupIconFile=..\src\TallerMecanico.UI\Resources\app.ico
ShowLanguageDialog=auto
Compression=lzma2/ultra64
SolidCompression=yes
OutputDir=Output
OutputBaseFilename=TallerMecanico-Setup-{#AppVersion}

[Languages]
Name: "spanish"; MessagesFile: "compiler:Languages\Spanish.isl"; InfoBeforeFile: "requisitos.es.txt"
Name: "english"; MessagesFile: "compiler:Default.isl"; InfoBeforeFile: "requisitos.en.txt"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
; Aplicación publicada (incluye .NET). La configuración se instala aparte para no
; sobrescribir los ajustes guardados cuando se actualiza sobre una instalación anterior.
Source: "{#PublishDir}\*"; DestDir: "{app}"; Excludes: "appsettings.json,*.pdb"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "{#PublishDir}\appsettings.json"; DestDir: "{app}"; Flags: onlyifdoesntexist
; Script de la base de datos y el programa que lo ejecuta (también sirven para crearla a mano).
Source: "..\database\TallerMecanicoDB.sql"; DestDir: "{app}\database"; Flags: ignoreversion
Source: "crear-base-datos.ps1"; DestDir: "{app}\database"; Flags: ignoreversion

[Icons]
Name: "{group}\{#AppName}"; Filename: "{app}\{#AppExe}"; Comment: "{#AppFullName}"
Name: "{group}\{cm:UninstallProgram,{#AppName}}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#AppName}"; Filename: "{app}\{#AppExe}"; Comment: "{#AppFullName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#AppExe}"; Description: "{cm:LaunchProgram,{#AppName}}"; Flags: nowait postinstall skipifsilent

[UninstallDelete]
; Archivos que se crean después de instalar: la bitácora de la base de datos y, cuando la
; carpeta permite escritura, el respaldo y el temporal que usa el sistema al guardar la configuración.
Type: files; Name: "{app}\database\instalacion-bd.log"
Type: files; Name: "{app}\appsettings.json.bak"
Type: files; Name: "{app}\appsettings.json.tmp"

[CustomMessages]
spanish.DbPageCaption=Base de datos
spanish.DbPageDescription=¿En qué servidor de SQL Server se guardará la información?
spanish.DbPageSubCaption=El sistema guarda clientes, vehículos y órdenes en SQL Server. Escriba el servidor (instancia) que usará. El valor sugerido es el que se detectó en este equipo.
spanish.DbServerPrompt=&Servidor de SQL Server:
spanish.DbCreateCheck=&Crear la base de datos TallerMecanicoDB con datos de ejemplo
spanish.DbCreateNote=Si la base de datos ya existe en ese servidor, se conserva tal como está: el instalador nunca borra datos.
spanish.DbDetected=Servidores detectados en este equipo: %1
spanish.DbNotDetected=No se detectó SQL Server en este equipo. Puede continuar e instalarlo después; el Manual de instalación explica cómo crear la base de datos.
spanish.DbServerRequired=Escriba el nombre del servidor de SQL Server.
spanish.ReadyDbHeader=Base de datos:
spanish.ReadyDbServer=Servidor: %1
spanish.ReadyDbCreate=Crear TallerMecanicoDB con datos de ejemplo (si no existe)
spanish.DbCreating=Creando la base de datos...
spanish.DbCreated=La base de datos TallerMecanicoDB se creó en %1 con datos de ejemplo.
spanish.DbExists=La base de datos TallerMecanicoDB ya existía en %1. Se conservó sin cambios.
spanish.DbNoConnection=No se pudo conectar al servidor %1.%n%nEl sistema quedó instalado. Verifique que SQL Server esté instalado y en ejecución; después cree la base de datos con el script de la carpeta "database" o cambie el servidor en Configuración > Base de datos.%n%nDetalle:%n%2
spanish.DbFailed=No se pudo crear la base de datos en %1.%n%nEl sistema quedó instalado. Puede crear la base de datos después con el script de la carpeta "database".%n%nDetalle:%n%2
english.DbPageCaption=Database
english.DbPageDescription=Which SQL Server instance will store the data?
english.DbPageSubCaption=The application stores customers, vehicles and orders in SQL Server. Type the server (instance) to use. The suggested value is the one detected on this computer.
english.DbServerPrompt=&SQL Server instance:
english.DbCreateCheck=&Create the TallerMecanicoDB database with sample data
english.DbCreateNote=If the database already exists on that server, it is kept as it is: setup never deletes data.
english.DbDetected=Servers detected on this computer: %1
english.DbNotDetected=SQL Server was not detected on this computer. You can continue and install it later; the Installation manual explains how to create the database.
english.DbServerRequired=Type the name of the SQL Server instance.
english.ReadyDbHeader=Database:
english.ReadyDbServer=Server: %1
english.ReadyDbCreate=Create TallerMecanicoDB with sample data (if it does not exist)
english.DbCreating=Creating the database...
english.DbCreated=The TallerMecanicoDB database was created on %1 with sample data.
english.DbExists=The TallerMecanicoDB database already existed on %1. It was kept unchanged.
english.DbNoConnection=Could not connect to server %1.%n%nThe application is installed. Check that SQL Server is installed and running; then create the database with the script in the "database" folder or change the server in Settings > Database.%n%nDetails:%n%2
english.DbFailed=Could not create the database on %1.%n%nThe application is installed. You can create the database later with the script in the "database" folder.%n%nDetails:%n%2

[Code]
const
  SqlInstancesKey = 'SOFTWARE\Microsoft\Microsoft SQL Server\Instance Names\SQL';
  LocalDbKey = 'SOFTWARE\Microsoft\Microsoft SQL Server Local DB\Installed Versions';
  LocalDbServer = '(localdb)\MSSQLLocalDB';

var
  DbPage: TInputQueryWizardPage;
  CreateDbCheck: TNewCheckBox;

{ Nombre con el que se conecta a una instancia local: "." para la predeterminada, ".\NOMBRE" para las demás. }
function InstanceToServer(const Name: String): String;
begin
  if CompareText(Name, 'MSSQLSERVER') = 0 then
    Result := '.'
  else
    Result := '.\' + Name;
end;

{ Servidores de SQL Server instalados en el equipo, leídos del registro. }
function DetectedServers(): TArrayOfString;
var
  Names: TArrayOfString;
  I, Count: Integer;
begin
  if not RegGetValueNames(HKLM, SqlInstancesKey, Names) then
    SetArrayLength(Names, 0);
  Count := GetArrayLength(Names);
  SetArrayLength(Result, Count);
  for I := 0 to Count - 1 do
    Result[I] := InstanceToServer(Names[I]);
  if RegKeyExists(HKLM, LocalDbKey) then
  begin
    SetArrayLength(Result, Count + 1);
    Result[Count] := LocalDbServer;
  end;
end;

{ Servidor sugerido: el de /SERVIDOR=, si no SQLEXPRESS, si no la primera instancia encontrada. }
function SuggestedServer(const Servers: TArrayOfString): String;
var
  I: Integer;
begin
  Result := ExpandConstant('{param:SERVIDOR|}');
  if Result <> '' then
    Exit;
  for I := 0 to GetArrayLength(Servers) - 1 do
    if CompareText(Servers[I], '.\SQLEXPRESS') = 0 then
    begin
      Result := Servers[I];
      Exit;
    end;
  if GetArrayLength(Servers) > 0 then
    Result := Servers[0]
  else
    Result := '.\SQLEXPRESS';
end;

{ Servidor escrito por el usuario, sin comillas ni diagonales invertidas al final. }
function SelectedServer(): String;
begin
  Result := Trim(DbPage.Values[0]);
  StringChangeEx(Result, '"', '', True);
  while (Length(Result) > 0) and (Result[Length(Result)] = '\') do
    Delete(Result, Length(Result), 1);
end;

procedure InitializeWizard();
var
  Servers: TArrayOfString;
  List: String;
  I: Integer;
  Note, Detected: TNewStaticText;
begin
  DbPage := CreateInputQueryPage(wpSelectDir, CustomMessage('DbPageCaption'),
    CustomMessage('DbPageDescription'), CustomMessage('DbPageSubCaption'));
  DbPage.Add(CustomMessage('DbServerPrompt'), False);

  Servers := DetectedServers();
  DbPage.Values[0] := SuggestedServer(Servers);

  CreateDbCheck := TNewCheckBox.Create(DbPage);
  CreateDbCheck.Parent := DbPage.Surface;
  CreateDbCheck.Top := DbPage.Edits[0].Top + DbPage.Edits[0].Height + ScaleY(18);
  CreateDbCheck.Width := DbPage.SurfaceWidth;
  CreateDbCheck.Height := ScaleY(20);
  CreateDbCheck.Caption := CustomMessage('DbCreateCheck');
  CreateDbCheck.Checked := ExpandConstant('{param:CREARBD|1}') <> '0';

  Note := TNewStaticText.Create(DbPage);
  Note.Parent := DbPage.Surface;
  Note.Left := ScaleX(18);
  Note.Top := CreateDbCheck.Top + CreateDbCheck.Height + ScaleY(2);
  Note.Width := DbPage.SurfaceWidth - Note.Left;
  Note.WordWrap := True;
  Note.Caption := CustomMessage('DbCreateNote');

  Detected := TNewStaticText.Create(DbPage);
  Detected.Parent := DbPage.Surface;
  Detected.Top := Note.Top + Note.Height + ScaleY(22);
  Detected.Width := DbPage.SurfaceWidth;
  Detected.WordWrap := True;
  if GetArrayLength(Servers) > 0 then
  begin
    List := Servers[0];
    for I := 1 to GetArrayLength(Servers) - 1 do
      List := List + ', ' + Servers[I];
    Detected.Caption := FmtMessage(CustomMessage('DbDetected'), [List]);
  end
  else
  begin
    Detected.Caption := CustomMessage('DbNotDetected');
    Detected.Font.Style := [fsBold];
  end;
end;

function NextButtonClick(CurPageID: Integer): Boolean;
begin
  Result := True;
  if (CurPageID = DbPage.ID) and (SelectedServer() = '') then
  begin
    MsgBox(CustomMessage('DbServerRequired'), mbError, MB_OK);
    Result := False;
  end;
end;

function UpdateReadyMemo(Space, NewLine, MemoUserInfoInfo, MemoDirInfo, MemoTypeInfo,
  MemoComponentsInfo, MemoGroupInfo, MemoTasksInfo: String): String;
begin
  Result := MemoDirInfo + NewLine + NewLine;
  Result := Result + CustomMessage('ReadyDbHeader') + NewLine
    + Space + FmtMessage(CustomMessage('ReadyDbServer'), [SelectedServer()]) + NewLine;
  if CreateDbCheck.Checked then
    Result := Result + Space + CustomMessage('ReadyDbCreate') + NewLine;
  if MemoTasksInfo <> '' then
    Result := Result + NewLine + MemoTasksInfo + NewLine;
end;

{ Cambia solo el valor de Server= dentro de la cadena de conexión. }
function ReplaceServer(const Line, Server: String): String;
var
  P, Q: Integer;
  Rest: String;
begin
  Result := Line;
  P := Pos('Server=', Line);
  if P = 0 then
    Exit;
  Rest := Copy(Line, P + 7, MaxInt);
  Q := Pos(';', Rest);
  if Q = 0 then
    Exit;
  Result := Copy(Line, 1, P + 6) + Server + Copy(Rest, Q, MaxInt);
end;

{ Escribe el servidor elegido en appsettings.json (en JSON la diagonal invertida va doble). }
procedure UpdateConnectionString(const Server: String);
var
  FileName, Escaped: String;
  Lines: TArrayOfString;
  I: Integer;
begin
  FileName := ExpandConstant('{app}\appsettings.json');
  Escaped := Server;
  StringChangeEx(Escaped, '\', '\\', True);
  if not LoadStringsFromFile(FileName, Lines) then
  begin
    Log('No se pudo leer ' + FileName);
    Exit;
  end;
  for I := 0 to GetArrayLength(Lines) - 1 do
    if Pos('"ConnectionString"', Lines[I]) > 0 then
      Lines[I] := ReplaceServer(Lines[I], Escaped);
  if SaveStringsToUTF8FileWithoutBOM(FileName, Lines, False) then
    Log('Servidor configurado: ' + Server)
  else
    Log('No se pudo guardar ' + FileName);
end;

{ Últimas líneas de la bitácora del script, para mostrarlas si algo falla. }
function LogTail(const FileName: String): String;
var
  Lines: TArrayOfString;
  I, First: Integer;
begin
  Result := '';
  if not LoadStringsFromFile(FileName, Lines) then
    Exit;
  First := GetArrayLength(Lines) - 3;
  if First < 0 then
    First := 0;
  for I := First to GetArrayLength(Lines) - 1 do
    Result := Result + Lines[I] + #13#10;
end;

procedure CreateDatabase(const Server: String);
var
  ResultCode: Integer;
  Folder, LogFile, Params: String;
begin
  WizardForm.StatusLabel.Caption := CustomMessage('DbCreating');
  Folder := ExpandConstant('{app}\database');
  LogFile := Folder + '\instalacion-bd.log';
  Params := '-NoProfile -ExecutionPolicy Bypass -File "' + Folder + '\crear-base-datos.ps1"'
    + ' -Servidor "' + Server + '" -Script "' + Folder + '\TallerMecanicoDB.sql" -Log "' + LogFile + '"';
  if not Exec(ExpandConstant('{sys}\WindowsPowerShell\v1.0\powershell.exe'), Params, '',
    SW_HIDE, ewWaitUntilTerminated, ResultCode) then
    ResultCode := -1;
  Log(Format('crear-base-datos.ps1 terminó con código %d', [ResultCode]));

  case ResultCode of
    0: SuppressibleMsgBox(FmtMessage(CustomMessage('DbCreated'), [Server]), mbInformation, MB_OK, IDOK);
    3: SuppressibleMsgBox(FmtMessage(CustomMessage('DbExists'), [Server]), mbInformation, MB_OK, IDOK);
    2: SuppressibleMsgBox(FmtMessage(CustomMessage('DbNoConnection'), [Server, LogTail(LogFile)]), mbError, MB_OK, IDOK);
  else
    SuppressibleMsgBox(FmtMessage(CustomMessage('DbFailed'), [Server, LogTail(LogFile)]), mbError, MB_OK, IDOK);
  end;
end;

procedure CurStepChanged(CurStep: TSetupStep);
begin
  if CurStep = ssPostInstall then
  begin
    UpdateConnectionString(SelectedServer());
    if CreateDbCheck.Checked then
      CreateDatabase(SelectedServer());
  end;
end;
