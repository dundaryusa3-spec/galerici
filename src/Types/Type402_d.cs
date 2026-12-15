using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_A;
using Recovered_B;
using Recovered_C;
using Recovered_a;
using Recovered_b;
using Recovered_c;
using Recovered_f;
using Recovered_k;
using ServisJaya;

namespace Recovered_o;

[Type730_o(StepKind.PcTest)]
public class Type402_d : Type426_N
{
	public class Type403_A : Type427_A
	{
		public static readonly StringName field3383_A = "C";

		public static readonly StringName field3384_a = "Esc";

		public static readonly StringName field3385_B = "Tag";

		public static readonly StringName field3386_b = "Begin";

		public static readonly StringName field3387_C = "PowerOn";

		public static readonly StringName field3388_c = "Tick";

		public static readonly StringName field3389_D = "Finish";

		public static readonly StringName field3390_d = "ApplyCompleted";

		public static readonly StringName field3391_E = "End";
	}

	public class Type404_a : Type428_a
	{
		public static readonly StringName field3392_A = "PoweredOn";

		public static readonly StringName field3393_a = "Fit";

		public static readonly StringName field3394_B = "DoneButton";

		public static readonly StringName field3395_b = "Monitor";

		public static readonly StringName field3396_C = "ButtonPos";

		public static readonly StringName field3397_c = "_monitor";

		public static readonly StringName field3398_D = "_done";

		public static readonly StringName field3399_d = "_on";

		public static readonly StringName field3400_E = "_wasDown";

		public static readonly StringName field3401_e = "_fail";

		public static readonly StringName field3402_F = "_prompted";

		public static readonly StringName field3403_f = "_t";

		public static readonly StringName field3404_G = "_fit";

		public static readonly StringName field3405_g = "_spin";

		public static readonly StringName field3406_H = "_shown";

		public static readonly StringName field3407_h = "_button";
	}

	public class Type405_B : Type429_B
	{
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct Type407_C
	{
		public Type402_d field3419_A;

		public float field3420_A;
	}

	private Type408_B field3364_A;

	private Type1446_h field3365_A;

	private bool field3366_A;

	private bool field3367_a;

	private bool field3368_B;

	private bool field3369_b;

	private float field3370_A;

	private float field3371_a;

	private float field3372_B;

	private readonly List<(float At, string Bb, string Plain, bool Big)> field3373_A = new List<(float, string, string, bool)>();

	private int field3374_A;

	private readonly List<Node3D> field3375_A = new List<Node3D>();

	private Node3D field3376_A;

	private static readonly Color field3377_A = new Color("#9FE8B0");

	private static readonly Color field3378_a = new Color("#6C8F7A");

	private static readonly Color field3379_B = new Color("#F2C55A");

	private static readonly Color field3380_b = new Color("#FF7C6B");

	private static readonly Color field3381_C = new Color("#D6E9DC");

	private const string field3382_A = "servis@kolabtech:~$";

	public bool PoweredOn => field3366_A;

	public float Fit => field3371_a;

	public Type1446_h DoneButton => field3365_A;

	public Type408_B Monitor => field3364_A;

	public Vector3 ButtonPos
	{
		get
		{
			if (field3376_A == null)
			{
				return Method3146_B("PowerButton");
			}
			return base.Ctx.Method644_a(field3376_A);
		}
	}

	public IEnumerable<string> Shown => from s in field3373_A.Take(field3374_A)
		select s.Plain;

	private static string Method2999_A(string P_0, Color P_1)
	{
		return $"[color=#{P_1.ToHtml(includeAlpha: false)}]{P_0}[/color]";
	}

	private static string Method3000_a(string P_0)
	{
		return (P_0 ?? "").Replace("[", "[lb]");
	}

	private static string Method3001_a(string P_0, Color P_1)
	{
		return Method2999_A("[lb]", field3378_a) + Method2999_A(P_0, P_1) + Method2999_A("]", field3378_a);
	}

