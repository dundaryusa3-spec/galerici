using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Recovered_C;

public readonly struct Type1312_v : IEquatable<Type1312_v>
{
	[CompilerGenerated]
	private readonly bool field13001_A;

	[CompilerGenerated]
	private readonly bool field13002_a;

	[CompilerGenerated]
	private readonly string field13003_A;

	[CompilerGenerated]
	private readonly string field13004_a;

	public bool Ran
	{
		[CompilerGenerated]
		get
		{
			return field13001_A;
		}
		[CompilerGenerated]
		init
		{
			field13001_A = value;
		}
	}

	public bool Works
	{
		[CompilerGenerated]
		get
		{
			return field13002_a;
		}
		[CompilerGenerated]
		init
		{
			field13002_a = value;
		}
	}

	public string Text
	{
		[CompilerGenerated]
		get
		{
			return field13003_A;
		}
		[CompilerGenerated]
		init
		{
			field13003_A = value;
		}
	}

	public string Layer
	{
		[CompilerGenerated]
		get
		{
			return field13004_a;
		}
		[CompilerGenerated]
		init
		{
			field13004_a = value;
		}
	}

	public Type1312_v(bool P_0, bool P_1, string P_2, string P_3)
	{
		field13001_A = P_0;
		field13002_a = P_1;
		field13003_A = P_2;
		field13004_a = P_3;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("TearTest");
		stringBuilder.Append(" { ");
		if (Method13194_A(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool Method13194_A(StringBuilder P_0)
	{
		P_0.Append("Ran = ");
		P_0.Append(Ran.ToString());
		P_0.Append(", Works = ");
		P_0.Append(Works.ToString());
		P_0.Append(", Text = ");
		P_0.Append((object?)Text);
		P_0.Append(", Layer = ");
		P_0.Append((object?)Layer);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Type1312_v P_0, Type1312_v P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Type1312_v P_0, Type1312_v P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((EqualityComparer<bool>.Default.GetHashCode(field13001_A) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(field13002_a)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(field13003_A)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(field13004_a);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is Type1312_v)
		{
			return Equals((Type1312_v)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(Type1312_v P_0)
	{
		if (EqualityComparer<bool>.Default.Equals(field13001_A, P_0.field13001_A) && EqualityComparer<bool>.Default.Equals(field13002_a, P_0.field13002_a) && EqualityComparer<string>.Default.Equals(field13003_A, P_0.field13003_A))
		{
			return EqualityComparer<string>.Default.Equals(field13004_a, P_0.field13004_a);
		}
		return false;
	}

	[CompilerGenerated]
	public void Method13200_A(out bool P_0, out bool P_1, out string P_2, out string P_3)
	{
		P_0 = Ran;
		P_1 = Works;
		P_2 = Text;
		P_3 = Layer;
	}
}
