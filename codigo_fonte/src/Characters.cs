using System.Collections.Generic;
using UnityEngine;

namespace UmaCompanions
{
    public static class Colors
    {
        public static readonly Color Tachyon = new Color(0.75f, 1f, 0.55f);
        public static readonly Color Urara = new Color(1f, 0.6f, 0.8f);
        public static readonly Color Cafe = new Color(0.95f, 0.82f, 0.4f);
        public static readonly Color Narrator = new Color(0.8f, 0.8f, 0.9f);
    }

    public static class Say
    {
        public static Line T(string s) { return new Line("Agnes Tachyon", Colors.Tachyon, s); }
        public static Line U(string s) { return new Line("Haru Urara", Colors.Urara, s); }
        public static Line C(string s) { return new Line("Manhattan Cafe", Colors.Cafe, s); }
        public static Line N(string s) { return new Line("", Colors.Narrator, s); }
    }

    // ---------- Companheiras ----------
    public abstract class CompanionDef
    {
        public abstract string Id { get; }
        public abstract string Name { get; }
        public abstract Color Accent { get; }
        public abstract float RunSpeed { get; }
        public abstract float Bounciness { get; }
        public abstract Dictionary<char, Color32> Palette { get; }
        public abstract string[] FrameA { get; }
        public abstract string[] FrameB { get; }
        protected abstract string[] IdleLines { get; }
        public abstract string Interact(HeroController hero);

        public virtual string IdleLine() { return IdleLines[Random.Range(0, IdleLines.Length)]; }

        // Reações (Reactions.cs)
        public virtual string[] HurtLines { get { return new[] { "Cuidado!" }; } }
        public virtual string[] LowHealthLines { get { return new[] { "Você está quase sem máscaras!" }; } }
        public virtual string[] ReviveLines { get { return new[] { "Você voltou!" }; } }
        public virtual string[] BenchLines { get { return new[] { "Que bom descansar um pouco." }; } }

        public virtual string[] VictoryLines { get { return new[] { "Vencemos!" }; } }

        // Comentário quando o jogador troca de personagem no menu de pausa
        public virtual string SwapLine(string id, string name)
        {
            if (id == "") return "Voltou a ser o Cavaleiro? Combina com você.";
            return "Agora você é a " + name + "? Que estranho...";
        }
        public static string Pick(string[] a) { return a[Random.Range(0, a.Length)]; }

        protected static Color32 Hex(string h) { return PixelArt.Hex(h); }

        protected static bool Heal(HeroController hero, int amount)
        {
            var pd = PlayerData.instance;
            if (pd == null || pd.health >= pd.maxHealth) return false;
            hero.AddHealth(Mathf.Min(amount, pd.maxHealth - pd.health));
            return true;
        }
    }

    public class HaruUrara : CompanionDef
    {
        public override string Id { get { return "urara"; } }
        public override string Name { get { return "Haru Urara"; } }
        public override Color Accent { get { return Colors.Urara; } }
        public override float RunSpeed { get { return 10.5f; } }
        public override float Bounciness { get { return 1.6f; } }

        private static readonly Dictionary<char, Color32> pal = new Dictionary<char, Color32>
        {
            {'k', Hex("#2a1f2e")}, {'P', Hex("#f7a3cf")}, {'p', Hex("#d9699f")}, {'w', Hex("#f6f6f6")},
            {'r', Hex("#e0383e")}, {'s', Hex("#ffdcc4")}, {'e', Hex("#c0307f")}, {'o', Hex("#ff9fae")},
        };
        public override Dictionary<char, Color32> Palette { get { return pal; } }

        private static readonly string[] body =
        {
            "....kk......kk....",
            "...kPpk....kpPk...",
            "...kPPpkkkkpPPk...",
            "..kPPPPPPPPPPPPk..",
            ".kPPPPPPPPPPPPPPk.",
            ".kwwwwrrwwwwrrwwk.",
            ".kPPPPPPPPPPPPPPk.",
            ".kPPsPPPPsPPPPsPk.",
            ".kPsssssssssssPPk.",
            ".kPsskksssskkssPk.",
            ".kPsskesssskessPk.",
            ".kPssssssssssssPk.",
            ".kPPsoosskssoosPk.",
            "..kPPssssssssPPk..",
            "..kPPkwwwwwwkPPk..",
            "...kkwwrwwrwwkk...",
            "....kwwwwwwwwk....",
            "PP.kswwwwwwwwsk...",
            "pPPkskwwwwwwkskk..",
            ".pPPkkrrrrrrkk....",
            "..pkkrrrrrrrrk....",
        };
        private static readonly string[] legsA = { "....kssk..kssk....", "....kwwk..kwwk....", "...krrrk.krrrk...." };
        private static readonly string[] legsB = { "...kssk....kssk...", "..kwwk......kwwk..", ".krrrk.....krrrk.." };
        public override string[] FrameA { get { return PixelArt.Concat(body, legsA); } }
        public override string[] FrameB { get { return PixelArt.Concat(body, legsB); } }

