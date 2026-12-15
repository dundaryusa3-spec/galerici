using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ServisJaya.Shared.Wire;

public sealed class ConfigResponse
{
	[JsonPropertyName("waktu_server")]
	public long ServerTime { get; set; }

	[JsonPropertyName("fitur")]
	public List<FeatureInfo> Features { get; set; } = new List<FeatureInfo>();
}
