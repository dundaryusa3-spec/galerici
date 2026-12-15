using System.Text.Json.Serialization;

namespace ServisJaya.Shared.Wire;

public sealed class DeviceInfo
{
	[JsonPropertyName("id")]
	public string Id { get; set; } = "";

	[JsonPropertyName("platform")]
	public string Platform { get; set; } = "";

	[JsonPropertyName("versi")]
	public string GameVersion { get; set; } = "";

	[JsonPropertyName("dibuat")]
	public long CreatedAt { get; set; }

	[JsonPropertyName("terakhir_terlihat")]
	public long LastSeenAt { get; set; }

	[JsonPropertyName("ini")]
	public bool Current { get; set; }
}
