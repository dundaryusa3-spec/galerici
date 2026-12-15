using System.Text.Json.Serialization;

namespace ServisJaya.Shared.Wire;

public sealed class TicketRequest
{
	[JsonPropertyName("tantangan")]
	public string Challenge { get; set; } = "";

	[JsonPropertyName("token")]
	public string IntegrityToken { get; set; } = "";

	[JsonPropertyName("id_kunci")]
	public string KeyId { get; set; } = "";

	[JsonPropertyName("atestasi")]
	public string Attestation { get; set; } = "";

	[JsonPropertyName("asersi")]
	public string Assertion { get; set; } = "";
}
