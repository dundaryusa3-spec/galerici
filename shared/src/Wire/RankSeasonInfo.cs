using System.Text.Json.Serialization;

namespace ServisJaya.Shared.Wire;

public sealed class RankSeasonInfo
{
	[JsonPropertyName("id")]
	public int Id { get; set; }

	[JsonPropertyName("nomor")]
	public int Number { get; set; }

	[JsonPropertyName("mulai")]
	public long StartsAt { get; set; }

	[JsonPropertyName("selesai")]
	public long EndsAt { get; set; }

	[JsonPropertyName("sponsor")]
	public string Sponsor { get; set; } = "";
}
