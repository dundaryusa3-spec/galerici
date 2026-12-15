using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using Recovered_b;

namespace Recovered_C;

public sealed class Type1316_w
{

	[CompilerGenerated]
	private List<string> field13018_A = new List<string>();

	[CompilerGenerated]
	private long field13019_A;

	[CompilerGenerated]
	private string field13020_A;

	[CompilerGenerated]
	private Dictionary<string, string> field13021_A = new Dictionary<string, string>();

	[CompilerGenerated]
	private List<string> field13022_a = new List<string>();

	[CompilerGenerated]
	private List<string> field13023_B = new List<string>();

	[CompilerGenerated]
	private bool field13024_A;

	[CompilerGenerated]
	private long field13025_a;

	[CompilerGenerated]
	private long field13026_B;

	[CompilerGenerated]
	private long field13027_b;

	[CompilerGenerated]
	private long field13028_C;

	[CompilerGenerated]
	private long field13029_c;

	[CompilerGenerated]
	private float field13030_A = -1f;

	[CompilerGenerated]
	private int field13031_A;

	public List<string> Needs
	{
		[CompilerGenerated]
		get
		{
			return field13018_A;
		}
		[CompilerGenerated]
		set
		{
			field13018_A = value;
		}
	}

	public long Budget
	{
		[CompilerGenerated]
		get
		{
			return field13019_A;
		}
		[CompilerGenerated]
		set
		{
			field13019_A = value;
		}
	}

	public string Brand
	{
		[CompilerGenerated]
		get
		{
			return field13020_A;
		}
		[CompilerGenerated]
		set
		{
			field13020_A = value;
		}
	}

	public Dictionary<string, string> Parts
	{
		[CompilerGenerated]
		get
		{
			return field13021_A;
		}
		[CompilerGenerated]
		set
		{
			field13021_A = value;
		}
	}

	public List<string> Ordered
	{
		[CompilerGenerated]
		get
		{
			return field13022_a;
		}
		[CompilerGenerated]
		set
		{
			field13022_a = value;
		}
	}

	public List<string> Have
	{
		[CompilerGenerated]
		get
		{
			return field13023_B;
		}
		[CompilerGenerated]
		set
		{
			field13023_B = value;
		}
	}

	public bool Own
	{
		[CompilerGenerated]
		get
		{
			return field13024_A;
		}
		[CompilerGenerated]
		set
		{
			field13024_A = value;
		}
	}

	public long Fee
	{
		[CompilerGenerated]
		get
		{
			return field13025_a;
		}
		[CompilerGenerated]
		set
		{
			field13025_a = value;
		}
	}

	public long Deposit
	{
		[CompilerGenerated]
		get
		{
			return field13026_B;
		}
		[CompilerGenerated]
		set
		{
			field13026_B = value;
		}
	}

	public long PartsCost
	{
		[CompilerGenerated]
		get
		{
			return field13027_b;
		}
		[CompilerGenerated]
		set
		{
			field13027_b = value;
		}
	}

	public long Billed
	{
		[CompilerGenerated]
		get
		{
			return field13028_C;
		}
		[CompilerGenerated]
		set
		{
			field13028_C = value;
		}
	}

	public long Ask
	{
		[CompilerGenerated]
		get
		{
			return field13029_c;
		}
		[CompilerGenerated]
		set
		{
			field13029_c = value;
		}
	}

	public float Fit
	{
		[CompilerGenerated]
		get
		{
			return field13030_A;
		}
		[CompilerGenerated]
		set
		{
			field13030_A = value;
		}
	}

	public int ShelfDay
	{
		[CompilerGenerated]
		get
		{
			return field13031_A;
		}
		[CompilerGenerated]
		set
		{
			field13031_A = value;
		}
	}

	[JsonIgnore]
	public IEnumerable<Type1156_r> NeedDefs => from P_0 in Needs.Select(Type1157_S.Method11115_A)
		where P_0 != null
		select P_0;
}
