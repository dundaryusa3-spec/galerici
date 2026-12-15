using System.Text.Json.Serialization;

namespace ServisJaya.Shared.Wire;

public sealed class TicketResponse
{
	[JsonPropertyName("tiket")]
	public string Ticket { get; set; } = "";

	[JsonPropertyName("berakhir")]
	public long ExpiresAt { get; set; }

	[JsonPropertyName("tingkat")]
	public string Tier { get; set; } = "";
}
