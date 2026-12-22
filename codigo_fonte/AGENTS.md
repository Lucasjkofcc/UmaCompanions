# AGENTS.md — Uma Companions (mod de Hollow Knight)

Fan-mod pessoal que coloca Umamusume no Hollow Knight. Três companheiras seguem o Cavaleiro:
Haru Urara, Agnes Tachyon e Manhattan Cafe. Outras 8 estão "perdidas" por Hallownest, e há
uma história (prólogo, diários e epílogo). Todo o texto do jogo e da documentação é em **português (pt-BR)**.

## Ambiente (importante, porque não é o setup padrão de modding de HK)
- O jogo é a versão **Windows** do Hollow Knight, de 2025 em diante, em **Unity 6000.0.61f1** (Mono),
  rodando no Linux via **Proton**.
  Pasta: `~/.steam/debian-installation/steamapps/common/Hollow Knight`
- A **Modding API / Scarab / Lumafly NÃO funcionam** nesta versão (são da 1.5.78 / Unity 2020).
  Por isso o mod usa **BepInEx 5.4.23.6 (win_x64)**, o mesmo loader do Silksong.
- O Proton só carrega o BepInEx com esta opção de inicialização na Steam (o usuário já configurou):
  `WINEDLLOVERRIDES="winhttp=n,b" %command%`
- Não há .NET SDK. Compila-se com o **`csc.exe` (Roslyn) do wine-mono** que está em `~/.wine`,
  rodando via `wine`, contra as DLLs do jogo.
- Log de execução: `<jogo>/BepInEx/LogOutput.log`. Sucesso = linha `Uma Companions carregado! Urara~!`.

## Build
```
./build.sh
```
- Gera `UmaCompanions.dll` a partir de `src/*.cs`.
- Usa `-langversion:7.3` e `-nostdlib`, referenciando `mscorlib`/`netstandard` e os módulos
  `UnityEngine.*` do jogo, além do `Assembly-CSharp` e do `BepInEx.dll` (de `<jogo>/BepInEx/core`,
  ou da variável `BEPINEX_CORE`).
- Usa um **WINEPREFIX próprio** (`~/.cache/umacompanions-wineprefix`). Outros programas do usuário
  (GE-Proton) às vezes rodam um wineserver no `~/.wine`, o que causa "version mismatch".
  Não mate processos do Wine que não foram iniciados por você.
- Precisa de um novo módulo Unity? Acrescente-o à lista `for d in ...` do `build.sh`.

## Estrutura
| Caminho | O que é |
|---|---|
| `src/Plugin.cs` | `[BepInPlugin]`, config, detecção de troca de cena, carga do save por slot, `Speed` (buff temporário e Bênção permanente via `RUN_SPEED*` do HeroController) |
| `src/Companion.cs` | Comportamento das companheiras: seguir, achar o chão, animar, interagir com Cima |
| `src/Characters.cs` | `CompanionDef` (Urara, Tachyon, Cafe), `Colors`, `Say.T/U/C/N` (falas), `UmaRoster.Lost` (8 Umas perdidas: região, pista, aparência, diálogos) |
| `src/LostUmas.cs` | Posiciona as Umas perdidas na região delas e, depois de encontradas, em Dirtmouth (`Town`); `UmaNpc` |
| `src/Story.cs` | Prólogo, chegada da Cafe (saves antigos), entradas de lore por companheira (`Owner`, `NeedFound`), epílogo e Bênção |
| `src/Dialogue.cs` | `DialogueUI`: caixa de diálogo IMGUI (Cima avança), balões, prompts, toasts |
| `src/SaveData.cs` | Progresso por slot em `BepInEx/config/UmaCompanions/slot<N>.txt` (`chave=valor`) |
| `src/Art.cs` | `PixelArt` (pixel art de reserva a partir de texto, raycast de chão), `SpriteSet` e carga de PNG, `UmaLook` (molde de pixel art) |
| `art/draw_umas.py` | Desenha os sprites alternativos originais (chibi) com **pycairo** → `sprites/` |
| `art/import_partydash.py` | Converte os sprites do Party Dash que o usuário baixou → `sprites_partydash/` |
| `sprites/` | Desenhos originais (podem ser distribuídos) |
| `sprites_partydash/` | Sprites oficiais extraídos (© Cygames; só uso pessoal, **não distribuir**) |
| `LEIAME.md` | Documentação para o usuário |

## Convenções e armadilhas de código
- O HK tem uma classe própria chamada **`SceneManager`**. Use sempre
  `UnityEngine.SceneManagement.SceneManager` com o nome completo.
