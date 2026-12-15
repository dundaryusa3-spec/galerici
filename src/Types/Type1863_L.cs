using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Godot;
using Recovered_B;
using Recovered_C;
using Recovered_T;
using Recovered_b;
using Recovered_c;
using Recovered_m;
using ServisJaya;

namespace Recovered_D;

public static class Type1863_L
{
	[Serializable]
	[CompilerGenerated]
	private sealed class Type1864_A
	{
		public static readonly Type1864_A field15803_A = new Type1864_A();

		internal void Method16408_A()
		{
			new Type1866_m().Method14110_B();
		}
	}

	public static Color Method16401_A(int P_0)
	{
		return P_0 switch
		{
			3 => new Color("#C9971A"), 
			2 => new Color("#7F8892"), 
			1 => new Color("#A5662E"), 
			_ => new Color(Type1419_p.field13939_C, 0.25f), 
		};
	}

	public static Control Method16402_A(int P_0, int P_1 = 16)
	{
		return Type2049_R.Method17855_A(Type870_c.Method6855_b(Type1122_N.Method10865_a(P_0)).ToUpperInvariant(), Method16401_A(P_0), Type1419_p.field13955_K, P_1, Type1472_V.Kind.Star);
	}

	public static string Method16403_A(Type1218_G P_0, int P_1)
	{
		if (P_1 < 3)
		{
			return Type870_c.Method6859_A("Perak: Keaslian {0}+, Fungsi {0}+", 85);
		}
		return Type870_c.Method6859_A("Emas: Keaslian 100, Fungsi {0}+", P_0.GoldFungsi);
	}

	public static string Method16404_A(Type1218_G P_0, Type1120_M P_1)
	{
		if (P_1 == null || P_1.Medal >= 3)
		{
			return null;
		}
		int num = P_1.Medal + 1;
		if (!P_0.Method11893_e(num))
		{
			return Type870_c.Method6859_A("{0}: ???", Type870_c.Method6855_b(Type1122_N.Method10865_a(num)));
		}
		string text = Method16403_A(P_0, num);
		if (P_0.BookHints < 2)
		{
			return text;
		}
		int num2 = ((num >= 3) ? 100 : 85);
		int num3 = ((num >= 3) ? P_0.GoldFungsi : 85);
		List<string> list = new List<string>();
		if (P_1.Asli < num2)
		{
			list.Add(Type870_c.Method6859_A("Keaslian {0}", num2 - P_1.Asli));
		}
		if (P_1.Fungsi < num3)
		{
			list.Add(Type870_c.Method6859_A("Fungsi {0}", num3 - P_1.Fungsi));
		}
		if (list.Count != 0)
		{
			return text + "\n" + Type870_c.Method6859_A("Kurang: {0}", string.Join(", ", list));
		}
		return text;
	}

	public static Control Method16405_A(Type2110_U P_0, Type1218_G P_1, float P_2)
	{
		Type2088_v type2088_v = Type1976_Q.Method17416_A("BookRow");
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(12);
		type2088_v.AddChild(hBoxContainer, forceReadableName: false, Node.InternalMode.Disabled);
		hBoxContainer.AddChild(new Type2063_s
		{
			field17311_A = Type1472_V.Kind.List,
			field17310_A = 46f
		}, forceReadableName: false, Node.InternalMode.Disabled);
		Label label = Type1419_p.Method14073_A(Type870_c.Method6859_A("Buku Koleksi: {0} dari {1} entri tercatat, {2} emas.", P_1.Book.Count, 10, P_1.BookGold), 21, Type1419_p.field13939_C);
		label.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
		label.SizeFlagsVertical = Control.SizeFlags.ShrinkCenter;
		label.CustomMinimumSize = new Vector2(Mathf.Max(200f, P_2 - 400f), 0f);
		hBoxContainer.AddChild(label, forceReadableName: false, Node.InternalMode.Disabled);
		hBoxContainer.AddChild(Type1976_Q.Method17419_A(Type870_c.Method6855_b("Buka Buku"), BtnStyle.Cream, delegate
		{
			P_0.Method14116_C();
			Callable.From(Type1864_A.field15803_A.Method16408_A).CallDeferred();
		}, "OpenBook", 200f), forceReadableName: false, Node.InternalMode.Disabled);
		return type2088_v;
	}
}
