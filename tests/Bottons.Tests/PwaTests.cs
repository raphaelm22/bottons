using System.Buffers.Binary;
using System.Runtime.CompilerServices;
using System.Text.Json;

namespace Bottons.Tests;

/// <summary>O que torna a fábrica instalável no tablet. Os hashes do service worker são conferidos no CI, com a imagem no ar.</summary>
public class PwaTests
{
    private static readonly string Wwwroot = Path.GetFullPath(Path.Combine(PastaDosTestes(), "..", "..", "src", "Bottons.Client", "wwwroot"));

    [Fact]
    public void O_manifesto_abre_em_tela_cheia_e_cada_icone_tem_o_tamanho_que_anuncia()
    {
        var manifesto = JsonElement.Parse(File.ReadAllText(Path.Combine(Wwwroot, "manifest.webmanifest")));
        Assert.Equal("standalone", manifesto.GetProperty("display").GetString());
        Assert.Equal("/", manifesto.GetProperty("start_url").GetString());

        var icones = manifesto.GetProperty("icons").EnumerateArray().ToList();
        foreach (var icone in icones)
        {
            var lado = Lado(icone.GetProperty("src").GetString()!);
            Assert.Equal($"{lado}x{lado}", icone.GetProperty("sizes").GetString());
        }

        Assert.Contains(icones, i => i.GetProperty("sizes").GetString() == "192x192");
        Assert.Contains(icones, i => i.GetProperty("purpose").GetString() == "maskable");
    }

    [Fact]
    public void A_pagina_liga_o_manifesto_e_o_icone_do_iPad()
    {
        var pagina = File.ReadAllText(Path.Combine(Wwwroot, "index.html"));
        Assert.Contains("rel=\"manifest\" href=\"manifest.webmanifest\"", pagina, StringComparison.Ordinal);
        Assert.Contains("rel=\"apple-touch-icon\" href=\"icons/apple-touch-icon.png\"", pagina, StringComparison.Ordinal);
        Assert.Equal(180, Lado("icons/apple-touch-icon.png"));
    }

    // Largura e altura ficam nos bytes 16 a 23 de todo PNG.
    private static int Lado(string caminho)
    {
        var bytes = File.ReadAllBytes(Path.Combine(Wwwroot, caminho));
        var largura = BinaryPrimitives.ReadInt32BigEndian(bytes.AsSpan(16));
        Assert.Equal(largura, BinaryPrimitives.ReadInt32BigEndian(bytes.AsSpan(20)));
        return largura;
    }

    private static string PastaDosTestes([CallerFilePath] string arquivo = "") => Path.GetDirectoryName(arquivo)!;
}
