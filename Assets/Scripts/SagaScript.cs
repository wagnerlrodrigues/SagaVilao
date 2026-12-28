using UnityEngine;
using S = SagaStory.Speaker;

/// <summary>
/// Roteiro da narrativa: falas por gatilho (prologo, capitulos,
/// retorno do Heroi). O conceito central: o VILAO e o CHEFAO dos
/// herois — cada heroi derrotado volta mais esperto, com habilidade
/// nova anunciada em cena. Roteiro completo em Assets/Art/roteiro-narrativa.md.
/// </summary>
public static class SagaScript
{
    static SagaStory.Line L(S who, string text) { return SagaStory.L(who, text); }

    /// <summary>Habilidade que o Heroi aprende ao alcancar cada nivel.</summary>
    public static string AbilityName(int level)
    {
        switch (level)
        {
            case 2: return "Esquiva Perfeita (rola e contra-ataca)";
            case 3: return "Contra-Ataque apos Bloqueio";
            case 4: return "Combo Duplo (dois golpes seguidos)";
            case 5: return "Parry Aprimorado (janela maior)";
            case 6: return "Investida Dupla + 3a Pocao";
            case 7: return "Furia Sem Final (fase 3)";
            case 8: return "Cura Fingida (isca para o Vilao)";
            case 9: return "Invocacao de Pagina (projetil de papel)";
            case 10: return "O FINAL FELIZ (golpe assinatura)";
            default: return "Coragem de Principiante";
        }
    }

    public static void Prologue(System.Action done)
    {
        SagaStory.PlayOnce("prologo", done,
            L(S.Narrador, "Era uma vez um reino onde o Heroi sempre vencia. Sempre. Estava escrito, revisado e com capa dura."),
            L(S.Vilao, "Escrito por quem? Eu nunca assinei esse final."),
            L(S.Narrador, "Vilao! Volte para a pagina doze e perca com dignidade, como manda o roteiro!"),
            L(S.Vilao, "Hoje nao. Hoje quem segura a pena... sou eu."),
            L(S.Heroi, "Nao tema, Narrador! Eu derroto esse monstro antes do almoco. Como sempre!"),
            L(S.Vilao, "Pobre Heroi. Voce nao e o protagonista desta historia. Voce e o meu chefao... e chefao sempre volta."));
    }

    public static void ChapterIntro(int mode, System.Action done)
    {
        switch (mode)
        {
            case 1:
                SagaStory.PlayOnce("cap1_intro", done,
                    L(S.Narrador, "Capitulo um: a Vila do Comeco Feliz! Passarinhos, flores e absolutamente nenhum vilao solto."),
                    L(S.Aldeao, "O VILAO! Ele saiu do livro! Isso nao estava no capitulo um!"),
                    L(S.Guarda, "Parado em nome do final feliz! Guardas, formacao!"),
                    L(S.Vilao, "Tres guardas e um portao. Que capitulo generoso."));
                break;
            case 2:
                SagaStory.PlayOnce("cap2_intro", done,
                    L(S.Narrador, "Capitulo dois: a Floresta do Atalho. O Heroi passaria por aqui cantando. Cantando!"),
                    L(S.Guardiao, "Ninguem usa meu atalho sem pagar o pedagio: uma derrota honrosa."),
                    L(S.Vilao, "Eu nao pago pedagio. Eu reescrevo a estrada."));
                break;
            case 3:
                SagaStory.PlayOnce("cap3_intro", done,
                    L(S.Narrador, "Capitulo tres: o Torneio dos Campeoes! O trofeu ja tem o nome do Heroi gravado. Por precaucao."),
                    L(S.Campeao, "Um vilao no torneio? A plateia vai adorar... ver voce cair!"),
                    L(S.Vilao, "Entao deem a eles um espetaculo. Quatro rounds, sem intervalo."));
                break;
            case 4:
                SagaStory.PlayOnce("cap4_intro", done,
                    L(S.Narrador, "Capitulo quatro: a Biblioteca das Edicoes, onde cada final fica arquivado. Nao toque em nada!"),
                    L(S.Editora, "Silencio! E voce, Vilao, esta com a edicao errada da propria historia."),
                    L(S.Vilao, "Perfeito. Vim justamente trocar de edicao."));
                break;
            case 5:
                SagaStory.PlayOnce("cap5_intro", done,
                    L(S.Narrador, "Capitulo final: o Castelo do Ultimo Capitulo. Depois daqui, so o duelo... e o meu epilogo."),
                    L(S.Heroi, "Estou te esperando na ultima pagina, Vilao. E desta vez eu estudei voce."),
                    L(S.Vilao, "Estudou? Otimo. Chefao bom e chefao que aprende. Venha."));
                break;
            default:
                if (done != null) done();
                break;
        }
    }

