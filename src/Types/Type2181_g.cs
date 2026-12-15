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
using Recovered_d;
using Recovered_k;
using Recovered_r;
using ServisJaya;

namespace Recovered_N;

public class Type2181_g : Type2088_v
{
	public class Type2182_A : Type2089_A
	{
		public static readonly StringName field17768_A = "_Ready";

		public static readonly StringName field17769_a = "Picture";

		public static readonly StringName field17770_B = "Bullet";

		public static readonly StringName field17771_b = "Pct";

		public static readonly StringName field17772_C = "Refresh";
	}

	public class Type2183_a : Type2090_a
	{
		public static readonly StringName field17773_A = "PromoteButton";

		public static readonly StringName field17774_a = "CourseButton";

		public static readonly StringName field17775_B = "RulesButton";

		public static readonly StringName field17776_b = "KasirCourseButton";

		public static readonly StringName field17777_C = "HomeButton";

		public static readonly StringName field17778_c = "IsStaff";

		public static readonly StringName field17779_D = "StaffName";

		public static readonly StringName field17780_d = "StaffModel";

		public static readonly StringName field17781_E = "RoleTag";

		public static readonly StringName field17782_e = "Blurb";

		public static readonly StringName field17783_F = "_foot";

		public static readonly StringName field17784_f = "_list";
	}

	public class Type2184_B : Type2091_B
	{
	}


	public const float field17756_A = 496f;

	private static readonly Color field17757_A = new Color("#EEF3D9");

	private readonly Type1095_e field17758_A;

	private HBoxContainer field17759_A;

	private VBoxContainer field17760_A;

	[CompilerGenerated]
	private Type1446_h field17761_A;

	[CompilerGenerated]
	private Type1446_h field17762_a;

	[CompilerGenerated]
	private Type1446_h field17763_B;

	[CompilerGenerated]
	private Type1446_h field17764_b;

	[CompilerGenerated]
	private Type1446_h field17765_C;

	private static readonly Color field17766_a = new Color("#E9E4D8");

	public static bool field17767_A;

	public Type1095_e Def => field17758_A;

	public Type1446_h PromoteButton
	{
		[CompilerGenerated]
		get
		{
			return field17761_A;
		}
		[CompilerGenerated]
		private set
		{
			field17761_A = value;
		}
	}

	public Type1446_h CourseButton
	{
		[CompilerGenerated]
		get
		{
			return field17762_a;
		}
		[CompilerGenerated]
		private set
		{
			field17762_a = value;
		}
	}

	public Type1446_h RulesButton
	{
		[CompilerGenerated]
		get
		{
			return field17763_B;
		}
		[CompilerGenerated]
		private set
		{
			field17763_B = value;
		}
	}

	public Type1446_h KasirCourseButton
	{
		[CompilerGenerated]
		get
		{
			return field17764_b;
		}
		[CompilerGenerated]
		private set
		{
			field17764_b = value;
		}
	}

	public Type1446_h HomeButton
	{
		[CompilerGenerated]
		get
		{
			return field17765_C;
		}
		[CompilerGenerated]
		private set
		{
			field17765_C = value;
		}
	}

	private bool IsStaff => field17758_A.Category == UpgradeCategory.Staf;

	private Type1198_z Tech => Type1202_b.Method11532_a(field17758_A.Id);

	private string StaffName
	{
		get
		{
			if (!(field17758_A.Id == "staff_kasir"))
			{
				return Tech?.Name;
			}
			return "Pak Budi";
		}
	}

	private string StaffModel
	{
		get
		{
			if (!(field17758_A.Id == "staff_kasir"))
			{
				return Tech?.Model;
			}
			return "res://assets/models/chars/char_kasir.glb";
		}
	}

	private string RoleTag
	{
		get
		{
			if (!(field17758_A.Id == "staff_kasir"))
			{
				string text = Tech?.Role;
				if (text == null)
				{
					if (!IsStaff)
					{
						if (field17758_A.Category != UpgradeCategory.Usaha)
						{
							return Type870_c.Method6855_b("PERLENGKAPAN TOKO");
						}
						return Type870_c.Method6855_b("PROGRAM USAHA");
					}
					return Type870_c.Method6855_b("STAF");
				}
				return Type870_c.Method6855_b(text);
			}
			return Type870_c.Method6855_b("KASIR");
		}
	}

