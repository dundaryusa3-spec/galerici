using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ServisJaya.Shared.Wire;

public sealed class SlotListResponse
{
	[JsonPropertyName("slot")]
	public List<SlotInfo> Slots { get; set; } = new List<SlotInfo>();

	[JsonPropertyName("ukuran_maks")]
	public int MaxSize { get; set; }
}
