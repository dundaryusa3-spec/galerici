using System.Text.Json.Serialization;

namespace ServisJaya.Shared.Wire;

public sealed class ErrorBody
{
	[JsonPropertyName("kode")]
	public string Code { get; set; } = "";

	[JsonPropertyName("pesan")]
	public string Message { get; set; } = "";

	[JsonPropertyName("tindakan")]
	public string Action { get; set; } = "";

	[JsonPropertyName("tunggu_detik")]
	public int RetryAfterSeconds { get; set; }

	[JsonPropertyName("tiket_masuk")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? EntryTicket { get; set; }
}
