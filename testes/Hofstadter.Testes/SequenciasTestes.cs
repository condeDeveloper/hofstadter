using Conde.Hofstadter;

namespace Conde.Hofstadter.Testes;

/// <summary>Os primeiros termos, copiados por programa do campo "data" da OEIS.</summary>
public class SequenciasTestes
{
    static int[] Comeco(int[] v, int de, int quantos) => v.Skip(de).Take(quantos).ToArray();

    [Fact]
    public void Q_comeca_como_a_A005185()
    {
        int[] oeis = { 1, 1, 2, 3, 3, 4, 5, 5, 6, 6, 6, 8, 8, 8, 10, 9, 10, 11, 11, 12, 12, 12, 12, 16, 14, 14, 16, 16, 16, 16, 20, 17, 17, 20, 21, 19, 20, 22, 21, 22 };
        Assert.Equal(oeis, Comeco(Sequencias.Q(40), 1, 40));
    }

    [Fact]
    public void Conway_comeca_como_a_A004001()
    {
        int[] oeis = { 1, 1, 2, 2, 3, 4, 4, 4, 5, 6, 7, 7, 8, 8, 8, 8, 9, 10, 11, 12, 12, 13, 14, 14, 15, 15, 15, 16, 16, 16, 16, 16, 17, 18, 19, 20, 21, 21, 22, 23 };
        Assert.Equal(oeis, Comeco(Sequencias.Conway(40), 1, 40));
    }

    [Fact]
    public void G_comeca_como_a_A005206()
    {
        int[] oeis = { 0, 1, 1, 2, 3, 3, 4, 4, 5, 6, 6, 7, 8, 8, 9, 9, 10, 11, 11, 12, 12, 13, 14, 14, 15, 16, 16, 17, 17, 18, 19, 19, 20, 21, 21, 22, 22, 23, 24, 24 };
        Assert.Equal(oeis, Comeco(Sequencias.G(39), 0, 40));
    }

    [Fact]
    public void H_comeca_como_a_A005374()
    {
        int[] oeis = { 0, 1, 1, 2, 3, 4, 4, 5, 5, 6, 7, 7, 8, 9, 10, 10, 11, 12, 13, 13, 14, 14, 15, 16, 17, 17, 18, 18, 19, 20, 20, 21, 22, 23, 23, 24, 24, 25, 26, 26 };
        Assert.Equal(oeis, Comeco(Sequencias.H(39), 0, 40));
    }

    [Fact]
    public void Figura_figura_comeca_como_a_A005228()
    {
        long[] oeis = { 1, 3, 7, 12, 18, 26, 35, 45, 56, 69, 83, 98, 114, 131, 150, 170, 191, 213, 236, 260, 285, 312, 340, 369, 399, 430, 462, 495, 529, 565, 602, 640, 679, 719, 760, 802, 845, 889, 935, 982 };
        Assert.Equal(oeis, Sequencias.FiguraFigura(40).Skip(1).ToArray());
    }

    [Fact]
    public void Q_e_Conway_aceitam_os_tamanhos_minimos()
    {
        Assert.Equal(1, Sequencias.Q(1)[1]);
        Assert.Equal(1, Sequencias.Conway(1)[1]);
        Assert.Equal(new[] { 0, 1, 1 }, Sequencias.Conway(2));
    }
}
