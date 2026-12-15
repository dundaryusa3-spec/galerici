using System.Text.Json.Serialization;

namespace ServisJaya.Shared.Wire;

public sealed class IdentityRequest
{
	[JsonPropertyName("penyedia")]
	public string Provider { get; set; } = "";

	[JsonPropertyName("token_id")]
	public string IdToken { get; set; } = "";

	[JsonPropertyName("kode_otorisasi")]
	public string AuthCode { get; set; } = "";

	[JsonPropertyName("kode_undangan")]
	public string InviteCode { get; set; } = "";

	[JsonPropertyName("tiket_masuk")]
	public string EntryTicket { get; set; } = "";
}
