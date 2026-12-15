using System.Text.Json.Serialization;

namespace ServisJaya.Shared.Wire;

public sealed class RankEntry
{
	[JsonPropertyName("peringkat")]
	public int Rank { get; set; }

	[JsonPropertyName("nama")]
	public string Name { get; set; } = "";

	[JsonPropertyName("skor")]
	public long Score { get; set; }

	[JsonPropertyName("saya")]
	public bool Me { get; set; }
}
