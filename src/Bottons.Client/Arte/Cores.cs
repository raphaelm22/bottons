using System.Globalization;

namespace Bottons.Client.Arte;

public static class Cores
{
    public const string Tinta = "#34203A";
    public const string Branco = "#FFFFFF";

    public static IReadOnlyList<(string Hex, string Nome)> Potes { get; } =
    [
        (Branco, "Branco"),
        (Tinta, "Preto"),
        ("#F0483E", "Vermelho"),
        ("#FF8A3C", "Laranja"),
        ("#FFC93C", "Amarelo"),
        ("#3CC27B", "Verde"),
        ("#3EC6C8", "Água"),
        ("#3E8DF5", "Azul"),
        ("#7A5AE0", "Roxo"),
        ("#F2386F", "Rosa"),
        ("#FFC2D4", "Rosa-claro"),
        ("#8A5A3C", "Marrom"),
    ];

    /// <summary>Branco sobre cor escura, tinta sobre cor clara.</summary>
    public static string Contraste(string hex)
    {
        var rgb = int.Parse(hex.AsSpan(1), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
        var brilho = (0.299 * (rgb >> 16)) + (0.587 * ((rgb >> 8) & 255)) + (0.114 * (rgb & 255));
        return brilho > 165 ? Tinta : Branco;
    }
}
