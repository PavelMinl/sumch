[Setup]
AppName=EnHelper
AppVersion=1.0
DefaultDirName={autopf}\EnHelper
DefaultGroupName=EnHelper
UninstallDisplayIcon={app}\EnHelper.exe
OutputDir=C:\MyInstallerOutput
AlwaysShowDirOnReadyPage=yes 

[Files]
Source: "Release\aktper.docx"; DestDir: "{app}"
Source: "Release\EnHelper.exe"; DestDir: "{app}"
Source: "Release\EnHelper.exe.config"; DestDir: "{app}"
Source: "Release\EnHelper.pdb"; DestDir: "{app}"
Source: "Release\peredal.docx"; DestDir: "{app}"
[Icons]
Name: "{commondesktop}\EnHelper"; Filename: "{app}\EnHelper.exe"; IconFilename: "{app}\EnHelper.exe"