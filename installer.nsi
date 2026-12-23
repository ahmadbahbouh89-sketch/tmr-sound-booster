; Installs TMR Sound Booster and, if it is missing, its audio engine, Equalizer APO.
; Built by build.sh.
Unicode true
!include "MUI2.nsh"
!include "LogicLib.nsh"
!include "x64.nsh"
!include "FileFunc.nsh"

!define APP "TMR Sound Booster"
!define VERSION "1.0.0"
!define APO_SETUP "EqualizerAPO-x64-1.4.2.exe"
!define APP_KEY "Software\TMR Sound Booster"
!define APO_KEY "Software\EqualizerAPO"
!define UNINST_KEY "Software\Microsoft\Windows\CurrentVersion\Uninstall\TMR Sound Booster"

Name "${APP}"
OutFile "TMR-Sound-Booster-Setup.exe"
BrandingText "${APP} ${VERSION}"
InstallDir "$PROGRAMFILES64\${APP}"
RequestExecutionLevel admin
ManifestDPIAware true
SetCompressor /SOLID lzma

VIProductVersion "${VERSION}.0"
VIAddVersionKey "ProductName" "${APP}"
VIAddVersionKey "FileDescription" "${APP} Setup"
VIAddVersionKey "FileVersion" "${VERSION}"
VIAddVersionKey "ProductVersion" "${VERSION}"
VIAddVersionKey "LegalCopyright" "GNU General Public License, version 2"

!define MUI_ICON "app.ico"
!define MUI_UNICON "app.ico"
!define MUI_WELCOMEFINISHPAGE_BITMAP "setup-side.bmp"
!define MUI_ABORTWARNING
!define MUI_WELCOMEPAGE_TEXT "This installs ${APP} and its audio engine, Equalizer APO.$\r$\n$\r$\nYou will be asked once to choose your speakers or headphones. Save your work first, because the PC may need to restart at the end.$\r$\n$\r$\nWarning: high boost levels can distort the sound and can damage your speakers or your hearing. Start at 100% and raise the level slowly."
; Started through Explorer so that the app does not inherit administrator rights from setup.
!define MUI_FINISHPAGE_RUN "$WINDIR\explorer.exe"
!define MUI_FINISHPAGE_RUN_PARAMETERS '$\"$INSTDIR\${APP}.exe$\"'
!insertmacro MUI_PAGE_WELCOME
!insertmacro MUI_PAGE_INSTFILES
!insertmacro MUI_PAGE_FINISH
!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES
!insertmacro MUI_LANGUAGE "English"

; Leaves the engine's install folder in $0, or "" if the engine is not installed.
!macro FindEngine
  ReadRegStr $0 HKLM "${APO_KEY}" "InstallPath"
  ${IfNot} ${FileExists} "$0\EqualizerAPO.dll"
    StrCpy $0 ""
  ${EndIf}
!macroend

!macro CloseApp
  nsExec::Exec 'taskkill /F /IM "${APP}.exe"'
  Pop $1
  Sleep 500
!macroend

Function .onInit
  ${IfNot} ${IsNativeAMD64}
    MessageBox MB_OK|MB_ICONSTOP "${APP} needs 64-bit (x64) Windows." /SD IDOK
    Abort
  ${EndIf}
  SetRegView 64
FunctionEnd

Function un.onInit
  SetRegView 64
FunctionEnd