    /// <summary>Outro do capitulo: o Heroi aparece e promete voltar mais esperto.</summary>
    public static void ChapterOutro(int mode, int heroLevelAfter, bool leveledUp,
        System.Action done)
    {
        string learn = leveledUp
            ? "Observei tudo, Vilao. Volto no nivel " + heroLevelAfter +
              " — e aprendi: " + AbilityName(heroLevelAfter) + "!"
            : "Observei tudo, Vilao. Da proxima vez, eu ja sei como voce luta.";
        switch (mode)
        {
            case 1:
                SagaStory.Play(done,
                    L(S.Narrador, "A vila esta em panico! Isso nao estava escrito! NADA disso estava escrito!"),
                    L(S.Heroi, "Cheguei tarde para os guardas... mas cheguei a tempo de aprender."),
                    L(S.Heroi, learn),
                    L(S.Vilao, "Aprenda, Heroi. Cada retorno seu deixa meu final mais interessante."));
                break;
            case 2:
                SagaStory.Play(done,
                    L(S.Guardiao, "O atalho... e seu. A floresta vai contar essa historia por seculos."),
                    L(S.Heroi, "Voce atravessou a floresta inteira. Eu anotei cada golpe."),
                    L(S.Heroi, learn));
                break;
            case 3:
                SagaStory.Play(done,
                    L(S.Narrador, "O Vilao e campeao do torneio?! A plateia esta de pe! Isso e um escandalo editorial!"),
                    L(S.Heroi, "Eu assisti da tribuna. Cada round me ensinou uma coisa nova."),
                    L(S.Heroi, learn));
                break;
            case 4:
                SagaStory.Play(done,
                    L(S.Editora, "Minhas edicoes... voce baguncou trezentos anos de finais felizes!"),
                    L(S.Heroi, "Li o que voce escreveu, Vilao. E li tambem o que o Narrador escondeu de mim."),
                    L(S.Heroi, learn),
                    L(S.Narrador, "Heroi! Nao leia as notas de rodape!"));
                break;
            case 5:
                SagaStory.Play(done,
                    L(S.Narrador, "A guarda final caiu. Resta apenas a ultima pagina... e o Heroi nela."),
                    L(S.Heroi, "Sem roteiro desta vez, Vilao. So nos dois, e tudo o que eu aprendi apanhando."),
                    L(S.Vilao, "Entao venha, meu chefao. Mostre o que aprendeu."));
                break;
            default:
                if (done != null) done();
                break;
        }
    }

    /// <summary>Heroi derrotado no duelo: promete voltar mais esperto.</summary>
    public static void HeroDefeated(int defeatedLevel, System.Action done)
    {
        int next = Mathf.Min(10, defeatedLevel + 1);
        if (defeatedLevel >= 10)
        {
            SagaStory.Play(done,
                L(S.Heroi, "Eu perdi... dez vezes. E em nenhuma delas o Narrador me contou a verdade."),
                L(S.Vilao, "A verdade, Heroi: voce nunca foi o heroi da historia. Foi o chefao dela. O meu."),
                L(S.Heroi, "Entao... quem escreve o final agora?"));
            return;
        }
        string[] doubt =
        {
            "Isso nao pode ser! O Narrador disse que eu sempre venço!",
            "De novo?! Narrador, o roteiro esta furado!",
            "Estou comecando a desconfiar desse final feliz...",
            "Cada derrota me ensina mais que o roteiro inteiro.",
            "Narrador, por que eu sempre volto? Quem me escreve de volta?",
            "Talvez perder para voce seja a parte mais honesta da historia.",
            "Eu ja nao luto pelo final feliz. Luto para entender.",
            "Voce e o unico personagem que nunca mentiu para mim, Vilao.",
            "Na proxima, eu volto por vontade propria. Nao pelo roteiro."
        };
        int idx = Mathf.Clamp(defeatedLevel - 1, 0, doubt.Length - 1);
        SagaStory.Play(done,
            L(S.Heroi, doubt[idx]),
            L(S.Heroi, "Mas eu volto, Vilao. Nivel " + next + " — e aprendi: " +
                AbilityName(next) + "!"),
            L(S.Vilao, "Volte quantas vezes quiser, chefao. Eu estarei aqui, reescrevendo."));
    }

    /// <summary>Retorno do Heroi no inicio do duelo (nivel novo anunciado).</summary>
    public static void HeroReturn(int level, System.Action done)
    {
        if (level <= 1)
        {
            SagaStory.PlayOnce("duelo_primeiro", done,
                L(S.Heroi, "Vilao! Renda-se e o final feliz sera misericordioso!"),
                L(S.Vilao, "Misericordia de roteiro nao me interessa. Ataque, chefao."));
            return;
        }
        string key = "retorno_nv" + level;
        string[] lines =
        {
            "", "",
            "Voltei! E aprendi a rolar de verdade desta vez!",
            "Observei seus golpes, Vilao. Bloqueio vira contra-ataque!",
            "Dois golpes seguidos agora. Tente acompanhar!",
            "Seu parry nao me assusta mais. O meu, sim, deveria te assustar.",
            "Investida dupla e pocao extra. Eu vim preparado!",
            "Sem final, sem medo. So eu e a espada!",
            "Cuidado ao me interromper bebendo... pode ser isca.",
            "As paginas agora lutam comigo, Vilao!",
            "Ultima pagina. Sem Narrador, sem roteiro. So nos."
        };
        SagaStory.PlayOnce(key, done,
            L(S.Narrador, "E o Heroi retorna, nivel " + level + ", " +
                SagaProgress.HeroTitle(level) + "! Como manda o roteiro... acho."),
            L(S.Heroi, lines[Mathf.Clamp(level, 0, lines.Length - 1)]),
            L(S.Heroi, "Nova habilidade: " + AbilityName(level) + "!"));
    }

    public static void VillainDefeated(System.Action done)
    {
        SagaStory.PlayOnce("vilao_derrotado", done,
            L(S.Narrador, "E o Heroi venceu! Como estava escrito! Pagina rasgada para o Vilao!"),
            L(S.Vilao, "Pagina rasgada nao e fim, Narrador. E so... rascunho."),
            L(S.Heroi, "Ele volta sempre. Igual a mim. Estranho, nao e?"));
    }
}
