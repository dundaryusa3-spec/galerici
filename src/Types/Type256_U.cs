using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Godot;
using Recovered_B;
using Recovered_C;
using Recovered_a;
using Recovered_b;
using ServisJaya;

namespace Recovered_A;

public sealed class Type256_U
{

	[CompilerGenerated]
	private readonly Type863_A field2067_A;

	[CompilerGenerated]
	private readonly Node3D field2068_A;

	[CompilerGenerated]
	private readonly bool field2069_A;

	private readonly Type129_K field2070_A;

	private readonly Vector3 field2071_A;

	private readonly Dictionary<string, List<Node3D>> field2072_A = new Dictionary<string, List<Node3D>>();

	private readonly Dictionary<string, int> field2073_A = new Dictionary<string, int>();

	private readonly Dictionary<string, List<int>> field2074_A = new Dictionary<string, List<int>>();

	private readonly Dictionary<Node3D, Transform3D> field2075_A = new Dictionary<Node3D, Transform3D>();

	private static readonly string[] field2076_A = new string[11]
	{
		"C", "Q", "IC", "Fuse", "R", "TP", "Pad", "Screw", "Seam", "CoverScrew",
		"Coil"
	};

	public const string field2077_A = "Coil";

	public const string field2078_a = "Cord";

	public const string field2079_B = "Hdmi";

	public const string field2080_b = "Thermo";

	public const string field2081_C = "Speaker";

	public const string field2082_c = "CoverScrew";

	public static readonly Color field2083_A = new Color(0.36f, 0.3f, 0.27f);

	[CompilerGenerated]
	private bool field2084_a;

	public const string field2085_D = "Shield";

	public const string field2086_d = "Flex_Batt";

	public const string field2087_E = "Port";

	private static readonly Dictionary<string, int[]> field2088_A = new Dictionary<string, int[]>
	{
		["Shield"] = new int[4] { 7, 0, 1, 2 },
		["Port"] = new int[4] { 6, 3, 5, 4 },
		["Flex_Batt"] = new int[2] { 6, 3 }
	};

	private static readonly string[] field2089_a = new string[3] { "Battery_Swollen", "Battery_New", "PullTab" };

	private readonly Dictionary<string, bool> field2090_A = new Dictionary<string, bool>();

	public Type863_A Ticket
	{
		[CompilerGenerated]
		get
		{
			return field2067_A;
		}
	}

	public Node3D Root
	{
		[CompilerGenerated]
		get
		{
			return field2068_A;
		}
	}

	public bool IsPhone
	{
		[CompilerGenerated]
		get
		{
			return field2069_A;
		}
	}

	public bool CoverOpen
	{
		[CompilerGenerated]
		get
		{
			return field2084_a;
		}
		[CompilerGenerated]
		private set
		{
			field2084_a = value;
		}
	}

	public bool HasCover
	{
		get
		{
			if (!IsPhone && Method1855_B("CoverScrew").Count > 0)
			{
				return Method1854_a("BackCover") != null;
			}
			return false;
		}
	}

	public Node3D HdmiNode => Method1854_a("Hdmi_0");

	public Node3D HdmiBadNode => Method1854_a("Hdmi_0_Bad") ?? HdmiNode;

	public Node3D ThermoNode => Method1854_a("Thermo_0");

	public Node3D ThermoBadNode => Method1854_a("Thermo_0_Bad") ?? ThermoNode;

	public Node3D CordNode => Method1854_a("Cord");

	public Node3D CordBadNode => Method1854_a("Cord_Bad") ?? Method1854_a("Cord");

	public Type256_U(Type863_A P_0, Node3D P_1, Type129_K P_2)
	{
		field2067_A = P_0;
		field2068_A = P_1;
		field2070_A = P_2 ?? new Type129_K();
		field2071_A = field2070_A.Method1122_A("device");
		field2069_A = P_0?.Device?.IsPhone == true;
		string[] array = field2076_A;
		foreach (string text in array)
		{
			field2072_A[text] = Method1853_A(text);
		}
		Method1857_A();
	}

