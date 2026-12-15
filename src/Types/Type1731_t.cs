using System;
using System.Collections.Generic;
using System.ComponentModel;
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
using Recovered_m;
using ServisJaya;

namespace Recovered_R;

public class Type1731_t : Type2110_U
{
	public class Type1732_A : Type2111_A
	{
		public static readonly StringName field15297_A = "Build";

		public static readonly StringName field15298_a = "_Ready";
	}

	public class Type1733_a : Type2112_a
	{
		public static readonly StringName field15299_A = "_stampLayer";

		public static readonly StringName field15300_a = "_seized";
	}

	public class Type1734_B : Type2113_B
	{
	}

	private Control field15295_A;

	private bool field15296_A;

	public Type1731_t()
	{
		field13976_A = 860f;
		field13974_a = false;
		field13975_B = false;
		field13979_A = "repair_fail";
	}

	protected override void Virtual_A(VBoxContainer P_0)
	{
		Type867_b state = Type841_x.State;
		field15296_A = Type841_x.Sim?.GameOverReason == "sita";
		P_0.AddThemeConstantOverride("separation", 12);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(16);
		hBoxContainer.AddChild(new Type2063_s
		{
			field17311_A = Type1472_V.Kind.Warning,
			field17315_B = Type1419_p.field13943_E,
			field17313_A = Type1419_p.field13948_g,
			field17314_a = Type1419_p.field13947_G,
			field17310_A = 72f
		}, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(0);
		vBoxContainer.AddChild(Type1419_p.Method14071_A(field15296_A ? Type870_c.Method6855_b("TOKO DISITA") : Type870_c.Method6855_b("TOKO BANGKRUT"), 56, Type1419_p.field13948_g, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6859_A("{0} tutup di hari ke-{1}", "Sosy's Workbench", state?.Day ?? 1), 24, Type1419_p.field13940_c, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		long num = state?.Money ?? 0;
		Label label = Type1419_p.Method14073_A(field15296_A ? Type870_c.Method6859_A("Cicilan {0} menunggak dua kali, dan setelah biaya harian kas toko hanya {1}. Petugas {2} menempelkan segel di rolling door: toko dan isinya disita.", Type1077_y.Method10139_A(state?.Conflict.DebtDueAmount ?? 0), Type1077_y.Method10139_A(num), Type1270_I.field12616_A) : Type870_c.Method6859_A("Kas toko minus {0}. Utang sudah melewati batas {1}, dan dengan berat hati rolling door diturunkan untuk terakhir kalinya.", Type1077_y.Method10139_A(-num), Type1077_y.Method10139_A(400000L)), 26, Type1419_p.field13939_C);
		label.CustomMinimumSize = new Vector2(field13976_A - 80f, 0f);
		P_0.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(Type2049_R.Method17872_A(14f), forceReadableName: false, InternalMode.Disabled);
		if (state != null)
		{
			P_0.AddChild(Type2049_R.Method17857_A(Type870_c.Method6855_b("Bertahan"), Type870_c.Method6859_A("{0} hari", state.Day), 26, null, true), forceReadableName: false, InternalMode.Disabled);
			P_0.AddChild(Type2049_R.Method17857_A(Type870_c.Method6855_b("Servisan selesai"), state.TotalServed.ToString(), 26, null, true), forceReadableName: false, InternalMode.Disabled);
			P_0.AddChild(Type2049_R.Method17857_A(Type870_c.Method6855_b("Total pendapatan"), Type1077_y.Method10139_A(state.TotalIncome), 26, Type1419_p.field13946_f, true), forceReadableName: false, InternalMode.Disabled);
			P_0.AddChild(Type2049_R.Method17857_A(Type870_c.Method6855_b("Reputasi akhir"), Type870_c.Method6859_A("{0} bintang · {1}", Type2049_R.Method17868_a(state.Stars), Type870_c.Method6855_b(Type1207_C.Method11550_b(state.Reputation))), 26, null, true), forceReadableName: false, InternalMode.Disabled);
			P_0.AddChild(Type2049_R.Method17857_A("Level", $"{state.Level} · {Type870_c.Method6855_b(state.LevelDef.Title)}", 26, null, true), forceReadableName: false, InternalMode.Disabled);
		}
		P_0.AddChild(Type2049_R.Method17872_A(14f), forceReadableName: false, InternalMode.Disabled);
		Label label2 = Type1419_p.Method14073_A(Type870_c.Method6855_b("Tenang, tukang servis sejati selalu bisa memperbaiki keadaan. Coba lagi, ya!"), 24, Type1419_p.field13940_c);
		label2.CustomMinimumSize = new Vector2(field13976_A - 80f, 0f);
		P_0.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(Type1419_p.Method14080_A(0f, 4f), forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(14);
		hBoxContainer2.Alignment = BoxContainer.AlignmentMode.End;
		if (Type1041_u.HasSave)
		{
			Type1446_h type1446_h = Type1419_p.Method14075_A(Type870_c.Method6859_A("Ulangi Hari {0}", state?.Day ?? 1), BtnStyle.Yellow, 28, delegate
			{
				Type841_x.Root?.Method6466_c();
			});
			type1446_h.TooltipText = Type870_c.Method6855_b("Muat simpanan pagi ini dan coba lagi");
			hBoxContainer2.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
		}
		Type1446_h type1446_h2 = Type1419_p.Method14075_A(Type870_c.Method6855_b("Menu Utama"), (!Type1041_u.HasSave) ? BtnStyle.Yellow : BtnStyle.Cream, 28, delegate
		{
			Type841_x.Root?.Method6460_a();
		});
		type1446_h2.field14069_A = "ui_confirm";
		hBoxContainer2.AddChild(type1446_h2, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
	}

	public override void _Ready()
	{
		base._Ready();
		field15295_A = new Control
		{
			MouseFilter = MouseFilterEnum.Ignore
		};
		Type1419_p.Method14083_A(field15295_A);
		AddChild(field15295_A, forceReadableName: false, InternalMode.Disabled);
		Type2083_V field15304_A = new Type2083_V
		{
			field17381_A = (field15296_A ? Type870_c.Method6855_b("DISITA") : Type870_c.Method6855_b("BANGKRUT")),
			field17382_A = Type1419_p.field13948_g,
			field17383_A = 50,
			field17384_A = -9f
		};
		field15295_A.AddChild(field15304_A, forceReadableName: false, InternalMode.Disabled);
		Type2049_R.Method17870_A(this, 0.4f, delegate
		{
			field15304_A.Position = field13983_A.GlobalPosition + new Vector2(field13983_A.Size.X - field15304_A.Size.X - 50f, 30f) - base.GlobalPosition;
			field15304_A.Method18010_A(0.2f);
		});
		field15304_A.Modulate = new Color(1f, 1f, 1f, 0f);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(2)
		{
			new MethodInfo(Type1732_A.field15297_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null),
			new MethodInfo(Type1732_A.field15298_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1732_A.field15297_A && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1732_A.field15298_a && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1732_A.field15297_A)
		{
			return true;
		}
		if (method == Type1732_A.field15298_a)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1733_a.field15299_A)
		{
			field15295_A = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type1733_a.field15300_a)
		{
			field15296_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1733_a.field15299_A)
		{
			value = VariantUtils.CreateFrom(in field15295_A);
			return true;
		}
		if (name == Type1733_a.field15300_a)
		{
			value = VariantUtils.CreateFrom(in field15296_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type1733_a.field15299_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1733_a.field15300_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1733_a.field15299_A, Variant.From(in field15295_A));
		P_0.AddProperty(Type1733_a.field15300_a, Variant.From(in field15296_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1733_a.field15299_A, out var value))
		{
			field15295_A = value.As<Control>();
		}
		if (P_0.TryGetProperty(Type1733_a.field15300_a, out var value2))
		{
			field15296_A = value2.As<bool>();
		}
	}
}
