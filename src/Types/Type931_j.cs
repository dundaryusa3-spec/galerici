using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace Recovered_B;

public sealed class Type931_j
{
	[CompilerGenerated]
	private List<Type930_J> field8318_A = new List<Type930_J>();

	[JsonPropertyName("antrean")]
	public List<Type930_J> Entries
	{
		[CompilerGenerated]
		get
		{
			return field8318_A;
		}
		[CompilerGenerated]
		set
		{
			field8318_A = value;
		}
	}
}
