using System.Runtime.CompilerServices;

namespace Recovered_b;

public sealed class Type1160_T
{
	[CompilerGenerated]
	private readonly string field11829_A;

	[CompilerGenerated]
	private readonly string field11830_a;

	[CompilerGenerated]
	private readonly string field11831_B;

	[CompilerGenerated]
	private readonly string field11832_b;

	[CompilerGenerated]
	private readonly string field11833_C;

	[CompilerGenerated]
	private readonly long field11834_A;

	[CompilerGenerated]
	private readonly string[][] field11835_A;

	[CompilerGenerated]
	private readonly float field11836_A = 1f;

	[CompilerGenerated]
	private readonly int field11837_A = 2;

	[CompilerGenerated]
	private readonly string field11838_c;

	[CompilerGenerated]
	private readonly string field11839_D;

	[CompilerGenerated]
	private readonly string field11840_d;

	[CompilerGenerated]
	private readonly string field11841_E;

	public string Id
	{
		[CompilerGenerated]
		get
		{
			return field11829_A;
		}
		[CompilerGenerated]
		init
		{
			field11829_A = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return field11830_a;
		}
		[CompilerGenerated]
		init
		{
			field11830_a = value;
		}
	}

	public string Kind
	{
		[CompilerGenerated]
		get
		{
			return field11831_B;
		}
		[CompilerGenerated]
		init
		{
			field11831_B = value;
		}
	}

	public string Era
	{
		[CompilerGenerated]
		get
		{
			return field11832_b;
		}
		[CompilerGenerated]
		init
		{
			field11832_b = value;
		}
	}

	public string DeviceId
	{
		[CompilerGenerated]
		get
		{
			return field11833_C;
		}
		[CompilerGenerated]
		init
		{
			field11833_C = value;
		}
	}

	public long Price
	{
		[CompilerGenerated]
		get
		{
			return field11834_A;
		}
		[CompilerGenerated]
		init
		{
			field11834_A = value;
		}
	}

	public string[][] Layers
	{
		[CompilerGenerated]
		get
		{
			return field11835_A;
		}
		[CompilerGenerated]
		init
		{
			field11835_A = value;
		}
	}

	public float LastChance
	{
		[CompilerGenerated]
		get
		{
			return field11836_A;
		}
		[CompilerGenerated]
		init
		{
			field11836_A = value;
		}
	}

	public int Donor
	{
		[CompilerGenerated]
		get
		{
			return field11837_A;
		}
		[CompilerGenerated]
		init
		{
			field11837_A = value;
		}
	}

	public string Model
	{
		[CompilerGenerated]
		get
		{
			return field11838_c;
		}
		[CompilerGenerated]
		init
		{
			field11838_c = value;
		}
	}

	public string ModelOk
	{
		[CompilerGenerated]
		get
		{
			return field11839_D;
		}
		[CompilerGenerated]
		init
		{
			field11839_D = value;
		}
	}

	public bool IsTv => DeviceId == "tv";

	public string Play => DeviceId switch
	{
		"tv" => "tv", 
		"konsol" => "konsol", 
		"kipas" => "kipas", 
		_ => "radio", 
	};

	public string BenchModel
	{
		[CompilerGenerated]
		get
		{
			return field11840_d;
		}
		[CompilerGenerated]
		init
		{
			field11840_d = value;
		}
	}

	public string Icon
	{
		[CompilerGenerated]
		get
		{
			return field11841_E;
		}
		[CompilerGenerated]
		init
		{
			field11841_E = value;
		}
	}

	public string Method11160_A(bool P_0)
	{
		if (!P_0)
		{
			return Model;
		}
		return ModelOk;
	}
}
