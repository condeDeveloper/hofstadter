using Conde.Hofstadter;

namespace Conde.Hofstadter.Testes;

public class JuizTestes
{
    [Theory]
    [InlineData("A005185 Q")]
    [InlineData("A004001 Conway")]
    [InlineData("A005374 H")]
    [InlineData("A005228 figura-figura")]
    public void Os_dez_mil_primeiros_termos_batem_com_o_b_file_da_OEIS(string nome)
    {
        const int n = 10_000;
        IEnumerable<long> termos = nome switch
        {
            "A005185 Q" => Sequencias.Q(n).Skip(1).Select(x => (long)x),
            "A004001 Conway" => Sequencias.Conway(n).Skip(1).Select(x => (long)x),
            "A005374 H" => Sequencias.H(n).Skip(1).Select(x => (long)x),
            _ => Sequencias.FiguraFigura(n).Skip(1),
        };
        Assert.Equal(Juiz.Oeis[nome], Juiz.Impressao(termos));
    }

    [Fact]
    public void A_impressao_digital_pega_um_termo_trocado()
    {
        var q = Sequencias.Q(10_000).Skip(1).Select(x => (long)x).ToArray();
        q[5000]++;
        q[5001]--;   // a soma fica igual; so o hash pega
        var (soma, hash) = Juiz.Impressao(q);
        Assert.Equal(Juiz.Oeis["A005185 Q"].soma, soma);
        Assert.NotEqual(Juiz.Oeis["A005185 Q"].hash, hash);
    }

    [Fact]
    public void G_bate_com_a_formula_fechada_ate_um_milhao()
    {
        var g = Sequencias.G(1_000_000);
        for (int i = 0; i <= 1_000_000; i++)
            Assert.Equal(g[i], Juiz.GFechada(i));
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 1)]
    [InlineData(2, 1)]
    [InlineData(3, 2)]
    [InlineData(4_000_000_000L, 2_472_135_955L)]
    public void A_formula_fechada_em_conta_inteira(long n, long esperado)
    {
        Assert.Equal(esperado, Juiz.GFechada(n));
    }

    [Fact]
    public void Q_por_lista_bate_com_Q_por_vetor()
    {
        var q = Sequencias.Q(300_000);
        var ql = Juiz.QLista(300_000);
        for (int i = 1; i <= 300_000; i++)
            Assert.Equal(q[i], ql[i - 1]);
    }

    [Fact]
    public void Conway_de_cima_para_baixo_bate_com_o_vetor()
    {
        var a = Sequencias.Conway(1 << 18);
        var memo = new Dictionary<int, long>();
        for (int i = 1 << 18; i >= 1; i -= 101)
            Assert.Equal(a[i], Juiz.ConwayDeCima(i, memo));
    }
}
