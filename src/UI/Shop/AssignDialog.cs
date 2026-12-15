using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_A;
using Recovered_B;
using Recovered_C;
using Recovered_D;
using Recovered_a;
using Recovered_b;
using Recovered_c;
using Recovered_k;
using Recovered_l;
using Recovered_m;
using ServisJaya;

namespace Recovered_R;

[ScriptPath("res://src/UI/Shop/AssignDialog.cs")]
public class AssignDialog : Type2110_U
{
	public class Type1681_A : Type2111_A
	{
		public static readonly StringName field15109_A = "Span";

		public static readonly StringName field15110_a = "Build";

		public static readonly StringName field15111_B = "Banner";

		public static readonly StringName field15112_b = "Pick";

		public static readonly StringName field15113_C = "Choose";
	}

	public class Type1682_a : Type2112_a
	{
		public static readonly StringName field15114_A = "GuideRow";

		public static readonly StringName field15115_a = "_guided";

		public static readonly StringName field15116_B = "_strip";

		public static readonly StringName field15117_b = "_answerRow";

		public static readonly StringName field15118_C = "_builtAt";
	}

	public class Type1683_B : Type2113_B
	{
	}

	private readonly Type863_A field15103_A;

	private readonly Action<Type863_A> field15104_A;

	private bool field15105_A;

	private Type1689_d field15106_A;

	private Control field15107_A;

	private ulong field15108_A;

	public string GuideRow
	{
		get
		{
			if (!field15105_A || field15107_A == null || !GodotObject.IsInstanceValid(field15107_A))
			{
				return null;
			}
			return field15107_A.Name.ToString();
		}
	}

	public AssignDialog(Type863_A P_0, Action<Type863_A> P_1 = null)
	{
		field15103_A = P_0;
		field15104_A = P_1;
		field13976_A = 980f;
		field13975_B = true;
		field13979_A = "paper_rustle";
	}

	public static string Method15490_A(float P_0)
	{
		int num = Mathf.Max(5, Mathf.RoundToInt(P_0 / 5f) * 5);
		if (num >= 60)
		{
			if (num % 60 != 0)
			{
				return Type870_c.Method6859_A("± {0} jam {1} mnt", num / 60, num % 60);
			}
			return Type870_c.Method6859_A("± {0} jam", num / 60);
		}
		return Type870_c.Method6859_A("± {0} mnt", num);
	}

