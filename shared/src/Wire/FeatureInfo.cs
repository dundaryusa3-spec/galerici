using System.Text.Json.Serialization;

namespace ServisJaya.Shared.Wire;

public sealed class FeatureInfo
{
	[JsonPropertyName("nama")]
	public string Name { get; set; } = "";

	[JsonPropertyName("aktif")]
	public bool Enabled { get; set; }

	[JsonPropertyName("perlu_perbarui")]
	public bool UpgradeRequired { get; set; }

	[JsonPropertyName("versi_min")]
	public string MinVersion { get; set; } = "";

	[JsonPropertyName("build_min")]
	public int MinBuild { get; set; }
}
