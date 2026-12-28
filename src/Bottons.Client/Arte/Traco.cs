using System.Globalization;

namespace Bottons.Client.Arte;

/// <summary>Pedaços de SVG usados pelas molduras e figurinhas.</summary>
public static class Traco
{
    public static string N(double valor) => Math.Round(valor, 2).ToString(CultureInfo.InvariantCulture);

    public static string Circulo(double x, double y, double raio) =>
        $"M{N(x - raio)} {N(y)}a{N(raio)} {N(raio)} 0 1 0 {N(2 * raio)} 0a{N(raio)} {N(raio)} 0 1 0 {N(-2 * raio)} 0Z";

    public static string Estrela(double x, double y, double raio, double graus = 0, double miolo = 0.48)
    {
        var pontos = Enumerable.Range(0, 10).Select(i =>
        {
            var angulo = ((36 * i) - 90 + graus) * Math.PI / 180;
            var r = i % 2 == 0 ? raio : raio * miolo;
            return $"{N(x + (r * Math.Cos(angulo)))} {N(y + (r * Math.Sin(angulo)))}";
        });
        return $"M{string.Join('L', pontos)}Z";
    }

    public static string Brilho(double x, double y, double raio) =>
        $"M{N(x)} {N(y - raio)}Q{N(x)} {N(y)} {N(x + raio)} {N(y)}Q{N(x)} {N(y)} {N(x)} {N(y + raio)}Q{N(x)} {N(y)} {N(x - raio)} {N(y)}Q{N(x)} {N(y)} {N(x)} {N(y - raio)}Z";
}
