using System.Collections.Generic;
using UnityEngine;

namespace UmaCompanions
{
    // Lore: prólogo, diário de laboratório da Tachyon, memórias da Urara e epílogo.
    public static class Story
    {
        private class Entry
        {
            public string Key;
            public string Owner;   // "tachyon", "urara" ou "cafe"
            public int NeedFound;
            public Line[] Lines;
            public System.Action OnRead;
        }

        private static readonly List<Entry> entries = new List<Entry>
        {
            new Entry { Key = "t1", Owner = "tachyon", NeedFound = 1, Lines = new[]
            {
                Say.N("Tachyon abre um caderninho manchado de algo verde e fluorescente."),
                Say.T("Diário de Laboratório, nº 1. A Special Week confirma a hipótese: a queda nos espalhou por regiões diferentes."),
                Say.T("Cada uma caiu onde a sua alma 'ressoou' mais forte. A Spe foi parar numa encruzilhada... combina com alguém que ainda está escolhendo o próprio caminho."),
                Say.T("Lembre-se, cobaia: toda Umamusume herda o nome e a alma de um corredor de outro mundo. Este reino é feito de almas. Não é coincidência estarmos aqui."),
            }},
            new Entry { Key = "u1", Owner = "urara", NeedFound = 2, Lines = new[]
            {
                Say.U("Sabe, cavaleirinho... a Urara nunca ganhou uma corrida. Nenhuma!"),
                Say.U("Mas a Urara sempre termina. Sempre! Mesmo em último lugar, a Urara cruza a linha de chegada sorrindo."),
                Say.U("Você também nunca desiste, né? Mesmo caindo, mesmo se machucando. A gente é parecido!"),
                Say.U("Então vamos terminar essa corrida juntos! Até a linha de chegada! Urara~!"),
            }},
            new Entry { Key = "c1", Owner = "cafe", NeedFound = 2, Lines = new[]
            {
                Say.C("...Você também consegue senti-los, não é? Os espíritos deste reino."),
                Say.C("A 'Amiga' está agitada desde que chegamos. Ela diz que aqui há milhares de almas que não conseguiram descansar."),
                Say.C("Muitos insetos morreram sonhando. Alguns ainda estão presos nesse sonho... e ele não é deles."),
                Say.C("Não se preocupe. A Amiga gostou de você. Ela não costuma gostar de ninguém."),
            }},
            new Entry { Key = "t2", Owner = "tachyon", NeedFound = 3, Lines = new[]
            {
                Say.T("Diário de Laboratório, nº 2. As inscrições deste reino falam de um Rei Pálido... e de uma Luz que foi esquecida."),
                Say.T("A tal Infecção não é uma doença comum. É um sonho. Um sonho que se recusa a acabar e entra na mente de quem dorme."),
                Say.T("Hipótese perturbadora: a mesma ressonância de alma que nos trouxe pode nos tornar suscetíveis a ela."),
                Say.T("Conclusão: precisamos ser rápidas. Felizmente, rapidez é a nossa especialidade."),
            }},
            new Entry { Key = "c2", Owner = "cafe", NeedFound = 4, Lines = new[]
            {
                Say.C("A Amiga corre na minha frente desde que eu me conheço por gente. Eu nunca consegui alcançá-la."),
                Say.C("Aqui, pela primeira vez... às vezes ela olha para trás. Como se esperasse alguém."),
                Say.C("Acho que ela espera você, Cavaleiro. Ou algo que está dentro de você. Ou algo que falta."),
                Say.C("...Vou preparar um café. Para três. Ela também bebe, sabia?"),
            }},
            new Entry { Key = "t3", Owner = "tachyon", NeedFound = 5, Lines = new[]
            {
                Say.T("Diário de Laboratório, nº 3. Sobre o espécime que chamo de 'cobaia'."),
                Say.T("Não tem rosto. Não tem voz. Os insetos daqui chamam seres como ele de 'Recipientes'. Vazios, feitos para conter algo."),
                Say.T("E, mesmo assim, ele corre ao nosso lado. Para quando a Urara tropeça. Espera quando eu me distraio com uma amostra."),
                Say.T("Não consigo decidir se isso é trágico ou lindo. Anotei as duas coisas."),
            }},
            new Entry { Key = "u2", Owner = "urara", NeedFound = 6, Lines = new[]
            {
                Say.U("Cavaleirinho... a Rice-chan disse que tem uma luz dourada que canta nos sonhos."),
                Say.U("A Urara também ouviu. Ela diz: 'venha, descanse, esqueça tudo'."),
                Say.U("Mas a Urara não quer esquecer ninguém! Nem a Tracen, nem as amigas, nem você!"),
                Say.U("Se essa luz tentar te pegar, a Urara grita bem alto pra você acordar, tá? Prometo!"),
            }},
            new Entry { Key = "t4", Owner = "tachyon", NeedFound = 7, Lines = new[]
            {
                Say.T("Diário de Laboratório, nº 4. Calibração da Fórmula de Retorno: 87%."),
                Say.T("A Urara perguntou se podemos levar o Cavaleiro conosco. Respondi que isso não é científico."),
                Say.T("Ela chorou. Depois a Special Week chorou. Depois a Gold Ship chorou, mas acho que era cebola."),
                Say.T("Registro, a contragosto: a variável 'amizade' é não-desprezível. Falta só um sinal."),
            }},
            new Entry { Key = "epilogue", Owner = "tachyon", NeedFound = 8, OnRead = GiveBlessing, Lines = new[]
            {
                Say.T("Oito sinais. Oito Umamusume. Todas em Dirtmouth, comendo, cantando e, no caso da Gold Ship, cavando um buraco."),
                Say.T("A Fórmula de Retorno está pronta. Posso abrir o portal de volta para a Tracen quando eu quiser."),
                Say.U("...Mas o cavaleirinho ainda não terminou a corrida dele, né?"),
                Say.T("Exato. E um experimento não se abandona antes do resultado. Votação unânime: ficamos até você cruzar a sua linha de chegada."),
                Say.C("A Amiga também quer ficar. Ela disse que ainda não ganhou de você numa corrida."),
                Say.U("E toma, isso é de todas nós pra você! A Bênção da Pista! Agora você corre igual a uma Uma!"),
                Say.N("Você recebeu a Bênção da Pista. Sua velocidade de corrida aumentou permanentemente. (+500 Geo)"),
                Say.T("Considere-se membro honorário da Academia Tracen, cobaia. Digo... treinador."),
            }},
        };

