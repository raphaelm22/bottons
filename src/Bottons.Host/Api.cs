using Bottons.Core;

namespace Bottons.Host;

/// <summary>
/// Sem login, por decisão: só a rede de casa chega aqui. Nada de CORS, e toda escrita usa um método ou tipo de conteúdo
/// que o navegador só envia da própria página, então um site de fora não consegue gravar.
/// </summary>
internal static class Api
{
    public static void MapApi(this WebApplication app)
    {
        var api = app.MapGroup("/api");

        api.MapGet("/bottons", (Deposito deposito) => deposito.Listar());
        api.MapPut("/bottons/{id:guid}", async (Guid id, Botton botton, Deposito deposito) =>
        {
            var erros = Validacao.Conferir(botton);
            if (id != botton.Id || erros.Count > 0)
            {
                return Results.Problem(string.Join(' ', erros), statusCode: StatusCodes.Status400BadRequest);
            }

            await deposito.GuardarAsync(botton);
            return Results.NoContent();
        });
        api.MapDelete("/bottons/{id:guid}", async (Guid id, Deposito deposito) =>
            await deposito.ApagarAsync(id) ? Results.NoContent() : Results.NotFound());

        api.MapPost("/imagens", async (HttpRequest pedido, Deposito deposito) =>
        {
            // Um formulário de outro site só consegue mandar text/plain e afins, nunca image/*.
            if (pedido.ContentType?.StartsWith("image/", StringComparison.Ordinal) is not true)
            {
                return Results.StatusCode(StatusCodes.Status415UnsupportedMediaType);
            }

            using var memoria = new MemoryStream();
            await pedido.Body.CopyToAsync(memoria, pedido.HttpContext.RequestAborted);
            return await deposito.GuardarImagemAsync(memoria.ToArray()) is { } arquivo
                ? Results.Text(arquivo)
                : Results.StatusCode(StatusCodes.Status415UnsupportedMediaType);
        });
        api.MapGet("/imagens/{arquivo}", (string arquivo, HttpResponse resposta, Deposito deposito) =>
        {
            if (deposito.AcharImagem(arquivo) is not { } imagem)
            {
                return Results.NotFound();
            }

            // O nome nunca é reaproveitado, então o navegador pode guardar para sempre.
            resposta.Headers.CacheControl = "public, max-age=31536000, immutable";
            resposta.Headers.XContentTypeOptions = "nosniff";
            return Results.File(imagem.Caminho, imagem.Tipo);
        });

        // De quem é a fábrica: aparece na placa. Fica na configuração, e não no código, porque o código é público.
        api.MapGet("/nome", (IConfiguration configuracao) => Results.Text(configuracao["Bottons:Nome"]?.Trim() ?? ""));

        api.MapGet("/medidas", (Deposito deposito) => deposito.Medidas);
        api.MapPut("/medidas", async (Medidas medidas, Deposito deposito) =>
        {
            var erros = Validacao.Conferir(medidas);
            if (erros.Count > 0)
            {
                return Results.Problem(string.Join(' ', erros), statusCode: StatusCodes.Status400BadRequest);
            }

            await deposito.GuardarMedidasAsync(medidas);
            return Results.NoContent();
        });

        api.MapFallback("/{**caminho}", () => Results.NotFound());
    }
}
