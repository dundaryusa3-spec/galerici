using System.Text.Json.Serialization;

namespace ServisJaya.Shared.Wire;

public sealed class SlotContent
{
	[JsonPropertyName("nomor")]
	public int Number { get; set; }

	[JsonPropertyName("revisi")]
	public string Revision { get; set; } = "";

	[JsonPropertyName("hash")]
	public string Hash { get; set; } = "";

	[JsonPropertyName("ukuran")]
	public int Size { get; set; }

	[JsonPropertyName("diperbarui")]
	public long UpdatedAt { get; set; }

	[JsonPropertyName("isi")]
	public string Content { get; set; } = "";
}
