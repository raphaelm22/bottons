using Bottons.Core;

namespace Bottons.Tests;

public class EnquadradorTests
{
    private static readonly Medidas Medidas = new();
    private static readonly Imagem Paisagem = new("a.png", 1600, 900);

    [Theory]
    [InlineData(25)]
    [InlineData(32)]
    [InlineData(58)]
    public void Preencher_cobre_o_papel_inteiro(int tamanho) =>
        Assert.True(Enquadrador.CobreOPapel(Paisagem, Enquadrador.Preencher(tamanho, Medidas), Medidas.RaioDoCorte(tamanho)));

    [Fact]
    public void Caber_na_frente_deixa_o_lado_maior_do_tamanho_do_botton()
    {
        var (largura, altura) = Enquadrador.Lados(Paisagem, Enquadrador.CaberNaFrente(Paisagem).Escala);
        Assert.Equal(200, largura, 6);
        Assert.Equal(112.5, altura, 6);
    }

    [Fact]
    public void Trocar_para_um_molde_menor_nao_abre_sobra_no_papel()
    {
        var botton = new Botton
        {
            Imagem = Paisagem,
            Enquadramento = Enquadrador.Preencher(58, Medidas) with { X = 40 },
        };
        var trocado = Enquadrador.TrocarTamanho(botton, 25, Medidas);
        Assert.Equal(25, trocado.Tamanho);
        Assert.Equal(40, trocado.Enquadramento.X);
        Assert.True(Enquadrador.CobreOPapel(Paisagem, trocado.Enquadramento, Medidas.RaioDoCorte(25)));
    }

    [Fact]
    public void Quem_quis_a_imagem_inteira_na_frente_continua_com_ela_inteira()
    {
        var botton = new Botton { Imagem = Paisagem, Enquadramento = Enquadrador.CaberNaFrente(Paisagem) };
        Assert.Equal(botton.Enquadramento, Enquadrador.TrocarTamanho(botton, 25, Medidas).Enquadramento);
    }

    [Theory]
    [InlineData(200, 58, true)]
    [InlineData(200, 25, false)]
    [InlineData(1200, 58, false)]
    public void Avisa_quando_a_imagem_e_pequena_para_o_tamanho(int pixels, int tamanho, bool embacada)
    {
        var botton = new Botton
        {
            Tamanho = tamanho,
            Imagem = new("a.png", pixels, pixels),
            Enquadramento = Enquadrador.Preencher(tamanho, Medidas),
        };
        Assert.Equal(embacada, Enquadrador.VaiSairEmbacada(botton));
    }
}
