using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Godot;
using Recovered_B;
using Recovered_C;
using Recovered_a;
using Recovered_b;
using Recovered_c;
using Recovered_k;
using Recovered_m;
using Recovered_t;
using ServisJaya;

namespace Recovered_D;

public static class Type1976_Q
{
	[Serializable]
	[CompilerGenerated]
	private sealed class Type1977_A
	{
		public static readonly Type1977_A field16887_A = new Type1977_A();

		internal void Method17427_A()
		{
			new Type1985_p().Method14110_B();
		}
	}

	public const string field16885_A = "loak_met";

	public const string field16886_a = "loak_klub";

	public static Color Method17411_A(int P_0)
	{
		return P_0 switch
		{
			0 => new Color("#8A7557"), 
			1 => Type1419_p.field13950_h.Darkened(0.12f), 
			_ => Type1419_p.field13946_f, 
		};
	}

	public static string Method17412_a(int P_0)
	{
		return Type870_c.Method6855_b(Type1161_t.field11853_a[Math.Clamp(P_0, 0, 2)]);
	}

	public static string Method17413_A(Type1160_T P_0)
	{
		if (P_0 != null)
		{
			return Type870_c.Method6855_b(P_0.Kind) + "  ·  " + Type870_c.Method6855_b(P_0.Era);
		}
		return "";
	}

	public static Control Method17414_A(Type1160_T P_0, float P_1)
	{
		string text = Type1082_a.Method10182_A(P_0?.Icon ?? "");
		if (!Type2049_R.Method17842_A(text))
		{
			return new Type2063_s
			{
				field17311_A = Type1472_V.Kind.Box,
				field17310_A = P_1 - 8f,
				CustomMinimumSize = new Vector2(P_1, P_1)
			};
		}
		TextureRect textureRect = Type1419_p.Method14076_A(text, P_1);
		textureRect.TextureFilter = CanvasItem.TextureFilterEnum.LinearWithMipmaps;
		textureRect.SizeFlagsVertical = Control.SizeFlags.ShrinkCenter;
		return textureRect;
	}

	public static VBoxContainer Method17415_A(Type1160_T P_0, int P_1, bool P_2)
	{
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(3);
		vBoxContainer.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
		vBoxContainer.SizeFlagsVertical = Control.SizeFlags.ShrinkCenter;
		Label label = Type1419_p.Method14071_A(P_0?.Name ?? "", 28, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true);
		label.ClipText = true;
		vBoxContainer.AddChild(label, forceReadableName: false, Node.InternalMode.Disabled);
		Label label2 = Type1419_p.Method14071_A(Method17413_A(P_0), 20, Type1419_p.field13940_c, true, HorizontalAlignment.Left);
		label2.ClipText = true;
		vBoxContainer.AddChild(label2, forceReadableName: false, Node.InternalMode.Disabled);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(8);
		hBoxContainer.AddChild(Type2049_R.Method17855_A(Type870_c.Method6859_A("Rupa: {0}", Method17412_a(P_1)), Method17411_A(P_1), Type1419_p.field13955_K, 17), forceReadableName: false, Node.InternalMode.Disabled);
		if (P_2)
		{
			string text = Type1161_t.Method11176_A(P_0);
			if (text != null)
			{
				bool flag = Type841_x.Sim?.Method12177_ad(text) ?? false;
				string text2 = ((!(text == "gulung")) ? (flag ? Type870_c.Method6855_b("Pakai osiloskop") : Type870_c.Method6855_b("Butuh osiloskop")) : (flag ? Type870_c.Method6855_b("Pakai alat gulung dinamo") : Type870_c.Method6855_b("Butuh alat gulung dinamo")));
				hBoxContainer.AddChild(Type2049_R.Method17855_A(text2, flag ? Type1419_p.field13952_i : Type1419_p.field13948_g, Type1419_p.field13955_K, 17, flag ? Type1472_V.Kind.Check : Type1472_V.Kind.Warning), forceReadableName: false, Node.InternalMode.Disabled);
			}
		}
		vBoxContainer.AddChild(hBoxContainer, forceReadableName: false, Node.InternalMode.Disabled);
		return vBoxContainer;
	}

	public static Type2088_v Method17416_A(string P_0, bool P_1 = false)
	{
		return new Type2088_v
		{
			field17398_A = 12,
			field17399_a = 10,
			field17400_B = 10,
			field17401_b = 4,
			Name = P_0,
			field17396_A = (P_1 ? new Color("#EEF3D9") : Type1419_p.field13936_a)
		};
	}

