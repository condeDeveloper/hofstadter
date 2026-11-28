using System.Diagnostics;
using Conde.Hofstadter;

if (args.Length == 0)
{
    Console.WriteLine("medidor <mallows|oitavas|q|g|figura|juiz|tudo>");
    return 1;
}

var relogio = Stopwatch.StartNew();
switch (args[0])
{
    case "mallows": Mallows(); break;
    case "oitavas": Oitavas(); break;
    case "q": Q(); break;
    case "g": G(); break;
    case "figura": Figura(); break;
    case "juiz": JuizContraOeis(); break;
    case "tudo": Mallows(); Oitavas(); Q(); G(); Figura(); JuizContraOeis(); break;
    default:
        Console.WriteLine($"nao conheco '{args[0]}'");
        return 1;
}
Console.WriteLine($"({relogio.Elapsed.TotalSeconds:F1} s)");
return 0;

void Mallows()
{
    Console.WriteLine($"Conway: o ultimo n ate 2^24 = {Medidas.NConway:N0} com |a(n)/n - 1/2| >= 1/m");
    Console.WriteLine("    m   ultimo n    quantos n violam   a ultima oitava ja ficou abaixo?");
    foreach (var l in Medidas.UltimosDesvios(2, 4, 10, 20, 30, 40, 50))
        Console.WriteLine($"{l.M,5}  {l.Ultimo,10:N0}   {l.Violacoes,12:N0}      {(l.Fechado ? "sim" : "nao: a varredura nao alcanca o fim")}");
    Console.WriteLine($"n com a(n) < n/2: {Medidas.AbaixoDaMetade()}");
    var (p, b) = Medidas.PotenciasDeDois();
    Console.WriteLine($"a(2^k) = 2^(k-1): {b} de {p} potencias");
}

void Oitavas()
{
    Console.WriteLine("o maior 2a(n) - n em cada oitava [2^k, 2^(k+1))");
    Console.WriteLine(" k          onde    2a(n)-n    a(n)/n - 1/2");
    foreach (var o in Medidas.Oitavas())
        Console.WriteLine($"{o.K,2}  {o.Onde,12:N0}  {o.Desvio,9:N0}   {o.Fracao:F5}");
}

void Q()
{
    var r = Medidas.Q();
    Console.WriteLine($"Q ate {r.N:N0}: definida em todo n");
    Console.WriteLine($"  desce {r.Descidas:N0} vezes, repete {r.Iguais:N0}");
    Console.WriteLine($"  Q(n) > n/2 em {r.AcimaDaMetade:N0} n");
    Console.WriteLine($"  maior valor {r.MaiorValor:N0} em n = {r.OndeMaior:N0}");
    Console.WriteLine($"  a partir de n = 1000: maior Q(n)/n = {r.MaiorRazao:F5} em {r.OndeMaiorRazao:N0}, menor = {r.MenorRazao:F5} em {r.OndeMenorRazao:N0}");
}

void G()
{
    foreach (int n in new[] { 1_000_000, 10_000_000 })
    {
        var (div, par) = Medidas.G(n);
        Console.WriteLine($"G ate {n:N0}: {div} divergencias com piso((n+1)/phi); {par:N0} passos parados");
    }
}

void Figura()
{
    foreach (int n in new[] { 1_000, 1_000_000 })
    {
        var (c, b, r) = Medidas.FiguraFigura(n);
        Console.WriteLine($"figura-figura com {n:N0} termos de R: {c:N0} inteiros cobertos uma vez, {b} buracos, {r} repetidos");
    }
}

void JuizContraOeis()
{
    const int n = 10_000;
    var minhas = new Dictionary<string, IEnumerable<long>>
    {
        ["A005185 Q"] = Sequencias.Q(n).Skip(1).Select(x => (long)x),
        ["A004001 Conway"] = Sequencias.Conway(n).Skip(1).Select(x => (long)x),
        ["A005374 H"] = Sequencias.H(n).Skip(1).Select(x => (long)x),
        ["A005228 figura-figura"] = Sequencias.FiguraFigura(n).Skip(1),
    };
    foreach (var (nome, termos) in minhas)
    {
        var eu = Juiz.Impressao(termos);
        var oeis = Juiz.Oeis[nome];
        Console.WriteLine($"{nome,-24} {(eu == oeis ? "bate" : "NAO BATE")} (soma {eu.soma:N0})");
    }
    var q = Sequencias.Q(1_000_000);
    var ql = Juiz.QLista(1_000_000);
    int dq = 0;
    for (int i = 1; i <= 1_000_000; i++) if (q[i] != ql[i - 1]) dq++;
    Console.WriteLine($"Q por lista contra Q por vetor ate 1.000.000: {dq} divergencias");
    var a = Sequencias.Conway(1 << 20);
    var memo = new Dictionary<int, long>();
    int dc = 0;
    for (int i = (1 << 20); i >= 1; i -= 997) if (a[i] != Juiz.ConwayDeCima(i, memo)) dc++;
    Console.WriteLine($"Conway de cima para baixo contra o vetor, {(1 << 20) / 997 + 1} pontos ate 2^20: {dc} divergencias");
}
