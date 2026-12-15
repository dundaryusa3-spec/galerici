using System;
using System.Runtime.CompilerServices;

namespace Recovered_a;

[AttributeUsage(AttributeTargets.Method)]
public sealed class Type842_Y : Attribute
{
	[CompilerGenerated]
	private readonly int field7595_A;

	public int Order
	{
		[CompilerGenerated]
		get
		{
			return field7595_A;
		}
	}

	public Type842_Y(int P_0 = 0)
	{
		field7595_A = P_0;
	}
}
