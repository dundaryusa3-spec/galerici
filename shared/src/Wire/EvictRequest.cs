using System.Text.Json.Serialization;

namespace ServisJaya.Shared.Wire;

public sealed class EvictRequest
{
	[JsonPropertyName("penyedia")]
	public string Provider { get; set; } = "";

	[JsonPropertyName("token_id")]
	public string IdToken { get; set; } = "";

	[JsonPropertyName("kode_otorisasi")]
	public string AuthCode { get; set; } = "";

	[JsonPropertyName("id_perangkat")]
	public string DeviceId { get; set; } = "";
}
