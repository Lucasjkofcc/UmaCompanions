#!/bin/bash
# Compila o mod usando o csc do wine-mono e as DLLs do jogo.
set -e
cd "$(dirname "$0")"
GAME="${GAME:-$HOME/.steam/debian-installation/steamapps/common/Hollow Knight}"
M="Z:$GAME/hollow_knight_Data/Managed"
B="Z:${BEPINEX_CORE:-$GAME/BepInEx/core}"
CSC="${CSC:-$HOME/.wine/drive_c/windows/mono/mono-2.0/lib/mono/4.5/csc.exe}"
RSP=build.rsp
: > $RSP
for d in mscorlib netstandard System System.Core UnityEngine UnityEngine.CoreModule UnityEngine.Physics2DModule UnityEngine.IMGUIModule UnityEngine.TextRenderingModule UnityEngine.InputLegacyModule UnityEngine.ImageConversionModule Assembly-CSharp PlayMaker TeamCherry.TK2D; do
  echo "-r:\"$M/$d.dll\"" >> $RSP
done
echo "-r:\"$B/BepInEx.dll\"" > bep.rsp
WINEPREFIX="${BUILD_WINEPREFIX:-$HOME/.cache/umacompanions-wineprefix}" WINEDEBUG=-all wine "$CSC" -nologo -nostdlib -noconfig -target:library -optimize -langversion:7.3 \
  -out:UmaCompanions.dll @$RSP @bep.rsp src/*.cs
rm -f $RSP bep.rsp
echo "OK -> $(pwd)/UmaCompanions.dll"
