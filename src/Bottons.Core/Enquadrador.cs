namespace Bottons.Core;

/// <summary>Contas de posição da imagem dentro do botton.</summary>
public static class Enquadrador
{
    /// <summary>Abaixo disso a impressão sai visivelmente embaçada.</summary>
    public const double PontosPorPolegadaMinimos = 110;

    public const double EscalaMinima = 0.2;
    public const double EscalaMaxima = 8;

    /// <summary>A imagem cobre o papel inteiro, inclusive a borda que dobra.</summary>
    public static Enquadramento Preencher(int tamanho, Medidas medidas) =>
        new() { Escala = medidas.RaioDoCorte(tamanho) / 100 };

    /// <summary>O lado maior da imagem ocupa exatamente a frente do botton.</summary>
    public static Enquadramento CaberNaFrente(Imagem imagem) =>
        new() { Escala = (double)Math.Min(imagem.Largura, imagem.Altura) / Math.Max(imagem.Largura, imagem.Altura) };

    /// <summary>Largura e altura da imagem na régua da arte.</summary>
    public static (double Largura, double Altura) Lados(Imagem imagem, double escala)
    {
        var porPixel = 200 * escala / Math.Min(imagem.Largura, imagem.Altura);
        return (imagem.Largura * porPixel, imagem.Altura * porPixel);
    }

    public static bool CobreOPapel(Imagem imagem, Enquadramento enquadramento, double raioDoCorte)
    {
        var (largura, altura) = Lados(imagem, enquadramento.Escala);
        const double folga = 0.01;
        return Math.Abs(enquadramento.X) + raioDoCorte <= (largura / 2) + folga
            && Math.Abs(enquadramento.Y) + raioDoCorte <= (altura / 2) + folga;
    }

    /// <summary>
    /// Troca o tamanho sem mexer na arte. Nos moldes menores a dobra é proporcionalmente maior: se a imagem cobria o
    /// papel e deixaria de cobrir, ela cresce só o necessário.
    /// </summary>
    public static Botton TrocarTamanho(Botton botton, int tamanho, Medidas medidas)
    {
        var trocado = botton with { Tamanho = tamanho };
        if (botton.Imagem is not { } imagem)
        {
            return trocado;
        }

        var raioNovo = medidas.RaioDoCorte(tamanho);
        if (!CobreOPapel(imagem, botton.Enquadramento, medidas.RaioDoCorte(botton.Tamanho))
            || CobreOPapel(imagem, botton.Enquadramento, raioNovo))
        {
            return trocado;
        }

        var (largura, altura) = Lados(imagem, 1);
        var escala = Math.Max(
            2 * (raioNovo + Math.Abs(botton.Enquadramento.X)) / largura,
            2 * (raioNovo + Math.Abs(botton.Enquadramento.Y)) / altura);
        return trocado with { Enquadramento = botton.Enquadramento with { Escala = escala } };
    }

    public static bool VaiSairEmbacada(Botton botton)
    {
        if (botton.Imagem is not { } imagem)
        {
            return false;
        }

        var milimetros = botton.Enquadramento.Escala * botton.Tamanho;
        var pontos = Math.Min(imagem.Largura, imagem.Altura) / milimetros * 25.4;
        return pontos < PontosPorPolegadaMinimos;
    }
}
