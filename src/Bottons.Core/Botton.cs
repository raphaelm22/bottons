namespace Bottons.Core;

/// <summary>Os três moldes da máquina. O número é o diâmetro da frente do botton pronto, em milímetros.</summary>
public static class Tamanhos
{
    public const int Pequeno = 25;
    public const int Medio = 32;
    public const int Grande = 58;

    public static IReadOnlyList<int> Todos { get; } = [Pequeno, Medio, Grande];
}

/// <summary>
/// Um botton da esteira. As posições usam a frente do botton como régua: raio 100, centro em (0, 0). Assim a
/// mesma arte serve nos três tamanhos.
/// </summary>
public sealed record Botton
{
    public Guid Id { get; init; }
    public int Tamanho { get; init; } = Tamanhos.Grande;

    /// <summary>Quantas cópias vão para a folha. Zero: guardado na esteira, fora da folha.</summary>
    public int Quantidade { get; init; } = 1;

    public string CorDeFundo { get; init; } = "#FFFFFF";
    public Imagem? Imagem { get; init; }
    public Enquadramento Enquadramento { get; init; } = new();
    public string? Moldura { get; init; }
    public string CorDaMoldura { get; init; } = "#F2386F";
    public IReadOnlyList<Camada> Camadas { get; init; } = [];
    public DateTimeOffset CriadoEm { get; init; }
}

/// <summary>Imagem guardada no servidor, com o tamanho em pixels.</summary>
public sealed record Imagem(string Arquivo, int Largura, int Altura);

/// <summary>Escala: lado menor da imagem dividido pelo diâmetro da frente. X e Y: centro da imagem.</summary>
public sealed record Enquadramento
{
    public double Escala { get; init; } = 1;
    public double X { get; init; }
    public double Y { get; init; }
}

public enum TipoDeCamada
{
    Texto,
    Figurinha,
}

public enum CurvaDoTexto
{
    Reto,
    EmCima,
    Embaixo,
}

/// <summary>Um texto ou uma figurinha por cima da imagem.</summary>
public sealed record Camada
{
    public Guid Id { get; init; }
    public TipoDeCamada Tipo { get; init; }

    /// <summary>O texto escrito ou o nome da figurinha.</summary>
    public string Conteudo { get; init; } = "";

    public double X { get; init; }
    public double Y { get; init; }
    public double Escala { get; init; } = 1;
    public double Rotacao { get; init; }
    public string Fonte { get; init; } = "gordinha";
    public string Cor { get; init; } = "#FFFFFF";
    public bool Contorno { get; init; } = true;
    public CurvaDoTexto Curva { get; init; }
}
