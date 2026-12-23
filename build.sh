#!/bin/sh
# Builds "TMR Sound Booster.exe" on Linux. Needs: mono-mcs, binutils-mingw-w64-x86-64, curl.
set -e
cd "$(dirname "$0")"
URL="https://sourceforge.net/projects/equalizerapo/files/1.4.2/EqualizerAPO-x64-1.4.2.exe/download"
SHA256="7403be7427bbe1936a40dded082829b6e217fc4f5990fee5cba501f0ae055afa"
[ -f apo.bin ] || curl -fL -o apo.bin "$URL"
echo "$SHA256  apo.bin" | sha256sum -c -
x86_64-w64-mingw32-windres --preprocessor=cat app.rc -O res -o app.res
mcs -sdk:4.5 -target:winexe -win32res:app.res -resource:apo.bin,apo \
  -r:System.Windows.Forms.dll -r:System.Drawing.dll \
  -out:"TMR Sound Booster.exe" SoundBooster.cs