	private List<Node3D> Method1853_A(string P_0)
	{
		List<(int, Node3D)> list = new List<(int, Node3D)>();
		if (Root != null)
		{
			foreach (Node3D item in Root.Method10164_A<Node3D>())
			{
				string text = item.Name;
				if (text.StartsWith(P_0 + "_", StringComparison.Ordinal) && int.TryParse(text.Substring(P_0.Length + 1), out var result))
				{
					list.Add((result, item));
				}
			}
		}
		list.Sort(((int n, Node3D node) a, (int n, Node3D node) b) => a.n.CompareTo(b.n));
		return list.Select<(int, Node3D), Node3D>(((int n, Node3D node) x) => x.node).ToList();
	}

	public Node3D Method1854_a(string P_0)
	{
		return Root?.Method10163_a(P_0);
	}

	public IReadOnlyList<Node3D> Method1855_B(string P_0)
	{
		P_0 = (P_0 ?? "").TrimEnd('_');
		if (!field2072_A.TryGetValue(P_0, out var value))
		{
			value = (field2072_A[P_0] = Method1853_A(P_0));
		}
		return value;
	}

	private Node3D Method1856_A(string P_0, int P_1)
	{
		IReadOnlyList<Node3D> readOnlyList = Method1855_B(P_0);
		if (P_1 < 0 || P_1 >= readOnlyList.Count)
		{
			return null;
		}
		return readOnlyList[P_1];
	}

	private void Method1857_A()
	{
		Random random = new Random((Ticket?.Seed ?? 1) * 31 + 24301);
		string[] array = new string[5] { "C", "Q", "IC", "Fuse", "R" };
		foreach (string text in array)
		{
			int count = Method1855_B(text).Count;
			int num = random.Next(0, Math.Max(1, count));
			field2073_A[text] = ((count > 0) ? num : (-1));
		}
		field2073_A["Speaker"] = ((Method1855_B("Speaker").Count <= 0) ? (-1) : 0);
		Type1087_B[] array2 = Ticket?.Steps ?? Array.Empty<Type1087_B>();
		int count2 = Method1855_B("Coil").Count;
		field2073_A["Coil"] = ((count2 > 0) ? new Random((Ticket?.Seed ?? 1) * 53 + 49169).Next(0, count2) : (-1));
		Node3D node3D = null;
		Type1087_B[] array3 = array2;
		foreach (Type1087_B type1087_B in array3)
		{
			if (type1087_B.Kind == StepKind.Wind && field2073_A["Coil"] >= 0)
			{
				node3D = Method1856_A("Coil", field2073_A["Coil"]);
				break;
			}
			if (type1087_B.Kind == StepKind.Strip)
			{
				Node3D node3D2 = Method1854_a("Cord");
				if (node3D2 != null)
				{
					node3D = node3D2;
					break;
				}
			}
			if (type1087_B.Kind == StepKind.Install && type1087_B.Target != null && field2073_A.TryGetValue(type1087_B.Target, out var value) && value >= 0)
			{
				node3D = Method1856_A(type1087_B.Target, value);
				break;
			}
			if (type1087_B.Kind == StepKind.Quiz && field2073_A["R"] >= 0)
			{
				node3D = Method1856_A("R", field2073_A["R"]);
				break;
			}
		}
		IReadOnlyList<Node3D> readOnlyList = Method1855_B("TP");
		int num2 = random.Next(0, Math.Max(1, readOnlyList.Count));
		field2073_A["TP"] = ((readOnlyList.Count == 0) ? (-1) : ((node3D != null) ? Method1858_A(readOnlyList, node3D, 1)[0] : num2));
		IReadOnlyList<Node3D> readOnlyList2 = Method1855_B("Pad");
		int index = random.Next(0, Math.Max(1, readOnlyList2.Count));
		Type1087_B type1087_B2 = array2.FirstOrDefault((Type1087_B P_0) => P_0.Kind == StepKind.Solder);
		List<int> list = new List<int>();
		if (readOnlyList2.Count > 0)
		{
			int num3 = Mathf.Clamp((type1087_B2 != null && type1087_B2.Count > 0) ? type1087_B2.Count : 2, 1, readOnlyList2.Count);
			Node3D node3D3 = ((type1087_B2?.Target == "R" && field2073_A["R"] >= 0) ? Method1856_A("R", field2073_A["R"]) : (node3D ?? Method1854_a("Cord") ?? readOnlyList2[index]));
			list = Method1858_A(readOnlyList2, node3D3, num3);
			list.Sort();
		}
		field2074_A["Pad"] = list;
		field2073_A["Pad"] = ((list.Count > 0) ? list[0] : (-1));
	}

