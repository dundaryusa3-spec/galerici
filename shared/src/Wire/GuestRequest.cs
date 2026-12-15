using System.Text.Json.Serialization;

namespace ServisJaya.Shared.Wire;

public sealed class GuestRequest
{
	[JsonPropertyName("id_perangkat")]
	public string DeviceId { get; set; } = "";

	[JsonPropertyName("kunci")]
	public string Key { get; set; } = "";
}
