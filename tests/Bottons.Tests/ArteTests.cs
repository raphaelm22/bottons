using System.Xml.Linq;
using Bottons.Client.Arte;

namespace Bottons.Tests;

public class ArteTests
{
    [Fact]
    public void Toda_figurinha_e_moldura_e_um_svg_bem_formado()
    {
        foreach (var figurinha in Figurinhas.Todas)
        {
            Assert.NotEmpty(XElement.Parse($"<g>{figurinha.Svg}</g>").Elements());
            Assert.Matches("^[a-z0-9-]{1,30}$", figurinha.Nome);
        }

        foreach (var (nome, _) in Molduras.Todas)
        {
            Assert.NotEmpty(XElement.Parse($"<g>{Molduras.Svg(nome, "#F2386F", 148)}</g>").Elements());
            Assert.Matches("^[a-z0-9-]{1,30}$", nome);
        }
    }

    [Theory]
    [InlineData("#FFFFFF", Cores.Tinta)]
    [InlineData("#FFC93C", Cores.Tinta)]
    [InlineData("#34203A", Cores.Branco)]
    [InlineData("#C9164F", Cores.Branco)]
    public void O_enfeite_contrasta_com_a_cor(string cor, string esperado) => Assert.Equal(esperado, Cores.Contraste(cor));
}
