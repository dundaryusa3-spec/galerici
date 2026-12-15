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
using Recovered_b;
using Recovered_c;
using Recovered_k;
using Recovered_r;
using ServisJaya;

namespace Recovered_t;

public class Type1999_q : Type1980_n
{
	public class Type2000_A : Type1981_A
	{
		public static readonly StringName field16937_A = "Fill";

		public static readonly StringName field16938_a = "Continue";

		public static readonly StringName field16939_B = "Display";

		public static readonly StringName field16940_b = "AskSell";
	}

	public class Type2001_a : Type1982_a
	{
		public static readonly StringName field16941_A = "_noRoom";
	}

	public class Type2002_B : Type1983_B
	{
	}

	private bool field16936_A;

	protected override void Virtual_a()
	{
		Type1218_G sim = Type841_x.Sim;
		Type1308_t type1308_t = sim?.Project;
		if (sim == null)
		{
			return;
		}
		if (type1308_t == null)
		{
			field16891_A.AddChild(Method17442_A(Type1472_V.Kind.Wrench, Type870_c.Method6855_b("MEJA PROYEK"), Type870_c.Method6855_b("Belum ada barang di meja")), forceReadableName: false, InternalMode.Disabled);
			Method17443_C();
			field16891_A.AddChild(Type1419_p.Method14071_A((sim.Junk.Count > 0) ? Type870_c.Method6855_b("Belum ada proyek di meja. Pilih rongsokan dari rak dulu.") : Type870_c.Method6855_b("Rak masih kosong. Pak loak mampir tiap beberapa hari."), 24, Type1419_p.field13940_c, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			if (sim.LoakHere)
			{
				field16891_A.AddChild(Type1976_Q.Method17424_A(this, base.Inner), forceReadableName: false, InternalMode.Disabled);
			}
			return;
		}
		Type1160_T type1160_T = Type1161_t.Method11169_A(type1308_t.Item.DefId);
		field16891_A.AddChild(Method17442_A(Type1472_V.Kind.Wrench, Type870_c.Method6855_b("MEJA PROYEK"), type1308_t.Done ? Type870_c.Method6855_b("Restorasi selesai. Barangnya menunggu di meja.") : Type870_c.Method6855_b("Dikerjakan kapan saja kamu sempat. Tidak ada tenggat.")), forceReadableName: false, InternalMode.Disabled);
		Method17443_C();
		Type2088_v type2088_v = Type1976_Q.Method17416_A("Project", type1308_t.Done);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(16);
		type2088_v.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(Type1976_Q.Method17414_A(type1160_T, 112f), forceReadableName: false, InternalMode.Disabled);
		VBoxContainer node = Type1976_Q.Method17415_A(type1160_T, type1308_t.Item.Cond, false);
		hBoxContainer.AddChild(node, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(6);
		vBoxContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		vBoxContainer.AddChild(Type1976_Q.Method17417_A(Type870_c.Method6855_b("Fungsi"), Type1218_G.Method12002_A(type1308_t), Type1419_p.field13945_F), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Type1976_Q.Method17417_A(Type870_c.Method6855_b("Keaslian"), type1308_t.Asli, Type1419_p.field13943_E), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		field16891_A.AddChild(type2088_v, forceReadableName: false, InternalMode.Disabled);
		if (type1308_t.Done)
		{
			field16891_A.AddChild(Type1419_p.Method14071_A(type1308_t.Full ? Type870_c.Method6859_A("Pak loak membayar {0} (harga lama: barang ini selesai sebelum harganya berubah).", Type1077_y.Method10139_A(sim.ProjectLoakPrice)) : Type870_c.Method6859_A("Pak loak membayar {0}: separuh nilainya.", Type1077_y.Method10139_A(sim.ProjectLoakPrice)), 24, Type1419_p.field13939_C, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			if (field16936_A)
			{
				string text = ((sim.DisplayCap <= 0) ? Type870_c.Method6855_b("Belum ada rak pajang. Beli Rak Pajang di menu Upgrade, tab Ekspansi.") : Type870_c.Method6855_b("Rak pajang penuh. Beli rak pajang berikutnya di menu Upgrade, tab Ekspansi, atau jual salah satu barang."));
				Control control = Type1976_Q.Method17418_A(Type1472_V.Kind.Warning, text, Type1419_p.field13950_h.Darkened(0.15f), base.Inner);
				control.Name = "NoRoom";
				field16891_A.AddChild(control, forceReadableName: false, InternalMode.Disabled);
			}
			HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(14);
			hBoxContainer2.Alignment = BoxContainer.AlignmentMode.End;
			if (field16936_A)
			{
				Type1446_h type1446_h = Type1419_p.Method14075_A(Type870_c.Method6855_b("Buka Tab Ekspansi"), BtnStyle.Cream, 26, delegate
				{
					Method14116_C();
					Callable.From(delegate
					{
						UpgradePanel upgradePanel = new UpgradePanel();
						upgradePanel.field17674_A = 5;
						upgradePanel.Method14110_B();
					}).CallDeferred();
				});
				type1446_h.Name = "OpenUpgrade";
				hBoxContainer2.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
			}
			Type1446_h type1446_h2 = Type1419_p.Method14075_A(Type870_c.Method6859_A("Jual {0}", Type1077_y.Method10139_A(sim.ProjectLoakPrice)), BtnStyle.Cream, 26, Method17517_C);
			type1446_h2.Name = "Sell";
			hBoxContainer2.AddChild(type1446_h2, forceReadableName: false, InternalMode.Disabled);
			Type1446_h type1446_h3 = Type1419_p.Method14075_A(Type870_c.Method6855_b("Pajang"), BtnStyle.Yellow, 28, Method17516_b);
			type1446_h3.Name = "Display";
			hBoxContainer2.AddChild(type1446_h3, forceReadableName: false, InternalMode.Disabled);
			field16891_A.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
			field16891_A.AddChild(Type1976_Q.Method17422_A(sim, sim.ProjectValue, HorizontalAlignment.Right), forceReadableName: false, InternalMode.Disabled);
			if (sim.CollectorHere)
			{
				field16891_A.AddChild(Type1844_k.Method16317_A(this, sim, base.Inner), forceReadableName: false, InternalMode.Disabled);
			}
			if (sim.BookOpen)
			{
				field16891_A.AddChild(Type1863_L.Method16405_A(this, sim, base.Inner), forceReadableName: false, InternalMode.Disabled);
			}
			return;
		}
		int projectLayer = sim.ProjectLayer;
		string text2;
		if (projectLayer >= 0 && sim.RestoNamesFaults)
		{
			Type1159_s type1159_s = Type1161_t.Method11170_a(type1308_t.Item.Layers[projectLayer]);
			if (type1159_s != null)
			{
				text2 = Type870_c.Method6859_A("[b]Kerusakan yang dikerjakan:[/b] {0}", Type870_c.Method6855_b(sim.ProjectTorn ? Type1191_Z.Method11432_B(type1308_t, type1159_s.Id) : type1159_s.Fault));
				goto IL_04ae;
			}
		}
		text2 = Type870_c.Method6859_A("[b]Gejala sekarang:[/b] {0}", sim.ProjectSymptom);
		goto IL_04ae;
		IL_04ae:
		RichTextLabel richTextLabel = Type1419_p.Method14074_A(text2, 23, Type1419_p.field13939_C);
		richTextLabel.CustomMinimumSize = new Vector2(base.Inner, 0f);
		field16891_A.AddChild(richTextLabel, forceReadableName: false, InternalMode.Disabled);
		string projectPartKind = sim.ProjectPartKind;
		Type1087_B[] projectSteps = sim.ProjectSteps;
		string text3;
		if (projectPartKind != null && (sim.RestoNamesFaults || (!sim.ProjectTorn && type1308_t.StepIndex < projectSteps.Length && projectSteps[type1308_t.StepIndex].Kind == StepKind.Install)))
		{
			int num = sim.Method11953_R(projectPartKind);
			text3 = ((num > 0) ? Type870_c.Method6859_A("[b]Komponen berikutnya:[/b] ada {0} {1} di tempat part. Dengan part lawas Keaslian tetap.", num, Type870_c.Method6855_b(Type1161_t.Method11171_B(projectPartKind))) : Type870_c.Method6859_A("[b]Komponen berikutnya:[/b] tidak ada {0}. Part baru memotong Keaslian {1}.", Type870_c.Method6855_b(Type1161_t.Method11171_B(projectPartKind)), Type1218_G.Method12003_a(type1308_t)));
		}
		else
		{
			text3 = Type870_c.Method6859_A("[b]Part lawas tersimpan:[/b] {0}", Type1976_Q.Method17421_A(sim));
		}
		RichTextLabel richTextLabel2 = Type1419_p.Method14074_A(text3, 21, Type1419_p.field13940_c);
		richTextLabel2.CustomMinimumSize = new Vector2(base.Inner, 0f);
		richTextLabel2.Name = "PartLine";
		field16891_A.AddChild(richTextLabel2, forceReadableName: false, InternalMode.Disabled);
		string text4;
		bool flag = sim.Method11999_a(out text4);
		if (!flag && !string.IsNullOrEmpty(text4))
		{
			Control control2 = Type1976_Q.Method17418_A(Type1472_V.Kind.Warning, text4, Type1419_p.field13950_h.Darkened(0.15f), base.Inner);
			control2.Name = "CannotOpen";
			field16891_A.AddChild(control2, forceReadableName: false, InternalMode.Disabled);
		}
		HBoxContainer hBoxContainer3 = Type1419_p.Method14077_A(14);
		hBoxContainer3.Alignment = BoxContainer.AlignmentMode.End;
		Type1446_h type1446_h4 = Type1419_p.Method14075_A(Type870_c.Method6855_b("Part Lawas"), BtnStyle.Cream, 26, delegate
		{
			new Type2013_r().Method14110_B();
		});
		type1446_h4.Name = "OldParts";
		hBoxContainer3.AddChild(type1446_h4, forceReadableName: false, InternalMode.Disabled);
		Type1446_h type1446_h5 = Type1419_p.Method14075_A(Type870_c.Method6855_b("Lanjutkan"), BtnStyle.Yellow, 28, Method17515_B);
		type1446_h5.Name = "Continue";
		type1446_h5.field14069_A = "ui_confirm";
		type1446_h5.Disabled = !flag;
		type1446_h5.CustomMinimumSize = new Vector2(220f, 0f);
		hBoxContainer3.AddChild(type1446_h5, forceReadableName: false, InternalMode.Disabled);
		field16891_A.AddChild(hBoxContainer3, forceReadableName: false, InternalMode.Disabled);
	}

	private void Method17515_B()
	{
		if (!base.IsClosing && Type841_x.Sim != null && Type841_x.Sim.Method11999_a(out var _))
		{
			Method14116_C();
			Callable.From(delegate
			{
				Type841_x.Root?.Method6492_h();
			}).CallDeferred();
		}
	}

	private void Method17516_b()
	{
		Type1218_G sim = Type841_x.Sim;
		if (!base.IsClosing && sim != null)
		{
			string text = Type1161_t.Method11169_A(sim.Project?.Item.DefId)?.Name ?? "";
			if (sim.Method11982_E())
			{
				Method14116_C();
				Type814_X.Method6302_A(Type870_c.Method6859_A("{0} sekarang berdiri di rak pajang.", text), ToastKind.Good, "resto_display");
			}
			else
			{
				Type841_x.Audio?.Method561_A("ui_error", -6f);
				field16936_A = true;
				Method17440_b();
			}
		}
	}

	private void Method17517_C()
	{
		Type1218_G sim = Type841_x.Sim;
		if (base.IsClosing)
		{
			return;
		}
		Type1308_t type1308_t = sim?.Project;
		if (type1308_t == null || !type1308_t.Done)
		{
			return;
		}
		string field16947_A = Type1161_t.Method11169_A(type1308_t.Item.DefId)?.Name ?? "";
		long field16948_A = sim.ProjectLoakPrice;
		Type2106_T type2106_T = new Type2106_T(Type870_c.Method6859_A("Jual {0}?", field16947_A), Type1976_Q.Method17423_A(sim, field16948_A, sim.ProjectValue, type1308_t.Full), Type870_c.Method6855_b("Jual"), delegate
		{
			Type1218_G sim2 = Type841_x.Sim;
			if (sim2 != null && sim2.Method11986_aE())
			{
				Method14116_C();
				Type814_X.Method6302_A(Type870_c.Method6859_A("{0} terjual {1}.", field16947_A, Type1077_y.Method10139_A(field16948_A)), ToastKind.Money, "resto_sold");
			}
		}, null, BtnStyle.Yellow, Type1472_V.Kind.Coin);
		type2106_T.field13976_A = 720f;
		type2106_T.Method14110_B();
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(4)
		{
			new MethodInfo(Type2000_A.field16937_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2000_A.field16938_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2000_A.field16939_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2000_A.field16940_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type2000_A.field16937_A && P_1.Count == 0)
		{
			Virtual_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2000_A.field16938_a && P_1.Count == 0)
		{
			Method17515_B();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2000_A.field16939_B && P_1.Count == 0)
		{
			Method17516_b();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2000_A.field16940_b && P_1.Count == 0)
		{
			Method17517_C();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type2000_A.field16937_A)
		{
			return true;
		}
		if (method == Type2000_A.field16938_a)
		{
			return true;
		}
		if (method == Type2000_A.field16939_B)
		{
			return true;
		}
		if (method == Type2000_A.field16940_b)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type2001_a.field16941_A)
		{
			field16936_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type2001_a.field16941_A)
		{
			value = VariantUtils.CreateFrom(in field16936_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, Type2001_a.field16941_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type2001_a.field16941_A, Variant.From(in field16936_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type2001_a.field16941_A, out var value))
		{
			field16936_A = value.As<bool>();
		}
	}

	[CompilerGenerated]
	private void Method17527_c()
	{
		Method14116_C();
		Callable.From(delegate
		{
			UpgradePanel upgradePanel = new UpgradePanel();
			upgradePanel.field17674_A = 5;
			upgradePanel.Method14110_B();
		}).CallDeferred();
	}
}
