using Bottons.Client.Arte;
using Bottons.Core;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace Bottons.Client.Componentes;

/// <summary>O texto de uma camada, reto ou acompanhando a borda. Em C# porque "text" é palavra reservada no Razor.</summary>
public sealed class TextoDaArte : ComponentBase
{
    private const double AlturaDasLetras = 0.74;
    private const double AlturaComAcento = 0.92;

    [Parameter, EditorRequired] public Camada Camada { get; set; } = default!;
    [Parameter, EditorRequired] public string Prefixo { get; set; } = "";

    /// <summary>Com contorno, "OI" sem espaço parece um "a". Por dentro da curva as letras se apertam ainda mais.</summary>
    private double Respiro => (Camada.Contorno ? 0.08 : 0.02) + (Camada.Curva == CurvaDoTexto.Embaixo ? 0.05 : 0);

    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        var corpo = Fontes.Corpo(Camada.Fonte);
        var curvo = Camada.Curva != CurvaDoTexto.Reto;
        var trilho = $"{Prefixo}-{Camada.Id:N}";

        if (curvo)
        {
            // Em defs, o trilho não conta no tamanho da seleção.
            builder.OpenElement(0, "defs");
            builder.OpenElement(1, "path");
            builder.AddAttribute(2, "id", trilho);
            builder.AddAttribute(3, "d", Trilho(corpo));
            builder.CloseElement();
            builder.CloseElement();
        }

        // O contorno vai inteiro por baixo: num elemento só, a borda de cada letra cobriria a letra anterior.
        if (Camada.Contorno)
        {
            builder.OpenRegion(4);
            Escrever(builder, trilho, corpo, curvo, contorno: true);
            builder.CloseRegion();
        }

        builder.OpenRegion(5);
        Escrever(builder, trilho, corpo, curvo, contorno: false);
        builder.CloseRegion();
    }

    private void Escrever(RenderTreeBuilder builder, string trilho, double corpo, bool curvo, bool contorno)
    {
        var cor = contorno ? Cores.Contraste(Camada.Cor) : Camada.Cor;
        builder.OpenElement(0, "text");
        builder.AddAttribute(1, "class", "arte-texto");
        builder.AddAttribute(2, "font-size", Traco.N(corpo));
        builder.AddAttribute(3, "style", $"font-family:{Fontes.Familia(Camada.Fonte)}");
        builder.AddAttribute(4, "fill", cor);
        builder.AddAttribute(5, "text-anchor", "middle");
        builder.AddAttribute(6, "letter-spacing", Traco.N(corpo * Respiro));
        if (contorno)
        {
            builder.AddAttribute(7, "stroke", cor);
            builder.AddAttribute(8, "stroke-width", Traco.N(corpo * 0.2));
            builder.AddAttribute(9, "aria-hidden", "true");
        }

        if (curvo)
        {
            builder.OpenElement(10, "textPath");
            builder.AddAttribute(11, "href", $"#{trilho}");
            builder.AddAttribute(12, "startOffset", "50%");
            builder.AddContent(13, Camada.Conteudo);
            builder.CloseElement();
        }
        else
        {
            builder.AddAttribute(14, "y", Traco.N(corpo * AlturaDasLetras / 2));
            builder.AddContent(15, Camada.Conteudo);
        }

        builder.CloseElement();
    }

    /// <summary>Uma volta quase inteira, com o meio do trilho no alto (ou embaixo), para texto longo não ser cortado.</summary>
    private string Trilho(double corpo)
    {
        var emCima = Camada.Curva == CurvaDoTexto.EmCima;
        var raio = Math.Max(24, emCima ? 92 - (corpo * Camada.Escala * AlturaComAcento) : 89) / Camada.Escala;
        var r = Traco.N(raio);
        return emCima
            ? $"M-0.01 {r}A{r} {r} 0 1 1 0.01 {r}"
            : $"M-0.01 -{r}A{r} {r} 0 1 0 0.01 -{r}";
    }
}