        private static readonly Line[] prologue =
        {
            Say.N("Um estalo no ar. Cheiro de ozônio... e de cenoura. Duas figuras estranhas despencam do céu bem ao seu lado."),
            Say.T("Ora, ora... a Fórmula Superluminal funcionou. Bem demais. Acho que rompemos o tecido entre os mundos."),
            Say.U("Tachyon-saaan, onde a gente tá? Tá tudo escuro e tem um bichinho de capa olhando pra gente!"),
            Say.C("...Tachyon-san. Eu avisei que essa fórmula ia dar errado."),
            Say.T("Cafe! Você também veio! Excelente: uma testemunha confiável do meu sucesso."),
            Say.C("Sucesso... Estamos num buraco escuro cheio de insetos mortos. E a 'Amiga' está inquieta."),
            Say.T("Hm. E aquele ali: um inseto com chifres, uma agulha e nenhum rosto. Que espécime... magnífico."),
            Say.T("Pelo que medi na queda, não viemos sozinhas. Oito sinais de Umamusume se espalharam pelas profundezas deste reino."),
            Say.U("As meninas da Tracen?! Cavaleirinho, ajuda a gente a achar todo mundo? Por favoooor!"),
            Say.T("Encontre-as e mande-as para a vila da superfície. Quando todas estiverem reunidas, eu calibro a Fórmula de Retorno."),
            Say.T("Até lá... você será a minha cobaia. Digo, o nosso parceiro. Fale comigo (Cima) quando quiser uma ajudinha química~"),
        };

