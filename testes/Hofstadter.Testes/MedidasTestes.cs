using Conde.Hofstadter;

namespace Conde.Hofstadter.Testes;

/// <summary>Todo numero do README esta preso aqui. Os valores sairam do medidor.</summary>
public class MedidasTestes
{
    [Theory]
    [InlineData(2, 1, 1, true)]
    [InlineData(4, 1, 1, true)]
    [InlineData(10, 25, 10, true)]
    [InlineData(20, 1489, 341, true)]
    [InlineData(30, 758765, 176604, true)]
    [InlineData(40, 13724318, 7751328, false)]
    [InlineData(50, 14659501, 10659380, false)]
    public void Os_ultimos_desvios_da_sequencia_de_Conway(int m, int ultimo, int violacoes, bool fechado)
    {
        var l = Medidas.UltimosDesvios(m).Single();
        Assert.Equal(ultimo, l.Ultimo);
        Assert.Equal(violacoes, l.Violacoes);
        Assert.Equal(fechado, l.Fechado);
    }

    [Fact]
    public void O_numero_de_Mallows_e_1489()
    {
        // o premio: |a(n)/n - 1/2| < 1/20 para todo n depois de p. Mallows achou p = 1489.
        Assert.Equal(1489, Medidas.UltimosDesvios(20).Single().Ultimo);
    }

    public static TheoryData<int, int, int, string> AsOitavas() => new()
    {
        { 1, 3, 1, "0.16667" },
        { 2, 6, 2, "0.16667" },
        { 3, 11, 3, "0.13636" },
        { 4, 23, 5, "0.10870" },
        { 5, 44, 8, "0.09091" },
        { 6, 92, 14, "0.07609" },
        { 7, 178, 24, "0.06742" },
        { 8, 370, 44, "0.05946" },
        { 9, 719, 79, "0.05494" },
        { 10, 1487, 149, "0.05010" },
        { 11, 2897, 275, "0.04746" },
        { 12, 5969, 527, "0.04414" },
        { 13, 11651, 989, "0.04244" },
        { 14, 23939, 1913, "0.03996" },
        { 15, 46799, 3629, "0.03877" },
        { 16, 95951, 7061, "0.03679" },
        { 17, 187820, 13496, "0.03593" },
        { 18, 384428, 26366, "0.03429" },
        { 19, 753334, 50676, "0.03363" },
        { 20, 1539766, 99296, "0.03224" },
        { 21, 3020252, 191674, "0.03173" },
        { 22, 6165980, 376430, "0.03052" },
        { 23, 12104720, 729146, "0.03012" },
    };

    [Theory]
    [MemberData(nameof(AsOitavas))]
    public void O_maior_desvio_de_cada_oitava(int k, int onde, int desvio, string fracao)
    {
        var o = Medidas.Oitavas().Single(x => x.K == k);
        Assert.Equal(onde, o.Onde);
        Assert.Equal(desvio, o.Desvio);
        Assert.Equal(fracao, o.Fracao.ToString("F5", System.Globalization.CultureInfo.InvariantCulture));
    }

    [Fact]
    public void O_maior_desvio_cai_de_oitava_em_oitava_a_partir_da_segunda()
    {
        var os = Medidas.Oitavas();
        for (int i = 2; i < os.Count; i++)
            Assert.True(os[i].Fracao < os[i - 1].Fracao);
    }

    [Fact]
    public void A_sequencia_de_Conway_nunca_fica_abaixo_da_metade_e_acerta_as_potencias_de_dois()
    {
        Assert.Equal(0, Medidas.AbaixoDaMetade());
        Assert.Equal((24, 24), Medidas.PotenciasDeDois());
    }

    [Fact]
    public void Q_ate_dez_milhoes()
    {
        var r = Medidas.Q();
        Assert.Equal(4_992_973, r.Descidas);
        Assert.Equal(356, r.Iguais);
        Assert.Equal(4_986_650, r.AcimaDaMetade);
        Assert.Equal(5_283_114, r.MaiorValor);
        Assert.Equal(9_939_860, r.OndeMaior);
        Assert.Equal(1569, r.OndeMaiorRazao);
        Assert.Equal(1673, r.OndeMenorRazao);
        Assert.Equal("0.61377", r.MaiorRazao.ToString("F5", System.Globalization.CultureInfo.InvariantCulture));
        Assert.Equal("0.38673", r.MenorRazao.ToString("F5", System.Globalization.CultureInfo.InvariantCulture));
    }

    [Theory]
    [InlineData(1_000_000, 381_966)]
    [InlineData(10_000_000, 3_819_660)]
    public void G_bate_com_a_formula_e_para_n_sobre_phi_ao_quadrado_vezes(int n, int parados)
    {
        Assert.Equal((0, parados), Medidas.G(n));
    }

    [Theory]
    [InlineData(1_000, 1_040)]
    [InlineData(1_000_000, 1_001_383)]
    public void Figura_figura_cobre_tudo_uma_vez_so(int n, long cobertos)
    {
        Assert.Equal((cobertos, 0L, 0L), Medidas.FiguraFigura(n));
    }
}