        protected override string[] IdleLines { get { return new[]
        {
            "Urara~! Esse lugar é tão escuro... mas eu não tenho medo!",
            "Vamos correr mais! Mais! MAIS!",
            "Hehe, você é pequenininho, mas é muito rápido!",
            "Eu vou ganhar uma corrida um dia, você vai ver!",
            "Será que tem cenoura em Hallownest?",
            "Quando acharmos todo mundo, vamos fazer uma festa!",
        }; } }

        public override string[] HurtLines { get { return new[] { "Ai! Cavaleirinho!", "Não deixa ele te bater!", "Força! Levanta!" }; } }
        public override string[] LowHealthLines { get { return new[] { "Cavaleirinho, você tá machucado! Fala comigo, eu te ajudo!", "Só uma máscara! Cuidado, cuidado!" }; } }
        public override string[] ReviveLines { get { return new[] { "Você voltou! A Urara sabia! Ninguém desiste nessa corrida!", "Caiu, mas levantou! Igualzinho à Urara!" }; } }
        public override string[] VictoryLines { get { return new[] { "GANHAMOS! A gente ganhou! Primeiro lugar! Urara~!", "Viu? Viu?! Ninguém segura a gente!", "Vitória! Isso merece uma cenoura gigante!" }; } }
        public override string SwapLine(string id, string name)
        {
            if (id == "") return "Cavaleirinho de novo! A Urara gosta do seu chifrinho!";
            if (id == "spe") return "Spe-chan?! Não, espera... é o cavaleirinho vestido de Spe-chan! Urara~!";
            if (id == "tachyon") return "Duas Tachyon-san?! Agora sim tudo vai explodir!";
            return "Uau! Você virou a " + name + "! Vamos apostar corrida!";
        }
        public override string[] BenchLines { get { return new[] { "Pausa pra cenoura! ...Ninguém trouxe cenoura?", "Ufa! Esse banco é duro, mas é quentinho!", "Depois daqui a gente corre mais, tá?" }; } }

        public override string Interact(HeroController hero)
        {
            int roll = Random.Range(0, 3);
            if (roll == 0)
            {
                UmaCompanionsPlugin.Speed.Give(15f, 1.35f);
                return "Vamos apostar corrida! Urara~! (Velocidade aumentada!)";
            }
            if (roll == 1 && Heal(hero, 1))
                return "Não desiste não! A gente consegue! (+1 máscara)";
            hero.AddMPCharge(33);
            return "Força, força! Eu tô torcendo por você! (+ALMA)";
        }
    }

    public class AgnesTachyon : CompanionDef
    {
        public override string Id { get { return "tachyon"; } }
        public override string Name { get { return "Agnes Tachyon"; } }
        public override Color Accent { get { return Colors.Tachyon; } }
        public override float RunSpeed { get { return 8.5f; } }
        public override float Bounciness { get { return 0.6f; } }

        private static readonly Dictionary<char, Color32> pal = new Dictionary<char, Color32>
        {
            {'k', Hex("#221a22")}, {'b', Hex("#8a5a34")}, {'B', Hex("#5e3a1e")}, {'w', Hex("#f2f2f4")},
            {'g', Hex("#c4c4d0")}, {'y', Hex("#f0c84a")}, {'s', Hex("#ffdcc4")}, {'E', Hex("#d81f3c")},
            {'n', Hex("#262033")}, {'G', Hex("#6bff8a")}, {'c', Hex("#cfeeff")},
        };
        public override Dictionary<char, Color32> Palette { get { return pal; } }