- A troca de cena é detectada **por polling** em `Plugin.Update` (comparando o nome da cena ativa),
  não por eventos.
- Chão = **camada 8 (Terrain)**. Os pés do Cavaleiro ficam em `hero.y - 0.65`. O raycast de chão das
  companheiras parte de `hero.y + 0.2`. Mais alto que isso, elas sobem em plataformas acima da cabeça.
- Entrada do jogador: `InputHandler.Instance.inputActions.up.WasPressed` (InControl, dentro do
  `Assembly-CSharp`). Não use `UnityEngine.Input`.
- APIs úteis já verificadas: `HeroController.SilentInstance`, `.cState.facingRight/onGround`,
  `.acceptingInput`, `.transitionState`, `.AddHealth/AddMPCharge/AddGeo`, `RUN_SPEED`,
  `RUN_SPEED_CH`, `RUN_SPEED_CH_COMBO`; `PlayerData.instance.health/maxHealth`;
  `GameManager.instance.IsGameplayScene()`, `.IsInSceneTransition`, `.profileID`.
- Para inspecionar o `Assembly-CSharp`, escreva um dumper de reflexão em C#, compile com o mesmo csc
  e rode via wine.
- C# 7.3: nada de `switch` expressions, records ou `using` declarations.
- A UI é IMGUI (`OnGUI`). A fonte padrão pode não ter símbolos como ♪ ▲: use texto.
- `DialogueUI.Close(completed)` só roda o callback se o diálogo foi lido até o fim.
  Afastar-se ou trocar de cena cancela.
- Novas entradas de lore: em `Story.entries`, **ordenadas por `NeedFound`**. `Owner` = id da
  companheira. Se ela estiver desligada, quem conta é a primeira companheira ativa.
- Nova companheira: crie uma subclasse de `CompanionDef` (com `Id` igual ao prefixo do sprite),
  adicione uma opção de config e o `Companion.Create(..., followDistance)` em `Plugin.Awake`,
  e um `Say.X` em `Characters.cs`.
- Nova Uma perdida: adicione em `UmaRoster.Build()` com `Region` (prefixo de cena, ex. `Fungus1_`),
  `RegionName`, `Hint`, `UmaLook`, `Meet` e `Camp`.

## Sprites
- O mod carrega de `<plugin>/sprites/`: `<id>_idle1..N.png` e `<id>_run1..N.png`
  (ou `<id>_idle.png` / `<id>.png`). Se não houver arquivo, usa a pixel art embutida.
- IDs: `urara tachyon cafe spe suzuka oguri teio mcqueen golshi rice kitasan`.
- Convenção: **virada para a DIREITA**, pés na borda de baixo, fundo transparente.
  Altura no jogo = config `AlturaSprites` (padrão 1.7; o Cavaleiro tem ~1.3).
  Imagens com até 160 px de altura usam filtro Point (pixel art nítida).
- Party Dash: quadros de 64×64 por personagem; **animação `100` = parada (4), `102` = correndo (6)**.
  Ignore os arquivos `*l.png`/`*r.png`, que são peças soltas. **Todos os originais olham para a
  esquerda**, inclusive as folhas da Urara e da Rice, então `mirror=True`. As folhas da Urara e da
  Rice têm um selo "Ripped by" que é recortado.
- Extraia ZIPs baixados no scratchpad, não no projeto, e rode o Python com `-I`.

## Instalar / sincronizar (faça tudo junto ao mudar algo)
1. `./build.sh`
2. Copie `UmaCompanions.dll` (e os sprites alterados) para:
   - `<jogo>/BepInEx/plugins/UmaCompanions/` (instalação atual)
   - `~/Downloads/UmaCompanions_Instalador/arquivos/BepInEx/plugins/UmaCompanions/` (instalador)
3. Atualize `~/Downloads/UmaCompanions_Instalador/codigo_fonte/`, o `TUTORIAL.txt` e o
   `LEIAME.md` se o comportamento mudar.
4. Recrie `~/Downloads/UmaCompanions_Instalador.zip`.
- Não rode `instalar_linux.sh` sem argumento para testar: ele detecta e instala no jogo real.
  Teste com uma pasta falsa que contenha um `hollow_knight.exe` vazio.
- Não dá para testar dentro do jogo daqui: peça ao usuário para abrir e verifique o `LogOutput.log`.

## Regras do projeto
- Não baixe nem extraia arte oficial por conta própria. O usuário baixa e o agente só converte.
- O que pode ser distribuído usa os desenhos de `sprites/`.
- Os nomes das regiões em pt-BR foram traduzidos livremente e podem não bater com a localização oficial.
