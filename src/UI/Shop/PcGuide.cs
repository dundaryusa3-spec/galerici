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
using Recovered_M;
using Recovered_a;
using Recovered_b;
using Recovered_c;
using Recovered_k;
using Recovered_r;
using ServisJaya;

namespace Recovered_D;

[ScriptPath("res://src/UI/Shop/PcGuide.cs")]
public class PcGuide : Control
{
	public class Type1922_A : MethodName
	{
		public static readonly StringName field16466_A = "Wanted";

		public static readonly StringName field16467_a = "_Ready";

		public static readonly StringName field16468_B = "Finish";

		public static readonly StringName field16469_b = "_Process";

		public static readonly StringName field16470_C = "Resolve";

		public static readonly StringName field16471_c = "PointBack";

		public static readonly StringName field16472_D = "Valid";

		public static readonly StringName field16473_d = "PlaceCard";

		public static readonly StringName field16474_E = "LocalRect";

		public static readonly StringName field16475_e = "_Draw";
	}

	public class Type1923_a : PropertyName
	{
		public static readonly StringName field16476_A = "Target";

		public static readonly StringName field16477_a = "StepId";

		public static readonly StringName field16478_B = "SkipButton";

		public static readonly StringName field16479_b = "_panel";

		public static readonly StringName field16480_C = "_card";

		public static readonly StringName field16481_c = "_title";

		public static readonly StringName field16482_D = "_text";

		public static readonly StringName field16483_d = "_t";
	}

	public class Type1924_B : SignalName
	{
	}

	public const string field16454_A = "pc_tour_done";

	public static bool field16455_A;

	[CompilerGenerated]
	private Control field16456_A;

	[CompilerGenerated]
	private string field16457_a = "";

	[CompilerGenerated]
	private readonly Dictionary<string, string> field16458_A;

	[CompilerGenerated]
	private Type1446_h field16459_A;

	private readonly PcShopPanel field16460_A;

	private readonly List<PcSlot> field16461_A = new List<PcSlot>();

	private Type2088_v field16462_A;

	private Label field16463_A;

	private Label field16464_a;

	private float field16465_A;

	public static bool Enabled
	{
		get
		{
			if (!Type1045_v.Active || field16455_A)
			{
				return Type841_x.Settings?.ShowTutorial ?? false;
			}
			return false;
		}
	}

	public Control Target
	{
		[CompilerGenerated]
		get
		{
			return field16456_A;
		}
		[CompilerGenerated]
		private set
		{
			field16456_A = value;
		}
	}

	public string StepId
	{
		[CompilerGenerated]
		get
		{
			return field16457_a;
		}
		[CompilerGenerated]
		private set
		{
			field16457_a = value;
		}
	}

	public Dictionary<string, string> Answer
	{
		[CompilerGenerated]
		get
		{
			return field16458_A;
		}
	}

	public Type1446_h SkipButton
	{
		[CompilerGenerated]
		get
		{
			return field16459_A;
		}
		[CompilerGenerated]
		private set
		{
			field16459_A = value;
		}
	}

	private static string Tap
	{
		get
		{
			if (!Type976_p.IsMobile)
			{
				return Type870_c.Method6855_b("Klik");
			}
			return Type870_c.Method6855_b("Ketuk");
		}
	}

	public static bool Method16969_A(PcShopPanel P_0)
	{
		if (Enabled && Type841_x.State != null && !Type841_x.State.Method6804_B("pc_tour_done"))
		{
			Type863_A job = P_0.Job;
			if (job != null)
			{
				Type1316_w pc = job.Pc;
				string text;
				if (pc != null && !pc.Own && Type841_x.Sim.Method12056_F(P_0.Job) == PcStage.Design)
				{
					return Type841_x.Sim.Method12045_C(out text);
				}
			}
		}
		return false;
	}

