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
using Recovered_N;
using Recovered_a;
using Recovered_b;
using Recovered_c;
using Recovered_d;
using Recovered_l;
using Recovered_m;
using ServisJaya;

namespace Recovered_r;

[ScriptPath("res://src/UI/Shop/UpgradePanel.cs")]
public class UpgradePanel : Type2110_U
{
	public class Type2164_A : Type2111_A
	{
		public static readonly StringName field17694_A = "Build";

		public static readonly StringName field17695_a = "OnLoft";

		public static readonly StringName field17696_B = "_ExitTree";

		public static readonly StringName field17697_b = "OnUpgrade";

		public static readonly StringName field17698_C = "OnTool";

		public static readonly StringName field17699_c = "OnMoney";

		public static readonly StringName field17700_D = "OnStaff";

		public static readonly StringName field17701_d = "_Process";

		public static readonly StringName field17702_E = "SyncGuide";

		public static readonly StringName field17703_e = "GuideTarget";

		public static readonly StringName field17704_F = "Rebuild";

		public static readonly StringName field17705_f = "Celebrate";

		public static readonly StringName field17706_G = "_UnhandledKeyInput";
	}

	public class Type2165_a : Type2112_a
	{
		public static readonly StringName field17707_A = "Tab";

		public static readonly StringName field17708_a = "GuideButton";

		public static readonly StringName field17709_B = "Strip";

		public static readonly StringName field17710_b = "StartTab";

		public static readonly StringName field17711_C = "_tabs";

		public static readonly StringName field17712_c = "_scroll";

		public static readonly StringName field17713_D = "_grid";

		public static readonly StringName field17714_d = "_summary";

		public static readonly StringName field17715_E = "_hintLabel";

		public static readonly StringName field17716_e = "_hint";

		public static readonly StringName field17717_F = "_tab";

		public static readonly StringName field17718_f = "_dirty";

		public static readonly StringName field17719_G = "_justBought";

		public static readonly StringName field17720_g = "_guideBox";

		public static readonly StringName field17721_H = "_strip";

		public static readonly StringName field17722_h = "_guideStep";

		public static readonly StringName field17723_I = "_guideDirty";

		public static readonly StringName field17724_i = "_builtAt";
	}

	public class Type2166_B : Type2113_B
	{
	}


	public int field17674_A;

	public const int field17675_a = 5;

	private Type2096_w field17676_A;

	private ScrollContainer field17677_A;

	private GridContainer field17678_A;

	private Label field17679_A;

	private Label field17680_a;

	private PanelContainer field17681_A;

	private int field17682_B;

	private bool field17683_A;

	private string field17684_A;

	private List<Type1093_E> field17685_A;

	private readonly List<Type2181_g> field17686_A = new List<Type2181_g>();

	private static readonly string[] field17687_A = new string[6]
	{
		Type870_c.Method6860_d("Toko"),
		Type870_c.Method6860_d("Alat"),
		Type870_c.Method6860_d("Staf"),
		Type870_c.Method6860_d("Usaha"),
		Type870_c.Method6860_d("Perabot"),
		Type870_c.Method6860_d("Ekspansi")
	};

	private VBoxContainer field17688_A;

	private Type1689_d field17689_A;

	private Type1198_z field17690_A;

	private Type2155_a.Step field17691_A;

	private bool field17692_a;

	private ulong field17693_A;

	public int Tab => field17682_B;

	public string GuideButton => Method18407_b()?.Name.ToString();

	public Type1689_d Strip
	{
		get
		{
			if (field17689_A == null || !GodotObject.IsInstanceValid(field17689_A))
			{
				return null;
			}
			return field17689_A;
		}
	}

	public UpgradePanel()
	{
		field13976_A = 1340f;
		field13975_B = true;
		A(Type2155_a.Method18359_a);
	}

