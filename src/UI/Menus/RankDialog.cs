using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_D;
using Recovered_a;
using Recovered_c;
using Recovered_k;
using ServisJaya;
using ServisJaya.Shared.Wire;

namespace Recovered_L;

[ScriptPath("res://src/UI/Menus/RankDialog.cs")]
public class RankDialog : Type1422_Q
{
	public class Type1620_A : Type1423_A
	{
		public static readonly StringName field14806_A = "Build";

		public static readonly StringName field14807_a = "_ExitTree";

		public static readonly StringName field14808_B = "Fill";

		public static readonly StringName field14809_b = "Pick";

		public static readonly StringName field14810_C = "Ask";

		public static readonly StringName field14811_c = "FillServer";

		public static readonly StringName field14812_D = "SeasonLine";

		public static readonly StringName field14813_d = "ServerNote";

		public static readonly StringName field14814_E = "Message";

		public static readonly StringName field14815_e = "FillLocal";
	}

	public class Type1621_a : Type1424_a
	{
		public static readonly StringName field14816_A = "Loading";

		public static readonly StringName field14817_a = "LoadFailed";

		public static readonly StringName field14818_B = "_content";

		public static readonly StringName field14819_b = "_board";

		public static readonly StringName field14820_C = "_season";

		public static readonly StringName field14821_c = "_asked";

		public static readonly StringName field14822_D = "_serverFace";
	}

	public class Type1622_B : Type1425_B
	{
	}


	private VBoxContainer field14798_A;

	private int field14799_A;

	private string field14800_A = "sekarang";

	private int field14801_a;

	private bool field14802_A;

	[CompilerGenerated]
	private RankBoardResponse field14803_A;

	[CompilerGenerated]
	private bool field14804_a;

	[CompilerGenerated]
	private bool field14805_B;

	public RankBoardResponse Answer
	{
		[CompilerGenerated]
		get
		{
			return field14803_A;
		}
		[CompilerGenerated]
		private set
		{
			field14803_A = value;
		}
	}

	public bool Loading
	{
		[CompilerGenerated]
		get
		{
			return field14804_a;
		}
		[CompilerGenerated]
		private set
		{
			field14804_a = value;
		}
	}

	public bool LoadFailed
	{
		[CompilerGenerated]
		get
		{
			return field14805_B;
		}
		[CompilerGenerated]
		private set
		{
			field14805_B = value;
		}
	}

	public RankDialog()
	{
		field13976_A = 980f;
		field13975_B = true;
		field13980_a = "ui_cancel";
	}

	protected override void Virtual_A(VBoxContainer P_0)
	{
		P_0.AddThemeConstantOverride("separation", 14);
		P_0.AddChild(Type1613_A.Method15101_A(Type870_c.Method6855_b("PERINGKAT"), null, base.Method14116_C), forceReadableName: false, InternalMode.Disabled);
		field14798_A = Type1419_p.Method14078_a(12);
		P_0.AddChild(field14798_A, forceReadableName: false, InternalMode.Disabled);
		Method15134_a();
		Type792_W.A(Method15134_a);
		Type924_h.A(Method15134_a);
		Type953_N.A(Method15134_a);
	}

	public override void _ExitTree()
	{
		Type792_W.a(Method15134_a);
		Type924_h.a(Method15134_a);
		Type953_N.a(Method15134_a);
		base._ExitTree();
	}

	private void Method15134_a()
	{
		if (field14798_A == null || !GodotObject.IsInstanceValid(field14798_A))
		{
			return;
		}
		foreach (Node child in field14798_A.GetChildren())
		{
			field14798_A.RemoveChild(child);
			child.QueueFree();
		}
		if (Type953_N.On)
		{
			if (!field14802_A)
			{
				field14802_A = true;
				Method15136_B();
				Type953_N.Method7543_B();
			}
			Method15137_b();
		}
		else
		{
			field14802_A = false;
			Method15142_D();
		}
	}

