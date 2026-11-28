namespace Conde.Hofstadter;

/// <summary>
/// As sequencias de Hofstadter e a de Conway, calculadas de baixo para cima num vetor.
/// O indice do vetor e o n da sequencia; a posicao 0 so e usada por G e H, que comecam no 0.
/// </summary>
public static class Sequencias
{
    /// <summary>G(0) = 0, G(n) = n - G(G(n-1)).</summary>
    public static int[] G(int n)
    {
        var g = new int[n + 1];
        for (int i = 1; i <= n; i++)
            g[i] = i - g[g[i - 1]];
        return g;
    }

    /// <summary>H(0) = 0, H(n) = n - H(H(H(n-1))).</summary>
    public static int[] H(int n)
    {
        var h = new int[n + 1];
        for (int i = 1; i <= n; i++)
            h[i] = i - h[h[h[i - 1]]];
        return h;
    }

    /// <summary>
    /// Q(1) = Q(2) = 1, Q(n) = Q(n - Q(n-1)) + Q(n - Q(n-2)).
    /// Ninguem provou que ela esta definida para todo n: se algum dia Q(n-1) passar de n-1,
    /// a recorrencia pede um indice que nao existe. Aqui isso vira excecao, nao numero.
    /// </summary>
    public static int[] Q(int n)
    {
        var q = new int[n + 1];
        q[1] = 1;
        if (n >= 2) q[2] = 1;
        for (int i = 3; i <= n; i++)
        {
            int a = i - q[i - 1], b = i - q[i - 2];
            if (a < 1 || b < 1)
                throw new InvalidOperationException($"Q({i}) pede um indice abaixo de 1");
            q[i] = q[a] + q[b];
        }
        return q;
    }

    /// <summary>A sequencia de Conway, a dos US$ 10.000: a(1) = a(2) = 1, a(n) = a(a(n-1)) + a(n - a(n-1)).</summary>
    public static int[] Conway(int n)
    {
        var a = new int[n + 1];
        a[1] = 1;
        if (n >= 2) a[2] = 1;
        for (int i = 3; i <= n; i++)
            a[i] = a[a[i - 1]] + a[i - a[i - 1]];
        return a;
    }

    /// <summary>
    /// Figura-figura: R(1) = 1 e R(n) = R(n-1) + S(n-1), onde S lista em ordem os inteiros
    /// positivos que NAO estao em R. Devolve os termos R(1)..R(n).
    /// </summary>
    public static long[] FiguraFigura(int n)
    {
        var r = new long[n + 1];
        r[1] = 1;
        long s = 1;      // candidato atual a S
        int proxR = 1;   // indice do menor R ainda nao ultrapassado por s
        for (int i = 2; i <= n; i++)
        {
            // o proximo S e o menor inteiro acima do ultimo S que nao e termo de R
            s++;
            while (proxR < i && r[proxR] < s) proxR++;
            while (proxR < i && r[proxR] == s) { s++; proxR++; }
            r[i] = r[i - 1] + s;
        }
        return r;
    }
}