	private static List<int> Method1858_A(IReadOnlyList<Node3D> P_0, Node3D P_1, int P_2)
	{
		Vector3 field2104_A = P_1.Position;
		return (from index in Enumerable.Range(0, P_0.Count)
			orderby new Vector2(P_0[index].Position.X - field2104_A.X, P_0[index].Position.Z - field2104_A.Z).LengthSquared()
			select index).ThenBy((int result) => result).Take(P_2).ToList();
	}

	public int Method1859_b(string P_0)
	{
		if (!field2073_A.TryGetValue((P_0 ?? "").TrimEnd('_'), out var value))
		{
			return -1;
		}
		return value;
	}

	public void Method1860_a(string P_0, int P_1)
	{
		field2073_A[(P_0 ?? "").TrimEnd('_')] = P_1;
	}

	public void Method1861_A(IEnumerable<int> P_0)
	{
		List<int> list = (from result in (P_0 ?? Enumerable.Empty<int>()).Distinct()
			orderby result
			select result).ToList();
		field2074_A["Pad"] = list;
		field2073_A["Pad"] = ((list.Count > 0) ? list[0] : (-1));
	}

	public IReadOnlyList<int> Method1862_C(string P_0)
	{
		P_0 = (P_0 ?? "").TrimEnd('_');
		if (field2074_A.TryGetValue(P_0, out var value))
		{
			return value;
		}
		int num = Method1859_b(P_0);
		if (num < 0)
		{
			return new List<int>();
		}
		return new List<int> { num };
	}

	public Node3D Method1863_B(string P_0, int P_1 = -1)
	{
		return Method1856_A((P_0 ?? "").TrimEnd('_'), (P_1 >= 0) ? P_1 : Method1859_b(P_0));
	}

	public Node3D Method1864_b(string P_0, int P_1 = -1)
	{
		Node3D node3D = Method1863_B(P_0, P_1);
		if (node3D == null)
		{
			return null;
		}
		return Method1854_a(string.Concat(node3D.Name, "_Bad")) ?? node3D;
	}

	public IReadOnlyList<int> Method1865_A(int P_0)
	{
		int count = Method1855_B("Screw").Count;
		if (count == 0)
		{
			return new List<int>();
		}
		if (P_0 <= 0 || P_0 >= count)
		{
			return Enumerable.Range(0, count).ToList();
		}
		List<int> list = new List<int>();
		for (int i = 0; i < P_0; i++)
		{
			list.Add(Mathf.Min(count - 1, Mathf.FloorToInt((float)(i * count) / (float)P_0)));
		}
		return list.Distinct().ToList();
	}

	public bool Method1867_A(Type1087_B P_0)
	{
		if (P_0 != null && P_0.Kind == StepKind.Screws && P_0.Target == "CoverScrew")
		{
			return HasCover;
		}
		return false;
	}

	public static int Method1868_c(string P_0)
	{
		if (P_0 == null || !field2088_A.TryGetValue(P_0, out var value))
		{
			return 0;
		}
		return value.Length;
	}

	private bool Method1869_a(Type1087_B P_0)
	{
		if (IsPhone && P_0 != null && P_0.Kind == StepKind.Screws && P_0.Target != null)
		{
			return field2088_A.ContainsKey(P_0.Target);
		}
		return false;
	}

	public Node3D Method1870_B(Type1087_B P_0)
	{
		if (!IsPhone || P_0 == null || P_0.Kind != StepKind.Screws || (!(P_0.Target == "Shield") && Method1869_a(P_0)))
		{
			return null;
		}
		return Method1854_a("Shield");
	}

	public Node3D Method1871_b(Type1087_B P_0)
	{
		if (!Method1869_a(P_0) || !(P_0.Target != "Shield"))
		{
			return null;
		}
		return Method1854_a(P_0.Target);
	}

