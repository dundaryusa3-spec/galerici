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
using Recovered_r;
using ServisJaya;

namespace Recovered_t;

public class Type1985_p : Type1980_n
{
	public class Type1986_A : Type1981_A
	{
		public static readonly StringName field16916_A = "Fill";

		public static readonly StringName field16917_a = "BuyPart";
	}

	public class Type1987_a : Type1982_a
	{
		public static readonly StringName field16918_A = "Intro";

		public static readonly StringName field16919_a = "_intro";

		public static readonly StringName field16920_B = "_klubLine";
	}

	public class Type1988_B : Type1983_B
	{
	}

	private bool field16914_A;

	private readonly bool field16915_a;

	public bool Intro => field16914_A;

	public Type1985_p()
	{
		field13976_A = 1000f;
		field16914_A = Type841_x.State != null && !Type841_x.State.Method6804_B("loak_met") && (Type841_x.Sim?.LoakHere ?? false);
		int num;
		if (Type841_x.State != null)
		{
			Type1218_G sim = Type841_x.Sim;
			if (sim != null && sim.LoakHere && !sim.KlubMember)
			{
				num = ((!Type841_x.State.Method6804_B("loak_klub")) ? 1 : 0);
				goto IL_0079;
			}
		}
		num = 0;
		goto IL_0079;
		IL_0079:
		field16915_a = (byte)num != 0;
	}

