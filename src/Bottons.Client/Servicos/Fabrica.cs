using System.Net.Http.Json;
using Bottons.Core;

namespace Bottons.Client.Servicos;

public enum EstadoDaFabrica
{
    Abrindo,
    Aberta,
    SemContato,
}

/// <summary>As folhas montadas e quantos bottons de cada tamanho ainda entram na última.</summary>
public sealed record Montagem(IReadOnlyList<IReadOnlyList<Posicao>> Folhas, IReadOnlyDictionary<int, int> AindaCabem);

/// <summary>
/// Tudo o que a tela mostra. Cada mudança aparece na hora e vai para o servidor em seguida; sem contato com ele, a
/// mudança fica na fila e é enviada de novo até conseguir.
/// </summary>
public sealed class Fabrica(HttpClient http, TimeSpan? espera = null)
{
    private readonly TimeSpan _espera = espera ?? TimeSpan.FromMilliseconds(500);
    private readonly List<Botton> _bottons = [];

    // null: apagar. O último pedido de cada botton vale.
    private readonly Dictionary<Guid, Botton?> _fila = [];
    private Task _gravacao = Task.CompletedTask;
    private string? _chaveDaMontagem;
    private Montagem? _montagem;

    public event Action? Mudou;

    public EstadoDaFabrica Estado { get; private set; }
    public bool FalhouAoGuardar { get; private set; }
    public bool TemPorGuardar => _fila.Count > 0;

    /// <summary>De quem é a fábrica, para a placa. Vazio: a placa não diz de quem é.</summary>
    public string Nome { get; private set; } = "";
    public Medidas Medidas { get; private set; } = new();
    public IReadOnlyList<Botton> Bottons => _bottons;
    public int TotalNaFolha => _bottons.Sum(b => b.Quantidade);

    public Montagem Montagem
    {
        get
        {
            var naFolha = _bottons.Where(b => b.Quantidade > 0).ToList();
            var chave = $"{Medidas}{string.Concat(naFolha.Select(b => $"|{b.Id}:{b.Tamanho}x{b.Quantidade}"))}";
            if (_montagem is null || chave != _chaveDaMontagem)
            {
                (_montagem, _chaveDaMontagem) = (Montar(naFolha), chave);
            }

            return _montagem;
        }
    }

    public Botton? Achar(Guid id) => _bottons.Find(b => b.Id == id);

    public async Task AbrirAsync()
    {
        Estado = EstadoDaFabrica.Abrindo;
        Mudou?.Invoke();
        Estado = await LerAsync() ? EstadoDaFabrica.Aberta : EstadoDaFabrica.SemContato;
        Mudou?.Invoke();
    }

    /// <summary>Busca o que foi feito no outro aparelho. Com algo ainda por enviar, espera a próxima vez.</summary>
    public async Task AtualizarAsync()
    {
        if (Estado == EstadoDaFabrica.Aberta && _fila.Count == 0 && await LerAsync())
        {
            Mudou?.Invoke();
        }
    }

    public void Guardar(Botton botton)
    {
        var indice = _bottons.FindIndex(b => b.Id == botton.Id);
        if (indice < 0)
        {
            var lugar = _bottons.FindIndex(b => b.CriadoEm < botton.CriadoEm);
            _bottons.Insert(lugar < 0 ? _bottons.Count : lugar, botton);
        }
        else
        {
            _bottons[indice] = botton;
        }

        Enfileirar(botton.Id, botton);
    }

    public void Apagar(Guid id)
    {
        if (_bottons.RemoveAll(b => b.Id == id) > 0)
        {
            Enfileirar(id, null);
        }
    }

    public async Task GuardarMedidasAsync(Medidas medidas)
    {
        var resposta = await http.PutAsJsonAsync("api/medidas", medidas, BottonsJson.Default.Medidas);
        resposta.EnsureSuccessStatusCode();
        Medidas = medidas;
        Mudou?.Invoke();
    }

    /// <summary>A quantidade que completa a última folha com cópias deste botton.</summary>
    public int QuantidadeQueEncheAFolha(Botton botton) =>
        Math.Min(Validacao.QuantidadeMaxima, botton.Quantidade + Montagem.AindaCabem[botton.Tamanho]);

    /// <summary>Termina quando não há mais nada por enviar.</summary>
    public Task EsperarGravacaoAsync() => _gravacao;

    private Montagem Montar(List<Botton> naFolha)
    {
        var pecas = naFolha.SelectMany(b => Enumerable.Repeat(new Peca(b.Id, Medidas.CorteDe(b.Tamanho)), b.Quantidade));
        var folhas = Folhas.Montar(pecas, Medidas.AjusteDaImpressora);
        IReadOnlyList<Posicao> ultima = folhas.Count > 0 ? folhas[^1] : [];
        return new Montagem(folhas, Tamanhos.Todos.ToDictionary(
            t => t,
            t => Folhas.QuantosAindaCabem(ultima, Medidas.CorteDe(t), Medidas.AjusteDaImpressora)));
    }

    private async Task<bool> LerAsync()
    {
        try
        {
            var nome = await http.GetStringAsync("api/nome");
            var medidas = await http.GetFromJsonAsync("api/medidas", BottonsJson.Default.Medidas);
            var bottons = await http.GetFromJsonAsync("api/bottons", BottonsJson.Default.ListBotton);
            Nome = nome;
            if (_fila.Count == 0)
            {
                Medidas = medidas ?? new Medidas();
                _bottons.Clear();
                _bottons.AddRange(bottons ?? []);
            }

            return true;
        }
        catch (Exception erro) when (erro is HttpRequestException or TaskCanceledException or System.Text.Json.JsonException)
        {
            return false;
        }
    }

    private void Enfileirar(Guid id, Botton? botton)
    {
        _fila[id] = botton;
        if (_gravacao.IsCompleted)
        {
            _gravacao = EsvaziarFilaAsync();
        }

        Mudou?.Invoke();
    }

    private async Task EsvaziarFilaAsync()
    {
        while (_fila.Count > 0)
        {
            // Junta as mudanças de um arrasto ou de vários toques seguidos num envio só.
            await Task.Delay(FalhouAoGuardar ? _espera * 6 : _espera);
            var falhou = false;
            foreach (var (id, botton) in _fila.ToList())
            {
                if (!await EnviarAsync(id, botton))
                {
                    falhou = true;
                    break;
                }

                if (_fila.TryGetValue(id, out var atual) && ReferenceEquals(atual, botton))
                {
                    _fila.Remove(id);
                }
            }

            if (falhou != FalhouAoGuardar)
            {
                FalhouAoGuardar = falhou;
                Mudou?.Invoke();
            }
        }
    }

    private async Task<bool> EnviarAsync(Guid id, Botton? botton)
    {
        try
        {
            using var resposta = botton is null
                ? await http.DeleteAsync($"api/bottons/{id}")
                : await http.PutAsJsonAsync($"api/bottons/{id}", botton, BottonsJson.Default.Botton);
            // 404 ao apagar: já não estava lá. 400: insistir não resolve, e travaria a fila dos outros.
            return resposta.IsSuccessStatusCode || (int)resposta.StatusCode is 400 or 404;
        }
        catch (Exception erro) when (erro is HttpRequestException or TaskCanceledException)
        {
            return false;
        }
    }
}
