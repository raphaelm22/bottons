using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Bottons.Core;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Bottons.Tests;

public sealed class ApiTests : IDisposable
{
    private static readonly byte[] Png = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 1, 2, 3, 4];

    private readonly string _pasta = Directory.CreateTempSubdirectory("bottons-").FullName;
    private WebApplicationFactory<Program> _app;
    private HttpClient _http;

    public ApiTests() => (_app, _http) = Subir();

    public void Dispose()
    {
        _app.Dispose();
        Directory.Delete(_pasta, recursive: true);
    }

    [Fact]
    public async Task O_botton_guardado_sobrevive_a_troca_do_container()
    {
        var botton = Novo() with { Camadas = [new() { Id = Guid.NewGuid(), Conteudo = "Açaí", Curva = CurvaDoTexto.EmCima }] };
        (await Guardar(botton)).EnsureSuccessStatusCode();

        _app.Dispose();
        (_app, _http) = Subir();

        var lido = Assert.Single(await Listar());
        Assert.Equal(botton.Id, lido.Id);
        Assert.Equal("Açaí", Assert.Single(lido.Camadas).Conteudo);
        Assert.Equal(CurvaDoTexto.EmCima, lido.Camadas[0].Curva);
    }

    [Fact]
    public async Task Guardar_de_novo_atualiza_o_mesmo_botton()
    {
        var botton = Novo();
        await Guardar(botton);
        await Guardar(botton with { Quantidade = 7 });
        Assert.Equal(7, Assert.Single(await Listar()).Quantidade);
    }

    [Fact]
    public async Task Recusa_botton_invalido_e_id_trocado()
    {
        Assert.Equal(HttpStatusCode.BadRequest, (await Guardar(Novo() with { Tamanho = 44 })).StatusCode);
        var resposta = await _http.PutAsJsonAsync($"/api/bottons/{Guid.NewGuid()}", Novo(), BottonsJson.Default.Botton, Cancelar);
        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
        Assert.Empty(await Listar());
    }

    [Fact]
    public async Task Apagar_manda_para_a_lixeira_e_guardar_de_novo_desfaz()
    {
        var botton = Novo();
        await Guardar(botton);
        Assert.Equal(HttpStatusCode.NoContent, (await _http.DeleteAsync($"/api/bottons/{botton.Id}", Cancelar)).StatusCode);
        Assert.Empty(await Listar());
        Assert.True(File.Exists(Path.Combine(_pasta, "lixeira", $"{botton.Id}.json")));

        (await Guardar(botton)).EnsureSuccessStatusCode();
        Assert.Equal(botton.Id, Assert.Single(await Listar()).Id);
    }

    [Fact]
    public async Task A_imagem_enviada_volta_igual()
    {
        var arquivo = await Enviar(Png);
        var resposta = await _http.GetAsync($"/api/imagens/{arquivo}", Cancelar);
        Assert.Equal("image/png", resposta.Content.Headers.ContentType?.MediaType);
        Assert.Equal(Png, await resposta.Content.ReadAsByteArrayAsync(Cancelar));
    }

    [Theory]
    [InlineData("<svg onload='alert(1)'/>")]
    [InlineData("")]
    public async Task So_aceita_imagem_de_verdade(string conteudo)
    {
        using var corpo = new ByteArrayContent(System.Text.Encoding.UTF8.GetBytes(conteudo));
        corpo.Headers.ContentType = new MediaTypeHeaderValue("image/png");
        Assert.Equal(HttpStatusCode.UnsupportedMediaType, (await _http.PostAsync("/api/imagens", corpo, Cancelar)).StatusCode);
    }

    [Theory]
    [InlineData("/api/imagens/..%2F..%2Fmedidas.json")]
    [InlineData("/api/imagens/medidas.json")]
    [InlineData("/api/nao-existe")]
    public async Task Caminho_estranho_e_404(string caminho) =>
        Assert.Equal(HttpStatusCode.NotFound, (await _http.GetAsync(caminho, Cancelar)).StatusCode);

    [Fact]
    public async Task As_medidas_comecam_com_o_padrao_e_ficam_guardadas()
    {
        Assert.Equal(new Medidas(), await _http.GetFromJsonAsync("/api/medidas", BottonsJson.Default.Medidas, Cancelar));
        var novas = new Medidas { Corte25 = 35 };
        (await _http.PutAsJsonAsync("/api/medidas", novas, BottonsJson.Default.Medidas, Cancelar)).EnsureSuccessStatusCode();
        Assert.Equal(novas, await _http.GetFromJsonAsync("/api/medidas", BottonsJson.Default.Medidas, Cancelar));
    }

    [Theory]
    [InlineData(null, "")]
    [InlineData(" Zoé ", "Zoé")]
    public async Task O_nome_da_placa_vem_da_configuracao(string? configurado, string esperado)
    {
        using var app = _app.WithWebHostBuilder(b => b.UseSetting("Bottons:Nome", configurado));
        Assert.Equal(esperado, await app.CreateClient().GetStringAsync("/api/nome", Cancelar));
    }

    [Fact]
    public async Task A_faxina_so_leva_o_que_ninguem_usa()
    {
        var usada = await Enviar(Png);
        var solta = await Enviar(Png);
        var botton = Novo() with { Imagem = new(usada, 10, 10) };
        await Guardar(botton);
        await _http.DeleteAsync($"/api/bottons/{botton.Id}", Cancelar);

        foreach (var imagem in Directory.GetFiles(Path.Combine(_pasta, "imagens")))
        {
            File.SetLastWriteTimeUtc(imagem, DateTime.UtcNow.AddDays(-3));
        }

        _app.Dispose();
        (_app, _http) = Subir();

        Assert.Equal(HttpStatusCode.NotFound, (await _http.GetAsync($"/api/imagens/{solta}", Cancelar)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await _http.GetAsync($"/api/imagens/{usada}", Cancelar)).StatusCode);
    }

    [Fact]
    public async Task Um_arquivo_estragado_nao_derruba_a_fabrica()
    {
        await Guardar(Novo());
        await File.WriteAllTextAsync(Path.Combine(_pasta, "bottons", $"{Guid.NewGuid()}.json"), "{ quebrado", Cancelar);
        _app.Dispose();
        (_app, _http) = Subir();
        Assert.Single(await Listar());
    }

    [Fact]
    public async Task Responde_que_esta_de_pe() =>
        Assert.Equal(HttpStatusCode.OK, (await _http.GetAsync("/health", Cancelar)).StatusCode);

    private static CancellationToken Cancelar => TestContext.Current.CancellationToken;

    private static Botton Novo() => new() { Id = Guid.NewGuid(), CriadoEm = DateTimeOffset.UtcNow };

    private Task<HttpResponseMessage> Guardar(Botton botton) =>
        _http.PutAsJsonAsync($"/api/bottons/{botton.Id}", botton, BottonsJson.Default.Botton, Cancelar);

    private async Task<List<Botton>> Listar() =>
        (await _http.GetFromJsonAsync("/api/bottons", BottonsJson.Default.ListBotton, Cancelar))!;

    private async Task<string> Enviar(byte[] bytes)
    {
        using var corpo = new ByteArrayContent(bytes);
        corpo.Headers.ContentType = new MediaTypeHeaderValue("image/png");
        var resposta = await _http.PostAsync("/api/imagens", corpo, Cancelar);
        resposta.EnsureSuccessStatusCode();
        return (await resposta.Content.ReadAsStringAsync(Cancelar)).Trim('"');
    }

    private (WebApplicationFactory<Program>, HttpClient) Subir()
    {
        var app = new WebApplicationFactory<Program>().WithWebHostBuilder(b => b.UseSetting("Bottons:Dados", _pasta));
        return (app, app.CreateClient());
    }
}
