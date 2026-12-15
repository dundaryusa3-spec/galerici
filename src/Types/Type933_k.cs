using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace Recovered_B;

public sealed class Type933_k
{
	[CompilerGenerated]
	private string field8321_A = "";

	[CompilerGenerated]
	private string field8322_a = "";

	[CompilerGenerated]
	private long field8323_A;

	[JsonPropertyName("jenis")]
	public string Kind
	{
		[CompilerGenerated]
		get
		{
			return field8321_A;
		}
		[CompilerGenerated]
		set
		{
			field8321_A = value;
		}
	}

	[JsonPropertyName("teks")]
	public string Text
	{
		[CompilerGenerated]
		get
		{
			return field8322_a;
		}
		[CompilerGenerated]
		set
		{
			field8322_a = value;
		}
	}

	[JsonPropertyName("diberi")]
	public long GrantedAt
	{
		[CompilerGenerated]
		get
		{
			return field8323_A;
		}
		[CompilerGenerated]
		set
		{
			field8323_A = value;
		}
	}
}
