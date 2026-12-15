using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_C;
using Recovered_D;
using Recovered_N;
using Recovered_a;
using Recovered_c;
using Recovered_d;
using Recovered_k;
using Recovered_m;

namespace Recovered_r;

public class Type1824_E : Type2110_U
{
	public class Type1825_A : Type2111_A
	{
		public static readonly StringName field15660_A = "Build";

		public static readonly StringName field15661_a = "Book";

		public static readonly StringName field15662_B = "Choose";
	}

	public class Type1826_a : Type2112_a
	{
	}

	public class Type1827_B : Type2113_B
	{
	}

	private readonly Dictionary<string, Type1446_h> field15659_A = new Dictionary<string, Type1446_h>();

	public Type1824_E()
	{
		field13976_A = 940f;
		field13975_B = true;
		field13979_A = "paper_rustle";
	}

	protected override void Virtual_A(VBoxContainer P_0)
	{
		Type1218_G sim = Type841_x.Sim;
		P_0.AddThemeConstantOverride("separation", 12);
		if (sim != null)
		{
			HBoxContainer hBoxContainer = Type1419_p.Method14077_A(14);
			hBoxContainer.AddChild(new Type2063_s
			{
				field17311_A = Type1472_V.Kind.Star,
				field17310_A = 58f
			}, forceReadableName: false, InternalMode.Disabled);
			VBoxContainer vBoxContainer = Type1419_p.Method14078_a(0);
			vBoxContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
			vBoxContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
			vBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("KURSUS KASIR"), 38, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
			vBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6859_A("{0}  ·  kasir", "Pak Budi"), 22, Type1419_p.field13940_c, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
			Type2122_x type2122_x = new Type2122_x();
			type2122_x.A(base.Method14116_C);
			hBoxContainer.AddChild(type2122_x, forceReadableName: false, InternalMode.Disabled);
			P_0.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
			P_0.AddChild(Type2154_A.Method18334_A(Type1472_V.Kind.Info, Type870_c.Method6859_A("Dibayar sekali. Besok {0} tidak masuk seharian (tetap digaji) dan konter kamu yang layani. Lusa ia masuk lagi dengan keahlian barunya.", "Pak Budi"), Type1419_p.field13949_H), forceReadableName: false, InternalMode.Disabled);
			P_0.AddChild(Method16220_A(sim, "teliti", Type1472_V.Kind.Check, Type870_c.Method6859_A("Ia memeriksa nota dan segel setiap klaim garansi. Sekitar {0} dari 10 klaim palsu ketahuan dan ditolak tanpa memanggilmu. Membuka perintah \"Periksa sendiri\".", Mathf.RoundToInt(sim.Diff.KasirCatch * 10f))), forceReadableName: false, InternalMode.Disabled);
			P_0.AddChild(Method16220_A(sim, "tawar", Type1472_V.Kind.Coin, Type870_c.Method6859_A("Ia bisa bertahan di harga wajar: sekitar {0} dari 10 penawar tetap setuju, sisanya pergi. Dipakai perintah \"Bertahan di Wajar\".", Mathf.RoundToInt(6f))), forceReadableName: false, InternalMode.Disabled);
		}
	}

	private Control Method16220_A(Type1218_G P_0, string P_1, Type1472_V.Kind P_2, string P_3)
	{
		bool flag = P_0.Method11791_J(P_1);
		string text;
		bool flag2 = P_0.Method11793_A(P_1, out text);
		long num = P_0.Method11790_i(P_1);
		Type2088_v type2088_v = new Type2088_v
		{
			field17398_A = 14,
			field17399_a = 10,
			field17400_B = 10,
			field17401_b = 4,
			field17396_A = (flag ? new Color("#EEF3D9") : Type1419_p.field13936_a),
			Name = "KasirCourse_" + P_1
		};
		type2088_v.CustomMinimumSize = new Vector2(0f, 104f);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(14);
		type2088_v.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(new Type1472_V
		{
			field14189_A = P_2,
			field14190_A = Type1419_p.field13940_c,
			field14191_A = 34f,
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		}, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(3);
		vBoxContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		vBoxContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		vBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b(Type1218_G.Method11792_j(P_1)), 28, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		Label label = Type1419_p.Method14073_A(P_3, 20, Type1419_p.field13940_c);
		label.CustomMinimumSize = new Vector2(300f, 0f);
		vBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer2 = Type1419_p.Method14078_a(4);
		vBoxContainer2.CustomMinimumSize = new Vector2(190f, 0f);
		vBoxContainer2.Alignment = BoxContainer.AlignmentMode.Center;
		if (flag)
		{
			vBoxContainer2.AddChild(Type2174_G.Method18470_A(Type870_c.Method6855_b("DIKUASAI")), forceReadableName: false, InternalMode.Disabled);
			hBoxContainer.AddChild(vBoxContainer2, forceReadableName: false, InternalMode.Disabled);
			return type2088_v;
		}
		bool flag3 = !flag2 && text == Type870_c.Method6855_b("Uang tidak cukup");
		vBoxContainer2.AddChild(Type1419_p.Method14071_A(Type1077_y.Method10139_A(num), 26, flag3 ? Type1419_p.field13948_g : Type1419_p.field13939_C, false, HorizontalAlignment.Center, true), forceReadableName: false, InternalMode.Disabled);
		if (flag2)
		{
			Type1446_h type1446_h = Type2174_G.Method18468_A(Type870_c.Method6855_b("Daftar"), delegate
			{
				Method16221_A(P_1);
			});
			type1446_h.Name = "KasirCourseBuy_" + P_1;
			vBoxContainer2.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
			field15659_A[P_1] = type1446_h;
		}
		else
		{
			vBoxContainer2.AddChild(Type2174_G.Method18469_A(flag3 ? Type1472_V.Kind.Coin : Type1472_V.Kind.Lock, text ?? Type870_c.Method6855_b("Belum bisa"), flag3 ? Type1419_p.field13948_g : Type1419_p.field13940_c), forceReadableName: false, InternalMode.Disabled);
		}
		hBoxContainer.AddChild(vBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		if (!flag2)
		{
			type2088_v.Modulate = new Color(1f, 1f, 1f, 0.86f);
		}
		return type2088_v;
	}

	private void Method16221_A(string P_0)
	{
		if (!base.IsClosing)
		{
			Type841_x.Sim?.Method11794_K(P_0);
			Method14116_C();
		}
	}

	public bool Method16222_a(string P_0)
	{
		if (!field15659_A.TryGetValue(P_0, out var value) || value.Disabled)
		{
			return false;
		}
		value.EmitSignal(BaseButton.SignalName.Pressed);
		return true;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(Type1825_A.field15660_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null),
			new MethodInfo(Type1825_A.field15661_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "skill", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1825_A.field15662_B, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "skill", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1825_A.field15660_A && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1825_A.field15661_a && P_1.Count == 1)
		{
			Method16221_A(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1825_A.field15662_B && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method16222_a(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1825_A.field15660_A)
		{
			return true;
		}
		if (method == Type1825_A.field15661_a)
		{
			return true;
		}
		if (method == Type1825_A.field15662_B)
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
