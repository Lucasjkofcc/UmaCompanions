#!/bin/bash
# Remove o Uma Companions e o BepInEx da pasta do jogo.
# Uso: ./desinstalar_linux.sh "/caminho/para/Hollow Knight"
set -e
GAME="$1"
if [ -z "$GAME" ] || [ ! -f "$GAME/hollow_knight.exe" ]; then
  echo "Informe a pasta do jogo: ./desinstalar_linux.sh \"/caminho/para/steamapps/common/Hollow Knight\""
  exit 1
fi
rm -rf "$GAME/BepInEx" "$GAME/winhttp.dll" "$GAME/doorstop_config.ini" "$GAME/changelog.txt"
echo "Removido. Lembre de apagar a opção de inicialização na Steam (WINEDLLOVERRIDES...)."
echo "Seu progresso do Hollow Knight não foi afetado."
