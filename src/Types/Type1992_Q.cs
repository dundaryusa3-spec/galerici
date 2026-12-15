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
using Recovered_b;
using Recovered_c;
using Recovered_k;
using Recovered_r;
using ServisJaya;

namespace Recovered_t;

public class Type1992_Q : Type1980_n
{
	public class Type1993_A : Type1981_A
	{
		public static readonly StringName field16928_A = "Fill";
	}

	public class Type1994_a : Type1982_a
	{
		public static readonly StringName field16929_A = "PickOnly";
	}

	public class Type1995_B : Type1983_B
	{
	}

	public bool field16926_A;

	[CompilerGenerated]
	private List<string> field16927_A = new List<string>();

	public List<string> Got
	{
		[CompilerGenerated]
		get
		{
			return field16927_A;
		}
		[CompilerGenerated]
		private set
		{
			field16927_A = value;
		}
	}

	protected override void Virtual_a()
	{
		Type1218_G sim = Type841_x.Sim;
		if (sim == null)
		{
			return;
		}
		field16891_A.AddChild(Method17442_A(Type1472_V.Kind.Box, field16926_A ? Type870_c.Method6855_b("MEJA PROYEK") : Type870_c.Method6855_b("RAK RONGSOKAN"), field16926_A ? Type870_c.Method6855_b("Meja masih kosong. Pilih rongsokan yang mau dikerjakan.") : Type870_c.Method6855_b("Rongsokan menunggu di sini sampai kamu sempat. Tidak ada tenggat."), Type870_c.Method6859_A("Rak rongsokan {0}/{1}", sim.Junk.Count, 2)), forceReadableName: false, InternalMode.Disabled);
		Method17443_C();
		IReadOnlyList<Type1307_T> junk = sim.Junk;
		if (junk.Count == 0)
		{
			field16891_A.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Rak masih kosong. Pak loak mampir tiap beberapa hari."), 24, Type1419_p.field13940_c, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		}
		for (int i = 0; i < junk.Count; i++)
		{
			Type1307_T field16932_A = junk[i];
			Type1160_T type1160_T = Type1161_t.Method11169_A(field16932_A.DefId);
			Type2088_v type2088_v = Type1976_Q.Method17416_A("Junk_" + i);
			HBoxContainer hBoxContainer = Type1419_p.Method14077_A(14);
			type2088_v.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
			hBoxContainer.AddChild(Type1976_Q.Method17414_A(type1160_T, 84f), forceReadableName: false, InternalMode.Disabled);
			hBoxContainer.AddChild(Type1976_Q.Method17415_A(type1160_T, field16932_A.Cond, true), forceReadableName: false, InternalMode.Disabled);
			VBoxContainer vBoxContainer = Type1419_p.Method14078_a(6);
			vBoxContainer.CustomMinimumSize = new Vector2(330f, 0f);
			vBoxContainer.Alignment = BoxContainer.AlignmentMode.Center;
			string text;
			bool flag = sim.Method11971_B(field16932_A, out text);
			Type1446_h type1446_h = Type1976_Q.Method17419_A(Type870_c.Method6855_b("Kerjakan di Meja Proyek"), BtnStyle.Yellow, delegate
			{
				Method17487_A(field16932_A);
			}, "Start_" + i, 330f);
			type1446_h.Disabled = !flag;
			vBoxContainer.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
			if (!flag)
			{
				vBoxContainer.AddChild(Type1976_Q.Method17420_A(text), forceReadableName: false, InternalMode.Disabled);
			}
			if (!field16926_A)
			{
				string text2;
				bool flag2 = sim.Method11964_a(field16932_A, out text2);
				Type1446_h type1446_h2 = Type1976_Q.Method17419_A(Type870_c.Method6855_b("Bongkar untuk Part Lawas"), BtnStyle.Cream, delegate
				{
					Method17488_a(field16932_A);
				}, "Strip_" + i, 330f);
				type1446_h2.Disabled = !flag2;
				vBoxContainer.AddChild(type1446_h2, forceReadableName: false, InternalMode.Disabled);
				if (!flag2)
				{
					vBoxContainer.AddChild(Type1976_Q.Method17420_A(text2), forceReadableName: false, InternalMode.Disabled);
				}
			}
			hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
			field16891_A.AddChild(type2088_v, forceReadableName: false, InternalMode.Disabled);
		}
		if (!field16926_A)
		{
			if (junk.Count > 0)
			{
				field16891_A.AddChild(Type1419_p.Method14071_A(Type870_c.Method6859_A("Part lawas tersimpan: {0}/{1}", sim.OldPartCount, sim.OldPartCap) + "   ·   " + Type1976_Q.Method17421_A(sim), 20, Type1419_p.field13940_c, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			}
			if (sim.LoakHere && (sim.LoakOffer.Count > 0 || sim.LoakParts.Count > 0))
			{
				field16891_A.AddChild(Type1976_Q.Method17424_A(this, base.Inner), forceReadableName: false, InternalMode.Disabled);
			}
		}
	}

	private void Method17487_A(Type1307_T P_0)
	{
		Type1218_G sim = Type841_x.Sim;
		if (!base.IsClosing && sim != null)
		{
			string text = Type1161_t.Method11169_A(P_0.DefId)?.Name ?? "";
			if (!sim.Method11972_b(P_0))
			{
				Type841_x.Audio?.Method561_A("ui_error", -6f);
				Method17440_b();
			}
			else
			{
				Method14116_C();
				Type814_X.Method6302_A(Type870_c.Method6859_A("{0} sekarang di Meja Proyek. Klik mejanya untuk mulai.", text), ToastKind.Good, "resto_start");
			}
		}
	}

	private void Method17488_a(Type1307_T P_0)
	{
		Type1218_G sim = Type841_x.Sim;
		if (!base.IsClosing && sim != null && sim.Method11964_a(P_0, out var _))
		{
			Type1160_T type1160_T = Type1161_t.Method11169_A(P_0.DefId);
			int num = sim.OldPartCap - sim.OldPartCount;
			string text2 = Type870_c.Method6859_A("Barangnya dibongkar habis dan hilang dari rak. Kamu mendapat paling banyak {0} part lawas yang masih bagus; jenisnya baru ketahuan sesudah dibongkar.", type1160_T?.Donor ?? 0) + ((num < (type1160_T?.Donor ?? 0)) ? (" " + Type870_c.Method6859_A("Tempat part lawas tinggal {0}.", num)) : "");
			Type2106_T type2106_T = new Type2106_T(Type870_c.Method6859_A("Bongkar {0}?", type1160_T?.Name ?? ""), text2, Type870_c.Method6855_b("Bongkar"), delegate
			{
				Method17489_B(P_0);
			}, null, BtnStyle.Red, Type1472_V.Kind.Wrench);
			type2106_T.field13976_A = 760f;
			type2106_T.Method14110_B();
		}
	}

	private void Method17489_B(Type1307_T P_0)
	{
		Type1218_G sim = Type841_x.Sim;
		if (base.IsClosing || sim == null)
		{
			return;
		}
		string text = Type1161_t.Method11169_A(P_0.DefId)?.Name ?? "";
		if (!sim.Method11964_a(P_0, out var _))
		{
			Method17440_b();
			return;
		}
		List<string> list = (Got = sim.Method11966_B(P_0));
		field16894_A = ((list.Count > 0) ? Type870_c.Method6859_A("{0} dibongkar. Part lawas yang didapat: {1}.", text, string.Join(", ", list.Select((string text3) => Type870_c.Method6855_b(Type1161_t.Method11171_B(text3))))) : Type870_c.Method6859_A("{0} dibongkar. Tidak ada part yang masih bisa dipakai.", text));
		field16895_B = list.Count == 0;
		Method17440_b();
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(1)
		{
			new MethodInfo(Type1993_A.field16928_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1993_A.field16928_A && P_1.Count == 0)
		{
			Virtual_a();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1993_A.field16928_A)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1994_a.field16929_A)
		{
			field16926_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1994_a.field16929_A)
		{
			value = VariantUtils.CreateFrom(in field16926_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, Type1994_a.field16929_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1994_a.field16929_A, Variant.From(in field16926_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1994_a.field16929_A, out var value))
		{
			field16926_A = value.As<bool>();
		}
	}
}