	public Transform3D Method1872_A(Node3D P_0)
	{
		Transform3D transform3D = Method1876_a(P_0);
		if (P_0 == null)
		{
			return transform3D;
		}
		bool flag = P_0.Name == (StringName)"Flex_Batt";
		Vector3 vector = (flag ? new Vector3(0f, 0f, -0.0207f) : Vector3.Zero);
		Vector3 origin = (flag ? new Vector3(0f, 0.0016f, -0.004f) : new Vector3(0f, 0.0008f, -0.0018f));
		Basis basis = new Basis(Vector3.Up, Mathf.DegToRad(flag ? 6f : 9f)) * new Basis(Vector3.Right, Mathf.DegToRad(flag ? (-9f) : (-7f)));
		Transform3D transform3D2 = new Transform3D(Basis.Identity, vector) * new Transform3D(basis, Vector3.Zero) * new Transform3D(Basis.Identity, -vector);
		return transform3D * new Transform3D(Basis.Identity, origin) * transform3D2;
	}

	public void Method1873_A(Node3D P_0, bool P_1)
	{
		if (P_0 != null)
		{
			P_0.Transform = (P_1 ? Method1872_A(P_0) : Method1876_a(P_0));
		}
	}

	public IReadOnlyList<Node3D> Method1874_C(Type1087_B P_0)
	{
		if (!Method1867_A(P_0))
		{
			if (!Method1869_a(P_0))
			{
				return (from num in Method1865_A(P_0?.Count ?? 0)
					select Method1856_A("Screw", num) into node3D
					where node3D != null
					select node3D).ToList();
			}
			return (from num in field2088_A[P_0.Target]
				select Method1856_A("Screw", num) into node3D
				where node3D != null
				select node3D).ToList();
		}
		return Method1855_B("CoverScrew").ToList();
	}

	public Type255_t Method1875_c(Type1087_B P_0)
	{
		string text = P_0?.Target ?? "";
		Type255_t type255_t = new Type255_t
		{
			field2062_A = text
		};
		switch (text)
		{
		case "Battery":
		{
			type255_t.field2064_a = Method1854_a("Battery_New");
			Node3D node3D = Method1854_a("Battery_Swollen");
			type255_t.field2063_A = ((node3D != null && node3D.Visible) ? node3D : null);
			break;
		}
		case "Flex_LCD":
		case "Flex_Batt":
		case "Port":
			type255_t.field2064_a = (type255_t.field2063_A = Method1854_a(text));
			break;
		default:
			type255_t.field2064_a = Method1863_B(text);
			type255_t.field2063_A = Method1864_b(text);
			if (type255_t.field2064_a == null)
			{
				type255_t.field2064_a = Method1854_a(text);
				type255_t.field2063_A = type255_t.field2064_a;
			}
			else if (Ticket?.Free != null && type255_t.field2063_A != type255_t.field2064_a)
			{
				Node3D field2063_A = type255_t.field2063_A;
				if (field2063_A != null && !field2063_A.Visible)
				{
					type255_t.field2063_A = type255_t.field2064_a;
				}
			}
			break;
		}
		Node3D node3D2 = ((text == "Battery") ? Method1854_a("Slot_Battery") : ((text == "Flex_LCD") ? Method1854_a("Slot_LCD") : null));
		if (node3D2 == null)
		{
			node3D2 = type255_t.field2064_a ?? type255_t.field2063_A;
		}
		if (node3D2 != null)
		{
			Transform3D value;
			Vector3 vector = ((node3D2 == type255_t.field2064_a && field2075_A.TryGetValue(node3D2, out value)) ? value.Origin : node3D2.Position);
			type255_t.field2065_A = ((node3D2.GetParent() is Node3D node3D3) ? (node3D3.GlobalTransform * vector) : vector);
		}
		else if (Root != null)
		{
			type255_t.field2065_A = Root.GlobalPosition;
		}
		Aabb aabb = Type260_u.Method1929_b(type255_t.field2064_a ?? type255_t.field2063_A);
		type255_t.field2066_A = Mathf.Clamp(Mathf.Max(aabb.Size.X, aabb.Size.Z) * 0.5f, 0.004f, 0.04f);
		return type255_t;
	}

