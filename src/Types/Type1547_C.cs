using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_D;
using Recovered_a;
using Recovered_b;
using Recovered_c;
using Recovered_k;
using ServisJaya;

namespace Recovered_L;

public class Type1547_C : Type1422_Q
{
	public class Type1548_A : Type1423_A
	{
		public static readonly StringName field14576_A = "Build";

		public static readonly StringName field14577_a = "Pct";

		public static readonly StringName field14578_B = "Pick";

		public static readonly StringName field14579_b = "_UnhandledKeyInput";
	}

	public class Type1549_a : Type1424_a
	{
		public static readonly StringName field14580_A = "GuideWarning";

		public static readonly StringName field14581_a = "_done";

		public static readonly StringName field14582_B = "FirstTime";
	}

	public class Type1550_B : Type1425_B
	{
	}

	[CompilerGenerated]
	private sealed class Type1551_b
	{
		public VBoxContainer field14583_A;

		public Type1547_C field14584_A;

		public Type1099_G field14585_A;

		internal void Method14774_A(string P_0, string P_1, bool P_2)
		{
			HBoxContainer hBoxContainer = Type1419_p.Method14077_A(8);
			hBoxContainer.AddChild(Type1419_p.Method14071_A(P_0, 21, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			hBoxContainer.AddChild(Type1419_p.Method14080_A(0f, 0f, true), forceReadableName: false, InternalMode.Disabled);
			hBoxContainer.AddChild(Type1419_p.Method14071_A(P_1, 22, P_2 ? Type1419_p.field13948_g : Type1419_p.field13939_C, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			field14583_A.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		}

		internal void Method14775_A()
		{
			field14584_A.Method14757_A(field14585_A.Id);
		}
	}

	private readonly Action<Difficulty> field14572_A;

	private bool field14573_A;

	public bool field14574_a;

	[CompilerGenerated]
	private Type1534_a field14575_A;

	public Type1534_a GuideWarning
	{
		[CompilerGenerated]
		get
		{
			return field14575_A;
		}
		[CompilerGenerated]
		private set
		{
			field14575_A = value;
		}
	}

	public Type1547_C(Action<Difficulty> P_0)
	{
		field14572_A = P_0;
		field13976_A = 1240f;
		field13975_B = true;
		field13980_a = "ui_cancel";
	}

	protected override void Virtual_A(VBoxContainer P_0)
	{
		P_0.AddThemeConstantOverride("separation", 16);
		P_0.AddChild(Type1613_A.Method15101_A(Type870_c.Method6855_b("TINGKAT KESULITAN"), null, base.Method14116_C), forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(Type1419_p.Method14073_A(Type870_c.Method6855_b("Semua tingkat mulai dari kios kecil: satu ruangan, satu rak, dua kursi tunggu. Ruko sebelah dan perabot dibeli dari hasil servis. Yang berbeda hanya seberapa keras hidupnya."), 24, Type1419_p.field13940_c), forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(18);
		Type1099_G[] field11530_A = Type1100_g.field11530_A;
		foreach (Type1099_G type1099_G in field11530_A)
		{
			hBoxContainer.AddChild(Method14756_A(type1099_G), forceReadableName: false, InternalMode.Disabled);
		}
		P_0.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		Label node = Type1419_p.Method14071_A(Type870_c.Method6855_b("Tingkat tidak bisa diganti di tengah permainan.") + (Type976_p.IsMobile ? "" : Type870_c.Method6855_b("   [1] [2] [3] pilih  ·  [Esc] kembali")), 20, Type1419_p.field13941_D, false, HorizontalAlignment.Center);
		P_0.AddChild(node, forceReadableName: false, InternalMode.Disabled);
	}

	private static string Method14755_A(float P_0)
	{
		if (P_0 != 1f)
		{
			return ((P_0 > 1f) ? "+" : "-") + Mathf.RoundToInt(Mathf.Abs(P_0 - 1f) * 100f) + "%";
		}
		return "normal";
	}

	private Control Method14756_A(Type1099_G P_0)
	{
		Type1551_b CS_0024_003C_003E8__locals58 = new Type1551_b();
		CS_0024_003C_003E8__locals58.field14584_A = this;
		CS_0024_003C_003E8__locals58.field14585_A = P_0;
		Color color = CS_0024_003C_003E8__locals58.field14585_A.Id switch
		{
			Difficulty.Mudah => Type1419_p.field13946_f, 
			Difficulty.Wni => Type1419_p.field13948_g, 
			_ => Type1419_p.field13951_I, 
		};
		PanelContainer panelContainer = Type1419_p.Method14082_A(new Color(Type1419_p.field13937_B, 0.75f), 14, 18);
		panelContainer.Name = "Card" + CS_0024_003C_003E8__locals58.field14585_A.Id;
		panelContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		CS_0024_003C_003E8__locals58.field14583_A = Type1419_p.Method14078_a(8);
		panelContainer.AddChild(CS_0024_003C_003E8__locals58.field14583_A, forceReadableName: false, InternalMode.Disabled);
		Label label = Type1419_p.Method14071_A(CS_0024_003C_003E8__locals58.field14585_A.Id switch
		{
			Difficulty.Mudah => field14574_a ? Type870_c.Method6855_b("DISARANKAN UNTUK PEMULA") : Type870_c.Method6855_b("SANTAI"), 
			Difficulty.Wni => Type870_c.Method6855_b("MODE SULIT"), 
			_ => field14574_a ? Type870_c.Method6855_b("SUDAH PAHAM SERVIS") : Type870_c.Method6855_b("DISARANKAN"), 
		}, 17, color, true, HorizontalAlignment.Left);
		label.AddThemeFontOverride("font", Type1565_X.Method14827_A(Type1419_p.FontBold, 3));
		CS_0024_003C_003E8__locals58.field14583_A.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		CS_0024_003C_003E8__locals58.field14583_A.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b(CS_0024_003C_003E8__locals58.field14585_A.Name).ToUpperInvariant(), 50, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		CS_0024_003C_003E8__locals58.field14583_A.AddChild(new ColorRect
		{
			Color = color,
			CustomMinimumSize = new Vector2(72f, 6f),
			SizeFlagsHorizontal = SizeFlags.ShrinkBegin,
			MouseFilter = MouseFilterEnum.Ignore
		}, forceReadableName: false, InternalMode.Disabled);
		Label label2 = Type1419_p.Method14073_A(Type870_c.Method6855_b(CS_0024_003C_003E8__locals58.field14585_A.Tagline), 22, Type1419_p.field13940_c);
		label2.CustomMinimumSize = new Vector2(240f, 58f);
		CS_0024_003C_003E8__locals58.field14583_A.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
		CS_0024_003C_003E8__locals58.field14583_A.AddChild(Type1419_p.Method14081_a(), forceReadableName: false, InternalMode.Disabled);
		int num = 0;
		foreach (KeyValuePair<string, int> item in CS_0024_003C_003E8__locals58.field14585_A.StartInventory)
		{
			num += item.Value;
		}
		CS_0024_003C_003E8__locals58.Method14774_A(Type870_c.Method6855_b("Panduan pemula"), Type775_U.Method5949_A(CS_0024_003C_003E8__locals58.field14585_A.Id) ? Type870_c.Method6855_b("lengkap") : Type870_c.Method6855_b("tidak tersedia"), !Type775_U.Method5949_A(CS_0024_003C_003E8__locals58.field14585_A.Id));
		CS_0024_003C_003E8__locals58.Method14774_A(Type870_c.Method6855_b("Modal awal"), Type1077_y.Method10139_A(CS_0024_003C_003E8__locals58.field14585_A.StartMoney), false);
		CS_0024_003C_003E8__locals58.Method14774_A(Type870_c.Method6855_b("Part di laci"), (num > 0) ? Type870_c.Method6859_A("{0} biji", num) : Type870_c.Method6855_b("kosong"), num == 0);
		CS_0024_003C_003E8__locals58.Method14774_A(Type870_c.Method6855_b("Harga perabot & alat"), Method14755_A(CS_0024_003C_003E8__locals58.field14585_A.PriceMul), CS_0024_003C_003E8__locals58.field14585_A.PriceMul > 1f);
		CS_0024_003C_003E8__locals58.Method14774_A(Type870_c.Method6855_b("Harga part"), Method14755_A(CS_0024_003C_003E8__locals58.field14585_A.PartMul), CS_0024_003C_003E8__locals58.field14585_A.PartMul > 1f);
		CS_0024_003C_003E8__locals58.Method14774_A(Type870_c.Method6855_b("Sewa & listrik"), Method14755_A(CS_0024_003C_003E8__locals58.field14585_A.CostMul), CS_0024_003C_003E8__locals58.field14585_A.CostMul > 1f);
		CS_0024_003C_003E8__locals58.Method14774_A(Type870_c.Method6855_b("Cicilan koperasi"), Method14755_A(CS_0024_003C_003E8__locals58.field14585_A.DebtMul), CS_0024_003C_003E8__locals58.field14585_A.DebtMul > 1f);
		CS_0024_003C_003E8__locals58.Method14774_A(Type870_c.Method6855_b("Kesabaran pelanggan"), Method14755_A(CS_0024_003C_003E8__locals58.field14585_A.PatienceMul), CS_0024_003C_003E8__locals58.field14585_A.PatienceMul < 1f);
		bool flag = CS_0024_003C_003E8__locals58.field14585_A.LeniencyMul < 1f || CS_0024_003C_003E8__locals58.field14585_A.ToolWobble > 0f;
		CS_0024_003C_003E8__locals58.Method14774_A("Minigame", (!flag && CS_0024_003C_003E8__locals58.field14585_A.LeniencyMul == 1f) ? "normal" : (Type870_c.Method6859_A("zona {0}", Method14755_A(CS_0024_003C_003E8__locals58.field14585_A.LeniencyMul)) + ((CS_0024_003C_003E8__locals58.field14585_A.ToolWobble > 0f) ? Type870_c.Method6855_b(", goyang") : "")), flag);
		CS_0024_003C_003E8__locals58.Method14774_A(Type870_c.Method6855_b("Saran belanja part"), CS_0024_003C_003E8__locals58.field14585_A.BuyHints ? Type870_c.Method6855_b("ada") : Type870_c.Method6855_b("tidak ada"), !CS_0024_003C_003E8__locals58.field14585_A.BuyHints);
		CS_0024_003C_003E8__locals58.Method14774_A(Type870_c.Method6855_b("Stok di Lapak POS"), CS_0024_003C_003E8__locals58.field14585_A.PosPrefill ? Type870_c.Method6855_b("terisi sendiri") : (CS_0024_003C_003E8__locals58.field14585_A.PosHudAlert ? Type870_c.Method6855_b("isi sendiri") : Type870_c.Method6855_b("tanpa peringatan")), !CS_0024_003C_003E8__locals58.field14585_A.PosHudAlert);
		CS_0024_003C_003E8__locals58.field14583_A.AddChild(Type1419_p.Method14080_A(0f, 4f), forceReadableName: false, InternalMode.Disabled);
		Control control = Type1419_p.Method14080_A();
		control.SizeFlagsVertical = SizeFlags.ExpandFill;
		CS_0024_003C_003E8__locals58.field14583_A.AddChild(control, forceReadableName: false, InternalMode.Disabled);
		bool flag2 = (field14574_a ? (CS_0024_003C_003E8__locals58.field14585_A.Id == Difficulty.Mudah) : (CS_0024_003C_003E8__locals58.field14585_A.Id == Difficulty.Sedang));
		Type1446_h type1446_h = Type1419_p.Method14075_A(Type870_c.Method6859_A("Pilih {0}", Type870_c.Method6855_b(CS_0024_003C_003E8__locals58.field14585_A.Name)), flag2 ? BtnStyle.Yellow : ((CS_0024_003C_003E8__locals58.field14585_A.Id == Difficulty.Wni) ? BtnStyle.Red : BtnStyle.Cream), 28, delegate
		{
			CS_0024_003C_003E8__locals58.field14584_A.Method14757_A(CS_0024_003C_003E8__locals58.field14585_A.Id);
		});
		type1446_h.Name = "Pick";
		type1446_h.field14069_A = "ui_confirm";
		CS_0024_003C_003E8__locals58.field14583_A.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
		return panelContainer;
	}

	public void Method14757_A(Difficulty P_0)
	{
		if (field14573_A)
		{
			return;
		}
		if (field14574_a && !Type775_U.Method5949_A(P_0))
		{
			if (GuideWarning == null || !GodotObject.IsInstanceValid(GuideWarning))
			{
				string text = Type870_c.Method6855_b(Type1100_g.Method10658_A(P_0).Name);
				GuideWarning = new Type1534_a(Type870_c.Method6855_b("TANPA PANDUAN PEMULA"), Type870_c.Method6859_A("Tingkat {0} tidak punya panduan untuk pemula: tidak ada yang menjelaskan alur toko, cara membaca multimeter dan osiloskop, atau cara merakit PC. Panduan langkah demi langkah hanya ada di tingkat Mudah.\n\nBaru pertama kali main? Kembali dan pilih Mudah.", text), Type870_c.Method6859_A("Tetap {0}", text), delegate
				{
					field14574_a = false;
					Type775_U.Method5954_a();
					Method14757_A(P_0);
				}, Type870_c.Method6855_b("Kembali"), false, Type1472_V.Kind.Warning);
				GuideWarning.Method14110_B();
			}
		}
		else
		{
			field14573_A = true;
			field13980_a = null;
			Method14116_C();
			field14572_A?.Invoke(P_0);
		}
	}

	public override void _UnhandledKeyInput(InputEvent P_0)
	{
		base._UnhandledKeyInput(P_0);
		if (field14573_A || !(P_0 is InputEventKey { Pressed: not false, Echo: false } inputEventKey) || !Method14114_b())
		{
			return;
		}
		Key keycode = inputEventKey.Keycode;
		Key num = keycode - 49;
		if ((ulong)num <= 2uL)
		{
			switch (num)
			{
			case Key.None:
				goto IL_0088;
			case (Key)1L:
				goto IL_0091;
			case (Key)2L:
				goto IL_00ae;
			}
		}
		if ((ulong)(keycode - 4194309) > 1uL)
		{
			Key num2 = keycode - 4194439;
			if ((ulong)num2 > 2uL)
			{
				goto IL_00b7;
			}
			switch (num2)
			{
			case Key.None:
				break;
			case (Key)1L:
				goto IL_0091;
			case (Key)2L:
				goto IL_00ae;
			default:
				goto IL_00b7;
			}
			goto IL_0088;
		}
		Difficulty? difficulty = ((!field14574_a) ? Difficulty.Sedang : Difficulty.Mudah);
		goto IL_00c2;
		IL_0091:
		difficulty = Difficulty.Sedang;
		goto IL_00c2;
		IL_00ae:
		difficulty = Difficulty.Wni;
		goto IL_00c2;
		IL_0088:
		difficulty = Difficulty.Mudah;
		goto IL_00c2;
		IL_00c2:
		Difficulty? difficulty2 = difficulty;
		if (difficulty2.HasValue)
		{
			GetViewport().SetInputAsHandled();
			Type841_x.Audio?.Method561_A("ui_confirm", -4f);
			Method14757_A(difficulty2.Value);
		}
		return;
		IL_00b7:
		difficulty = null;
		goto IL_00c2;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(4)
		{
			new MethodInfo(Type1548_A.field14576_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null),
			new MethodInfo(Type1548_A.field14577_a, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "mul", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1548_A.field14578_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1548_A.field14579_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1548_A.field14576_A && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1548_A.field14577_a && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method14755_A(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		if (method == Type1548_A.field14578_B && P_1.Count == 1)
		{
			Method14757_A(VariantUtils.ConvertTo<Difficulty>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1548_A.field14579_b && P_1.Count == 1)
		{
			_UnhandledKeyInput(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method14761_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1548_A.field14577_a && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method14755_A(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1548_A.field14576_A)
		{
			return true;
		}
		if (method == Type1548_A.field14577_a)
		{
			return true;
		}
		if (method == Type1548_A.field14578_B)
		{
			return true;
		}
		if (method == Type1548_A.field14579_b)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1549_a.field14580_A)
		{
			GuideWarning = VariantUtils.ConvertTo<Type1534_a>(in value);
			return true;
		}
		if (name == Type1549_a.field14581_a)
		{
			field14573_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1549_a.field14582_B)
		{
			field14574_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1549_a.field14580_A)
		{
			value = VariantUtils.CreateFrom<Type1534_a>(GuideWarning);
			return true;
		}
		if (name == Type1549_a.field14581_a)
		{
			value = VariantUtils.CreateFrom(in field14573_A);
			return true;
		}
		if (name == Type1549_a.field14582_B)
		{
			value = VariantUtils.CreateFrom(in field14574_a);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, Type1549_a.field14581_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1549_a.field14582_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1549_a.field14580_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1549_a.field14580_A, Variant.From<Type1534_a>(GuideWarning));
		P_0.AddProperty(Type1549_a.field14581_a, Variant.From(in field14573_A));
		P_0.AddProperty(Type1549_a.field14582_B, Variant.From(in field14574_a));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1549_a.field14580_A, out var value))
		{
			GuideWarning = value.As<Type1534_a>();
		}
		if (P_0.TryGetProperty(Type1549_a.field14581_a, out var value2))
		{
			field14573_A = value2.As<bool>();
		}
		if (P_0.TryGetProperty(Type1549_a.field14582_B, out var value3))
		{
			field14574_a = value3.As<bool>();
		}
	}
}