        private static readonly string[] body =
        {
            "....kk......kk....",
            "...kbBk....kBbk...",
            "...kbbBkkkkBbbk...",
            "..kbbbbbbbbbbbbk..",
            ".kbbbbBbbbbBbbbbk.",
            ".kbbbbbbbbbbbbbbk.",
            "kbbbsbbbbsbbbbsbbk",
            ".kbbsbbbbsbbbbsbk.",
            ".kbsssssssssssbbk.",
            ".kbsskksssskkssbk.",
            ".kbsskEsssskEssbk.",
            ".kbssssssssssssbk.",
            ".kbbsssssskssssbk.",
            "..kbbssssssssbbk..",
            "..kbbkwyyyywkbbk..",
            "..kwwwyykyywwwwk..",
            ".kwwgwyykyywgwwk..",
            ".kwwgwyyyyywgwwkc.",
            "kwwwgwwwwwwwgwwwGk",
            "kwwwkwwwwwwwkwwwGk",
            ".kk.kwwwwwwwk.kkk.",
        };
        private static readonly string[] legsA = { "bb..knnk..knnk....", ".bB.knnk..knnk....", "...kBBBk.kBBBk...." };
        private static readonly string[] legsB = { "bb.knnk....knnk...", ".bBknnk......knnk.", ".kBBBk......kBBBk." };
        public override string[] FrameA { get { return PixelArt.Concat(body, legsA); } }
        public override string[] FrameB { get { return PixelArt.Concat(body, legsB); } }

        protected override string[] IdleLines { get { return new[]
        {
            "Fascinante... esse inseto tem uma eficiência motora absurda.",
            "Hmm, a Infecção alaranjada... adoraria uma amostra.",
            "Ei, cobaia~ quer testar uma fórmula nova?",
            "Os limites da velocidade... preciso ver além deles!",
            "Não se preocupe, quase nenhum dos efeitos colaterais é permanente.",
        }; } }

        public override string IdleLine()
        {
            // Metade das vezes dá uma pista sobre a próxima Uma perdida
            var save = UmaCompanionsPlugin.Instance.Save;
            if (save != null && UmaCompanionsPlugin.Instance.EnableLostUmas.Value && Random.value < 0.5f)
                foreach (var u in UmaRoster.Lost)
                    if (!save.IsFound(u.Id))
                        return "Meu detector capta um sinal de Uma em " + u.RegionName + "... " + u.Hint;
            return base.IdleLine();
        }

        public override string[] HurtLines { get { return new[] { "Impacto registrado. Anotado.", "Hm! Resistência à dor: alta. Interessante.", "Cuidado com o meu espécime!" }; } }
        public override string[] LowHealthLines { get { return new[] { "Seus sinais vitais estão péssimos, cobaia. Fale comigo. AGORA.", "Uma máscara só? Não morra antes do fim do experimento." }; } }
        public override string[] ReviveLines { get { return new[] { "Fascinante! Você se recompôs de novo. Esse corpo não segue nenhuma regra.", "Morte e retorno... preciso de uma amostra dessa sua sombra." }; } }
        public override string[] VictoryLines { get { return new[] { "Espécime hostil neutralizado. Vou coletar uma amostra antes que esfrie.", "Resultado excelente! Sua eficiência de combate supera as projeções.", "Hahaha! Mais um dado para a minha tese!" }; } }
        public override string SwapLine(string id, string name)
        {
            if (id == "") return "Reversão completa. Que pena, eu gostava da aparência nova.";
            if (id == "tachyon") return "Hm. Então é assim que eu fico vista de fora. Magnífica, como esperado.";
            if (id == "cafe") return "Cafe, a Amiga vai ficar confusa. Anote: efeito colateral da Fórmula de Transferência.";
            return "Transferência de aparência para " + name + ": sucesso! Não conte a ela.";
        }
        public override string[] BenchLines { get { return new[] { "Intervalo para coleta de dados. Fique parado, cobaia.", "Esses bancos restauram as suas máscaras. Preciso desmontar um.", "Descanse. Músculos cansados correm mal." }; } }

        public override string Interact(HeroController hero)
        {
            switch (Random.Range(0, 4))
            {
                case 0:
                    UmaCompanionsPlugin.Speed.Give(20f, 1.6f);
                    return "Fórmula T-7: aceleração além do limite! Bebe logo! (Super velocidade!)";
                case 1:
                    if (Heal(hero, 2)) return "Um tônico regenerativo... funcionou! Anotado. (+2 máscaras)";
                    goto case 2;
                case 2:
                    hero.AddMPCharge(66);
                    return "Concentrado de ALMA sintética! Interessante, interessante... (+ALMA)";
                default:
                    return "Hmm... nada aconteceu? Que decepcionante. Vou anotar como 'falha'.";
            }
        }
    }

