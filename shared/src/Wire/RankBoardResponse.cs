using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ServisJaya.Shared.Wire;

public sealed class RankBoardResponse
{
	[JsonPropertyName("papan")]
	public string Board { get; set; } = "";

	[JsonPropertyName("musim")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public RankSeasonInfo? Season { get; set; }

	[JsonPropertyName("teratas")]
	public List<RankEntry> Top { get; set; } = new List<RankEntry>();

	[JsonPropertyName("saya")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public RankEntry? Me { get; set; }

	[JsonPropertyName("sekitar")]
	public List<RankEntry> Around { get; set; } = new List<RankEntry>();
}
