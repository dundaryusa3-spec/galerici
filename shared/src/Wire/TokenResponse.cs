using System.Text.Json.Serialization;

namespace ServisJaya.Shared.Wire;

public sealed class TokenResponse
{
	[JsonPropertyName("id_akun")]
	public string AccountId { get; set; } = "";

	[JsonPropertyName("token_sesi")]
	public string AccessToken { get; set; } = "";

	[JsonPropertyName("sesi_berakhir")]
	public long AccessExpiresAt { get; set; }

	[JsonPropertyName("token_penyegar")]
	public string RefreshToken { get; set; } = "";

	[JsonPropertyName("penyegar_berakhir")]
	public long RefreshExpiresAt { get; set; }

	[JsonPropertyName("akun_baru")]
	public bool Created { get; set; }

	[JsonPropertyName("akun_berganti")]
	public bool Switched { get; set; }

	[JsonPropertyName("tautan_baru")]
	public bool Linked { get; set; }
}