    public class ManhattanCafe : CompanionDef
    {
        public override string Id { get { return "cafe"; } }
        public override string Name { get { return "Manhattan Cafe"; } }
        public override Color Accent { get { return Colors.Cafe; } }
        public override float RunSpeed { get { return 9.5f; } }
        public override float Bounciness { get { return 0.4f; } }

        // Pixel art de reserva (usada só se não houver PNG na pasta sprites/)
        private static readonly UmaLook look = new UmaLook
        {
            Hair = "#2e2834", HairDark = "#1c1820", Eye = "#e8b830", Outfit = "#2f4a4a", OutfitShade = "#223636",
            Trim = "#e8c040", Socks = "#2a2030", Shoes = "#2a2030", LongHair = true,
            X = "#e8e8f0", Overlays = new[] { "0:8:XX", "1:9:X" }
        };
        public override Dictionary<char, Color32> Palette { get { return look.Palette(); } }
        public override string[] FrameA { get { return look.Frame(false); } }
        public override string[] FrameB { get { return look.Frame(true); } }

        protected override string[] IdleLines { get { return new[]
        {
            "...Café. Preciso de café.",
            "A Amiga está rindo de alguma coisa atrás de você.",
            "Tachyon-san, pare de anotar o que eu bebo.",
            "Este silêncio é agradável. Os mortos daqui é que sonham alto demais.",
            "Não olhe agora... mas tem alguém nos seguindo. Tudo bem. É só a Amiga.",
            "Os fantasmas deste reino são educados. Mais que certas cientistas.",
        }; } }

        public override string[] HurtLines { get { return new[] { "...!", "A Amiga não gostou disso.", "Atrás de você." }; } }
        public override string[] LowHealthLines { get { return new[] { "Sua alma está fraca. Venha cá, eu tenho café.", "A Amiga está preocupada. Eu também." }; } }
        public override string[] ReviveLines { get { return new[] { "Bem-vindo de volta. A Amiga segurou a sua mão no caminho.", "Os mortos daqui não quiseram você. Ainda bem." }; } }
        public override string[] VictoryLines { get { return new[] { "...Ele descansa agora. Os espíritos agradecem.", "A Amiga bateu palmas. Eu também.", "Vitória. Isso pede um café duplo." }; } }
        public override string SwapLine(string id, string name)
        {
            if (id == "") return "...O Cavaleiro voltou. A Amiga sente falta dos chifres.";
            if (id == "cafe") return "...Eu. Você está... me imitando? A Amiga achou engraçado.";
            if (id == "tachyon") return "Agora são duas Tachyon-san. ...Vou precisar de mais café.";
            return "...Agora você parece a " + name + ". Os espíritos não se enganam, mas eu finjo que sim.";
        }
        public override string[] BenchLines { get { return new[] { "...Hora do café.", "Este banco é calmo. Os espíritos não vêm aqui.", "A Amiga sentou do seu lado. Não se mexa." }; } }

        public override string Interact(HeroController hero)
        {
            switch (Random.Range(0, 3))
            {
                case 0:
                    if (Heal(hero, 2)) return "Café bem forte, com grãos dos Ermos Fúngicos. Não pergunte. (+2 máscaras)";
                    goto case 1;
                case 1:
                    hero.AddMPCharge(66);
                    return "A Amiga trouxe isto para você. Almas... aqui ela encontra muitas. (+ALMA)";
                default:
                    UmaCompanionsPlugin.Speed.Give(18f, 1.45f);
                    return "A Amiga quer apostar corrida. ...Eu também. (Velocidade aumentada!)";
            }
        }
    }

    // ---------- Umamusume perdidas em Hallownest ----------
    public class LostUma
    {
        public string Id, Name, Region, RegionName, Hint;
        public Color Color;
        public UmaLook Look;
        public Line[] Meet;
        public string[] Camp;

        public Line S(string s) { return new Line(Name, Color, s); }
    }

    public static class UmaRoster
    {
        public static readonly List<LostUma> Lost = Build();

        private static LostUma U(string id, string name, Color color, string region, string regionName, string hint, UmaLook look)
        {
            return new LostUma { Id = id, Name = name, Color = color, Region = region, RegionName = regionName, Hint = hint, Look = look };
        }

