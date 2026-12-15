using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Recovered_B;
using ServisJaya;

namespace Recovered_b;

public sealed class Type1186_Y
{

	[CompilerGenerated]
	private readonly string field11990_A;

	[CompilerGenerated]
	private readonly string field11991_a;

	[CompilerGenerated]
	private readonly Type1185_x[] field11992_A;

	[CompilerGenerated]
	private readonly Dictionary<string, string> field11993_A = new Dictionary<string, string>();

	[CompilerGenerated]
	private readonly Dictionary<string, (string Bad, string Good)> field11994_A = new Dictionary<string, (string, string)>();

	[CompilerGenerated]
	private readonly Dictionary<string, string> field11995_a = new Dictionary<string, string>();

	[CompilerGenerated]
	private readonly float field11996_A = 1f;

	[CompilerGenerated]
	private readonly string field11997_B = Type870_c.Method6860_d("Karat. Ambil kuas, lalu gosok sampai bersih.");

	[CompilerGenerated]
	private readonly string field11998_b = Type870_c.Method6860_d("Kabelnya lepas dari terminal ini. Ambil solder, lalu tahan di sini.");

	[CompilerGenerated]
	private readonly string field11999_C;

	[CompilerGenerated]
	private readonly string field12000_c;

	[CompilerGenerated]
	private readonly string field12001_D;

	[CompilerGenerated]
	private readonly string field12002_d;

	[CompilerGenerated]
	private readonly string field12003_E = Type870_c.Method6860_d("Kakinya masih tersolder ke papan. Ambil solder, lalu buka solderannya kaki demi kaki.");

	public string Id
	{
		[CompilerGenerated]
		get
		{
			return field11990_A;
		}
		[CompilerGenerated]
		init
		{
			field11990_A = value;
		}
	}

	public string Model
	{
		[CompilerGenerated]
		get
		{
			return field11991_a;
		}
		[CompilerGenerated]
		init
		{
			field11991_a = value;
		}
	}

	public Type1185_x[] Parts
	{
		[CompilerGenerated]
		get
		{
			return field11992_A;
		}
		[CompilerGenerated]
		init
		{
			field11992_A = value;
		}
	}

	public Dictionary<string, string> Faults
	{
		[CompilerGenerated]
		get
		{
			return field11993_A;
		}
		[CompilerGenerated]
		init
		{
			field11993_A = value;
		}
	}

	public Dictionary<string, (string Bad, string Good)> Looks
	{
		[CompilerGenerated]
		get
		{
			return field11994_A;
		}
		[CompilerGenerated]
		init
		{
			field11994_A = value;
		}
	}

	public Dictionary<string, string> Symptoms
	{
		[CompilerGenerated]
		get
		{
			return field11995_a;
		}
		[CompilerGenerated]
		init
		{
			field11995_a = value;
		}
	}

	public float Scale
	{
		[CompilerGenerated]
		get
		{
			return field11996_A;
		}
		[CompilerGenerated]
		init
		{
			field11996_A = value;
		}
	}

	public string RubSay
	{
		[CompilerGenerated]
		get
		{
			return field11997_B;
		}
		[CompilerGenerated]
		init
		{
			field11997_B = value;
		}
	}

	public string JointSay
	{
		[CompilerGenerated]
		get
		{
			return field11998_b;
		}
		[CompilerGenerated]
		init
		{
			field11998_b = value;
		}
	}

	public string Tune
	{
		[CompilerGenerated]
		get
		{
			return field11999_C;
		}
		[CompilerGenerated]
		init
		{
			field11999_C = value;
		}
	}

	public string Picture
	{
		[CompilerGenerated]
		get
		{
			return field12000_c;
		}
		[CompilerGenerated]
		init
		{
			field12000_c = value;
		}
	}

	public string Hold
	{
		[CompilerGenerated]
		get
		{
			return field12001_D;
		}
		[CompilerGenerated]
		init
		{
			field12001_D = value;
		}
	}

	public string Discharge
	{
		[CompilerGenerated]
		get
		{
			return field12002_d;
		}
		[CompilerGenerated]
		init
		{
			field12002_d = value;
		}
	}

	public string LegsSay
	{
		[CompilerGenerated]
		get
		{
			return field12003_E;
		}
		[CompilerGenerated]
		init
		{
			field12003_E = value;
		}
	}

	public bool Scoped => Parts.Any((Type1185_x P_0) => P_0.Kind == TearKind.Socket && (Type1161_t.Method11170_a(P_0.Layer)?.Scope ?? false));

	public Type1185_x Method11380_A(string P_0)
	{
		return Parts.FirstOrDefault((Type1185_x type1185_x) => type1185_x.Node == P_0);
	}

	public IEnumerable<Type1185_x> Method11381_a(string P_0)
	{
		return Parts.Where((Type1185_x type1185_x) => ((ReadOnlySpan<string>)type1185_x.Under).Contains(P_0));
	}
}
