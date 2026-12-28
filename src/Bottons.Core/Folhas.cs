namespace Bottons.Core;

/// <summary>Um círculo de papel a encaixar, em milímetros.</summary>
public readonly record struct Peca(Guid Botton, double Diametro);

/// <summary>Um círculo já encaixado: centro e diâmetro, em milímetros a partir do canto da folha.</summary>
public readonly record struct Posicao(Guid Botton, double X, double Y, double Diametro);

/// <summary>Encaixa os círculos em folhas A4.</summary>
public static class Folhas
{
    public const double Largura = 210;
    public const double Altura = 297;
    public const double Margem = 8;

    /// <summary>A margem de baixo guarda a linha de conferência.</summary>
    public const double MargemDeBaixo = 16;

    /// <summary>Espaço entre dois círculos: o cortador do kit pode escapar um pouco sem invadir o vizinho.</summary>
    public const double Espaco = 4;

    private const double Folga = 1e-6;

    public static IReadOnlyList<IReadOnlyList<Posicao>> Montar(IEnumerable<Peca> pecas, double ajusteDaImpressora = 1)
    {
        var area = Area.Da(ajusteDaImpressora);
        var fila = pecas.OrderByDescending(p => p.Diametro).ToList();
        if (fila.Exists(p => p.Diametro <= 0 || p.Diametro > Math.Min(area.Largura, area.Altura)))
        {
            throw new ArgumentException("Há um círculo que não cabe na folha.", nameof(pecas));
        }

        var folhas = new List<IReadOnlyList<Posicao>>();
        while (fila.Count > 0)
        {
            var folha = MelhorFolha(fila, area);
            folhas.Add(folha);
            foreach (var posicao in folha)
            {
                fila.RemoveAt(fila.FindIndex(p => p.Botton == posicao.Botton && p.Diametro == posicao.Diametro));
            }
        }

        return folhas;
    }

    /// <summary>Quantos círculos desse diâmetro ainda entram na folha sem abrir outra.</summary>
    public static int QuantosAindaCabem(IReadOnlyList<Posicao> folha, double diametro, double ajusteDaImpressora = 1)
    {
        var area = Area.Da(ajusteDaImpressora);
        if (folha.All(p => p.Diametro == diametro))
        {
            return Grades(diametro, area).Max(g => g.Count) - folha.Count;
        }

        var ocupadas = folha.ToList();
        var antes = ocupadas.Count;
        while (Encaixar(ocupadas, diametro, area) is { } lugar)
        {
            ocupadas.Add(new Posicao(Guid.Empty, lugar.X, lugar.Y, diametro));
        }

        return ocupadas.Count - antes;
    }

    private static List<Posicao> MelhorFolha(List<Peca> fila, Area area)
    {
        // Os maiores vão em grade, que é fácil de alinhar com o cortador; os menores preenchem o que sobrou.
        var maiores = fila.TakeWhile(p => p.Diametro == fila[0].Diametro).ToList();
        var menores = fila.Skip(maiores.Count).ToList();

        List<Posicao> melhor = [];
        double melhorArea = -1;
        foreach (var grade in Grades(maiores[0].Diametro, area))
        {
            var folha = maiores.Zip(grade, (p, lugar) => new Posicao(p.Botton, lugar.X, lugar.Y, p.Diametro)).ToList();
            Preencher(folha, menores, area);

            var ocupada = folha.Sum(p => p.Diametro * p.Diametro);
            if (ocupada > melhorArea + Folga)
            {
                (melhor, melhorArea) = (folha, ocupada);
            }
        }

        return melhor;
    }

    private static void Preencher(List<Posicao> folha, List<Peca> pecas, Area area)
    {
        double? naoCabe = null;
        foreach (var peca in pecas)
        {
            if (peca.Diametro == naoCabe)
            {
                continue;
            }

            if (Encaixar(folha, peca.Diametro, area) is { } lugar)
            {
                folha.Add(new Posicao(peca.Botton, lugar.X, lugar.Y, peca.Diametro));
            }
            else
            {
                naoCabe = peca.Diametro;
            }
        }
    }

    /// <summary>
    /// As arrumações possíveis para círculos iguais: quadrada, em colmeia por linhas e em colmeia por colunas, cada
    /// colmeia apertada ou esticada até a borda. Qual rende mais depende do diâmetro.
    /// </summary>
    private static IEnumerable<List<Ponto>> Grades(double diametro, Area area)
    {
        var centros = area.Encolher(diametro / 2);
        var passo = diametro + Espaco;

        yield return Quadrada(centros, passo);
        foreach (var grade in Colmeias(centros.Largura, centros.Altura, passo))
        {
            yield return grade.ConvertAll(p => new Ponto(centros.X + p.X, centros.Y + p.Y));
        }

        foreach (var grade in Colmeias(centros.Altura, centros.Largura, passo))
        {
            yield return grade.ConvertAll(p => new Ponto(centros.X + p.Y, centros.Y + p.X));
        }
    }

    private static List<Ponto> Quadrada(Area centros, double passo)
    {
        var grade = new List<Ponto>();
        for (var y = 0d; y <= centros.Altura + Folga; y += passo)
        {
            for (var x = 0d; x <= centros.Largura + Folga; x += passo)
            {
                grade.Add(new Ponto(centros.X + x, centros.Y + y));
            }
        }

        return grade;
    }