	protected override void Virtual_A(VBoxContainer P_0)
	{
		P_0.AddThemeConstantOverride("separation", 14);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(16);
		hBoxContainer.AddChild(new Type2063_s
		{
			field17311_A = Type1472_V.Kind.ArrowUp,
			field17310_A = 66f
		}, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(0);
		vBoxContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		vBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("UPGRADE"), 46, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Bikin toko makin nyaman, alat makin canggih, dan kerja makin ringan."), 22, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(Type2049_R.Method17853_A(Type1419_p.Method14080_A()), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(new Type2118_Y(), forceReadableName: false, InternalMode.Disabled);
		Type2122_x type2122_x = new Type2122_x();
		type2122_x.A(base.Method14116_C);
		hBoxContainer.AddChild(type2122_x, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(16);
		field17676_A = new Type2096_w();
		string[] array = field17687_A;
		foreach (string text in array)
		{
			field17676_A.Method18083_A(Type870_c.Method6855_b(text));
		}
		field17676_A.A(delegate(int num3)
		{
			field17682_B = num3;
			Method18409_a(true);
		});
		hBoxContainer2.AddChild(field17676_A, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer2.AddChild(Type2049_R.Method17853_A(Type1419_p.Method14080_A()), forceReadableName: false, InternalMode.Disabled);
		field17679_A = Type1419_p.Method14071_A("", 22, Type1419_p.field13940_c, true, HorizontalAlignment.Right);
		field17679_A.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		hBoxContainer2.AddChild(field17679_A, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		field17688_A = Type1419_p.Method14078_a(0);
		field17688_A.Visible = false;
		P_0.AddChild(field17688_A, forceReadableName: false, InternalMode.Disabled);
		int num = (Type976_p.IsMobile ? 3 : 4);
		float y = 152f * (float)num + (float)(14 * (num - 1)) + 12f;
		if (Type976_p.IsMobile)
		{
			y = Mathf.Max(y, 522f);
		}
		field17677_A = new ScrollContainer
		{
			CustomMinimumSize = new Vector2(0f, y),
			HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
			FollowFocus = false
		};
		P_0.AddChild(Type1419_p.Method14084_A(field17677_A), forceReadableName: false, InternalMode.Disabled);
		field17678_A = new GridContainer
		{
			Columns = 2,
			SizeFlagsHorizontal = SizeFlags.ExpandFill
		};
		field17678_A.AddThemeConstantOverride("h_separation", 16);
		field17678_A.AddThemeConstantOverride("v_separation", 14);
		field17681_A = new PanelContainer
		{
			MouseFilter = MouseFilterEnum.Ignore
		};
		StyleBoxFlat styleBoxFlat = Type1419_p.Method14062_A(new Color(0f, 0f, 0f, 0.05f), 12);
		float contentMarginLeft = (styleBoxFlat.ContentMarginRight = 18f);
		styleBoxFlat.ContentMarginLeft = contentMarginLeft;
		styleBoxFlat.ContentMarginTop = 12f;
		styleBoxFlat.ContentMarginBottom = 14f;
		field17681_A.AddThemeStyleboxOverride("panel", styleBoxFlat);
		HBoxContainer hBoxContainer3 = Type1419_p.Method14077_A(14);
		hBoxContainer3.AddChild(new Type1472_V
		{
			field14189_A = Type1472_V.Kind.Info,
			field14190_A = Type1419_p.field13941_D,
			field14191_A = 30f,
			SizeFlagsVertical = SizeFlags.ShrinkBegin
		}, forceReadableName: false, InternalMode.Disabled);
		field17680_a = Type1419_p.Method14073_A("", 22, Type1419_p.field13940_c);
		field17680_a.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		field17680_a.CustomMinimumSize = new Vector2(400f, 0f);
		hBoxContainer3.AddChild(field17680_a, forceReadableName: false, InternalMode.Disabled);
		field17681_A.AddChild(hBoxContainer3, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer2 = Type1419_p.Method14078_a(16);
		vBoxContainer2.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		vBoxContainer2.AddChild(field17678_A, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer2.AddChild(field17681_A, forceReadableName: false, InternalMode.Disabled);
		MarginContainer marginContainer = Type1419_p.Method14079_A(vBoxContainer2, 4, 2, 14, 10);
		marginContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		field17677_A.AddChild(marginContainer, forceReadableName: false, InternalMode.Disabled);
		Type2161_B.Method18376_a();
		Type1678_c.Method15473_a();
		field17682_B = Mathf.Clamp(field17674_A, 0, field17687_A.Length - 1);
		bool pending = Type2155_a.Pending;
		if (pending)
		{
			field17682_B = 2;
		}
		else
		{
			if (field17674_A == 0)
			{
				Type1218_G sim = Type841_x.Sim;
				if (sim != null && (sim.KasirHomeNew || sim.KasirRulesNew))
				{
					field17682_B = 2;
					goto IL_04e2;
				}
			}
			if (field17674_A == 0)
			{
				Type1218_G sim2 = Type841_x.Sim;
				if (sim2 != null && sim2.LoftArrowPending)
				{
					field17682_B = 5;
				}
			}
		}
		goto IL_04e2;
		IL_04e2:
		Type2181_g.field17767_A = false;
		field17676_A.Method18085_A(field17682_B, false);
		Method18409_a(true);
		field17693_A = Time.GetTicksMsec();
		if (pending)
		{
			AddChild(new Type295_x(new Type1688_B
			{
				Label = Type2155_a.Click,
				field15130_A = () => field17690_A != null && field17682_B == 2 && base.AcceptsKeys && Time.GetTicksMsec() - field17693_A >= 320,
				field15131_A = Method18408_C,
				field15132_A = (Rect2 rect) => (!(GetViewportRect().Size.Y - rect.End.Y >= 164f)) ? Vector2.Up : Vector2.Down
			}), forceReadableName: false, InternalMode.Disabled);
		}
		Type814_X.B(Method18401_A);
		Type814_X.A(Method18402_A);
		Type814_X.A(Method18403_A);
		Type814_X.F(Method18404_a);
		Type814_X.E(Method18399_B);
	}

	private void Method18399_B()
	{
		field17683_A = true;
	}

	public override void _ExitTree()
	{
		Type814_X.e(Method18399_B);
		Type814_X.b(Method18401_A);
		Type814_X.a(Method18402_A);
		Type814_X.a(Method18403_A);
		Type814_X.f(Method18404_a);
		base._ExitTree();
	}

	private void Method18401_A(string P_0)
	{
		field17684_A = P_0;
		field17683_A = true;
	}

	private void Method18402_A(string P_0, int P_1)
	{
		field17684_A = P_0;
		field17683_A = true;
	}

	private void Method18403_A(long P_0, long P_1, string P_2)
	{
		field17683_A = true;
	}

	private void Method18404_a(string P_0)
	{
		field17684_A = Type1202_b.Method11531_A(P_0)?.UpgradeId;
		field17683_A = true;
	}

	public override void _Process(double P_0)
	{
		if (field17689_A != null && !field17689_A.Closing && !Type2155_a.Pending)
		{
			field17692_a = true;
		}
		if (field17683_A)
		{
			field17683_A = false;
			Method18409_a(false);
		}
		else if (field17692_a)
		{
			Method18406_A(false);
		}
		field17692_a = false;
	}

	private void Method18406_A(bool P_0)
	{
		string text = null;
		bool flag = false;
		field17690_A = null;
		field17691_A = Type2155_a.Step.None;
		if (!base.IsClosing && field17688_A != null)
		{
			string outro = Type2155_a.Outro;
			if (outro != null)
			{
				text = outro;
				flag = true;
			}
			else
			{
				Type2155_a.Step step;
				Type1198_z type1198_z = Type2155_a.Method18340_A(out step);
				if (type1198_z != null)
				{
					field17690_A = type1198_z;
					field17691_A = step;
					text = ((field17682_B == 2) ? Type2155_a.Method18348_A(Type841_x.Sim, type1198_z, step) : Type2155_a.Method18349_A(type1198_z));
				}
			}
		}
		if (field17689_A != null && (text == null || field17689_A.Text != text))
		{
			field17688_A.RemoveChild(field17689_A);
			field17689_A.QueueFree();
			field17689_A = null;
		}
		if (field17688_A != null)
		{
			field17688_A.Visible = text != null;
		}
		if (text != null && field17689_A == null)
		{
			field17689_A = new Type1689_d(text, flag, 900f);
			field17689_A.A(delegate
			{
				Type2155_a.Method18358_A();
				field17692_a = true;
			});
			field17689_A.B(delegate
			{
				Type2155_a.Method18359_a();
				field17692_a = true;
			});
			field17688_A.AddChild(field17689_A, forceReadableName: false, InternalMode.Disabled);
		}
		if (!P_0 || field17690_A == null || field17682_B != 2)
		{
			return;
		}
		Callable.From(delegate
		{
			Type2181_g type2181_g = (GodotObject.IsInstanceValid(field17677_A) ? field17686_A.FirstOrDefault((Type2181_g type2181_g2) => GodotObject.IsInstanceValid(type2181_g2) && type2181_g2.Def.Id == field17690_A?.UpgradeId) : null);
			if (type2181_g != null)
			{
				field17677_A.EnsureControlVisible(type2181_g);
			}
		}).CallDeferred();
	}

	private Control Method18407_b()
	{
		if (field17690_A == null || field17682_B != 2)
		{
			return null;
		}
		Type2181_g type2181_g = field17686_A.FirstOrDefault((Type2181_g P_0) => GodotObject.IsInstanceValid(P_0) && P_0.Def.Id == field17690_A.UpgradeId);
		Control control = ((field17691_A != Type2155_a.Step.Course) ? type2181_g?.PromoteButton : type2181_g?.CourseButton);
		if (control == null || !GodotObject.IsInstanceValid(control) || control.IsQueuedForDeletion())
		{
			return null;
		}
		return control;
	}

	private Rect2? Method18408_C()
	{
		Rect2? rect = Type1688_B.Method15547_A(Method18407_b());
		if (rect.HasValue)
		{
			Rect2 valueOrDefault = rect.GetValueOrDefault();
			rect = Type1688_B.Method15547_A(field17677_A);
			if (rect.HasValue)
			{
				Rect2 valueOrDefault2 = rect.GetValueOrDefault();
				if (!(valueOrDefault.Position.Y >= valueOrDefault2.Position.Y - 2f) || !(valueOrDefault.End.Y <= valueOrDefault2.End.Y + 2f))
				{
					return null;
				}
				return valueOrDefault;
			}
		}
		return null;
	}

	private void Method18409_a(bool P_0)
	{
		Type867_b field17732_A = Type841_x.State;
		Type1218_G field17733_A = Type841_x.Sim;
		if (field17732_A == null || field17733_A == null || field17678_A == null)
		{
			return;
		}
		int field17735_A = field17677_A.ScrollVertical;
		bool flag = !P_0;
		int num;
		if (flag)
		{
			num = field17682_B;
			bool flag2 = (uint)(num - 2) <= 1u;
			flag = flag2;
		}
		if (flag && field17686_A.Count > 0)
		{
			foreach (Type2181_g item in field17686_A)
			{
				item.Method18517_a();
				if (field17684_A == item.Def.Id)
				{
					Method18414_A(item);
				}
			}
			field17684_A = null;
			Method18413_A(field17732_A, field17686_A.Select((Type2181_g type2181_g2) => type2181_g2.Def).ToList());
			Method18406_A(false);
			return;
		}
		field17686_A.Clear();
		field17678_A.Method10165_a();
		int num2 = 0;
		num = field17682_B;
		if ((uint)(num - 2) <= 1u)
		{
			UpgradeCategory field17736_A = ((field17682_B == 2) ? UpgradeCategory.Staf : UpgradeCategory.Usaha);
			List<Type1095_e> list = Type1082_a.field11245_A.Where((Type1095_e type1095_e) => type1095_e.Category == field17736_A).ToList();
			foreach (Type1095_e item2 in list)
			{
				if (list.Count > 4)
				{
					Type2174_G type2174_G = Type2174_G.Method18463_A(item2);
					field17678_A.AddChild(type2174_G, forceReadableName: false, InternalMode.Disabled);
					if (P_0)
					{
						Type2049_R.Method17860_A(type2174_G, 0.025f * (float)num2, 0.18f);
					}
					else if (field17684_A == item2.Id)
					{
						Method18414_A(type2174_G);
					}
					num2++;
				}
				else
				{
					Type2181_g type2181_g = new Type2181_g(item2);
					field17686_A.Add(type2181_g);
					field17678_A.AddChild(type2181_g, forceReadableName: false, InternalMode.Disabled);
					Type2049_R.Method17860_A(type2181_g, 0.06f * (float)num2++, 0.22f);
				}
			}
			Method18413_A(field17732_A, list);
		}
		else if (field17682_B == 1)
		{
			if (field17685_A == null)
			{
				field17685_A = (from type1093_E in Type1082_a.field11229_A
					where (!type1093_E.Buy || field17732_A.Rintisan) && (type1093_E.Id != "rakit" || field17733_A.PcShopVisible)
					orderby type1093_E.Buy && !field17733_A.Method12177_ad(type1093_E.Id) descending
					select type1093_E).ToList();
			}
			foreach (Type1093_E item3 in field17685_A)
			{
				Type2174_G type2174_G2 = Type2174_G.Method18464_A(item3);
				field17678_A.AddChild(type2174_G2, forceReadableName: false, InternalMode.Disabled);
				if (P_0)
				{
					Type2049_R.Method17860_A(type2174_G2, 0.025f * (float)num2, 0.18f);
				}
				else if (field17684_A == item3.Id)
				{
					Method18414_A(type2174_G2);
				}
				num2++;
			}
			int num3 = field17685_A.Sum((Type1093_E type1093_E) => field17733_A.Method12177_ad(type1093_E.Id) ? (field17733_A.Method12176_aD(type1093_E.Id) - ((!type1093_E.Buy) ? 1 : 0)) : 0);
			int num4 = field17685_A.Sum((Type1093_E type1093_E) => type1093_E.Levels.Length - ((!type1093_E.Buy) ? 1 : 0));
			field17679_A.Text = Type870_c.Method6859_A("Peningkatan alat: {0}/{1}", num3, num4);
		}
		else
		{
			UpgradeCategory field17737_A = ((field17682_B == 4) ? UpgradeCategory.Perabot : ((field17682_B == 5) ? UpgradeCategory.Loteng : UpgradeCategory.Toko));
			if (field17682_B == 5)
			{
				field17733_A.Method11939_aA();
			}
			List<Type1095_e> list2 = ((field17682_B == 5) ? Type1082_a.field11245_A.Where((Type1095_e type1095_e) => type1095_e.Id == "lahan" || (type1095_e.Category == field17737_A && (field17733_A.LoftReady || !Type1218_G.Method11928_A(type1095_e)))) : Type1082_a.field11245_A.Where((Type1095_e type1095_e) => type1095_e.Category == field17737_A && type1095_e.Id != "lahan")).ToList();
			foreach (Type1095_e item4 in list2)
			{
				Type2174_G type2174_G3 = Type2174_G.Method18463_A(item4);
				field17678_A.AddChild(type2174_G3, forceReadableName: false, InternalMode.Disabled);
				if (P_0)
				{
					Type2049_R.Method17860_A(type2174_G3, 0.025f * (float)num2, 0.18f);
				}
				else if (field17684_A == item4.Id)
				{
					Method18414_A(type2174_G3);
				}
				num2++;
			}
			Method18413_A(field17732_A, list2);
		}
		field17684_A = null;
		string text = field17682_B switch
		{
			2 => Type870_c.Method6859_A("Gaji staf dibayar otomatis setiap toko tutup. {0} menjaga konter dan para teknisi mengerjakan servisan sendiri; siapa mengerjakan apa kamu atur di Papan Servis. Teknisi mengumpulkan jam terbang dari servisan yang ia selesaikan dengan layak (dobel untuk yang di atas kemampuannya). Kalau penuh, kamu bisa menaikkan pangkatnya, dan gajinya ikut naik. Keahlian baru didapat lewat kursus.", "Pak Budi"), 
			3 => Type870_c.Method6855_b("Program usaha cukup dibeli sekali dan berlaku seterusnya. Efeknya langsung terasa mulai pelanggan berikutnya."), 
			4 => Method18410_A(field17733_A), 
			5 => field17733_A.InKios ? Method18411_a(field17733_A) : Method18412_B(field17733_A), 
			_ => null, 
		};
		field17681_A.Visible = text != null;
		if (text != null)
		{
			field17680_a.Text = text;
		}
		if (!P_0)
		{
			Callable.From(delegate
			{
				if (GodotObject.IsInstanceValid(field17677_A))
				{
					field17677_A.ScrollVertical = field17735_A;
				}
			}).CallDeferred();
		}
		else
		{
			field17677_A.ScrollVertical = 0;
		}
		Method18406_A(P_0);
	}

	private static string Method18410_A(Type1218_G P_0)
	{
		if (!P_0.State.Rintisan)
		{
			return Type870_c.Method6855_b("Toko ini sudah lengkap sejak awal: ruang bengkel dan semua perabotnya sudah ada.");
		}
		if (!P_0.InKios)
		{
			return Type870_c.Method6855_b("Ruang bengkel sudah terbuka. Perabot dibeli sekali dan langsung dipasang di tempatnya.");
		}
		if (P_0.LandBought)
		{
			return Method18411_a(P_0);
		}
		return Type870_c.Method6859_A("Toko masih kios satu ruangan. \"{0}\" (tab Ekspansi) membuka ruang bengkel dan perabot yang butuh tempat di sana.", Type870_c.Method6855_b(Type1082_a.Method10208_c("lahan")?.Name));
	}

	private static string Method18411_a(Type1218_G P_0)
	{
		if (P_0.LandBought)
		{
			return Type870_c.Method6855_b("Ruko sebelah sudah disewa. Malam ini direnovasi; besok pagi meja kerja dan rak antrian pindah ke ruang bengkel.");
		}
		Type1095_e type1095_e = Type1082_a.Method10208_c("lahan");
		return Type870_c.Method6859_A("Toko masih kios satu ruangan: rak antrian hanya muat {0} perangkat dan kursi tunggu {1}. \"{2}\" membuka ruang bengkel dan perabot yang butuh tempat di sana.", P_0.QueueCapacity, P_0.SeatCapacity, Type870_c.Method6855_b(type1095_e?.Name));
	}

	private static string Method18412_B(Type1218_G P_0)
	{
		Type1095_e type1095_e = Type1082_a.Method10208_c("lantai2");
		if (P_0.LoftReady)
		{
			return Type870_c.Method6855_b("Lantai atas sudah jadi. Perabot kamar dibeli sekali dan langsung berdiri di tempatnya. Karpet, gorden, dan poster punya tiga gaya: tiap gaya dibeli sendiri, dan yang sudah dimiliki bisa ditukar kapan saja tanpa biaya.") + (P_0.HasProjectDesk ? "" : (" " + Type870_c.Method6855_b("Ruang kerja di sebelahnya dimulai dari Meja Proyek, di bagian bawah daftar ini.")));
		}
		if (P_0.LoftBuilding)
		{
			return Type870_c.Method6859_A("Tukang sedang bekerja: lantai atas jadi {0} hari lagi. Perabot kamar muncul di sini begitu tangganya berdiri.", P_0.LoftDaysLeft);
		}
		return Type870_c.Method6859_A("\"{0}\" dibayar sekali. Tukang butuh {1} hari; sesudah itu ada tangga di ruang bengkel dan kamar di atas toko yang kamu isi sendiri.", Type870_c.Method6855_b(type1095_e?.Name), P_0.Diff.LoftBuildDays);
	}

	private void Method18413_A(Type867_b P_0, List<Type1095_e> P_1)
	{
		long num = ((Type841_x.Sim != null) ? Type841_x.Sim.DailyCosts : (from type1095_e in P_0.Upgrades.Select(Type1082_a.Method10208_c)
			where type1095_e != null
			select type1095_e).Sum((Type1095_e type1095_e) => type1095_e.DailyCost));
		int num2 = P_1.Count((Type1095_e type1095_e) => (Type841_x.Sim == null) ? P_0.Method6803_a(type1095_e.Id) : Type841_x.Sim.Method12350_aK(type1095_e.Id));
		string text = ((field17682_B == 2) ? Type870_c.Method6859_A("Direkrut: {0}/{1}", num2, P_1.Count) : ((field17682_B == 3) ? Type870_c.Method6859_A("Aktif: {0}/{1}", num2, P_1.Count) : Type870_c.Method6859_A("Dimiliki: {0}/{1}", num2, P_1.Count)));
		field17679_A.Text = text + ((num > 0) ? Type870_c.Method6859_A("   ·   Biaya harian: {0}", Type1077_y.Method10139_A(num)) : "");
	}

	private static void Method18414_A(Control P_0)
	{
		Callable.From(delegate
		{
			if (GodotObject.IsInstanceValid(P_0) && P_0.IsInsideTree())
			{
				Type1419_p.Method14089_A(P_0, 1.04f, 0.3f);
			}
		}).CallDeferred();
	}

	public override void _UnhandledKeyInput(InputEvent P_0)
	{
		if (P_0 is InputEventKey { Pressed: not false, Echo: false } inputEventKey && base.AcceptsKeys)
		{
			if (inputEventKey.Keycode == Key.U)
			{
				GetViewport().SetInputAsHandled();
				Method14116_C();
				return;
			}
			Key keycode = inputEventKey.Keycode;
			int num;
			if ((keycode == Key.Q || keycode == Key.Left) ? true : false)
			{
				num = -1;
			}
			else
			{
				Key keycode2 = inputEventKey.Keycode;
				bool flag = ((keycode2 == Key.E || keycode2 == Key.Right) ? true : false);
				num = (flag ? 1 : 0);
			}
			int num2 = num;
			if (num2 != 0)
			{
				GetViewport().SetInputAsHandled();
				Type841_x.Audio?.Method561_A("ui_tab", -4f);
				field17676_A.Method18085_A((field17682_B + num2 + field17687_A.Length) % field17687_A.Length);
				return;
			}
		}
		base._UnhandledKeyInput(P_0);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(13)
		{
			new MethodInfo(Type2164_A.field17694_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null),
			new MethodInfo(Type2164_A.field17695_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2164_A.field17696_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2164_A.field17697_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2164_A.field17698_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "level", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2164_A.field17699_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "total", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "reason", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2164_A.field17700_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "techId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2164_A.field17701_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2164_A.field17702_E, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "scroll", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2164_A.field17703_e, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2164_A.field17704_F, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "animate", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2164_A.field17705_f, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "card", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false)
			}, null),
			new MethodInfo(Type2164_A.field17706_G, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type2164_A.field17694_A && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2164_A.field17695_a && P_1.Count == 0)
		{
			Method18399_B();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2164_A.field17696_B && P_1.Count == 0)
		{
			_ExitTree();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2164_A.field17697_b && P_1.Count == 1)
		{
			Method18401_A(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2164_A.field17698_C && P_1.Count == 2)
		{
			Method18402_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<int>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2164_A.field17699_c && P_1.Count == 3)
		{
			Method18403_A(VariantUtils.ConvertTo<long>(in P_1[0]), VariantUtils.ConvertTo<long>(in P_1[1]), VariantUtils.ConvertTo<string>(in P_1[2]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2164_A.field17700_D && P_1.Count == 1)
		{
			Method18404_a(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2164_A.field17701_d && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2164_A.field17702_E && P_1.Count == 1)
		{
			Method18406_A(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2164_A.field17703_e && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method18407_b());
			return true;
		}
		if (method == Type2164_A.field17704_F && P_1.Count == 1)
		{
			Method18409_a(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2164_A.field17705_f && P_1.Count == 1)
		{
			Method18414_A(VariantUtils.ConvertTo<Control>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2164_A.field17706_G && P_1.Count == 1)
		{
			_UnhandledKeyInput(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method18418_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type2164_A.field17705_f && P_1.Count == 1)
		{
			Method18414_A(VariantUtils.ConvertTo<Control>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type2164_A.field17694_A)
		{
			return true;
		}
		if (method == Type2164_A.field17695_a)
		{
			return true;
		}
		if (method == Type2164_A.field17696_B)
		{
			return true;
		}
		if (method == Type2164_A.field17697_b)
		{
			return true;
		}
		if (method == Type2164_A.field17698_C)
		{
			return true;
		}
		if (method == Type2164_A.field17699_c)
		{
			return true;
		}
		if (method == Type2164_A.field17700_D)
		{
			return true;
		}
		if (method == Type2164_A.field17701_d)
		{
			return true;
		}
		if (method == Type2164_A.field17702_E)
		{
			return true;
		}
		if (method == Type2164_A.field17703_e)
		{
			return true;
		}
		if (method == Type2164_A.field17704_F)
		{
			return true;
		}
		if (method == Type2164_A.field17705_f)
		{
			return true;
		}
		if (method == Type2164_A.field17706_G)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type2165_a.field17710_b)
		{
			field17674_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type2165_a.field17711_C)
		{
			field17676_A = VariantUtils.ConvertTo<Type2096_w>(in value);
			return true;
		}
		if (name == Type2165_a.field17712_c)
		{
			field17677_A = VariantUtils.ConvertTo<ScrollContainer>(in value);
			return true;
		}
		if (name == Type2165_a.field17713_D)
		{
			field17678_A = VariantUtils.ConvertTo<GridContainer>(in value);
			return true;
		}
		if (name == Type2165_a.field17714_d)
		{
			field17679_A = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type2165_a.field17715_E)
		{
			field17680_a = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type2165_a.field17716_e)
		{
			field17681_A = VariantUtils.ConvertTo<PanelContainer>(in value);
			return true;
		}
		if (name == Type2165_a.field17717_F)
		{
			field17682_B = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type2165_a.field17718_f)
		{
			field17683_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2165_a.field17719_G)
		{
			field17684_A = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type2165_a.field17720_g)
		{
			field17688_A = VariantUtils.ConvertTo<VBoxContainer>(in value);
			return true;
		}
		if (name == Type2165_a.field17721_H)
		{
			field17689_A = VariantUtils.ConvertTo<Type1689_d>(in value);
			return true;
		}
		if (name == Type2165_a.field17722_h)
		{
			field17691_A = VariantUtils.ConvertTo<Type2155_a.Step>(in value);
			return true;
		}
		if (name == Type2165_a.field17723_I)
		{
			field17692_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2165_a.field17724_i)
		{
			field17693_A = VariantUtils.ConvertTo<ulong>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type2165_a.field17707_A)
		{
			value = VariantUtils.CreateFrom<int>(Tab);
			return true;
		}
		if (name == Type2165_a.field17708_a)
		{
			value = VariantUtils.CreateFrom<string>(GuideButton);
			return true;
		}
		if (name == Type2165_a.field17709_B)
		{
			value = VariantUtils.CreateFrom<Type1689_d>(Strip);
			return true;
		}
		if (name == Type2165_a.field17710_b)
		{
			value = VariantUtils.CreateFrom(in field17674_A);
			return true;
		}
		if (name == Type2165_a.field17711_C)
		{
			value = VariantUtils.CreateFrom(in field17676_A);
			return true;
		}
		if (name == Type2165_a.field17712_c)
		{
			value = VariantUtils.CreateFrom(in field17677_A);
			return true;
		}
		if (name == Type2165_a.field17713_D)
		{
			value = VariantUtils.CreateFrom(in field17678_A);
			return true;
		}
		if (name == Type2165_a.field17714_d)
		{
			value = VariantUtils.CreateFrom(in field17679_A);
			return true;
		}
		if (name == Type2165_a.field17715_E)
		{
			value = VariantUtils.CreateFrom(in field17680_a);
			return true;
		}
		if (name == Type2165_a.field17716_e)
		{
			value = VariantUtils.CreateFrom(in field17681_A);
			return true;
		}
		if (name == Type2165_a.field17717_F)
		{
			value = VariantUtils.CreateFrom(in field17682_B);
			return true;
		}
		if (name == Type2165_a.field17718_f)
		{
			value = VariantUtils.CreateFrom(in field17683_A);
			return true;
		}
		if (name == Type2165_a.field17719_G)
		{
			value = VariantUtils.CreateFrom(in field17684_A);
			return true;
		}
		if (name == Type2165_a.field17720_g)
		{
			value = VariantUtils.CreateFrom(in field17688_A);
			return true;
		}
		if (name == Type2165_a.field17721_H)
		{
			value = VariantUtils.CreateFrom(in field17689_A);
			return true;
		}
		if (name == Type2165_a.field17722_h)
		{
			value = VariantUtils.CreateFrom(in field17691_A);
			return true;
		}
		if (name == Type2165_a.field17723_I)
		{
			value = VariantUtils.CreateFrom(in field17692_a);
			return true;
		}
		if (name == Type2165_a.field17724_i)
		{
			value = VariantUtils.CreateFrom(in field17693_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, Type2165_a.field17710_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2165_a.field17711_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2165_a.field17712_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2165_a.field17713_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2165_a.field17714_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2165_a.field17715_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2165_a.field17716_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type2165_a.field17717_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type2165_a.field17707_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2165_a.field17718_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type2165_a.field17719_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2165_a.field17720_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2165_a.field17721_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type2165_a.field17722_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2165_a.field17723_I, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type2165_a.field17724_i, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type2165_a.field17708_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2165_a.field17709_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type2165_a.field17710_b, Variant.From(in field17674_A));
		P_0.AddProperty(Type2165_a.field17711_C, Variant.From(in field17676_A));
		P_0.AddProperty(Type2165_a.field17712_c, Variant.From(in field17677_A));
		P_0.AddProperty(Type2165_a.field17713_D, Variant.From(in field17678_A));
		P_0.AddProperty(Type2165_a.field17714_d, Variant.From(in field17679_A));
		P_0.AddProperty(Type2165_a.field17715_E, Variant.From(in field17680_a));
		P_0.AddProperty(Type2165_a.field17716_e, Variant.From(in field17681_A));
		P_0.AddProperty(Type2165_a.field17717_F, Variant.From(in field17682_B));
		P_0.AddProperty(Type2165_a.field17718_f, Variant.From(in field17683_A));
		P_0.AddProperty(Type2165_a.field17719_G, Variant.From(in field17684_A));
		P_0.AddProperty(Type2165_a.field17720_g, Variant.From(in field17688_A));
		P_0.AddProperty(Type2165_a.field17721_H, Variant.From(in field17689_A));
		P_0.AddProperty(Type2165_a.field17722_h, Variant.From(in field17691_A));
		P_0.AddProperty(Type2165_a.field17723_I, Variant.From(in field17692_a));
		P_0.AddProperty(Type2165_a.field17724_i, Variant.From(in field17693_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type2165_a.field17710_b, out var value))
		{
			field17674_A = value.As<int>();
		}
		if (P_0.TryGetProperty(Type2165_a.field17711_C, out var value2))
		{
			field17676_A = value2.As<Type2096_w>();
		}
		if (P_0.TryGetProperty(Type2165_a.field17712_c, out var value3))
		{
			field17677_A = value3.As<ScrollContainer>();
		}
		if (P_0.TryGetProperty(Type2165_a.field17713_D, out var value4))
		{
			field17678_A = value4.As<GridContainer>();
		}
		if (P_0.TryGetProperty(Type2165_a.field17714_d, out var value5))
		{
			field17679_A = value5.As<Label>();
		}
		if (P_0.TryGetProperty(Type2165_a.field17715_E, out var value6))
		{
			field17680_a = value6.As<Label>();
		}
		if (P_0.TryGetProperty(Type2165_a.field17716_e, out var value7))
		{
			field17681_A = value7.As<PanelContainer>();
		}
		if (P_0.TryGetProperty(Type2165_a.field17717_F, out var value8))
		{
			field17682_B = value8.As<int>();
		}
		if (P_0.TryGetProperty(Type2165_a.field17718_f, out var value9))
		{
			field17683_A = value9.As<bool>();
		}
		if (P_0.TryGetProperty(Type2165_a.field17719_G, out var value10))
		{
			field17684_A = value10.As<string>();
		}
		if (P_0.TryGetProperty(Type2165_a.field17720_g, out var value11))
		{
			field17688_A = value11.As<VBoxContainer>();
		}
		if (P_0.TryGetProperty(Type2165_a.field17721_H, out var value12))
		{
			field17689_A = value12.As<Type1689_d>();
		}
		if (P_0.TryGetProperty(Type2165_a.field17722_h, out var value13))
		{
			field17691_A = value13.As<Type2155_a.Step>();
		}
		if (P_0.TryGetProperty(Type2165_a.field17723_I, out var value14))
		{
			field17692_a = value14.As<bool>();
		}
		if (P_0.TryGetProperty(Type2165_a.field17724_i, out var value15))
		{
			field17693_A = value15.As<ulong>();
		}
	}

	[CompilerGenerated]
	private void Method18426_A(int P_0)
	{
		field17682_B = P_0;
		Method18409_a(true);
	}

	[CompilerGenerated]
	private bool Method18427_c()
	{
		if (field17690_A != null && field17682_B == 2 && base.AcceptsKeys)
		{
			return Time.GetTicksMsec() - field17693_A >= 320;
		}
		return false;
	}

	[CompilerGenerated]
	private Vector2 Method18428_A(Rect2 P_0)
	{
		if (!(GetViewportRect().Size.Y - P_0.End.Y >= 164f))
		{
			return Vector2.Up;
		}
		return Vector2.Down;
	}

	[CompilerGenerated]
	private void Method18429_D()
	{
		Type2155_a.Method18358_A();
		field17692_a = true;
	}

	[CompilerGenerated]
	private void Method18430_d()
	{
		Type2155_a.Method18359_a();
		field17692_a = true;
	}

	[CompilerGenerated]
	private void Method18431_E()
	{
		Type2181_g type2181_g = (GodotObject.IsInstanceValid(field17677_A) ? field17686_A.FirstOrDefault((Type2181_g P_0) => GodotObject.IsInstanceValid(P_0) && P_0.Def.Id == field17690_A?.UpgradeId) : null);
		if (type2181_g != null)
		{
			field17677_A.EnsureControlVisible(type2181_g);
		}
	}

	[CompilerGenerated]
	private bool Method18432_A(Type2181_g P_0)
	{
		if (GodotObject.IsInstanceValid(P_0))
		{
			return P_0.Def.Id == field17690_A?.UpgradeId;
		}
		return false;
	}

	[CompilerGenerated]
	private bool Method18433_a(Type2181_g P_0)
	{
		if (GodotObject.IsInstanceValid(P_0))
		{
			return P_0.Def.Id == field17690_A.UpgradeId;
		}
		return false;
	}
}