	public override void Virtual_A()
	{
		base.Ctx.Hud.Method929_B(false);
		base.Ctx.Hud.Method928_a(false);
		base.Ctx.Hands.Right.Method771_A();
		field3376_A = Method3139_a("PowerButton");
		base.Ctx.Hands.Right.Method772_A(HandPose.Point);
		base.Ctx.Hands.Right.Method800_a(Mathf.Max(0.016f, base.Ctx.Method628_a(ButtonPos).Y + 0.006f));
		string[] array = new string[4] { "CoolerFan", "CaseFan_0", "GpuFan_0", "GpuFan_1" };
		foreach (string text in array)
		{
			Node3D node3D = Method3139_a(text);
			if (node3D != null && node3D.IsVisibleInTree())
			{
				field3375_A.Add(node3D);
			}
		}
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(8);
		vBoxContainer.Name = "PcMonitorColumn";
		field3364_A = new Type408_B();
		vBoxContainer.AddChild(field3364_A, forceReadableName: false, InternalMode.Disabled);
		field3365_A = Type1419_p.Method14075_A(Type870_c.Method6855_b("Selesai Tes"), BtnStyle.Yellow, 22, Method3005_C);
		field3365_A.Name = "PcTestDone";
		field3365_A.Visible = false;
		vBoxContainer.AddChild(field3365_A, forceReadableName: false, InternalMode.Disabled);
		base.Ctx.Hud.Method896_A(HudSlot.Right, vBoxContainer);
		if (field3376_A != null)
		{
			base.Ctx.Method647_A(field3376_A, true);
			base.Ctx.Method650_A(base.Ctx.Method644_a(field3376_A), 0.012f, Type1419_p.field13943_E);
		}
		base.Ctx.Hud.Method919_C(Type870_c.Method6859_A("{0} di panel depan casing. Tes dilakukan sebelum panel samping ditutup: kalau ada yang salah, masih gampang dibetulkan.", BenchHud.Method874_A(Type870_c.Method6855_b("Klik tombol power"), Type1419_p.field13943_E)));
		base.Ctx.Hud.Method918_b(Type870_c.Method6855_b("Daya: mati"));
	}

