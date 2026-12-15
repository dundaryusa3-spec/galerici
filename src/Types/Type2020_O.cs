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
using Recovered_b;
using Recovered_c;
using Recovered_k;
using Recovered_m;
using ServisJaya;

namespace Recovered_r;

public class Type2020_O : Type2110_U
{
	public class Type2021_A : Type2111_A
	{
		public static readonly StringName field16971_A = "RuleLine";

		public static readonly StringName field16972_a = "Build";

		public static readonly StringName field16973_B = "Answer";

		public static readonly StringName field16974_b = "Decide";
	}

	public class Type2022_a : Type2112_a
	{
	}

	public class Type2023_B : Type2113_B
	{
	}

	public Type2020_O()
	{
		field13976_A = 820f;
		field13975_B = false;
		field13974_a = false;
		field13979_A = "paper_rustle";
	}

	public static string Method17592_A(Type1218_G P_0)
	{
		Type1308_t type1308_t = P_0?.Project;
		if (type1308_t != null && !type1308_t.Done)
		{
			return Type870_c.Method6859_A("Di lantai atas {0} masih menunggu di Meja Proyek.", Type1161_t.Method11169_A(type1308_t.Item.DefId)?.Name ?? "");
		}
		return Type870_c.Method6855_b("Di lantai atas ada rongsokan yang belum disentuh.");
	}

	public static string Method17593_B()
	{
		return Type870_c.Method6859_A("Naik ke atas: toko tutup, semua pulang, dan kamu mengerjakan proyek sampai {0}. Tanpa upah lembur, tanpa Capek besok.", Type1077_y.Method10143_A(1320f));
	}

	protected override void Virtual_A(VBoxContainer P_0)
	{
		Type1218_G sim = Type841_x.Sim;
		if (sim != null)
		{
			P_0.AddThemeConstantOverride("separation", 12);
			HBoxContainer hBoxContainer = Type1419_p.Method14077_A(14);
			hBoxContainer.AddChild(new Type2063_s
			{
				field17311_A = Type1472_V.Kind.Clock,
				field17310_A = 58f
			}, forceReadableName: false, InternalMode.Disabled);
			VBoxContainer vBoxContainer = Type1419_p.Method14078_a(0);
			vBoxContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
			vBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("SUDAH JAM TUTUP"), 38, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
			vBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Tidak ada servisan tersisa di rak antrian."), 22, Type1419_p.field13940_c, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
			P_0.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
			Label label = Type1419_p.Method14073_A(Method17592_A(sim), 24, Type1419_p.field13939_C);
			label.CustomMinimumSize = new Vector2(field13976_A - 90f, 0f);
			P_0.AddChild(label, forceReadableName: false, InternalMode.Disabled);
			Label label2 = Type1419_p.Method14073_A(Method17593_B(), 22, Type1419_p.field13940_c);
			label2.CustomMinimumSize = new Vector2(field13976_A - 90f, 0f);
			P_0.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
			P_0.AddChild(Type1419_p.Method14080_A(0f, 4f), forceReadableName: false, InternalMode.Disabled);
			HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(14);
			hBoxContainer2.Alignment = BoxContainer.AlignmentMode.End;
			Type1446_h type1446_h = Type1419_p.Method14075_A(Type870_c.Method6855_b("Tutup Toko"), BtnStyle.Cream, 28, delegate
			{
				Method17595_A(false);
			});
			type1446_h.Name = "NightClose";
			hBoxContainer2.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
			Type1446_h type1446_h2 = Type1419_p.Method14075_A(Type870_c.Method6855_b("Naik ke Atas"), BtnStyle.Yellow, 28, delegate
			{
				Method17595_A(true);
			});
			type1446_h2.Name = "NightUp";
			type1446_h2.field14069_A = "ui_confirm";
			hBoxContainer2.AddChild(type1446_h2, forceReadableName: false, InternalMode.Disabled);
			P_0.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		}
	}

	private void Method17595_A(bool P_0)
	{
		if (!base.IsClosing)
		{
			Method14116_C();
			if (!P_0 || !ShopHud.Method17676_i())
			{
				Type841_x.Root?.Method6482_E();
			}
		}
	}

	public void Method17596_A(string P_0)
	{
		Method17595_A(P_0 == "naik");
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(4)
		{
			new MethodInfo(Type2021_A.field16971_A, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, null, null),
			new MethodInfo(Type2021_A.field16972_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null),
			new MethodInfo(Type2021_A.field16973_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "up", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2021_A.field16974_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "what", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type2021_A.field16971_A && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method17593_B());
			return true;
		}
		if (method == Type2021_A.field16972_a && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2021_A.field16973_B && P_1.Count == 1)
		{
			Method17595_A(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2021_A.field16974_b && P_1.Count == 1)
		{
			Method17596_A(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method17599_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type2021_A.field16971_A && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method17593_B());
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type2021_A.field16971_A)
		{
			return true;
		}
		if (method == Type2021_A.field16972_a)
		{
			return true;
		}
		if (method == Type2021_A.field16973_B)
		{
			return true;
		}
		if (method == Type2021_A.field16974_b)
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

	[CompilerGenerated]
	private void Method17603_b()
	{
		Method17595_A(false);
	}

	[CompilerGenerated]
	private void Method17604_C()
	{
		Method17595_A(true);
	}
}