	private string Blurb
	{
		get
		{
			if (!(field17758_A.Id == "staff_kasir"))
			{
				return Type870_c.Method6855_b(Tech?.Blurb ?? field17758_A.Desc ?? "");
			}
			return Type870_c.Method6855_b("Mantan pegawai koperasi. Ramah, teliti, dan hafal nama semua pelanggan.");
		}
	}

	public Type2181_g(Type1095_e P_0)
	{
		field17758_A = P_0;
		field17398_A = 22;
		field17399_a = 20;
		field17400_B = 12;
		field17401_b = 6;
		field17396_A = Type1419_p.field13936_a;
	}

	public override void _Ready()
	{
		base._Ready();
		base.CustomMinimumSize = new Vector2(560f, 496f);
		base.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(12);
		AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(22);
		vBoxContainer.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(Method18513_A(), forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer2 = Type1419_p.Method14078_a(8);
		vBoxContainer2.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		vBoxContainer2.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		vBoxContainer2.AddChild(Type2049_R.Method17855_A(RoleTag, IsStaff ? Type1419_p.field13950_h.Darkened(0.1f) : Type1419_p.field13949_H, Type1419_p.field13955_K, 16), forceReadableName: false, InternalMode.Disabled);
		Label label = Type1419_p.Method14071_A(StaffName ?? Type870_c.Method6855_b(field17758_A.Name), 36, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true);
		label.AutowrapMode = TextServer.AutowrapMode.WordSmart;
		label.CustomMinimumSize = new Vector2(220f, 0f);
		vBoxContainer2.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		Label label2 = Type1419_p.Method14073_A(Blurb, 22, Type1419_p.field13940_c);
		label2.CustomMinimumSize = new Vector2(220f, 0f);
		vBoxContainer2.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(vBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Type2049_R.Method17872_A(10f, new Color(Type1419_p.field13939_C, 0.22f)), forceReadableName: false, InternalMode.Disabled);
		field17760_A = Type1419_p.Method14078_a(9);
		vBoxContainer.AddChild(field17760_A, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Type2049_R.Method17853_A(Type1419_p.Method14080_A(), false, true), forceReadableName: false, InternalMode.Disabled);
		field17759_A = Type1419_p.Method14077_A(14);
		vBoxContainer.AddChild(field17759_A, forceReadableName: false, InternalMode.Disabled);
		Method18517_a();
	}

	private Control Method18513_A()
	{
		string staffModel = StaffModel;
		if (staffModel != null && Type2049_R.Method17842_A(staffModel))
		{
			return new Type1959_o(staffModel, StaffName, new Vector2(164f, 184f), Portrait3D.Method17248_A((field17758_A.Id == "staff_kasir") ? 2 : ((Tech != null && !(Tech.Id == "asisten")) ? Tech.Seed : 0)))
			{
				SizeFlagsVertical = SizeFlags.ShrinkCenter
			};
		}
		PanelContainer panelContainer = new PanelContainer
		{
			SizeFlagsVertical = SizeFlags.ShrinkCenter,
			MouseFilter = MouseFilterEnum.Ignore
		};
		StyleBoxFlat styleBoxFlat = Type1419_p.Method14062_A(new Color(0f, 0f, 0f, 0.06f), 18);
		styleBoxFlat.SetContentMarginAll(10f);
		panelContainer.AddThemeStyleboxOverride("panel", styleBoxFlat);
		if (Type2049_R.Method17842_A(field17758_A.Icon))
		{
			TextureRect textureRect = Type1419_p.Method14076_A(field17758_A.Icon, 176f);
			textureRect.TextureFilter = TextureFilterEnum.LinearWithMipmaps;
			panelContainer.AddChild(textureRect, forceReadableName: false, InternalMode.Disabled);
		}
		else
		{
			panelContainer.AddChild(new Type2063_s
			{
				field17311_A = Type2049_R.Method17850_A(field17758_A),
				field17310_A = 150f,
				CustomMinimumSize = new Vector2(176f, 176f)
			}, forceReadableName: false, InternalMode.Disabled);
		}
		return panelContainer;
	}

	private static Control Method18514_A(string P_0)
	{
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(10);
		Type1472_V type1472_V = new Type1472_V
		{
			field14189_A = Type1472_V.Kind.Check,
			field14190_A = Type1419_p.field13946_f,
			field14191_A = 20f
		};
		hBoxContainer.AddChild(Type1419_p.Method14079_A(type1472_V, 0, 5, 0, 0), forceReadableName: false, InternalMode.Disabled);
		Label label = Type1419_p.Method14073_A(P_0, 22, Type1419_p.field13939_C);
		label.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		label.CustomMinimumSize = new Vector2(240f, 0f);
		hBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		return hBoxContainer;
	}

	private static string Method18515_A(float P_0)
	{
		return Mathf.RoundToInt((P_0 - 1f) * 100f) + "%";
	}

	private static List<string> Method18516_A(Type1095_e P_0)
	{
		List<string> list = new List<string>();
		switch (P_0.Id)
		{
		case "staff_kasir":
			list.Add(Type870_c.Method6855_b("Melayani pelanggan yang menunggu di konter"));
			list.Add(Type870_c.Method6855_b("Menawarkan harga wajar, turun ke murah kalau ditawar"));
			list.Add(Type870_c.Method6855_b("Menyerahkan servisan yang sudah selesai"));
			list.Add(Type870_c.Method6855_b("Perintahnya kamu yang atur: tawar-menawar, klaim garansi, rak penuh"));
			break;
		default:
		{
			Type1198_z type1198_z = Type1202_b.Method11532_a(P_0.Id);
			if (type1198_z != null)
			{
				Type1199_A type1199_A = Type1200_a.Method11506_A(type1198_z.StartRank);
				list.Add((type1198_z.StartSkills.Length != 0) ? Type870_c.Method6859_A("Datang sebagai {0}, ahli {1} sampai kesulitan {2}", Type870_c.Method6855_b(type1199_A.Name), Type1202_b.Method11533_A(type1198_z.StartSkills), type1199_A.MaxDifficulty) : Type870_c.Method6859_A("Datang sebagai {0}: servis ringan apa saja (kesulitan 1-{1})", Type870_c.Method6855_b(type1199_A.Name), type1198_z.MaxDifficulty));
				if (type1198_z.StartSkills.Length != 0)
				{
					list.Add(Type870_c.Method6859_A("Perangkat lain hanya yang ringan (kesulitan 1-{0})", type1198_z.MaxDifficulty));
				}
				int num = type1198_z.MaxSkills - type1198_z.StartSkills.Length;
				list.Add((type1198_z.Learnable.Length <= num) ? Type870_c.Method6859_A("Bisa kursus {0}", Type1202_b.Method11533_A(type1198_z.Learnable)) : ((type1198_z.Learnable.Length >= Type1082_a.field11243_A.Count((Type1089_C type1089_C) => type1089_C.Id != "pc")) ? Type870_c.Method6859_A("Bisa kursus {0} keahlian, perangkat apa saja", num) : Type870_c.Method6859_A("Bisa kursus {0} keahlian dari {1}", num, Type1202_b.Method11533_A(type1198_z.Learnable))));
				list.Add(Type870_c.Method6859_A("Naik pangkat lewat jam terbang sampai {0}; gajinya ikut naik", Type870_c.Method6855_b(Type1200_a.Method11506_A(type1198_z.MaxRank).Name)));
			}
			break;
		}
		case "garansi":
			list.Add(Type870_c.Method6855_b("Setiap servisan pulang membawa kartu garansi 30 hari"));
			break;
		case "promo":
			list.Add(Type870_c.Method6855_b("Nama toko disebut penyiar radio setiap pagi"));
			break;
		}
		if (P_0.CustomerMul > 1.001f)
		{
			list.Add(Type870_c.Method6859_A("Pelanggan datang {0} lebih sering", Method18515_A(P_0.CustomerMul)));
		}
		if (P_0.PatienceMul > 1.001f)
		{
			list.Add(Type870_c.Method6859_A("Pelanggan {0} lebih sabar menunggu", Method18515_A(P_0.PatienceMul)));
		}
		if (P_0.RepGainMul > 1.001f)
		{
			list.Add(Type870_c.Method6859_A("Reputasi naik {0} lebih cepat", Method18515_A(P_0.RepGainMul)));
		}
		if (P_0.LeniencyAdd > 0.001f)
		{
			list.Add(Type870_c.Method6855_b("Semua minigame jadi sedikit lebih mudah"));
		}
		if (P_0.ExtraSeats > 0)
		{
			list.Add(Type870_c.Method6859_A("+{0} kursi tunggu", P_0.ExtraSeats));
		}
		if (P_0.ExtraQueue > 0)
		{
			list.Add(Type870_c.Method6859_A("+{0} tempat di rak antrian servis", P_0.ExtraQueue));
		}
		if (list.Count == 0 && !string.IsNullOrEmpty(P_0.Desc))
		{
			list.Add(Type870_c.Method6855_b(P_0.Desc));
		}
		return list;
	}

	public void Method18517_a()
	{
		Type867_b state = Type841_x.State;
		Type1218_G sim = Type841_x.Sim;
		if (field17759_A == null || state == null || sim == null)
		{
			return;
		}
		field17759_A.Method10165_a();
		bool flag = sim.Method12350_aK(field17758_A.Id);
		string text;
		bool flag2 = sim.Method12247_A(field17758_A, out text);
		bool flag3 = !flag && (state.Level < field17758_A.UnlockLevel || sim.Method12351_C(field17758_A));
		field17396_A = (flag ? field17757_A : Type1419_p.field13936_a);
		QueueRedraw();
		Type1198_z field17791_A = Tech;
		bool flag4 = field17791_A != null && sim.Method12380_I(field17791_A);
		bool flag5 = field17758_A.Id == "staff_kasir" && sim.KasirHired;
		if (flag5 && sim.KasirHome)
		{
			field17396_A = field17766_a;
		}
		Type1446_h promoteButton = (CourseButton = null);
		PromoteButton = promoteButton;
		Type1446_h type1446_h2 = (HomeButton = null);
		promoteButton = (KasirCourseButton = type1446_h2);
		RulesButton = promoteButton;
		if (field17760_A != null)
		{
			field17760_A.Method10165_a();
			if (flag4)
			{
				Type2154_A.Method18335_A(field17760_A, sim, field17791_A);
			}
			else if (flag5)
			{
				Type1835_j.Method16269_A(field17760_A, sim);
			}
			else
			{
				foreach (string item in Method18516_A(field17758_A))
				{
					field17760_A.AddChild(Method18514_A(item), forceReadableName: false, InternalMode.Disabled);
				}
			}
		}
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(4);
		vBoxContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		long num = (flag4 ? sim.Method12326_D(field17791_A) : field17758_A.DailyCost);
		if (flag5 && sim.KasirHome)
		{
			vBoxContainer.AddChild(Type2049_R.Method17855_A(sim.KasirPaidToday ? Type870_c.Method6855_b("Dirumahkan hari ini") : Type870_c.Method6855_b("Dirumahkan: tidak digaji"), Type1419_p.field13940_c, Type1419_p.field13955_K, 18, Type1472_V.Kind.Home), forceReadableName: false, InternalMode.Disabled);
		}
		else if (num > 0)
		{
			vBoxContainer.AddChild(Type2049_R.Method17855_A(IsStaff ? Type870_c.Method6859_A("Gaji {0} / hari", Type1077_y.Method10139_A(num)) : Type870_c.Method6859_A("Biaya {0} / hari", Type1077_y.Method10139_A(num)), Type1419_p.field13950_h.Darkened(0.08f), Type1419_p.field13955_K, 18, Type1472_V.Kind.Calendar), forceReadableName: false, InternalMode.Disabled);
		}
		else
		{
			vBoxContainer.AddChild(Type2174_G.Method18469_A(Type1472_V.Kind.Check, Type870_c.Method6855_b("Sekali bayar, berlaku seterusnya"), Type1419_p.field13940_c), forceReadableName: false, InternalMode.Disabled);
		}
		field17759_A.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		field17759_A.AddChild(Type2049_R.Method17853_A(Type1419_p.Method14080_A()), forceReadableName: false, InternalMode.Disabled);
		if (flag4)
		{
			Type1201_B type1201_B = sim.Method12319_b(field17791_A);
			if (type1201_B.Course == null && type1201_B.Skills.Count < field17791_A.MaxSkills && sim.Method12339_g(field17791_A).Any())
			{
				CourseButton = Type1419_p.Method14075_A(Type870_c.Method6855_b("Kursus"), BtnStyle.Cream, 23, delegate
				{
					new Type2146_X(field17791_A).Method14110_B();
				});
				CourseButton.Name = "Course_" + field17791_A.Id;
				CourseButton.SizeFlagsVertical = SizeFlags.ShrinkCenter;
				field17759_A.AddChild(CourseButton, forceReadableName: false, InternalMode.Disabled);
			}
			if (type1201_B.Rank < field17791_A.MaxRank)
			{
				string text2;
				bool flag6 = sim.Method12333_A(field17791_A, out text2);
				PromoteButton = Type1419_p.Method14075_A(Type870_c.Method6855_b("Naik pangkat"), flag6 ? BtnStyle.Yellow : BtnStyle.Cream, 23, delegate
				{
					new Type2141_w(field17791_A).Method14110_B();
				});
				PromoteButton.Name = "Promote_" + field17791_A.Id;
				PromoteButton.SizeFlagsVertical = SizeFlags.ShrinkCenter;
				field17759_A.AddChild(PromoteButton, forceReadableName: false, InternalMode.Disabled);
			}
			else
			{
				field17759_A.AddChild(Type2174_G.Method18470_A(Type870_c.Method6855_b("PANGKAT TERTINGGI")), forceReadableName: false, InternalMode.Disabled);
			}
			return;
		}
		if (flag5)
		{
			Method18518_A(sim);
			return;
		}
		if (flag)
		{
			field17759_A.AddChild(Type2174_G.Method18470_A(IsStaff ? Type870_c.Method6855_b("SUDAH BEKERJA") : Type870_c.Method6855_b("AKTIF")), forceReadableName: false, InternalMode.Disabled);
			return;
		}
		VBoxContainer vBoxContainer2 = Type1419_p.Method14078_a(0);
		vBoxContainer2.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		vBoxContainer2.AddChild(Type1419_p.Method14071_A(Type1077_y.Method10139_A(sim.Method12362_c(field17758_A)), 32, (flag2 || flag3) ? Type1419_p.field13939_C : Type1419_p.field13948_g, false, HorizontalAlignment.Right, true), forceReadableName: false, InternalMode.Disabled);
		if (flag3)
		{
			vBoxContainer2.AddChild(Type2174_G.Method18469_A(Type1472_V.Kind.Lock, text ?? Type870_c.Method6859_A("Butuh Level {0}", field17758_A.UnlockLevel), Type1419_p.field13940_c), forceReadableName: false, InternalMode.Disabled);
		}
		else if (!flag2)
		{
			vBoxContainer2.AddChild(Type2174_G.Method18469_A(Type1472_V.Kind.Coin, text ?? Type870_c.Method6855_b("Uang tidak cukup"), Type1419_p.field13948_g), forceReadableName: false, InternalMode.Disabled);
		}
		field17759_A.AddChild(vBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		if (!flag3)
		{
			Type1446_h type1446_h5 = Type2174_G.Method18468_A(IsStaff ? Type870_c.Method6855_b("Rekrut") : Type870_c.Method6855_b("Beli"), delegate
			{
				Type841_x.Sim?.Method12248_aG(field17758_A.Id);
			});
			type1446_h5.Disabled = !flag2;
			type1446_h5.CustomMinimumSize = new Vector2(150f, 0f);
			type1446_h5.SizeFlagsVertical = SizeFlags.ShrinkCenter;
			field17759_A.AddChild(type1446_h5, forceReadableName: false, InternalMode.Disabled);
		}
	}

	private void Method18518_A(Type1218_G P_0)
	{
		Type1292_O k = P_0.Prop2158_K;
		if (k.Home)
		{
			if (P_0.KasirComingBack)
			{
				field17759_A.AddChild(Type2174_G.Method18470_A(Type870_c.Method6855_b("BESOK MASUK")), forceReadableName: false, InternalMode.Disabled);
				return;
			}
			HomeButton = Type1419_p.Method14075_A(Type870_c.Method6855_b("Panggil lagi"), BtnStyle.Green, 23, delegate
			{
				Type841_x.Sim?.Method11802_N();
			});
			HomeButton.Name = "KasirRecall";
			HomeButton.field14069_A = "";
			HomeButton.SizeFlagsVertical = SizeFlags.ShrinkCenter;
			field17759_A.AddChild(HomeButton, forceReadableName: false, InternalMode.Disabled);
			return;
		}
		if (P_0.KasirHomeUnlocked)
		{
			if (P_0.KasirHomeNew)
			{
				field17767_A = true;
				P_0.Method11797_l();
			}
			HomeButton = Type1419_p.Method14075_A(Type870_c.Method6855_b("Rumahkan"), BtnStyle.Cream, 23, Type1829_e.Method16250_c);
			HomeButton.Name = "KasirHome";
			HomeButton.SizeFlagsVertical = SizeFlags.ShrinkCenter;
			HomeButton.Disabled = !P_0.Method11799_A(out var _);
			if (field17767_A)
			{
				HomeButton.AddChild(new Type1836_K(), forceReadableName: false, InternalMode.Disabled);
			}
			field17759_A.AddChild(HomeButton, forceReadableName: false, InternalMode.Disabled);
		}
		if (k.Course == null && (!k.Teliti || !k.Tawar))
		{
			KasirCourseButton = Type1419_p.Method14075_A(Type870_c.Method6855_b("Kursus"), BtnStyle.Cream, 23, delegate
			{
				new Type1824_E().Method14110_B();
			});
			KasirCourseButton.Name = "KasirCourse";
			KasirCourseButton.SizeFlagsVertical = SizeFlags.ShrinkCenter;
			field17759_A.AddChild(KasirCourseButton, forceReadableName: false, InternalMode.Disabled);
		}
		RulesButton = Type1419_p.Method14075_A(Type870_c.Method6855_b("Atur"), BtnStyle.Yellow, 23, delegate
		{
			new Type1812_d().Method14110_B();
		});
		RulesButton.Name = "KasirRules";
		RulesButton.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		if (P_0.KasirRulesNew)
		{
			RulesButton.AddChild(new Type1836_K(), forceReadableName: false, InternalMode.Disabled);
		}
		field17759_A.AddChild(RulesButton, forceReadableName: false, InternalMode.Disabled);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(5)
		{
			new MethodInfo(Type2182_A.field17768_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2182_A.field17769_a, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2182_A.field17770_B, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2182_A.field17771_b, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "mul", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2182_A.field17772_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type2182_A.field17768_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2182_A.field17769_a && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method18513_A());
			return true;
		}
		if (method == Type2182_A.field17770_B && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method18514_A(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type2182_A.field17771_b && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method18515_A(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		if (method == Type2182_A.field17772_C && P_1.Count == 0)
		{
			Method18517_a();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method18521_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type2182_A.field17770_B && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method18514_A(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type2182_A.field17771_b && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method18515_A(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type2182_A.field17768_A)
		{
			return true;
		}
		if (method == Type2182_A.field17769_a)
		{
			return true;
		}
		if (method == Type2182_A.field17770_B)
		{
			return true;
		}
		if (method == Type2182_A.field17771_b)
		{
			return true;
		}
		if (method == Type2182_A.field17772_C)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type2183_a.field17773_A)
		{
			PromoteButton = VariantUtils.ConvertTo<Type1446_h>(in value);
			return true;
		}
		if (name == Type2183_a.field17774_a)
		{
			CourseButton = VariantUtils.ConvertTo<Type1446_h>(in value);
			return true;
		}
		if (name == Type2183_a.field17775_B)
		{
			RulesButton = VariantUtils.ConvertTo<Type1446_h>(in value);
			return true;
		}
		if (name == Type2183_a.field17776_b)
		{
			KasirCourseButton = VariantUtils.ConvertTo<Type1446_h>(in value);
			return true;
		}
		if (name == Type2183_a.field17777_C)
		{
			HomeButton = VariantUtils.ConvertTo<Type1446_h>(in value);
			return true;
		}
		if (name == Type2183_a.field17783_F)
		{
			field17759_A = VariantUtils.ConvertTo<HBoxContainer>(in value);
			return true;
		}
		if (name == Type2183_a.field17784_f)
		{
			field17760_A = VariantUtils.ConvertTo<VBoxContainer>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		Type1446_h from;
		if (name == Type2183_a.field17773_A)
		{
			from = PromoteButton;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type2183_a.field17774_a)
		{
			from = CourseButton;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type2183_a.field17775_B)
		{
			from = RulesButton;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type2183_a.field17776_b)
		{
			from = KasirCourseButton;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type2183_a.field17777_C)
		{
			from = HomeButton;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type2183_a.field17778_c)
		{
			value = VariantUtils.CreateFrom<bool>(IsStaff);
			return true;
		}
		string from2;
		if (name == Type2183_a.field17779_D)
		{
			from2 = StaffName;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type2183_a.field17780_d)
		{
			from2 = StaffModel;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type2183_a.field17781_E)
		{
			from2 = RoleTag;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type2183_a.field17782_e)
		{
			from2 = Blurb;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type2183_a.field17783_F)
		{
			value = VariantUtils.CreateFrom(in field17759_A);
			return true;
		}
		if (name == Type2183_a.field17784_f)
		{
			value = VariantUtils.CreateFrom(in field17760_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type2183_a.field17783_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2183_a.field17784_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2183_a.field17773_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2183_a.field17774_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2183_a.field17775_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2183_a.field17776_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2183_a.field17777_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2183_a.field17778_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type2183_a.field17779_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type2183_a.field17780_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type2183_a.field17781_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type2183_a.field17782_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type2183_a.field17773_A, Variant.From<Type1446_h>(PromoteButton));
		P_0.AddProperty(Type2183_a.field17774_a, Variant.From<Type1446_h>(CourseButton));
		P_0.AddProperty(Type2183_a.field17775_B, Variant.From<Type1446_h>(RulesButton));
		P_0.AddProperty(Type2183_a.field17776_b, Variant.From<Type1446_h>(KasirCourseButton));
		P_0.AddProperty(Type2183_a.field17777_C, Variant.From<Type1446_h>(HomeButton));
		P_0.AddProperty(Type2183_a.field17783_F, Variant.From(in field17759_A));
		P_0.AddProperty(Type2183_a.field17784_f, Variant.From(in field17760_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type2183_a.field17773_A, out var value))
		{
			PromoteButton = value.As<Type1446_h>();
		}
		if (P_0.TryGetProperty(Type2183_a.field17774_a, out var value2))
		{
			CourseButton = value2.As<Type1446_h>();
		}
		if (P_0.TryGetProperty(Type2183_a.field17775_B, out var value3))
		{
			RulesButton = value3.As<Type1446_h>();
		}
		if (P_0.TryGetProperty(Type2183_a.field17776_b, out var value4))
		{
			KasirCourseButton = value4.As<Type1446_h>();
		}
		if (P_0.TryGetProperty(Type2183_a.field17777_C, out var value5))
		{
			HomeButton = value5.As<Type1446_h>();
		}
		if (P_0.TryGetProperty(Type2183_a.field17783_F, out var value6))
		{
			field17759_A = value6.As<HBoxContainer>();
		}
		if (P_0.TryGetProperty(Type2183_a.field17784_f, out var value7))
		{
			field17760_A = value7.As<VBoxContainer>();
		}
	}
}