	public Transform3D Method1876_a(Node3D P_0)
	{
		if (P_0 == null)
		{
			return Transform3D.Identity;
		}
		if (!field2075_A.TryGetValue(P_0, out var value))
		{
			value = (field2075_A[P_0] = P_0.Transform);
		}
		return value;
	}

	public void Method1877_B(Node3D P_0)
	{
		if (P_0 != null)
		{
			P_0.Transform = Method1876_a(P_0);
		}
	}

	private void Method1878_A(string P_0, bool P_1)
	{
		Node3D node3D = Method1854_a(P_0);
		if (node3D != null)
		{
			node3D.Visible = P_1;
		}
	}

	public void Method1879_a()
	{
		if (Root == null)
		{
			return;
		}
		foreach (Node3D item in Root.Method10164_A<Node3D>())
		{
			Method1876_a(item);
		}
		foreach (Node3D item2 in Root.Method10164_A<Node3D>())
		{
			if (((string?)item2.Name).EndsWith("_Bad", StringComparison.Ordinal))
			{
				item2.Visible = false;
			}
		}
		Type1087_B[] array = Ticket?.Steps ?? Array.Empty<Type1087_B>();
		if (!IsPhone)
		{
			bool visible = ((Ticket?.Free != null) ? (!Ticket.Free.CoverOff) : (array.Any(Method1867_A) || (array.Length != 0 && array.All((Type1087_B P_0) => P_0.Kind == StepKind.Soft))));
			Node3D node3D = Method1854_a("BackCover");
			if (node3D != null)
			{
				Method1877_B(node3D);
				node3D.Visible = visible;
			}
			foreach (Node3D item3 in Method1855_B("CoverScrew"))
			{
				Method1877_B(item3);
				item3.Visible = visible;
			}
		}
		if (Ticket?.Free != null)
		{
			Method1880_B();
			return;
		}
		Type863_A ticket = Ticket;
		if (ticket != null && ticket.IsPc)
		{
			Type424_C.Method3127_A(this);
			return;
		}
		if (Ticket?.Resto != null)
		{
			Method1882_a(0);
			return;
		}
		Type1087_B[] array2 = array;
		foreach (Type1087_B type1087_B in array2)
		{
			switch (type1087_B.Kind)
			{
			case StepKind.Install:
				if (!array.Any((Type1087_B P_0) => P_0.Kind == StepKind.Short))
				{
					Method1883_d(type1087_B);
				}
				break;
			case StepKind.Solder:
				foreach (int item4 in Method1862_C("Pad"))
				{
					Method1894_A(item4, false);
				}
				break;
			case StepKind.Wind:
				Method1893_b(true);
				break;
			case StepKind.Strip:
				Method1892_B(true);
				break;
			case StepKind.Hdmi:
				Method1886_A(true);
				break;
			case StepKind.Thermo:
				Method1889_a(true);
				break;
			}
		}
		if (IsPhone)
		{
			bool flag = array.Any((Type1087_B P_0) => P_0.Kind == StepKind.PullTab);
			Method1878_A("Battery_Swollen", flag);
			Method1878_A("Battery_New", !flag);
			Method1878_A("PullTab", true);
			Method1878_A("Shield", true);
			Method1897_C(false);
		}
	}