	public static Control Method17417_A(string P_0, int P_1, Color P_2, float P_3 = 190f)
	{
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(10);
		Label label = Type1419_p.Method14071_A(P_0, 21, Type1419_p.field13940_c, true, HorizontalAlignment.Left);
		label.CustomMinimumSize = new Vector2(112f, 0f);
		hBoxContainer.AddChild(label, forceReadableName: false, Node.InternalMode.Disabled);
		Type2071_t type2071_t = new Type2071_t
		{
			field17338_a = P_2,
			field17340_A = 14f,
			CustomMinimumSize = new Vector2(P_3, 14f)
		};
		type2071_t.Value = (float)Math.Max(0, P_1) / 100f;
		hBoxContainer.AddChild(type2071_t, forceReadableName: false, Node.InternalMode.Disabled);
		hBoxContainer.AddChild(Type1419_p.Method14071_A((P_1 < 0) ? "-" : P_1.ToString(), 24, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, Node.InternalMode.Disabled);
		return hBoxContainer;
	}

	public static Control Method17418_A(Type1472_V.Kind P_0, string P_1, Color P_2, float P_3)
	{
		PanelContainer obj = new PanelContainer
		{
			MouseFilter = Control.MouseFilterEnum.Ignore
		};
		StyleBoxFlat styleBoxFlat = Type1419_p.Method14062_A(new Color(P_2, 0.13f), 10, 2, P_2);
		float contentMarginLeft = (styleBoxFlat.ContentMarginRight = 14f);
		styleBoxFlat.ContentMarginLeft = contentMarginLeft;
		styleBoxFlat.ContentMarginTop = 8f;
		styleBoxFlat.ContentMarginBottom = 10f;
		obj.AddThemeStyleboxOverride("panel", styleBoxFlat);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(10);
		hBoxContainer.AddChild(new Type1472_V
		{
			field14189_A = P_0,
			field14190_A = P_2,
			field14191_A = 26f,
			SizeFlagsVertical = Control.SizeFlags.ShrinkCenter
		}, forceReadableName: false, Node.InternalMode.Disabled);
		Label label = Type1419_p.Method14073_A(P_1, 21, Type1419_p.field13939_C);
		label.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
		label.CustomMinimumSize = new Vector2(Mathf.Max(200f, P_3 - 70f), 0f);
		hBoxContainer.AddChild(label, forceReadableName: false, Node.InternalMode.Disabled);
		obj.AddChild(hBoxContainer, forceReadableName: false, Node.InternalMode.Disabled);
		return obj;
	}

	public static Type1446_h Method17419_A(string P_0, BtnStyle P_1, Action P_2, string P_3, float P_4 = 150f)
	{
		Type1446_h type1446_h = Type1419_p.Method14075_A(P_0, P_1, Type976_p.IsMobile ? 24 : 23, P_2);
		type1446_h.Name = P_3;
		type1446_h.CustomMinimumSize = new Vector2(P_4, 0f);
		type1446_h.SizeFlagsVertical = Control.SizeFlags.ShrinkCenter;
		return type1446_h;
	}

	public static Label Method17420_A(string P_0)
	{
		Label label = Type1419_p.Method14071_A(P_0 ?? "", 18, Type1419_p.field13948_g, true, HorizontalAlignment.Center);
		label.Name = "Why";
		return label;
	}

	public static string Method17421_A(Type1218_G P_0)
	{
		List<string> list = (from text in Type1161_t.field11859_B
			where P_0.Method11953_R(text) > 0
			select Type870_c.Method6855_b(Type1161_t.Method11171_B(text)) + " " + P_0.Method11953_R(text)).ToList();
		if (list.Count != 0)
		{
			return string.Join("  ·  ", list);
		}
		return Type870_c.Method6855_b("Belum ada part lawas");
	}

	public static Label Method17422_A(Type1218_G P_0, long P_1, HorizontalAlignment P_2 = HorizontalAlignment.Left, int P_3 = 19)
	{
		Label label = Type1419_p.Method14071_A(P_0.KlubMember ? Type870_c.Method6859_A("Nilai kolektor {0}", Type1077_y.Method10139_A(P_1)) : Type870_c.Method6859_A("Nilai kolektor {0} (anggota {1})", Type1077_y.Method10139_A(P_1), "Klub Antika"), P_3, Type1419_p.field13941_D, true, P_2);
		label.Name = "CollectorValue";
		return label;
	}

	public static string Method17423_A(Type1218_G P_0, long P_1, long P_2, bool P_3)
	{
		return (P_3 ? Type870_c.Method6859_A("Pak loak membayar {0} (harga lama).", Type1077_y.Method10139_A(P_1)) : Type870_c.Method6859_A("Pak loak membayar {0}, separuh nilai kolektornya ({1}).", Type1077_y.Method10139_A(P_1), Type1077_y.Method10139_A(P_2))) + " " + Type870_c.Method6855_b("Barangnya tidak kembali. Uangnya masuk kas, di luar laba hari ini.");
	}

	public static Control Method17424_A(Type2110_U P_0, float P_1)
	{
		Type2088_v type2088_v = Method17416_A("LoakHere", true);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(12);
		type2088_v.AddChild(hBoxContainer, forceReadableName: false, Node.InternalMode.Disabled);
		hBoxContainer.AddChild(new Type2063_s
		{
			field17311_A = Type1472_V.Kind.Cart,
			field17310_A = 46f
		}, forceReadableName: false, Node.InternalMode.Disabled);
		Label label = Type1419_p.Method14073_A(Type870_c.Method6855_b("Pak loak sedang mangkal di depan toko sampai jam tutup."), 21, Type1419_p.field13939_C);
		label.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
		label.SizeFlagsVertical = Control.SizeFlags.ShrinkCenter;
		label.CustomMinimumSize = new Vector2(Mathf.Max(200f, P_1 - 400f), 0f);
		hBoxContainer.AddChild(label, forceReadableName: false, Node.InternalMode.Disabled);
		hBoxContainer.AddChild(Method17419_A(Type870_c.Method6855_b("Lihat Bawaannya"), BtnStyle.Yellow, delegate
		{
			P_0.Method14116_C();
			Callable.From(Type1977_A.field16887_A.Method17427_A).CallDeferred();
		}, "SeeLoak", 220f), forceReadableName: false, Node.InternalMode.Disabled);
		return type2088_v;
	}
}
