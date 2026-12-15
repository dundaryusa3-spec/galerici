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
using Recovered_m;
using ServisJaya;

namespace Recovered_r;

[ScriptPath("res://src/UI/Shop/OvertimeDialog.cs")]
public class OvertimeDialog : Type2110_U
{
	public class Type1911_A : Type2111_A
	{
		public static readonly StringName field16425_A = "Build";

		public static readonly StringName field16426_a = "Refill";

		public static readonly StringName field16427_B = "Banner";

		public static readonly StringName field16428_b = "Toggle";

		public static readonly StringName field16429_C = "Answer";

		public static readonly StringName field16430_c = "Choose";

		public static readonly StringName field16431_D = "Ticked";

		public static readonly StringName field16432_d = "Decide";
	}

	public class Type1912_a : Type2112_a
	{
		public static readonly StringName field16433_A = "TechTicked";

		public static readonly StringName field16434_a = "_rows";

		public static readonly StringName field16435_B = "_total";

		public static readonly StringName field16436_b = "_home";
	}

	public class Type1913_B : Type2113_B
	{
	}

	private readonly HashSet<string> field16420_A = new HashSet<string>();

	private List<Type1330_c> field16421_A = new List<Type1330_c>();

	private VBoxContainer field16422_A;

	private Label field16423_A;

	private Type1446_h field16424_A;

	private bool TechTicked => field16420_A.Any((string P_0) => P_0 != "kasir");

	public OvertimeDialog()
	{
		field13976_A = 940f;
		field13975_B = false;
		field13974_a = false;
		field13979_A = "paper_rustle";
	}