	public void Method1880_B()
	{
		Type1105_J field2105_A = Ticket?.Free;
		if (field2105_A == null || Root == null)
		{
			return;
		}
		Type1101_H type1101_H = Type1106_j.Method10748_a(Ticket);
		string[] array = new string[4] { "C", "Fuse", "Pad", "Speaker" };
		foreach (string text in array)
		{
			IReadOnlyList<Node3D> readOnlyList = Method1855_B(text);
			for (int j = 0; j < readOnlyList.Count; j++)
			{
				Method1877_B(readOnlyList[j]);
				readOnlyList[j].Visible = true;
				Node3D node3D = Method1854_a(string.Concat(readOnlyList[j].Name, "_Bad"));
				if (node3D != null)
				{
					Method1877_B(node3D);
					node3D.Visible = false;
				}
			}
		}
		array = new string[3] { "Q", "IC", "R" };
		foreach (string text2 in array)
		{
			foreach (Node3D item in Method1855_B(text2))
			{
				Method1877_B(item);
				item.Visible = true;
				Type260_u.Method1924_B(item);
			}
		}
		if (type1101_H != null && !Type1106_j.Method10751_b(Ticket))
		{
			if (type1101_H.Target == "Pad")
			{
				int[] pads = type1101_H.Pads;
				foreach (int num in pads)
				{
					if (!field2105_A.PadsDone.Contains(num))
					{
						Method1894_A(num, false);
					}
				}
			}
			else if (type1101_H.Target != "Dust")
			{
				Node3D node3D2 = Method1856_A(type1101_H.Target, type1101_H.Index);
				Node3D node3D3 = ((node3D2 != null) ? Method1854_a(string.Concat(node3D2.Name, "_Bad")) : null);
				if (node3D3 != null)
				{
					node3D3.Visible = true;
					node3D2.Visible = false;
				}
				else if (node3D2 != null && type1101_H.Scorched)
				{
					Type260_u.Method1922_A(node3D2, field2083_A);
				}
			}
		}
		Method1861_A((type1101_H?.Target == "Pad") ? type1101_H.Pads.Where((int P_0) => !field2105_A.PadsDone.Contains(P_0)) : null);
		foreach (Node3D item2 in Method1855_B("Screw"))
		{
			Method1877_B(item2);
			item2.Visible = true;
		}
		Node3D node3D4 = Method1854_a("BackCover");
		if (node3D4 != null)
		{
			Method1877_B(node3D4);
			node3D4.Visible = !field2105_A.CoverOff;
		}
		foreach (Node3D item3 in Method1855_B("CoverScrew"))
		{
			Method1877_B(item3);
			item3.Visible = !field2105_A.CoverOff;
		}
	}

	public void Method1881_D(Type1087_B P_0)
	{
		if (P_0 == null || Root == null)
		{
			return;
		}
		switch (P_0.Kind)
		{
		case StepKind.Screws:
			foreach (Node3D item in Method1874_C(P_0))
			{
				Method1877_B(item);
				item.Visible = P_0.Closing;
			}
			if (IsPhone)
			{
				Node3D node3D3 = Method1870_B(P_0);
				if (node3D3 != null)
				{
					Method1877_B(node3D3);
					node3D3.Visible = P_0.Closing;
				}
				Node3D node3D4 = Method1871_b(P_0);
				if (node3D4 != null)
				{
					Method1873_A(node3D4, !P_0.Closing);
				}
			}
			else if (Method1867_A(P_0))
			{
				Node3D node3D5 = Method1854_a("BackCover");
				if (node3D5 != null)
				{
					Method1877_B(node3D5);
					node3D5.Visible = P_0.Closing;
				}
			}
			break;
		case StepKind.Pry:
			Method1897_C(true);
			break;
		case StepKind.PullTab:
			Method1878_A("Battery_Swollen", false);
			Method1878_A("PullTab", false);
			break;
		case StepKind.Seal:
		{
			foreach (Node3D item2 in Method1855_B("Screw"))
			{
				Method1877_B(item2);
				item2.Visible = true;
			}
			Node3D node3D2 = Method1854_a("Shield");
			if (node3D2 != null)
			{
				Method1877_B(node3D2);
				node3D2.Visible = true;
			}
			if (IsPhone)
			{
				string[] array = new string[2] { "Flex_Batt", "Port" };
				foreach (string text2 in array)
				{
					Method1877_B(Method1854_a(text2));
				}
			}
			Method1897_C(false);
			break;
		}
		case StepKind.Solder:
		{
			foreach (int item3 in Method1862_C("Pad"))
			{
				Method1894_A(item3, true);
			}
			break;
		}
		case StepKind.Install:
		{
			Type255_t type255_t = Method1875_c(P_0);
			if (type255_t.field2063_A != null && !type255_t.SameNode)
			{
				Method1877_B(type255_t.field2063_A);
				type255_t.field2063_A.Visible = false;
			}
			if (type255_t.field2064_a != null)
			{
				Type260_u.Method1924_B(type255_t.field2064_a);
				Method1877_B(type255_t.field2064_a);
				type255_t.field2064_a.Visible = true;
			}
			break;
		}
		case StepKind.PcPlace:
		case StepKind.PcMount:
		case StepKind.PcCable:
		case StepKind.PcTest:
			Type424_C.Method3128_A(this, P_0);
			break;
		case StepKind.Wind:
			Method1893_b(false);
			break;
		case StepKind.Strip:
			Method1892_B(false);
			break;
		case StepKind.Hdmi:
			Method1886_A(false);
			break;
		case StepKind.Thermo:
			Method1889_a(false);
			break;
		case StepKind.Repaste:
		{
			string[] array = new string[6] { "Sink", "SinkMarks", "SinkScrew_0", "SinkScrew_1", "SinkScrew_2", "SinkScrew_3" };
			foreach (string text in array)
			{
				Node3D node3D = Method1854_a(text);
				if (node3D != null)
				{
					Method1877_B(node3D);
					node3D.Visible = true;
				}
			}
			break;
		}
		case StepKind.Short:
		{
			Type1087_B type1087_B = (Ticket?.Steps ?? Array.Empty<Type1087_B>()).FirstOrDefault((Type1087_B type1087_B2) => type1087_B2.Kind == StepKind.Install);
			if (type1087_B != null)
			{
				Method1883_d(type1087_B);
			}
			break;
		}
		case StepKind.Power:
		{
			Type1308_t type1308_t = Ticket?.Resto;
			if (type1308_t != null)
			{
				Method1882_a(Type1218_G.Method12004_A(type1308_t, Array.IndexOf(Ticket.Steps, P_0)));
			}
			break;
		}
		case StepKind.Heat:
		case StepKind.Quiz:
		case StepKind.Probe:
		case StepKind.Clean:
		case StepKind.Scope:
		case StepKind.Soft:
			break;
		}
	}

