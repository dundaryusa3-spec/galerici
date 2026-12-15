using System;
using System.Runtime.CompilerServices;
using ServisJaya;

namespace Recovered_a;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
public sealed class Type730_o : Attribute
{
	[CompilerGenerated]
	private readonly StepKind field7014_A;

	public StepKind Kind
	{
		[CompilerGenerated]
		get
		{
			return field7014_A;
		}
	}

	public Type730_o(StepKind P_0)
	{
		field7014_A = P_0;
	}
}
