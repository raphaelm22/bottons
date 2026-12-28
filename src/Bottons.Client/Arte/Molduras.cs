using System.Text;
using static Bottons.Client.Arte.Traco;

namespace Bottons.Client.Arte;

/// <summary>
/// Molduras em volta da frente (raio 100). Todas vão até a beira do papel: se o papel escorregar um pouco na prensa, a
/// dobra continua da cor da moldura.
/// </summary>
public static class Molduras
{
    public static IReadOnlyList<(string Nome, string Rotulo)> Todas { get; } =
    [
        ("lisa", "Lisa"),
        ("costura", "Costura"),
        ("bolinhas", "Bolinhas"),
        ("ondas", "Ondas"),
        ("bandeirinhas", "Bandeirinhas"),
        ("estrelas", "Estrelas"),
        ("coracoes", "Corações"),
        ("arco-iris", "Arco-íris"),
    ];

    public static string Svg(string nome, string cor, double raioDoPapel)
    {
        var enfeite = Cores.Contraste(cor);
        var fora = raioDoPapel + 2;
        return nome switch
        {
            "costura" => Anel(cor, fora, Circulo(0, 0, 82)) +
                $"<circle r=\"90\" fill=\"none\" stroke=\"{enfeite}\" stroke-width=\"2.6\" stroke-linecap=\"round\" stroke-dasharray=\"7.6 6.54\"/>",
            "bolinhas" => Anel(cor, fora, Circulo(0, 0, 80)) +
                $"<path fill=\"{enfeite}\" d=\"{EmVolta(22, 89, (x, y, _) => Circulo(x, y, 4))}\"/>",
            "ondas" => Anel(cor, fora, Ondas(18, 88)),
            "bandeirinhas" => Anel(cor, fora, Bandeirinhas(20, 88, 72)),
            "estrelas" => Anel(cor, fora, Circulo(0, 0, 78)) +
                $"<path fill=\"{enfeite}\" d=\"{EmVolta(14, 88, (x, y, graus) => Estrela(x, y, 7.4, graus + 90))}\"/>",
            "coracoes" => Anel(cor, fora, Circulo(0, 0, 78)) + Coracoes(enfeite),
            "arco-iris" => ArcoIris(fora),
            _ => Anel(cor, fora, Circulo(0, 0, 85)),
        };
    }

    private static string Anel(string cor, double fora, string miolo) =>
        $"<path fill=\"{cor}\" fill-rule=\"evenodd\" d=\"{Circulo(0, 0, fora)}{miolo}\"/>";

    private static string EmVolta(int quantos, double raio, Func<double, double, double, string> forma) =>
        string.Concat(Enumerable.Range(0, quantos).Select(i =>
        {
            var graus = (360d * i / quantos) - 90;
            var angulo = graus * Math.PI / 180;
            return forma(raio * Math.Cos(angulo), raio * Math.Sin(angulo), graus);
        }));

    private static string Ondas(int quantas, double raio)
    {
        var corda = 2 * raio * Math.Sin(Math.PI / quantas);
        var arco = N(corda * 0.56);
        var d = new StringBuilder($"M{N(raio)} 0");
        for (var i = 1; i <= quantas; i++)
        {
            var angulo = 2 * Math.PI * i / quantas;
            d.Append($"A{arco} {arco} 0 0 0 {N(raio * Math.Cos(angulo))} {N(raio * Math.Sin(angulo))}");
        }

        return d.Append('Z').ToString();
    }

    private static string Bandeirinhas(int quantas, double fora, double dentro) =>
        "M" + string.Join('L', Enumerable.Range(0, quantas * 2).Select(i =>
        {
            var angulo = Math.PI * i / quantas;
            var raio = i % 2 == 0 ? fora : dentro;
            return $"{N(raio * Math.Cos(angulo))} {N(raio * Math.Sin(angulo))}";
        })) + "Z";

    private static string Coracoes(string cor) =>
        $"<g fill=\"{cor}\">" + EmVolta(14, 88, (x, y, graus) =>
            $"<path transform=\"translate({N(x)} {N(y)}) rotate({N(graus + 90)}) scale(.17)\" d=\"{Figurinhas.Coracao}\"/>") + "</g>";

    private static string ArcoIris(double fora)
    {
        string[] cores = ["#F0483E", "#FF8A3C", "#FFC93C", "#3CC27B", "#3E8DF5", "#7A5AE0"];
        var svg = new StringBuilder(Anel(cores[0], fora, Circulo(0, 0, 95)));
        for (var i = 1; i < cores.Length; i++)
        {
            svg.Append(Anel(cores[i], 95.4 - (4.6 * (i - 1)), Circulo(0, 0, 95 - (4.6 * i))));
        }

        return svg.ToString();
    }
}