	public void Method1882_a(int P_0)
	{
		if (P_0 < 0)
		{
			return;
		}
		Type1308_t type1308_t = Ticket?.Resto;
		if (type1308_t == null)
		{
			return;
		}
		Type1087_B[] steps = Ticket.Steps;
		for (int i = 0; i < steps.Length; i++)
		{
			if (Type1082_a.Method10218_A(type1308_t.Item.Layers, i) != P_0)
			{
				continue;
			}
			if (steps[i].Kind == StepKind.Install)
			{
				Method1883_d(steps[i]);
			}
			else if (steps[i].Kind == StepKind.Solder)
			{
				foreach (int item in Method1862_C("Pad"))
				{
					Method1894_A(item, false);
				}
			}
			else if (steps[i].Kind == StepKind.Wind)
			{
				Method1893_b(true);
			}
		}
	}

	public void Method1883_d(Type1087_B P_0)
	{
		Type255_t type255_t = Method1875_c(P_0);
		if (type255_t.field2062_A == "Battery")
		{
			return;
		}
		if (type255_t.SameNode)
		{
			Type260_u.Method1922_A(type255_t.field2063_A, field2083_A);
		}
		else if (type255_t.field2063_A != null)
		{
			type255_t.field2063_A.Visible = true;
			if (type255_t.field2064_a != null)
			{
				type255_t.field2064_a.Visible = false;
			}
		}
	}

	public void Method1886_A(bool P_0)
	{
		Node3D hdmiNode = HdmiNode;
		Node3D node3D = Method1854_a("Hdmi_0_Bad");
		if (hdmiNode == null)
		{
			if (node3D != null)
			{
				Method1877_B(node3D);
				node3D.Visible = P_0;
			}
			return;
		}
		Method1877_B(hdmiNode);
		if (node3D == null)
		{
			hdmiNode.Visible = true;
			if (P_0)
			{
				Type260_u.Method1922_A(hdmiNode, field2083_A);
			}
			else
			{
				Type260_u.Method1924_B(hdmiNode);
			}
		}
		else
		{
			Method1877_B(node3D);
			hdmiNode.Visible = !P_0;
			node3D.Visible = P_0;
		}
	}

	public void Method1889_a(bool P_0)
	{
		Node3D thermoNode = ThermoNode;
		Node3D node3D = Method1854_a("Thermo_0_Bad");
		if (thermoNode == null)
		{
			if (node3D != null)
			{
				Method1877_B(node3D);
				node3D.Visible = P_0;
			}
			return;
		}
		Method1877_B(thermoNode);
		if (node3D == null)
		{
			thermoNode.Visible = true;
			if (P_0)
			{
				Type260_u.Method1922_A(thermoNode, field2083_A);
			}
			else
			{
				Type260_u.Method1924_B(thermoNode);
			}
		}
		else
		{
			Method1877_B(node3D);
			thermoNode.Visible = !P_0;
			node3D.Visible = P_0;
		}
	}

