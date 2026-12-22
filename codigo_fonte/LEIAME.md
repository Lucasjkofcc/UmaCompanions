# Uma Companions 2.3 (mod de Hollow Knight)

## História
Um experimento da **Agnes Tachyon** (a "Fórmula Superluminal") rasgou o tecido entre os mundos.
Ela, a **Manhattan Cafe** e a **Haru Urara** caem em Hallownest ao lado do Cavaleiro, e outras oito Umamusume
foram espalhadas pelas profundezas do reino. Cada uma caiu onde sua alma "ressoou" mais forte.
Encontre todas, mande-as para Dirtmouth e ajude a Tachyon a calibrar a Fórmula de Retorno.

## Companheiras
- Urara, Tachyon e Cafe seguem o Cavaleiro. Aperte **Cima** perto delas:
  - se tiverem algo da história para contar, contam (diário de laboratório / memórias da Urara);
  - senão, dão um efeito: velocidade, máscaras ou ALMA (recarga de 45 s).
- A Tachyon às vezes dá pistas de onde está a próxima Uma perdida e avisa quando você entra na região de uma.
- Reações (`Reactions.cs`): dano, vida baixa, volta depois de morrer, banco (sentam e cochilam), chefe derrotado.
- Perto de uma seta de interação do jogo (`PromptMarker`) ou de um banco, o Cima fica com o jogo.

## Jogar como uma Uma
- No menu de pausa, o painel **Jogar como** (canto superior direito, com o mouse) troca o visual do
  Cavaleiro por uma das 9 Umas jogáveis do Party Dash (Tachyon e Cafe livres; as outras depois de encontradas),
  com bônus de velocidade (`[JogarComo] BonusVelocidade`) e uma habilidade própria (`src/Traits.cs`, `[JogarComo] Habilidades`). A escolha é guardada por slot (`playas=` no `slot<N>.txt`).
- Os quadros ficam em `sprites/player/<id>/<estado><n>.png`, gerados por
  `python3 -I art/import_player.py <zips_extraidos> <pasta_sprites>`.

## Umas perdidas (região → personagem)
| Região | Uma |
|---|---|
| Encruzilhada Esquecida | Special Week |
| Caminho Verde | Silence Suzuka |
| Ermos Fúngicos | Oguri Cap |
| Cidade das Lágrimas | Tokai Teio |
| Cânion da Névoa / Jardins da Rainha | Mejiro McQueen |
| Ninho Profundo | Gold Ship |
| Campos de Repouso | Rice Shower |
| Pico de Cristal | Kitasan Black |

Cada uma aparece perto de onde você entra na **primeira sala da região que visitar**
(depois disso, fica sempre no mesmo lugar). Fale com ela (**Cima**) para ouvir a história:
+100 Geo e ALMA. Depois ela vai para o **acampamento em Dirtmouth**, onde dá para conversar.

## Lore
- Prólogo: quando você carrega o save pela primeira vez com o mod.
- Diário de Laboratório da Tachyon: com 1, 3, 5 e 7 Umas encontradas.
- Memórias da Urara: com 2 e 6 Umas encontradas.
- Conversas da Cafe (os espíritos e a "Amiga"): com 2 e 4 Umas encontradas.
- Chegada da Cafe: cena própria para saves que já tinham visto o prólogo.
- Epílogo com as 8: **Bênção da Pista** (+15% de velocidade de corrida permanente) e +500 Geo.

O progresso é salvo por slot em `BepInEx/config/UmaCompanions/slot<N>.txt`.

## Instalação
1. BepInEx 5.4.23.x (win_x64) na pasta do jogo.
2. `UmaCompanions.dll` em `BepInEx/plugins/UmaCompanions/`.
3. Steam → Hollow Knight → Propriedades → Opções de inicialização:
   `WINEDLLOVERRIDES="winhttp=n,b" %command%`

## Sprites (imagens das personagens)
O mod carrega PNGs de `BepInEx/plugins/UmaCompanions/sprites/`:
- `<id>_idle1.png`, `<id>_idle2.png`… (parada) e `<id>_run1.png`, `<id>_run2.png`… (correndo), com quantos quadros houver, ou
- `<id>_idle.png` como quadro único de parada, ou
- só `<id>.png`, usado para todos os quadros.

IDs: `urara`, `tachyon`, `cafe`, `spe`, `suzuka`, `oguri`, `teio`, `mcqueen`, `golshi`, `rice`, `kitasan`.
A imagem deve ter fundo transparente, com a personagem de pé e os pés na borda de baixo.
A altura no jogo é ajustada por `AlturaSprites` na configuração.
Se não houver PNG, o mod usa a pixel art embutida.
Imagens com até 160 px de altura são tratadas como pixel art e ficam nítidas, sem borrar.
Os desenhos padrão são gerados por `art/draw_umas.py` (pycairo), e ficam em `sprites/`.
Os sprites do Party Dash, baixados por você, são convertidos por `art/import_partydash.py`
e ficam em `sprites_partydash/`. São só para uso pessoal: não distribua o mod com eles.

## Configuração
`BepInEx/config/com.umacompanions.hollowknight.cfg`: ligar ou desligar cada companheira,
ligar ou desligar as Umas perdidas e mudar a recarga.

## Compilar
`./build.sh`: usa o `csc.exe` do wine-mono e as DLLs do jogo/BepInEx (código em `src/`).

## Desinstalar
Apague `BepInEx/`, `winhttp.dll`, `doorstop_config.ini` e `changelog.txt` da pasta do jogo.
