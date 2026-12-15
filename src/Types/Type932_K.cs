using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace Recovered_B;

public sealed class Type932_K
{
	[CompilerGenerated]
	private string field8319_A = "";

	[CompilerGenerated]
	private Dictionary<string, int> field8320_A = new Dictionary<string, int>();

	[JsonPropertyName("akun")]
	public string Account
	{
		[CompilerGenerated]
		get
		{
			return field8319_A;
		}
		[CompilerGenerated]
		set
		{
			field8319_A = value;
		}
	}

	[JsonPropertyName("toko")]
	public Dictionary<string, int> Shops
	{
		[CompilerGenerated]
		get
		{
			return field8320_A;
		}
		[CompilerGenerated]
		set
		{
			field8320_A = value;
		}
	}
}
