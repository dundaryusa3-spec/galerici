using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ServisJaya.Shared.Wire;

public sealed class DeviceListResponse
{
	[JsonPropertyName("perangkat")]
	public List<DeviceInfo> Devices { get; set; } = new List<DeviceInfo>();
}