	protected override void Virtual_A(VBoxContainer P_0)
	{
		Type1218_G sim = Type841_x.Sim;
		if (sim == null)
		{
			return;
		}
		P_0.AddThemeConstantOverride("separation", 12);
		field16421_A = sim.Method12279_ay();
		foreach (Type1330_c item in field16421_A)
		{
			if (item.Can)
			{
				Type1198_z type1198_z = Type1202_b.Method11531_A(item.Id);
				if (type1198_z != null && sim.Method12382_i(type1198_z) != null)
				{
					field16420_A.Add(item.Id);
				}
			}
		}
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(14);
		hBoxContainer.AddChild(new Type2063_s
		{
			field17311_A = Type1472_V.Kind.Clock,
			field17310_A = 58f
		}, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(0);
		vBoxContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		vBoxContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		vBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("SUDAH JAM TUTUP. LEMBUR?"), 38, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		int openJobs = sim.OpenJobs;
		bool flag = sim.OvertimeEstimates && sim.OpenJobsValue > 0;
		string text = ((openJobs != 1) ? (flag ? Type870_c.Method6859_A("Masih ada {0} servisan di rak antrian, senilai {1}.", openJobs, Type1077_y.Method10139_A(sim.OpenJobsValue)) : Type870_c.Method6859_A("Masih ada {0} servisan di rak antrian.", openJobs)) : (flag ? Type870_c.Method6859_A("Masih ada 1 servisan di rak antrian, senilai {0}.", Type1077_y.Method10139_A(sim.OpenJobsValue)) : Type870_c.Method6855_b("Masih ada 1 servisan di rak antrian.")));
		vBoxContainer.AddChild(Type1419_p.Method14071_A(text, 22, Type1419_p.field13940_c, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		Label label = Type1419_p.Method14073_A(Type870_c.Method6859_A("Lembur paling lama sampai {0}. Pintu tetap ditutup: tidak ada pelanggan baru, yang masih di dalam tetap dilayani. Kamu bisa berhenti kapan saja lewat tombol Tutup Toko.", Type1077_y.Method10143_A(1260f)), 22, Type1419_p.field13940_c);
		label.CustomMinimumSize = new Vector2(field13976_A - 90f, 0f);
		P_0.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		int num = Mathf.RoundToInt(sim.Diff.OtTired * 100f);
		string text2 = ((sim.Method12277_ai("boss") >= 1) ? Type870_c.Method6859_A("Kamu sudah lembur kemarin. Lembur lagi malam ini: besok servismu {0}% lebih lama per jam lembur, seharian.", num) : Type870_c.Method6859_A("Kamu ikut lembur: besok pagi servismu {0}% lebih lama per jam lembur, sampai {1}.", num, Type1077_y.Method10143_A(720f)));
		P_0.AddChild(Method16914_A(Type1472_V.Kind.Warning, text2, Type1419_p.field13950_h.Darkened(0.15f)), forceReadableName: false, InternalMode.Disabled);
		if (field16421_A.Count > 0)
		{
			P_0.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("SIAPA YANG IKUT LEMBUR?"), 24, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
			field16422_A = Type1419_p.Method14078_a(8);
			P_0.AddChild(field16422_A, forceReadableName: false, InternalMode.Disabled);
			field16423_A = Type1419_p.Method14071_A("", 22, Type1419_p.field13939_C, true, HorizontalAlignment.Left);
			P_0.AddChild(field16423_A, forceReadableName: false, InternalMode.Disabled);
		}
		bool shouldOfferNight = sim.ShouldOfferNight;
		if (shouldOfferNight)
		{
			P_0.AddChild(Method16914_A(Type1472_V.Kind.ArrowUp, Type2020_O.Method17593_B() + " " + Type870_c.Method6855_b("Malam ini pilih salah satu: lembur, atau naik ke atas."), Type1419_p.field13952_i), forceReadableName: false, InternalMode.Disabled);
		}
		P_0.AddChild(Type1419_p.Method14080_A(0f, 4f), forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(14);
		hBoxContainer2.Alignment = BoxContainer.AlignmentMode.End;
		Type1446_h type1446_h = Type1419_p.Method14075_A(Type870_c.Method6855_b("Tutup Toko"), BtnStyle.Cream, 28, delegate
		{
			Method16916_a("tutup");
		});
		type1446_h.Name = "OtClose";
		hBoxContainer2.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
		bool flag2 = field16421_A.Any((Type1330_c type1330_c) => type1330_c.Can && type1330_c.Id != "kasir");
		HBoxContainer hBoxContainer3 = ((shouldOfferNight && flag2) ? Type1419_p.Method14077_A(14) : hBoxContainer2);
		if (hBoxContainer3 != hBoxContainer2)
		{
			hBoxContainer3.Alignment = BoxContainer.AlignmentMode.End;
			hBoxContainer3.Name = "OtRow2";
		}
		if (shouldOfferNight)
		{
			Type1446_h type1446_h2 = Type1419_p.Method14075_A(Type870_c.Method6855_b("Naik ke Atas"), BtnStyle.Cream, 28, delegate
			{
				Method16916_a("naik");
			});
			type1446_h2.Name = "OtUp";
			type1446_h2.field14069_A = "ui_confirm";
			hBoxContainer2.AddChild(type1446_h2, forceReadableName: false, InternalMode.Disabled);
		}
		if (flag2)
		{
			field16424_A = Type1419_p.Method14075_A(Type870_c.Method6855_b("Saya pulang, mereka lembur"), BtnStyle.Cream, 28, delegate
			{
				Method16916_a("pulang");
			});
			field16424_A.Name = "OtHome";
			hBoxContainer3.AddChild(field16424_A, forceReadableName: false, InternalMode.Disabled);
		}
		Type1446_h type1446_h3 = Type1419_p.Method14075_A(Type870_c.Method6855_b("Lembur"), BtnStyle.Yellow, 28, delegate
		{
			Method16916_a("lembur");
		});
		type1446_h3.Name = "OtGo";
		type1446_h3.field14069_A = "ui_confirm";
		hBoxContainer3.AddChild(type1446_h3, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		if (hBoxContainer3 != hBoxContainer2)
		{
			P_0.AddChild(hBoxContainer3, forceReadableName: false, InternalMode.Disabled);
		}
		Method16912_a();
	}

	private void Method16912_a()
	{
		Type1218_G sim = Type841_x.Sim;
		if (field16424_A != null)
		{
			field16424_A.Disabled = !TechTicked;
		}
		if (field16422_A == null || sim == null)
		{
			return;
		}
		foreach (Node child in field16422_A.GetChildren())
		{
			field16422_A.RemoveChild(child);
			child.QueueFree();
		}
		foreach (Type1330_c item in field16421_A)
		{
			field16422_A.AddChild(Method16913_A(item), forceReadableName: false, InternalMode.Disabled);
		}
		long num = field16421_A.Where((Type1330_c P_0) => field16420_A.Contains(P_0.Id)).Sum((Type1330_c P_0) => P_0.Rate);
		field16423_A.Text = ((num == 0L) ? Type870_c.Method6855_b("Tidak ada yang ikut: kamu lembur sendirian, tanpa upah lembur.") : (sim.OvertimeEstimates ? Type870_c.Method6859_A("Upah lembur {0} per jam, paling banyak {1} sampai {2}. Jam yang sudah dimulai dibayar penuh.", Type1077_y.Method10139_A(num), Type1077_y.Method10139_A(num * sim.OvertimeHoursLeft), Type1077_y.Method10143_A(1260f)) : Type870_c.Method6859_A("Upah lembur {0} per jam. Jam yang sudah dimulai dibayar penuh.", Type1077_y.Method10139_A(num))));
	}

	private Control Method16913_A(Type1330_c P_0)
	{
		bool flag = field16420_A.Contains(P_0.Id);
		Type2088_v type2088_v = new Type2088_v
		{
			field17398_A = 14,
			field17399_a = 10,
			field17400_B = 10,
			field17401_b = 4,
			field17406_B = true,
			field17408_A = "ui_click",
			field17396_A = (flag ? new Color("#EEF3D9") : Type1419_p.field13936_a),
			Name = "Ot_" + P_0.Id
		};
		if (flag)
		{
			type2088_v.Accent = Type1419_p.field13946_f;
		}
		type2088_v.Disabled = !P_0.Can;
		type2088_v.A(delegate
		{
			Method16915_A(P_0.Id);
		});
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(14);
		hBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
		type2088_v.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(new Type1472_V
		{
			field14189_A = (flag ? Type1472_V.Kind.Check : (P_0.Can ? Type1472_V.Kind.Person : Type1472_V.Kind.Home)),
			field14190_A = (flag ? Type1419_p.field13946_f : Type1419_p.field13940_c),
			field14191_A = 34f,
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		}, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(3);
		vBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
		vBoxContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(12);
		hBoxContainer2.MouseFilter = MouseFilterEnum.Ignore;
		hBoxContainer2.AddChild(Type1419_p.Method14071_A(P_0.Name, 28, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		Label label = Type1419_p.Method14071_A(Type870_c.Method6859_A("{0}  ·  {1} / jam", Type870_c.Method6855_b(P_0.Role), Type1077_y.Method10139_A(P_0.Rate)), 19, Type1419_p.field13940_c, true, HorizontalAlignment.Left);
		label.ClipText = true;
		label.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		label.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		hBoxContainer2.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		PanelContainer panelContainer = ((!P_0.Can) ? Type2049_R.Method17855_A(Type870_c.Method6855_b("MENOLAK"), Type1419_p.field13947_G, Type1419_p.field13955_K, 16) : (flag ? Type2049_R.Method17855_A(Type870_c.Method6855_b("IKUT LEMBUR"), Type1419_p.field13946_f, Type1419_p.field13955_K, 16, Type1472_V.Kind.Check) : Type2049_R.Method17855_A(Type870_c.Method6855_b("PULANG"), Type1419_p.field13951_I, Type1419_p.field13956_k, 16, Type1472_V.Kind.Home)));
		panelContainer.MouseFilter = MouseFilterEnum.Ignore;
		hBoxContainer2.AddChild(panelContainer, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		Label label2 = Type1419_p.Method14073_A(P_0.Note ?? "", 21, P_0.Can ? Type1419_p.field13940_c : Type1419_p.field13948_g);
		label2.MouseFilter = MouseFilterEnum.Ignore;
		label2.CustomMinimumSize = new Vector2(300f, 0f);
		vBoxContainer.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		return type2088_v;
	}

	private static Control Method16914_A(Type1472_V.Kind P_0, string P_1, Color P_2)
	{
		PanelContainer obj = new PanelContainer
		{
			MouseFilter = MouseFilterEnum.Ignore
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
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		}, forceReadableName: false, InternalMode.Disabled);
		Label label = Type1419_p.Method14073_A(P_1, 21, Type1419_p.field13939_C);
		label.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		label.CustomMinimumSize = new Vector2(300f, 0f);
		hBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		obj.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		return obj;
	}

	private void Method16915_A(string P_0)
	{
		if (!base.IsClosing)
		{
			if (!field16420_A.Remove(P_0))
			{
				field16420_A.Add(P_0);
			}
			Method16912_a();
		}
	}

	private void Method16916_a(string P_0)
	{
		if (base.IsClosing)
		{
			return;
		}
		Type1218_G sim = Type841_x.Sim;
		if (P_0 == "pulang" && !TechTicked)
		{
			return;
		}
		Method14116_C();
		if (sim != null && (!(P_0 == "naik") || !ShopHud.Method17676_i()) && (!(P_0 == "lembur") || !sim.Method12283_A(field16420_A)))
		{
			if (P_0 == "pulang")
			{
				sim.Method12283_A(field16420_A, true);
			}
			Type841_x.Root?.Method6482_E();
		}
	}

	public bool Method16917_B(string P_0)
	{
		Type2088_v type2088_v = this.Method10164_A<Type2088_v>().FirstOrDefault((Type2088_v type2088_v2) => type2088_v2.Name == (StringName)("Ot_" + P_0) && !type2088_v2.IsQueuedForDeletion());
		if (type2088_v == null || type2088_v.Disabled)
		{
			return false;
		}
		type2088_v.Method18037_A();
		return true;
	}

	public bool Method16918_b(string P_0)
	{
		return field16420_A.Contains(P_0);
	}

	public void Method16919_C(string P_0)
	{
		Method16916_a(P_0);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(8)
		{
			new MethodInfo(Type1911_A.field16425_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null),
			new MethodInfo(Type1911_A.field16426_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1911_A.field16427_B, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "icon", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "color", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1911_A.field16428_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1911_A.field16429_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "what", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1911_A.field16430_c, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1911_A.field16431_D, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1911_A.field16432_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "what", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1911_A.field16425_A && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1911_A.field16426_a && P_1.Count == 0)
		{
			Method16912_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1911_A.field16427_B && P_1.Count == 3)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method16914_A(VariantUtils.ConvertTo<Type1472_V.Kind>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]), VariantUtils.ConvertTo<Color>(in P_1[2])));
			return true;
		}
		if (method == Type1911_A.field16428_b && P_1.Count == 1)
		{
			Method16915_A(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1911_A.field16429_C && P_1.Count == 1)
		{
			Method16916_a(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1911_A.field16430_c && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method16917_B(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type1911_A.field16431_D && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method16918_b(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type1911_A.field16432_d && P_1.Count == 1)
		{
			Method16919_C(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method16922_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1911_A.field16427_B && P_1.Count == 3)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method16914_A(VariantUtils.ConvertTo<Type1472_V.Kind>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]), VariantUtils.ConvertTo<Color>(in P_1[2])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1911_A.field16425_A)
		{
			return true;
		}
		if (method == Type1911_A.field16426_a)
		{
			return true;
		}
		if (method == Type1911_A.field16427_B)
		{
			return true;
		}
		if (method == Type1911_A.field16428_b)
		{
			return true;
		}
		if (method == Type1911_A.field16429_C)
		{
			return true;
		}
		if (method == Type1911_A.field16430_c)
		{
			return true;
		}
		if (method == Type1911_A.field16431_D)
		{
			return true;
		}
		if (method == Type1911_A.field16432_d)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1912_a.field16434_a)
		{
			field16422_A = VariantUtils.ConvertTo<VBoxContainer>(in value);
			return true;
		}
		if (name == Type1912_a.field16435_B)
		{
			field16423_A = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1912_a.field16436_b)
		{
			field16424_A = VariantUtils.ConvertTo<Type1446_h>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1912_a.field16433_A)
		{
			value = VariantUtils.CreateFrom<bool>(TechTicked);
			return true;
		}
		if (name == Type1912_a.field16434_a)
		{
			value = VariantUtils.CreateFrom(in field16422_A);
			return true;
		}
		if (name == Type1912_a.field16435_B)
		{
			value = VariantUtils.CreateFrom(in field16423_A);
			return true;
		}
		if (name == Type1912_a.field16436_b)
		{
			value = VariantUtils.CreateFrom(in field16424_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type1912_a.field16434_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1912_a.field16435_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1912_a.field16436_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1912_a.field16433_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1912_a.field16434_a, Variant.From(in field16422_A));
		P_0.AddProperty(Type1912_a.field16435_B, Variant.From(in field16423_A));
		P_0.AddProperty(Type1912_a.field16436_b, Variant.From(in field16424_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1912_a.field16434_a, out var value))
		{
			field16422_A = value.As<VBoxContainer>();
		}
		if (P_0.TryGetProperty(Type1912_a.field16435_B, out var value2))
		{
			field16423_A = value2.As<Label>();
		}
		if (P_0.TryGetProperty(Type1912_a.field16436_b, out var value3))
		{
			field16424_A = value3.As<Type1446_h>();
		}
	}

	[CompilerGenerated]
	private void Method16929_B()
	{
		Method16916_a("tutup");
	}

	[CompilerGenerated]
	private void Method16930_b()
	{
		Method16916_a("naik");
	}

	[CompilerGenerated]
	private void Method16931_C()
	{
		Method16916_a("pulang");
	}

	[CompilerGenerated]
	private void Method16932_c()
	{
		Method16916_a("lembur");
	}

	[CompilerGenerated]
	private bool Method16933_a(Type1330_c P_0)
	{
		return field16420_A.Contains(P_0.Id);
	}
}
