#!/bin/sh
# Builds TMR-Sound-Booster-Setup.exe on Linux.
# Needs: mono-mcs, binutils-mingw-w64-x86-64, nsis, curl.
set -e
cd "$(dirname "$0")"
APO="EqualizerAPO-x64-1.4.2.exe"
URL="https://sourceforge.net/projects/equalizerapo/files/1.4.2/$APO/download"
SHA256="7403be7427bbe1936a40dded082829b6e217fc4f5990fee5cba501f0ae055afa"
[ -f "$APO" ] || curl -fL -o "$APO" "$URL"
echo "$SHA256  $APO" | sha256sum -c -
x86_64-w64-mingw32-windres --preprocessor=cat app.rc -O res -o app.res
mcs -sdk:4.5 -target:winexe -win32res:app.res -resource:logo.png,logo \
  -r:System.Windows.Forms.dll -r:System.Drawing.dll \
  -out:"TMR Sound Booster.exe" SoundBooster.cs
makensis -V2 -WX installer.nsi
