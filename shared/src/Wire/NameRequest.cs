using System.Text.Json.Serialization;

namespace ServisJaya.Shared.Wire;

public sealed class NameRequest
{
	[JsonPropertyName("nama")]
	public string Name { get; set; } = "";
}
