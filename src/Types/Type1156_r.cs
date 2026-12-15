using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Recovered_b;

public sealed class Type1156_r
{
	[CompilerGenerated]
	private readonly string field11804_A;

	[CompilerGenerated]
	private readonly string field11805_a;

	[CompilerGenerated]
	private readonly bool field11806_A;

	[CompilerGenerated]
	private readonly int field11807_A;

	[CompilerGenerated]
	private readonly int field11808_a;

	[CompilerGenerated]
	private readonly int field11809_B;

	[CompilerGenerated]
	private readonly int field11810_b;

	[CompilerGenerated]
	private readonly int field11811_C;

	[CompilerGenerated]
	private readonly int field11812_c;

	[CompilerGenerated]
	private readonly int field11813_D;

	[CompilerGenerated]
	private readonly bool field11814_a;

	[CompilerGenerated]
	private readonly bool field11815_B;

	[CompilerGenerated]
	private readonly string field11816_B;

	[CompilerGenerated]
	private readonly Dictionary<string, float> field11817_A = new Dictionary<string, float>();

	public string Id
	{
		[CompilerGenerated]
		get
		{
			return field11804_A;
		}
		[CompilerGenerated]
		init
		{
			field11804_A = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return field11805_a;
		}
		[CompilerGenerated]
		init
		{
			field11805_a = value;
		}
	}

	public bool Game
	{
		[CompilerGenerated]
		get
		{
			return field11806_A;
		}
		[CompilerGenerated]
		init
		{
			field11806_A = value;
		}
	}

	public int CpuRec
	{
		[CompilerGenerated]
		get
		{
			return field11807_A;
		}
		[CompilerGenerated]
		init
		{
			field11807_A = value;
		}
	}

	public int GpuRec
	{
		[CompilerGenerated]
		get
		{
			return field11808_a;
		}
		[CompilerGenerated]
		init
		{
			field11808_a = value;
		}
	}

	public int CpuMin
	{
		[CompilerGenerated]
		get
		{
			return field11809_B;
		}
		[CompilerGenerated]
		init
		{
			field11809_B = value;
		}
	}

	public int GpuMin
	{
		[CompilerGenerated]
		get
		{
			return field11810_b;
		}
		[CompilerGenerated]
		init
		{
			field11810_b = value;
		}
	}

	public int RamMin
	{
		[CompilerGenerated]
		get
		{
			return field11811_C;
		}
		[CompilerGenerated]
		init
		{
			field11811_C = value;
		}
	}

	public int RamRec
	{
		[CompilerGenerated]
		get
		{
			return field11812_c;
		}
		[CompilerGenerated]
		init
		{
			field11812_c = value;
		}
	}

	public int GbMin
	{
		[CompilerGenerated]
		get
		{
			return field11813_D;
		}
		[CompilerGenerated]
		init
		{
			field11813_D = value;
		}
	}

	public bool Ssd
	{
		[CompilerGenerated]
		get
		{
			return field11814_a;
		}
		[CompilerGenerated]
		init
		{
			field11814_a = value;
		}
	}

	public bool Encoder
	{
		[CompilerGenerated]
		get
		{
			return field11815_B;
		}
		[CompilerGenerated]
		init
		{
			field11815_B = value;
		}
	}

	public string Ask
	{
		[CompilerGenerated]
		get
		{
			return field11816_B;
		}
		[CompilerGenerated]
		init
		{
			field11816_B = value;
		}
	}

	public Dictionary<string, float> Who
	{
		[CompilerGenerated]
		get
		{
			return field11817_A;
		}
		[CompilerGenerated]
		init
		{
			field11817_A = value;
		}
	}

	public int MinCpu
	{
		get
		{
			if (!Game)
			{
				return CpuMin;
			}
			return (CpuRec + 1) / 2;
		}
	}

	public int MinGpu
	{
		get
		{
			if (!Game)
			{
				return GpuMin;
			}
			return (GpuRec + 1) / 2;
		}
	}
}
