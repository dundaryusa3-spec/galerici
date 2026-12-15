using System;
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

public static class Type1844_k
{
	[Serializable]
	[CompilerGenerated]
	private sealed class Type1845_A
	{
		public static readonly Type1845_A field15726_A = new Type1845_A();

		internal void Method16320_A()
		{
			new Type1847_K().Method14110_B();
		}
	}

	public static bool field15725_A;

	public static Color Method16313_A(Type1113_K P_0)
	{
		string text = P_0?.Id;
		if (!(text == "gofur"))
		{
			if (text == "lastri")
			{
				return new Color("#D9C2B8");
			}
			return new Color("#BFCBD6");
		}
		return new Color("#D6CDB6");
	}

	public static Control Method16314_A(int P_0, float P_1 = 24f)
	{
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(2);
		hBoxContainer.Name = "Trust";
		hBoxContainer.SizeFlagsVertical = Control.SizeFlags.ShrinkCenter;
		for (int i = 0; i < 5; i++)
		{
			hBoxContainer.AddChild(new Type1472_V
			{
				field14189_A = Type1472_V.Kind.Star,
				field14190_A = ((i < P_0) ? Type1419_p.field13950_h : new Color(Type1419_p.field13939_C, 0.18f)),
				field14191_A = P_1,
				SizeFlagsVertical = Control.SizeFlags.ShrinkCenter
			}, forceReadableName: false, Node.InternalMode.Disabled);
		}
		return hBoxContainer;
	}

	public static string Method16315_A(Type1218_G P_0, Type1300_R P_1)
	{
		int num = P_1.DueDay - P_0.State.Day;
		string text = ((num <= 0) ? Type870_c.Method6855_b("ia datang hari ini") : ((num == 1) ? Type870_c.Method6855_b("besok") : Type870_c.Method6859_A("{0} hari lagi", num)));
		return Type870_c.Method6859_A("Pesanan {0}: {1}  ·  {2}", Type1116_l.Method10809_A(P_1.Who)?.Name ?? "", P_0.Method11881_A(P_1.Want), text);
	}

	public static string Method16316_A(int P_0, int P_1, int P_2)
	{
		return Type870_c.Method6859_A("Rupa {0}  ·  Fungsi {1}  ·  Keaslian {2}", Type1976_Q.Method17412_a(P_0), P_1, P_2);
	}

	public static Control Method16317_A(Type2110_U P_0, Type1218_G P_1, float P_2)
	{
		Type1113_K collector = P_1.Collector;
		Type2088_v type2088_v = Type1976_Q.Method17416_A("CollectorHere", true);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(12);
		type2088_v.AddChild(hBoxContainer, forceReadableName: false, Node.InternalMode.Disabled);
		hBoxContainer.AddChild(new Type2063_s
		{
			field17311_A = Type1472_V.Kind.Person,
			field17310_A = 46f
		}, forceReadableName: false, Node.InternalMode.Disabled);
		Label label = Type1419_p.Method14073_A(Type870_c.Method6859_A("{0} sedang melihat-lihat rak pajangmu sampai jam {1}.", collector.Name, Type1077_y.Method10143_A(1020f)), 21, Type1419_p.field13939_C);
		label.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
		label.SizeFlagsVertical = Control.SizeFlags.ShrinkCenter;
		label.CustomMinimumSize = new Vector2(Mathf.Max(200f, P_2 - 400f), 0f);
		hBoxContainer.AddChild(label, forceReadableName: false, Node.InternalMode.Disabled);
		hBoxContainer.AddChild(Type1976_Q.Method17419_A(Type870_c.Method6859_A("Temui {0}", collector.Name), BtnStyle.Yellow, delegate
		{
			P_0.Method14116_C();
			Callable.From(Type1845_A.field15726_A.Method16320_A).CallDeferred();
		}, "MeetCollector", 230f), forceReadableName: false, Node.InternalMode.Disabled);
		return type2088_v;
	}
}
