using System;
using System.Runtime.CompilerServices;

namespace Recovered_B;

[AttributeUsage(AttributeTargets.Method)]
public sealed class Type1044_V : Attribute
{
	[CompilerGenerated]
	private readonly string field11002_A;

	[CompilerGenerated]
	private readonly string field11003_a;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return field11002_A;
		}
	}

	public string Description
	{
		[CompilerGenerated]
		get
		{
			return field11003_a;
		}
	}

	public Type1044_V(string P_0, string P_1 = "")
	{
		field11002_A = P_0;
		field11003_a = P_1;
	}
}
