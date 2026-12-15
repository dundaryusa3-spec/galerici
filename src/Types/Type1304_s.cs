using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Recovered_b;

namespace Recovered_C;

public sealed class Type1304_s
{

	[CompilerGenerated]
	private List<Type1120_M> field12937_A = new List<Type1120_M>();

	[CompilerGenerated]
	private List<string> field12938_A = new List<string>();

	[CompilerGenerated]
	private int field12939_A;

	public const int field12940_a = 1;

	[CompilerGenerated]
	private int field12941_B;

	[CompilerGenerated]
	private int field12942_b;

	[CompilerGenerated]
	private bool field12943_A;

	[CompilerGenerated]
	private bool field12944_a;

	[CompilerGenerated]
	private Dictionary<string, string> field12945_A = new Dictionary<string, string>();

	[CompilerGenerated]
	private List<Type1307_T> field12946_A = new List<Type1307_T>();

	[CompilerGenerated]
	private Type1308_t field12947_A;

	[CompilerGenerated]
	private List<Type1309_U> field12948_A = new List<Type1309_U>();

	[CompilerGenerated]
	private Dictionary<string, int> field12949_A = new Dictionary<string, int>();

	[CompilerGenerated]
	private List<Type1310_u> field12950_A = new List<Type1310_u>();

	[CompilerGenerated]
	private Type1311_V field12951_A = new Type1311_V();

	[CompilerGenerated]
	private int field12952_C;

	[CompilerGenerated]
	private int field12953_c;

	[CompilerGenerated]
	private int field12954_D;

	[CompilerGenerated]
	private Type1301_r field12955_A = new Type1301_r();

	[CompilerGenerated]
	private int field12956_d;

	public const int field12957_E = 1;

	public List<Type1120_M> Book
	{
		[CompilerGenerated]
		get
		{
			return field12937_A;
		}
		[CompilerGenerated]
		set
		{
			field12937_A = value;
		}
	}

	public List<string> SetsTold
	{
		[CompilerGenerated]
		get
		{
			return field12938_A;
		}
		[CompilerGenerated]
		set
		{
			field12938_A = value;
		}
	}

	public int BookVer
	{
		[CompilerGenerated]
		get
		{
			return field12939_A;
		}
		[CompilerGenerated]
		set
		{
			field12939_A = value;
		}
	}

	public int BoughtDay
	{
		[CompilerGenerated]
		get
		{
			return field12941_B;
		}
		[CompilerGenerated]
		set
		{
			field12941_B = value;
		}
	}

	public int ReadyDay
	{
		[CompilerGenerated]
		get
		{
			return field12942_b;
		}
		[CompilerGenerated]
		set
		{
			field12942_b = value;
		}
	}

	public bool Announced
	{
		[CompilerGenerated]
		get
		{
			return field12943_A;
		}
		[CompilerGenerated]
		set
		{
			field12943_A = value;
		}
	}

	public bool Visited
	{
		[CompilerGenerated]
		get
		{
			return field12944_a;
		}
		[CompilerGenerated]
		set
		{
			field12944_a = value;
		}
	}

	public Dictionary<string, string> Pick
	{
		[CompilerGenerated]
		get
		{
			return field12945_A;
		}
		[CompilerGenerated]
		set
		{
			field12945_A = value;
		}
	}

	public List<Type1307_T> Junk
	{
		[CompilerGenerated]
		get
		{
			return field12946_A;
		}
		[CompilerGenerated]
		set
		{
			field12946_A = value;
		}
	}

	public Type1308_t Project
	{
		[CompilerGenerated]
		get
		{
			return field12947_A;
		}
		[CompilerGenerated]
		set
		{
			field12947_A = value;
		}
	}

	public List<Type1309_U> Shelf
	{
		[CompilerGenerated]
		get
		{
			return field12948_A;
		}
		[CompilerGenerated]
		set
		{
			field12948_A = value;
		}
	}

	public Dictionary<string, int> OldParts
	{
		[CompilerGenerated]
		get
		{
			return field12949_A;
		}
		[CompilerGenerated]
		set
		{
			field12949_A = value;
		}
	}

	public List<Type1310_u> Orders
	{
		[CompilerGenerated]
		get
		{
			return field12950_A;
		}
		[CompilerGenerated]
		set
		{
			field12950_A = value;
		}
	}

	public Type1311_V Loak
	{
		[CompilerGenerated]
		get
		{
			return field12951_A;
		}
		[CompilerGenerated]
		set
		{
			field12951_A = value;
		}
	}

	public int ItemSeq
	{
		[CompilerGenerated]
		get
		{
			return field12952_C;
		}
		[CompilerGenerated]
		set
		{
			field12952_C = value;
		}
	}

	public int NightDay
	{
		[CompilerGenerated]
		get
		{
			return field12953_c;
		}
		[CompilerGenerated]
		set
		{
			field12953_c = value;
		}
	}

	public int Restored
	{
		[CompilerGenerated]
		get
		{
			return field12954_D;
		}
		[CompilerGenerated]
		set
		{
			field12954_D = value;
		}
	}

