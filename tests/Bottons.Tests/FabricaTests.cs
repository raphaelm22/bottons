using System.Net;
using System.Net.Http.Json;
using Bottons.Client.Servicos;
using Bottons.Core;

namespace Bottons.Tests;

public class FabricaTests
{
    private static readonly TimeSpan Rapido = TimeSpan.FromMilliseconds(5);

    [Fact]
    public async Task Varias_mudancas_seguidas_viram_um_envio_so()
    {
        var servidor = new ServidorDeMentira();
        var fabrica = await AbrirAsync(servidor);
        var botton = new Botton { Id = Guid.NewGuid() };
        for (var i = 1; i <= 5; i++)
        {
            fabrica.Guardar(botton with { Quantidade = i });
        }

        await fabrica.EsperarGravacaoAsync();
        Assert.Equal(1, servidor.Envios);
        Assert.Equal(5, servidor.Guardados[botton.Id].Quantidade);
    }

    [Fact]
    public async Task Com_o_servidor_fora_avisa_e_envia_quando_ele_volta()
    {
        var servidor = new ServidorDeMentira();
        var fabrica = await AbrirAsync(servidor);
        servidor.Fora = true;
        var avisou = new TaskCompletionSource();
        fabrica.Mudou += () =>
        {
            if (fabrica.FalhouAoGuardar)
            {
                avisou.TrySetResult();
            }
        };

        var botton = new Botton { Id = Guid.NewGuid(), Quantidade = 3 };
        fabrica.Guardar(botton);
        await avisou.Task.WaitAsync(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken);
        Assert.Equal(3, Assert.Single(fabrica.Bottons).Quantidade);

        servidor.Fora = false;
        await fabrica.EsperarGravacaoAsync();
        Assert.False(fabrica.FalhouAoGuardar);
        Assert.Equal(3, servidor.Guardados[botton.Id].Quantidade);
    }

    [Fact]
    public async Task Trazer_de_volta_logo_depois_de_apagar_deixa_o_botton_guardado()
    {
        var servidor = new ServidorDeMentira();
        var fabrica = await AbrirAsync(servidor);
        var botton = new Botton { Id = Guid.NewGuid() };
        fabrica.Guardar(botton);
        await fabrica.EsperarGravacaoAsync();

        fabrica.Apagar(botton.Id);
        Assert.Empty(fabrica.Bottons);
        fabrica.Guardar(botton);
        await fabrica.EsperarGravacaoAsync();
        Assert.True(servidor.Guardados.ContainsKey(botton.Id));
    }

    [Fact]
    public async Task Sem_servidor_ao_abrir_diz_que_esta_sem_contato()
    {
        var fabrica = await AbrirAsync(new ServidorDeMentira { Fora = true });
        Assert.Equal(EstadoDaFabrica.SemContato, fabrica.Estado);
    }

    [Fact]
    public async Task Abre_sabendo_de_quem_e_a_fabrica() =>
        Assert.Equal("Zoé", (await AbrirAsync(new ServidorDeMentira())).Nome);

    [Fact]
    public async Task Encher_a_folha_completa_a_ultima_sem_abrir_outra()
    {
        var fabrica = await AbrirAsync(new ServidorDeMentira());
        var botton = new Botton { Id = Guid.NewGuid(), Quantidade = 2 };
        fabrica.Guardar(botton);
        fabrica.Guardar(new Botton { Id = Guid.NewGuid(), Tamanho = 32, Quantidade = 4 });

        var cheia = fabrica.QuantidadeQueEncheAFolha(botton);
        Assert.True(cheia > 2);
        fabrica.Guardar(botton with { Quantidade = cheia });
        Assert.Single(fabrica.Montagem.Folhas);
        await fabrica.EsperarGravacaoAsync();
    }

    private static async Task<Fabrica> AbrirAsync(ServidorDeMentira servidor)
    {
        var fabrica = new Fabrica(new HttpClient(servidor) { BaseAddress = new Uri("http://casa/") }, Rapido);
        await fabrica.AbrirAsync();
        return fabrica;
    }

    private sealed class ServidorDeMentira : HttpMessageHandler
    {
        public bool Fora { get; set; }
        public int Envios { get; private set; }
        public Dictionary<Guid, Botton> Guardados { get; } = [];

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (Fora)
            {
                throw new HttpRequestException("sem contato");
            }

            var caminho = request.RequestUri!.AbsolutePath;
            if (request.Method == HttpMethod.Get)
            {
                return new HttpResponseMessage
                {
                    Content = caminho.EndsWith("nome", StringComparison.Ordinal) ? new StringContent("Zoé")
                        : caminho.EndsWith("medidas", StringComparison.Ordinal) ? JsonContent.Create(new Medidas(), BottonsJson.Default.Medidas)
                        : JsonContent.Create([.. Guardados.Values], BottonsJson.Default.ListBotton),
                };
            }

            var id = Guid.Parse(caminho.Split('/')[^1]);
            if (request.Method == HttpMethod.Delete)
            {
                return new HttpResponseMessage(Guardados.Remove(id) ? HttpStatusCode.NoContent : HttpStatusCode.NotFound);
            }

            Envios++;
            Guardados[id] = (await request.Content!.ReadFromJsonAsync(BottonsJson.Default.Botton, cancellationToken))!;
            return new HttpResponseMessage(HttpStatusCode.NoContent);
        }
    }
}
