namespace Conde.Hofstadter;

/// <summary>
/// O juiz nao chama nada de <see cref="Sequencias"/>. Tem tres armas:
/// a formula fechada de G em conta inteira, uma segunda implementacao de cada recorrencia
/// (lista que cresce, de cima para baixo com pilha explicita), e a impressao digital dos
/// 10.000 primeiros termos publicados na OEIS.
/// </summary>
public static class Juiz
{
    /// <summary>
    /// G(n) = piso((n+1)/phi) = piso((n+1)(raiz5 - 1)/2), sem ponto flutuante:
    /// e o maior k com 2k + (n+1) &lt;= (n+1) raiz5, isto e, (2k + n + 1)^2 &lt;= 5 (n+1)^2.
    /// </summary>
    public static long GFechada(long n)
    {
        long m = n + 1;
        long k = (long)Math.Floor(m * 0.6180339887498949);
        // o double pode errar por um para cima ou para baixo; a conta inteira decide
        while (k > 0 && Quadrado(2 * k + m) > 5 * Quadrado(m)) k--;
        while (Quadrado(2 * (k + 1) + m) <= 5 * Quadrado(m)) k++;
        return k;
    }

    static System.Numerics.BigInteger Quadrado(long x) => (System.Numerics.BigInteger)x * x;

    /// <summary>Q de novo, mas numa lista que cresce e com indice 1 de verdade (sem posicao 0).</summary>
    public static List<long> QLista(int n)
    {
        var q = new List<long>(n) { 1, 1 };           // q[0] e Q(1)
        long Termo(long i) => q[(int)(i - 1)];
        while (q.Count < n)
        {
            long i = q.Count + 1;
            q.Add(Termo(i - Termo(i - 1)) + Termo(i - Termo(i - 2)));
        }
        return q;
    }

    /// <summary>
    /// Conway de cima para baixo: pede a(n) e resolve as dependencias com uma pilha,
    /// guardando num dicionario. Nao sabe que a sequencia cresce devagar nem que vale ir em ordem.
    /// </summary>
    public static long ConwayDeCima(int n, Dictionary<int, long> memo)
    {
        memo.TryAdd(1, 1);
        memo.TryAdd(2, 1);
        var pilha = new Stack<int>();
        pilha.Push(n);
        while (pilha.Count > 0)
        {
            int i = pilha.Peek();
            if (memo.ContainsKey(i)) { pilha.Pop(); continue; }
            if (!memo.TryGetValue(i - 1, out long ant)) { pilha.Push(i - 1); continue; }
            int x = (int)ant, y = i - (int)ant;
            bool falta = false;
            if (!memo.ContainsKey(x)) { pilha.Push(x); falta = true; }
            if (!memo.ContainsKey(y)) { pilha.Push(y); falta = true; }
            if (falta) continue;
            memo[i] = memo[x] + memo[y];
            pilha.Pop();
        }
        return memo[n];
    }

    /// <summary>Soma e hash polinomial (base 1.000.003, modulo 2^61 - 1) dos termos 1..n.</summary>
    public static (long soma, ulong hash) Impressao(IEnumerable<long> termos)
    {
        const ulong M = (1UL << 61) - 1;
        long soma = 0;
        ulong h = 0;
        foreach (var v in termos)
        {
            soma += v;
            h = (ulong)(((System.UInt128)h * 1000003 + (ulong)v) % M);
        }
        return (soma, h);
    }

    /// <summary>
    /// As impressoes digitais dos b-files da OEIS (termos 1 a 10.000), calculadas a partir
    /// dos arquivos publicados, nao das sequencias deste repositorio.
    /// </summary>
    public static readonly IReadOnlyDictionary<string, (long soma, ulong hash)> Oeis =
        new Dictionary<string, (long, ulong)>
        {
            ["A005185 Q"] = (25044489, 1538283501183316319),
            ["A004001 Conway"] = (26410902, 1734893163944881930),
            ["A005374 H"] = (34120236, 335859558060317613),
            ["A005228 figura-figura"] = (170165921688, 138561814398272143),
        };
}
