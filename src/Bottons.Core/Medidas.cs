namespace Bottons.Core;

/// <summary>
/// Diâmetro do papel de cada tamanho, em milímetros. É maior que o botton porque a borda dobra para trás. 70 e 44 são
/// as medidas usuais das máquinas de 58 e 32 mm; 37 é estimativa. Quem manda é o cortador circular do kit.
/// </summary>
public sealed record Medidas
{
    public const double DobraMinima = 4;
    public const double DobraMaxima = 24;

    public double Corte25 { get; init; } = 37;
    public double Corte32 { get; init; } = 44;
    public double Corte58 { get; init; } = 70;

    /// <summary>Corrige impressora que encolhe ou estica: 1,02 aumenta tudo em 2%.</summary>
    public double AjusteDaImpressora { get; init; } = 1;

    public double CorteDe(int tamanho) => tamanho switch
    {
        Tamanhos.Pequeno => Corte25,
        Tamanhos.Medio => Corte32,
        Tamanhos.Grande => Corte58,
        _ => throw new ArgumentOutOfRangeException(nameof(tamanho), tamanho, "A máquina só faz 25, 32 e 58 mm."),
    };

    public Medidas ComCorte(int tamanho, double corte) => tamanho switch
    {
        Tamanhos.Pequeno => this with { Corte25 = corte },
        Tamanhos.Medio => this with { Corte32 = corte },
        Tamanhos.Grande => this with { Corte58 = corte },
        _ => throw new ArgumentOutOfRangeException(nameof(tamanho), tamanho, "A máquina só faz 25, 32 e 58 mm."),
    };

    /// <summary>Raio do papel na régua da arte, em que a frente do botton tem raio 100.</summary>
    public double RaioDoCorte(int tamanho) => 100 * CorteDe(tamanho) / tamanho;
}
