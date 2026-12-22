# Uma Companions

Mod de **Hollow Knight** que traz as Umamusume para Hallownest. Haru Urara, Agnes Tachyon e Manhattan Cafe acompanham o Cavaleiro, e outras oito estão perdidas pelo reino, esperando você encontrá-las.

Versão 2.1.0 · BepInEx 5.4.23.6 (já incluído) · textos em português (pt-BR)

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

## Configuração

Depois de abrir o jogo uma vez, edite `BepInEx/config/com.umacompanions.hollowknight.cfg` e reinicie o jogo:

| Opção | Padrão | O que faz |
|---|---|---|
| `AgnesTachyon`, `HaruUrara`, `ManhattanCafe` | `true` | Mostra cada companheira |
| `UmasPerdidas` | `true` | Espalha as outras Umas por Hallownest |
| `CooldownConversa` | `45` | Segundos entre os efeitos de cada companheira |
| `AlturaSprites` | `1.7` | Altura das personagens (o Cavaleiro tem cerca de 1.3) |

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