using static Bottons.Client.Arte.Traco;

namespace Bottons.Client.Arte;

/// <summary>
/// Figurinhas desenhadas para a fábrica, numa caixa de 100 × 100 com o centro em (0, 0). A silhueta vira a borda branca
/// de adesivo recortado.
/// </summary>
public sealed record Figurinha(string Nome, string Rotulo, string Silhueta, string Desenho, double Borda = 11)
{
    public string Svg =>
        $"<path d=\"{Silhueta}\" fill=\"#fff\" stroke=\"#fff\" stroke-width=\"{N(Borda)}\" stroke-linejoin=\"round\" stroke-linecap=\"round\"/>{Desenho}";
}

public static class Figurinhas
{
    public const string Coracao = "M0 42C-32 19-46 1-46-16C-46-32-35-42-22-42C-12-42-4-37 0-29C4-37 12-42 22-42C35-42 46-32 46-16C46 1 32 19 0 42Z";

    private const string Tinta = Cores.Tinta;
    private const string Coroa = "M-40-20L-20 2L0-34L20 2L40-20L33 32H-33Z";
    private const string Nuvem = "M-28 28A19 19 0 0 1-34-9A24 24 0 0 1 9-24A19 19 0 0 1 36-7A18 18 0 0 1 30 28Z";
    private const string Gato = "M-38-42Q-41-46-36-45L-14-31A48 42 0 0 1 14-31L36-45Q41-46 38-42L41-6A42 36 0 0 1-41-6Z";
    private const string Raio = "M10-46L-30 7H-6L-13 46L30-12H5Z";
    private const string Lua = "M12-45A46 46 0 1 0 43 24A38 38 0 1 1 12-45Z";
    private const string Asas = "M0-4C-8-38-44-46-46-22C-47-4-22 6 0 3C22 6 47-4 46-22C44-46 8-38 0-4ZM0 2C-22 4-38 16-34 31C-29 45-8 33 0 10C8 33 29 45 34 31C38 16 22 4 0 2Z";
    private const string Laco = "M-6 4L-24 42L-10 37L0 14L10 37L24 42L6 4ZM0-6C-14-30-46-38-46-14V8C-46 32-14 22 0-2C14 22 46 32 46 8V-14C46-38 14-30 0-6Z";
    private const string Oculos = "M-47-16H-5Q-2-16-2-12Q0-14 2-12Q2-16 5-16H47V0A21 21 0 0 1 5 0V-5H-5V0A21 21 0 0 1-47 0Z";
    private const string Casquinha = "M-22 4H22L0 48Z";
    private const string Anel = "M-44 16A47 14-20 1 1 44-16A47 14-20 1 1-44 16Z";