	private void Method3003_b()
	{
		Type407_C type407_C = default(Type407_C);
		type407_C.field3419_A = this;
		field3366_A = true;
		field3370_A = 0f;
		base.Ctx.Method648_A();
		Type424_C.Method3129_A(base.Rig, true);
		base.Ctx.Method663_A("multimeter_beep", -4f);
		base.Ctx.Hud.Method918_b(Type870_c.Method6855_b("Daya: menyala"));
		field3364_A.Method3046_a();
		IReadOnlyDictionary<string, string> build = base.Build;
		List<Type1128_n> source = Type1133_o.Method10902_A(build);
		Type1128_n type1128_n = source.FirstOrDefault((Type1128_n P_0) => P_0.field11664_A == PcSeverity.Block);
		type407_C.field3420_A = 0.45f;
		Method3020_A("NUSATRON BIOS 2.4", 0.3f, ref type407_C);
		if (type1128_n != null)
		{
			field3368_B = true;
			Method3020_A(Type870_c.Method6855_b("Kipas berputar ..."), 1.1f, ref type407_C);
			string text = ((type1128_n.field11663_A == "display") ? Type870_c.Method6855_b("Tidak ada gambar.") : Type870_c.Method6855_b("Komputer mati sendiri."));
			Method3019_A(Method3001_a("FAIL", field3380_b) + " " + Method2999_A(text, field3380_b), text, true, 0.34f, ref type407_C);
			return;
		}
		Type1151_q type1151_q = build.Method10881_A(PcSlot.Mobo);
		Type1151_q type1151_q2 = build.Method10881_A(PcSlot.Cpu);
		Type1151_q type1151_q3 = build.Method10881_A(PcSlot.Ram);
		Type1151_q type1151_q4 = build.Method10881_A(PcSlot.Gpu);
		Type1151_q type1151_q5 = build.Method10881_A(PcSlot.Psu);
		Method3019_A(Method2999_A("POST ... OK", field3377_A), "POST ... OK", true, 0.5f, ref type407_C);
		Method3021_A(Type870_c.Method6861_a("tes", "Papan"), type1151_q?.Full, false, ref type407_C);
		Method3021_A("CPU", type1151_q2?.Full + (source.Any((Type1128_n P_0) => P_0.field11663_A == "vrm") ? Type870_c.Method6855_b(" (dipangkas: VRM lemah)") : (source.Any((Type1128_n P_0) => P_0.field11663_A == "hot") ? Type870_c.Method6855_b(" (kepanasan)") : "")), source.Any(delegate(Type1128_n P_0)
		{
			string field11663_A = P_0.field11663_A;
			return (field11663_A == "vrm" || field11663_A == "hot") ? true : false;
		}), ref type407_C);
		Method3021_A("RAM", $"{type1151_q3?.Gb} GB {type1151_q3?.RamType} @ {Math.Min(type1151_q3?.Speed ?? 0, type1151_q?.RamMaxSpeed ?? 0)} MHz" + ((type1151_q3 != null && type1151_q3.Sticks == 1) ? " (single channel)" : ""), source.Any(delegate(Type1128_n P_0)
		{
			string field11663_A = P_0.field11663_A;
			return (field11663_A == "ramspeed" || field11663_A == "single") ? true : false;
		}), ref type407_C);
		Method3021_A("Disk", string.Join(" + ", from P_0 in build.Method10885_B()
			select ((P_0.Gb >= 1000) ? (P_0.Gb / 1000 + " TB ") : (P_0.Gb + " GB ")) + P_0.Kind), source.Any((Type1128_n P_0) => P_0.field11663_A == "hdd"), ref type407_C);
		Method3021_A(Type870_c.Method6861_a("tes", "Grafis"), (type1151_q4 != null) ? type1151_q4.Full : Type870_c.Method6859_A("bawaan CPU (skor {0})", type1151_q2?.Igpu), false, ref type407_C);
		Method3021_A(Type870_c.Method6861_a("tes", "Daya"), Type870_c.Method6859_A("{0} W dari {1} W", build.Method10887_C(), type1151_q5?.Delivers), source.Any(delegate(Type1128_n P_0)
		{
			string field11663_A = P_0.field11663_A;
			return (field11663_A == "headroom" || field11663_A == "abal") ? true : false;
		}), ref type407_C);
		Method3020_A(Type870_c.Method6855_b("Memuat sistem ... selesai"), 0.5f, ref type407_C);
		List<Type1156_r> list = base.Ctx.Ticket.Pc.NeedDefs.ToList();
		foreach (Type1156_r item in list)
		{
			Type1138_P type1138_P = Type1139_p.Method10922_A(build, item);
			string text2 = Type870_c.Method6855_b(item.Name);
			Method3022_a(Type870_c.Method6859_A("uji {0}", text2.ToLowerInvariant()), 0.75f, ref type407_C);
			Color color = ((type1138_P.field11688_a == 2) ? field3377_A : ((type1138_P.field11688_a == 1) ? field3379_B : field3380_b));
			Method3019_A(Method2999_A(Method3000_a(text2) + ": ", field3381_C) + Method2999_A(Method3000_a(type1138_P.field11690_A), color), text2 + ": " + type1138_P.field11690_A, true, 0.45f, ref type407_C);
			if (type1138_P.field11691_a != null)
			{
				Method3019_A(Method2999_A("  " + Method3000_a(type1138_P.field11691_a), field3379_B), type1138_P.field11691_a, false, 0.45f, ref type407_C);
			}
		}
		List<Type1128_n> list2 = source.Where((Type1128_n P_0) => P_0.field11664_A == PcSeverity.Warn).ToList();
		if (list2.Count > 0)
		{
			Method3022_a(Type870_c.Method6861_a("tes", "catatan"), 0.4f, ref type407_C);
			foreach (Type1128_n item2 in list2.Take(3))
			{
				Method3019_A(Method3001_a("WARN", field3379_B) + " " + Method2999_A(Method3000_a(item2.field11668_B), field3379_B), item2.field11668_B, false, 0.4f, ref type407_C);
			}
		}
		field3371_a = Type1139_p.Method10923_A(build, list);
		string text3 = ((list.Count > 0) ? Type870_c.Method6859_A("Sesuai pesanan: {0}", Type1077_y.Method10146_B(field3371_a)) : Type870_c.Method6859_A("Rakitan sehat: {0}", Type1077_y.Method10146_B(field3371_a)));
		Method3019_A(Method2999_A(text3, (field3371_a >= 0.9f) ? field3377_A : ((field3371_a >= 0.6f) ? field3379_B : field3380_b)), text3, true, 0.3f, ref type407_C);
	}

