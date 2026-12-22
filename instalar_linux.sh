#!/bin/bash
# Instalador do Uma Companions (Hollow Knight + BepInEx) para Linux/Steam Deck (Proton).
# Uso: ./instalar_linux.sh            (procura o jogo sozinho)
#      ./instalar_linux.sh "/caminho/para/Hollow Knight"
set -e
cd "$(dirname "$0")"

GAME="$1"
if [ -z "$GAME" ]; then
  for base in "$HOME/.steam/debian-installation" "$HOME/.steam/steam" "$HOME/.local/share/Steam" \
              "$HOME/.var/app/com.valvesoftware.Steam/.local/share/Steam"; do
    libs="$base/steamapps/libraryfolders.vdf"
    cands="$base/steamapps/common/Hollow Knight"
    if [ -f "$libs" ]; then
      while read -r p; do cands="$cands"$'\n'"$p/steamapps/common/Hollow Knight"; done \
        < <(grep -oP '"path"\s+"\K[^"]+' "$libs")
    fi
    while read -r c; do
      if [ -f "$c/hollow_knight.exe" ] || [ -f "$c/hollow_knight.x86_64" ]; then GAME="$c"; break 2; fi
    done <<< "$cands"
  done
fi

if [ -z "$GAME" ] || [ ! -d "$GAME" ]; then
  echo "Não encontrei o Hollow Knight. Rode de novo passando a pasta do jogo:"
  echo "  ./instalar_linux.sh \"/caminho/para/steamapps/common/Hollow Knight\""
  exit 1
fi
echo "Jogo encontrado em: $GAME"

if [ -f "$GAME/hollow_knight.x86_64" ] && [ ! -f "$GAME/hollow_knight.exe" ]; then
  echo "ATENÇÃO: esta é a versão nativa de Linux. Este pacote usa o BepInEx para Windows."
  echo "Na Steam: Propriedades > Compatibilidade > forçar Proton, deixe baixar a versão Windows e rode de novo."
  exit 1
fi

cp -r arquivos/. "$GAME/"
echo
echo "Instalado! Falta só UM passo:"
echo "  Steam > Hollow Knight (botão direito) > Propriedades > Geral > Opções de inicialização:"
echo
echo '      WINEDLLOVERRIDES="winhttp=n,b" %command%'
echo
echo "Depois é só abrir o jogo. Veja o TUTORIAL.txt para mais detalhes."