        // Para saves que já viram o prólogo antes da Cafe existir no mod
        private static readonly Line[] cafeArrival =
        {
            Say.N("Um segundo estalo no ar. Desta vez, cheiro de café."),
            Say.C("...Finalmente encontrei vocês. A Amiga me guiou até aqui, mas ela correu na frente, como sempre."),
            Say.T("Cafe! Então você também foi puxada pela Fórmula Superluminal! Excelente: mais um dado."),
            Say.C("Não sou um 'dado', Tachyon-san."),
            Say.U("Cafe-saaan! Agora somos três! O cavaleirinho tá ajudando a gente a achar todo mundo!"),
            Say.C("...Prazer, Cavaleiro. Eu sou Manhattan Cafe. Se precisar de ajuda, fale comigo. A Amiga também ajuda... quando quer."),
        };

        private static float prologueAt = -1f;

        public static void Tick()
        {
            var plugin = UmaCompanionsPlugin.Instance;
            var save = plugin.Save;
            if (save == null || plugin.Companions.Count == 0) return;
            Line[] scene;
            System.Action done;
            if (!save.PrologueSeen)
            {
                scene = prologue;
                done = () => { save.PrologueSeen = true; save.SetFound("story_cafe_arrival"); };
            }
            else if (plugin.Cafe != null && !save.IsFound("story_cafe_arrival"))
            {
                scene = cafeArrival;
                done = () => save.SetFound("story_cafe_arrival");
            }
            else return;
            if (DialogueUI.Instance.IsOpen || !UmaCompanionsPlugin.HeroSettled()) { prologueAt = -1f; return; }
            if (prologueAt < 0) prologueAt = Time.time + 2f;
            if (Time.time >= prologueAt)
            {
                prologueAt = -1f;
                DialogueUI.Instance.Show(scene, done);
            }
        }

        // Quem conta: a dona da entrada; se ela estiver desligada, a primeira companheira ativa.
        private static Companion Teller(string owner)
        {
            var plugin = UmaCompanionsPlugin.Instance;
            foreach (var c in plugin.Companions) if (c.Character.Id == owner && !c.Hidden) return c;
            foreach (var c in plugin.Companions) if (!c.Hidden) return c;
            return null;
        }

        private static Entry NextFor(Companion c)
        {
            var plugin = UmaCompanionsPlugin.Instance;
            var save = plugin.Save;
            if (save == null || !plugin.EnableLostUmas.Value) return null;
            int found = save.FoundCount;
            foreach (var e in entries)
            {
                if (save.IsFound("story_" + e.Key)) continue;
                if (e.NeedFound > found) return null;
                if (Teller(e.Owner) == c) return e;
            }
            return null;
        }

        public static bool CompanionHasStory(Companion c) { return NextFor(c) != null; }

        public static bool TryCompanionStory(Companion c)
        {
            var e = NextFor(c);
            if (e == null) return false;
            var save = UmaCompanionsPlugin.Instance.Save;
            DialogueUI.Instance.Show(e.Lines, () =>
            {
                if (save.IsFound("story_" + e.Key)) return;
                save.SetFound("story_" + e.Key);
                if (e.OnRead != null) e.OnRead();
            });
            return true;
        }

        private static void GiveBlessing()
        {
            var save = UmaCompanionsPlugin.Instance.Save;
            save.Blessing = true;
            var h = UmaCompanionsPlugin.Hero;
            if (h != null) h.AddGeo(500);
            DialogueUI.Instance.Toast("Bênção da Pista: +15% de velocidade permanente!", 6f);
        }
    }
}