	public override void Virtual_A(double P_0)
	{
		if (base.Blocked)
		{
			return;
		}
		float num = (float)P_0;
		bool mouseDown = base.Ctx.MouseDown;
		bool flag = mouseDown && !field3367_a;
		field3367_a = mouseDown;
		if (!field3366_A)
		{
			if (flag && base.Ctx.Method639_b(ButtonPos) < 80f * (Type976_p.IsMobile ? 1.7f : 1f))
			{
				base.Ctx.Hands.Right.Method804_B();
				if (Type976_p.IsMobile)
				{
					Input.VibrateHandheld(15);
				}
				Method3003_b();
			}
			return;
		}
		field3370_A += num;
		bool flag2 = !field3368_B || field3370_A < 1.5f;
		field3372_B = Mathf.MoveToward(field3372_B, flag2 ? 26f : 0f, num * (flag2 ? 30f : 22f));
		foreach (Node3D item3 in field3375_A)
		{
			item3.RotateObjectLocal(Vector3.Up, field3372_B * num);
		}
		while (field3374_A < field3373_A.Count && field3373_A[field3374_A].At <= field3370_A)
		{
			(float At, string Bb, string Plain, bool Big) tuple = field3373_A[field3374_A++];
			string item = tuple.Bb;
			bool item2 = tuple.Big;
			field3364_A.Method3048_A(item, item2);
			base.Ctx.Method663_A(item2 ? "multimeter_beep" : "ui_hover", item2 ? (-14) : (-18), item2 ? 1.3f : 1.6f);
		}
		if (field3374_A < field3373_A.Count)
		{
			return;
		}
		if (field3368_B)
		{
			if (field3370_A > 2.4f && !base.Blocked)
			{
				Type424_C.Method3129_A(base.Rig, false);
				base.Ctx.Hud.Method918_b(Type870_c.Method6855_b("Daya: mati"));
				field3364_A.Method3047_B();
				Method3159_A("Test", ButtonPos);
			}
			return;
		}
		if (!field3369_b)
		{
			field3369_b = true;
			field3364_A.Method3048_A(Method2999_A("servis@kolabtech:~$", field3377_A) + " ", false, true);
		}
		if (!field3365_A.Visible)
		{
			field3365_A.Visible = true;
			base.Ctx.Hud.Method919_C(Type870_c.Method6859_A("Baca hasilnya, lalu tekan {0}. Angka ini menentukan puas tidaknya pelanggan lebih dari rapinya rakitan.", BenchHud.Method874_A(Type870_c.Method6855_b("Selesai Tes"), Type1419_p.field13943_E)));
		}
	}

	private void Method3005_C()
	{
		if (!base.Finished && field3366_A && !field3368_B)
		{
			Type841_x.Sim?.Method12090_A(base.Ctx.Ticket, field3371_a);
			base.Ctx.Method656_A((!(field3371_a >= 0.9f)) ? ((field3371_a >= 0.6f) ? Hit.Good : Hit.Miss) : Hit.Perfect, ButtonPos, (field3371_a >= 0.9f) ? Type870_c.Method6855_b("MENYALA!") : ((field3371_a >= 0.6f) ? Type870_c.Method6855_b("MENYALA") : Type870_c.Method6855_b("KURANG KUAT")));
			Method5656_A(field3371_a);
		}
	}

	public override void Virtual_B()
	{
		base.Virtual_B();
		Type1316_w type1316_w = base.Ctx.Ticket?.Pc;
		if (type1316_w != null && type1316_w.Fit < 0f)
		{
			Type841_x.Sim?.Method12090_A(base.Ctx.Ticket, Type1139_p.Method10923_A(type1316_w.Parts, type1316_w.NeedDefs));
		}
	}