	public PcGuide(PcShopPanel P_0)
	{
		field16460_A = P_0;
		Type1218_G sim = Type841_x.Sim;
		Type1316_w pc = P_0.Job.Pc;
		List<Type1156_r> list = pc.NeedDefs.ToList();
		Func<Type1151_q, long> func = sim.Method12051_A;
		field16458_A = Type1142_Q.Method10945_A(list, pc.Budget, pc.Brand, func) ?? Type1142_Q.Method10946_A(list, false, pc.Brand, func) ?? new Dictionary<string, string>();
		PcSlot[] array = new PcSlot[9]
		{
			PcSlot.Mobo,
			PcSlot.Cpu,
			PcSlot.Ram,
			PcSlot.Storage,
			PcSlot.Gpu,
			PcSlot.Cooler,
			PcSlot.Psu,
			PcSlot.Case,
			PcSlot.Fan
		};
		foreach (PcSlot pcSlot in array)
		{
			if (sim.Method12049_A(pcSlot) && Answer.Method10881_A(pcSlot) != null)
			{
				field16461_A.Add(pcSlot);
			}
		}
		base.Name = "PcGuide";
	}

	public override void _Ready()
	{
		SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect, LayoutPresetMode.Minsize);
		base.MouseFilter = MouseFilterEnum.Ignore;
		base.ZIndex = 20;
		field16462_A = new Type2088_v
		{
			field17398_A = 14,
			field17399_a = 12,
			field17400_B = 10,
			field17401_b = 8,
			field17396_A = Type1419_p.field13956_k,
			field17407_b = true
		};
		field16462_A.Accent = Type1419_p.field13943_E;
		field16462_A.CustomMinimumSize = new Vector2(430f, 0f);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(6);
		field16462_A.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		field16463_A = Type1419_p.Method14071_A("", 21, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true);
		vBoxContainer.AddChild(field16463_A, forceReadableName: false, InternalMode.Disabled);
		field16464_a = Type1419_p.Method14073_A("", 18, Type1419_p.field13939_C);
		field16464_a.CustomMinimumSize = new Vector2(400f, 0f);
		vBoxContainer.AddChild(field16464_a, forceReadableName: false, InternalMode.Disabled);
		SkipButton = Type1419_p.Method14075_A(Type870_c.Method6855_b("Lewati Panduan"), BtnStyle.Cream, 16, Method16979_A);
		SkipButton.Name = "GuideSkip";
		SkipButton.SizeFlagsHorizontal = SizeFlags.ShrinkEnd;
		vBoxContainer.AddChild(SkipButton, forceReadableName: false, InternalMode.Disabled);
		AddChild(field16462_A, forceReadableName: false, InternalMode.Disabled);
	}

	public void Method16979_A()
	{
		Type841_x.State?.Method6805_A("pc_tour_done");
		Target = null;
		QueueFree();
	}

	public override void _Process(double P_0)
	{
		field16465_A += (float)P_0;
		string stepId = StepId;
		Method16981_a();
		if (StepId != stepId && Target is Type1946_J && field16460_A.CatalogScroll != null && GodotObject.IsInstanceValid(field16460_A.CatalogScroll))
		{
			field16460_A.CatalogScroll.EnsureControlVisible(Target);
		}
		field16462_A.Visible = Target != null;
		if (Target != null)
		{
			Method16987_b();
		}
		QueueRedraw();
	}

	private void Method16981_a()
	{
		Target = null;
		PcPage page = field16460_A.Page;
		bool flag = (uint)(page - 7) <= 1u;
		if (flag || field16460_A.Job == null)
		{
			StepId = "";
			return;
		}
		foreach (PcSlot item in field16461_A)
		{
			Type1151_q type1151_q = Answer.Method10881_A(item);
			if (field16460_A.Parts.Method10881_A(item)?.Id == type1151_q.Id)
			{
				continue;
			}
			switch (page)
			{
			case PcPage.Build:
				StepId = "slot:" + item;
				Target = Method16984_A(field16460_A.field16510_A.GetValueOrDefault(item));
				(field16463_A.Text, field16464_a.Text) = Method16985_A(item);
				return;
			case PcPage.Catalog:
				if (field16460_A.Slot == item)
				{
					StepId = "part:" + type1151_q.Id;
					Target = Method16984_A(field16460_A.field16511_A.GetValueOrDefault(type1151_q.Id));
					(field16463_A.Text, field16464_a.Text) = Method16986_A(item, type1151_q);
					return;
				}
				break;
			}
			Method16982_B();
			return;
		}
		Type1323_Z type1323_Z = field16460_A.Method17091_g();
		switch (page)
		{
		case PcPage.Build:
			StepId = "order";
			Target = Method16984_A(field16460_A.CheckoutButton);
			field16463_A.Text = Type870_c.Method6855_b("Pesan komponennya");
			field16464_a.Text = type1323_Z.field13068_A ?? Type870_c.Method6859_A("Rakitan lengkap dan semuanya cocok dengan motherboard. {0} Pesan untuk memilih pengiriman.", Tap);
			break;
		case PcPage.Order:
			StepId = "confirm";
			Target = Method16984_A(field16460_A.OrderButton);
			field16463_A.Text = Type870_c.Method6855_b("Pesan Sekarang");
			field16464_a.Text = type1323_Z.field13068_A ?? Type870_c.Method6859_A("{0} keluar sekarang, paketnya diantar kurir ke konter. Setelah semua paket tiba, rakit di meja kerja.", Type1077_y.Method10139_A(type1323_Z.PayNow));
			break;
		default:
			Method16982_B();
			break;
		}
	}

	private void Method16982_B()
	{
		StepId = "back";
		Target = Method16984_A(field16460_A.BackButton);
		field16463_A.Text = Type870_c.Method6855_b("Kembali ke Rakitan");
		field16464_a.Text = Type870_c.Method6859_A("Sudah selesai melihat-lihat? {0} Kembali untuk melanjutkan rakitannya.", Tap);
	}

	private static Control Method16984_A(Control P_0)
	{
		if (P_0 == null || !GodotObject.IsInstanceValid(P_0) || !P_0.IsInsideTree() || !P_0.IsVisibleInTree())
		{
			return null;
		}
		return P_0;
	}

	private (string, string) Method16985_A(PcSlot P_0)
	{
		int value = field16461_A.IndexOf(P_0) + 1;
		string text = Type870_c.Method6855_b(Type1152_R.Method11068_a(P_0));
		string item = $"{value}. {text}";
		string text2 = Type870_c.Method6859_A(" {0} baris {1}.", Tap, text);
		return P_0 switch
		{
			PcSlot.Mobo => (item, Type870_c.Method6855_b("Mulai dari motherboard: semua komponen lain harus cocok dengan lembar spesifikasinya.") + text2), 
			PcSlot.Cpu => (item, Type870_c.Method6855_b("Sekarang prosesor. Soketnya harus sama dengan soket di lembar spesifikasi.") + text2), 
			PcSlot.Ram => (item, Type870_c.Method6855_b("RAM mengikuti baris Jenis RAM di lembar spesifikasi.") + text2), 
			PcSlot.Storage => (item, Type870_c.Method6855_b("Penyimpanan: SSD NVMe butuh slot M.2, SSD SATA dan harddisk butuh port SATA.") + text2), 
			PcSlot.Gpu => (item, Type870_c.Method6855_b("Kartu grafis menentukan FPS di game.") + text2), 
			PcSlot.Cooler => (item, Type870_c.Method6855_b("Pendingin harus sanggup membuang panas CPU dan punya braket soketnya.") + text2), 
			PcSlot.Psu => (item, Type870_c.Method6855_b("PSU harus memberi daya lebih dari kebutuhan, dengan colokan yang diminta.") + text2), 
			PcSlot.Case => (item, Type870_c.Method6855_b("Casing harus menerima ukuran papan dan panjang kartu grafisnya.") + text2), 
			_ => (item, text2.TrimStart()), 
		};
	}

	private (string, string) Method16986_A(PcSlot P_0, Type1151_q P_1)
	{
		List<Type1156_r> source = field16460_A.Job.Pc.NeedDefs.ToList();
		string text = string.Join(Type870_c.Method6855_b(" dan "), source.Select((Type1156_r type1156_r) => Type870_c.Method6855_b(type1156_r.Name)));
		Type1151_q type1151_q = Answer.Method10881_A(PcSlot.Mobo);
		Type1151_q type1151_q2 = Answer.Method10881_A(PcSlot.Cpu);
		string item = Type870_c.Method6859_A("Pilih {0}", P_1.Full);
		switch (P_0)
		{
		case PcSlot.Mobo:
			return (item, Type870_c.Method6859_A("Soket {0} berarti CPU {1}, dan slotnya {2}. Papan ini cukup untuk {3} dan menyisakan budget untuk komponen lain.", Type1152_R.Method11073_a(P_1.Socket), (P_1.Socket == "LGA17") ? "Intul" : "Amb", P_1.RamType, text));
		case PcSlot.Cpu:
			return (item, Type870_c.Method6859_A("Lembar spesifikasi: Soket CPU {0}. CPU ini bersoket sama. Skornya {1}; pesanan butuh {2} (minimum) sampai {3} (rekomendasi).", Type1152_R.Method11073_a(type1151_q.Socket), P_1.Score, source.Max((Type1156_r type1156_r) => type1156_r.MinCpu), source.Max((Type1156_r type1156_r) => type1156_r.CpuRec)) + ((Answer.Method10881_A(PcSlot.Gpu) == null) ? Type870_c.Method6859_A(" Grafis bawaannya (skor {0}) sudah cukup, jadi tanpa kartu grafis.", P_1.Igpu) : ""));
		case PcSlot.Ram:
			return (item, (P_1.Sticks == 2) ? Type870_c.Method6859_A("Lembar spesifikasi: Jenis RAM {0}, maks {1} MHz. Kit ini {2} {3} MHz, {4} GB dalam {5} keping (dual channel). Pesanan butuh {6} sampai {7} GB.", type1151_q.RamType, type1151_q.RamMaxSpeed, P_1.RamType, P_1.Speed, P_1.Gb, P_1.Sticks, source.Max((Type1156_r type1156_r) => type1156_r.RamMin), source.Max((Type1156_r type1156_r) => type1156_r.RamRec)) : Type870_c.Method6859_A("Lembar spesifikasi: Jenis RAM {0}, maks {1} MHz. Kit ini {2} {3} MHz, {4} GB dalam {5} keping. Pesanan butuh {6} sampai {7} GB.", type1151_q.RamType, type1151_q.RamMaxSpeed, P_1.RamType, P_1.Speed, P_1.Gb, P_1.Sticks, source.Max((Type1156_r type1156_r) => type1156_r.RamMin), source.Max((Type1156_r type1156_r) => type1156_r.RamRec)));
		case PcSlot.Storage:
			return (item, (P_1.IsM2 ? Type870_c.Method6859_A("Lembar spesifikasi: Slot M.2 ada {0}. SSD NVMe ini dipasang di sana.", type1151_q.M2Slots) : Type870_c.Method6859_A("Lembar spesifikasi: Port SATA ada {0}. Disk ini dicolok ke sana.", type1151_q.SataPorts)) + (source.Any((Type1156_r type1156_r) => type1156_r.Ssd) ? Type870_c.Method6859_A(" Isinya {0} GB; pesanan butuh {1} GB, dan harus SSD.", P_1.Gb, source.Max((Type1156_r type1156_r) => type1156_r.GbMin)) : Type870_c.Method6859_A(" Isinya {0} GB; pesanan butuh {1} GB.", P_1.Gb, source.Max((Type1156_r type1156_r) => type1156_r.GbMin))));
		case PcSlot.Gpu:
			return (item, (P_1.Plugs > 0) ? Type870_c.Method6859_A("Pesanan butuh grafis skor {0} (minimum) sampai {1} (rekomendasi). Kartu ini skornya {2}, dan minta {3} colokan PCIe dari PSU.", source.Max((Type1156_r type1156_r) => type1156_r.MinGpu), source.Max((Type1156_r type1156_r) => type1156_r.GpuRec), P_1.Score, P_1.Plugs) : Type870_c.Method6859_A("Pesanan butuh grafis skor {0} (minimum) sampai {1} (rekomendasi). Kartu ini skornya {2}, tanpa kabel daya.", source.Max((Type1156_r type1156_r) => type1156_r.MinGpu), source.Max((Type1156_r type1156_r) => type1156_r.GpuRec), P_1.Score));
		case PcSlot.Cooler:
			return (item, (P_1.Id == "cool_box") ? Type870_c.Method6859_A("CPU ini membawa pendingin di kotaknya, sanggup {0} W untuk panas {1} W. Tidak perlu beli lagi.", type1151_q2.BoxCooler, type1151_q2.Tdp) : Type870_c.Method6859_A("Panas CPU {0} W. Pendingin ini sanggup {1} W dan membawa braket soket {2}.", type1151_q2.Tdp, P_1.Cap, Type1152_R.Method11073_a(type1151_q.Socket)));
		case PcSlot.Psu:
		{
			Type1151_q type1151_q4 = Answer.Method10881_A(PcSlot.Gpu);
			return (item, (type1151_q4 != null && type1151_q4.Plugs > 0) ? Type870_c.Method6859_A("Komputer ini butuh sekitar {0} W. PSU {1} W menyisakan cadangan lebih dari seperempat dan punya {2} colokan PCIe (kartu grafis minta {3}).", Answer.Method10887_C(), P_1.Watt, P_1.Plugs, type1151_q4.Plugs) : Type870_c.Method6859_A("Komputer ini butuh sekitar {0} W. PSU {1} W menyisakan cadangan lebih dari seperempat.", Answer.Method10887_C(), P_1.Watt));
		}
		case PcSlot.Case:
		{
			Type1151_q type1151_q3 = Answer.Method10881_A(PcSlot.Gpu);
			return (item, (type1151_q3 != null) ? Type870_c.Method6859_A("Lembar spesifikasi: Ukuran papan {0}. Casing ini menerimanya, dan ruang kartu grafisnya {1} mm (kartunya {2} mm).", type1151_q.Form, P_1.MaxGpu, type1151_q3.Length) : Type870_c.Method6859_A("Lembar spesifikasi: Ukuran papan {0}. Casing ini menerimanya.", type1151_q.Form));
		}
		default:
			return (item, Type870_c.Method6855_b("Casing ini tanpa kipas: satu kipas membuang udara panas keluar."));
		}
	}

	private void Method16987_b()
	{
		field16462_A.ResetSize();
		Rect2 b = Method16988_a(Target);
		Vector2 size = field16462_A.Size;
		float num = b.End.X + 26f;
		if (num + size.X > base.Size.X - 12f)
		{
			num = b.Position.X - size.X - 26f;
		}
		if (num < 12f)
		{
			num = Mathf.Clamp(b.GetCenter().X - size.X / 2f, 12f, base.Size.X - size.X - 12f);
		}
		float y = Mathf.Clamp(b.GetCenter().Y - size.Y / 2f, 12f, Mathf.Max(12f, base.Size.Y - size.Y - 12f));
		if (new Rect2(num, y, size.X, size.Y).Intersects(b))
		{
			y = ((b.End.Y + 20f + size.Y < base.Size.Y) ? (b.End.Y + 20f) : (b.Position.Y - size.Y - 20f));
		}
		field16462_A.Position = new Vector2(num, y);
	}

	private Rect2 Method16988_a(Control P_0)
	{
		Transform2D transform2D = GetGlobalTransform().AffineInverse();
		Rect2 globalRect = P_0.GetGlobalRect();
		Vector2 vector = transform2D * globalRect.Position;
		Vector2 vector2 = transform2D * globalRect.End;
		return new Rect2(vector, vector2 - vector);
	}

	public override void _Draw()
	{
		if (Target != null)
		{
			Rect2 rect = Method16988_a(Target).Grow(6f + 3f * Mathf.Sin(field16465_A * 5f));
			Color field13943_E = Type1419_p.field13943_E;
			DrawStyleBox(new StyleBoxFlat
			{
				BgColor = new Color(0f, 0f, 0f, 0f),
				BorderColor = field13943_E,
				BorderWidthLeft = 5,
				BorderWidthRight = 5,
				BorderWidthTop = 5,
				BorderWidthBottom = 5,
				CornerRadiusTopLeft = 12,
				CornerRadiusTopRight = 12,
				CornerRadiusBottomLeft = 12,
				CornerRadiusBottomRight = 12
			}, rect);
			Rect2 rect2 = new Rect2(field16462_A.Position, field16462_A.Size);
			bool flag = rect2.Position.X > rect.End.X;
			bool flag2 = rect2.End.X < rect.Position.X;
			if (flag || flag2)
			{
				float num = 4f * Mathf.Sin(field16465_A * 6f);
				Vector2 vector = (flag ? new Vector2(rect.End.X + 4f + num, rect.GetCenter().Y) : new Vector2(rect.Position.X - 4f - num, rect.GetCenter().Y));
				float num2 = (flag ? 1f : (-1f));
				DrawColoredPolygon(new Vector2[3]
				{
					vector,
					vector + new Vector2(num2 * 18f, -12f),
					vector + new Vector2(num2 * 18f, 12f)
				}, field13943_E);
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(10)
		{
			new MethodInfo(Type1922_A.field16466_A, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "p", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false)
			}, null),
			new MethodInfo(Type1922_A.field16467_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1922_A.field16468_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1922_A.field16469_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1922_A.field16470_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1922_A.field16471_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1922_A.field16472_D, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "c", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false)
			}, null),
			new MethodInfo(Type1922_A.field16473_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1922_A.field16474_E, new PropertyInfo(Variant.Type.Rect2, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "c", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false)
			}, null),
			new MethodInfo(Type1922_A.field16475_e, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1922_A.field16466_A && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method16969_A(VariantUtils.ConvertTo<PcShopPanel>(in P_1[0])));
			return true;
		}
		if (method == Type1922_A.field16467_a && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1922_A.field16468_B && P_1.Count == 0)
		{
			Method16979_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1922_A.field16469_b && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1922_A.field16470_C && P_1.Count == 0)
		{
			Method16981_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1922_A.field16471_c && P_1.Count == 0)
		{
			Method16982_B();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1922_A.field16472_D && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method16984_A(VariantUtils.ConvertTo<Control>(in P_1[0])));
			return true;
		}
		if (method == Type1922_A.field16473_d && P_1.Count == 0)
		{
			Method16987_b();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1922_A.field16474_E && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Rect2>(Method16988_a(VariantUtils.ConvertTo<Control>(in P_1[0])));
			return true;
		}
		if (method == Type1922_A.field16475_e && P_1.Count == 0)
		{
			_Draw();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method16992_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1922_A.field16466_A && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method16969_A(VariantUtils.ConvertTo<PcShopPanel>(in P_1[0])));
			return true;
		}
		if (method == Type1922_A.field16472_D && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method16984_A(VariantUtils.ConvertTo<Control>(in P_1[0])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1922_A.field16466_A)
		{
			return true;
		}
		if (method == Type1922_A.field16467_a)
		{
			return true;
		}
		if (method == Type1922_A.field16468_B)
		{
			return true;
		}
		if (method == Type1922_A.field16469_b)
		{
			return true;
		}
		if (method == Type1922_A.field16470_C)
		{
			return true;
		}
		if (method == Type1922_A.field16471_c)
		{
			return true;
		}
		if (method == Type1922_A.field16472_D)
		{
			return true;
		}
		if (method == Type1922_A.field16473_d)
		{
			return true;
		}
		if (method == Type1922_A.field16474_E)
		{
			return true;
		}
		if (method == Type1922_A.field16475_e)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1923_a.field16476_A)
		{
			Target = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type1923_a.field16477_a)
		{
			StepId = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type1923_a.field16478_B)
		{
			SkipButton = VariantUtils.ConvertTo<Type1446_h>(in value);
			return true;
		}
		if (name == Type1923_a.field16480_C)
		{
			field16462_A = VariantUtils.ConvertTo<Type2088_v>(in value);
			return true;
		}
		if (name == Type1923_a.field16481_c)
		{
			field16463_A = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1923_a.field16482_D)
		{
			field16464_a = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1923_a.field16483_d)
		{
			field16465_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1923_a.field16476_A)
		{
			value = VariantUtils.CreateFrom<Control>(Target);
			return true;
		}
		if (name == Type1923_a.field16477_a)
		{
			value = VariantUtils.CreateFrom<string>(StepId);
			return true;
		}
		if (name == Type1923_a.field16478_B)
		{
			value = VariantUtils.CreateFrom<Type1446_h>(SkipButton);
			return true;
		}
		if (name == Type1923_a.field16479_b)
		{
			value = VariantUtils.CreateFrom(in field16460_A);
			return true;
		}
		if (name == Type1923_a.field16480_C)
		{
			value = VariantUtils.CreateFrom(in field16462_A);
			return true;
		}
		if (name == Type1923_a.field16481_c)
		{
			value = VariantUtils.CreateFrom(in field16463_A);
			return true;
		}
		if (name == Type1923_a.field16482_D)
		{
			value = VariantUtils.CreateFrom(in field16464_a);
			return true;
		}
		if (name == Type1923_a.field16483_d)
		{
			value = VariantUtils.CreateFrom(in field16465_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type1923_a.field16476_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1923_a.field16477_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1923_a.field16478_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1923_a.field16479_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1923_a.field16480_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1923_a.field16481_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1923_a.field16482_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1923_a.field16483_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1923_a.field16476_A, Variant.From<Control>(Target));
		P_0.AddProperty(Type1923_a.field16477_a, Variant.From<string>(StepId));
		P_0.AddProperty(Type1923_a.field16478_B, Variant.From<Type1446_h>(SkipButton));
		P_0.AddProperty(Type1923_a.field16480_C, Variant.From(in field16462_A));
		P_0.AddProperty(Type1923_a.field16481_c, Variant.From(in field16463_A));
		P_0.AddProperty(Type1923_a.field16482_D, Variant.From(in field16464_a));
		P_0.AddProperty(Type1923_a.field16483_d, Variant.From(in field16465_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1923_a.field16476_A, out var value))
		{
			Target = value.As<Control>();
		}
		if (P_0.TryGetProperty(Type1923_a.field16477_a, out var value2))
		{
			StepId = value2.As<string>();
		}
		if (P_0.TryGetProperty(Type1923_a.field16478_B, out var value3))
		{
			SkipButton = value3.As<Type1446_h>();
		}
		if (P_0.TryGetProperty(Type1923_a.field16480_C, out var value4))
		{
			field16462_A = value4.As<Type2088_v>();
		}
		if (P_0.TryGetProperty(Type1923_a.field16481_c, out var value5))
		{
			field16463_A = value5.As<Label>();
		}
		if (P_0.TryGetProperty(Type1923_a.field16482_D, out var value6))
		{
			field16464_a = value6.As<Label>();
		}
		if (P_0.TryGetProperty(Type1923_a.field16483_d, out var value7))
		{
			field16465_A = value7.As<float>();
		}
	}
}