    public static IReadOnlyList<Figurinha> Todas { get; } =
    [
        new("coracao", "Coração", Coracao,
            $"<path d=\"{Coracao}\" fill=\"#F2386F\"/><path d=\"M-34-16C-34-26-28-31-21-31\" {Linha("#fff", 6)} opacity=\".75\"/>"),
        new("estrela", "Estrela", Estrela(0, 3, 42),
            $"<path d=\"{Estrela(0, 3, 42)}\" fill=\"#FFC93C\" stroke=\"#FFC93C\" stroke-width=\"9\" stroke-linejoin=\"round\"/>{Rosto(0, 2)}", 20),
        new("coroa", "Coroa", Coroa,
            $"<path d=\"{Coroa}\" fill=\"#FFC93C\" stroke=\"#FFC93C\" stroke-width=\"7\" stroke-linejoin=\"round\"/><path d=\"M-34 21H34L33 34H-33Z\" fill=\"#F09A1C\"/>" +
            $"<path d=\"{Circulo(0, -35, 6)}{Circulo(-40, -21, 5)}{Circulo(40, -21, 5)}\" fill=\"#F2386F\"/><path d=\"{Circulo(0, 27, 4.6)}\" fill=\"#fff\"/><path d=\"{Circulo(-18, 27, 4)}{Circulo(18, 27, 4)}\" fill=\"#3EC6C8\"/>", 19),
        new("laco", "Laço", Laco,
            $"<path d=\"M-6 4L-24 42L-10 37L0 14L10 37L24 42L6 4Z\" fill=\"#E2497C\"/><path d=\"M0-6C-14-30-46-38-46-14V8C-46 32-14 22 0-2C14 22 46 32 46 8V-14C46-38 14-30 0-6Z\" fill=\"#FF7FA5\"/>" +
            $"<path d=\"M-15-8Q-26-14-34-13M-15 3Q-26 9-34 8M15-8Q26-14 34-13M15 3Q26 9 34 8\" {Linha("#E2497C", 4)}/><rect x=\"-11\" y=\"-16\" width=\"22\" height=\"25\" rx=\"9\" fill=\"#C9164F\"/>"),
        new("oculos", "Óculos", Oculos,
            $"<path d=\"{Oculos}\" fill=\"{Tinta}\"/><path d=\"M-39-9H-12V-1A13.500 13.500 0 0 1-39-1ZM12-9H39V-1A13.500 13.500 0 0 1 12-1Z\" fill=\"#7A5AE0\"/>" +
            $"<path d=\"M-34 2L-25-7M17 2L26-7\" {Linha("#fff", 4)} opacity=\".8\"/>"),
        new("arco-iris", "Arco-íris", "M-45 22A45 45 0 0 1 45 22V30H-45Z",
            $"<path d=\"M-40 24A40 40 0 0 1 40 24\" {Linha("#F0483E", 10)}/><path d=\"M-30.500 24A30.500 30.500 0 0 1 30.500 24\" {Linha("#FFC93C", 10)}/><path d=\"M-21 24A21 21 0 0 1 21 24\" {Linha("#3CC27B", 10)}/><path d=\"M-11.500 24A11.500 11.500 0 0 1 11.500 24\" {Linha("#3E8DF5", 10)}/>" +
            $"<path d=\"{Circulo(-38, 25, 10)}{Circulo(-25, 21, 12)}{Circulo(-13, 27, 8)}{Circulo(38, 25, 10)}{Circulo(25, 21, 12)}{Circulo(13, 27, 8)}\" fill=\"#DDF0FB\"/>"),
        new("nuvem", "Nuvem", Nuvem, $"<path d=\"{Nuvem}\" fill=\"#8FD3F5\"/>{Rosto(0, 4)}"),
        new("flor", "Flor", Petalas(24, 17) + Circulo(0, 0, 20),
            $"<path d=\"{Petalas(24, 17)}{Circulo(0, 0, 20)}\" fill=\"#FF7FA5\"/><path d=\"{Circulo(0, 0, 16)}\" fill=\"#FFC93C\"/>{Rosto(0, -1, 0.72)}"),
        new("gatinho", "Gatinho", Gato,
            $"<path d=\"{Gato}\" fill=\"#FFB35C\"/><path d=\"M-32-35L-20-27L-31-15ZM32-35L20-27L31-15Z\" fill=\"#FF7FA5\"/><path d=\"M0-34V-22M-9-32V-25M9-32V-25\" {Linha("#E88A2A", 4)}/>" +
            $"<ellipse cx=\"-17\" cy=\"-3\" rx=\"5\" ry=\"6.500\" fill=\"{Tinta}\"/><ellipse cx=\"17\" cy=\"-3\" rx=\"5\" ry=\"6.500\" fill=\"{Tinta}\"/><path d=\"{Circulo(-15.4, -5.4, 1.8)}{Circulo(18.6, -5.4, 1.8)}\" fill=\"#fff\"/>" +
            $"<path d=\"M-4 6H4L0 10Z\" fill=\"#E2497C\" stroke=\"#E2497C\" stroke-width=\"2\" stroke-linejoin=\"round\"/><path d=\"M0 11Q-3 17-8 15M0 11Q3 17 8 15M-26 8L-42 5M-26 13L-41 16M26 8L42 5M26 13L41 16\" {Linha(Tinta, 2.4)}/>"),
        new("raio", "Raio", Raio, $"<path d=\"{Raio}\" fill=\"#FFC93C\" stroke=\"#FFC93C\" stroke-width=\"5\" stroke-linejoin=\"round\"/><path d=\"M4-30L-14-6\" {Linha("#fff", 5)} opacity=\".75\"/>", 16),
        new("sol", "Sol", Raios(30, 43) + Circulo(0, 0, 27),
            $"<path d=\"{Raios(30, 43)}\" {Linha("#FF8A3C", 9)}/><path d=\"{Circulo(0, 0, 27)}\" fill=\"#FFC93C\"/>{Rosto(0, 0)}", 19),
        new("lua", "Lua", Lua, $"<path d=\"{Lua}\" fill=\"#9C84EE\"/><path d=\"{Estrela(20, -14, 12)}\" fill=\"#FFC93C\"/><path d=\"{Estrela(34, 6, 6)}\" fill=\"#FFC93C\"/><path d=\"{Circulo(-24, 8, 5)}{Circulo(-10, 29, 4)}{Circulo(-20, -15, 3)}\" fill=\"#7A5AE0\"/>"),
        new("borboleta", "Borboleta", Asas + "M-10-34L-4-14H4L10-34",
            $"<path d=\"{Asas}\" fill=\"#7A5AE0\"/><path d=\"{Circulo(-28, -21, 9)}{Circulo(28, -21, 9)}\" fill=\"#FFC93C\"/><path d=\"{Circulo(-20, 25, 6)}{Circulo(20, 25, 6)}\" fill=\"#FF7FA5\"/>" +
            $"<path d=\"M-3-16Q-5-29-11-33M3-16Q5-29 11-33\" {Linha(Tinta, 3)}/><rect x=\"-5\" y=\"-20\" width=\"10\" height=\"42\" rx=\"5\" fill=\"{Tinta}\"/>"),
        new("brilhos", "Brilhos", Brilho(-8, 6, 36) + Brilho(28, -28, 17) + Brilho(29, 30, 12),
            $"<path d=\"{Brilho(-8, 6, 36)}\" fill=\"#FFC93C\"/><path d=\"{Brilho(28, -28, 17)}\" fill=\"#FF7FA5\"/><path d=\"{Brilho(29, 30, 12)}\" fill=\"#3EC6C8\"/>"),
        new("rosquinha", "Rosquinha", Circulo(0, 0, 44),
            $"<path d=\"{Circulo(0, 0, 44)}{Circulo(0, 0, 12)}\" fill=\"#E0A264\" fill-rule=\"evenodd\"/><path d=\"M0-38C18-39 36-25 38-6C39 6 32 8 31 17C30 27 20 26 13 32C6 38-4 35-11 34C-20 32-25 29-29 20C-32 13-39 9-38-3C-36-24-19-37 0-38Z{Circulo(0, 0, 16)}\" fill=\"#FF7FA5\" fill-rule=\"evenodd\"/>" +
            $"<path d=\"M-22-18L-17-23\" {Linha("#fff", 4)}/><path d=\"M6-28L13-26\" {Linha("#FFC93C", 4)}/><path d=\"M26-10L27-3\" {Linha("#3EC6C8", 4)}/><path d=\"M22 15L17 20\" {Linha("#fff", 4)}/><path d=\"M-4 26L3 27\" {Linha("#7A5AE0", 4)}/><path d=\"M-27 4L-24 10\" {Linha("#FFC93C", 4)}/>"),
        new("sorvete", "Sorvete", Casquinha + Circulo(0, -14, 27),
            $"<path d=\"{Casquinha}\" fill=\"#E0A264\" stroke=\"#E0A264\" stroke-width=\"4\" stroke-linejoin=\"round\"/><path d=\"M-12 8L6 34M12 8L-6 34\" {Linha("#B97A3E", 3)}/>" +
            $"<path d=\"M-28-10A28 28 0 0 1 28-10C28 0 18 0 17 4C15 11 7 11 6 4C4-1-3 0-4 6C-6 13-15 11-16 4C-17-1-28 0-28-10Z\" fill=\"#FF7FA5\"/><path d=\"{Circulo(0, -39, 7)}\" fill=\"#F0483E\"/><path d=\"M-18-14Q-16-25-7-28\" {Linha("#fff", 5)} opacity=\".75\"/>"),
        new("cereja", "Cereja", Circulo(-20, 22, 19) + Circulo(20, 24, 19) + "M-18 6Q-12-24 8-38Q14-10 20 8",
            $"<path d=\"M-18 6Q-12-24 8-38Q8-12 20 8\" {Linha("#2E9E62", 5)}/><path d=\"M8-38Q28-46 40-28Q22-18 8-38Z\" fill=\"#3CC27B\"/><path d=\"{Circulo(-20, 22, 19)}{Circulo(20, 24, 19)}\" fill=\"#F0483E\"/><path d=\"M-30 18Q-28 11-22 10M10 20Q12 13 18 12\" {Linha("#fff", 5)} opacity=\".75\"/>"),
        new("planeta", "Planeta", Circulo(0, 0, 28) + Anel,
            $"<path d=\"{Circulo(0, 0, 28)}\" fill=\"#3EC6C8\"/><path d=\"M-20-14Q-4-8 18-17M-23 7Q-6 13 22 1\" {Linha("#2BA3A8", 5)}/>" +
            $"<path d=\"M-26.500 10A47 14-20 1 0 26.500-10\" {Linha("#FFC93C", 6)}/>"),
    ];

    public static Figurinha? Achar(string nome) => Todas.FirstOrDefault(f => f.Nome == nome);

    private static string Linha(string cor, double largura) =>
        $"fill=\"none\" stroke=\"{cor}\" stroke-width=\"{N(largura)}\" stroke-linecap=\"round\" stroke-linejoin=\"round\"";

    private static string Rosto(double x, double y, double escala = 1) =>
        $"<g transform=\"translate({N(x)} {N(y)}) scale({N(escala)})\"><path d=\"{Circulo(-10, -2, 3.4)}{Circulo(10, -2, 3.4)}\" fill=\"{Tinta}\"/><path d=\"M-6 5Q0 11 6 5\" {Linha(Tinta, 3)}/><path d=\"{Circulo(-17, 5, 3.6)}{Circulo(17, 5, 3.6)}\" fill=\"#F2386F\" opacity=\".45\"/></g>";

    private static string Petalas(double distancia, double raio) =>
        string.Concat(Enumerable.Range(0, 5).Select(i =>
        {
            var angulo = ((72 * i) - 90) * Math.PI / 180;
            return Circulo(distancia * Math.Cos(angulo), distancia * Math.Sin(angulo), raio);
        }));

    private static string Raios(double de, double ate) =>
        string.Concat(Enumerable.Range(0, 8).Select(i =>
        {
            var angulo = 45 * i * Math.PI / 180;
            return $"M{N(de * Math.Cos(angulo))} {N(de * Math.Sin(angulo))}L{N(ate * Math.Cos(angulo))} {N(ate * Math.Sin(angulo))}";
        }));
}
