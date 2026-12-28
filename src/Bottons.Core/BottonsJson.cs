using System.Text.Json;
using System.Text.Json.Serialization;

namespace Bottons.Core;

/// <summary>Serialização gerada na compilação: o WASM publicado é enxugado e não teria a reflexão.</summary>
[JsonSourceGenerationOptions(JsonSerializerDefaults.Web, UseStringEnumConverter = true)]
[JsonSerializable(typeof(Botton))]
[JsonSerializable(typeof(List<Botton>))]
[JsonSerializable(typeof(Medidas))]
[JsonSerializable(typeof(Imagem))]
public sealed partial class BottonsJson : JsonSerializerContext;
