using System.Runtime.CompilerServices;

namespace Recovered_b;

public sealed class Type1088_b
{
	[CompilerGenerated]
	private readonly string field11321_A;

	[CompilerGenerated]
	private readonly int field11322_A = 1;

	public string Id
	{
		[CompilerGenerated]
		get
		{
			return field11321_A;
		}
		[CompilerGenerated]
		init
		{
			field11321_A = value;
		}
	}

	public int Qty
	{
		[CompilerGenerated]
		get
		{
			return field11322_A;
		}
		[CompilerGenerated]
		init
		{
			field11322_A = value;
		}
	}

	public Type1088_b()
	{
	}

	public Type1088_b(string P_0, int P_1 = 1)
	{
		Id = P_0;
		Qty = P_1;
	}
}
