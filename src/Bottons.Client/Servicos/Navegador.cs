using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Bottons.Client.Servicos;

/// <summary>O que só o JavaScript alcança: colar, arrastar, gestos na arte e a janela de impressão.</summary>
public sealed class Navegador(IJSRuntime js)
{
    private Task<IJSObjectReference>? _modulo;

    public async Task<IJSObjectReference> ReceberImagensAsync<T>(DotNetObjectReference<T> tela)
        where T : class => await (await Modulo()).InvokeAsync<IJSObjectReference>("receberImagens", tela);

    public async Task<IJSObjectReference> MontarPalcoAsync<T>(ElementReference svg, DotNetObjectReference<T> palco)
        where T : class => await (await Modulo()).InvokeAsync<IJSObjectReference>("montarPalco", svg, palco);

    public async Task PrepararAlavancaAsync(ElementReference botao) =>
        await (await Modulo()).InvokeVoidAsync("prepararAlavanca", botao);

    public async Task<bool> PodeColarAsync() => await (await Modulo()).InvokeAsync<bool>("podeColar");

    public async Task InstalarAppAsync() => await (await Modulo()).InvokeVoidAsync("instalarApp");

    public async Task<bool> TemVersaoNovaAsync() => await (await Modulo()).InvokeAsync<bool>("temVersaoNova");

    public async Task ImprimirAsync(ElementReference botao) =>
        await (await Modulo()).InvokeVoidAsync("imprimir", botao);

    public async Task FocarAsync(string seletor) => await (await Modulo()).InvokeVoidAsync("focar", seletor);

    private Task<IJSObjectReference> Modulo() =>
        _modulo ??= js.InvokeAsync<IJSObjectReference>("import", "./js/fabrica.js").AsTask();
}
