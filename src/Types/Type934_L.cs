using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace Recovered_B;

public sealed class Type934_L
{
	[CompilerGenerated]
	private string field8324_A = "";

	[CompilerGenerated]
	private List<Type933_k> field8325_A = new List<Type933_k>();

	[CompilerGenerated]
	private List<string> field8326_A = new List<string>();

	[JsonPropertyName("akun")]
	public string Account
	{
		[CompilerGenerated]
		get
		{
			return field8324_A;
		}
		[CompilerGenerated]
		set
		{
			field8324_A = value;
		}
	}

	[JsonPropertyName("plakat")]
	public List<Type933_k> Plaques
	{
		[CompilerGenerated]
		get
		{
			return field8325_A;
		}
		[CompilerGenerated]
		set
		{
			field8325_A = value;
		}
	}

	[JsonPropertyName("dilihat")]
	public List<string> Seen
	{
		[CompilerGenerated]
		get
		{
			return field8326_A;
		}
		[CompilerGenerated]
		set
		{
			field8326_A = value;
		}
	}
}