	public Type1301_r Klub
	{
		[CompilerGenerated]
		get
		{
			return field12955_A;
		}
		[CompilerGenerated]
		set
		{
			field12955_A = value;
		}
	}

	public int PriceVer
	{
		[CompilerGenerated]
		get
		{
			return field12956_d;
		}
		[CompilerGenerated]
		set
		{
			field12956_d = value;
		}
	}

	private void Method13065_A()
	{
		if (Book == null)
		{
			List<Type1120_M> list = (Book = new List<Type1120_M>());
		}
		if (SetsTold == null)
		{
			List<string> list3 = (SetsTold = new List<string>());
		}
		Book.RemoveAll((Type1120_M P_0) => P_0 == null || Type1122_N.Method10862_b(P_0.Key) < 0);
		if (BookVer >= 1)
		{
			return;
		}
		BookVer = 1;
		List<(string, int, int, int)> list5 = (from P_0 in Shelf ?? new List<Type1309_U>()
			where P_0 != null
			select (DefId: P_0.DefId, Fungsi: P_0.Fungsi, Asli: P_0.Asli, Day: P_0.Day)).ToList();
		Type1308_t project = Project;
		if (project != null && project.Done && project.Item != null)
		{
			list5.Add((project.Item.DefId, project.Fungsi, project.Asli, 0));
		}
		foreach (var item in list5)
		{
			var (field12966_A, num, num2, day) = item;
			if (Type1122_N.Method10862_b(field12966_A) >= 0)
			{
				int num3 = Type1122_N.Method10864_A(num2, num, 95);
				Type1120_M type1120_M = Book.FirstOrDefault((Type1120_M P_0) => P_0.Key == field12966_A);
				if (type1120_M == null)
				{
					List<Type1120_M> book = Book;
					Type1120_M obj = new Type1120_M
					{
						Key = field12966_A,
						Medal = 0
					};
					type1120_M = obj;
					book.Add(obj);
				}
				type1120_M.Count++;
				if (type1120_M.Medal == 0 || Type1122_N.Method10866_A(num3, num2, num, type1120_M))
				{
					type1120_M.Medal = num3;
					type1120_M.Asli = num2;
					type1120_M.Fungsi = num;
					type1120_M.Day = day;
				}
			}
		}
	}

	public void Method13098_a()
	{
		if (Klub == null)
		{
			Type1301_r type1301_r = (Klub = new Type1301_r());
		}
		Klub.Method13053_A();
		if (PriceVer < 1)
		{
			PriceVer = 1;
			if (Shelf != null)
			{
				foreach (Type1309_U item in Shelf)
				{
					if (item != null)
					{
						item.Full = true;
					}
				}
			}
			Type1308_t project = Project;
			if (project != null && project.Done)
			{
				Project.Full = true;
			}
		}
		if (Pick == null)
		{
			Dictionary<string, string> dictionary = (Pick = new Dictionary<string, string>());
		}
		if (Junk == null)
		{
			List<Type1307_T> list = (Junk = new List<Type1307_T>());
		}
		if (Shelf == null)
		{
			List<Type1309_U> list3 = (Shelf = new List<Type1309_U>());
		}
		if (OldParts == null)
		{
			Dictionary<string, int> dictionary3 = (OldParts = new Dictionary<string, int>());
		}
		if (Orders == null)
		{
			List<Type1310_u> list5 = (Orders = new List<Type1310_u>());
		}
		Type1311_V type1311_V;
		if (Loak == null)
		{
			type1311_V = (Loak = new Type1311_V());
		}
		type1311_V = Loak;
		if (type1311_V.Offer == null)
		{
			List<Type1307_T> list = (type1311_V.Offer = new List<Type1307_T>());
		}
		type1311_V = Loak;
		if (type1311_V.Parts == null)
		{
			List<string> list8 = (type1311_V.Parts = new List<string>());
		}
		Junk.RemoveAll((Type1307_T P_0) => P_0 == null || Type1161_t.Method11169_A(P_0.DefId) == null);
		Shelf.RemoveAll((Type1309_U P_0) => P_0 == null || Type1161_t.Method11169_A(P_0.DefId) == null);
		Loak.Offer.RemoveAll((Type1307_T P_0) => P_0 == null || Type1161_t.Method11169_A(P_0.DefId) == null);
		Orders.RemoveAll((Type1310_u P_0) => P_0 == null);
		foreach (Type1307_T item2 in Junk.Concat(Loak.Offer))
		{
			if (item2.Layers == null)
			{
				List<string> list8 = (item2.Layers = new List<string>());
			}
		}
		if (Project != null && (Project.Item == null || Type1161_t.Method11169_A(Project.Item.DefId) == null))
		{
			Project = null;
		}
		if (Project != null)
		{
			Type1307_T current2 = Project.Item;
			if (current2.Layers == null)
			{
				List<string> list8 = (current2.Layers = new List<string>());
			}
			Type1308_t project = Project;
			if (project.StepScores == null)
			{
				List<float> list12 = (project.StepScores = new List<float>());
			}
			project = Project;
			if (project.Parts == null)
			{
				List<int> list14 = (project.Parts = new List<int>());
			}
			Project.Tear?.Method11420_A();
		}
		Method13065_A();
	}
}
