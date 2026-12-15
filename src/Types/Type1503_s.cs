using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_D;
using Recovered_L;
using Recovered_a;
using Recovered_b;
using Recovered_c;
using ServisJaya;

namespace Recovered_k;

public class Type1503_s : Type1422_Q
{
	public class Type1504_A : Type1423_A
	{
		public static readonly StringName field14336_A = "Build";

		public static readonly StringName field14337_a = "When";

		public static readonly StringName field14338_B = "PlayTime";

		public static readonly StringName field14339_b = "Ask";

		public static readonly StringName field14340_C = "Decide";
	}

	public class Type1505_a : Type1424_a
	{
		public static readonly StringName field14341_A = "_done";
	}

	public class Type1506_B : Type1425_B
	{
	}

	[CompilerGenerated]
	private sealed class Type1507_b
	{
		public VBoxContainer field14342_A;

		public Type1503_s field14343_A;

		public bool field14344_A;

		internal void Method14514_A(string P_0, string P_1, bool P_2 = false)
		{
			HBoxContainer hBoxContainer = Type1419_p.Method14077_A(8);
			hBoxContainer.AddChild(Type1419_p.Method14071_A(P_0, 21, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			hBoxContainer.AddChild(Type1419_p.Method14080_A(0f, 0f, true), forceReadableName: false, InternalMode.Disabled);
			hBoxContainer.AddChild(Type1419_p.Method14071_A(P_1, 22, P_2 ? Type1419_p.field13948_g : Type1419_p.field13939_C, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			field14342_A.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		}

		internal void Method14515_A()
		{
			field14343_A.Method14497_A(field14344_A);
		}
	}

	private readonly Type792_W.Type795_B field14334_A;

	private bool field14335_A;

	public Type1503_s(Type792_W.Type795_B P_0)
	{
		field14334_A = P_0;
		field13976_A = 1080f;
		field13980_a = "ui_cancel";
	}

	protected override void Virtual_A(VBoxContainer P_0)
	{
		P_0.AddThemeConstantOverride("separation", 16);
		P_0.AddChild(Type1613_A.Method15101_A(Type870_c.Method6859_A("SLOT {0}: PAKAI SIMPANAN YANG MANA?", field14334_A.field7372_A), null, base.Method14116_C), forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(Type1419_p.Method14073_A(Type870_c.Method6855_b("Toko di perangkat ini berbeda dengan yang tersimpan di cloud, misalnya karena dimainkan di dua HP. Pilih satu untuk dilanjutkan; yang satunya akan ditimpa."), 24, Type1419_p.field13940_c), forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(18);
		hBoxContainer.AddChild(Method14496_A("Local", Type870_c.Method6855_b("DI PERANGKAT INI"), field14334_A.field7373_A, Type870_c.Method6855_b("Yang terakhir dimainkan di sini."), false), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(Method14496_A("Cloud", Type870_c.Method6855_b("DI CLOUD"), field14334_A.field7374_a, Type870_c.Method6859_A("Dikirim dari {0}, {1}.", field14334_A.field7375_A?.Device ?? Type870_c.Method6855_b("perangkat lain"), Method14494_A(field14334_A.field7375_A?.Time ?? 0)), true), forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(16);
		Label label = Type1419_p.Method14073_A(Type870_c.Method6855_b("Selama belum dipilih, slot ini tidak dikirim ke cloud."), 20, Type1419_p.field13941_D);
		label.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		hBoxContainer2.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		Type1446_h type1446_h = Type1419_p.Method14075_A(Type870_c.Method6855_b("Nanti Saja"), BtnStyle.Cream, 26, base.Method14116_C);
		type1446_h.Name = "Later";
		type1446_h.field14069_A = null;
		hBoxContainer2.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
	}

	private static string Method14494_A(long P_0)
	{
		if (P_0 <= 0)
		{
			return Type870_c.Method6855_b("waktu tidak diketahui");
		}
		try
		{
			return DateTimeOffset.FromUnixTimeSeconds(P_0).ToLocalTime().ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
		}
		catch
		{
			return Type870_c.Method6855_b("waktu tidak diketahui");
		}
	}

	private static string Method14495_A(double P_0)
	{
		int num = (int)(P_0 / 60.0);
		if (num < 1)
		{
			return Type870_c.Method6855_b("baru mulai");
		}
		if (num >= 60)
		{
			return Type870_c.Method6859_A("{0} jam {1} menit", num / 60, num % 60);
		}
		return Type870_c.Method6859_A("{0} menit", num);
	}

	private Control Method14496_A(string P_0, string P_1, Type867_b P_2, string P_3, bool P_4)
	{
		Type1507_b CS_0024_003C_003E8__locals19 = new Type1507_b();
		CS_0024_003C_003E8__locals19.field14343_A = this;
		CS_0024_003C_003E8__locals19.field14344_A = P_4;
		PanelContainer panelContainer = Type1419_p.Method14082_A(new Color(Type1419_p.field13937_B, 0.75f), 14, 18);
		panelContainer.Name = P_0;
		panelContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		CS_0024_003C_003E8__locals19.field14342_A = Type1419_p.Method14078_a(8);
		panelContainer.AddChild(CS_0024_003C_003E8__locals19.field14342_A, forceReadableName: false, InternalMode.Disabled);
		Label label = Type1419_p.Method14071_A(P_1, 17, CS_0024_003C_003E8__locals19.field14344_A ? Type1419_p.field13951_I : Type1419_p.field13946_f, true, HorizontalAlignment.Left);
		label.AddThemeFontOverride("font", Type1565_X.Method14827_A(Type1419_p.FontBold, 3));
		CS_0024_003C_003E8__locals19.field14342_A.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		CS_0024_003C_003E8__locals19.field14342_A.AddChild(Type1419_p.Method14071_A(Type1041_u.Method9947_C(P_2).ToUpperInvariant(), 44, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		Label label2 = Type1419_p.Method14073_A(P_3, 21, Type1419_p.field13940_c);
		label2.CustomMinimumSize = new Vector2(300f, 56f);
		CS_0024_003C_003E8__locals19.field14342_A.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
		CS_0024_003C_003E8__locals19.field14342_A.AddChild(Type1419_p.Method14081_a(), forceReadableName: false, InternalMode.Disabled);
		CS_0024_003C_003E8__locals19.Method14514_A(Type870_c.Method6855_b("Tingkat"), Type870_c.Method6855_b(Type1100_g.Method10659_A(P_2).Name));
		CS_0024_003C_003E8__locals19.Method14514_A(Type870_c.Method6855_b("Kas"), Type1077_y.Method10139_A(P_2.Money), P_2.Money < 0);
		CS_0024_003C_003E8__locals19.Method14514_A("Level", $"{P_2.Level} · {Type870_c.Method6855_b(P_2.LevelDef.Title)}");
		CS_0024_003C_003E8__locals19.Method14514_A(Type870_c.Method6855_b("Servisan selesai"), P_2.TotalServed.ToString());
		CS_0024_003C_003E8__locals19.Method14514_A(Type870_c.Method6855_b("Lama main"), Method14495_A(P_2.PlaySeconds));
		CS_0024_003C_003E8__locals19.field14342_A.AddChild(Type1419_p.Method14080_A(0f, 4f), forceReadableName: false, InternalMode.Disabled);
		Type1446_h type1446_h = Type1419_p.Method14075_A(CS_0024_003C_003E8__locals19.field14344_A ? Type870_c.Method6855_b("Pakai yang di Cloud") : Type870_c.Method6855_b("Pakai yang di Sini"), BtnStyle.Cream, 28, delegate
		{
			CS_0024_003C_003E8__locals19.field14343_A.Method14497_A(CS_0024_003C_003E8__locals19.field14344_A);
		});
		type1446_h.Name = "Pick";
		CS_0024_003C_003E8__locals19.field14342_A.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
		return panelContainer;
	}

	private void Method14497_A(bool P_0)
	{
		if (!field14335_A)
		{
			string text = (P_0 ? Type870_c.Method6859_A("Toko di perangkat ini ({0}, {1}) diganti dengan yang dari cloud ({2}, {3}).", Type1041_u.Method9947_C(field14334_A.field7373_A), Type1077_y.Method10139_A(field14334_A.field7373_A.Money), Type1041_u.Method9947_C(field14334_A.field7374_a), Type1077_y.Method10139_A(field14334_A.field7374_a.Money)) : Type870_c.Method6859_A("Simpanan di cloud ({0}, {1}) ditimpa dengan toko di perangkat ini ({2}, {3}) dan tidak bisa dikembalikan.", Type1041_u.Method9947_C(field14334_A.field7374_a), Type1077_y.Method10139_A(field14334_A.field7374_a.Money), Type1041_u.Method9947_C(field14334_A.field7373_A), Type1077_y.Method10139_A(field14334_A.field7373_A.Money)));
			new Type1534_a(P_0 ? Type870_c.Method6855_b("PAKAI YANG DI CLOUD?") : Type870_c.Method6855_b("PAKAI YANG DI SINI?"), text, Type870_c.Method6855_b("Ya, Pakai"), delegate
			{
				Method14498_a(P_0);
			}, Type870_c.Method6855_b("Batal"), true, Type1472_V.Kind.Warning).Method14110_B();
		}
	}

	public void Method14498_a(bool P_0)
	{
		if (!field14335_A)
		{
			field14335_A = true;
			field13980_a = null;
			Method14116_C();
			Type792_W.Method6073_A(field14334_A, P_0);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(5)
		{
			new MethodInfo(Type1504_A.field14336_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null),
			new MethodInfo(Type1504_A.field14337_a, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "unix", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1504_A.field14338_B, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "seconds", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1504_A.field14339_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "cloud", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1504_A.field14340_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "useCloud", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1504_A.field14336_A && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1504_A.field14337_a && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method14494_A(VariantUtils.ConvertTo<long>(in P_1[0])));
			return true;
		}
		if (method == Type1504_A.field14338_B && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method14495_A(VariantUtils.ConvertTo<double>(in P_1[0])));
			return true;
		}
		if (method == Type1504_A.field14339_b && P_1.Count == 1)
		{
			Method14497_A(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1504_A.field14340_C && P_1.Count == 1)
		{
			Method14498_a(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method14501_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1504_A.field14337_a && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method14494_A(VariantUtils.ConvertTo<long>(in P_1[0])));
			return true;
		}
		if (method == Type1504_A.field14338_B && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method14495_A(VariantUtils.ConvertTo<double>(in P_1[0])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1504_A.field14336_A)
		{
			return true;
		}
		if (method == Type1504_A.field14337_a)
		{
			return true;
		}
		if (method == Type1504_A.field14338_B)
		{
			return true;
		}
		if (method == Type1504_A.field14339_b)
		{
			return true;
		}
		if (method == Type1504_A.field14340_C)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1505_a.field14341_A)
		{
			field14335_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1505_a.field14341_A)
		{
			value = VariantUtils.CreateFrom(in field14335_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, Type1505_a.field14341_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1505_a.field14341_A, Variant.From(in field14335_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1505_a.field14341_A, out var value))
		{
			field14335_A = value.As<bool>();
		}
	}
}
