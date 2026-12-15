using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_C;
using Recovered_D;
using Recovered_a;
using Recovered_c;
using Recovered_k;
using ServisJaya;

namespace Recovered_l;

public class Type1673_a : Type1422_Q
{
	public class Type1674_A : Type1423_A
	{
		public static readonly StringName field15082_A = "Build";

		public static readonly StringName field15083_a = "Paragraph";

		public static readonly StringName field15084_B = "Chip";

		public static readonly StringName field15085_b = "OnClosed";

		public static readonly StringName field15086_C = "_UnhandledKeyInput";
	}

	public class Type1675_a : Type1424_a
	{
	}

	public class Type1676_B : Type1425_B
	{
	}

	public const string field15081_A = "intro_seen";

	public Type1673_a()
	{
		field13976_A = 920f;
		field13979_A = "paper_rustle";
		field13980_a = null;
	}

	protected override void Virtual_A(VBoxContainer P_0)
	{
		field13983_A.field14052_B = true;
		P_0.AddThemeConstantOverride("separation", 18);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(26);
		hBoxContainer.AddChild(new Type1567_x
		{
			field14614_A = 128f
		}, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(0);
		vBoxContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		Label label = Type1419_p.Method14071_A(Type870_c.Method6855_b("SELAMAT DATANG,"), 24, Type1419_p.field13940_c, true, HorizontalAlignment.Left);
		label.AddThemeFontOverride("font", Type1565_X.Method14827_A(Type1419_p.FontBold, 4));
		vBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Type1419_p.Method14071_A("Mas Raka".ToUpperInvariant() + "!", 66, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		ColorRect node = new ColorRect
		{
			Color = Type1419_p.field13943_E,
			CustomMinimumSize = new Vector2(120f, 8f),
			SizeFlagsHorizontal = SizeFlags.ShrinkBegin,
			MouseFilter = MouseFilterEnum.Ignore
		};
		vBoxContainer.AddChild(node, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		long num = Type841_x.State?.Money ?? 450000;
		float num2 = Type841_x.State?.Reputation ?? 12f;
		bool flag = Type841_x.Sim != null && Type841_x.Sim.InKios;
		P_0.AddChild(Method15448_A(flag ? Type870_c.Method6859_A("Bapak sudah pensiun dan menitipkan kios kecil ini kepadamu. Papan namanya mulai pudar, tapi warga sekitar masih ingat: dulu, radio dan TV yang rusak selalu dibawa ke [b]{0}[/b].", "Sosy's Workbench") : Type870_c.Method6859_A("Bapak sudah pensiun dan menitipkan toko kecil ini kepadamu. Papan namanya mulai pudar, tapi warga sekitar masih ingat: dulu, radio dan TV yang rusak selalu dibawa ke [b]{0}[/b].", "Sosy's Workbench")), forceReadableName: false, InternalMode.Disabled);
		string text = ((Type841_x.Sim != null && Type841_x.Sim.DebtActive) ? Type870_c.Method6859_A(" Modal itu pinjaman koperasi: cicilan pertamanya, [b]{0}[/b], jatuh tempo di hari ke-{1}.", Type1077_y.Method10139_A(Type841_x.State.Conflict.DebtDueAmount), Type841_x.State.Conflict.DebtDueDay) : "");
		bool flag2 = Type841_x.State != null && Type841_x.State.Inventory.Values.All((int num3) => num3 <= 0);
		if (flag)
		{
			P_0.AddChild(Method15448_A(flag2 ? Type870_c.Method6859_A("Isinya tinggal satu rak, dua kursi tunggu, dan meja kayu tua. [b]Laci part-nya kosong[/b]: modalmu [b]{0}[/b], dan part apa yang dibeli dulu, kamu sendiri yang menentukan.{1} Layani pelanggan dengan ramah, perbaiki barang mereka dengan rapi, lalu sewa [b]ruko sebelah[/b] dan isi toko ini sedikit demi sedikit.", Type1077_y.Method10139_A(num), text) : Type870_c.Method6859_A("Isinya tinggal satu rak, dua kursi tunggu, dan meja kayu tua. Dengan modal [b]{0}[/b] dan beberapa part di laci, sekarang giliranmu.{1} Layani pelanggan dengan ramah, perbaiki barang mereka dengan rapi, lalu sewa [b]ruko sebelah[/b] dan isi toko ini sedikit demi sedikit.", Type1077_y.Method10139_A(num), text)), forceReadableName: false, InternalMode.Disabled);
		}
		else
		{
			P_0.AddChild(Method15448_A(Type870_c.Method6859_A("Dengan modal [b]{0}[/b], beberapa part di laci, dan satu set obeng, sekarang giliranmu.{1} Layani pelanggan dengan ramah, perbaiki barang mereka dengan rapi, dan buat nama toko ini harum lagi!", Type1077_y.Method10139_A(num), text)), forceReadableName: false, InternalMode.Disabled);
		}
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(14);
		hBoxContainer2.AddChild(Method15449_A(Type1472_V.Kind.Coin, Type1419_p.field13939_C, Type870_c.Method6855_b("MODAL"), Type1077_y.Method10139_A(num)), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer2.AddChild(Method15449_A(Type1472_V.Kind.Clock, Type1419_p.field13940_c, Type870_c.Method6855_b("JAM BUKA"), Type1077_y.Method10143_A(480f) + " - " + Type1077_y.Method10143_A(1020f)), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer2.AddChild(Method15449_A(Type1472_V.Kind.Star, Type1419_p.field13944_e, Type870_c.Method6855_b("REPUTASI"), Type870_c.Method6855_b(Type1207_C.Method11550_b(num2))), forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer3 = Type1419_p.Method14077_A(12);
		hBoxContainer3.Alignment = BoxContainer.AlignmentMode.Center;
		Type1446_h type1446_h = Type1613_A.Method15103_A(Type1218_G.MorningPrepEnabled ? Type870_c.Method6855_b("Masuk Toko") : Type870_c.Method6855_b("Buka Toko"), BtnStyle.Yellow, 34, Type1472_V.Kind.Door, base.Method14116_C);
		type1446_h.field14069_A = "ui_confirm";
		type1446_h.CustomMinimumSize = new Vector2(360f, 0f);
		hBoxContainer3.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(Type1419_p.Method14079_A(hBoxContainer3, 0, 4, 0, 0), forceReadableName: false, InternalMode.Disabled);
	}

	private static RichTextLabel Method15448_A(string P_0)
	{
		RichTextLabel richTextLabel = Type1419_p.Method14074_A(P_0, 27);
		richTextLabel.AddThemeConstantOverride("line_separation", 5);
		return richTextLabel;
	}

	private static Control Method15449_A(Type1472_V.Kind P_0, Color P_1, string P_2, string P_3)
	{
		PanelContainer panelContainer = Type1419_p.Method14082_A(new Color(Type1419_p.field13937_B, 0.8f), 12, 14);
		panelContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(12);
		hBoxContainer.AddChild(new Type1472_V
		{
			field14189_A = P_0,
			field14190_A = P_1,
			field14191_A = 38f,
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		}, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(3);
		vBoxContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		Label label = Type1419_p.Method14071_A(P_2, 17, Type1419_p.field13940_c, true, HorizontalAlignment.Left);
		label.AddThemeFontOverride("font", Type1565_X.Method14827_A(Type1419_p.FontBold, 3));
		vBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Type1419_p.Method14071_A(P_3, 27, Type1419_p.field13939_C, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		panelContainer.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		return panelContainer;
	}

	protected override void Virtual_A()
	{
		Type841_x.State?.Method6805_A("intro_seen");
		Type1218_G sim = Type841_x.Sim;
		if (sim == null || !sim.Preparing)
		{
			Type841_x.Audio?.Method561_A("sign_flip", -4f);
		}
		Type841_x.Audio?.Method561_A("day_start", -6f);
	}

	public override void _UnhandledKeyInput(InputEvent P_0)
	{
		base._UnhandledKeyInput(P_0);
		bool flag = ((P_0 is InputEventKey { Pressed: not false, Echo: false, Keycode: var keycode } && (ulong)(keycode - 4194309) <= 1uL) ? true : false);
		if (flag && Method14114_b())
		{
			GetViewport().SetInputAsHandled();
			Method14116_C();
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(5)
		{
			new MethodInfo(Type1674_A.field15082_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null),
			new MethodInfo(Type1674_A.field15083_a, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("RichTextLabel"), exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "bbcode", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1674_A.field15084_B, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "icon", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "iconColor", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "caption", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "value", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1674_A.field15085_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1674_A.field15086_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1674_A.field15082_A && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1674_A.field15083_a && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<RichTextLabel>(Method15448_A(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type1674_A.field15084_B && P_1.Count == 4)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method15449_A(VariantUtils.ConvertTo<Type1472_V.Kind>(in P_1[0]), VariantUtils.ConvertTo<Color>(in P_1[1]), VariantUtils.ConvertTo<string>(in P_1[2]), VariantUtils.ConvertTo<string>(in P_1[3])));
			return true;
		}
		if (method == Type1674_A.field15085_b && P_1.Count == 0)
		{
			Virtual_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1674_A.field15086_C && P_1.Count == 1)
		{
			_UnhandledKeyInput(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method15454_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1674_A.field15083_a && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<RichTextLabel>(Method15448_A(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type1674_A.field15084_B && P_1.Count == 4)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method15449_A(VariantUtils.ConvertTo<Type1472_V.Kind>(in P_1[0]), VariantUtils.ConvertTo<Color>(in P_1[1]), VariantUtils.ConvertTo<string>(in P_1[2]), VariantUtils.ConvertTo<string>(in P_1[3])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1674_A.field15082_A)
		{
			return true;
		}
		if (method == Type1674_A.field15083_a)
		{
			return true;
		}
		if (method == Type1674_A.field15084_B)
		{
			return true;
		}
		if (method == Type1674_A.field15085_b)
		{
			return true;
		}
		if (method == Type1674_A.field15086_C)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
	}
}
