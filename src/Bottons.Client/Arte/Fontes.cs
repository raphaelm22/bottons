namespace Bottons.Client.Arte;

public static class Fontes
{
    public static IReadOnlyList<(string Nome, string Rotulo, string Familia)> Todas { get; } =
    [
        ("gordinha", "Gordinha", "'Lilita One', 'Arial Rounded MT Bold', sans-serif"),
        ("redonda", "Redonda", "'Fredoka', 'Arial Rounded MT Bold', sans-serif"),
        ("cursiva", "Cursiva", "'Pacifico', 'Segoe Script', cursive"),
        ("gibi", "Gibi", "'Bangers', 'Comic Sans MS', cursive"),
        ("pixel", "Pixel", "'Press Start 2P', monospace"),
    ];

    public static string Familia(string nome) => Todas.FirstOrDefault(f => f.Nome == nome, Todas[0]).Familia;

    /// <summary>As letras de pixel são muito largas e precisam sair menores para combinar com as outras.</summary>
    public static double Corpo(string nome) => nome == "pixel" ? 20 : 34;
}
