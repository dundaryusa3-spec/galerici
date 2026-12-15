using System.Text.Json.Serialization;

namespace ServisJaya.Shared.Wire;

public sealed class ChallengeResponse
{
	[JsonPropertyName("tantangan")]
	public string Challenge { get; set; } = "";

	[JsonPropertyName("berakhir")]
	public long ExpiresAt { get; set; }
}
