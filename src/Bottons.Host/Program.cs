using Bottons.Core;
using Bottons.Host;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(opcoes => opcoes.Limits.MaxRequestBodySize = Deposito.TamanhoMaximoDaImagem);
builder.Services.ConfigureHttpJsonOptions(opcoes => opcoes.SerializerOptions.TypeInfoResolverChain.Insert(0, BottonsJson.Default));
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<Deposito>();
builder.Services.AddHealthChecks();

var app = builder.Build();

// Lê o que está guardado antes de aceitar visita: pasta sem permissão derruba a subida, e não o primeiro "guardar".
app.Services.GetRequiredService<Deposito>().Abrir();

app.MapStaticAssets();
app.MapHealthChecks("/health");
app.MapApi();
// O index.html aponta para arquivos com o fingerprint deste deploy: em cache, pediria os que já não existem.
app.MapFallbackToFile("index.html", new StaticFileOptions
{
    OnPrepareResponse = arquivo => arquivo.Context.Response.Headers.CacheControl = "no-cache",
});

app.Run();