	public void Method1892_B(bool P_0)
	{
		Node3D node3D = Method1854_a("Cord");
		Node3D node3D2 = Method1854_a("Cord_Bad");
		if (node3D == null)
		{
			if (node3D2 != null)
			{
				Method1877_B(node3D2);
				node3D2.Visible = P_0;
			}
			return;
		}
		Method1877_B(node3D);
		if (node3D2 == null)
		{
			node3D.Visible = true;
			if (P_0)
			{
				Type260_u.Method1922_A(node3D, field2083_A);
			}
			else
			{
				Type260_u.Method1924_B(node3D);
			}
		}
		else
		{
			Method1877_B(node3D2);
			node3D.Visible = !P_0;
			node3D2.Visible = P_0;
		}
	}

	public void Method1893_b(bool P_0)
	{
		Node3D node3D = Method1863_B("Coil");
		if (node3D == null)
		{
			return;
		}
		Node3D node3D2 = Method1854_a(string.Concat(node3D.Name, "_Bad"));
		Method1877_B(node3D);
		if (node3D2 == null)
		{
			node3D.Visible = true;
			if (P_0)
			{
				Type260_u.Method1922_A(node3D, field2083_A);
			}
			else
			{
				Type260_u.Method1924_B(node3D);
			}
		}
		else
		{
			Method1877_B(node3D2);
			node3D.Visible = !P_0;
			node3D2.Visible = P_0;
		}
	}

	public void Method1894_A(int P_0, bool P_1)
	{
		Node3D node3D = Method1856_A("Pad", P_0);
		if (node3D != null)
		{
			Node3D node3D2 = Method1854_a(string.Concat(node3D.Name, "_Bad"));
			if (node3D2 != null)
			{
				node3D.Visible = P_1;
				node3D2.Visible = !P_1;
			}
		}
	}

	public Transform3D Method1895_b()
	{
		Node3D node3D = Method1854_a("BackCover");
		if (node3D == null)
		{
			return Transform3D.Identity;
		}
		Transform3D transform3D = Method1876_a(node3D);
		Vector3 vector = field2070_A.Method1122_A("cover_rest") - field2071_A;
		return new Transform3D(Basis.FromEuler(new Vector3(0f, Mathf.DegToRad(field2070_A.field1403_a), (float)Math.PI), EulerOrder.Yxz), new Vector3(vector.X, transform3D.Origin.Y, vector.Z));
	}

	public Transform3D Method1896_C()
	{
		return Method1854_a("Cover_Installed")?.Transform ?? new Transform3D(Basis.Identity, new Vector3(0f, 0.0074f, 0f));
	}

	public void Method1897_C(bool P_0)
	{
		CoverOpen = P_0;
		Node3D node3D = Method1854_a("BackCover");
		if (node3D != null)
		{
			Method1876_a(node3D);
			node3D.Visible = true;
			node3D.Transform = (P_0 ? Method1895_b() : Method1896_C());
			if (P_0)
			{
				Method1898_c();
			}
			else
			{
				Method1899_D();
			}
		}
	}

	public void Method1898_c()
	{
		foreach (KeyValuePair<string, bool> item in field2090_A)
		{
			Method1878_A(item.Key, item.Value);
		}
		field2090_A.Clear();
	}

	private void Method1899_D()
	{
		string[] array = field2089_a;
		foreach (string text in array)
		{
			Node3D node3D = Method1854_a(text);
			if (node3D != null && !field2090_A.ContainsKey(text))
			{
				field2090_A[text] = node3D.Visible;
				node3D.Visible = false;
			}
		}
	}

	[CompilerGenerated]
	private Node3D Method1901_B(int P_0)
	{
		return Method1856_A("Screw", P_0);
	}

	[CompilerGenerated]
	private Node3D Method1902_b(int P_0)
	{
		return Method1856_A("Screw", P_0);
	}
}