	protected override void Virtual_A(VBoxContainer P_0)
	{
		Type1218_G sim = Type841_x.Sim;
		Type863_A field15120_A = field15103_A;
		P_0.AddThemeConstantOverride("separation", 12);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(14);
		hBoxContainer.AddChild(new Type2063_s
		{
			field17311_A = Type1472_V.Kind.Person,
			field17310_A = 58f
		}, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(0);
		vBoxContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		vBoxContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		vBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("SIAPA YANG MENGERJAKAN?"), 38, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(10);
		Label label = Type1419_p.Method14071_A($"{Type1077_y.Method10145_A(field15120_A.No)}  ·  {Type870_c.Method6855_b(field15120_A.Device?.Name)} — {Type870_c.Method6855_b(field15120_A.Fault?.Name)}", 22, Type1419_p.field13940_c, true, HorizontalAlignment.Left);
		label.ClipText = true;
		label.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		hBoxContainer2.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer2.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Kesulitan"), 19, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer2.AddChild(new Type2079_u
		{
			field17368_a = (field15120_A.Fault?.Difficulty ?? 1),
			field17369_A = 17f
		}, forceReadableName: false, InternalMode.Disabled);
		bool flag = field15120_A.WaitInShop && Type2049_R.Method17843_A(field15120_A) != null;
		bool flag2 = Type2049_R.Method17844_a(field15120_A);
		hBoxContainer2.AddChild(field15120_A.Rush ? Type2049_R.Method17855_A(Type870_c.Method6859_A("KILAT s/d {0}", Type1077_y.Method10143_A(field15120_A.RushMinute)), Type1419_p.field13950_h, Type1419_p.field13955_K, 17, Type1472_V.Kind.Bolt) : (flag ? Type2049_R.Method17855_A(Type870_c.Method6855_b("DITUNGGU"), Type1419_p.field13947_G, Type1419_p.field13955_K, 17, Type1472_V.Kind.Person) : Type2049_R.Method17855_A(flag2 ? Type870_c.Method6859_A("Telat! {0}", Type2049_R.Method17845_B(field15120_A)) : Type2049_R.Method17845_B(field15120_A), flag2 ? Type1419_p.field13947_G : Type1419_p.field13951_I, flag2 ? Type1419_p.field13955_K : Type1419_p.field13956_k, 17, Type1472_V.Kind.Clock)), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		Type2122_x type2122_x = new Type2122_x();
		type2122_x.A(base.Method14116_C);
		hBoxContainer.AddChild(type2122_x, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		if (sim == null)
		{
			return;
		}
		bool flag3 = field15120_A.ByAssistant && field15120_A.State == TicketState.InRepair;
		bool flag4 = false;
		string field15121_A = null;
		if (Type1687_D.Pending && Type1687_D.Method15526_A(sim, field15120_A))
		{
			field15105_A = true;
			field13975_B = false;
			Type1218_G.Type1220_a type1220_a;
			bool flag5;
			Type1198_z type1198_z = Type1687_D.Method15528_A(sim, field15120_A, out type1220_a, out flag5);
			field15121_A = "Assign_" + (type1198_z?.Id ?? "boss");
			field15106_A = new Type1689_d(Type1687_D.Method15531_A(sim, field15120_A, type1198_z, type1220_a, flag5), false, 560f);
			field15106_A.A(delegate
			{
				Type1687_D.Method15535_A();
				field15105_A = false;
				field15106_A.Visible = false;
				field13975_B = true;
			});
			P_0.AddChild(field15106_A, forceReadableName: false, InternalMode.Disabled);
		}
		if (flag3)
		{
			P_0.AddChild(Method15492_A(Type1472_V.Kind.Warning, Type870_c.Method6859_A("{0} sedang mengerjakannya ({1}). Kalau dipindah ke orang lain, pekerjaannya diulang dari awal.", field15120_A.WorkerName, Type1077_y.Method10146_B(field15120_A.AssistProgress)), Type1419_p.field13950_h.Darkened(0.15f)), forceReadableName: false, InternalMode.Disabled);
		}
		else if (field15104_A != null)
		{
			if (sim.Method12236_a(field15120_A, out var text))
			{
				Type1446_h type1446_h = Type1419_p.Method14075_A((field15120_A.StepIndex > 0 || Type1106_j.Method10752_C(field15120_A)) ? Type870_c.Method6855_b("Lanjutkan sendiri sekarang") : Type870_c.Method6855_b("Kerjakan sendiri sekarang"), BtnStyle.Yellow, 26, delegate
				{
					Method14116_C();
					field15104_A(field15120_A);
				});
				type1446_h.field14069_A = "";
				type1446_h.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
				P_0.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
			}
			else if (text != null)
			{
				P_0.AddChild(Method15492_A(Type1472_V.Kind.Warning, text, Type1419_p.field13950_h.Darkened(0.15f)), forceReadableName: false, InternalMode.Disabled);
				flag4 = sim.OutageNow;
			}
		}
		if (sim.OutageNow && !flag4)
		{
			P_0.AddChild(Method15492_A(Type1472_V.Kind.Bolt, sim.BreakerTripped ? "Power cut." : Type870_c.Method6859_A("Listrik padam sampai {0}: teknisi baru bisa bekerja sesudahnya.", Type1077_y.Method10143_A(Type841_x.State.Conflict.OutageUntil)), Type1419_p.field13950_h.Darkened(0.15f)), forceReadableName: false, InternalMode.Disabled);
		}
		VBoxContainer vBoxContainer2 = Type1419_p.Method14078_a(10);
		P_0.AddChild(vBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		string text2 = sim.Method12385_u(field15120_A);
		string text3 = ((field15120_A.Rush && !flag3) ? Type870_c.Method6855_b("Servis kilat tidak diambil teknisi dengan sendirinya. Tunjuk orangnya, atau kerjakan sendiri.") : (flag3 ? Type870_c.Method6859_A("{0} meneruskan pekerjaannya.", field15120_A.WorkerName) : Type870_c.Method6855_b("Teknisi yang kosong dan sanggup mengambilnya sendiri. Kalau tidak ada yang sanggup, menunggu kamu.")));
		vBoxContainer2.AddChild(Method15494_A(null, Type870_c.Method6855_b("Otomatis"), null, text3, text2 == null, true, null), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer2.AddChild(Method15494_A("boss", Type870_c.Method6855_b("Saya"), null, Type870_c.Method6855_b("Khusus kamu. Teknisi tidak akan menyentuhnya."), text2 == "boss", true, null), forceReadableName: false, InternalMode.Disabled);
		foreach (Type1198_z hiredTech in sim.HiredTechs)
		{
			vBoxContainer2.AddChild(Method15493_A(sim, hiredTech, text2 == hiredTech.Id), forceReadableName: false, InternalMode.Disabled);
		}
		if (field15105_A)
		{
			field15107_A = vBoxContainer2.GetChildren().OfType<Control>().FirstOrDefault((Control control) => control.Name == (StringName)field15121_A);
			string field15122_a = Type1687_D.Click;
			field15108_A = Time.GetTicksMsec();
			AddChild(new Type295_x(new Type1688_B
			{
				Label = field15122_a,
				field15130_A = () => field15105_A && base.AcceptsKeys && Type1687_D.Pending && Time.GetTicksMsec() - field15108_A >= 320,
				field15131_A = () => Type1688_B.Method15547_A(field15107_A),
				field15132_A = (Rect2 rect) => (!(rect.Position.X >= Type1688_B.Method15548_A(field15122_a) + 8f)) ? Vector2.Up : Vector2.Left
			}), forceReadableName: false, InternalMode.Disabled);
		}
	}

	private static Control Method15492_A(Type1472_V.Kind P_0, string P_1, Color P_2)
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

	private Control Method15493_A(Type1218_G P_0, Type1198_z P_1, bool P_2)
	{
		Type863_A type863_A = field15103_A;
		Type1218_G.Type1220_a type1220_a = P_0.Method12396_b(P_1, type863_A);
		Type863_A type863_A2 = P_0.Method12382_i(P_1);
		List<Control> list = new List<Control>();
		string text;
		if (!type1220_a.Can)
		{
			text = type1220_a.Note;
		}
		else
		{
			bool flag = type863_A2 == type863_A;
			float num = (flag ? (type1220_a.Minutes * (1f - type863_A.AssistProgress)) : type1220_a.Minutes);
			text = Type870_c.Method6859_A("{0} kerja", Method15490_A(num));
			if (flag || (type863_A2 == null && !type1220_a.WaitsForParts))
			{
				float num2 = P_0.TechStartMinute + num;
				text = ((num2 > 1080f) ? Type870_c.Method6859_A("{0} kerja  ·  tidak selesai hari ini", Method15490_A(num)) : ((num2 > 1020f) ? Type870_c.Method6859_A("{0} kerja  ·  mungkin tidak selesai hari ini (toko tutup 17:00)", Method15490_A(num)) : Type870_c.Method6859_A("{0} kerja  ·  selesai sekitar {1}", Method15490_A(num), Type1077_y.Method10143_A(Mathf.Ceil(num2 / 5f) * 5f))));
			}
			list.Add(Type2049_R.Method17855_A(Type870_c.Method6859_A("Hasil {0}", Type870_c.Method6855_b(Type1207_C.Method11547_a(type1220_a.Quality)).TrimEnd('!')), Type2049_R.Method17849_B((type1220_a.Quality < 0.3f) ? 0f : type1220_a.Quality), Type1419_p.field13955_K, 16, Type1472_V.Kind.None, true));
			if (type1220_a.Specialist)
			{
				list.Add(Type2049_R.Method17855_A(Type870_c.Method6855_b("SPESIALIS"), Type1419_p.field13946_f, Type1419_p.field13955_K, 16, Type1472_V.Kind.Star));
			}
			if (type1220_a.Over > 0)
			{
				list.Add(Type2049_R.Method17855_A((type1220_a.Quality < 0.36f) ? Type870_c.Method6855_b("DI ATAS KEMAMPUAN: BISA GAGAL") : Type870_c.Method6855_b("DI ATAS KEMAMPUANNYA"), Type1419_p.field13947_G, Type1419_p.field13955_K, 16, Type1472_V.Kind.Warning));
			}
			if (P_0.Method12329_d(P_1) > 0 && !P_0.Method12330_E(P_1) && type1220_a.Quality - 0.01f - 0.06f >= 0.55f)
			{
				list.Add(Type2049_R.Method17855_A(Type870_c.Method6859_A("JAM TERBANG +{0}", (type1220_a.Over <= 0) ? 1 : 2), (type1220_a.Over > 0) ? Type1419_p.field13949_H : Type1419_p.field13951_I, Type1419_p.field13955_K, 16, Type1472_V.Kind.ArrowUp));
			}
			if (type1220_a.WaitsForParts)
			{
				list.Add(Type2049_R.Method17855_A(Type870_c.Method6855_b("MENUNGGU PART"), Type1419_p.field13950_h.Darkened(0.1f), Type1419_p.field13955_K, 16, Type1472_V.Kind.Box));
			}
		}
		string value = ((type863_A2 == null) ? Type870_c.Method6861_a("teknisi", "Kosong") : ((type863_A2 == type863_A) ? Type870_c.Method6859_A("Mengerjakan ini {0}", Type1077_y.Method10146_B(type863_A.AssistProgress)) : Type870_c.Method6859_A("Sibuk: {0} {1} {2}", Type1077_y.Method10145_A(type863_A2.No), Type870_c.Method6855_b(type863_A2.Device?.Short), Type1077_y.Method10146_B(type863_A2.AssistProgress))));
		if (P_0.Method12337_f(P_1))
		{
			value = Type870_c.Method6861_a("teknisi", "Kursus");
		}
		return Method15494_A(P_1.Id, P_1.Name, $"{Type870_c.Method6855_b(P_1.Role)}  ·  {Type870_c.Method6855_b(Type1200_a.Method11506_A(P_0.Method12321_c(P_1)).Name)}  ·  {value}", text, P_2, type1220_a.Can, list);
	}

	private Control Method15494_A(string P_0, string P_1, string P_2, string P_3, bool P_4, bool P_5, List<Control> P_6)
	{
		Type2088_v type2088_v = new Type2088_v
		{
			field17398_A = 14,
			field17399_a = 10,
			field17400_B = 10,
			field17401_b = 4,
			field17406_B = true,
			field17408_A = "ui_confirm",
			field17396_A = (P_4 ? new Color("#EEF3D9") : Type1419_p.field13936_a),
			Name = "Assign_" + (P_0 ?? "auto")
		};
		if (P_4)
		{
			type2088_v.Accent = Type1419_p.field13946_f;
		}
		type2088_v.Disabled = !P_5;
		type2088_v.A(delegate
		{
			Method15495_A(P_0);
		});
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(14);
		hBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
		type2088_v.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(new Type1472_V
		{
			field14189_A = (P_4 ? Type1472_V.Kind.Check : ((P_0 == null) ? Type1472_V.Kind.Gear : ((P_0 == "boss") ? Type1472_V.Kind.Home : Type1472_V.Kind.Wrench))),
			field14190_A = (P_4 ? Type1419_p.field13946_f : Type1419_p.field13940_c),
			field14191_A = 34f,
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		}, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(3);
		vBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
		vBoxContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(12);
		hBoxContainer2.MouseFilter = MouseFilterEnum.Ignore;
		hBoxContainer2.AddChild(Type1419_p.Method14071_A(P_1, 28, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		if (P_2 != null)
		{
			Label label = Type1419_p.Method14071_A(P_2, 19, Type1419_p.field13940_c, true, HorizontalAlignment.Left);
			label.ClipText = true;
			label.SizeFlagsHorizontal = SizeFlags.ExpandFill;
			label.SizeFlagsVertical = SizeFlags.ShrinkCenter;
			hBoxContainer2.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		}
		vBoxContainer.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		Label label2 = Type1419_p.Method14073_A(P_3 ?? "", 21, P_5 ? Type1419_p.field13940_c : Type1419_p.field13948_g);
		label2.MouseFilter = MouseFilterEnum.Ignore;
		label2.CustomMinimumSize = new Vector2(300f, 0f);
		vBoxContainer.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
		if (P_6 != null && P_6.Count > 0)
		{
			HFlowContainer hFlowContainer = new HFlowContainer
			{
				MouseFilter = MouseFilterEnum.Ignore
			};
			hFlowContainer.AddThemeConstantOverride("h_separation", 8);
			hFlowContainer.AddThemeConstantOverride("v_separation", 4);
			foreach (Control item in P_6)
			{
				item.MouseFilter = MouseFilterEnum.Ignore;
				hFlowContainer.AddChild(item, forceReadableName: false, InternalMode.Disabled);
			}
			vBoxContainer.AddChild(hFlowContainer, forceReadableName: false, InternalMode.Disabled);
		}
		hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		return type2088_v;
	}

	private void Method15495_A(string P_0)
	{
		if (!base.IsClosing)
		{
			Type1218_G sim = Type841_x.Sim;
			if (sim != null && !sim.Method12397_A(field15103_A, P_0))
			{
				Type814_X.Method6302_A(Type870_c.Method6855_b("Servisan ini tidak bisa dipindah sekarang."), ToastKind.Bad);
				Type841_x.Audio?.Method561_A("ui_error");
			}
			else if (sim != null && field15105_A)
			{
				Type1687_D.Method15534_B(field15103_A);
			}
			else
			{
				Type1687_D.Method15536_a();
			}
			Method14116_C();
		}
	}

	public bool Method15496_a(string P_0)
	{
		Type2088_v type2088_v = this.Method10164_A<Type2088_v>().FirstOrDefault((Type2088_v type2088_v2) => type2088_v2.Name == (StringName)("Assign_" + (P_0 ?? "auto")));
		if (type2088_v == null || type2088_v.Disabled)
		{
			return false;
		}
		type2088_v.Method18037_A();
		return true;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(5)
		{
			new MethodInfo(Type1681_A.field15109_A, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "minutes", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1681_A.field15110_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null),
			new MethodInfo(Type1681_A.field15111_B, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "icon", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "color", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1681_A.field15112_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "who", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1681_A.field15113_C, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "who", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1681_A.field15109_A && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method15490_A(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		if (method == Type1681_A.field15110_a && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1681_A.field15111_B && P_1.Count == 3)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method15492_A(VariantUtils.ConvertTo<Type1472_V.Kind>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]), VariantUtils.ConvertTo<Color>(in P_1[2])));
			return true;
		}
		if (method == Type1681_A.field15112_b && P_1.Count == 1)
		{
			Method15495_A(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1681_A.field15113_C && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method15496_a(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method15499_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1681_A.field15109_A && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method15490_A(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		if (method == Type1681_A.field15111_B && P_1.Count == 3)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method15492_A(VariantUtils.ConvertTo<Type1472_V.Kind>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]), VariantUtils.ConvertTo<Color>(in P_1[2])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1681_A.field15109_A)
		{
			return true;
		}
		if (method == Type1681_A.field15110_a)
		{
			return true;
		}
		if (method == Type1681_A.field15111_B)
		{
			return true;
		}
		if (method == Type1681_A.field15112_b)
		{
			return true;
		}
		if (method == Type1681_A.field15113_C)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1682_a.field15115_a)
		{
			field15105_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1682_a.field15116_B)
		{
			field15106_A = VariantUtils.ConvertTo<Type1689_d>(in value);
			return true;
		}
		if (name == Type1682_a.field15117_b)
		{
			field15107_A = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type1682_a.field15118_C)
		{
			field15108_A = VariantUtils.ConvertTo<ulong>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1682_a.field15114_A)
		{
			value = VariantUtils.CreateFrom<string>(GuideRow);
			return true;
		}
		if (name == Type1682_a.field15115_a)
		{
			value = VariantUtils.CreateFrom(in field15105_A);
			return true;
		}
		if (name == Type1682_a.field15116_B)
		{
			value = VariantUtils.CreateFrom(in field15106_A);
			return true;
		}
		if (name == Type1682_a.field15117_b)
		{
			value = VariantUtils.CreateFrom(in field15107_A);
			return true;
		}
		if (name == Type1682_a.field15118_C)
		{
			value = VariantUtils.CreateFrom(in field15108_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, Type1682_a.field15115_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1682_a.field15116_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1682_a.field15117_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1682_a.field15118_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1682_a.field15114_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1682_a.field15115_a, Variant.From(in field15105_A));
		P_0.AddProperty(Type1682_a.field15116_B, Variant.From(in field15106_A));
		P_0.AddProperty(Type1682_a.field15117_b, Variant.From(in field15107_A));
		P_0.AddProperty(Type1682_a.field15118_C, Variant.From(in field15108_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1682_a.field15115_a, out var value))
		{
			field15105_A = value.As<bool>();
		}
		if (P_0.TryGetProperty(Type1682_a.field15116_B, out var value2))
		{
			field15106_A = value2.As<Type1689_d>();
		}
		if (P_0.TryGetProperty(Type1682_a.field15117_b, out var value3))
		{
			field15107_A = value3.As<Control>();
		}
		if (P_0.TryGetProperty(Type1682_a.field15118_C, out var value4))
		{
			field15108_A = value4.As<ulong>();
		}
	}
}
