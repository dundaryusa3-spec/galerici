using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Recovered_b;

namespace Recovered_C;

public sealed class Type1301_r
{

	[CompilerGenerated]
	private int field12915_A;

	[CompilerGenerated]
	private float field12916_A;

	[CompilerGenerated]
	private int field12917_a;

	[CompilerGenerated]
	private int field12918_B;

	[CompilerGenerated]
	private string field12919_A;

	[CompilerGenerated]
	private Type1114_k field12920_A;

	[CompilerGenerated]
	private bool field12921_A;

	[CompilerGenerated]
	private int field12922_b;

	[CompilerGenerated]
	private bool field12923_a;

	[CompilerGenerated]
	private string field12924_a;

	[CompilerGenerated]
	private Dictionary<string, int> field12925_A = new Dictionary<string, int>();

	[CompilerGenerated]
	private List<Type1300_R> field12926_A = new List<Type1300_R>();

	[CompilerGenerated]
	private List<string> field12927_A = new List<string>();

	[CompilerGenerated]
	private string field12928_B;

	public int NextDay
	{
		[CompilerGenerated]
		get
		{
			return field12915_A;
		}
		[CompilerGenerated]
		set
		{
			field12915_A = value;
		}
	}

	public float NextMinute
	{
		[CompilerGenerated]
		get
		{
			return field12916_A;
		}
		[CompilerGenerated]
		set
		{
			field12916_A = value;
		}
	}

	public int Count
	{
		[CompilerGenerated]
		get
		{
			return field12917_a;
		}
		[CompilerGenerated]
		set
		{
			field12917_a = value;
		}
	}

	public int VisitDay
	{
		[CompilerGenerated]
		get
		{
			return field12918_B;
		}
		[CompilerGenerated]
		set
		{
			field12918_B = value;
		}
	}

	public string Who
	{
		[CompilerGenerated]
		get
		{
			return field12919_A;
		}
		[CompilerGenerated]
		set
		{
			field12919_A = value;
		}
	}

	public Type1114_k Want
	{
		[CompilerGenerated]
		get
		{
			return field12920_A;
		}
		[CompilerGenerated]
		set
		{
			field12920_A = value;
		}
	}

	public bool ForOrder
	{
		[CompilerGenerated]
		get
		{
			return field12921_A;
		}
		[CompilerGenerated]
		set
		{
			field12921_A = value;
		}
	}

	public int Answer
	{
		[CompilerGenerated]
		get
		{
			return field12922_b;
		}
		[CompilerGenerated]
		set
		{
			field12922_b = value;
		}
	}

	public bool Over
	{
		[CompilerGenerated]
		get
		{
			return field12923_a;
		}
		[CompilerGenerated]
		set
		{
			field12923_a = value;
		}
	}

	public string LastWho
	{
		[CompilerGenerated]
		get
		{
			return field12924_a;
		}
		[CompilerGenerated]
		set
		{
			field12924_a = value;
		}
	}

	public Dictionary<string, int> Trust
	{
		[CompilerGenerated]
		get
		{
			return field12925_A;
		}
		[CompilerGenerated]
		set
		{
			field12925_A = value;
		}
	}

	public List<Type1300_R> Orders
	{
		[CompilerGenerated]
		get
		{
			return field12926_A;
		}
		[CompilerGenerated]
		set
		{
			field12926_A = value;
		}
	}

	public List<string> Known
	{
		[CompilerGenerated]
		get
		{
			return field12927_A;
		}
		[CompilerGenerated]
		set
		{
			field12927_A = value;
		}
	}

	public string NextWho
	{
		[CompilerGenerated]
		get
		{
			return field12928_B;
		}
		[CompilerGenerated]
		set
		{
			field12928_B = value;
		}
	}

	public void Method13053_A()
	{
		if (Known == null)
		{
			List<string> list = (Known = new List<string>());
		}
		if (NextWho != null && Type1116_l.Method10809_A(NextWho) == null)
		{
			NextWho = null;
		}
		if (Trust == null)
		{
			Dictionary<string, int> dictionary = (Trust = new Dictionary<string, int>());
		}
		if (Orders == null)
		{
			List<Type1300_R> list3 = (Orders = new List<Type1300_R>());
		}
		Orders.RemoveAll((Type1300_R P_0) => P_0 == null || Type1116_l.Method10809_A(P_0.Who) == null || P_0.Want == null || Type1161_t.Method11169_A(P_0.Want.DefId) == null);
		if (VisitDay > 0 && (Type1116_l.Method10809_A(Who) == null || Want == null || Type1161_t.Method11169_A(Want.DefId) == null))
		{
			VisitDay = 0;
			Who = null;
			Want = null;
		}
	}
}
