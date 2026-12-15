using System.Text.Json.Serialization;

namespace ServisJaya.Shared.Wire;

public sealed class RefreshRequest
{
	[JsonPropertyName("token_penyegar")]
	public string RefreshToken { get; set; } = "";
}
