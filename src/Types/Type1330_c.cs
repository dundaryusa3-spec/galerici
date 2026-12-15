using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Recovered_c;

public readonly struct Type1330_c : IEquatable<Type1330_c>
{
	[CompilerGenerated]
	private readonly string field13088_A;

	[CompilerGenerated]
	private readonly string field13089_a;

	[CompilerGenerated]
	private readonly string field13090_B;

	[CompilerGenerated]
	private readonly long field13091_A;

	[CompilerGenerated]
	private readonly bool field13092_A;

	[CompilerGenerated]
	private readonly string field13093_b;

	public string Id
	{
		[CompilerGenerated]
		get
		{
			return field13088_A;
		}
		[CompilerGenerated]
		init
		{
			field13088_A = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return field13089_a;
		}
		[CompilerGenerated]
		init
		{
			field13089_a = value;
		}
	}

	public string Role
	{
		[CompilerGenerated]
		get
		{
			return field13090_B;
		}
		[CompilerGenerated]
		init
		{
			field13090_B = value;
		}
	}

	public long Rate
	{
		[CompilerGenerated]
		get
		{
			return field13091_A;
		}
		[CompilerGenerated]
		init
		{
			field13091_A = value;
		}
	}

	public bool Can
	{
		[CompilerGenerated]
		get
		{
			return field13092_A;
		}
		[CompilerGenerated]
		init
		{
			field13092_A = value;
		}
	}

	public string Note
	{
		[CompilerGenerated]
		get
		{
			return field13093_b;
		}
		[CompilerGenerated]
		init
		{
			field13093_b = value;
		}
	}

	public Type1330_c(string P_0, string P_1, string P_2, long P_3, bool P_4, string P_5)
	{
		field13088_A = P_0;
		field13089_a = P_1;
		field13090_B = P_2;
		field13091_A = P_3;
		field13092_A = P_4;
		field13093_b = P_5;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("OvertimeRow");
		stringBuilder.Append(" { ");
		if (Method13350_A(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool Method13350_A(StringBuilder P_0)
	{
		P_0.Append("Id = ");
		P_0.Append((object?)Id);
		P_0.Append(", Name = ");
		P_0.Append((object?)Name);
		P_0.Append(", Role = ");
		P_0.Append((object?)Role);
		P_0.Append(", Rate = ");
		P_0.Append(Rate.ToString());
		P_0.Append(", Can = ");
		P_0.Append(Can.ToString());
		P_0.Append(", Note = ");
		P_0.Append((object?)Note);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Type1330_c P_0, Type1330_c P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Type1330_c P_0, Type1330_c P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((((EqualityComparer<string>.Default.GetHashCode(field13088_A) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(field13089_a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(field13090_B)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(field13091_A)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(field13092_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(field13093_b);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is Type1330_c)
		{
			return Equals((Type1330_c)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(Type1330_c P_0)
	{
		if (EqualityComparer<string>.Default.Equals(field13088_A, P_0.field13088_A) && EqualityComparer<string>.Default.Equals(field13089_a, P_0.field13089_a) && EqualityComparer<string>.Default.Equals(field13090_B, P_0.field13090_B) && EqualityComparer<long>.Default.Equals(field13091_A, P_0.field13091_A) && EqualityComparer<bool>.Default.Equals(field13092_A, P_0.field13092_A))
		{
			return EqualityComparer<string>.Default.Equals(field13093_b, P_0.field13093_b);
		}
		return false;
	}

	[CompilerGenerated]
	public void Method13356_A(out string P_0, out string P_1, out string P_2, out long P_3, out bool P_4, out string P_5)
	{
		P_0 = Id;
		P_1 = Name;
		P_2 = Role;
		P_3 = Rate;
		P_4 = Can;
		P_5 = Note;
	}
}