    private static IEnumerable<List<Ponto>> Colmeias(double largura, double altura, double passo)
    {
        yield return Colmeia(largura, altura, passo, passo);
        for (var porLinha = 2; porLinha <= (int)((largura / passo) + 1); porLinha++)
        {
            var esticado = largura / (porLinha - 0.5);
            if (esticado >= passo)
            {
                yield return Colmeia(largura, altura, passo, esticado);
            }
        }
    }

    private static List<Ponto> Colmeia(double largura, double altura, double passo, double passoNaLinha)
    {
        var meio = passoNaLinha / 2;
        // Duas linhas acima, os círculos voltam a ficar alinhados: a distância entre linhas não pode cair da metade do passo.
        var entreLinhas = meio >= passo ? passo / 2 : Math.Max(passo / 2, Math.Sqrt((passo * passo) - (meio * meio)));
        var grade = new List<Ponto>();
        var linha = 0;
        for (var y = 0d; y <= altura + Folga; y += entreLinhas, linha++)
        {
            for (var x = linha % 2 == 0 ? 0 : meio; x <= largura + Folga; x += passoNaLinha)
            {
                grade.Add(new Ponto(x, y));
            }
        }

        return grade;
    }

    /// <summary>O lugar livre mais alto (e, empatando, mais à esquerda) encostado nas bordas ou nos vizinhos.</summary>
    private static Ponto? Encaixar(List<Posicao> folha, double diametro, Area area)
    {
        var centros = area.Encolher(diametro / 2);
        if (centros.Largura < 0 || centros.Altura < 0)
        {
            return null;
        }

        Ponto? melhor = null;
        foreach (var ponto in Candidatos(folha, diametro, centros))
        {
            if (melhor is { } atual && (ponto.Y > atual.Y + Folga || (ponto.Y > atual.Y - Folga && ponto.X >= atual.X)))
            {
                continue;
            }

            if (centros.Contem(ponto) && folha.TrueForAll(p => Distancia(p, ponto) >= AteEncostar(p, diametro) - Folga))
            {
                melhor = ponto;
            }
        }

        return melhor;
    }

    private static IEnumerable<Ponto> Candidatos(List<Posicao> folha, double diametro, Area centros)
    {
        double direita = centros.X + centros.Largura, baixo = centros.Y + centros.Altura;
        yield return new Ponto(centros.X, centros.Y);
        yield return new Ponto(direita, centros.Y);
        yield return new Ponto(centros.X, baixo);
        yield return new Ponto(direita, baixo);

        for (var i = 0; i < folha.Count; i++)
        {
            var a = folha[i];
            var raioA = AteEncostar(a, diametro);
            foreach (var x in (double[])[centros.X, direita])
            {
                if (Cateto(raioA, x - a.X) is { } dy)
                {
                    yield return new Ponto(x, a.Y - dy);
                    yield return new Ponto(x, a.Y + dy);
                }
            }

            foreach (var y in (double[])[centros.Y, baixo])
            {
                if (Cateto(raioA, y - a.Y) is { } dx)
                {
                    yield return new Ponto(a.X - dx, y);
                    yield return new Ponto(a.X + dx, y);
                }
            }

            for (var j = i + 1; j < folha.Count; j++)
            {
                var b = folha[j];
                var raioB = AteEncostar(b, diametro);
                double vx = b.X - a.X, vy = b.Y - a.Y;
                var distancia = Math.Sqrt((vx * vx) + (vy * vy));
                if (distancia > raioA + raioB || distancia < Folga)
                {
                    continue;
                }

                var ate = ((raioA * raioA) - (raioB * raioB) + (distancia * distancia)) / (2 * distancia);
                if (Cateto(raioA, ate) is not { } altura)
                {
                    continue;
                }

                double px = a.X + (ate * vx / distancia), py = a.Y + (ate * vy / distancia);
                yield return new Ponto(px - (altura * vy / distancia), py + (altura * vx / distancia));
                yield return new Ponto(px + (altura * vy / distancia), py - (altura * vx / distancia));
            }
        }
    }

    private static double AteEncostar(Posicao vizinho, double diametro) => ((vizinho.Diametro + diametro) / 2) + Espaco;

    private static double Distancia(Posicao a, Ponto b) =>
        Math.Sqrt(((a.X - b.X) * (a.X - b.X)) + ((a.Y - b.Y) * (a.Y - b.Y)));

    private static double? Cateto(double hipotenusa, double outro)
    {
        var quadrado = (hipotenusa * hipotenusa) - (outro * outro);
        return quadrado < 0 ? null : Math.Sqrt(quadrado);
    }

    private readonly record struct Ponto(double X, double Y);

    private readonly record struct Area(double X, double Y, double Largura, double Altura)
    {
        /// <summary>A área útil antes do ajuste: a folha impressa é multiplicada por ele, e a margem real não muda.</summary>
        public static Area Da(double ajuste) => new(
            Margem / ajuste,
            Margem / ajuste,
            (Folhas.Largura - (2 * Margem)) / ajuste,
            (Folhas.Altura - Margem - MargemDeBaixo) / ajuste);

        public Area Encolher(double raio) => new(X + raio, Y + raio, Largura - (2 * raio), Altura - (2 * raio));

        public bool Contem(Ponto p) =>
            p.X >= X - Folga && p.X <= X + Largura + Folga && p.Y >= Y - Folga && p.Y <= Y + Altura + Folga;
    }
}
