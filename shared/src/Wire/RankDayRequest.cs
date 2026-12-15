using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ServisJaya.Shared.Wire;

public sealed class RankDayRequest
{
	[JsonPropertyName("id_akun")]
	public string AccountId { get; set; } = "";

	[JsonPropertyName("id_toko")]
	public string ShopId { get; set; } = "";

	[JsonPropertyName("hari")]
	public int Day { get; set; }

	[JsonPropertyName("tingkat")]
	public string Level { get; set; } = "";

	[JsonPropertyName("tanda")]
	public int Marks { get; set; }

	[JsonPropertyName("untung")]
	public long Net { get; set; }

	[JsonPropertyName("detik_main")]
	public long PlaySeconds { get; set; }

	[JsonPropertyName("servisan")]
	public List<RankJob> Jobs { get; set; } = new List<RankJob>();

	[JsonPropertyName("tangan")]
	public int Hand { get; set; }

	[JsonPropertyName("sempurna")]
	public int Perfect { get; set; }
}
