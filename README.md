# Uma Companions

Mod de **Hollow Knight** que traz as Umamusume para Hallownest. Haru Urara, Agnes Tachyon e Manhattan Cafe acompanham o Cavaleiro, e outras oito estão perdidas pelo reino, esperando você encontrá-las.

Versão 2.3.0 · BepInEx 5.4.23.6 (já incluído) · textos em português (pt-BR)

## Requisitos

- Hollow Knight da Steam na versão atual (Unity 6, de 2025 em diante).
- No Linux e no Steam Deck, a versão Windows do jogo, rodando pelo Proton. A versão nativa de Linux não serve.

A Modding API, o Scarab e o Lumafly são da versão antiga do jogo (1.5.78) e não funcionam com esta.

## Instalação

### Linux / Steam Deck

1. Nesta pasta, rode:

   ```bash
   chmod +x instalar_linux.sh
   ./instalar_linux.sh
   ```

   O script procura o jogo nas bibliotecas da Steam. Se não achar, informe a pasta:

   ```bash
   ./instalar_linux.sh "/caminho/para/steamapps/common/Hollow Knight"
   ```

2. **Obrigatório:** na Steam, abra Hollow Knight → Propriedades → Geral → Opções de inicialização e cole:

   ```
   WINEDLLOVERRIDES="winhttp=n,b" %command%
   ```

   Sem isso, o Proton ignora o BepInEx e o mod não carrega.

### Windows

Clique duas vezes em `instalar_windows.bat`. Se o jogo não estiver na pasta padrão da Steam, o instalador pede o caminho. Não é preciso mudar as opções de inicialização.

### Conferir se funcionou

Abra o jogo e procure esta mensagem em `<pasta do jogo>/BepInEx/LogOutput.log`:

```
Uma Companions carregado! Urara~!
```

Ao carregar um save pela primeira vez com o mod, o prólogo começa em cerca de 2 segundos.

## Como jogar

Aperte **Cima** perto de uma personagem para conversar e avançar o diálogo.

**Companheiras.** Elas seguem você. Quando não têm história para contar, dão um efeito, com recarga de 45 s:

| Companheira | Efeitos possíveis |
|---|---|
| Haru Urara | +35% de velocidade por 15 s, +1 máscara ou ALMA |
| Agnes Tachyon | +60% de velocidade por 20 s, +2 máscaras, ALMA... ou um experimento que falha |
| Manhattan Cafe | +45% de velocidade por 18 s, +2 máscaras ou ALMA |

O tempo da velocidade só corre enquanto você controla o Cavaleiro: não gasta em cutscenes, diálogos ou trocas de sala.

Perto de um banco, porta ou NPC do jogo, o Cima é do jogo: as Umas só respondem quando não há uma dessas setas por perto.

**O que mais elas fazem:**

- Reagem quando você leva dano, avisam quando sobra uma máscara e comemoram quando você volta depois de morrer.
- No banco, sentam com você, puxam conversa e acabam cochilando ("Zzz...").
- Comemoram quando você derrota um chefe.
- A Tachyon avisa quando você entra na região de uma Uma que ainda não foi encontrada.
- Pulam e caem para acompanhar você em plataformas, sem atravessar paredes.

**Menu de pausa.** Além do "Jogar como", mostra quantas Umas você encontrou e em que região estão as que faltam.

**Umas perdidas.** Cada uma aparece na primeira sala que você visitar na região dela. Encontrá-la rende 100 Geo e ALMA, e depois ela vai para o acampamento em Dirtmouth.

<details>
<summary>Onde está cada uma (spoiler)</summary>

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

Com as oito encontradas, o epílogo dá +15% de velocidade permanente e 500 Geo.

</details>

## Jogar como uma Uma

Pause o jogo. No canto superior direito aparece o painel **Uma Companions - Jogar como**: clique em `<` ou `>` para trocar entre o Cavaleiro e Agnes Tachyon, Manhattan Cafe, Special Week, Silence Suzuka, Tokai Teio, Mejiro McQueen, Oguri Cap, Gold Ship e Kitasan Black. O painel usa o mouse. A escolha fica guardada em cada save: um save em que você nunca escolheu uma Uma começa com o Cavaleiro, e as Umas de um save não passam para outro.

A Tachyon e a Cafe estão liberadas desde o começo. As outras aparecem na lista depois que você as encontra naquele save (se as Umas perdidas estiverem desligadas, todas ficam liberadas). O bônus de velocidade da Uma se soma ao buff das companheiras e à Bênção.

Cada Uma tem uma habilidade própria (aparece no painel do menu de pausa). As velocidades são com `BonusVelocidade = 20`:

| Uma | Velocidade | Habilidade |
|---|---|---|
| Silence Suzuka | +40% → +60% | **Fuga Silenciosa**: a mais rápida; chega ao máximo após 4 s correndo sem parar |
| Gold Ship | +20% | **Imprevisível**: a cada 12 a 25 s, dispara (×1,6 por 5 s) ou inverte os controles por 3 s |
| Special Week | +20% | **Arrancada Final**: +50% com 2 máscaras ou menos |
| Tokai Teio | +25% | **Teio Step**: impulso do pulo 10% maior, recarga do dash 30% menor |
| Mejiro McQueen | +10% → +35% | **Fôlego dos Mejiro**: embala em 10 s de corrida e ganha 11 de ALMA a cada 8 s correndo |
| Oguri Cap | +15% | **Apetite Monstruoso**: concentrar cura 1 máscara extra |
| Kitasan Black | +25% | **Corpo Resistente**: recupera 1 máscara depois de um golpe (recarga de 60 s) |
| Agnes Tachyon | +25% | **Velocidade Superluminal**: dash 25% mais veloz, recarga 20% menor |
| Manhattan Cafe | +15% | **A Amiga**: 11 de ALMA a cada 12 s |

