using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Recovered_C;

public readonly struct Type1313_W : IEquatable<Type1313_W>
{
	[CompilerGenerated]
	private readonly bool field13005_A;

	[CompilerGenerated]
	private readonly bool field13006_a;

	[CompilerGenerated]
	private readonly float field13007_A;

	[CompilerGenerated]
	private readonly bool field13008_B;

	[CompilerGenerated]
	private readonly string field13009_A;

	public bool Ran
	{
		[CompilerGenerated]
		get
		{
			return field13005_A;
		}
		[CompilerGenerated]
		init
		{
			field13005_A = value;
		}
	}

	public bool Dead
	{
		[CompilerGenerated]
		get
		{
			return field13006_a;
		}
		[CompilerGenerated]
		init
		{
			field13006_a = value;
		}
	}

	public float Ripple
	{
		[CompilerGenerated]
		get
		{
			return field13007_A;
		}
		[CompilerGenerated]
		init
		{
			field13007_A = value;
		}
	}

	public bool Bad
	{
		[CompilerGenerated]
		get
		{
			return field13008_B;
		}
		[CompilerGenerated]
		init
		{
			field13008_B = value;
		}
	}

	public string Why
	{
		[CompilerGenerated]
		get
		{
			return field13009_A;
		}
		[CompilerGenerated]
		init
		{
			field13009_A = value;
		}
	}

	public Type1313_W(bool P_0, bool P_1, float P_2, bool P_3, string P_4)
	{
		field13005_A = P_0;
		field13006_a = P_1;
		field13007_A = P_2;
		field13008_B = P_3;
		field13009_A = P_4;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("TearWave");
		stringBuilder.Append(" { ");
		if (Method13213_A(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool Method13213_A(StringBuilder P_0)
	{
		P_0.Append("Ran = ");
		P_0.Append(Ran.ToString());
		P_0.Append(", Dead = ");
		P_0.Append(Dead.ToString());
		P_0.Append(", Ripple = ");
		P_0.Append(Ripple.ToString());
		P_0.Append(", Bad = ");
		P_0.Append(Bad.ToString());
		P_0.Append(", Why = ");
		P_0.Append((object?)Why);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Type1313_W P_0, Type1313_W P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Type1313_W P_0, Type1313_W P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((EqualityComparer<bool>.Default.GetHashCode(field13005_A) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(field13006_a)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(field13007_A)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(field13008_B)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(field13009_A);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is Type1313_W)
		{
			return Equals((Type1313_W)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(Type1313_W P_0)
	{
		if (EqualityComparer<bool>.Default.Equals(field13005_A, P_0.field13005_A) && EqualityComparer<bool>.Default.Equals(field13006_a, P_0.field13006_a) && EqualityComparer<float>.Default.Equals(field13007_A, P_0.field13007_A) && EqualityComparer<bool>.Default.Equals(field13008_B, P_0.field13008_B))
		{
			return EqualityComparer<string>.Default.Equals(field13009_A, P_0.field13009_A);
		}
		return false;
	}

	[CompilerGenerated]
	public void Method13219_A(out bool P_0, out bool P_1, out float P_2, out bool P_3, out string P_4)
	{
		P_0 = Ran;
		P_1 = Dead;
		P_2 = Ripple;
		P_3 = Bad;
		P_4 = Why;
	}
}
