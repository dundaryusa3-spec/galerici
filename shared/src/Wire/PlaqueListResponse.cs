using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ServisJaya.Shared.Wire;

public sealed class PlaqueListResponse
{
	[JsonPropertyName("id_akun")]
	public string AccountId { get; set; } = "";

	[JsonPropertyName("plakat")]
	public List<PlaqueInfo> Plaques { get; set; } = new List<PlaqueInfo>();
}