A velocidade total, com todos os bônus somados, é limitada a 2,4× a do Cavaleiro.

Fora isso, os golpes, a vida e os poderes continuam sendo os do Cavaleiro. As animações seguem o que o Cavaleiro está fazendo (correr, pular, pulo duplo, dash, ataques para os lados, para cima e para baixo, parede, magia, concentrar, dano, morte, banco). Parada por alguns segundos, a Uma faz uma pose de espera; ao encontrar uma Uma perdida ou vencer um chefe, ela comemora. Quando você troca de personagem, as companheiras comentam. Se você escolher a Tachyon ou a Cafe, ela sai do grupo de companheiras enquanto você a controla. A Haru Urara e a Rice Shower não estão na lista porque os sprites delas no Party Dash só têm corrida.

## Configuração

Depois de abrir o jogo uma vez, edite `BepInEx/config/com.umacompanions.hollowknight.cfg` e reinicie o jogo:

| Opção | Padrão | O que faz |
|---|---|---|
| `AgnesTachyon`, `HaruUrara`, `ManhattanCafe` | `true` | Mostra cada companheira |
| `UmasPerdidas` | `true` | Espalha as outras Umas por Hallownest |
| `CooldownConversa` | `45` | Segundos entre os efeitos de cada companheira |
| `AlturaSprites` | `1.7` | Altura das personagens (o Cavaleiro tem cerca de 1.3) |
| `Altura` (seção `JogarComo`) | `1.6` | Altura da Uma controlada |
| `ModoDebug` (seção `Debug`) | `false` | Painel de debug no menu de pausa: teleporte até cada Uma perdida e até o acampamento |
| `LiberarTodas` (seção `Debug`) | `false` | Com o debug ligado, libera todas no "Jogar como" sem encontrá-las (também dá para marcar no painel) |
| `BonusVelocidade` | `20` | Velocidade de corrida extra (%) jogando com uma Uma, ajustada para cada uma; `0` desliga |
| `Habilidades` (seção `JogarComo`) | `true` | Habilidade própria de cada Uma; `false` deixa todas iguais |
| `GoldShipInverteControles` | `true` | `false`: a Gold Ship só dispara, sem inverter os controles |

O progresso do mod fica em `BepInEx/config/UmaCompanions/slot<N>.txt`, um arquivo por slot. Apague o arquivo para recomeçar a história naquele slot.

## Trocar os sprites

Os PNGs ficam em `BepInEx/plugins/UmaCompanions/sprites/`, dentro da pasta do jogo. Para usar os desenhos originais do mod, apague os que estão lá e copie os de `sprites_alternativos/`.

O formato e os nomes dos arquivos estão no [TUTORIAL.txt](TUTORIAL.txt).

## Problemas comuns

| Problema | O que verificar |
|---|---|
| `LogOutput.log` não existe | No Linux, a opção de inicialização. Em qualquer sistema, se `winhttp.dll` está ao lado de `hollow_knight.exe`. |
| O log existe, mas sem a mensagem do mod | Se `UmaCompanions.dll` está em `BepInEx/plugins/UmaCompanions/`. |
| Uma personagem apareceu em um lugar ruim | Apague a linha `spot_<id>=` do `slot<N>.txt` e entre de novo em uma sala da região. |

## Desinstalar

> **Atenção:** estes passos removem a pasta `BepInEx/` inteira, incluindo outros mods instalados nela e o progresso do Uma Companions. Para remover só este mod, apague apenas `BepInEx/plugins/UmaCompanions/`.

- **Linux:** rode `./desinstalar_linux.sh "/caminho/para/Hollow Knight"` e apague a opção de inicialização na Steam.
- **Windows:** apague `BepInEx/`, `winhttp.dll`, `doorstop_config.ini` e `changelog.txt` da pasta do jogo.

Os saves do Hollow Knight não são afetados.

## Desenvolvimento

| Pasta | Conteúdo |
|---|---|
| `arquivos/` | O que é copiado para a pasta do jogo: BepInEx, mod e sprites |
| `codigo_fonte/` | Código C#, scripts de arte e `build.sh` |
| `sprites_alternativos/` | Desenhos originais do mod |
| `sprites_oficiais/` | Arquivos do Party Dash usados na conversão dos sprites |

Para compilar no Linux, você precisa do Wine com wine-mono e do jogo com o BepInEx instalado:

```bash
cd codigo_fonte
GAME="/caminho/para/Hollow Knight" ./build.sh
```

O resultado é `codigo_fonte/UmaCompanions.dll`. A arquitetura e as convenções do código estão em [codigo_fonte/AGENTS.md](codigo_fonte/AGENTS.md).

## Créditos e direitos

- **Personagens:** Umamusume: Pretty Derby © Cygames. Este é um fan-mod sem fins lucrativos.
- **Carregador:** [BepInEx 5](https://github.com/BepInEx/BepInEx), licença LGPL-2.1.
- **Sprites padrão:** extraídos de *Umamusume: Pretty Derby – Party Dash* (© Cygames)

Cygames por favor não me processa.