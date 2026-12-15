using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Recovered_b;

namespace Recovered_c;

public readonly struct Type1326_a : IEquatable<Type1326_a>
{
	[CompilerGenerated]
	private readonly Type1091_D field13073_A;

	[CompilerGenerated]
	private readonly int field13074_A;

	[CompilerGenerated]
	private readonly long field13075_A;

	public Type1091_D Part
	{
		[CompilerGenerated]
		get
		{
			return field13073_A;
		}
		[CompilerGenerated]
		init
		{
			field13073_A = value;
		}
	}

	public int Packs
	{
		[CompilerGenerated]
		get
		{
			return field13074_A;
		}
		[CompilerGenerated]
		init
		{
			field13074_A = value;
		}
	}

	public long Cost
	{
		[CompilerGenerated]
		get
		{
			return field13075_A;
		}
		[CompilerGenerated]
		init
		{
			field13075_A = value;
		}
	}

	public Type1326_a(Type1091_D P_0, int P_1, long P_2)
	{
		field13073_A = P_0;
		field13074_A = P_1;
		field13075_A = P_2;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PosOrderLine");
		stringBuilder.Append(" { ");
		if (Method13307_A(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool Method13307_A(StringBuilder P_0)
	{
		P_0.Append("Part = ");
		P_0.Append(Part);
		P_0.Append(", Packs = ");
		P_0.Append(Packs.ToString());
		P_0.Append(", Cost = ");
		P_0.Append(Cost.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Type1326_a P_0, Type1326_a P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Type1326_a P_0, Type1326_a P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<Type1091_D>.Default.GetHashCode(field13073_A) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(field13074_A)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(field13075_A);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is Type1326_a)
		{
			return Equals((Type1326_a)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(Type1326_a P_0)
	{
		if (EqualityComparer<Type1091_D>.Default.Equals(field13073_A, P_0.field13073_A) && EqualityComparer<int>.Default.Equals(field13074_A, P_0.field13074_A))
		{
			return EqualityComparer<long>.Default.Equals(field13075_A, P_0.field13075_A);
		}
		return false;
	}

	[CompilerGenerated]
	public void Method13313_A(out Type1091_D P_0, out int P_1, out long P_2)
	{
		P_0 = Part;
		P_1 = Packs;
		P_2 = Cost;
	}
}
