namespace Conde.Hofstadter;

/// <summary>Tudo que o README afirma sai daqui, e o MedidasTestes prende.</summary>
public static class Medidas
{
    /// <summary>Ate onde a sequencia de Conway e varrida: 2^24 termos (64 MB de int).</summary>
    public const int NConway = 1 << 24;

    /// <summary>Ate onde Q e varrida.</summary>
    public const int NQ = 10_000_000;

    static int[]? _conway;
    static int[] ConwayGuardada => _conway ??= Sequencias.Conway(NConway);

    public record Mallows(int M, int Ultimo, int Violacoes, bool Fechado);

    /// <summary>
    /// Para cada epsilon = 1/m: o ULTIMO n ate 2^24 com |a(n)/n - 1/2| &gt;= 1/m, em conta inteira
    /// (m |2a(n) - n| &gt;= 2n), e quantos n violam ao todo. O premio de Conway pedia o de 1/20.
    /// <see cref="Mallows.Fechado"/> diz se a ultima oitava medida ja ficou toda abaixo de 1/m:
    /// se nao ficou, o "ultimo" e so o ultimo DENTRO da varredura.
    /// </summary>
    public static IReadOnlyList<Mallows> UltimosDesvios(params int[] ms)
    {
        var a = ConwayGuardada;
        var saida = new List<Mallows>();
        foreach (int m in ms)
        {
            int ultimo = 0, viol = 0;
            for (int n = 1; n <= NConway; n++)
            {
                long d = Math.Abs(2L * a[n] - n);
                if ((long)m * d >= 2L * n) { ultimo = n; viol++; }
            }
            saida.Add(new Mallows(m, ultimo, viol, ultimo < NConway / 2));
        }
        return saida;
    }

    public record Oitava(int K, int Onde, int Desvio, double Fracao);
    // Fracao = a(n)/n - 1/2 = (2a(n) - n) / 2n, o mesmo desvio que o premio mede

    /// <summary>
    /// Em cada oitava [2^k, 2^(k+1)): onde 2a(n) - n e maximo, o maximo, e a fracao (2a(n)-n)/n.
    /// Em caso de empate fica o primeiro n.
    /// </summary>
    public static IReadOnlyList<Oitava> Oitavas()
    {
        var a = ConwayGuardada;
        var saida = new List<Oitava>();
        for (int k = 1; (1 << (k + 1)) <= NConway; k++)
        {
            int ini = 1 << k, fim = (1 << (k + 1)) - 1, onde = ini, melhor = int.MinValue;
            for (int n = ini; n <= fim; n++)
            {
                int d = 2 * a[n] - n;
                if (d > melhor) { melhor = d; onde = n; }
            }
            saida.Add(new Oitava(k, onde, melhor, melhor / (2.0 * onde)));
        }
        return saida;
    }

    /// <summary>Quantos n ate 2^24 tem a(n) &lt; n/2 (ou seja, 2a(n) - n negativo).</summary>
    public static int AbaixoDaMetade()
    {
        var a = ConwayGuardada;
        int c = 0;
        for (int n = 1; n <= NConway; n++) if (2 * a[n] < n) c++;
        return c;
    }

    /// <summary>Quantas potencias de 2 ate 2^24 tem a(2^k) = 2^(k-1) exatamente.</summary>
    public static (int potencias, int batem) PotenciasDeDois()
    {
        var a = ConwayGuardada;
        int p = 0, b = 0;
        for (int k = 1; (1 << k) <= NConway; k++)
        {
            p++;
            if (a[1 << k] == 1 << (k - 1)) b++;
        }
        return (p, b);
    }

    public record ResumoQ(int N, int Descidas, int Iguais, int AcimaDaMetade, int MaiorValor, int OndeMaior,
                          double MaiorRazao, int OndeMaiorRazao, double MenorRazao, int OndeMenorRazao);

    /// <summary>
    /// A sequencia Q ate N: quantas vezes desce, quantas repete, quantos n tem Q(n) &gt; n/2,
    /// e as razoes Q(n)/n extremas a partir de n = 1000 (antes disso o comeco domina).
    /// </summary>
    public static ResumoQ Q(int n = NQ)
    {
        var q = Sequencias.Q(n);
        int desc = 0, igual = 0, acima = 0, maior = 0, ondeMaior = 0;
        double maxR = double.MinValue, minR = double.MaxValue;
        int ondeMax = 0, ondeMin = 0;
        for (int i = 2; i <= n; i++)
        {
            if (q[i] < q[i - 1]) desc++;
            else if (q[i] == q[i - 1]) igual++;
        }
        for (int i = 1; i <= n; i++)
        {
            if (2L * q[i] > i) acima++;
            if (q[i] > maior) { maior = q[i]; ondeMaior = i; }
            if (i >= 1000)
            {
                double r = (double)q[i] / i;
                if (r > maxR) { maxR = r; ondeMax = i; }
                if (r < minR) { minR = r; ondeMin = i; }
            }
        }
        return new ResumoQ(n, desc, igual, acima, maior, ondeMaior, maxR, ondeMax, minR, ondeMin);
    }

    /// <summary>
    /// G contra a formula fechada em todo n ate N, e quantos passos G(n) = G(n-1)
    /// (G sobe de 0 ou de 1: os passos parados sao os n que NAO estao na imagem de ... ).
    /// </summary>
    public static (int divergencias, int parados) G(int n)
    {
        var g = Sequencias.G(n);
        int div = 0, par = 0;
        for (int i = 0; i <= n; i++)
        {
            if (g[i] != Juiz.GFechada(i)) div++;
            if (i >= 1 && g[i] == g[i - 1]) par++;
        }
        return (div, par);
    }

    /// <summary>
    /// Figura-figura: R e S juntos cobrem 1..R(n) sem repetir? Conta quantos inteiros de
    /// 1 ate R(n) ficaram de fora ou foram contados duas vezes.
    /// </summary>
    public static (long cobertos, long buracos, long repetidos) FiguraFigura(int n)
    {
        var r = Sequencias.FiguraFigura(n);
        // as diferencas R(i) - R(i-1) sao S(1)..S(n-1); conferir os inteiros de 1 ate S(n-1)
        long ate = r[n] - r[n - 1];
        var marca = new byte[ate + 1];
        for (int i = 1; i <= n && r[i] <= ate; i++) marca[r[i]]++;
        for (int i = 2; i <= n; i++) marca[r[i] - r[i - 1]]++;
        long cob = 0, bur = 0, rep = 0;
        for (long v = 1; v <= ate; v++)
        {
            if (marca[v] == 1) cob++;
            else if (marca[v] == 0) bur++;
            else rep++;
        }
        return (cob, bur, rep);
    }
}