	public override void Virtual_a()
	{
		base.Ctx.Hands.Right.field897_A = 0.016f;
		if (!base.Finished)
		{
			Type424_C.Method3129_A(base.Rig, false);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(9)
		{
			new MethodInfo(Type403_A.field3383_A, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "color", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type403_A.field3384_a, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type403_A.field3385_B, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "word", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "color", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type403_A.field3386_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type403_A.field3387_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type403_A.field3388_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type403_A.field3389_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type403_A.field3390_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type403_A.field3391_E, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type403_A.field3383_A && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method2999_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<Color>(in P_1[1])));
			return true;
		}
		if (method == Type403_A.field3384_a && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method3000_a(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type403_A.field3385_B && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method3001_a(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<Color>(in P_1[1])));
			return true;
		}
		if (method == Type403_A.field3386_b && P_1.Count == 0)
		{
			Virtual_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type403_A.field3387_C && P_1.Count == 0)
		{
			Method3003_b();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type403_A.field3388_c && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type403_A.field3389_D && P_1.Count == 0)
		{
			Method3005_C();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type403_A.field3390_d && P_1.Count == 0)
		{
			Virtual_B();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type403_A.field3391_E && P_1.Count == 0)
		{
			Virtual_a();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method3010_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type403_A.field3383_A && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method2999_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<Color>(in P_1[1])));
			return true;
		}
		if (method == Type403_A.field3384_a && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method3000_a(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type403_A.field3385_B && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method3001_a(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<Color>(in P_1[1])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type403_A.field3383_A)
		{
			return true;
		}
		if (method == Type403_A.field3384_a)
		{
			return true;
		}
		if (method == Type403_A.field3385_B)
		{
			return true;
		}
		if (method == Type403_A.field3386_b)
		{
			return true;
		}
		if (method == Type403_A.field3387_C)
		{
			return true;
		}
		if (method == Type403_A.field3388_c)
		{
			return true;
		}
		if (method == Type403_A.field3389_D)
		{
			return true;
		}
		if (method == Type403_A.field3390_d)
		{
			return true;
		}
		if (method == Type403_A.field3391_E)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type404_a.field3397_c)
		{
			field3364_A = VariantUtils.ConvertTo<Type408_B>(in value);
			return true;
		}
		if (name == Type404_a.field3398_D)
		{
			field3365_A = VariantUtils.ConvertTo<Type1446_h>(in value);
			return true;
		}
		if (name == Type404_a.field3399_d)
		{
			field3366_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type404_a.field3400_E)
		{
			field3367_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type404_a.field3401_e)
		{
			field3368_B = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type404_a.field3402_F)
		{
			field3369_b = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type404_a.field3403_f)
		{
			field3370_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type404_a.field3404_G)
		{
			field3371_a = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type404_a.field3405_g)
		{
			field3372_B = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type404_a.field3406_H)
		{
			field3374_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type404_a.field3407_h)
		{
			field3376_A = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type404_a.field3392_A)
		{
			value = VariantUtils.CreateFrom<bool>(PoweredOn);
			return true;
		}
		if (name == Type404_a.field3393_a)
		{
			value = VariantUtils.CreateFrom<float>(Fit);
			return true;
		}
		if (name == Type404_a.field3394_B)
		{
			value = VariantUtils.CreateFrom<Type1446_h>(DoneButton);
			return true;
		}
		if (name == Type404_a.field3395_b)
		{
			value = VariantUtils.CreateFrom<Type408_B>(Monitor);
			return true;
		}
		if (name == Type404_a.field3396_C)
		{
			value = VariantUtils.CreateFrom<Vector3>(ButtonPos);
			return true;
		}
		if (name == Type404_a.field3397_c)
		{
			value = VariantUtils.CreateFrom(in field3364_A);
			return true;
		}
		if (name == Type404_a.field3398_D)
		{
			value = VariantUtils.CreateFrom(in field3365_A);
			return true;
		}
		if (name == Type404_a.field3399_d)
		{
			value = VariantUtils.CreateFrom(in field3366_A);
			return true;
		}
		if (name == Type404_a.field3400_E)
		{
			value = VariantUtils.CreateFrom(in field3367_a);
			return true;
		}
		if (name == Type404_a.field3401_e)
		{
			value = VariantUtils.CreateFrom(in field3368_B);
			return true;
		}
		if (name == Type404_a.field3402_F)
		{
			value = VariantUtils.CreateFrom(in field3369_b);
			return true;
		}
		if (name == Type404_a.field3403_f)
		{
			value = VariantUtils.CreateFrom(in field3370_A);
			return true;
		}
		if (name == Type404_a.field3404_G)
		{
			value = VariantUtils.CreateFrom(in field3371_a);
			return true;
		}
		if (name == Type404_a.field3405_g)
		{
			value = VariantUtils.CreateFrom(in field3372_B);
			return true;
		}
		if (name == Type404_a.field3406_H)
		{
			value = VariantUtils.CreateFrom(in field3374_A);
			return true;
		}
		if (name == Type404_a.field3407_h)
		{
			value = VariantUtils.CreateFrom(in field3376_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type404_a.field3397_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type404_a.field3398_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type404_a.field3399_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type404_a.field3400_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type404_a.field3401_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type404_a.field3402_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type404_a.field3403_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type404_a.field3404_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type404_a.field3405_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type404_a.field3406_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type404_a.field3407_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type404_a.field3392_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type404_a.field3393_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type404_a.field3394_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type404_a.field3395_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type404_a.field3396_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type404_a.field3397_c, Variant.From(in field3364_A));
		P_0.AddProperty(Type404_a.field3398_D, Variant.From(in field3365_A));
		P_0.AddProperty(Type404_a.field3399_d, Variant.From(in field3366_A));
		P_0.AddProperty(Type404_a.field3400_E, Variant.From(in field3367_a));
		P_0.AddProperty(Type404_a.field3401_e, Variant.From(in field3368_B));
		P_0.AddProperty(Type404_a.field3402_F, Variant.From(in field3369_b));
		P_0.AddProperty(Type404_a.field3403_f, Variant.From(in field3370_A));
		P_0.AddProperty(Type404_a.field3404_G, Variant.From(in field3371_a));
		P_0.AddProperty(Type404_a.field3405_g, Variant.From(in field3372_B));
		P_0.AddProperty(Type404_a.field3406_H, Variant.From(in field3374_A));
		P_0.AddProperty(Type404_a.field3407_h, Variant.From(in field3376_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type404_a.field3397_c, out var value))
		{
			field3364_A = value.As<Type408_B>();
		}
		if (P_0.TryGetProperty(Type404_a.field3398_D, out var value2))
		{
			field3365_A = value2.As<Type1446_h>();
		}
		if (P_0.TryGetProperty(Type404_a.field3399_d, out var value3))
		{
			field3366_A = value3.As<bool>();
		}
		if (P_0.TryGetProperty(Type404_a.field3400_E, out var value4))
		{
			field3367_a = value4.As<bool>();
		}
		if (P_0.TryGetProperty(Type404_a.field3401_e, out var value5))
		{
			field3368_B = value5.As<bool>();
		}
		if (P_0.TryGetProperty(Type404_a.field3402_F, out var value6))
		{
			field3369_b = value6.As<bool>();
		}
		if (P_0.TryGetProperty(Type404_a.field3403_f, out var value7))
		{
			field3370_A = value7.As<float>();
		}
		if (P_0.TryGetProperty(Type404_a.field3404_G, out var value8))
		{
			field3371_a = value8.As<float>();
		}
		if (P_0.TryGetProperty(Type404_a.field3405_g, out var value9))
		{
			field3372_B = value9.As<float>();
		}
		if (P_0.TryGetProperty(Type404_a.field3406_H, out var value10))
		{
			field3374_A = value10.As<int>();
		}
		if (P_0.TryGetProperty(Type404_a.field3407_h, out var value11))
		{
			field3376_A = value11.As<Node3D>();
		}
	}

	[CompilerGenerated]
	private void Method3019_A(string P_0, string P_1, bool P_2, float P_3, ref Type407_C P_4)
	{
		field3373_A.Add((P_4.field3420_A, P_0, P_1, P_2));
		P_4.field3420_A += P_3;
	}

	[CompilerGenerated]
	private void Method3020_A(string P_0, float P_1, ref Type407_C P_2)
	{
		Method3019_A(Method2999_A(Method3000_a(P_0), field3378_a), P_0, false, P_1, ref P_2);
	}

	[CompilerGenerated]
	private void Method3021_A(string P_0, string P_1, bool P_2, ref Type407_C P_3)
	{
		Method3019_A((P_2 ? Method3001_a("WARN", field3379_B) : Method3001_a(" OK ", field3377_A)) + " " + Method2999_A(P_0 + ":", field3378_a) + " " + Method2999_A(Method3000_a(P_1), P_2 ? field3379_B : field3381_C), P_0 + " " + P_1, false, 0.34f, ref P_3);
	}

	[CompilerGenerated]
	private void Method3022_a(string P_0, float P_1, ref Type407_C P_2)
	{
		Method3019_A(Method2999_A("servis@kolabtech:~$", field3377_A) + " " + Method2999_A(Method3000_a(P_0), field3381_C), "$ " + P_0, false, P_1, ref P_2);
	}
}
