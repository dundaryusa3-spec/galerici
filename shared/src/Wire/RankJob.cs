using System.Text.Json.Serialization;

namespace ServisJaya.Shared.Wire;

public sealed class RankJob
{
	[JsonPropertyName("sulit")]
	public int Difficulty { get; set; }

	[JsonPropertyName("bintang")]
	public float Stars { get; set; }

	[JsonPropertyName("gagal")]
	public bool Failed { get; set; }

	[JsonPropertyName("garansi")]
	public bool Warranty { get; set; }
}