	protected override void Virtual_a()
	{
		Type1218_G sim = Type841_x.Sim;
		if (sim == null)
		{
			return;
		}
		Type841_x.State?.Method6805_A("resto_g_loak");
		if (!sim.LoakHere)
		{
			field16891_A.AddChild(Method17442_A(Type1472_V.Kind.Cart, Type870_c.Method6855_b("PAK LOAK"), Type870_c.Method6855_b("Pak loak sudah pergi. Ia mampir tiap beberapa hari, sampai jam tutup.")), forceReadableName: false, InternalMode.Disabled);
			return;
		}
		if (field16914_A)
		{
			field16891_A.AddChild(Method17442_A(Type1472_V.Kind.Cart, Type870_c.Method6855_b("PAK LOAK"), null), forceReadableName: false, InternalMode.Disabled);
			HBoxContainer hBoxContainer = Type1419_p.Method14077_A(22);
			hBoxContainer.AddChild(new Type1959_o("res://assets/models/chars/char_loak.glb", Type870_c.Method6855_b("Pak Loak"), new Vector2(170f, 186f), new Color("#D9CFB4"))
			{
				SizeFlagsVertical = SizeFlags.ShrinkBegin
			}, forceReadableName: false, InternalMode.Disabled);
			VBoxContainer vBoxContainer = Type1419_p.Method14078_a(14);
			vBoxContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
			vBoxContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
			Type2092_W field16921_A = new Type2092_W
			{
				field17442_A = 26,
				CustomMinimumSize = new Vector2(base.Inner - 230f, 0f)
			};
			vBoxContainer.AddChild(field16921_A, forceReadableName: false, InternalMode.Disabled);
			field16921_A.Ready += delegate
			{
				field16921_A.Method18060_A(Type870_c.Method6855_b("Barang lawas, Mas. Luarnya bisa dilihat sendiri. Dalamnya saya juga tidak tahu: namanya juga rongsokan."), !Type1045_v.Fast);
			};
			Type1446_h type1446_h = Type1419_p.Method14075_A(Type870_c.Method6855_b("Lihat Bawaannya"), BtnStyle.Yellow, 28, delegate
			{
				field16914_A = false;
				Type841_x.State?.Method6805_A("loak_met");
				Method17440_b();
			});
			type1446_h.Name = "SeeOffer";
			type1446_h.SizeFlagsHorizontal = SizeFlags.ShrinkEnd;
			vBoxContainer.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
			hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
			field16891_A.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
			return;
		}
		Type841_x.State?.Method6805_A("loak_met");
		if (field16915_a)
		{
			Type841_x.State?.Method6805_A("loak_klub");
		}
		field16891_A.AddChild(Method17442_A(Type1472_V.Kind.Cart, Type870_c.Method6855_b("PAK LOAK"), Type870_c.Method6855_b("Yang terlihat hanya rupa luarnya. Kerusakannya baru ketahuan di Meja Proyek."), Type870_c.Method6859_A("Rak rongsokan {0}/{1}", sim.Junk.Count, 2)), forceReadableName: false, InternalMode.Disabled);
		Method17443_C();
		IReadOnlyList<Type1307_T> loakOffer = sim.LoakOffer;
		if (field16915_a)
		{
			Control control = Type1976_Q.Method17418_A(Type1472_V.Kind.Star, Type870_c.Method6859_A("\"Barang jadi saya bayar separuh nilainya, Mas. Kalau mau harga bagus, masuk {0}.\"", "Klub Antika"), Type1419_p.field13952_i, base.Inner);
			control.Name = "KlubLine";
			field16891_A.AddChild(control, forceReadableName: false, InternalMode.Disabled);
		}
		if (loakOffer.Count == 0)
		{
			field16891_A.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Bawaannya sudah habis kamu beli."), 24, Type1419_p.field13940_c, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		}
		for (int num = 0; num < loakOffer.Count; num++)
		{
			Type1307_T field16922_A = loakOffer[num];
			Type1160_T type1160_T = Type1161_t.Method11169_A(field16922_A.DefId);
			Type2088_v type2088_v = Type1976_Q.Method17416_A("Offer_" + num);
			HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(14);
			type2088_v.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
			hBoxContainer2.AddChild(Type1976_Q.Method17414_A(type1160_T, 84f), forceReadableName: false, InternalMode.Disabled);
			hBoxContainer2.AddChild(Type1976_Q.Method17415_A(type1160_T, field16922_A.Cond, true), forceReadableName: false, InternalMode.Disabled);
			VBoxContainer vBoxContainer2 = Type1419_p.Method14078_a(4);
			vBoxContainer2.CustomMinimumSize = new Vector2(230f, 0f);
			vBoxContainer2.Alignment = BoxContainer.AlignmentMode.Center;
			string text;
			bool flag = sim.Method11915_A(field16922_A, out text);
			vBoxContainer2.AddChild(Type1419_p.Method14071_A(Type1077_y.Method10139_A(field16922_A.Price), 28, (flag || sim.State.Money >= field16922_A.Price) ? Type1419_p.field13939_C : Type1419_p.field13948_g, false, HorizontalAlignment.Center, true), forceReadableName: false, InternalMode.Disabled);
			Type1446_h type1446_h2 = Type1976_Q.Method17419_A(Type870_c.Method6855_b("Beli"), BtnStyle.Yellow, delegate
			{
				Method17464_A(field16922_A);
			}, "Buy_" + num, 170f);
			type1446_h2.field14069_A = "";
			type1446_h2.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
			type1446_h2.Disabled = !flag;
			vBoxContainer2.AddChild(type1446_h2, forceReadableName: false, InternalMode.Disabled);
			if (!flag)
			{
				vBoxContainer2.AddChild(Type1976_Q.Method17420_A(text), forceReadableName: false, InternalMode.Disabled);
			}
			hBoxContainer2.AddChild(vBoxContainer2, forceReadableName: false, InternalMode.Disabled);
			field16891_A.AddChild(type2088_v, forceReadableName: false, InternalMode.Disabled);
		}
		IReadOnlyList<string> loakParts = sim.LoakParts;
		if (loakParts.Count <= 0)
		{
			return;
		}
		field16891_A.AddChild(Type2049_R.Method17864_A(Type870_c.Method6855_b("Kotak part lawas"), 19), forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer3 = Type1419_p.Method14077_A(12);
		for (int num2 = 0; num2 < loakParts.Count; num2++)
		{
			string field16924_A = loakParts[num2];
			Type2088_v type2088_v2 = Type1976_Q.Method17416_A("Part_" + field16924_A);
			type2088_v2.SizeFlagsHorizontal = SizeFlags.ExpandFill;
			HBoxContainer hBoxContainer4 = Type1419_p.Method14077_A(10);
			type2088_v2.AddChild(hBoxContainer4, forceReadableName: false, InternalMode.Disabled);
			VBoxContainer vBoxContainer3 = Type1419_p.Method14078_a(0);
			vBoxContainer3.SizeFlagsHorizontal = SizeFlags.ExpandFill;
			vBoxContainer3.SizeFlagsVertical = SizeFlags.ShrinkCenter;
			vBoxContainer3.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b(Type1161_t.Method11171_B(field16924_A)), 23, Type1419_p.field13939_C, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			string text2;
			bool flag2 = sim.Method11917_B(field16924_A, out text2);
			vBoxContainer3.AddChild(Type1419_p.Method14071_A(flag2 ? Type1077_y.Method10139_A(sim.Method11959_r(field16924_A)) : text2, 20, flag2 ? Type1419_p.field13940_c : Type1419_p.field13948_g, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			hBoxContainer4.AddChild(vBoxContainer3, forceReadableName: false, InternalMode.Disabled);
			Type1446_h type1446_h3 = Type1976_Q.Method17419_A(Type870_c.Method6855_b("Beli"), BtnStyle.Cream, delegate
			{
				Method17465_A(field16924_A);
			}, "BuyPart_" + field16924_A, 120f);
			type1446_h3.field14069_A = "";
			type1446_h3.Disabled = !flag2;
			hBoxContainer4.AddChild(type1446_h3, forceReadableName: false, InternalMode.Disabled);
			hBoxContainer3.AddChild(type2088_v2, forceReadableName: false, InternalMode.Disabled);
		}
		field16891_A.AddChild(hBoxContainer3, forceReadableName: false, InternalMode.Disabled);
		field16891_A.AddChild(Type1419_p.Method14071_A(Type870_c.Method6859_A("Part lawas tersimpan: {0}/{1}", sim.OldPartCount, sim.OldPartCap), 20, Type1419_p.field13940_c, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
	}

	private void Method17464_A(Type1307_T P_0)
	{
		Type1218_G sim = Type841_x.Sim;
		if (base.IsClosing || sim == null)
		{
			return;
		}
		string text = Type1161_t.Method11169_A(P_0.DefId)?.Name ?? "";
		int num;
		if (sim.Junk.Count == 0)
		{
			Type1304_s loft = sim.State.Loft;
			if (loft == null || loft.Restored == 0)
			{
				num = ((sim.Project == null) ? 1 : 0);
				goto IL_0065;
			}
		}
		num = 0;
		goto IL_0065;
		IL_0065:
		bool flag = (byte)num != 0;
		if (sim.Method11916_A(P_0))
		{
			field16894_A = (flag ? Type870_c.Method6859_A("{0} dibeli. Barangnya sudah di rak rongsokan lantai atas.", text) : Type870_c.Method6859_A("{0} dibeli.", text));
			field16895_B = false;
		}
		else
		{
			Type841_x.Audio?.Method561_A("ui_error", -6f);
		}
		Method17440_b();
	}

	private void Method17465_A(string P_0)
	{
		Type1218_G sim = Type841_x.Sim;
		if (!base.IsClosing && sim != null)
		{
			if (sim.Method11918_P(P_0))
			{
				Type841_x.Audio?.Method561_A("purchase", -6f);
				field16894_A = Type870_c.Method6859_A("{0} dibeli.", Type870_c.Method6855_b(Type1161_t.Method11171_B(P_0)));
				field16895_B = false;
			}
			else
			{
				Type841_x.Audio?.Method561_A("ui_error", -6f);
			}
			Method17440_b();
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(2)
		{
			new MethodInfo(Type1986_A.field16916_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1986_A.field16917_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "kind", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1986_A.field16916_A && P_1.Count == 0)
		{
			Virtual_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1986_A.field16917_a && P_1.Count == 1)
		{
			Method17465_A(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1986_A.field16916_A)
		{
			return true;
		}
		if (method == Type1986_A.field16917_a)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1987_a.field16919_a)
		{
			field16914_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1987_a.field16918_A)
		{
			value = VariantUtils.CreateFrom<bool>(Intro);
			return true;
		}
		if (name == Type1987_a.field16919_a)
		{
			value = VariantUtils.CreateFrom(in field16914_A);
			return true;
		}
		if (name == Type1987_a.field16920_B)
		{
			value = VariantUtils.CreateFrom(in field16915_a);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, Type1987_a.field16919_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1987_a.field16920_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1987_a.field16918_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1987_a.field16919_a, Variant.From(in field16914_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1987_a.field16919_a, out var value))
		{
			field16914_A = value.As<bool>();
		}
	}

	[CompilerGenerated]
	private void Method17474_B()
	{
		field16914_A = false;
		Type841_x.State?.Method6805_A("loak_met");
		Method17440_b();
	}
}