        private static List<LostUma> Build()
        {
            var list = new List<LostUma>();
            LostUma u;

            u = U("spe", "Special Week", new Color(0.8f, 0.7f, 1f), "Crossroads_", "Encruzilhada Esquecida",
                  "logo abaixo do poço da vila.",
                  new UmaLook { Hair = "#4a2b1d", HairDark = "#2f1b12", Eye = "#8a63d2", Outfit = "#7a5bc0", OutfitShade = "#5d4598", Trim = "#f4f4f4",
                                Overlays = new[] { "4:7:ww", "5:7:ww", "6:8:w", "7:8:w" } });
            u.Meet = new[]
            {
                u.S("Ah! Um insetinho de capa! Você... você também se perdeu?"),
                u.S("Eu sou a Special Week! Eu tava treinando com a Suzuka-san quando o céu rachou... e eu caí aqui. Que lugar silencioso..."),
                Say.T("Special Week. Primeiro sinal confirmado. Ótimo, ótimo."),
                u.S("Tachyon-san?! Urara-chan?! Foi você que fez isso, né? NÉ?!"),
                Say.U("Speeee-chan! A gente vai achar todo mundo! O cavaleirinho tá ajudando!"),
                u.S("Eu prometi pra minha mãe que ia ser a melhor Umamusume do Japão... acho que Hallownest conta como bônus! Vou esperar vocês em Dirtmouth!"),
            };
            u.Camp = new[] { "Aqui em cima pelo menos venta um pouquinho. Lembra os campos de Hokkaido.",
                             "Será que a vendedora de mapas aceita cenoura como pagamento?",
                             "Quando todas voltarem, vamos fazer um treino em grupo!" };
            list.Add(u);

            u = U("suzuka", "Silence Suzuka", new Color(0.55f, 0.9f, 0.6f), "Fungus1_", "Caminho Verde",
                  "um lugar verde e tranquilo. Ela gostaria de lá.",
                  new UmaLook { Hair = "#e0703a", HairDark = "#b0502a", Eye = "#3fa36b", Outfit = "#3f9d63", OutfitShade = "#2f7a4c", Trim = "#f4f4f4",
                                LongHair = true, X = "#3fa36b", Overlays = new[] { "1:4:XX", "1:12:XX" } });
            u.Meet = new[]
            {
                u.S("...Ah. Desculpa, eu não te vi. Eu estava só... correndo."),
                u.S("Silence Suzuka. Aqui é tudo verde e quieto. Ninguém na minha frente. É bonito."),
                u.S("Mas... a Spe-chan deve estar preocupada. Ela está bem?"),
                Say.T("Perfeitamente bem, e esperando em Dirtmouth. Embora a sua capacidade de correr sozinha num reino infestado seja... digna de estudo."),
                u.S("Eu vou. Mas me deixa dar mais uma volta nesse caminho... só mais uma."),
            };
            u.Camp = new[] { "Correr na frente é o que me deixa em paz.",
                             "O vento lá embaixo sopra diferente... como se viesse de muito longe.",
                             "A Spe-chan comeu três pratos de... aquilo. Eu não perguntei o que era." };
            list.Add(u);

            u = U("oguri", "Oguri Cap", new Color(0.75f, 0.85f, 1f), "Fungus2_", "Ermos Fúngicos",
                  "onde os cogumelos falam. Ela deve estar com fome.",
                  new UmaLook { Hair = "#dcdce6", HairDark = "#a9a9bb", Eye = "#4a78d0", Outfit = "#2f4f9a", OutfitShade = "#223a78", Trim = "#f4f4f4",
                                LongHair = true, Overlays = new[] { "17:16:w", "18:16:k" } });
            u.Meet = new[]
            {
                u.S("...Você tem comida?"),
                u.S("Eu sou a Oguri Cap. Estou aqui há três dias... acho. Os cogumelos daqui falam. Eu não comi nenhum. Porque eles falam."),
                Say.U("Oguri-saaan! Você tá bem?!"),
                u.S("Estou com fome. Mas estou bem. Corri por essas cavernas todas procurando uma cantina."),
                Say.T("A Infecção não parece afetar quem está suficientemente... focada em outra coisa. Hipótese: a fome como antídoto. Preciso de mais dados."),
                u.S("Dirtmouth tem comida? ...Vou lá ver."),
            };
            u.Camp = new[] { "O comerciante não vende comida. Só bugigangas. Estou decepcionada.",
                             "Se a gente ganhar uma corrida aqui, será que o prêmio é comida?",
                             "Estou guardando forças. E fome." };
            list.Add(u);

            u = U("teio", "Tokai Teio", new Color(0.55f, 0.75f, 1f), "Ruins1_", "Cidade das Lágrimas",
                  "uma cidade onde chove sem parar.",
                  new UmaLook { Hair = "#6b3f22", HairDark = "#4a2a16", Eye = "#3a7ad8", Outfit = "#f4f4f4", OutfitShade = "#cfd4e6", Trim = "#3a5fc8",
                                Socks = "#f4f4f4", Shoes = "#3a5fc8",
                                Overlays = new[] { "5:7:w", "6:7:ww", "4:0:kk", "5:0:kHk", "6:0:kHH", "7:0:kHH", "8:0:kH", "9:0:k" } });
            u.Meet = new[]
            {
                u.S("Hehe~ Chegou público! Olha só o meu Teio Step na chuva!"),
                u.S("Sou a Tokai Teio, a futura Umamusume invicta! Essa cidade chora o tempo todo, mas eu não vou chorar junto, não!"),
                u.S("A Kaichou diria que uma líder não abandona o seu posto... mas a Kaichou não tá aqui, então eu tô liberada!"),
                Say.T("Teio. Seus tendões aguentam essa umidade? Posso preparar uma fórmula."),
                u.S("Nem pensar, Tachyon! Da última vez eu fiquei brilhando por uma semana!"),
                u.S("Tá bom, tá bom. Te vejo em Dirtmouth, pequeno! Aposto que chego antes!"),
            };
            u.Camp = new[] { "Teio Step! Teio Step! ...Esse chão é muito duro pra dançar.",
                             "Um dia eu vou ser invencível. Igual a você! ...Você é invencível, né?",
                             "Você não fala nada? Que bom, então eu falo por nós dois!" };
            list.Add(u);

            u = U("mcqueen", "Mejiro McQueen", new Color(0.8f, 0.7f, 0.95f), "Fungus3_", "Jardins da Rainha e Cânion da Névoa",
                  "um jardim nobre, ou perto dele.",
                  new UmaLook { Hair = "#b9a2d6", HairDark = "#8e78b0", Eye = "#7a4fb0", Outfit = "#2a2433", OutfitShade = "#1a1622", Trim = "#f4f4f4",
                                Socks = "#2a2433", Shoes = "#1a1622", LongHair = true, Overlays = new[] { "5:2:wwwwwwwwwwwwww" } });
            u.Meet = new[]
            {
                u.S("Ora. Um visitante. Perdoe a minha aparência, eu não esperava receber ninguém aqui."),
                u.S("Mejiro McQueen, da família Mejiro. Quando caí, achei que fosse um pesadelo... mas este reino tem certa elegância."),
                u.S("Infelizmente, não há nenhuma confeitaria. Nem um bolinho sequer. Isto é... é... uma tragédia."),
                Say.T("McQueen, eu tenho um doce aqui. Ele altera a percepção do tempo, mas é doce."),
                u.S("...Eu recuso. Com elegância. E com muita vontade de aceitar."),
                u.S("Irei até Dirtmouth. Uma Mejiro sempre cumpre a sua palavra."),
            };
            u.Camp = new[] { "Não estou com fome. Uma dama não sente fome. ...Tem doce?",
                             "A Gold Ship passou por aqui gritando. Não comentarei.",
                             "Esses insetos têm um senso de honra admirável. Eu aprovo." };
            list.Add(u);

            u = U("golshi", "Gold Ship", new Color(1f, 0.55f, 0.5f), "Deepnest_", "Ninho Profundo",
                  "um ninho escuro cheio de aranhas. Claro que é ela.",
                  new UmaLook { Hair = "#c9cfd8", HairDark = "#9aa2b0", Eye = "#d4324a", Outfit = "#c8323c", OutfitShade = "#9a2430", Trim = "#f4f4f4",
                                LongHair = true, X = "#c8323c", Y = "#f0c84a",
                                Overlays = new[] { "1:6:kXXXXk", "2:5:kXXYYXXk", "3:4:kXXXXXXXXk" } });
            u.Meet = new[]
            {
                u.S("OOOOOI! Você também veio pescar aqui?!"),
                u.S("Gold Ship, a lenda! Eu não caí aqui. Eu VIM aqui. De propósito. Provavelmente."),
                u.S("Esse ninho é escuro, cheio de aranha e tem um bonde abandonado! Lugar perfeito pra abrir uma barraca de yakisoba!"),
                Say.U("Golshi-chan, vamos embora... tem uns bichos de muitas pernas olhando pra gente..."),
                u.S("Eles são meus fãs! Tá bom, tá bom, eu vou com vocês. Mas eu levo essa pedra. Ela é minha amiga agora."),
                Say.T("Nem eu consigo prever o comportamento dela. É por isso que eu gosto."),
                Say.C("...A Amiga se recusa a chegar perto dela."),
            };
            u.Camp = new[] { "Vendi três pedras pro comerciante. Ele não pagou. Ainda.",
                             "Se eu der um drop kick bem forte no chão, será que abre um portal de volta?",
                             "Treino de largada! Quando eu disser 'já', você corre. ...Ainda não." };
            list.Add(u);

            u = U("rice", "Rice Shower", new Color(0.7f, 0.6f, 1f), "RestingGrounds_", "Campos de Repouso",
                  "onde os mortos descansam e os sonhos são mais fortes.",
                  new UmaLook { Hair = "#45344a", HairDark = "#2c2130", Eye = "#8a4fd0", Outfit = "#2b3a7a", OutfitShade = "#1e2a5a", Trim = "#c8323c",
                                Socks = "#1e1a24", Shoes = "#1e1a24", LongHair = true, X = "#2b3a7a", Y = "#d0304a",
                                Overlays = new[] { "2:3:kXXXXXXXXXXXk", "3:1:kXXXXXXXXXXXXXXk", "2:12:YY", "9:11:HHH", "10:11:HHH" } });
            u.Meet = new[]
            {
                u.S("Ah... d-desculpa! A Rice não queria assustar ninguém..."),
                u.S("Rice Shower... a Rice dá azar, sabe? Talvez por isso eu tenha caído no lugar onde os mortos descansam..."),
                u.S("Mas uma senhora mariposa muito gentil disse que os sonhos aqui às vezes são felizes. Ela me deu chá."),
                Say.U("A Rice-chan não dá azar! A Rice-chan é a flor azul mais bonita!"),
                Say.T("Estatisticamente, você é uma das Umas mais resilientes que conheço. Isso não é azar. É um dado."),
                Say.C("Os espíritos daqui são calmos, Rice-san. A Amiga gosta deste lugar... e de você."),
                u.S("...Obrigada. A Rice vai tentar ser a flor que traz felicidade. A Rice vai até Dirtmouth."),
            };
            u.Camp = new[] { "A Rice gosta daqui. As pessoas são quietas, mas gentis.",
                             "A Rice viu uma luz estranha nos sonhos... dourada. Ela canta. A Rice não gostou.",
                             "Se a Rice correr bem, talvez alguém daqui sorria." };
            list.Add(u);

            u = U("kitasan", "Kitasan Black", new Color(1f, 0.5f, 0.45f), "Mines_", "Pico de Cristal",
                  "uma montanha que brilha e ecoa. Ouço... cantoria?",
                  new UmaLook { Hair = "#3d3346", HairDark = "#271f2e", Eye = "#c83a3a", Outfit = "#1f1a24", OutfitShade = "#14111a", Trim = "#d83a3a",
                                X = "#d83a3a", Overlays = new[] { "3:10:XXX", "4:11:X" } });
            u.Meet = new[]
            {
                u.S("(cantando) Lá no alto do pico de cristal~! ...Oh! Um ouvinte!"),
                u.S("Eu sou a Kitasan Black! Essa caverna tem um eco ótimo, então eu tô ensaiando enka pros mineiros!"),
                u.S("Bom... eles não respondem muito. Só ficam batendo picareta. Mas eu sinto que eles gostam!"),
                Say.T("Esses mineiros estão infectados, Kitasan. Eles batem a picareta em qualquer coisa. Inclusive em você."),
                u.S("Ah! Então era por isso que eles corriam atrás de mim! Ainda bem que eu sou rápida! Hahaha!"),
                u.S("Vamos! Festa de reencontro em Dirtmouth! E eu canto!"),
            };
            u.Camp = new[] { "(cantarolando) Tracen no~... ainda não terminei a letra.",
                             "Fazer todo mundo sorrir também é treino!",
                             "O Cavaleiro é baixinho, mas tem coragem de gigante!" };
            list.Add(u);

            return list;
        }
    }
}
