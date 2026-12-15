using System.Text.Json.Serialization;

namespace ServisJaya.Shared.Wire;

public sealed class SlotWriteRequest
{
	[JsonPropertyName("revisi")]
	public string Revision { get; set; } = "";

	[JsonPropertyName("revisi_asal")]
	public string BaseRevision { get; set; } = "";

	[JsonPropertyName("isi")]
	public string Content { get; set; } = "";

	[JsonPropertyName("id_akun")]
	public string AccountId { get; set; } = "";
}