	public void Method15135_A(int P_0, string P_1)
	{
		P_0 = Math.Clamp(P_0, 0, Type983_R.field8721_A.Length - 1);
		P_1 = ((P_1 == "semua") ? "semua" : "sekarang");
		if (P_0 != field14799_A || !(P_1 == field14800_A) || (!Loading && Answer == null))
		{
			field14799_A = P_0;
			field14800_A = P_1;
			Method15136_B();
			Method15134_a();
		}
	}

	private void Method15136_B()
	{
		int field14828_A = ++field14801_a;
		Answer = null;
		Loading = true;
		LoadFailed = false;
		Type953_N.Method7542_A(Type983_R.field8721_A[field14799_A].field8729_b, field14800_A, delegate(Type961_O P_0, RankBoardResponse P_1)
		{
			if (GodotObject.IsInstanceValid(this) && field14828_A == field14801_a)
			{
				Loading = false;
				Answer = P_1;
				LoadFailed = P_1 == null;
				Method15134_a();
			}
		});
	}

	private void Method15137_b()
	{
		Type983_R.Type984_A type984_A = Type983_R.field8721_A[field14799_A];
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(10);
		for (int i = 0; i < Type983_R.field8721_A.Length; i++)
		{
			int field14829_A = i;
			Type1446_h type1446_h = Type1419_p.Method14075_A(Type870_c.Method6855_b(Type983_R.field8721_A[i].field8727_a), (i == field14799_A) ? BtnStyle.Yellow : BtnStyle.Cream, 22, delegate
			{
				Method15135_A(field14829_A, field14800_A);
			});
			type1446_h.Name = "Tab_" + Type983_R.field8721_A[i].field8729_b;
			type1446_h.SizeFlagsHorizontal = SizeFlags.ExpandFill;
			hBoxContainer.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
		}
		field14798_A.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(10);
		Type1446_h type1446_h2 = Type1419_p.Method14075_A(Type870_c.Method6855_b("Musim Ini"), (field14800_A == "sekarang") ? BtnStyle.Dark : BtnStyle.Cream, 20, delegate
		{
			Method15135_A(field14799_A, "sekarang");
		});
		type1446_h2.Name = "Season_sekarang";
		type1446_h2.CustomMinimumSize = new Vector2(190f, 0f);
		hBoxContainer2.AddChild(type1446_h2, forceReadableName: false, InternalMode.Disabled);
		Type1446_h type1446_h3 = Type1419_p.Method14075_A(Type870_c.Method6855_b("Sepanjang Masa"), (field14800_A == "semua") ? BtnStyle.Dark : BtnStyle.Cream, 20, delegate
		{
			Method15135_A(field14799_A, "semua");
		});
		type1446_h3.Name = "Season_semua";
		type1446_h3.CustomMinimumSize = new Vector2(220f, 0f);
		hBoxContainer2.AddChild(type1446_h3, forceReadableName: false, InternalMode.Disabled);
		Label label = Type1419_p.Method14071_A(Method15138_C(), 20, Type1419_p.field13940_c, true, HorizontalAlignment.Right);
		label.Name = "SeasonLine";
		label.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		label.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		hBoxContainer2.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		field14798_A.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		field14798_A.AddChild(Type1419_p.Method14073_A(Type870_c.Method6855_b(type984_A.field8728_B), 20, Type1419_p.field13940_c), forceReadableName: false, InternalMode.Disabled);
		PanelContainer panelContainer = Type1419_p.Method14082_A(new Color(Type1419_p.field13937_B, 0.75f), 14, 10);
		panelContainer.Name = "Board";
		ScrollContainer scrollContainer = new ScrollContainer
		{
			HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
			FollowFocus = false,
			Name = "List",
			CustomMinimumSize = new Vector2(0f, 330f)
		};
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(4);
		vBoxContainer.Name = "Rows";
		vBoxContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		scrollContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		Type1419_p.Method14084_A(scrollContainer);
		panelContainer.AddChild(scrollContainer, forceReadableName: false, InternalMode.Disabled);
		field14798_A.AddChild(panelContainer, forceReadableName: false, InternalMode.Disabled);
		if (Loading)
		{
			vBoxContainer.AddChild(Method15140_A(Type870_c.Method6855_b("Memuat papan...")), forceReadableName: false, InternalMode.Disabled);
		}
		else if (Answer == null)
		{
			vBoxContainer.AddChild(Method15140_A(Type870_c.Method6855_b("Papan belum bisa dimuat. Periksa internet, lalu coba lagi.")), forceReadableName: false, InternalMode.Disabled);
		}
		else if (Answer.Top == null || Answer.Top.Count == 0)
		{
			vBoxContainer.AddChild(Method15140_A(Type870_c.Method6855_b("Belum ada yang masuk papan ini. Tutup toko dengan hasil bagus untuk jadi yang pertama.")), forceReadableName: false, InternalMode.Disabled);
		}
		else
		{
			foreach (RankEntry item in Answer.Top)
			{
				if (item != null)
				{
					vBoxContainer.AddChild(Method15141_A(type984_A, item, "Row_"), forceReadableName: false, InternalMode.Disabled);
				}
			}
			if (Answer.Me != null && Answer.Around != null && !Answer.Top.Exists((RankEntry P_0) => P_0?.Me ?? false))
			{
				Label label2 = Type1419_p.Method14071_A("...", 22, Type1419_p.field13941_D, true, HorizontalAlignment.Center);
				label2.Name = "Gap";
				vBoxContainer.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
				foreach (RankEntry item2 in Answer.Around)
				{
					if (item2 != null)
					{
						vBoxContainer.AddChild(Method15141_A(type984_A, item2, "Around_"), forceReadableName: false, InternalMode.Disabled);
					}
				}
			}
		}
		Label label3 = Type1419_p.Method14071_A((Loading || Answer == null) ? "" : ((Answer.Me != null) ? Type870_c.Method6859_A("Peringkatmu: #{0} dengan {1}", Type1077_y.Method10140_a(Answer.Me.Rank), type984_A.field8733_A(Answer.Me.Score)) : Type870_c.Method6855_b("Kamu belum punya skor di papan ini.")), 24, (Answer?.Me != null) ? Type1419_p.field13946_f : Type1419_p.field13940_c, true, HorizontalAlignment.Left);
		label3.Name = "Me";
		field14798_A.AddChild(label3, forceReadableName: false, InternalMode.Disabled);
		Label label4 = Type1419_p.Method14073_A(Method15139_c(), 20, Type1419_p.field13941_D);
		label4.Name = "Note";
		field14798_A.AddChild(label4, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer3 = Type1419_p.Method14077_A(16);
		Label label5 = Type1419_p.Method14071_A((Type953_N.MyName.Length > 0) ? Type870_c.Method6859_A("Nama di papan: {0}", Type953_N.MyName) : Type870_c.Method6855_b("Nama di papan belum diatur."), 22, Type1419_p.field13939_C, true, HorizontalAlignment.Left);
		label5.Name = "Name";
		label5.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		label5.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		label5.ClipText = true;
		hBoxContainer3.AddChild(label5, forceReadableName: false, InternalMode.Disabled);
		if (LoadFailed)
		{
			Type1446_h type1446_h4 = Type1419_p.Method14075_A(Type870_c.Method6855_b("Coba Lagi"), BtnStyle.Yellow, 26, delegate
			{
				Method15136_B();
				Method15134_a();
			});
			type1446_h4.Name = "Retry";
			type1446_h4.CustomMinimumSize = new Vector2(190f, 0f);
			hBoxContainer3.AddChild(type1446_h4, forceReadableName: false, InternalMode.Disabled);
		}
		Type1446_h type1446_h5 = Type1419_p.Method14075_A(Type870_c.Method6855_b("Ganti Nama"), BtnStyle.Cream, 26, delegate
		{
			new Type1627_r(delegate
			{
				if (GodotObject.IsInstanceValid(this))
				{
					Method15136_B();
					Method15134_a();
				}
			}).Method14110_B();
		});
		type1446_h5.Name = "Rename";
		type1446_h5.CustomMinimumSize = new Vector2(210f, 0f);
		hBoxContainer3.AddChild(type1446_h5, forceReadableName: false, InternalMode.Disabled);
		Type1446_h type1446_h6 = Type1419_p.Method14075_A(Type870_c.Method6855_b("Tutup"), BtnStyle.Cream, 26, base.Method14116_C);
		type1446_h6.field14069_A = null;
		type1446_h6.CustomMinimumSize = new Vector2(150f, 0f);
		hBoxContainer3.AddChild(type1446_h6, forceReadableName: false, InternalMode.Disabled);
		field14798_A.AddChild(hBoxContainer3, forceReadableName: false, InternalMode.Disabled);
	}

	private string Method15138_C()
	{
		if (field14800_A == "semua")
		{
			return Type870_c.Method6855_b("Semua musim digabung");
		}
		RankSeasonInfo rankSeasonInfo = Answer?.Season;
		if (rankSeasonInfo == null)
		{
			return "";
		}
		long num = rankSeasonInfo.EndsAt - Type924_h.Now;
		string text = ((num <= 0) ? Type870_c.Method6859_A("Musim {0}", rankSeasonInfo.Number) : ((num < 86400) ? Type870_c.Method6859_A("Musim {0}, berakhir hari ini", rankSeasonInfo.Number) : Type870_c.Method6859_A("Musim {0}, berakhir {1} hari lagi", rankSeasonInfo.Number, num / 86400)));
		if (!string.IsNullOrEmpty(rankSeasonInfo.Sponsor))
		{
			return Type870_c.Method6859_A("{0} · didukung {1}", text, rankSeasonInfo.Sponsor);
		}
		return text;
	}

	private static string Method15139_c()
	{
		if (Type914_G.Provider == null)
		{
			return Type870_c.Method6855_b("Di perangkat ini papan hanya bisa dilihat. Skor dikirim dari game di HP.");
		}
		int waiting = Type953_N.Waiting;
		if (waiting > 0)
		{
			return Type870_c.Method6859_A("{0} hari belum terkirim. Dikirim otomatis saat internet tersambung.", waiting);
		}
		return Type870_c.Method6855_b("Hasil tiap hari dikirim saat toko tutup, dan skornya dihitung server. Yang tampil adalah toko terbaikmu.");
	}

	private static Control Method15140_A(string P_0)
	{
		Label label = Type1419_p.Method14073_A(P_0, 22, Type1419_p.field13940_c);
		label.Name = "Message";
		label.HorizontalAlignment = HorizontalAlignment.Center;
		return Type1419_p.Method14079_A(label, 12, 40, 12, 40);
	}

	private static Control Method15141_A(Type983_R.Type984_A P_0, RankEntry P_1, string P_2)
	{
		PanelContainer panelContainer = Type1419_p.Method14082_A(P_1.Me ? new Color(Type1419_p.field13943_E, 0.55f) : new Color(Type1419_p.field13936_a, 0.6f), 8, 6);
		panelContainer.Name = P_2 + P_1.Rank;
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(12);
		panelContainer.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		Label label = Type1419_p.Method14071_A("#" + Type1077_y.Method10140_a(P_1.Rank), 22, (P_1.Rank <= 3) ? Type1419_p.field13948_g : Type1419_p.field13940_c, true, HorizontalAlignment.Right);
		label.CustomMinimumSize = new Vector2(78f, 0f);
		hBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		Label label2 = Type1419_p.Method14071_A(P_1.Me ? Type870_c.Method6859_A("{0} (kamu)", P_1.Name ?? "") : (P_1.Name ?? ""), 22, Type1419_p.field13939_C, P_1.Me, HorizontalAlignment.Left);
		label2.Name = "Who";
		label2.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		label2.ClipText = true;
		hBoxContainer.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
		Label label3 = Type1419_p.Method14071_A(P_0.field8733_A(P_1.Score), 22, Type1419_p.field13939_C, true, HorizontalAlignment.Right);
		label3.Name = "Score";
		label3.CustomMinimumSize = new Vector2(230f, 0f);
		hBoxContainer.AddChild(label3, forceReadableName: false, InternalMode.Disabled);
		return panelContainer;
	}

	private void Method15142_D()
	{
		bool flag = Type792_W.Games != null;
		bool gamesChecking = Type792_W.GamesChecking;
		bool flag2 = Type924_h.Method7175_a("rank");
		field14798_A.AddChild(Type1419_p.Method14073_A((flag2 && !flag) ? Type870_c.Method6855_b("Bandingkan tokomu dengan pemain lain. Yang dipasang di papan adalah toko terbaikmu.") : Type870_c.Method6855_b("Bandingkan tokomu dengan pemain lain lewat Google Play Games. Yang dipasang di papan adalah rekor terbaik dari semua slot simpananmu."), 24, Type1419_p.field13940_c), forceReadableName: false, InternalMode.Disabled);
		Type983_R.Type984_A[] field8721_A = Type983_R.field8721_A;
		foreach (Type983_R.Type984_A type984_A in field8721_A)
		{
			long num = Type983_R.Method7746_A(type984_A);
			PanelContainer panelContainer = Type1419_p.Method14082_A(new Color(Type1419_p.field13937_B, 0.75f), 14);
			panelContainer.Name = "Board_" + type984_A.field8726_A;
			HBoxContainer hBoxContainer = Type1419_p.Method14077_A(18);
			panelContainer.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
			VBoxContainer vBoxContainer = Type1419_p.Method14078_a(4);
			vBoxContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
			vBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b(type984_A.field8727_a), 27, Type1419_p.field13939_C, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			vBoxContainer.AddChild(Type1419_p.Method14073_A(Type870_c.Method6855_b(type984_A.field8728_B), 20, Type1419_p.field13940_c), forceReadableName: false, InternalMode.Disabled);
			hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
			Label label = Type1419_p.Method14071_A((num > 0) ? type984_A.field8733_A(num) : Type870_c.Method6855_b("belum ada"), 27, (num > 0) ? Type1419_p.field13946_f : Type1419_p.field13941_D, true, HorizontalAlignment.Right);
			label.Name = "Value";
			label.CustomMinimumSize = new Vector2(250f, 0f);
			label.SizeFlagsVertical = SizeFlags.ShrinkCenter;
			hBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
			field14798_A.AddChild(panelContainer, forceReadableName: false, InternalMode.Disabled);
		}
		Label label2 = Type1419_p.Method14073_A((flag2 && !flag) ? Type870_c.Method6855_b("Masuk dengan Google lewat kartu di pojok layar judul supaya tokomu ikut papan peringkat.") : ((!flag) ? Type870_c.Method6855_b("Papan peringkat hanya ada di versi Android dengan Google Play Games.") : ((!Type983_R.Configured) ? Type870_c.Method6855_b("Papan peringkat belum dibuka di versi ini. Rekormu tetap dicatat dan dikirim begitu papan tersedia.") : (gamesChecking ? Type870_c.Method6855_b("Sedang menyambung ke Google Play Games...") : (Type792_W.GamesSignedIn ? Type870_c.Method6855_b("Skor dikirim tiap toko tutup. Poin dihitung sejak fitur peringkat ada, jadi servisan sebelum itu tidak ikut.") : Type870_c.Method6855_b("Masuk ke Google Play Games dulu supaya rekormu dikirim ke papan peringkat."))))), 20, Type1419_p.field13941_D);
		label2.Name = "Note";
		field14798_A.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(16);
		hBoxContainer2.Alignment = BoxContainer.AlignmentMode.End;
		Type1446_h type1446_h = Type1419_p.Method14075_A(Type870_c.Method6855_b("Tutup"), BtnStyle.Cream, 28, base.Method14116_C);
		type1446_h.field14069_A = null;
		type1446_h.CustomMinimumSize = new Vector2(170f, 0f);
		hBoxContainer2.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
		Type1446_h type1446_h2 = null;
		if (Type983_R.Online)
		{
			type1446_h2 = Type1419_p.Method14075_A(Type870_c.Method6855_b("Lihat Papan Peringkat"), BtnStyle.Yellow, 28, Type983_R.Method7747_B);
		}
		else if (flag && Type983_R.Configured && gamesChecking)
		{
			type1446_h2 = Type1419_p.Method14075_A(Type870_c.Method6855_b("Menyambung..."));
			type1446_h2.Disabled = true;
		}
		else if (flag && Type983_R.Configured)
		{
			type1446_h2 = Type1419_p.Method14075_A(Type870_c.Method6855_b("Masuk dengan Google Play Games"), BtnStyle.Yellow, 28, Type792_W.Method6049_e);
		}
		if (type1446_h2 != null)
		{
			type1446_h2.Name = "Main";
			type1446_h2.CustomMinimumSize = new Vector2(280f, 0f);
			hBoxContainer2.AddChild(type1446_h2, forceReadableName: false, InternalMode.Disabled);
		}
		field14798_A.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(10)
		{
			new MethodInfo(Type1620_A.field14806_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null),
			new MethodInfo(Type1620_A.field14807_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1620_A.field14808_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1620_A.field14809_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "board", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "season", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1620_A.field14810_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1620_A.field14811_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1620_A.field14812_D, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1620_A.field14813_d, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, null, null),
			new MethodInfo(Type1620_A.field14814_E, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1620_A.field14815_e, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1620_A.field14806_A && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1620_A.field14807_a && P_1.Count == 0)
		{
			_ExitTree();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1620_A.field14808_B && P_1.Count == 0)
		{
			Method15134_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1620_A.field14809_b && P_1.Count == 2)
		{
			Method15135_A(VariantUtils.ConvertTo<int>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1620_A.field14810_C && P_1.Count == 0)
		{
			Method15136_B();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1620_A.field14811_c && P_1.Count == 0)
		{
			Method15137_b();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1620_A.field14812_D && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method15138_C());
			return true;
		}
		if (method == Type1620_A.field14813_d && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method15139_c());
			return true;
		}
		if (method == Type1620_A.field14814_E && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method15140_A(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type1620_A.field14815_e && P_1.Count == 0)
		{
			Method15142_D();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method15145_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1620_A.field14813_d && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method15139_c());
			return true;
		}
		if (method == Type1620_A.field14814_E && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method15140_A(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1620_A.field14806_A)
		{
			return true;
		}
		if (method == Type1620_A.field14807_a)
		{
			return true;
		}
		if (method == Type1620_A.field14808_B)
		{
			return true;
		}
		if (method == Type1620_A.field14809_b)
		{
			return true;
		}
		if (method == Type1620_A.field14810_C)
		{
			return true;
		}
		if (method == Type1620_A.field14811_c)
		{
			return true;
		}
		if (method == Type1620_A.field14812_D)
		{
			return true;
		}
		if (method == Type1620_A.field14813_d)
		{
			return true;
		}
		if (method == Type1620_A.field14814_E)
		{
			return true;
		}
		if (method == Type1620_A.field14815_e)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1621_a.field14816_A)
		{
			Loading = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1621_a.field14817_a)
		{
			LoadFailed = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1621_a.field14818_B)
		{
			field14798_A = VariantUtils.ConvertTo<VBoxContainer>(in value);
			return true;
		}
		if (name == Type1621_a.field14819_b)
		{
			field14799_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type1621_a.field14820_C)
		{
			field14800_A = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type1621_a.field14821_c)
		{
			field14801_a = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type1621_a.field14822_D)
		{
			field14802_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		bool from;
		if (name == Type1621_a.field14816_A)
		{
			from = Loading;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1621_a.field14817_a)
		{
			from = LoadFailed;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1621_a.field14818_B)
		{
			value = VariantUtils.CreateFrom(in field14798_A);
			return true;
		}
		if (name == Type1621_a.field14819_b)
		{
			value = VariantUtils.CreateFrom(in field14799_A);
			return true;
		}
		if (name == Type1621_a.field14820_C)
		{
			value = VariantUtils.CreateFrom(in field14800_A);
			return true;
		}
		if (name == Type1621_a.field14821_c)
		{
			value = VariantUtils.CreateFrom(in field14801_a);
			return true;
		}
		if (name == Type1621_a.field14822_D)
		{
			value = VariantUtils.CreateFrom(in field14802_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type1621_a.field14818_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1621_a.field14819_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1621_a.field14820_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1621_a.field14821_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1621_a.field14822_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1621_a.field14816_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1621_a.field14817_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1621_a.field14816_A, Variant.From<bool>(Loading));
		P_0.AddProperty(Type1621_a.field14817_a, Variant.From<bool>(LoadFailed));
		P_0.AddProperty(Type1621_a.field14818_B, Variant.From(in field14798_A));
		P_0.AddProperty(Type1621_a.field14819_b, Variant.From(in field14799_A));
		P_0.AddProperty(Type1621_a.field14820_C, Variant.From(in field14800_A));
		P_0.AddProperty(Type1621_a.field14821_c, Variant.From(in field14801_a));
		P_0.AddProperty(Type1621_a.field14822_D, Variant.From(in field14802_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1621_a.field14816_A, out var value))
		{
			Loading = value.As<bool>();
		}
		if (P_0.TryGetProperty(Type1621_a.field14817_a, out var value2))
		{
			LoadFailed = value2.As<bool>();
		}
		if (P_0.TryGetProperty(Type1621_a.field14818_B, out var value3))
		{
			field14798_A = value3.As<VBoxContainer>();
		}
		if (P_0.TryGetProperty(Type1621_a.field14819_b, out var value4))
		{
			field14799_A = value4.As<int>();
		}
		if (P_0.TryGetProperty(Type1621_a.field14820_C, out var value5))
		{
			field14800_A = value5.As<string>();
		}
		if (P_0.TryGetProperty(Type1621_a.field14821_c, out var value6))
		{
			field14801_a = value6.As<int>();
		}
		if (P_0.TryGetProperty(Type1621_a.field14822_D, out var value7))
		{
			field14802_A = value7.As<bool>();
		}
	}

	[CompilerGenerated]
	private void Method15152_d()
	{
		Method15135_A(field14799_A, "sekarang");
	}

	[CompilerGenerated]
	private void Method15153_E()
	{
		Method15135_A(field14799_A, "semua");
	}

	[CompilerGenerated]
	private void Method15154_e()
	{
		Method15136_B();
		Method15134_a();
	}

	[CompilerGenerated]
	private void Method15155_F()
	{
		new Type1627_r(delegate
		{
			if (GodotObject.IsInstanceValid(this))
			{
				Method15136_B();
				Method15134_a();
			}
		}).Method14110_B();
	}

	[CompilerGenerated]
	private void Method15156_f()
	{
		if (GodotObject.IsInstanceValid(this))
		{
			Method15136_B();
			Method15134_a();
		}
	}
}
