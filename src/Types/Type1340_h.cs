using System;
using System.Runtime.CompilerServices;

namespace Recovered_c;

public sealed class Type1340_h
{
	[CompilerGenerated]
	private int field13144_A;

	[CompilerGenerated]
	private int field13145_a;

	[CompilerGenerated]
	private int field13146_B;

	public int Provider
	{
		[CompilerGenerated]
		get
		{
			return field13144_A;
		}
		[CompilerGenerated]
		set
		{
			field13144_A = value;
		}
	}

	public int Need
	{
		[CompilerGenerated]
		get
		{
			return field13145_a;
		}
		[CompilerGenerated]
		set
		{
			field13145_a = value;
		}
	}

	public int Clue
	{
		[CompilerGenerated]
		get
		{
			return field13146_B;
		}
		[CompilerGenerated]
		set
		{
			field13146_B = value;
		}
	}

	public Type1338_g Def => Type1339_H.Method13404_A(Provider);

	public string ClueText
	{
		get
		{
			string[] array = Type1339_H.field13142_A[Math.Clamp(Need, 0, 2)];
			return array[Math.Clamp(Clue, 0, array.Length - 1)];
		}
	}
}
