using Bottons.Core;

namespace Bottons.Tests;

public class FolhasTests
{
    private static readonly Medidas Medidas = new();

    [Theory]
    [InlineData(58, 9)]
    [InlineData(32, 21)]
    [InlineData(25, 30)]
    public void Uma_folha_rende_o_maximo_de_cada_tamanho(int tamanho, int esperado)
    {
        var folhas = Folhas.Montar(Pecas((tamanho, esperado)));
        Assert.Single(folhas);
        Assert.Equal(2, Folhas.Montar(Pecas((tamanho, esperado + 1))).Count);
        Conferir(folhas);
    }

    [Fact]
    public void Sem_pecas_nao_ha_folha() => Assert.Empty(Folhas.Montar([]));

    [Theory]
    [InlineData(6, 4, 10)]
    [InlineData(1, 1, 1)]
    [InlineData(13, 40, 7)]
    [InlineData(0, 9, 60)]
    [InlineData(99, 99, 99)]
    public void Tamanhos_misturados_nunca_se_sobrepoem_nem_saem_da_margem(int grandes, int medios, int pequenos)
    {
        var folhas = Folhas.Montar(Pecas((58, grandes), (32, medios), (25, pequenos)));
        Assert.Equal(grandes + medios + pequenos, folhas.Sum(f => f.Count));
        Conferir(folhas);
    }

    [Fact]
    public void Os_pequenos_aproveitam_o_vao_dos_grandes()
    {
        var folhas = Folhas.Montar(Pecas((58, 6), (25, 6)));
        Assert.Single(folhas);
    }

    [Theory]
    [InlineData(0.95)]
    [InlineData(1.05)]
    public void O_ajuste_da_impressora_nao_empurra_nada_para_fora_do_papel(double ajuste)
    {
        var folhas = Folhas.Montar(Pecas((58, 20), (32, 20)), ajuste);
        Conferir(folhas, ajuste);
    }

    [Theory]
    [InlineData(58, 3, 58, 6)]
    [InlineData(58, 9, 58, 0)]
    [InlineData(32, 20, 32, 1)]
    public void Diz_quantos_ainda_cabem(int tamanho, int quantidade, int pergunta, int esperado)
    {
        var folha = Folhas.Montar(Pecas((tamanho, quantidade)))[^1];
        Assert.Equal(esperado, Folhas.QuantosAindaCabem(folha, Medidas.CorteDe(pergunta)));
    }

    [Fact]
    public void O_que_ele_diz_que_cabe_de_outro_tamanho_cabe_mesmo()
    {
        var folha = Folhas.Montar(Pecas((58, 5)))[^1];
        var cabem = Folhas.QuantosAindaCabem(folha, Medidas.Corte25);
        Assert.True(cabem > 0);
        Assert.Single(Folhas.Montar(Pecas((58, 5), (25, cabem))));
    }

    [Fact]
    public void Circulo_maior_que_a_folha_e_recusado() =>
        Assert.Throws<ArgumentException>(() => Folhas.Montar([new Peca(Guid.NewGuid(), 250)]));

    private static List<Peca> Pecas(params (int Tamanho, int Quantidade)[] pedidos) =>
        [.. pedidos.SelectMany(p =>
        {
            var id = Guid.NewGuid();
            return Enumerable.Repeat(new Peca(id, Medidas.CorteDe(p.Tamanho)), p.Quantidade);
        })];

    private static void Conferir(IReadOnlyList<IReadOnlyList<Posicao>> folhas, double ajuste = 1)
    {
        const double folga = 1e-4;
        foreach (var folha in folhas)
        {
            Assert.NotEmpty(folha);
            for (var i = 0; i < folha.Count; i++)
            {
                var (_, x, y, d) = folha[i];
                Assert.True((x - (d / 2)) * ajuste >= Folhas.Margem - folga, "esquerda");
                Assert.True((y - (d / 2)) * ajuste >= Folhas.Margem - folga, "topo");
                Assert.True((x + (d / 2)) * ajuste <= Folhas.Largura - Folhas.Margem + folga, "direita");
                Assert.True((y + (d / 2)) * ajuste <= Folhas.Altura - Folhas.MargemDeBaixo + folga, "baixo");
                for (var j = i + 1; j < folha.Count; j++)
                {
                    var b = folha[j];
                    var distancia = Math.Sqrt(Math.Pow(x - b.X, 2) + Math.Pow(y - b.Y, 2));
                    Assert.True(distancia >= ((d + b.Diametro) / 2) + Folhas.Espaco - folga, $"{i} e {j} a {distancia:0.00} mm");
                }
            }
        }
    }
}
