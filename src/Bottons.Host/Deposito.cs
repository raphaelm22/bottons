using System.Collections.Concurrent;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Bottons.Core;

namespace Bottons.Host;

/// <summary>
/// Guarda tudo em arquivos numa pasta (em produção, /opt/bottons/dados): um JSON por botton, as imagens e as medidas.
/// Cabe num backup de copiar e colar e dispensa banco.
/// </summary>
internal sealed partial class Deposito(IConfiguration configuracao, TimeProvider relogio, ILogger<Deposito> log) : IDisposable
{
    public const int TamanhoMaximoDaImagem = 15 * 1024 * 1024;

    private static readonly TimeSpan TempoNaLixeira = TimeSpan.FromDays(30);
    private static readonly TimeSpan TempoDaImagemSolta = TimeSpan.FromDays(1);

    private readonly string _raiz = Path.GetFullPath(configuracao["Bottons:Dados"] ?? "dados");
    private readonly ConcurrentDictionary<Guid, Botton> _bottons = new();
    private readonly SemaphoreSlim _escrita = new(1, 1);

    public Medidas Medidas { get; private set; } = new();

    private string PastaDosBottons => Path.Combine(_raiz, "bottons");
    private string PastaDaLixeira => Path.Combine(_raiz, "lixeira");
    private string PastaDasImagens => Path.Combine(_raiz, "imagens");
    private string ArquivoDasMedidas => Path.Combine(_raiz, "medidas.json");

    public void Abrir()
    {
        Directory.CreateDirectory(PastaDosBottons);
        Directory.CreateDirectory(PastaDaLixeira);
        Directory.CreateDirectory(PastaDasImagens);

        Medidas = Ler(ArquivoDasMedidas, BottonsJson.Default.Medidas) ?? new Medidas();
        foreach (var arquivo in Directory.EnumerateFiles(PastaDosBottons, "*.json"))
        {
            if (Ler(arquivo, BottonsJson.Default.Botton) is { } botton)
            {
                _bottons[botton.Id] = botton;
            }
        }

        Faxina();
    }

    public List<Botton> Listar() => [.. _bottons.Values.OrderByDescending(b => b.CriadoEm)];

    public Task GuardarAsync(Botton botton) => ComTravaAsync(async () =>
    {
        await GravarAsync(CaminhoDo(PastaDosBottons, botton.Id), botton, BottonsJson.Default.Botton);
        _bottons[botton.Id] = botton;
        return true;
    });

    public Task<bool> ApagarAsync(Guid id) => ComTravaAsync(() =>
    {
        if (!_bottons.TryRemove(id, out _))
        {
            return Task.FromResult(false);
        }

        var destino = CaminhoDo(PastaDaLixeira, id);
        File.Move(CaminhoDo(PastaDosBottons, id), destino, overwrite: true);
        // A data passa a ser a de quando foi para a lixeira: é dela que a faxina conta os 30 dias.
        File.SetLastWriteTimeUtc(destino, relogio.GetUtcNow().UtcDateTime);
        return Task.FromResult(true);
    });

    public Task GuardarMedidasAsync(Medidas medidas) => ComTravaAsync(async () =>
    {
        await GravarAsync(ArquivoDasMedidas, medidas, BottonsJson.Default.Medidas);
        Medidas = medidas;
        return true;
    });

    /// <summary>O nome do arquivo guardado, ou null se os bytes não forem PNG, JPEG nem WebP.</summary>
    public async Task<string?> GuardarImagemAsync(byte[] bytes)
    {
        if (Extensao(bytes) is not { } extensao)
        {
            return null;
        }

        var arquivo = $"{Guid.NewGuid():N}.{extensao}";
        await File.WriteAllBytesAsync(Path.Combine(PastaDasImagens, arquivo), bytes);
        return arquivo;
    }

    public (string Caminho, string Tipo)? AcharImagem(string arquivo)
    {
        if (!Validacao.EhArquivo(arquivo))
        {
            return null;
        }

        var caminho = Path.Combine(PastaDasImagens, arquivo);
        return File.Exists(caminho) ? (caminho, Path.GetExtension(arquivo) switch
        {
            ".png" => "image/png",
            ".jpg" => "image/jpeg",
            _ => "image/webp",
        }) : null;
    }

    public void Dispose() => _escrita.Dispose();

    /// <summary>Esvazia o que está há mais de 30 dias na lixeira e as imagens que nenhum botton usa.</summary>
    private void Faxina()
    {
        var agora = relogio.GetUtcNow().UtcDateTime;
        var usadas = _bottons.Values.Select(b => b.Imagem?.Arquivo).ToHashSet();
        foreach (var arquivo in Directory.EnumerateFiles(PastaDaLixeira, "*.json"))
        {
            if (agora - File.GetLastWriteTimeUtc(arquivo) > TempoNaLixeira)
            {
                File.Delete(arquivo);
            }
            else
            {
                usadas.Add(Ler(arquivo, BottonsJson.Default.Botton)?.Imagem?.Arquivo);
            }
        }

        // Um botton ilegível pode usar qualquer uma delas: nesse caso nenhuma imagem é apagada.
        if (_bottons.Count != Directory.EnumerateFiles(PastaDosBottons, "*.json").Count())
        {
            return;
        }

        foreach (var imagem in Directory.EnumerateFiles(PastaDasImagens))
        {
            if (!usadas.Contains(Path.GetFileName(imagem)) && agora - File.GetLastWriteTimeUtc(imagem) > TempoDaImagemSolta)
            {
                File.Delete(imagem);
            }
        }
    }

    private async Task<T> ComTravaAsync<T>(Func<Task<T>> acao)
    {
        await _escrita.WaitAsync();
        try
        {
            return await acao();
        }
        finally
        {
            _escrita.Release();
        }
    }

    private T? Ler<T>(string caminho, JsonTypeInfo<T> tipo)
        where T : class
    {
        if (!File.Exists(caminho))
        {
            return null;
        }

        try
        {
            using var arquivo = File.OpenRead(caminho);
            return JsonSerializer.Deserialize(arquivo, tipo);
        }
        catch (JsonException erro)
        {
            LogIlegivel(erro, caminho);
            return null;
        }
    }

    /// <summary>Grava ao lado e troca: faltar luz no meio não deixa um arquivo pela metade.</summary>
    private static async Task GravarAsync<T>(string caminho, T valor, JsonTypeInfo<T> tipo)
    {
        var provisorio = caminho + ".tmp";
        await using (var arquivo = File.Create(provisorio))
        {
            await JsonSerializer.SerializeAsync(arquivo, valor, tipo);
            arquivo.Flush(flushToDisk: true);
        }

        File.Move(provisorio, caminho, overwrite: true);
    }

    private static string CaminhoDo(string pasta, Guid id) => Path.Combine(pasta, $"{id}.json");

    private static string? Extensao(ReadOnlySpan<byte> bytes)
    {
        if (bytes.StartsWith((ReadOnlySpan<byte>)[0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]))
        {
            return "png";
        }

        if (bytes.StartsWith((ReadOnlySpan<byte>)[0xFF, 0xD8, 0xFF]))
        {
            return "jpg";
        }

        return bytes.Length > 12 && bytes.StartsWith("RIFF"u8) && bytes[8..].StartsWith("WEBP"u8) ? "webp" : null;
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "Arquivo ilegível, ignorado: {Caminho}")]
    private partial void LogIlegivel(Exception erro, string caminho);
}
