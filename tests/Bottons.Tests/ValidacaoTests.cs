using Bottons.Core;

namespace Bottons.Tests;

public class ValidacaoTests
{
    private static readonly Botton Bom = new() { Id = Guid.NewGuid() };

    [Fact]
    public void Um_botton_novo_e_valido() => Assert.Empty(Validacao.Conferir(Bom));

    public static TheoryData<string, Botton> Ruins => new()
    {
        { "sem id", Bom with { Id = Guid.Empty } },
        { "tamanho", Bom with { Tamanho = 44 } },
        { "quantidade", Bom with { Quantidade = 100 } },
        { "cor", Bom with { CorDeFundo = "red\" onload=\"x" } },
        { "moldura", Bom with { Moldura = "<svg>" } },
        { "arquivo", Bom with { Imagem = new("../../etc/passwd", 10, 10) } },
        { "escala", Bom with { Enquadramento = new() { Escala = double.NaN } } },
        { "texto longo", Bom with { Camadas = [new() { Id = Guid.NewGuid(), Conteudo = new string('a', 41) }] } },
        { "camadas demais", Bom with { Camadas = [.. Enumerable.Range(0, 21).Select(_ => new Camada { Id = Guid.NewGuid() })] } },
    };

    [Theory]
    [MemberData(nameof(Ruins), DisableDiscoveryEnumeration = true)]
    public void Recusa_o_que_nao_deve_ser_guardado(string motivo, Botton botton)
    {
        Assert.NotEmpty(motivo);
        Assert.NotEmpty(Validacao.Conferir(botton));
    }

    [Theory]
    [InlineData(20, 1, false)]
    [InlineData(37, 1, true)]
    [InlineData(60, 1, false)]
    [InlineData(37, 2, false)]
    public void Confere_as_medidas(double corte25, double ajuste, bool valida) =>
        Assert.Equal(valida, Validacao.Conferir(new Medidas { Corte25 = corte25, AjusteDaImpressora = ajuste }).Count == 0);
}
