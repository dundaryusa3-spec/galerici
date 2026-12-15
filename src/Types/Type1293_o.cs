using System.Runtime.CompilerServices;

namespace Recovered_C;

public sealed class Type1293_o
{
	[CompilerGenerated]
	private int field12846_A;

	[CompilerGenerated]
	private int field12847_a;

	[CompilerGenerated]
	private long field12848_A;

	[CompilerGenerated]
	private int field12849_B;

	[CompilerGenerated]
	private int field12850_b;

	[CompilerGenerated]
	private int field12851_C;

	[CompilerGenerated]
	private int field12852_c;

	[CompilerGenerated]
	private int field12853_D;

	[CompilerGenerated]
	private int field12854_d;

	[CompilerGenerated]
	private int field12855_E;

	[CompilerGenerated]
	private bool field12856_A;

	[CompilerGenerated]
	private bool field12857_a;

	public int Taken
	{
		[CompilerGenerated]
		get
		{
			return field12846_A;
		}
		[CompilerGenerated]
		set
		{
			field12846_A = value;
		}
	}

	public int Discounts
	{
		[CompilerGenerated]
		get
		{
			return field12847_a;
		}
		[CompilerGenerated]
		set
		{
			field12847_a = value;
		}
	}

	public long Discount
	{
		[CompilerGenerated]
		get
		{
			return field12848_A;
		}
		[CompilerGenerated]
		set
		{
			field12848_A = value;
		}
	}

	public int Turned
	{
		[CompilerGenerated]
		get
		{
			return field12849_B;
		}
		[CompilerGenerated]
		set
		{
			field12849_B = value;
		}
	}

	public int Tomorrow
	{
		[CompilerGenerated]
		get
		{
			return field12850_b;
		}
		[CompilerGenerated]
		set
		{
			field12850_b = value;
		}
	}

	public int Claims
	{
		[CompilerGenerated]
		get
		{
			return field12851_C;
		}
		[CompilerGenerated]
		set
		{
			field12851_C = value;
		}
	}

	public int Caught
	{
		[CompilerGenerated]
		get
		{
			return field12852_c;
		}
		[CompilerGenerated]
		set
		{
			field12852_c = value;
		}
	}

	public int Calls
	{
		[CompilerGenerated]
		get
		{
			return field12853_D;
		}
		[CompilerGenerated]
		set
		{
			field12853_D = value;
		}
	}

	public int Held
	{
		[CompilerGenerated]
		get
		{
			return field12854_d;
		}
		[CompilerGenerated]
		set
		{
			field12854_d = value;
		}
	}

	public int Walked
	{
		[CompilerGenerated]
		get
		{
			return field12855_E;
		}
		[CompilerGenerated]
		set
		{
			field12855_E = value;
		}
	}

	public bool Home
	{
		[CompilerGenerated]
		get
		{
			return field12856_A;
		}
		[CompilerGenerated]
		set
		{
			field12856_A = value;
		}
	}

	public bool LastDay
	{
		[CompilerGenerated]
		get
		{
			return field12857_a;
		}
		[CompilerGenerated]
		set
		{
			field12857_a = value;
		}
	}

	public bool Any => Taken + Turned + Tomorrow + Claims + Caught + Calls + Walked > 0;
}
