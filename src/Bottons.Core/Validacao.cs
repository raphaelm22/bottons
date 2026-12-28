using System.Text.RegularExpressions;

namespace Bottons.Core;

/// <summary>O que o servidor aceita guardar. A tela já respeita estes limites; aqui é a última barreira.</summary>
public static partial class Validacao
{
    public const int QuantidadeMaxima = 99;
    public const int CamadasMaximas = 20;
    public const int TextoMaximo = 40;
    private const double PosicaoMaxima = 2000;

    public static IReadOnlyList<string> Conferir(Botton botton)
    {
        var erros = new List<string>();
        void Exigir(bool condicao, string erro)
        {
            if (!condicao)
            {
                erros.Add(erro);
            }
        }

        Exigir(botton.Id != Guid.Empty, "O botton precisa de um id.");
        Exigir(Tamanhos.Todos.Contains(botton.Tamanho), "O tamanho precisa ser 25, 32 ou 58.");
        Exigir(botton.Quantidade is >= 0 and <= QuantidadeMaxima, $"A quantidade vai de 0 a {QuantidadeMaxima}.");
        Exigir(EhCor(botton.CorDeFundo) && EhCor(botton.CorDaMoldura), "As cores usam o formato #RRGGBB.");
        Exigir(botton.Moldura is null || EhNome(botton.Moldura), "Moldura desconhecida.");
        Exigir(botton.Imagem is null || (EhArquivo(botton.Imagem.Arquivo) && botton.Imagem is { Largura: > 0, Altura: > 0 }), "Imagem inválida.");
        Exigir(
            botton.Enquadramento is { } e && EhPosicao(e.X) && EhPosicao(e.Y) && EhEscala(e.Escala),
            "Enquadramento fora dos limites.");
        Exigir(botton.Camadas is { Count: <= CamadasMaximas }, $"Cabem até {CamadasMaximas} textos e figurinhas.");
        foreach (var camada in botton.Camadas ?? [])
        {
            Exigir(camada is not null && Conferir(camada), "Há um texto ou figurinha inválido.");
        }

        return erros;
    }

    public static IReadOnlyList<string> Conferir(Medidas medidas)
    {
        var erros = Tamanhos.Todos
            .Where(t => !(medidas.CorteDe(t) >= t + Medidas.DobraMinima && medidas.CorteDe(t) <= t + Medidas.DobraMaxima))
            .Select(t => $"O papel do {t} precisa ter entre {t + Medidas.DobraMinima} e {t + Medidas.DobraMaxima} mm.")
            .ToList();
        if (medidas.AjusteDaImpressora is not (>= 0.9 and <= 1.1))
        {
            erros.Add("O ajuste da impressora vai de 0,9 a 1,1.");
        }

        return erros;
    }

    public static bool EhArquivo(string? nome) => nome is not null && Arquivo().IsMatch(nome);

    private static bool Conferir(Camada camada) =>
        camada.Id != Guid.Empty
        && Enum.IsDefined(camada.Tipo)
        && Enum.IsDefined(camada.Curva)
        && EhPosicao(camada.X) && EhPosicao(camada.Y) && EhEscala(camada.Escala)
        && camada.Rotacao is >= -360 and <= 360
        && EhCor(camada.Cor)
        && EhNome(camada.Fonte)
        && (camada.Tipo == TipoDeCamada.Figurinha ? EhNome(camada.Conteudo) : camada.Conteudo is { Length: <= TextoMaximo });

    private static bool EhPosicao(double valor) => valor is >= -PosicaoMaxima and <= PosicaoMaxima;

    private static bool EhEscala(double valor) => valor is > 0 and <= 20;

    private static bool EhCor(string? cor) => cor is not null && Cor().IsMatch(cor);

    private static bool EhNome(string? nome) => nome is not null && Nome().IsMatch(nome);

    [GeneratedRegex("^#[0-9a-fA-F]{6}\\z")]
    private static partial Regex Cor();

    [GeneratedRegex("^[a-z0-9-]{1,30}\\z")]
    private static partial Regex Nome();

    [GeneratedRegex("^[0-9a-f]{32}\\.(png|jpg|webp)\\z")]
    private static partial Regex Arquivo();
}
