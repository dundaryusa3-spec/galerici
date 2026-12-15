using System.Text.Json.Serialization;

namespace ServisJaya.Shared.Wire;

public sealed class PlaqueInfo
{
	[JsonPropertyName("jenis")]
	public string Kind { get; set; } = "";

	[JsonPropertyName("teks")]
	public string Text { get; set; } = "";

	[JsonPropertyName("diberi")]
	public long GrantedAt { get; set; }
}