Section
  SetShellVarContext all
  !insertmacro CloseApp

  !insertmacro FindEngine
  ${If} $0 == ""
    InitPluginsDir
    File "/oname=$PLUGINSDIR\${APO_SETUP}" "${APO_SETUP}"
    MessageBox MB_OK|MB_ICONINFORMATION "Next, a window lists your audio devices. Tick the speakers or headphones you use, then choose OK." /SD IDOK
    DetailPrint "Installing the audio engine..."
    ExecWait '"$PLUGINSDIR\${APO_SETUP}" /S'
    !insertmacro FindEngine
    ${If} $0 == ""
      MessageBox MB_OK|MB_ICONSTOP "The audio engine could not be installed, so ${APP} was not installed." /SD IDOK
      Abort
    ${EndIf}
    ; The uninstaller only offers to remove an engine that this setup installed.
    WriteRegDWORD HKLM "${APP_KEY}" "InstalledEngine" 1
    SetRebootFlag true
  ${EndIf}

  SetOutPath "$INSTDIR"
  File "${APP}.exe"
  File "/oname=LICENSE.txt" "LICENSE"
  CreateShortcut "$SMPROGRAMS\${APP}.lnk" "$INSTDIR\${APP}.exe"
  CreateShortcut "$DESKTOP\${APP}.lnk" "$INSTDIR\${APP}.exe"

  WriteUninstaller "$INSTDIR\Uninstall.exe"
  WriteRegStr HKLM "${UNINST_KEY}" "DisplayName" "${APP}"
  WriteRegStr HKLM "${UNINST_KEY}" "DisplayVersion" "${VERSION}"
  WriteRegStr HKLM "${UNINST_KEY}" "DisplayIcon" "$INSTDIR\${APP}.exe"
  WriteRegStr HKLM "${UNINST_KEY}" "UninstallString" '"$INSTDIR\Uninstall.exe"'
  WriteRegStr HKLM "${UNINST_KEY}" "QuietUninstallString" '"$INSTDIR\Uninstall.exe" /S'
  WriteRegDWORD HKLM "${UNINST_KEY}" "NoModify" 1
  WriteRegDWORD HKLM "${UNINST_KEY}" "NoRepair" 1
  ${GetSize} "$INSTDIR" "/S=0K" $1 $2 $3
  WriteRegDWORD HKLM "${UNINST_KEY}" "EstimatedSize" $1
SectionEnd

Section "Uninstall"
  SetShellVarContext all
  !insertmacro CloseApp

  ; The boost outlives the app, so put the volume back to normal.
  ReadRegStr $2 HKLM "${APO_KEY}" "ConfigPath"
  ${If} ${FileExists} "$2\soundbooster.txt"
    FileOpen $3 "$2\soundbooster.txt" w
    FileWrite $3 "Preamp: 0.00 dB$\r$\n"
    FileClose $3
  ${EndIf}

  !insertmacro FindEngine
  ReadRegDWORD $4 HKLM "${APP_KEY}" "InstalledEngine"
  ${If} $0 != ""
  ${AndIf} $4 == 1
  ${AndIf} ${FileExists} "$0\Uninstall.exe"
    MessageBox MB_YESNO|MB_ICONQUESTION "Also remove the audio engine, Equalizer APO? Choose No if you use it for anything else." /SD IDNO IDNO keepEngine
    DetailPrint "Removing the audio engine..."
    ; _?= makes the engine's uninstaller run in place, so that ExecWait really waits for it.
    ExecWait '"$0\Uninstall.exe" /S _?=$0'
    Delete /REBOOTOK "$0\Uninstall.exe"
    RMDir "$0"
    SetRebootFlag true
    keepEngine:
  ${EndIf}

  Delete "$SMPROGRAMS\${APP}.lnk"
  Delete "$DESKTOP\${APP}.lnk"
  Delete "$INSTDIR\${APP}.exe"
  Delete "$INSTDIR\LICENSE.txt"
  Delete "$INSTDIR\Uninstall.exe"
  RMDir "$INSTDIR"
  DeleteRegKey HKLM "${UNINST_KEY}"
  DeleteRegKey HKLM "${APP_KEY}"
  DeleteRegKey HKCU "${APP_KEY}"
  DeleteRegValue HKCU "Software\Microsoft\Windows\CurrentVersion\Run" "${APP}"

  IfRebootFlag 0 done
    MessageBox MB_YESNO|MB_ICONQUESTION "Restart the PC now to finish removing the audio engine?" /SD IDNO IDNO done
    Reboot
  done:
SectionEnd
