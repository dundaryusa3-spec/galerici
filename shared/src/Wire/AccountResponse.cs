using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ServisJaya.Shared.Wire;

public sealed class AccountResponse
{
	[JsonPropertyName("id_akun")]
	public string AccountId { get; set; } = "";

	[JsonPropertyName("nama")]
	public string DisplayName { get; set; } = "";

	[JsonPropertyName("dibuat")]
	public long CreatedAt { get; set; }

	[JsonPropertyName("tautan")]
	public List<string> Links { get; set; } = new List<string>();
}
