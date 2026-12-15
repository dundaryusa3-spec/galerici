using System.Text.Json.Serialization;

namespace ServisJaya.Shared.Wire;

public sealed class RankDayResponse
{
	[JsonPropertyName("hari_terakhir")]
	public int LastDay { get; set; }

	[JsonPropertyName("karier")]
	public long Career { get; set; }

	[JsonPropertyName("minggu_terbaik")]
	public long BestWeek { get; set; }

	[JsonPropertyName("sempurna")]
	public long Perfect { get; set; }
}
