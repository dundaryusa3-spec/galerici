using System;
using System.Runtime.CompilerServices;
using Recovered_C;

namespace Recovered_b;

public sealed class Type1198_z
{
	[CompilerGenerated]
	private readonly string field12039_A;

	[CompilerGenerated]
	private readonly string field12040_a;

	[CompilerGenerated]
	private readonly string field12041_B;

	[CompilerGenerated]
	private readonly string field12042_b;

	[CompilerGenerated]
	private readonly string field12043_C;

	[CompilerGenerated]
	private readonly string field12044_c;

	[CompilerGenerated]
	private readonly int field12045_A;

	[CompilerGenerated]
	private readonly int field12046_a = 1;

	[CompilerGenerated]
	private readonly int field12047_B = 3;

	[CompilerGenerated]
	private readonly long[] field12048_A = Array.Empty<long>();

	[CompilerGenerated]
	private readonly string[] field12049_A = Array.Empty<string>();

	[CompilerGenerated]
	private readonly string[] field12050_a = Array.Empty<string>();

	[CompilerGenerated]
	private readonly int field12051_b;

	[CompilerGenerated]
	private readonly float field12052_A;

	[CompilerGenerated]
	private readonly float field12053_a;

	[CompilerGenerated]
	private readonly int field12054_C;

	[CompilerGenerated]
	private readonly int field12055_c = 1;

	[CompilerGenerated]
	private readonly long field12056_A;

	[CompilerGenerated]
	private readonly string[] field12057_B = Array.Empty<string>();

	[CompilerGenerated]
	private readonly string[] field12058_b = Type1207_C.field12128_Q;

	[CompilerGenerated]
	private readonly string field12059_D;

	public string Id
	{
		[CompilerGenerated]
		get
		{
			return field12039_A;
		}
		[CompilerGenerated]
		init
		{
			field12039_A = value;
		}
	}

	public string UpgradeId
	{
		[CompilerGenerated]
		get
		{
			return field12040_a;
		}
		[CompilerGenerated]
		init
		{
			field12040_a = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return field12041_B;
		}
		[CompilerGenerated]
		init
		{
			field12041_B = value;
		}
	}

	public string Role
	{
		[CompilerGenerated]
		get
		{
			return field12042_b;
		}
		[CompilerGenerated]
		init
		{
			field12042_b = value;
		}
	}

	public string Blurb
	{
		[CompilerGenerated]
		get
		{
			return field12043_C;
		}
		[CompilerGenerated]
		init
		{
			field12043_C = value;
		}
	}

	public string Model
	{
		[CompilerGenerated]
		get
		{
			return field12044_c;
		}
		[CompilerGenerated]
		init
		{
			field12044_c = value;
		}
	}

	public int Seed
	{
		[CompilerGenerated]
		get
		{
			return field12045_A;
		}
		[CompilerGenerated]
		init
		{
			field12045_A = value;
		}
	}

	public int StartRank
	{
		[CompilerGenerated]
		get
		{
			return field12046_a;
		}
		[CompilerGenerated]
		init
		{
			field12046_a = value;
		}
	}

	public int MaxRank
	{
		[CompilerGenerated]
		get
		{
			return field12047_B;
		}
		[CompilerGenerated]
		init
		{
			field12047_B = value;
		}
	}

	public long[] Wages
	{
		[CompilerGenerated]
		get
		{
			return field12048_A;
		}
		[CompilerGenerated]
		init
		{
			field12048_A = value;
		}
	}

	public string[] StartSkills
	{
		[CompilerGenerated]
		get
		{
			return field12049_A;
		}
		[CompilerGenerated]
		init
		{
			field12049_A = value;
		}
	}

	public string[] Learnable
	{
		[CompilerGenerated]
		get
		{
			return field12050_a;
		}
		[CompilerGenerated]
		init
		{
			field12050_a = value;
		}
	}

	public int MaxSkills
	{
		[CompilerGenerated]
		get
		{
			return field12051_b;
		}
		[CompilerGenerated]
		init
		{
			field12051_b = value;
		}
	}

	public float Quality
	{
		[CompilerGenerated]
		get
		{
			return field12052_A;
		}
		[CompilerGenerated]
		init
		{
			field12052_A = value;
		}
	}

	public float TimeMul
	{
		[CompilerGenerated]
		get
		{
			return field12053_a;
		}
		[CompilerGenerated]
		init
		{
			field12053_a = value;
		}
	}

	public int MaxDifficulty
	{
		[CompilerGenerated]
		get
		{
			return field12054_C;
		}
		[CompilerGenerated]
		init
		{
			field12054_C = value;
		}
	}

	public int LegacyRank
	{
		[CompilerGenerated]
		get
		{
			return field12055_c;
		}
		[CompilerGenerated]
		init
		{
			field12055_c = value;
		}
	}

	public long LegacyWage
	{
		[CompilerGenerated]
		get
		{
			return field12056_A;
		}
		[CompilerGenerated]
		init
		{
			field12056_A = value;
		}
	}

	public string[] LegacySkills
	{
		[CompilerGenerated]
		get
		{
			return field12057_B;
		}
		[CompilerGenerated]
		init
		{
			field12057_B = value;
		}
	}

	public string[] WorkLines
	{
		[CompilerGenerated]
		get
		{
			return field12058_b;
		}
		[CompilerGenerated]
		init
		{
			field12058_b = value;
		}
	}

	public string WorkMarker
	{
		[CompilerGenerated]
		get
		{
			return field12059_D;
		}
		[CompilerGenerated]
		init
		{
			field12059_D = value;
		}
	}

	public long Method11492_A(int P_0)
	{
		if (Wages.Length != 0)
		{
			return Wages[Math.Clamp(P_0 - StartRank, 0, Wages.Length - 1)];
		}
		return 0L;
	}

	public bool Method11493_A(string P_0)
	{
		if (P_0 != null)
		{
			return Array.IndexOf(Learnable, P_0) >= 0;
		}
		return false;
	}
}
