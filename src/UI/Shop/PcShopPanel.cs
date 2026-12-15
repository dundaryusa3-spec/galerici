using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_C;
using Recovered_D;
using Recovered_M;
using Recovered_Q;
using Recovered_a;
using Recovered_b;
using Recovered_c;
using Recovered_k;
using Recovered_m;
using ServisJaya;

namespace Recovered_r;

[ScriptPath("res://src/UI/Shop/PcShopPanel.cs")]
public class PcShopPanel : Type2110_U
{
	public class Type1927_A : Type2111_A
	{
		public static readonly StringName field16534_A = "CatalogPage";

		public static readonly StringName field16535_a = "NeedLineFor";

		public static readonly StringName field16536_B = "CatalogStrip";

		public static readonly StringName field16537_b = "DetailPage";

		public static readonly StringName field16538_C = "SheetPage";

		public static readonly StringName field16539_c = "CheckPage";

		public static readonly StringName field16540_D = "NeedsPage";

		public static readonly StringName field16541_d = "TrackingPage";

		public static readonly StringName field16542_E = "JobsPage";

		public static readonly StringName field16543_e = "Cap";

		public static readonly StringName field16544_F = "Pick";

		public static readonly StringName field16545_f = "BuildFromStore";

		public static readonly StringName field16546_G = "Go";

		public static readonly StringName field16547_g = "Back";

		public static readonly StringName field16548_H = "Home";

		public static readonly StringName field16549_h = "ShowSlot";

		public static readonly StringName field16550_I = "ShowDetail";

		public static readonly StringName field16551_i = "SetExpress";

		public static readonly StringName field16552_J = "SetTracking";

		public static readonly StringName field16553_j = "PlaceOrder";

		public static readonly StringName field16554_K = "QueueRefresh";

		public static readonly StringName field16555_k = "Build";

		public static readonly StringName field16556_L = "OnClosed";

		public static readonly StringName field16557_l = "ShopMusicBack";

		public static readonly StringName field16558_M = "_ExitTree";

		public static readonly StringName field16559_m = "OnMoney";

		public static readonly StringName field16560_N = "_UnhandledKeyInput";

		public static readonly StringName field16561_n = "Refresh";

		public static readonly StringName field16562_O = "Section";

		public static readonly StringName field16563_o = "Chevron";

		public static readonly StringName field16564_P = "VGap";

		public static readonly StringName field16565_p = "Scroller";

		public static readonly StringName field16566_Q = "BuildPage";

		public static readonly StringName field16567_q = "TopRow";

		public static readonly StringName field16568_R = "BottomRow";

		public static readonly StringName field16569_r = "CheckSummary";

		public static readonly StringName field16570_S = "OrderPage";

		public static readonly StringName field16571_s = "SetAsk";
	}

	public class Type1928_a : Type2112_a
	{
		public static readonly StringName field16572_A = "Page";

		public static readonly StringName field16573_a = "Slot";

		public static readonly StringName field16574_B = "DetailId";

		public static readonly StringName field16575_b = "Express";

		public static readonly StringName field16576_C = "Tracking";

		public static readonly StringName field16577_c = "Ask";

		public static readonly StringName field16578_D = "BackButton";

		public static readonly StringName field16579_d = "CheckoutButton";

		public static readonly StringName field16580_E = "CheckoutReason";

		public static readonly StringName field16581_e = "OrderButton";

		public static readonly StringName field16582_F = "OrderReason";

		public static readonly StringName field16583_f = "PickButton";

		public static readonly StringName field16584_G = "CheckCard";

		public static readonly StringName field16585_g = "NeedStrip";

		public static readonly StringName field16586_H = "SheetCard";

		public static readonly StringName field16587_h = "CatalogScroll";

		public static readonly StringName field16588_I = "ListScroll";

		public static readonly StringName field16589_i = "Guide";

		public static readonly StringName field16590_J = "Locked";

		public static readonly StringName field16591_j = "IsLocked";

		public static readonly StringName field16592_K = "_content";

		public static readonly StringName field16593_k = "_title";

		public static readonly StringName field16594_L = "_sub";

		public static readonly StringName field16595_l = "_headIcon";

		public static readonly StringName field16596_M = "_built";

		public static readonly StringName field16597_m = "_refreshQueued";

		public static readonly StringName field16598_N = "_fromTop";
	}

	public class Type1929_B : Type2113_B
	{
	}


	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct Type1933_D
	{
		public GridContainer field16646_A;
	}

	public const float field16499_A = 540f;

	public const string field16500_A = "music_pc_shop";

	public const float field16501_a = 2f;

	[CompilerGenerated]
	private Type863_A field16502_A;

	[CompilerGenerated]
	private Dictionary<string, string> field16503_A = new Dictionary<string, string>();

	[CompilerGenerated]
	private PcPage field16504_A;

	[CompilerGenerated]
	private PcSlot field16505_A;

	[CompilerGenerated]
	private string field16506_a;

	[CompilerGenerated]
	private bool field16507_A;

	[CompilerGenerated]
	private readonly List<string> field16508_A = new List<string>();

	[CompilerGenerated]
	private long field16509_A;

	public readonly Dictionary<PcSlot, Type2088_v> field16510_A = new Dictionary<PcSlot, Type2088_v>();

	public readonly Dictionary<string, Type1946_J> field16511_A = new Dictionary<string, Type1946_J>();

	[CompilerGenerated]
	private Type1446_h field16512_A;

	[CompilerGenerated]
	private Type1446_h field16513_a;

	[CompilerGenerated]
	private Label field16514_A;

	[CompilerGenerated]
	private Type1446_h field16515_B;

	[CompilerGenerated]
	private Label field16516_a;

	[CompilerGenerated]
	private Type1446_h field16517_b;

	[CompilerGenerated]
	private Type2088_v field16518_A;

	[CompilerGenerated]
	private Type2088_v field16519_a;

	[CompilerGenerated]
	private Control field16520_A;

	[CompilerGenerated]
	private ScrollContainer field16521_A;

	[CompilerGenerated]
	private ScrollContainer field16522_a;

	[CompilerGenerated]
	private PcGuide field16523_A;

	private VBoxContainer field16524_A;

	private Label field16525_B;

	private Label field16526_b;

	private Control field16527_a;

	private readonly List<PcPage> field16528_A = new List<PcPage>();

	private readonly Dictionary<PcPage, float> field16529_A = new Dictionary<PcPage, float>();

	private PcPage field16530_a;

	private bool field16531_a;

	private bool field16532_B;

	private static readonly PcSlot[] field16533_A = new PcSlot[10]
	{
		PcSlot.Mobo,
		PcSlot.Cpu,
		PcSlot.Cooler,
		PcSlot.Ram,
		PcSlot.Storage,
		PcSlot.Storage2,
		PcSlot.Gpu,
		PcSlot.Psu,
		PcSlot.Case,
		PcSlot.Fan
	};

	public static string Tap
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

	public Type863_A Job
	{
		[CompilerGenerated]
		get
		{
			return field16502_A;
		}
		[CompilerGenerated]
		private set
		{
			field16502_A = value;
		}
	}

	public Dictionary<string, string> Parts
	{
		[CompilerGenerated]
		get
		{
			return field16503_A;
		}
		[CompilerGenerated]
		private set
		{
			field16503_A = value;
		}
	}

	public PcPage Page
	{
		[CompilerGenerated]
		get
		{
			return field16504_A;
		}
		[CompilerGenerated]
		private set
		{
			field16504_A = value;
		}
	}

	public PcSlot Slot
	{
		[CompilerGenerated]
		get
		{
			return field16505_A;
		}
		[CompilerGenerated]
		private set
		{
			field16505_A = value;
		}
	}

	public string DetailId
	{
		[CompilerGenerated]
		get
		{
			return field16506_a;
		}
		[CompilerGenerated]
		private set
		{
			field16506_a = value;
		}
	}

	public bool Express
	{
		[CompilerGenerated]
		get
		{
			return field16507_A;
		}
		[CompilerGenerated]
		private set
		{
			field16507_A = value;
		}
	}

	public bool Tracking => Page == PcPage.Tracking;

	public List<string> OwnNeeds
	{
		[CompilerGenerated]
		get
		{
			return field16508_A;
		}
	}

	public long Ask
	{
		[CompilerGenerated]
		get
		{
			return field16509_A;
		}
		[CompilerGenerated]
		private set
		{
			field16509_A = value;
		}
	}

	public Type1446_h BackButton
	{
		[CompilerGenerated]
		get
		{
			return field16512_A;
		}
		[CompilerGenerated]
		private set
		{
			field16512_A = value;
		}
	}

	public Type1446_h CheckoutButton
	{
		[CompilerGenerated]
		get
		{
			return field16513_a;
		}
		[CompilerGenerated]
		private set
		{
			field16513_a = value;
		}
	}

	public Label CheckoutReason
	{
		[CompilerGenerated]
		get
		{
			return field16514_A;
		}
		[CompilerGenerated]
		private set
		{
			field16514_A = value;
		}
	}

	public Type1446_h OrderButton
	{
		[CompilerGenerated]
		get
		{
			return field16515_B;
		}
		[CompilerGenerated]
		private set
		{
			field16515_B = value;
		}
	}

	public Label OrderReason
	{
		[CompilerGenerated]
		get
		{
			return field16516_a;
		}
		[CompilerGenerated]
		private set
		{
			field16516_a = value;
		}
	}

	public Type1446_h PickButton
	{
		[CompilerGenerated]
		get
		{
			return field16517_b;
		}
		[CompilerGenerated]
		private set
		{
			field16517_b = value;
		}
	}

	public Type2088_v CheckCard
	{
		[CompilerGenerated]
		get
		{
			return field16518_A;
		}
		[CompilerGenerated]
		private set
		{
			field16518_A = value;
		}
	}

	public Type2088_v NeedStrip
	{
		[CompilerGenerated]
		get
		{
			return field16519_a;
		}
		[CompilerGenerated]
		private set
		{
			field16519_a = value;
		}
	}

	public Control SheetCard
	{
		[CompilerGenerated]
		get
		{
			return field16520_A;
		}
		[CompilerGenerated]
		private set
		{
			field16520_A = value;
		}
	}

	public ScrollContainer CatalogScroll
	{
		[CompilerGenerated]
		get
		{
			return field16521_A;
		}
		[CompilerGenerated]
		private set
		{
			field16521_A = value;
		}
	}

	public ScrollContainer ListScroll
	{
		[CompilerGenerated]
		get
		{
			return field16522_a;
		}
		[CompilerGenerated]
		private set
		{
			field16522_a = value;
		}
	}

	public PcGuide Guide
	{
		[CompilerGenerated]
		get
		{
			return field16523_A;
		}
		[CompilerGenerated]
		private set
		{
			field16523_A = value;
		}
	}

	private Type1218_G Sim => Type841_x.Sim;

	private IEnumerable<Type1156_r> Needs
	{
		get
		{
			if (Job == null)
			{
				return from P_0 in OwnNeeds.Select(Type1157_S.Method11115_A)
					where P_0 != null
					select P_0;
			}
			return Job.Pc.NeedDefs;
		}
	}

	private bool Locked
	{
		get
		{
			if (Job != null)
			{
				if (Job.State == TicketState.Queued)
				{
					return Job == Sim.PlayerTicket;
				}
				return true;
			}
			return false;
		}
	}

	public bool IsLocked => Locked;

	private Control Method17020_a()
	{
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(8);
		vBoxContainer.AddChild(Method17023_B(), forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer2 = Type1419_p.Method14078_a(6);
		Type1151_q type1151_q = Parts.Method10881_A(Slot);
		if (type1151_q != null && Type1152_R.Method11070_b(Slot) && Sim.Method12049_A(Slot) && !Locked && type1151_q.Id != "cool_box")
		{
			Type1446_h type1446_h = Type1419_p.Method14075_A(Type870_c.Method6859_A("Kosongkan slot ini (lepas {0})", type1151_q.Full), BtnStyle.Cream, 19, delegate
			{
				Method17082_A(Slot, null);
				Method17086_G();
			});
			type1446_h.Name = "ClearSlot";
			type1446_h.field14069_A = "";
			type1446_h.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
			vBoxContainer2.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
		}
		foreach (Type1151_q item in from P_0 in Type1152_R.Method11067_A(Slot)
			orderby P_0.Price
			select P_0)
		{
			if (item.Id == "cool_box")
			{
				Type1151_q type1151_q2 = Parts.Method10881_A(PcSlot.Cpu);
				if ((type1151_q2 == null || type1151_q2.BoxCooler == 0) && Parts.Method10881_A(PcSlot.Cpu) != null)
				{
					continue;
				}
			}
			string field16644_A = item.Id;
			HBoxContainer hBoxContainer = Type1419_p.Method14077_A(6);
			Type1946_J type1946_J = new Type1946_J(this, item, Slot);
			field16511_A[field16644_A] = type1946_J;
			hBoxContainer.AddChild(type1946_J, forceReadableName: false, InternalMode.Disabled);
			Type1446_h type1446_h2 = Type1419_p.Method14075_A(Type870_c.Method6855_b("Detail"), BtnStyle.Cream, 19, delegate
			{
				Method17088_a(field16644_A);
			});
			type1446_h2.Name = "Detail_" + field16644_A;
			type1446_h2.field14069_A = "ui_tab";
			type1446_h2.SizeFlagsVertical = SizeFlags.Fill;
			type1946_J.DetailButton = type1446_h2;
			hBoxContainer.AddChild(type1446_h2, forceReadableName: false, InternalMode.Disabled);
			vBoxContainer2.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		}
		CatalogScroll = Method17110_A(vBoxContainer2, "Catalog");
		vBoxContainer.AddChild(CatalogScroll, forceReadableName: false, InternalMode.Disabled);
		return vBoxContainer;
	}

	private static List<(string Label, string Value)> Method17021_A(Type1151_q P_0, PcSlot P_1)
	{
		return (from l in Type1152_R.Method11077_B(P_0)
			where l.For == P_1 || (P_1 == PcSlot.Storage2 && l.For == PcSlot.Storage) || (P_1 == PcSlot.Cooler && l.Label == "Soket CPU")
			select (Label: l.Label, Value: l.Value)).ToList();
	}

	private string Method17022_A(PcSlot P_0)
	{
		List<Type1156_r> list = Needs.ToList();
		if (list.Count == 0)
		{
			return null;
		}
		Type863_A job = Job;
		string text;
		if (job != null)
		{
			Type1316_w pc = job.Pc;
			if (pc != null && !pc.Own)
			{
				text = Type870_c.Method6855_b("Pesanan butuh");
				goto IL_0048;
			}
		}
		text = Type870_c.Method6855_b("Target butuh");
		goto IL_0048;
		IL_0048:
		string text2 = text;
		switch (P_0)
		{
		case PcSlot.Cpu:
			return Type870_c.Method6859_A("{0} CPU skor {1} (minimum) sampai {2} (rekomendasi).", text2, list.Max((Type1156_r type1156_r) => type1156_r.MinCpu), list.Max((Type1156_r type1156_r) => type1156_r.CpuRec));
		case PcSlot.Gpu:
			return Type870_c.Method6859_A("{0} grafis skor {1} (minimum) sampai {2} (rekomendasi).", text2, list.Max((Type1156_r type1156_r) => type1156_r.MinGpu), list.Max((Type1156_r type1156_r) => type1156_r.GpuRec)) + (list.Any((Type1156_r type1156_r) => type1156_r.Encoder) ? Type870_c.Method6855_b(" Encoder Nvidea.") : "");
		case PcSlot.Ram:
			return Type870_c.Method6859_A("{0} RAM {1} GB (minimum) sampai {2} GB (rekomendasi).", text2, list.Max((Type1156_r type1156_r) => type1156_r.RamMin), list.Max((Type1156_r type1156_r) => type1156_r.RamRec));
		case PcSlot.Storage:
			if (!list.Any((Type1156_r type1156_r) => type1156_r.Ssd))
			{
				return Type870_c.Method6859_A("{0} disk {1} GB.", text2, list.Max((Type1156_r type1156_r) => type1156_r.GbMin));
			}
			return Type870_c.Method6859_A("{0} disk {1} GB, harus SSD.", text2, list.Max((Type1156_r type1156_r) => type1156_r.GbMin));
		default:
			return null;
		}
	}

	private Control Method17023_B()
	{
		Type2088_v type2088_v = new Type2088_v
		{
			field17398_A = 12,
			field17399_a = 8,
			field17400_B = 10,
			field17401_b = 4,
			field17396_A = Type1419_p.field13935_A
		};
		type2088_v.Name = "SpecSheet";
		SheetCard = type2088_v;
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(10);
		type2088_v.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(4);
		vBoxContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		vBoxContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		Type1151_q type1151_q = Parts.Method10881_A(PcSlot.Mobo);
		if (Locked)
		{
			vBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Rakitan ini sedang di meja kerja: tidak bisa diubah."), 18, Type1419_p.field13948_g, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		}
		else if (!Sim.Method12049_A(Slot))
		{
			vBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6859_A("Di tingkat {0} slot ini dipilihkan: yang termurah dan cocok.", Type870_c.Method6855_b(Sim.Diff.Name)), 18, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		}
		else if (Slot == PcSlot.Mobo)
		{
			vBoxContainer.AddChild(Type1419_p.Method14073_A(Type870_c.Method6855_b("Motherboard adalah patokan: soket, jenis RAM, slot M.2 dan ukurannya menentukan komponen lain. \"Detail\" membuka lembar spesifikasinya."), 18, Type1419_p.field13940_c), forceReadableName: false, InternalMode.Disabled);
		}
		else if (type1151_q == null)
		{
			vBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Belum ada motherboard: pilih motherboard dulu supaya komponen ini bisa dicocokkan."), 18, Type1419_p.field13948_g, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		}
		else if (Sim.PcBlocksRefused)
		{
			List<(string, string)> list = Method17021_A(type1151_q, Slot);
			HFlowContainer hFlowContainer = new HFlowContainer();
			hFlowContainer.AddThemeConstantOverride("h_separation", 6);
			hFlowContainer.AddThemeConstantOverride("v_separation", 4);
			hFlowContainer.AddChild(Type1419_p.Method14071_A((list.Count > 0) ? (type1151_q.NameText + ":") : Type870_c.Method6859_A("Dicocokkan dengan {0}.", type1151_q.Full), 18, Type1419_p.field13940_c, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			foreach (var item3 in list)
			{
				string item = item3.Item1;
				string item2 = item3.Item2;
				PanelContainer panelContainer = Type2049_R.Method17855_A(Type870_c.Method6855_b(item) + ": " + item2, Type1419_p.field13943_E, Type1419_p.field13939_C, 17);
				panelContainer.Name = "Sheet_" + item.Replace(" ", "");
				hFlowContainer.AddChild(panelContainer, forceReadableName: false, InternalMode.Disabled);
			}
			vBoxContainer.AddChild(hFlowContainer, forceReadableName: false, InternalMode.Disabled);
		}
		else
		{
			vBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6859_A("Tanpa pemeriksaan otomatis: cocokkan sendiri dengan lembar spesifikasi {0}.", type1151_q.NameText), 18, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		}
		string text = Method17022_A(Slot);
		if (text != null)
		{
			vBoxContainer.AddChild(Type1419_p.Method14071_A(text, 18, Type1419_p.field13939_C, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		}
		if (type1151_q != null && Slot != PcSlot.Mobo)
		{
			Type1446_h type1446_h = Type1419_p.Method14075_A(Type870_c.Method6855_b("Lembar Spesifikasi"), BtnStyle.Cream, 19, delegate
			{
				Method17084_A(PcPage.Sheet);
			});
			type1446_h.Name = "SheetButton";
			type1446_h.field14069_A = "ui_tab";
			type1446_h.SizeFlagsVertical = SizeFlags.ShrinkCenter;
			hBoxContainer.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
		}
		return type2088_v;
	}

	private Control Method17024_b()
	{
		Type1151_q type1151_q = Type1152_R.Method11066_A(DetailId);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(8);
		VBoxContainer vBoxContainer2 = Type1419_p.Method14078_a(8);
		bool flag = Parts.Method10881_A(Slot)?.Id == type1151_q.Id;
		bool flag2 = !Sim.Method12049_A(Slot);
		Type1151_q type1151_q2 = Parts.Method10881_A(PcSlot.Mobo);
		Type2088_v type2088_v = new Type2088_v
		{
			field17398_A = 14,
			field17399_a = 10,
			field17400_B = 10,
			field17401_b = 4,
			field17396_A = Type1419_p.field13935_A
		};
		type2088_v.Name = "DetailHead";
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(14);
		type2088_v.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		if (Type2049_R.Method17842_A(Type1152_R.Method11071_A(type1151_q)))
		{
			hBoxContainer.AddChild(Type1419_p.Method14076_A(Type1152_R.Method11071_A(type1151_q), 76f), forceReadableName: false, InternalMode.Disabled);
		}
		else
		{
			hBoxContainer.AddChild(new Type2063_s
			{
				field17311_A = Type1472_V.Kind.Box,
				field17310_A = 70f
			}, forceReadableName: false, InternalMode.Disabled);
		}
		VBoxContainer vBoxContainer3 = Type1419_p.Method14078_a(2);
		vBoxContainer3.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		vBoxContainer3.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(8);
		hBoxContainer2.AddChild(Type2049_R.Method17855_A(type1151_q.BrandText, new Color(Type1152_R.Method11074_B(type1151_q.Brand)), Type1419_p.field13955_K, 16), forceReadableName: false, InternalMode.Disabled);
		Label label = Type1419_p.Method14071_A(type1151_q.NameText, 26, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true);
		label.ClipText = true;
		label.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		hBoxContainer2.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer3.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer3 = Type1419_p.Method14077_A(6);
		bool flag3 = Sim.PcS.Spare.Contains(type1151_q.Id);
		if (Sim.Method12053_a(type1151_q))
		{
			hBoxContainer3.AddChild(Type2049_R.Method17855_A(Type870_c.Method6855_b("Habis hari ini"), Type1419_p.field13947_G, Type1419_p.field13955_K, 15), forceReadableName: false, InternalMode.Disabled);
		}
		else if (flag3)
		{
			hBoxContainer3.AddChild(Type2049_R.Method17855_A(Type870_c.Method6855_b("Ada di gudang"), Type1419_p.field13946_f, Type1419_p.field13955_K, 15), forceReadableName: false, InternalMode.Disabled);
		}
		else if (type1151_q.Price > 0)
		{
			hBoxContainer3.AddChild(Type2049_R.Method17855_A(type1151_q.Inden ? Type870_c.Method6859_A("Inden: tiba {0} hari lagi (Kilat {1})", Sim.Method12054_A(type1151_q, false), Sim.Method12054_A(type1151_q, true)) : Type870_c.Method6855_b("Ready: tiba besok"), type1151_q.Inden ? Type1419_p.field13950_h : Type1419_p.field13952_i, Type1419_p.field13955_K, 15), forceReadableName: false, InternalMode.Disabled);
		}
		if (flag)
		{
			hBoxContainer3.AddChild(Type2049_R.Method17855_A(Type870_c.Method6855_b("TERPILIH"), Type1419_p.field13946_f, Type1419_p.field13955_K, 15), forceReadableName: false, InternalMode.Disabled);
		}
		(string, Color)? tuple = Method17098_A(type1151_q);
		if (tuple.HasValue)
		{
			(string, Color) valueOrDefault = tuple.GetValueOrDefault();
			hBoxContainer3.AddChild(Type2049_R.Method17855_A(valueOrDefault.Item1, valueOrDefault.Item2, Type1419_p.field13955_K, 15), forceReadableName: false, InternalMode.Disabled);
		}
		vBoxContainer3.AddChild(hBoxContainer3, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(vBoxContainer3, forceReadableName: false, InternalMode.Disabled);
		long num = Sim.Method12051_A(type1151_q);
		hBoxContainer.AddChild(Type1419_p.Method14071_A((type1151_q.Price == 0L) ? Type870_c.Method6855_b("Gratis") : Type1077_y.Method10139_A(num), 30, (num > type1151_q.Price) ? Type1419_p.field13948_g : ((num < type1151_q.Price) ? Type1419_p.field13946_f : Type1419_p.field13939_C), false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer2.AddChild(type2088_v, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer2.AddChild(Method17107_B(Type870_c.Method6855_b("SPESIFIKASI")), forceReadableName: false, InternalMode.Disabled);
		if (type1151_q.Slot == PcSlot.Mobo)
		{
			vBoxContainer2.AddChild(Method17027_A(type1151_q, null), forceReadableName: false, InternalMode.Disabled);
		}
		else
		{
			GridContainer gridContainer = new GridContainer
			{
				Columns = 2
			};
			gridContainer.AddThemeConstantOverride("h_separation", 22);
			gridContainer.AddThemeConstantOverride("v_separation", 2);
			string[] array = Type1152_R.Method11075_a(type1151_q).Split(" · ", StringSplitOptions.RemoveEmptyEntries);
			foreach (string text in array)
			{
				Label label2 = Type1419_p.Method14071_A("•  " + char.ToUpperInvariant(text[0]) + text.Substring(1), 20, Type1419_p.field13939_C, false, HorizontalAlignment.Left);
				label2.SizeFlagsHorizontal = SizeFlags.ExpandFill;
				label2.ClipText = true;
				gridContainer.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
			}
			vBoxContainer2.AddChild(gridContainer, forceReadableName: false, InternalMode.Disabled);
			string text2 = Method17022_A(Slot);
			if (text2 != null)
			{
				vBoxContainer2.AddChild(Type1419_p.Method14071_A(text2, 18, Type1419_p.field13940_c, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			}
		}
		vBoxContainer2.AddChild(Method17107_B(Type870_c.Method6855_b("PEMERIKSAAN")), forceReadableName: false, InternalMode.Disabled);
		List<Type1128_n> list = Method17096_a(Slot, type1151_q.Id);
		if (!Sim.PcBlocksRefused && !Sim.PcWarnsShown)
		{
			vBoxContainer2.AddChild(Type1419_p.Method14073_A(Type870_c.Method6855_b("Tanpa Kartu POST tidak ada pemeriksaan otomatis: cocokkan sendiri komponen ini dengan lembar spesifikasi motherboard."), 18, Type1419_p.field13940_c), forceReadableName: false, InternalMode.Disabled);
		}
		else if (type1151_q2 == null && Slot != PcSlot.Mobo)
		{
			vBoxContainer2.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Pilih motherboard dulu: tanpa patokan belum ada yang bisa diperiksa."), 18, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		}
		else if (list.Count == 0)
		{
			vBoxContainer2.AddChild(Type1419_p.Method14071_A((Slot == PcSlot.Mobo) ? Type870_c.Method6855_b("Tidak ada yang bertentangan dengan komponen yang sudah dipilih.") : Type870_c.Method6855_b("Cocok dengan motherboard dan komponen lain di rakitan ini."), 19, Type1419_p.field13946_f, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		}
		foreach (Type1128_n item in list)
		{
			vBoxContainer2.AddChild(Method17025_A(item, false), forceReadableName: false, InternalMode.Disabled);
		}
		vBoxContainer.AddChild(Method17110_A(vBoxContainer2, "DetailList"), forceReadableName: false, InternalMode.Disabled);
		string text3 = null;
		bool flag4 = true;
		BtnStyle btnStyle = BtnStyle.Yellow;
		string text4;
		string text5;
		if (Locked)
		{
			text4 = Type870_c.Method6855_b("Tidak Bisa Diubah");
			flag4 = false;
			text3 = Type870_c.Method6855_b("Rakitan ini sedang di meja kerja.");
		}
		else if (flag2)
		{
			text4 = Type870_c.Method6855_b("Dipilihkan Otomatis");
			flag4 = false;
			text3 = Type870_c.Method6859_A("Di tingkat {0} slot ini dipilihkan: yang termurah dan cocok.", Type870_c.Method6855_b(Sim.Diff.Name));
		}
		else if (Method17097_A(Slot, type1151_q, out text5))
		{
			text4 = Type870_c.Method6855_b("Tidak Bisa Dipilih");
			flag4 = false;
			text3 = (Sim.Method12053_a(type1151_q) ? text5 : Type870_c.Method6859_A("Di tingkat {0} komponen yang tidak bisa dipasang tidak bisa dipilih.", Type870_c.Method6855_b(Sim.Diff.Name)));
		}
		else if (flag && Type1152_R.Method11070_b(Slot) && type1151_q.Id != "cool_box")
		{
			text4 = Type870_c.Method6855_b("Lepas dari Rakitan");
			btnStyle = BtnStyle.Red;
		}
		else if (flag)
		{
			text4 = Type870_c.Method6855_b("Sudah Dipilih");
			flag4 = false;
		}
		else
		{
			text4 = Type870_c.Method6855_b("Pilih Ini");
		}
		HBoxContainer hBoxContainer4 = Type1419_p.Method14077_A(12);
		Label label3 = Type1419_p.Method14073_A(text3 ?? "", 18, Type1419_p.field13948_g, true);
		label3.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		label3.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		hBoxContainer4.AddChild(label3, forceReadableName: false, InternalMode.Disabled);
		bool field16664_A = btnStyle == BtnStyle.Red;
		string field16665_A = type1151_q.Id;
		PickButton = Type1419_p.Method14075_A(text4, btnStyle, 26, delegate
		{
			Method17082_A(Slot, field16664_A ? null : field16665_A);
			Method17086_G();
		});
		PickButton.Name = "PickButton";
		PickButton.field14069_A = "";
		PickButton.Disabled = !flag4;
		PickButton.CustomMinimumSize = new Vector2(260f, 0f);
		hBoxContainer4.AddChild(PickButton, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(hBoxContainer4, forceReadableName: false, InternalMode.Disabled);
		return vBoxContainer;
	}

	private Control Method17025_A(Type1128_n P_0, bool P_1)
	{
		bool flag = P_0.field11664_A == PcSeverity.Block;
		Type2088_v type2088_v = new Type2088_v
		{
			field17398_A = 12,
			field17399_a = 8,
			field17400_B = 8,
			field17401_b = 3,
			field17396_A = Type1419_p.field13936_a,
			field17406_B = P_1,
			field17408_A = "ui_tab"
		};
		type2088_v.Name = "Issue_" + P_0.field11663_A;
		type2088_v.Accent = new Color(flag ? Type1419_p.field13947_G : Type1419_p.field13950_h, 0.7f);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(10);
		type2088_v.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(new Type1472_V
		{
			field14189_A = (flag ? Type1472_V.Kind.Cross : Type1472_V.Kind.Warning),
			field14190_A = (flag ? Type1419_p.field13948_g : Type1419_p.field13950_h),
			field14191_A = 28f,
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		}, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(2);
		vBoxContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		vBoxContainer.AddChild(Type1419_p.Method14073_A(flag ? Type870_c.Method6859_A("Tidak bisa dipasang: {0}", P_0.field11668_B) : Type870_c.Method6859_A("Tidak maksimal: {0}", P_0.field11668_B), 19, Type1419_p.field13939_C, true), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Type1419_p.Method14073_A(Type870_c.Method6859_A("Kenapa? {0}", P_0.field11669_b), 17, Type1419_p.field13940_c), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		if (P_1)
		{
			PcSlot field16667_A = P_0.field11665_A;
			VBoxContainer vBoxContainer2 = Type1419_p.Method14078_a(0);
			vBoxContainer2.SizeFlagsVertical = SizeFlags.ShrinkCenter;
			vBoxContainer2.AddChild(Type1419_p.Method14071_A(Type870_c.Method6861_a("rakitan", "Ganti"), 15, Type1419_p.field13940_c, false, HorizontalAlignment.Right), forceReadableName: false, InternalMode.Disabled);
			vBoxContainer2.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b(Type1152_R.Method11069_B(field16667_A)), 19, Type1419_p.field13939_C, true, HorizontalAlignment.Right), forceReadableName: false, InternalMode.Disabled);
			hBoxContainer.AddChild(vBoxContainer2, forceReadableName: false, InternalMode.Disabled);
			hBoxContainer.AddChild(Method17108_j(), forceReadableName: false, InternalMode.Disabled);
			type2088_v.A(delegate
			{
				Method17087_a(field16667_A);
			});
			Method17111_A(type2088_v);
		}
		return type2088_v;
	}

	private Control Method17026_C()
	{
		Type1151_q type1151_q = Parts.Method10881_A(PcSlot.Mobo);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(8);
		Type2088_v type2088_v = new Type2088_v
		{
			field17398_A = 18,
			field17399_a = 14,
			field17400_B = 10,
			field17401_b = 4,
			field17396_A = Type1419_p.field13935_A
		};
		type2088_v.Name = "SheetFull";
		SheetCard = type2088_v;
		VBoxContainer vBoxContainer2 = Type1419_p.Method14078_a(8);
		type2088_v.AddChild(vBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		if (type1151_q == null)
		{
			vBoxContainer2.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Belum ada motherboard"), 26, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
			vBoxContainer2.AddChild(Type1419_p.Method14073_A(Type870_c.Method6855_b("Pilih motherboard dulu. Lembar spesifikasinya jadi patokan semua komponen lain: soket, jenis RAM, slot M.2, ukuran papan."), 20, Type1419_p.field13940_c), forceReadableName: false, InternalMode.Disabled);
			Type1446_h type1446_h = Type1419_p.Method14075_A(Type870_c.Method6855_b("Pilih Motherboard"), BtnStyle.Yellow, 24, delegate
			{
				field16528_A.Clear();
				Page = PcPage.Build;
				Method17087_a(PcSlot.Mobo);
			});
			type1446_h.Name = "SheetPickMobo";
			type1446_h.field14069_A = "ui_tab";
			type1446_h.SizeFlagsHorizontal = SizeFlags.ShrinkBegin;
			vBoxContainer2.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
		}
		else
		{
			bool flag = field16528_A.Count > 0;
			if (flag)
			{
				List<PcPage> list = field16528_A;
				PcPage pcPage = list[list.Count - 1];
				bool flag2 = (uint)(pcPage - 1) <= 1u;
				flag = flag2;
			}
			PcSlot? pcSlot = (flag ? new PcSlot?(Slot) : ((PcSlot?)null));
			HBoxContainer hBoxContainer = Type1419_p.Method14077_A(10);
			hBoxContainer.AddChild(Type2049_R.Method17855_A(type1151_q.BrandText, new Color(Type1152_R.Method11074_B(type1151_q.Brand)), Type1419_p.field13955_K, 16), forceReadableName: false, InternalMode.Disabled);
			hBoxContainer.AddChild(Type1419_p.Method14071_A(type1151_q.NameText, 26, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
			vBoxContainer2.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
			vBoxContainer2.AddChild(Type1419_p.Method14071_A((pcSlot.HasValue && Sim.Diff.PcNeedMarks) ? Type870_c.Method6859_A("Baris kuning: yang harus dicocokkan dengan {0}.", Type870_c.Method6855_b(Type1152_R.Method11068_a(pcSlot.Value))) : Type870_c.Method6855_b("Setiap komponen lain harus cocok dengan baris-baris ini."), 18, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			vBoxContainer2.AddChild(Method17027_A(type1151_q, pcSlot), forceReadableName: false, InternalMode.Disabled);
		}
		vBoxContainer.AddChild(type2088_v, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Method17109_K(), forceReadableName: false, InternalMode.Disabled);
		return vBoxContainer;
	}

	private Control Method17027_A(Type1151_q P_0, PcSlot? P_1)
	{
		GridContainer gridContainer = new GridContainer
		{
			Columns = 2
		};
		gridContainer.AddThemeConstantOverride("h_separation", 22);
		gridContainer.AddThemeConstantOverride("v_separation", 4);
		foreach (var item4 in Type1152_R.Method11077_B(P_0))
		{
			string item = item4.Label;
			string item2 = item4.Value;
			PcSlot item3 = item4.For;
			bool num = P_1.HasValue && Sim.Diff.PcNeedMarks && (item3 == P_1 || (P_1 == PcSlot.Storage2 && item3 == PcSlot.Storage));
			PanelContainer panelContainer = new PanelContainer
			{
				SizeFlagsHorizontal = SizeFlags.ExpandFill
			};
			StyleBoxFlat styleBoxFlat = Type1419_p.Method14062_A(num ? new Color(Type1419_p.field13943_E, 0.55f) : new Color(0f, 0f, 0f, 0f), 6);
			float contentMarginLeft = (styleBoxFlat.ContentMarginRight = 8f);
			styleBoxFlat.ContentMarginLeft = contentMarginLeft;
			contentMarginLeft = (styleBoxFlat.ContentMarginBottom = 2f);
			styleBoxFlat.ContentMarginTop = contentMarginLeft;
			panelContainer.AddThemeStyleboxOverride("panel", styleBoxFlat);
			panelContainer.Name = "Sheet_" + item.Replace(" ", "");
			HBoxContainer hBoxContainer = Type1419_p.Method14077_A(10);
			Label label = Type1419_p.Method14071_A(Type870_c.Method6855_b(item), 19, Type1419_p.field13940_c, false, HorizontalAlignment.Left);
			label.CustomMinimumSize = new Vector2(160f, 0f);
			hBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
			Label label2 = Type1419_p.Method14071_A(item2, 20, Type1419_p.field13939_C, true, HorizontalAlignment.Left);
			label2.ClipText = true;
			label2.SizeFlagsHorizontal = SizeFlags.ExpandFill;
			hBoxContainer.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
			panelContainer.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
			gridContainer.AddChild(panelContainer, forceReadableName: false, InternalMode.Disabled);
		}
		return gridContainer;
	}

	private Control Method17028_c()
	{
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(8);
		List<Type1128_n> list = (from P_0 in Type1133_o.Method10902_A(Parts).Where(Method17094_A)
			orderby P_0.field11664_A descending
			select P_0).ToList();
		vBoxContainer.AddChild(Method17107_B(Type870_c.Method6855_b("PEMERIKSAAN")), forceReadableName: false, InternalMode.Disabled);
		if (Parts.Method10881_A(PcSlot.Mobo) == null)
		{
			vBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Belum ada yang diperiksa: mulai dari motherboard."), 19, Type1419_p.field13941_D, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		}
		else if (!Sim.PcBlocksRefused && !Sim.PcWarnsShown)
		{
			vBoxContainer.AddChild(Type1419_p.Method14073_A(Type870_c.Method6855_b("Tanpa Kartu POST tidak ada pemeriksaan otomatis: cocokkan sendiri tiap komponen dengan lembar spesifikasi."), 19, Type1419_p.field13940_c), forceReadableName: false, InternalMode.Disabled);
		}
		else if (list.Count == 0)
		{
			vBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Semua komponen cocok."), 20, Type1419_p.field13946_f, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		}
		foreach (Type1128_n item in list)
		{
			vBoxContainer.AddChild(Method17025_A(item, !Locked), forceReadableName: false, InternalMode.Disabled);
		}
		Type1151_q type1151_q = Parts.Method10881_A(PcSlot.Psu);
		if (Parts.Method10881_A(PcSlot.Cpu) != null)
		{
			vBoxContainer.AddChild(Type1419_p.Method14071_A((type1151_q != null) ? Type870_c.Method6859_A("Daya: komputer ini butuh sekitar {0} W, PSU-nya {1} W.", Parts.Method10887_C(), type1151_q.Watt) : Type870_c.Method6859_A("Daya: komputer ini butuh sekitar {0} W.", Parts.Method10887_C()), 18, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		}
		bool flag = !Sim.PcWarnsShown;
		vBoxContainer.AddChild(Method17107_B(flag ? Type870_c.Method6855_b("SIMULASI (perkiraan di atas kertas)") : Type870_c.Method6855_b("SIMULASI")), forceReadableName: false, InternalMode.Disabled);
		List<Type1156_r> list2 = Needs.ToList();
		List<PcSlot> list3 = Type1133_o.Method10905_a(Parts);
		if (list2.Count == 0)
		{
			vBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Tanpa target: tidak ada yang disimulasikan."), 19, Type1419_p.field13941_D, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		}
		else if (list3.Count > 0)
		{
			vBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6859_A("Lengkapi rakitan dulu: {0}.", string.Join(", ", list3.Select((PcSlot P_0) => Type870_c.Method6855_b(Type1152_R.Method11069_B(P_0))))), 19, Type1419_p.field13941_D, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		}
		else
		{
			foreach (Type1156_r item2 in list2)
			{
				Type1138_P type1138_P = Type1139_p.Method10922_A(Parts, item2, flag);
				Type2088_v type2088_v = new Type2088_v
				{
					field17398_A = 12,
					field17399_a = 8,
					field17400_B = 8,
					field17401_b = 3,
					field17396_A = Type1419_p.field13936_a
				};
				type2088_v.Name = "Sim_" + item2.Id;
				VBoxContainer vBoxContainer2 = Type1419_p.Method14078_a(0);
				type2088_v.AddChild(vBoxContainer2, forceReadableName: false, InternalMode.Disabled);
				HBoxContainer hBoxContainer = Type1419_p.Method14077_A(10);
				hBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b(item2.Name), 20, Type1419_p.field13939_C, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
				hBoxContainer.AddChild(Type2049_R.Method17853_A(Type1419_p.Method14080_A()), forceReadableName: false, InternalMode.Disabled);
				hBoxContainer.AddChild(Type1419_p.Method14071_A(type1138_P.field11690_A, 24, (type1138_P.field11688_a == 2) ? Type1419_p.field13946_f : ((type1138_P.field11688_a == 1) ? Type1419_p.field13944_e : Type1419_p.field13948_g), false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
				vBoxContainer2.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
				if (type1138_P.field11691_a != null)
				{
					vBoxContainer2.AddChild(Type1419_p.Method14073_A(type1138_P.field11691_a, 17, Type1419_p.field13940_c), forceReadableName: false, InternalMode.Disabled);
				}
				vBoxContainer.AddChild(type2088_v, forceReadableName: false, InternalMode.Disabled);
			}
		}
		return Method17110_A(vBoxContainer, "CheckList");
	}

	private Control Method17029_D()
	{
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(8);
		Type863_A job = Job;
		if (job != null)
		{
			Type1316_w pc = job.Pc;
			if (pc != null && !pc.Own)
			{
				Type1316_w pc2 = Job.Pc;
				Type2088_v type2088_v = new Type2088_v
				{
					field17398_A = 14,
					field17399_a = 10,
					field17400_B = 10,
					field17401_b = 4,
					field17396_A = Type1419_p.field13935_A
				};
				type2088_v.Name = "NeedOrder";
				VBoxContainer vBoxContainer2 = Type1419_p.Method14078_a(2);
				type2088_v.AddChild(vBoxContainer2, forceReadableName: false, InternalMode.Disabled);
				HBoxContainer hBoxContainer = Type1419_p.Method14077_A(10);
				hBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Budget komponen"), 20, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
				hBoxContainer.AddChild(Type1419_p.Method14071_A(Type1077_y.Method10139_A(pc2.Budget), 28, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
				if (pc2.Brand != null)
				{
					hBoxContainer.AddChild(Type2049_R.Method17855_A(Type870_c.Method6859_A("Prosesor harus {0}", pc2.Brand), new Color(Type1152_R.Method11074_B(pc2.Brand)), Type1419_p.field13955_K, 16), forceReadableName: false, InternalMode.Disabled);
				}
				hBoxContainer.AddChild(Type2049_R.Method17853_A(Type1419_p.Method14080_A()), forceReadableName: false, InternalMode.Disabled);
				hBoxContainer.AddChild(Type1419_p.Method14071_A(Type2049_R.Method17845_B(Job), 19, Type2049_R.Method17844_a(Job) ? Type1419_p.field13948_g : Type1419_p.field13940_c, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
				vBoxContainer2.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
				vBoxContainer2.AddChild(Type1419_p.Method14073_A(Type870_c.Method6855_b("Lebih dari budget boleh, tetapi selisihnya ditanggung toko. Yang dinilai pelanggan: jalan atau tidaknya yang dia minta."), 17, Type1419_p.field13940_c), forceReadableName: false, InternalMode.Disabled);
				vBoxContainer.AddChild(type2088_v, forceReadableName: false, InternalMode.Disabled);
				goto IL_030e;
			}
		}
		if (Job == null)
		{
			vBoxContainer.AddChild(Type1419_p.Method14073_A(Type870_c.Method6859_A("Target menentukan siapa yang mau membelinya dari rak. {0} sampai dua (boleh kosong):", Tap), 19, Type1419_p.field13940_c), forceReadableName: false, InternalMode.Disabled);
			HFlowContainer hFlowContainer = new HFlowContainer();
			hFlowContainer.AddThemeConstantOverride("h_separation", 6);
			hFlowContainer.AddThemeConstantOverride("v_separation", 6);
			Type1156_r[] field11818_A = Type1157_S.field11818_A;
			foreach (Type1156_r type1156_r in field11818_A)
			{
				Type1156_r field16668_A = type1156_r;
				bool flag = OwnNeeds.Contains(type1156_r.Id);
				Type1446_h type1446_h = Type1419_p.Method14075_A(Type870_c.Method6855_b(type1156_r.Name), flag ? BtnStyle.Dark : BtnStyle.Cream, 18, delegate
				{
					if (!OwnNeeds.Remove(field16668_A.Id))
					{
						if (OwnNeeds.Count >= 2)
						{
							OwnNeeds.RemoveAt(0);
						}
						OwnNeeds.Add(field16668_A.Id);
					}
					Method17093_h();
				});
				type1446_h.Name = "Target_" + type1156_r.Id;
				type1446_h.field14069_A = "ui_tab";
				hFlowContainer.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
			}
			vBoxContainer.AddChild(hFlowContainer, forceReadableName: false, InternalMode.Disabled);
		}
		goto IL_030e;
		IL_030e:
		List<Type1156_r> list = Needs.ToList();
		if (list.Count > 0)
		{
			vBoxContainer.AddChild(Method17107_B(Type870_c.Method6855_b("YANG DIMINTA DARI KOMPUTERNYA")), forceReadableName: false, InternalMode.Disabled);
		}
		foreach (Type1156_r item in list)
		{
			vBoxContainer.AddChild(Method17030_A(item), forceReadableName: false, InternalMode.Disabled);
		}
		return Method17110_A(vBoxContainer, "NeedList");
	}

	private static Control Method17030_A(Type1156_r P_0)
	{
		Type2088_v type2088_v = new Type2088_v
		{
			field17398_A = 12,
			field17399_a = 8,
			field17400_B = 8,
			field17401_b = 3,
			field17396_A = Type1419_p.field13936_a
		};
		type2088_v.Name = "Need_" + P_0.Id;
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(2);
		type2088_v.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(8);
		hBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b(P_0.Name), 22, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(Type2049_R.Method17855_A(P_0.Game ? "game" : "software", P_0.Game ? Type1419_p.field13952_i : Type1419_p.field13937_B, P_0.Game ? Type1419_p.field13956_k : Type1419_p.field13940_c, 14), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		Type1933_D type1933_D = default(Type1933_D);
		type1933_D.field16646_A = new GridContainer
		{
			Columns = 4
		};
		type1933_D.field16646_A.AddThemeConstantOverride("h_separation", 26);
		type1933_D.field16646_A.AddThemeConstantOverride("v_separation", 0);
		Method17134_A("", true, false, ref type1933_D);
		Method17134_A(Type870_c.Method6855_b("CPU"), true, false, ref type1933_D);
		Method17134_A(Type870_c.Method6861_a("tes", "Grafis"), true, false, ref type1933_D);
		Method17134_A(Type870_c.Method6855_b("RAM"), true, false, ref type1933_D);
		Method17134_A(P_0.Game ? "Minimum (30 FPS)" : "Minimum", false, false, ref type1933_D);
		Method17134_A(Type870_c.Method6859_A("skor {0}", P_0.MinCpu), false, true, ref type1933_D);
		Method17134_A(Type870_c.Method6859_A("skor {0}", P_0.MinGpu), false, true, ref type1933_D);
		Method17134_A(P_0.RamMin + " GB", false, true, ref type1933_D);
		Method17134_A(P_0.Game ? Type870_c.Method6855_b("Rekomendasi (60 FPS)") : Type870_c.Method6855_b("Rekomendasi"), false, false, ref type1933_D);
		Method17134_A(Type870_c.Method6859_A("skor {0}", P_0.CpuRec), false, true, ref type1933_D);
		Method17134_A(Type870_c.Method6859_A("skor {0}", P_0.GpuRec), false, true, ref type1933_D);
		Method17134_A(P_0.RamRec + " GB", false, true, ref type1933_D);
		vBoxContainer.AddChild(type1933_D.field16646_A, forceReadableName: false, InternalMode.Disabled);
		string text = (P_0.Ssd ? Type870_c.Method6859_A("Disk {0} GB, harus SSD", P_0.GbMin) : Type870_c.Method6859_A("Disk {0} GB", P_0.GbMin));
		vBoxContainer.AddChild(Type1419_p.Method14071_A(P_0.Encoder ? Type870_c.Method6859_A("{0} · butuh encoder Nvidea", text) : text, 18, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		return type2088_v;
	}

	private Control Method17031_d()
	{
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(8);
		Type867_b state = Sim.State;
		vBoxContainer.AddChild(Method17107_B(Type870_c.Method6855_b("PAKET DALAM PERJALANAN")), forceReadableName: false, InternalMode.Disabled);
		if (Sim.PcS.Shipments.Count == 0)
		{
			vBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Tidak ada paket di jalan."), 19, Type1419_p.field13941_D, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		}
		if (Type1413_P.Available && Sim.PcS.Shipments.Any(Sim.Method12133_A))
		{
			vBoxContainer.AddChild(Type1419_p.Method14073_A(Type1413_P.Method14019_A(Type870_c.Method6855_b("Kebut: tonton satu iklan sponsor, paket itu diantar hari ini juga. Sekali sehari."), Type870_c.Method6855_b("Kebut: jatah Pendukung, paket itu diantar hari ini juga. Sekali sehari.")), 17, Type1419_p.field13940_c), forceReadableName: false, InternalMode.Disabled);
		}
		foreach (Type1319_X item in from P_0 in Sim.PcS.Shipments
			orderby P_0.Day, P_0.Minute
			select P_0)
		{
			Type2088_v type2088_v = new Type2088_v
			{
				field17398_A = 12,
				field17399_a = 8,
				field17400_B = 8,
				field17401_b = 3
			};
			type2088_v.Name = "Parcel_" + item.Id;
			HBoxContainer hBoxContainer = Type1419_p.Method14077_A(12);
			type2088_v.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
			if (Type2049_R.Method17842_A(Type1082_a.Method10182_A("pc_parcel")))
			{
				hBoxContainer.AddChild(Type1419_p.Method14076_A(Type1082_a.Method10182_A("pc_parcel"), 48f), forceReadableName: false, InternalMode.Disabled);
			}
			VBoxContainer vBoxContainer2 = Type1419_p.Method14078_a(0);
			vBoxContainer2.SizeFlagsHorizontal = SizeFlags.ExpandFill;
			string text = ((item.Day < state.Day || (item.Day == state.Day && item.Minute <= state.Minute)) ? Type870_c.Method6855_b("Tiba kurir sedang menuju toko") : ((item.Day == state.Day) ? Type870_c.Method6859_A("Tiba hari ini sekitar jam {0}", Type1077_y.Method10143_A(item.Minute)) : ((item.Day == state.Day + 1) ? Type870_c.Method6855_b("Tiba besok") : Type870_c.Method6859_A("Tiba {0} hari lagi", item.Day - state.Day))));
			HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(8);
			hBoxContainer2.AddChild(Type1419_p.Method14071_A((item.TicketNo > 0) ? Type870_c.Method6859_A("Untuk {0}", Type1077_y.Method10145_A(item.TicketNo)) : Type870_c.Method6855_b("Untuk gudang"), 20, Type1419_p.field13939_C, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			hBoxContainer2.AddChild(Type2049_R.Method17855_A(item.Express ? Type870_c.Method6861_a("kirim", "Kilat") : Type870_c.Method6855_b("Reguler"), item.Express ? Type1419_p.field13950_h : Type1419_p.field13952_i, Type1419_p.field13955_K, 14), forceReadableName: false, InternalMode.Disabled);
			if (item.Late)
			{
				hBoxContainer2.AddChild(Type2049_R.Method17855_A(Type870_c.Method6855_b("tertahan"), Type1419_p.field13947_G, Type1419_p.field13955_K, 14), forceReadableName: false, InternalMode.Disabled);
			}
			hBoxContainer2.AddChild(Type2049_R.Method17853_A(Type1419_p.Method14080_A()), forceReadableName: false, InternalMode.Disabled);
			hBoxContainer2.AddChild(Type1419_p.Method14071_A(text, 20, Type1419_p.field13939_C, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			vBoxContainer2.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
			vBoxContainer2.AddChild(Type1419_p.Method14073_A(string.Join(", ", item.Parts.Select((string P_0) => Type1152_R.Method11066_A(P_0)?.Full ?? P_0)), 17, Type1419_p.field13940_c), forceReadableName: false, InternalMode.Disabled);
			hBoxContainer.AddChild(vBoxContainer2, forceReadableName: false, InternalMode.Disabled);
			if (Type1413_P.Configured)
			{
				Type1319_X field16647_A = item;
				Type1414_L node = new Type1414_L(Type870_c.Method6855_b("Kebut (tonton iklan)"), () => Sim.Method12133_A(field16647_A), delegate
				{
					Sim.Method12134_a(field16647_A);
				}, 19)
				{
					Name = "Rush_" + item.Id,
					field13884_A = false,
					SizeFlagsVertical = SizeFlags.ShrinkCenter,
					field13891_a = Type870_c.Method6855_b("Kebut (Pendukung)"),
					TooltipText = Type1413_P.Method14019_A(Type870_c.Method6855_b("Tonton satu iklan sponsor: paket ini diantar hari ini juga. Sekali sehari."), Type870_c.Method6855_b("Jatah Pendukung: paket ini diantar hari ini juga. Sekali sehari."))
				};
				hBoxContainer.AddChild(node, forceReadableName: false, InternalMode.Disabled);
			}
			vBoxContainer.AddChild(type2088_v, forceReadableName: false, InternalMode.Disabled);
		}
		List<Type863_A> list = state.Tickets.Where(delegate(Type863_A P_0)
		{
			bool flag2 = P_0.Pc?.Own ?? false;
			if (flag2)
			{
				TicketState state2 = P_0.State;
				bool flag3 = (uint)(state2 - 3) <= 1u;
				flag2 = flag3;
			}
			return flag2;
		}).ToList();
		vBoxContainer.AddChild(Method17107_B(Type870_c.Method6855_b("PC PAJANGAN")), forceReadableName: false, InternalMode.Disabled);
		if (list.Count == 0)
		{
			vBoxContainer.AddChild(Type1419_p.Method14073_A(Type870_c.Method6855_b("Belum ada PC di rak. Rakit Sendiri, selesaikan di meja kerja, lalu atur harganya di sini."), 19, Type1419_p.field13941_D), forceReadableName: false, InternalMode.Disabled);
		}
		foreach (Type863_A item2 in list)
		{
			Type863_A field16649_A = item2;
			Type2088_v type2088_v2 = new Type2088_v
			{
				field17398_A = 12,
				field17399_a = 8,
				field17400_B = 8,
				field17401_b = 3
			};
			type2088_v2.Name = "Shelf_" + item2.No;
			HBoxContainer hBoxContainer3 = Type1419_p.Method14077_A(10);
			type2088_v2.AddChild(hBoxContainer3, forceReadableName: false, InternalMode.Disabled);
			VBoxContainer vBoxContainer3 = Type1419_p.Method14078_a(0);
			vBoxContainer3.SizeFlagsHorizontal = SizeFlags.ExpandFill;
			vBoxContainer3.SizeFlagsVertical = SizeFlags.ShrinkCenter;
			string value = item2.Pc.Parts.Method10881_A(PcSlot.Gpu)?.Full ?? Type870_c.Method6855_b("grafis bawaan");
			Label label = Type1419_p.Method14071_A($"{Type1077_y.Method10145_A(item2.No)} · {item2.Pc.Parts.Method10881_A(PcSlot.Cpu)?.Full}, {value}, {item2.Pc.Parts.Method10881_A(PcSlot.Ram)?.Gb} GB", 19, Type1419_p.field13939_C, true, HorizontalAlignment.Left);
			label.ClipText = true;
			vBoxContainer3.AddChild(label, forceReadableName: false, InternalMode.Disabled);
			float num = Sim.Method12083_k(item2);
			bool flag = Sim.Method12081_K(item2);
			string text2 = Type1077_y.Method10139_A(Sim.Method12073_A(item2.Pc.Parts));
			string text3 = ((num >= 0.3f) ? Type870_c.Method6861_a("peluang", "besar") : ((num >= 0.12f) ? Type870_c.Method6861_a("peluang", "sedang") : Type870_c.Method6861_a("peluang", "kecil")));
			vBoxContainer3.AddChild(Type1419_p.Method14071_A(flag ? Type870_c.Method6855_b("Sudah ada pembeli: harganya tidak bisa diubah lagi.") : ((num <= 0f) ? Type870_c.Method6859_A("Terlalu mahal: tidak akan laku · harga wajar {0}", text2) : Type870_c.Method6859_A("Peluang laku per hari: {0} · harga wajar {1}", text3, text2)), 17, (flag || num >= 0.3f) ? Type1419_p.field13946_f : ((num >= 0.12f) ? Type1419_p.field13944_e : Type1419_p.field13948_g), true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			hBoxContainer3.AddChild(vBoxContainer3, forceReadableName: false, InternalMode.Disabled);
			Type1446_h type1446_h = Type1419_p.Method14075_A("-", BtnStyle.Cream, 22, delegate
			{
				Sim.Method12077_A(field16649_A, field16649_A.Pc.Ask - 50000);
			});
			type1446_h.Name = "ShelfMinus_" + item2.No;
			type1446_h.Disabled = flag;
			hBoxContainer3.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
			hBoxContainer3.AddChild(Type1419_p.Method14071_A(Type1077_y.Method10139_A(item2.Pc.Ask), 24, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
			Type1446_h type1446_h2 = Type1419_p.Method14075_A("+", BtnStyle.Cream, 22, delegate
			{
				Sim.Method12077_A(field16649_A, field16649_A.Pc.Ask + 50000);
			});
			type1446_h2.Name = "ShelfPlus_" + item2.No;
			type1446_h2.Disabled = flag;
			hBoxContainer3.AddChild(type1446_h2, forceReadableName: false, InternalMode.Disabled);
			vBoxContainer.AddChild(type2088_v2, forceReadableName: false, InternalMode.Disabled);
		}
		vBoxContainer.AddChild(Method17107_B(Type870_c.Method6855_b("GUDANG")), forceReadableName: false, InternalMode.Disabled);
		List<string> spare = Sim.PcS.Spare;
		vBoxContainer.AddChild(Type1419_p.Method14073_A((spare.Count == 0) ? Type870_c.Method6855_b("Kosong. Komponen dari pesanan yang batal disimpan di sini dan dipakai lebih dulu oleh rakitan berikutnya.") : string.Join(", ", from P_0 in spare
			group P_0 by P_0 into P_0
			select ((P_0.Count() > 1) ? (P_0.Count() + "x ") : "") + (Type1152_R.Method11066_A(P_0.Key)?.Full ?? P_0.Key)), 19, (spare.Count == 0) ? Type1419_p.field13941_D : Type1419_p.field13939_C), forceReadableName: false, InternalMode.Disabled);
		if (spare.Count > 0)
		{
			vBoxContainer.AddChild(Type1419_p.Method14073_A(Type870_c.Method6855_b("Tidak perlu diambil: di rakitan mana pun, komponen bertanda \"Ada di gudang\" dipakai dari sini dan tidak dibayar lagi."), 17, Type1419_p.field13940_c), forceReadableName: false, InternalMode.Disabled);
			Type1446_h type1446_h3 = Type1419_p.Method14075_A(Type870_c.Method6855_b("Rakit Sendiri dengan Isi Gudang"), BtnStyle.Yellow, 20, Method17083_F);
			type1446_h3.Name = "StoreBuild";
			type1446_h3.SizeFlagsHorizontal = SizeFlags.ShrinkBegin;
			vBoxContainer.AddChild(type1446_h3, forceReadableName: false, InternalMode.Disabled);
		}
		return Method17110_A(vBoxContainer, "TrackList");
	}

	private Control Method17032_E()
	{
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(6);
		foreach (Type863_A item in from P_0 in Sim.PcJobs.Where(delegate(Type863_A P_0)
			{
				TicketState state = P_0.State;
				return (uint)(state - 1) <= 1u;
			})
			orderby P_0.No
			select P_0)
		{
			Type863_A field16651_A = item;
			PcStage pcStage = Sim.Method12056_F(item);
			Type2088_v type2088_v = Method17111_A(new Type2088_v
			{
				field17398_A = 12,
				field17399_a = 8,
				field17400_B = 8,
				field17401_b = 3,
				field17406_B = true,
				field17408_A = "ui_tab",
				field17396_A = ((Job == item) ? Type1419_p.field13935_A : Type1419_p.field13936_a)
			});
			type2088_v.Name = "Job_" + item.No;
			if (Job == item)
			{
				type2088_v.Accent = Type1419_p.field13951_I;
			}
			type2088_v.A(delegate
			{
				Method17081_A(field16651_A);
			});
			HBoxContainer hBoxContainer = Type1419_p.Method14077_A(10);
			type2088_v.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
			if (Type2049_R.Method17842_A(Type1082_a.Method10182_A("dev_pc_tower")))
			{
				hBoxContainer.AddChild(Type1419_p.Method14076_A(Type1082_a.Method10182_A("dev_pc_tower"), 48f), forceReadableName: false, InternalMode.Disabled);
			}
			VBoxContainer vBoxContainer2 = Type1419_p.Method14078_a(0);
			vBoxContainer2.SizeFlagsHorizontal = SizeFlags.ExpandFill;
			vBoxContainer2.SizeFlagsVertical = SizeFlags.ShrinkCenter;
			HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(8);
			string text = (item.Pc.Own ? Type870_c.Method6855_b("Rakit Sendiri") : item.Customer.Name);
			hBoxContainer2.AddChild(Type1419_p.Method14071_A(Type1077_y.Method10145_A(item.No) + " · " + text, 21, Type1419_p.field13939_C, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			HBoxContainer hBoxContainer3 = hBoxContainer2;
			string text2 = ((item.State != TicketState.InRepair) ? (pcStage switch
			{
				PcStage.Design => Type870_c.Method6855_b("belum dirancang"), 
				PcStage.Ordered => Type870_c.Method6855_b("menunggu paket"), 
				_ => Type870_c.Method6855_b("siap dirakit"), 
			}) : Type870_c.Method6855_b("di meja kerja"));
			hBoxContainer3.AddChild(Type2049_R.Method17855_A(text2, pcStage switch
			{
				PcStage.Ordered => Type1419_p.field13952_i, 
				PcStage.Design => Type1419_p.field13950_h, 
				_ => Type1419_p.field13946_f, 
			}, Type1419_p.field13955_K, 14), forceReadableName: false, InternalMode.Disabled);
			vBoxContainer2.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
			string text3 = string.Join(", ", item.Pc.NeedDefs.Select((Type1156_r P_0) => Type870_c.Method6855_b(P_0.Name)));
			Label label = Type1419_p.Method14071_A(((text3.Length > 0) ? Type870_c.Method6859_A("Untuk {0}", text3) : Type870_c.Method6855_b("Tanpa target")) + (item.Pc.Own ? "" : Type870_c.Method6859_A(" · budget {0} · {1}", Type1077_y.Method10139_A(item.Pc.Budget), Type870_c.English ? Type2049_R.Method17845_B(item) : Type2049_R.Method17845_B(item).ToLowerInvariant())), 17, Type1419_p.field13940_c, false, HorizontalAlignment.Left);
			label.ClipText = true;
			vBoxContainer2.AddChild(label, forceReadableName: false, InternalMode.Disabled);
			hBoxContainer.AddChild(vBoxContainer2, forceReadableName: false, InternalMode.Disabled);
			hBoxContainer.AddChild(Method17108_j(), forceReadableName: false, InternalMode.Disabled);
			vBoxContainer.AddChild(type2088_v, forceReadableName: false, InternalMode.Disabled);
		}
		Type2088_v type2088_v2 = Method17111_A(new Type2088_v
		{
			field17398_A = 12,
			field17399_a = 8,
			field17400_B = 8,
			field17401_b = 3,
			field17406_B = true,
			field17408_A = "ui_tab",
			field17396_A = ((Job == null) ? Type1419_p.field13935_A : Type1419_p.field13936_a)
		});
		type2088_v2.Name = "JobOwn";
		if (Job == null)
		{
			type2088_v2.Accent = Type1419_p.field13951_I;
		}
		type2088_v2.A(delegate
		{
			Method17081_A(null);
		});
		HBoxContainer hBoxContainer4 = Type1419_p.Method14077_A(10);
		type2088_v2.AddChild(hBoxContainer4, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer3 = Type1419_p.Method14078_a(0);
		vBoxContainer3.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		vBoxContainer3.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("+ Rakit Sendiri"), 21, Type1419_p.field13939_C, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer3.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Rakitan dengan modal toko: selesai dirakit, PC dipajang di rak dan dijual."), 17, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer4.AddChild(vBoxContainer3, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer4.AddChild(Method17108_j(), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(type2088_v2, forceReadableName: false, InternalMode.Disabled);
		return Method17110_A(vBoxContainer, "JobList");
	}

	private static string Method17034_A(string P_0)
	{
		if (!string.IsNullOrEmpty(P_0))
		{
			return char.ToUpperInvariant(P_0[0]) + P_0.Substring(1);
		}
		return P_0;
	}

	public PcShopPanel(Type863_A P_0 = null, bool P_1 = false)
	{
		field13976_A = 1300f;
		field13975_B = false;
		Method17081_A(P_0 ?? Method17076_e(), false);
		if (P_1)
		{
			field16528_A.Add(PcPage.Build);
			Page = PcPage.Tracking;
		}
	}

	private static Type863_A Method17076_e()
	{
		return (from P_0 in Type841_x.Sim?.PcJobs
			where P_0.State == TicketState.Queued
			orderby Type841_x.Sim.Method12056_F(P_0), P_0.No
			select P_0).FirstOrDefault((Type863_A P_0) => Type841_x.Sim.Method12056_F(P_0) == PcStage.Design);
	}

	public void Method17081_A(Type863_A P_0, bool P_1 = true)
	{
		Job = P_0;
		Parts = ((P_0?.Pc != null) ? new Dictionary<string, string>(P_0.Pc.Parts) : new Dictionary<string, string>());
		Slot = PcSlot.Mobo;
		Ask = 0L;
		field16528_A.Clear();
		Page = PcPage.Build;
		if (P_1)
		{
			Method17093_h();
		}
	}

	public void Method17082_A(PcSlot P_0, string P_1)
	{
		if (Locked)
		{
			return;
		}
		Parts.Method10882_A(P_0, P_1);
		if (Parts.Method10881_A(PcSlot.Cooler)?.Id == "cool_box")
		{
			Type1151_q type1151_q = Parts.Method10881_A(PcSlot.Cpu);
			if (type1151_q == null || type1151_q.BoxCooler == 0)
			{
				Parts.Method10882_A(PcSlot.Cooler, null);
			}
		}
		if (Parts.Method10881_A(PcSlot.Cooler) == null && (Parts.Method10881_A(PcSlot.Cpu)?.BoxCooler ?? 0) > 0 && Sim.Method12049_A(PcSlot.Cooler))
		{
			Parts.Method10882_A(PcSlot.Cooler, "cool_box");
		}
		Type1142_Q.Method10943_A(Parts, (IReadOnlyCollection<PcSlot>)(object)Sim.Diff.PcSlots, Sim.Method12051_A);
		Type841_x.Audio?.Method561_A((P_1 == null) ? "ui_cancel" : "part_snap", -8f);
		Method17093_h();
	}

	public void Method17083_F()
	{
		Method17081_A(null, false);
		foreach (Type1151_q item in from P_0 in Sim.PcS.Spare.Select(Type1152_R.Method11066_A)
			where P_0 != null
			select P_0)
		{
			PcSlot pcSlot = ((item.Slot == PcSlot.Storage && Parts.Method10881_A(PcSlot.Storage) != null) ? PcSlot.Storage2 : item.Slot);
			if (Parts.Method10881_A(pcSlot) == null)
			{
				Parts.Method10882_A(pcSlot, item.Id);
			}
		}
		if (Parts.Method10881_A(PcSlot.Cooler) == null && (Parts.Method10881_A(PcSlot.Cpu)?.BoxCooler ?? 0) > 0 && Sim.Method12049_A(PcSlot.Cooler))
		{
			Parts.Method10882_A(PcSlot.Cooler, "cool_box");
		}
		Type1142_Q.Method10943_A(Parts, (IReadOnlyCollection<PcSlot>)(object)Sim.Diff.PcSlots, Sim.Method12051_A);
		Type841_x.Audio?.Method561_A("part_snap", -8f);
		Method17093_h();
	}

	public void Method17084_A(PcPage P_0)
	{
		if (P_0 == PcPage.Build)
		{
			Method17086_G();
			return;
		}
		if (P_0 != Page)
		{
			int num = field16528_A.IndexOf(P_0);
			if (num >= 0)
			{
				field16528_A.RemoveRange(num, field16528_A.Count - num);
			}
			else
			{
				field16528_A.Add(Page);
			}
			Page = P_0;
		}
		field16532_B = true;
		Method17093_h();
	}

	public void Method17085_f()
	{
		if (Page != PcPage.Build)
		{
			int page;
			if (field16528_A.Count <= 0)
			{
				page = 0;
			}
			else
			{
				List<PcPage> list = field16528_A;
				page = (int)list[list.Count - 1];
			}
			Page = (PcPage)page;
			if (field16528_A.Count > 0)
			{
				field16528_A.RemoveAt(field16528_A.Count - 1);
			}
			Method17093_h();
		}
	}

	public void Method17086_G()
	{
		field16528_A.Clear();
		Page = PcPage.Build;
		Method17093_h();
	}

	public void Method17087_a(PcSlot P_0)
	{
		Slot = P_0;
		Method17084_A(PcPage.Catalog);
	}

	public void Method17088_a(string P_0)
	{
		if (Type1152_R.Method11066_A(P_0) != null)
		{
			DetailId = P_0;
			Method17084_A(PcPage.Detail);
		}
	}

	public void Method17089_A(bool P_0)
	{
		Express = P_0;
		Method17093_h();
	}

	public void Method17090_a(bool P_0)
	{
		if (P_0)
		{
			Method17084_A(PcPage.Tracking);
		}
		else
		{
			Method17086_G();
		}
	}

	public Type1323_Z Method17091_g()
	{
		return Sim.Method12074_A(Job, Parts, Express);
	}

	public bool Method17092_H()
	{
		bool flag;
		string text;
		if (Job != null)
		{
			flag = Sim.Method12075_A(Job, Parts, Express, out text);
		}
		else
		{
			Type863_A type863_A = Sim.Method12076_A(Parts, OwnNeeds, Ask, Express, out text);
			flag = type863_A != null;
			if (flag)
			{
				Job = type863_A;
			}
		}
		if (!flag)
		{
			Type841_x.Audio?.Method561_A("ui_error");
			if (text != null)
			{
				Type814_X.Method6302_A(text, ToastKind.Bad);
			}
			if (OrderButton != null && GodotObject.IsInstanceValid(OrderButton))
			{
				Type1419_p.Method14090_a(OrderButton, 8f, 0.25f);
			}
			return false;
		}
		if (Guide != null && GodotObject.IsInstanceValid(Guide) && !Guide.IsQueuedForDeletion())
		{
			Guide.Method16979_A();
		}
		Guide = null;
		Parts = new Dictionary<string, string>(Job.Pc.Parts);
		field16528_A.Clear();
		Page = PcPage.Build;
		Method17084_A(PcPage.Tracking);
		return true;
	}

	private void Method17093_h()
	{
		if (field16524_A == null || field16531_a)
		{
			return;
		}
		field16531_a = true;
		Callable.From(delegate
		{
			field16531_a = false;
			if (GodotObject.IsInstanceValid(this) && !base.IsClosing)
			{
				Method17105_i();
			}
		}).CallDeferred();
	}

	public bool Method17094_A(Type1128_n P_0)
	{
		if (P_0.field11664_A != PcSeverity.Block)
		{
			return Sim.PcWarnsShown;
		}
		return Sim.PcBlocksRefused;
	}

	private PcSeverity Method17095_A(IEnumerable<Type1128_n> P_0)
	{
		PcSeverity pcSeverity = PcSeverity.Ok;
		foreach (Type1128_n item in P_0)
		{
			if (Method17094_A(item) && item.field11664_A > pcSeverity)
			{
				pcSeverity = item.field11664_A;
			}
		}
		return pcSeverity;
	}

	public List<Type1128_n> Method17096_a(PcSlot P_0, string P_1)
	{
		return (from type1128_n in Type1133_o.Method10904_A(Parts, P_0, P_1).Where(Method17094_A)
			orderby type1128_n.field11664_A descending
			select type1128_n).ToList();
	}

	public bool Method17097_A(PcSlot P_0, Type1151_q P_1, out string P_2)
	{
		P_2 = null;
		if (Sim.Method12053_a(P_1))
		{
			P_2 = Type870_c.Method6855_b("Habis hari ini: coba lagi besok, atau pilih yang lain.");
			return true;
		}
		if (Sim.PcBlocksGreyed)
		{
			Type1128_n type1128_n = Method17096_a(P_0, P_1.Id).FirstOrDefault((Type1128_n type1128_n2) => type1128_n2.field11664_A == PcSeverity.Block);
			if (type1128_n != null)
			{
				P_2 = Type870_c.Method6859_A("Tidak bisa dipasang: {0}", type1128_n.field11668_B);
				return true;
			}
		}
		return false;
	}

	public (string Text, Color Color)? Method17098_A(Type1151_q P_0)
	{
		List<Type1156_r> list = Needs.ToList();
		if (!Sim.Diff.PcNeedMarks || list.Count == 0)
		{
			return null;
		}
		int num;
		int num2;
		int num3;
		switch (P_0.Slot)
		{
		case PcSlot.Cpu:
			num = P_0.Score;
			num2 = list.Max((Type1156_r type1156_r) => type1156_r.MinCpu);
			num3 = list.Max((Type1156_r type1156_r) => type1156_r.CpuRec);
			break;
		case PcSlot.Gpu:
			num = P_0.Score;
			num2 = list.Max((Type1156_r type1156_r) => type1156_r.MinGpu);
			num3 = list.Max((Type1156_r type1156_r) => type1156_r.GpuRec);
			break;
		case PcSlot.Ram:
			num = P_0.Gb;
			num2 = list.Max((Type1156_r type1156_r) => type1156_r.RamMin);
			num3 = list.Max((Type1156_r type1156_r) => type1156_r.RamRec);
			break;
		case PcSlot.Storage:
			num = P_0.Gb;
			num2 = (num3 = list.Max((Type1156_r type1156_r) => type1156_r.GbMin));
			if (list.Any((Type1156_r type1156_r) => type1156_r.Ssd) && !P_0.IsSsd)
			{
				return (Type870_c.Method6855_b("Butuh SSD"), Type1419_p.field13947_G);
			}
			break;
		default:
			return null;
		}
		if (num >= num3)
		{
			return (Type870_c.Method6855_b("Pas untuk pesanan"), Type1419_p.field13946_f);
		}
		if (num >= num2)
		{
			return (Type870_c.Method6855_b("Minimum saja"), Type1419_p.field13944_e);
		}
		return (Type870_c.Method6855_b("Kurang untuk pesanan"), Type1419_p.field13947_G);
	}

	protected override void Virtual_A(VBoxContainer P_0)
	{
		P_0.AddThemeConstantOverride("separation", 10);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(14);
		BackButton = Type1419_p.Method14075_A(Type870_c.Method6855_b("Kembali"), BtnStyle.Dark, 22, Method17085_f);
		BackButton.Name = "BackButton";
		BackButton.field14069_A = "ui_tab";
		BackButton.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		hBoxContainer.AddChild(BackButton, forceReadableName: false, InternalMode.Disabled);
		field16527_a = (Type2049_R.Method17842_A(Type1082_a.Method10182_A("ic_pcshop")) ? ((Control)Type1419_p.Method14076_A(Type1082_a.Method10182_A("ic_pcshop"), 58f)) : ((Control)new Type2063_s
		{
			field17311_A = Type1472_V.Kind.Cart,
			field17310_A = 58f
		}));
		hBoxContainer.AddChild(field16527_a, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(0);
		vBoxContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		vBoxContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		field16525_B = Type1419_p.Method14071_A("", 34, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true);
		field16525_B.ClipText = true;
		vBoxContainer.AddChild(field16525_B, forceReadableName: false, InternalMode.Disabled);
		field16526_b = Type1419_p.Method14071_A("", 19, Type1419_p.field13940_c, false, HorizontalAlignment.Left);
		field16526_b.ClipText = true;
		vBoxContainer.AddChild(field16526_b, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(new Type2118_Y(), forceReadableName: false, InternalMode.Disabled);
		Type2122_x type2122_x = new Type2122_x();
		type2122_x.A(base.Method14116_C);
		hBoxContainer.AddChild(type2122_x, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		field16524_A = Type1419_p.Method14078_a(8);
		field16524_A.CustomMinimumSize = new Vector2(0f, 540f);
		P_0.AddChild(field16524_A, forceReadableName: false, InternalMode.Disabled);
		Method17105_i();
		Type814_X.H(Method17093_h);
		Type814_X.A(Method17103_A);
		if (Type841_x.Audio?.Method556_A("music", "music_pc_shop", true) != null)
		{
			Type841_x.Audio.Method569_B("music_pc_shop", 1f);
		}
		if (PcGuide.Method16969_A(this))
		{
			Guide = new PcGuide(this);
			AddChild(Guide, forceReadableName: false, InternalMode.Disabled);
		}
	}

	protected override void Virtual_A()
	{
		Method17101_I();
	}

	private static void Method17101_I()
	{
		if (Type841_x.Audio != null && Type841_x.Audio.MusicName == "music_pc_shop")
		{
			Type841_x.Audio.Method569_B(GameRoot.ShopMusic, 1f);
		}
	}

	public override void _ExitTree()
	{
		Type814_X.h(Method17093_h);
		Type814_X.a(Method17103_A);
		Method17101_I();
		base._ExitTree();
	}

	private void Method17103_A(long P_0, long P_1, string P_2)
	{
		Method17093_h();
	}

	public override void _UnhandledKeyInput(InputEvent P_0)
	{
		if (P_0 is InputEventKey { Pressed: not false, Echo: false } inputEventKey && base.AcceptsKeys)
		{
			if (inputEventKey.Keycode == Key.P)
			{
				GetViewport().SetInputAsHandled();
				Method14116_C();
				return;
			}
			if (inputEventKey.Keycode == Key.Escape && Page != PcPage.Build)
			{
				GetViewport().SetInputAsHandled();
				Type841_x.Audio?.Method561_A("ui_tab", -6f);
				Method17085_f();
				return;
			}
		}
		base._UnhandledKeyInput(P_0);
	}

	private void Method17105_i()
	{
		if (ListScroll != null && GodotObject.IsInstanceValid(ListScroll))
		{
			field16529_A[field16530_a] = ListScroll.ScrollVertical;
		}
		if (field16532_B)
		{
			field16529_A[Page] = 0f;
			field16532_B = false;
		}
		foreach (Node child in field16524_A.GetChildren())
		{
			field16524_A.RemoveChild(child);
			child.QueueFree();
		}
		field16510_A.Clear();
		field16511_A.Clear();
		CheckoutButton = null;
		CheckoutReason = null;
		OrderButton = null;
		OrderReason = null;
		PickButton = null;
		CheckCard = null;
		NeedStrip = null;
		SheetCard = null;
		CatalogScroll = null;
		ListScroll = null;
		if (Job != null && !Sim.State.Tickets.Contains(Job))
		{
			Job = null;
			Parts = new Dictionary<string, string>();
			field16528_A.Clear();
			Page = PcPage.Build;
		}
		if (Page == PcPage.Detail && Type1152_R.Method11066_A(DetailId) == null)
		{
			Page = PcPage.Catalog;
		}
		var (text, text2) = Method17106_J();
		field16525_B.Text = text;
		field16526_b.Text = text2;
		field16526_b.Visible = !string.IsNullOrEmpty(text2);
		BackButton.Visible = Page != PcPage.Build;
		field16527_a.Visible = Page == PcPage.Build;
		Control control = Page switch
		{
			PcPage.Catalog => Method17020_a(), 
			PcPage.Detail => Method17024_b(), 
			PcPage.Sheet => Method17026_C(), 
			PcPage.Check => Method17028_c(), 
			PcPage.Needs => Method17029_D(), 
			PcPage.Order => Method17119_m(), 
			PcPage.Tracking => Method17031_d(), 
			PcPage.Jobs => Method17032_E(), 
			_ => Method17114_k(), 
		};
		control.SizeFlagsVertical = SizeFlags.ExpandFill;
		control.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		field16524_A.AddChild(control, forceReadableName: false, InternalMode.Disabled);
		foreach (Type2088_v item in field16524_A.Method10164_A<Type2088_v>())
		{
			item.field17415_a = 2f;
		}
		field16530_a = Page;
		if (ListScroll == null || !(field16529_A.GetValueOrDefault(Page) > 0f))
		{
			return;
		}
		ScrollContainer field16653_A = ListScroll;
		float field16654_A = field16529_A[Page];
		Callable.From(delegate
		{
			if (GodotObject.IsInstanceValid(field16653_A))
			{
				field16653_A.ScrollVertical = (int)field16654_A;
			}
		}).CallDeferred();
	}

	private (string Title, string Sub) Method17106_J()
	{
		Type1151_q type1151_q = Parts.Method10881_A(PcSlot.Mobo);
		switch (Page)
		{
		case PcPage.Catalog:
			return (Title: Type870_c.Method6859_A("PILIH {0}", Type870_c.Method6855_b(Type1152_R.Method11068_a(Slot)).ToUpperInvariant()), Sub: Type870_c.Method6859_A("{0} kartu untuk memasangnya ke rakitan. \"Detail\" membuka angka-angkanya.", Tap));
		case PcPage.Detail:
			return (Title: Type1152_R.Method11066_A(DetailId)?.Full ?? Type870_c.Method6855_b("KOMPONEN"), Sub: Type870_c.Method6855_b(Type1152_R.Method11068_a(Slot)));
		case PcPage.Sheet:
			return (Title: Type870_c.Method6855_b("LEMBAR SPESIFIKASI"), Sub: (type1151_q != null) ? Type870_c.Method6859_A("{0}: patokan semua komponen lain.", type1151_q.Full) : Type870_c.Method6855_b("Patokan semua komponen lain."));
		case PcPage.Check:
			return (Title: Type870_c.Method6855_b("PERIKSA & SIMULASI"), Sub: Type870_c.Method6855_b("Yang dikatakan pemeriksa tentang rakitan ini, dan apa yang sanggup dijalankannya."));
		case PcPage.Needs:
		{
			Type863_A job = Job;
			if (job != null)
			{
				Type1316_w pc = job.Pc;
				if (pc != null && !pc.Own)
				{
					return (Title: Type870_c.Method6859_A("PESANAN {0}", Type1077_y.Method10145_A(Job.No)), Sub: Type870_c.Method6859_A("{0}: untuk apa komputernya, dan berapa budgetnya.", Job.Customer.Name));
				}
			}
			return (Title: Type870_c.Method6855_b("RAKIT SENDIRI"), Sub: Type870_c.Method6855_b("Modal toko. Selesai dirakit, PC dipajang dan dijual."));
		}
		case PcPage.Order:
			return (Title: (Job != null && Job.Pc.Ordered.Count > 0) ? Type870_c.Method6855_b("UBAH PESANAN") : Type870_c.Method6855_b("PESAN KOMPONEN"), Sub: Type870_c.Method6855_b("Uang keluar sekarang, barangnya diantar kurir ke konter."));
		case PcPage.Tracking:
			return (Title: Type870_c.Method6855_b("PAKET & PAJANGAN"), Sub: Type870_c.Method6855_b("Paket yang sedang di jalan, PC di rak, dan isi gudang."));
		case PcPage.Jobs:
			return (Title: Type870_c.Method6855_b("PEKERJAAN RAKIT PC"), Sub: Type870_c.Method6859_A("{0} satu untuk membuka rakitannya.", Tap));
		default:
			return (Title: Type870_c.Method6855_b("TOKO KOMPONEN"), Sub: Type870_c.Method6855_b("Pre-order: merancang gratis, uang keluar saat memesan, barang diantar kurir."));
		}
	}

	private static Label Method17107_B(string P_0)
	{
		return Type1419_p.Method14071_A(P_0, 20, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true);
	}

	private static Control Method17108_j()
	{
		return new Type1472_V
		{
			field14189_A = Type1472_V.Kind.ArrowRight,
			field14190_A = Type1419_p.field13941_D,
			field14191_A = 20f,
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		};
	}

	private static Control Method17109_K()
	{
		return new Control
		{
			SizeFlagsVertical = SizeFlags.ExpandFill,
			MouseFilter = MouseFilterEnum.Ignore
		};
	}

	private ScrollContainer Method17110_A(Control P_0, string P_1)
	{
		P_0.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		MarginContainer marginContainer = Type1419_p.Method14079_A(P_0, 4, 4, 12, 6);
		marginContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		ScrollContainer scrollContainer = new ScrollContainer
		{
			HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
			FollowFocus = false,
			SizeFlagsVertical = SizeFlags.ExpandFill,
			SizeFlagsHorizontal = SizeFlags.ExpandFill
		};
		scrollContainer.Name = P_1;
		scrollContainer.AddChild(marginContainer, forceReadableName: false, InternalMode.Disabled);
		ListScroll = scrollContainer;
		return Type1419_p.Method14084_A(scrollContainer);
	}

	public static A Method17111_A<A>(A P_0) where A : Type2088_v
	{
		if (Type976_p.IsMobile)
		{
			P_0.Ready += delegate
			{
				P_0.MouseFilter = MouseFilterEnum.Pass;
			};
		}
		return P_0;
	}

	private static string Method17112_A(Type1323_Z P_0, int P_1)
	{
		if (P_0.field13060_A.Count != 0)
		{
			if (P_0.field13067_A > P_1)
			{
				if (P_0.field13067_A != P_1 + 1)
				{
					return Type870_c.Method6859_A("tiba {0} hari lagi", P_0.field13067_A - P_1);
				}
				return Type870_c.Method6855_b("tiba besok");
			}
			return Type870_c.Method6855_b("tiba hari ini");
		}
		if (P_0.field13061_a.Count <= 0)
		{
			return Type870_c.Method6855_b("tidak ada yang dikirim");
		}
		return Type870_c.Method6855_b("diambil dari gudang");
	}

	private (string Text, Color Color, bool Over)? Method17113_A(long P_0)
	{
		Type863_A job = Job;
		if (job != null)
		{
			Type1316_w pc = job.Pc;
			if (pc != null && !pc.Own && Job.Pc.Budget > 0)
			{
				long num = P_0 - Job.Pc.Budget;
				return (num > 0) ? (Type870_c.Method6859_A("lebih {0} dari budget: ditanggung toko", Type1077_y.Method10139_A(num)), Type1419_p.field13948_g, true) : (Type870_c.Method6859_A("sisa budget {0}", Type1077_y.Method10139_A(-num)), Type1419_p.field13946_f, false);
			}
		}
		return null;
	}

	private Control Method17114_k()
	{
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(8);
		vBoxContainer.AddChild(Method17115_L(), forceReadableName: false, InternalMode.Disabled);
		GridContainer gridContainer = new GridContainer
		{
			Columns = 2
		};
		gridContainer.AddThemeConstantOverride("h_separation", 8);
		gridContainer.AddThemeConstantOverride("v_separation", 6);
		List<Type1128_n> list = Type1133_o.Method10902_A(Parts);
		for (int i = 0; i < 5; i++)
		{
			gridContainer.AddChild(Method17116_A(field16533_A[i], list), forceReadableName: false, InternalMode.Disabled);
			gridContainer.AddChild(Method17116_A(field16533_A[i + 5], list), forceReadableName: false, InternalMode.Disabled);
		}
		vBoxContainer.AddChild(gridContainer, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Method17109_K(), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Method17117_l(), forceReadableName: false, InternalMode.Disabled);
		return vBoxContainer;
	}

	private Control Method17115_L()
	{
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(8);
		Type2088_v type2088_v = new Type2088_v
		{
			field17398_A = 12,
			field17399_a = 8,
			field17400_B = 10,
			field17401_b = 4,
			field17396_A = Type1419_p.field13935_A,
			field17406_B = true,
			field17408_A = "ui_tab"
		};
		type2088_v.Name = "NeedCard";
		type2088_v.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		type2088_v.A(delegate
		{
			Method17084_A(PcPage.Needs);
		});
		NeedStrip = type2088_v;
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(10);
		type2088_v.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(0);
		vBoxContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		vBoxContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		List<Type1156_r> list = Needs.ToList();
		string text = string.Join(", ", list.Select((Type1156_r P_0) => Type870_c.Method6855_b(P_0.Name)));
		Type863_A job = Job;
		if (job != null)
		{
			Type1316_w pc = job.Pc;
			if (pc != null && !pc.Own)
			{
				Type1316_w pc2 = Job.Pc;
				HBoxContainer hBoxContainer3 = Type1419_p.Method14077_A(10);
				hBoxContainer3.AddChild(Type1419_p.Method14071_A(Type870_c.Method6859_A("PESANAN {0} · {1}", Type1077_y.Method10145_A(Job.No), Job.Customer.Name), 22, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
				hBoxContainer3.AddChild(Type1419_p.Method14071_A(Type2049_R.Method17845_B(Job), 17, Type2049_R.Method17844_a(Job) ? Type1419_p.field13948_g : Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
				vBoxContainer.AddChild(hBoxContainer3, forceReadableName: false, InternalMode.Disabled);
				HBoxContainer hBoxContainer4 = Type1419_p.Method14077_A(8);
				Label label = Type1419_p.Method14071_A(Type870_c.Method6859_A("Untuk {0} · budget {1}", text, Type1077_y.Method10139_A(pc2.Budget)), 18, Type1419_p.field13940_c, false, HorizontalAlignment.Left);
				label.ClipText = true;
				label.SizeFlagsHorizontal = SizeFlags.ExpandFill;
				hBoxContainer4.AddChild(label, forceReadableName: false, InternalMode.Disabled);
				if (pc2.Brand != null)
				{
					hBoxContainer4.AddChild(Type2049_R.Method17855_A(Type870_c.Method6859_A("Prosesor harus {0}", pc2.Brand), new Color(Type1152_R.Method11074_B(pc2.Brand)), Type1419_p.field13955_K, 14), forceReadableName: false, InternalMode.Disabled);
				}
				vBoxContainer.AddChild(hBoxContainer4, forceReadableName: false, InternalMode.Disabled);
				goto IL_0366;
			}
		}
		vBoxContainer.AddChild(Type1419_p.Method14071_A((Job != null) ? Type870_c.Method6859_A("RAKIT SENDIRI {0}", Type1077_y.Method10145_A(Job.No)) : Type870_c.Method6855_b("RAKIT SENDIRI"), 22, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		Label label2 = Type1419_p.Method14071_A((list.Count > 0) ? Type870_c.Method6859_A("Target: {0}", text) : ((Job == null) ? Type870_c.Method6859_A("Modal toko, dijual dari rak. {0} untuk memilih target.", Tap) : Type870_c.Method6855_b("Tanpa target.")), 18, Type1419_p.field13940_c, false, HorizontalAlignment.Left);
		label2.ClipText = true;
		vBoxContainer.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
		goto IL_0366;
		IL_0366:
		hBoxContainer2.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer2.AddChild(Method17108_j(), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(type2088_v, forceReadableName: false, InternalMode.Disabled);
		int num = Sim.PcJobs.Count(delegate(Type863_A P_0)
		{
			TicketState state = P_0.State;
			return (uint)(state - 1) <= 1u;
		});
		Type1446_h type1446_h = Type1419_p.Method14075_A((num > 0) ? Type870_c.Method6859_A("Pekerjaan ({0})", num) : Type870_c.Method6855_b("Pekerjaan"), BtnStyle.Cream, 19, delegate
		{
			Method17084_A(PcPage.Jobs);
		});
		type1446_h.Name = "JobsTab";
		int count = Sim.PcS.Shipments.Count;
		Type1446_h type1446_h2 = Type1419_p.Method14075_A((count > 0) ? Type870_c.Method6859_A("Lacak Paket ({0})", count) : Type870_c.Method6855_b("Paket & Pajangan"), BtnStyle.Cream, 19, delegate
		{
			Method17084_A(PcPage.Tracking);
		});
		type1446_h2.Name = "TrackTab";
		Type1446_h[] array = new Type1446_h[2] { type1446_h, type1446_h2 };
		foreach (Type1446_h type1446_h3 in array)
		{
			type1446_h3.field14069_A = "ui_tab";
			type1446_h3.SizeFlagsVertical = SizeFlags.Fill;
			hBoxContainer.AddChild(type1446_h3, forceReadableName: false, InternalMode.Disabled);
		}
		return hBoxContainer;
	}

	private Type2088_v Method17116_A(PcSlot P_0, List<Type1128_n> P_1)
	{
		Type1151_q type1151_q = Parts.Method10881_A(P_0);
		bool flag = !Sim.Method12049_A(P_0);
		Type2088_v type2088_v = new Type2088_v
		{
			field17398_A = 10,
			field17399_a = 6,
			field17400_B = 8,
			field17401_b = 3,
			field17406_B = true,
			field17408_A = "ui_tab",
			field17396_A = Type1419_p.field13936_a
		};
		type2088_v.Name = "Slot_" + P_0;
		type2088_v.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		type2088_v.CustomMinimumSize = new Vector2(0f, 62f);
		type2088_v.A(delegate
		{
			Method17087_a(P_0);
		});
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(10);
		type2088_v.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		string text = ((type1151_q != null) ? Type1152_R.Method11071_A(type1151_q) : Type1152_R.Method11072_C(P_0));
		if (Type2049_R.Method17842_A(text))
		{
			hBoxContainer.AddChild(Type1419_p.Method14076_A(text, 40f), forceReadableName: false, InternalMode.Disabled);
		}
		else
		{
			hBoxContainer.AddChild(new Type1472_V
			{
				field14189_A = Type1472_V.Kind.Box,
				field14190_A = Type1419_p.field13940_c,
				field14191_A = 30f,
				SizeFlagsVertical = SizeFlags.ShrinkCenter
			}, forceReadableName: false, InternalMode.Disabled);
		}
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(0);
		vBoxContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		vBoxContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(6);
		hBoxContainer2.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b(Type1152_R.Method11068_a(P_0)), 16, Type1419_p.field13940_c, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		if (flag)
		{
			hBoxContainer2.AddChild(Type2049_R.Method17855_A(Type870_c.Method6855_b("otomatis"), Type1419_p.field13952_i, Type1419_p.field13956_k, 12), forceReadableName: false, InternalMode.Disabled);
		}
		else if (type1151_q == null && Type1152_R.Method11070_b(P_0))
		{
			hBoxContainer2.AddChild(Type2049_R.Method17855_A(Type870_c.Method6855_b("opsional"), Type1419_p.field13937_B, Type1419_p.field13940_c, 12), forceReadableName: false, InternalMode.Disabled);
		}
		vBoxContainer.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		Label label = Type1419_p.Method14071_A((type1151_q != null) ? type1151_q.Full : (flag ? Type870_c.Method6855_b("Dipilihkan setelah komponen lain") : (Type1152_R.Method11070_b(P_0) ? Type870_c.Method6855_b("Kosong") : Type870_c.Method6859_A("{0} untuk memilih", Tap))), 20, (type1151_q != null) ? Type1419_p.field13939_C : Type1419_p.field13941_D, type1151_q != null, HorizontalAlignment.Left);
		label.ClipText = true;
		vBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		if (type1151_q != null && type1151_q.Price > 0)
		{
			hBoxContainer.AddChild(Type1419_p.Method14071_A(Type1077_y.Method10141_B(Sim.Method12051_A(type1151_q)), 19, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		}
		if (type1151_q != null)
		{
			PcSeverity pcSeverity = Method17095_A(P_1.Where((Type1128_n type1128_n) => type1128_n.field11665_A == P_0 || (P_0 == PcSlot.Storage2 && type1128_n.field11665_A == PcSlot.Storage)));
			hBoxContainer.AddChild(new Type1472_V
			{
				field14189_A = pcSeverity switch
				{
					PcSeverity.Warn => Type1472_V.Kind.Warning, 
					PcSeverity.Block => Type1472_V.Kind.Cross, 
					_ => Type1472_V.Kind.Check, 
				},
				field14190_A = pcSeverity switch
				{
					PcSeverity.Warn => Type1419_p.field13950_h, 
					PcSeverity.Block => Type1419_p.field13948_g, 
					_ => Type1419_p.field13946_f, 
				},
				field14191_A = 26f,
				SizeFlagsVertical = SizeFlags.ShrinkCenter
			}, forceReadableName: false, InternalMode.Disabled);
		}
		hBoxContainer.AddChild(Method17108_j(), forceReadableName: false, InternalMode.Disabled);
		field16510_A[P_0] = type2088_v;
		return type2088_v;
	}

	private Control Method17117_l()
	{
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(8);
		Type1323_Z type1323_Z = Method17091_g();
		Type2088_v type2088_v = new Type2088_v
		{
			field17398_A = 12,
			field17399_a = 8,
			field17400_B = 10,
			field17401_b = 4,
			field17396_A = Type1419_p.field13935_A
		};
		type2088_v.Name = "TotalCard";
		type2088_v.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(0);
		vBoxContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		vBoxContainer.CustomMinimumSize = new Vector2(300f, 0f);
		type2088_v.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(8);
		hBoxContainer2.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Total komponen"), 18, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer2.AddChild(Type1419_p.Method14071_A(Type1077_y.Method10139_A(type1323_Z.field13066_b), 26, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		(string, Color, bool)? tuple = Method17113_A(type1323_Z.field13066_b);
		if (tuple.HasValue)
		{
			(string, Color, bool) valueOrDefault = tuple.GetValueOrDefault();
			vBoxContainer.AddChild(Type1419_p.Method14071_A(valueOrDefault.Item1, 17, valueOrDefault.Item2, valueOrDefault.Item3, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		}
		string text = (Locked ? Type870_c.Method6855_b("Rakitan ini sedang di meja kerja: tidak bisa diubah.") : type1323_Z.field13068_A);
		CheckoutReason = Type1419_p.Method14073_A(text ?? "", 17, Type1419_p.field13948_g, true);
		CheckoutReason.Name = "CheckoutReason";
		CheckoutReason.Visible = text != null;
		vBoxContainer.AddChild(CheckoutReason, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(type2088_v, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(Method17118_M(), forceReadableName: false, InternalMode.Disabled);
		Type1446_h type1446_h = Type1419_p.Method14075_A(Type870_c.Method6855_b("Lembar Spesifikasi"), BtnStyle.Cream, 19, delegate
		{
			Method17084_A(PcPage.Sheet);
		});
		type1446_h.Name = "SheetButton";
		type1446_h.field14069_A = "ui_tab";
		type1446_h.SizeFlagsVertical = SizeFlags.Fill;
		hBoxContainer.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
		bool flag = Job != null && Job.Pc.Ordered.Count > 0;
		CheckoutButton = Type1419_p.Method14075_A(flag ? Type870_c.Method6855_b("Ubah Pesanan") : Type870_c.Method6855_b("Pesan"), BtnStyle.Yellow, 26, delegate
		{
			Method17084_A(PcPage.Order);
		});
		CheckoutButton.Name = "CheckoutButton";
		CheckoutButton.field14069_A = "ui_tab";
		CheckoutButton.Disabled = type1323_Z.field13068_A != null;
		CheckoutButton.Visible = !Locked;
		CheckoutButton.SizeFlagsVertical = SizeFlags.Fill;
		CheckoutButton.CustomMinimumSize = new Vector2(180f, 0f);
		hBoxContainer.AddChild(CheckoutButton, forceReadableName: false, InternalMode.Disabled);
		return hBoxContainer;
	}

	private Control Method17118_M()
	{
		List<Type1128_n> list = Type1133_o.Method10902_A(Parts).Where(Method17094_A).ToList();
		int num = list.Count((Type1128_n P_0) => P_0.field11664_A == PcSeverity.Block);
		int num2 = list.Count - num;
		List<Type1156_r> list2 = Needs.ToList();
		string text = null;
		if (list2.Count > 0 && Type1133_o.Method10905_a(Parts).Count == 0)
		{
			Type1138_P type1138_P = Type1139_p.Method10922_A(Parts, list2[0], !Sim.PcWarnsShown);
			text = ((list2.Count > 1) ? Type870_c.Method6859_A("{0}: {1} (+{2} lagi)", Type870_c.Method6855_b(list2[0].Name), type1138_P.field11690_A, list2.Count - 1) : (Type870_c.Method6855_b(list2[0].Name) + ": " + type1138_P.field11690_A));
		}
		string text2 = Type870_c.Method6859_A("{0} untuk melihat kenapa", Tap);
		string text4;
		string text5;
		Color color;
		Type1472_V.Kind field14189_A;
		if (Parts.Method10881_A(PcSlot.Mobo) == null)
		{
			Color field13940_c = Type1419_p.field13940_c;
			string text3 = Type870_c.Method6855_b("Periksa & Simulasi");
			text4 = Type870_c.Method6855_b("Belum ada yang diperiksa");
			text5 = text3;
			color = field13940_c;
			field14189_A = Type1472_V.Kind.Info;
		}
		else if (!Sim.PcBlocksRefused && !Sim.PcWarnsShown)
		{
			Color field13940_c2 = Type1419_p.field13940_c;
			string text6 = Type870_c.Method6855_b("Tanpa pemeriksaan otomatis");
			text4 = text ?? Type870_c.Method6855_b("Cocokkan sendiri dengan lembar spesifikasi");
			text5 = text6;
			color = field13940_c2;
			field14189_A = Type1472_V.Kind.Info;
		}
		else if (num > 0)
		{
			Color field13948_g = Type1419_p.field13948_g;
			string text7 = Type870_c.Method6859_A("{0} tidak bisa dipasang", num);
			text4 = ((num2 > 0) ? Type870_c.Method6859_A("dan {0} tidak maksimal", num2) : text2);
			text5 = text7;
			color = field13948_g;
			field14189_A = Type1472_V.Kind.Cross;
		}
		else if (num2 > 0)
		{
			Color field13948_g = Type1419_p.field13950_h;
			string text8 = Type870_c.Method6859_A("{0} tidak maksimal", num2);
			text4 = text ?? text2;
			text5 = text8;
			color = field13948_g;
			field14189_A = Type1472_V.Kind.Warning;
		}
		else
		{
			Color field13946_f = Type1419_p.field13946_f;
			string text9 = Type870_c.Method6855_b("Semua komponen cocok");
			text4 = text ?? Type870_c.Method6855_b("Periksa & Simulasi");
			text5 = text9;
			color = field13946_f;
			field14189_A = Type1472_V.Kind.Check;
		}
		Type2088_v type2088_v = new Type2088_v
		{
			field17398_A = 12,
			field17399_a = 8,
			field17400_B = 10,
			field17401_b = 4,
			field17396_A = Type1419_p.field13936_a,
			field17406_B = true,
			field17408_A = "ui_tab"
		};
		type2088_v.Name = "CheckCard";
		type2088_v.CustomMinimumSize = new Vector2(330f, 0f);
		type2088_v.A(delegate
		{
			Method17084_A(PcPage.Check);
		});
		CheckCard = type2088_v;
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(10);
		type2088_v.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(new Type1472_V
		{
			field14189_A = field14189_A,
			field14190_A = color,
			field14191_A = 30f,
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		}, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(0);
		vBoxContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		vBoxContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		vBoxContainer.AddChild(Type1419_p.Method14071_A(text5, 19, (color == Type1419_p.field13940_c) ? Type1419_p.field13939_C : color, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		Label label = Type1419_p.Method14071_A(text4, 16, Type1419_p.field13940_c, false, HorizontalAlignment.Left);
		label.ClipText = true;
		vBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(Method17108_j(), forceReadableName: false, InternalMode.Disabled);
		return type2088_v;
	}

	private Control Method17119_m()
	{
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(8);
		Type1323_Z type1323_Z = Method17091_g();
		bool flag = Job == null || Job.Pc.Own;
		int day = Sim.State.Day;
		Type2088_v type2088_v = new Type2088_v
		{
			field17398_A = 14,
			field17399_a = 10,
			field17400_B = 10,
			field17401_b = 4,
			field17396_A = Type1419_p.field13935_A
		};
		type2088_v.Name = "OrderSummary";
		VBoxContainer vBoxContainer2 = Type1419_p.Method14078_a(2);
		type2088_v.AddChild(vBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(10);
		hBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Total komponen"), 20, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(Type1419_p.Method14071_A(Type1077_y.Method10139_A(type1323_Z.field13066_b), 26, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		(string, Color, bool)? tuple = Method17113_A(type1323_Z.field13066_b);
		if (tuple.HasValue)
		{
			(string, Color, bool) valueOrDefault = tuple.GetValueOrDefault();
			hBoxContainer.AddChild(Type1419_p.Method14071_A(valueOrDefault.Item1, 18, valueOrDefault.Item2, valueOrDefault.Item3, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		}
		vBoxContainer2.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		Type1151_q type1151_q = Parts.Method10881_A(PcSlot.Psu);
		int num = Parts.Method10884_a().Count();
		string text = ((Parts.Method10881_A(PcSlot.Cpu) == null) ? Type870_c.Method6859_A("{0} komponen", num) : ((type1151_q != null) ? Type870_c.Method6859_A("{0} komponen · butuh sekitar {1} W, PSU {2} W", num, Parts.Method10887_C(), type1151_q.Watt) : Type870_c.Method6859_A("{0} komponen · butuh sekitar {1} W", num, Parts.Method10887_C())));
		vBoxContainer2.AddChild(Type1419_p.Method14071_A(text, 18, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		if (type1323_Z.field13061_a.Count > 0)
		{
			vBoxContainer2.AddChild(Type1419_p.Method14071_A(Type870_c.Method6859_A("{0} komponen diambil dari gudang: tidak dibeli lagi.", type1323_Z.field13061_a.Count), 18, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		}
		if (type1323_Z.field13065_B > 0)
		{
			vBoxContainer2.AddChild(Type1419_p.Method14071_A(Type870_c.Method6859_A("Dikembalikan {0} komponen: {1} (potongan 15%).", type1323_Z.field13062_B.Count, Type1077_y.Method10139_A(type1323_Z.field13065_B)), 18, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		}
		vBoxContainer.AddChild(type2088_v, forceReadableName: false, InternalMode.Disabled);
		if (type1323_Z.field13060_A.Count > 0)
		{
			vBoxContainer.AddChild(Method17107_B((type1323_Z.field13060_A.Count == num) ? Type870_c.Method6855_b("YANG DIPESAN") : Type870_c.Method6855_b("YANG DIPESAN BARU")), forceReadableName: false, InternalMode.Disabled);
			GridContainer gridContainer = new GridContainer
			{
				Columns = 2
			};
			gridContainer.AddThemeConstantOverride("h_separation", 26);
			gridContainer.AddThemeConstantOverride("v_separation", 0);
			foreach (string item in type1323_Z.field13060_A)
			{
				Type1151_q type1151_q2 = Type1152_R.Method11066_A(item);
				HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(8);
				hBoxContainer2.SizeFlagsHorizontal = SizeFlags.ExpandFill;
				Label label = Type1419_p.Method14071_A(type1151_q2?.Full ?? item, 18, Type1419_p.field13939_C, false, HorizontalAlignment.Left);
				label.ClipText = true;
				label.SizeFlagsHorizontal = SizeFlags.ExpandFill;
				hBoxContainer2.AddChild(label, forceReadableName: false, InternalMode.Disabled);
				if (type1151_q2 != null && type1151_q2.Inden)
				{
					hBoxContainer2.AddChild(Type2049_R.Method17855_A(Type870_c.Method6855_b("inden"), Type1419_p.field13950_h, Type1419_p.field13955_K, 12), forceReadableName: false, InternalMode.Disabled);
				}
				hBoxContainer2.AddChild(Type1419_p.Method14071_A((type1151_q2 != null) ? Type1077_y.Method10139_A(Sim.Method12051_A(type1151_q2)) : "", 18, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
				gridContainer.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
			}
			vBoxContainer.AddChild(gridContainer, forceReadableName: false, InternalMode.Disabled);
		}
		vBoxContainer.AddChild(Method17107_B(Type870_c.Method6855_b("PENGIRIMAN")), forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer3 = Type1419_p.Method14077_A(8);
		bool[] array = new bool[2] { false, true };
		foreach (bool flag2 in array)
		{
			bool field16658_A = flag2;
			Type1323_Z type1323_Z2 = ((field16658_A == Express) ? type1323_Z : Sim.Method12074_A(Job, Parts, field16658_A));
			Type2088_v type2088_v2 = new Type2088_v
			{
				field17398_A = 14,
				field17399_a = 10,
				field17400_B = 10,
				field17401_b = 4,
				field17406_B = !Locked,
				field17408_A = "ui_tab",
				field17396_A = ((field16658_A == Express) ? Type1419_p.field13935_A : Type1419_p.field13936_a)
			};
			type2088_v2.Name = (field16658_A ? "ShipExpress" : "ShipRegular");
			type2088_v2.SizeFlagsHorizontal = SizeFlags.ExpandFill;
			if (field16658_A == Express)
			{
				type2088_v2.Accent = Type1419_p.field13951_I;
			}
			type2088_v2.A(delegate
			{
				Method17089_A(field16658_A);
			});
			VBoxContainer vBoxContainer3 = Type1419_p.Method14078_a(0);
			type2088_v2.AddChild(vBoxContainer3, forceReadableName: false, InternalMode.Disabled);
			HBoxContainer hBoxContainer4 = Type1419_p.Method14077_A(8);
			hBoxContainer4.AddChild(Type1419_p.Method14071_A(field16658_A ? Type870_c.Method6861_a("kirim", "Kilat") : Type870_c.Method6855_b("Reguler"), 24, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
			if (field16658_A == Express)
			{
				hBoxContainer4.AddChild(Type2049_R.Method17855_A(Type870_c.Method6855_b("DIPILIH"), Type1419_p.field13951_I, Type1419_p.field13956_k, 14), forceReadableName: false, InternalMode.Disabled);
			}
			hBoxContainer4.AddChild(Type2049_R.Method17853_A(Type1419_p.Method14080_A()), forceReadableName: false, InternalMode.Disabled);
			hBoxContainer4.AddChild(Type1419_p.Method14071_A((type1323_Z2.field13060_A.Count == 0) ? Type870_c.Method6855_b("tanpa ongkos") : Type870_c.Method6859_A("ongkos {0}", Type1077_y.Method10139_A(type1323_Z2.field13064_a)), 20, Type1419_p.field13939_C, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			vBoxContainer3.AddChild(hBoxContainer4, forceReadableName: false, InternalMode.Disabled);
			string text2 = Method17034_A(Method17112_A(type1323_Z2, day));
			vBoxContainer3.AddChild(Type1419_p.Method14071_A(field16658_A ? Type870_c.Method6859_A("{0} · ongkosnya mengikuti harga barang", text2) : Type870_c.Method6859_A("{0} · komponen inden lebih lama", text2), 18, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			hBoxContainer3.AddChild(type2088_v2, forceReadableName: false, InternalMode.Disabled);
		}
		vBoxContainer.AddChild(hBoxContainer3, forceReadableName: false, InternalMode.Disabled);
		if (flag)
		{
			long num2 = Sim.Method12073_A(Parts);
			long field16660_A = ((Job != null) ? Job.Pc.Ask : ((Ask > 0) ? Ask : num2));
			Type2088_v type2088_v3 = new Type2088_v
			{
				field17398_A = 14,
				field17399_a = 8,
				field17400_B = 10,
				field17401_b = 4,
				field17396_A = Type1419_p.field13936_a
			};
			type2088_v3.Name = "AskCard";
			HBoxContainer hBoxContainer5 = Type1419_p.Method14077_A(8);
			type2088_v3.AddChild(hBoxContainer5, forceReadableName: false, InternalMode.Disabled);
			hBoxContainer5.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Harga pajang"), 20, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			Type1446_h type1446_h = Type1419_p.Method14075_A("-", BtnStyle.Cream, 22, delegate
			{
				Method17120_a(field16660_A - 50000);
			});
			type1446_h.Name = "AskMinus";
			hBoxContainer5.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
			hBoxContainer5.AddChild(Type1419_p.Method14071_A(Type1077_y.Method10139_A(field16660_A), 24, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
			Type1446_h type1446_h2 = Type1419_p.Method14075_A("+", BtnStyle.Cream, 22, delegate
			{
				Method17120_a(field16660_A + 50000);
			});
			type1446_h2.Name = "AskPlus";
			hBoxContainer5.AddChild(type1446_h2, forceReadableName: false, InternalMode.Disabled);
			hBoxContainer5.AddChild(Type1419_p.Method14071_A(Type870_c.Method6859_A("wajar {0}", Type1077_y.Method10139_A(num2)), 18, Type1419_p.field13941_D, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			if (Job != null && Sim.Method12081_K(Job))
			{
				bool disabled = (type1446_h2.Disabled = true);
				type1446_h.Disabled = disabled;
				hBoxContainer5.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("sudah ada pembeli"), 18, Type1419_p.field13946_f, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			}
			else if (Sim.Method12082_A(field16660_A, num2))
			{
				hBoxContainer5.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("terlalu mahal: tidak akan laku"), 18, Type1419_p.field13948_g, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			}
			vBoxContainer.AddChild(type2088_v3, forceReadableName: false, InternalMode.Disabled);
		}
		vBoxContainer.AddChild(Method17109_K(), forceReadableName: false, InternalMode.Disabled);
		Type2088_v type2088_v4 = new Type2088_v
		{
			field17398_A = 14,
			field17399_a = 10,
			field17400_B = 10,
			field17401_b = 4,
			field17396_A = Type1419_p.field13935_A
		};
		type2088_v4.Name = "PayCard";
		HBoxContainer hBoxContainer6 = Type1419_p.Method14077_A(14);
		type2088_v4.AddChild(hBoxContainer6, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer4 = Type1419_p.Method14078_a(0);
		vBoxContainer4.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		vBoxContainer4.AddChild(Type1419_p.Method14071_A((type1323_Z.PayNow < 0) ? Type870_c.Method6855_b("Uang kembali") : Type870_c.Method6855_b("Dibayar sekarang"), 18, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer4.AddChild(Type1419_p.Method14071_A(Type1077_y.Method10139_A(Math.Abs(type1323_Z.PayNow)), 32, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer6.AddChild(vBoxContainer4, forceReadableName: false, InternalMode.Disabled);
		string text3 = (Locked ? Type870_c.Method6855_b("Rakitan ini sedang di meja kerja: tidak bisa diubah.") : type1323_Z.field13068_A);
		OrderReason = Type1419_p.Method14073_A(text3 ?? "", 18, Type1419_p.field13948_g, true);
		OrderReason.Name = "OrderReason";
		OrderReason.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		OrderReason.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		OrderReason.Modulate = new Color(1f, 1f, 1f, (text3 != null) ? 1f : 0f);
		hBoxContainer6.AddChild(OrderReason, forceReadableName: false, InternalMode.Disabled);
		bool flag4 = Job != null && Job.Pc.Ordered.Count > 0;
		OrderButton = Type1419_p.Method14075_A(flag4 ? Type870_c.Method6855_b("Ubah Pesanan") : Type870_c.Method6855_b("Pesan Sekarang"), BtnStyle.Yellow, 28, delegate
		{
			Method17092_H();
		});
		OrderButton.Name = "OrderButton";
		OrderButton.field14069_A = "";
		OrderButton.Disabled = text3 != null;
		OrderButton.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		hBoxContainer6.AddChild(OrderButton, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(type2088_v4, forceReadableName: false, InternalMode.Disabled);
		return vBoxContainer;
	}

	private void Method17120_a(long P_0)
	{
		P_0 = Math.Max(50000L, P_0);
		if (Job != null)
		{
			Sim.Method12077_A(Job, P_0);
		}
		else
		{
			Ask = P_0;
		}
		Method17093_h();
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(38)
		{
			new MethodInfo(Type1927_A.field16534_A, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1927_A.field16535_a, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "slot", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1927_A.field16536_B, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1927_A.field16537_b, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1927_A.field16538_C, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1927_A.field16539_c, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1927_A.field16540_D, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1927_A.field16541_d, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1927_A.field16542_E, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1927_A.field16543_e, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "s", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1927_A.field16544_F, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "slot", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1927_A.field16545_f, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1927_A.field16546_G, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "page", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1927_A.field16547_g, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1927_A.field16548_H, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1927_A.field16549_h, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "slot", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1927_A.field16550_I, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1927_A.field16551_i, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "on", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1927_A.field16552_J, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "on", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1927_A.field16553_j, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1927_A.field16554_K, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1927_A.field16555_k, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null),
			new MethodInfo(Type1927_A.field16556_L, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1927_A.field16557_l, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, null, null),
			new MethodInfo(Type1927_A.field16558_M, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1927_A.field16559_m, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "total", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "reason", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1927_A.field16560_N, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type1927_A.field16561_n, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1927_A.field16562_O, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Label"), exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1927_A.field16563_o, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal | MethodFlags.Static, null, null),
			new MethodInfo(Type1927_A.field16564_P, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal | MethodFlags.Static, null, null),
			new MethodInfo(Type1927_A.field16565_p, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("ScrollContainer"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "inner", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false),
				new PropertyInfo(Variant.Type.String, "name", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1927_A.field16566_Q, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1927_A.field16567_q, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1927_A.field16568_R, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1927_A.field16569_r, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1927_A.field16570_S, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1927_A.field16571_s, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "ask", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1927_A.field16534_A && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method17020_a());
			return true;
		}
		if (method == Type1927_A.field16535_a && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method17022_A(VariantUtils.ConvertTo<PcSlot>(in P_1[0])));
			return true;
		}
		if (method == Type1927_A.field16536_B && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method17023_B());
			return true;
		}
		if (method == Type1927_A.field16537_b && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method17024_b());
			return true;
		}
		if (method == Type1927_A.field16538_C && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method17026_C());
			return true;
		}
		if (method == Type1927_A.field16539_c && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method17028_c());
			return true;
		}
		if (method == Type1927_A.field16540_D && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method17029_D());
			return true;
		}
		if (method == Type1927_A.field16541_d && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method17031_d());
			return true;
		}
		if (method == Type1927_A.field16542_E && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method17032_E());
			return true;
		}
		if (method == Type1927_A.field16543_e && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method17034_A(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type1927_A.field16544_F && P_1.Count == 2)
		{
			Method17082_A(VariantUtils.ConvertTo<PcSlot>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1927_A.field16545_f && P_1.Count == 0)
		{
			Method17083_F();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1927_A.field16546_G && P_1.Count == 1)
		{
			Method17084_A(VariantUtils.ConvertTo<PcPage>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1927_A.field16547_g && P_1.Count == 0)
		{
			Method17085_f();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1927_A.field16548_H && P_1.Count == 0)
		{
			Method17086_G();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1927_A.field16549_h && P_1.Count == 1)
		{
			Method17087_a(VariantUtils.ConvertTo<PcSlot>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1927_A.field16550_I && P_1.Count == 1)
		{
			Method17088_a(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1927_A.field16551_i && P_1.Count == 1)
		{
			Method17089_A(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1927_A.field16552_J && P_1.Count == 1)
		{
			Method17090_a(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1927_A.field16553_j && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method17092_H());
			return true;
		}
		if (method == Type1927_A.field16554_K && P_1.Count == 0)
		{
			Method17093_h();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1927_A.field16555_k && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1927_A.field16556_L && P_1.Count == 0)
		{
			Virtual_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1927_A.field16557_l && P_1.Count == 0)
		{
			Method17101_I();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1927_A.field16558_M && P_1.Count == 0)
		{
			_ExitTree();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1927_A.field16559_m && P_1.Count == 3)
		{
			Method17103_A(VariantUtils.ConvertTo<long>(in P_1[0]), VariantUtils.ConvertTo<long>(in P_1[1]), VariantUtils.ConvertTo<string>(in P_1[2]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1927_A.field16560_N && P_1.Count == 1)
		{
			_UnhandledKeyInput(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1927_A.field16561_n && P_1.Count == 0)
		{
			Method17105_i();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1927_A.field16562_O && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Label>(Method17107_B(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type1927_A.field16563_o && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method17108_j());
			return true;
		}
		if (method == Type1927_A.field16564_P && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method17109_K());
			return true;
		}
		if (method == Type1927_A.field16565_p && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<ScrollContainer>(Method17110_A(VariantUtils.ConvertTo<Control>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1])));
			return true;
		}
		if (method == Type1927_A.field16566_Q && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method17114_k());
			return true;
		}
		if (method == Type1927_A.field16567_q && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method17115_L());
			return true;
		}
		if (method == Type1927_A.field16568_R && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method17117_l());
			return true;
		}
		if (method == Type1927_A.field16569_r && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method17118_M());
			return true;
		}
		if (method == Type1927_A.field16570_S && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method17119_m());
			return true;
		}
		if (method == Type1927_A.field16571_s && P_1.Count == 1)
		{
			Method17120_a(VariantUtils.ConvertTo<long>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method17123_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1927_A.field16543_e && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method17034_A(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type1927_A.field16557_l && P_1.Count == 0)
		{
			Method17101_I();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1927_A.field16562_O && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Label>(Method17107_B(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type1927_A.field16563_o && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method17108_j());
			return true;
		}
		if (method == Type1927_A.field16564_P && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method17109_K());
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1927_A.field16534_A)
		{
			return true;
		}
		if (method == Type1927_A.field16535_a)
		{
			return true;
		}
		if (method == Type1927_A.field16536_B)
		{
			return true;
		}
		if (method == Type1927_A.field16537_b)
		{
			return true;
		}
		if (method == Type1927_A.field16538_C)
		{
			return true;
		}
		if (method == Type1927_A.field16539_c)
		{
			return true;
		}
		if (method == Type1927_A.field16540_D)
		{
			return true;
		}
		if (method == Type1927_A.field16541_d)
		{
			return true;
		}
		if (method == Type1927_A.field16542_E)
		{
			return true;
		}
		if (method == Type1927_A.field16543_e)
		{
			return true;
		}
		if (method == Type1927_A.field16544_F)
		{
			return true;
		}
		if (method == Type1927_A.field16545_f)
		{
			return true;
		}
		if (method == Type1927_A.field16546_G)
		{
			return true;
		}
		if (method == Type1927_A.field16547_g)
		{
			return true;
		}
		if (method == Type1927_A.field16548_H)
		{
			return true;
		}
		if (method == Type1927_A.field16549_h)
		{
			return true;
		}
		if (method == Type1927_A.field16550_I)
		{
			return true;
		}
		if (method == Type1927_A.field16551_i)
		{
			return true;
		}
		if (method == Type1927_A.field16552_J)
		{
			return true;
		}
		if (method == Type1927_A.field16553_j)
		{
			return true;
		}
		if (method == Type1927_A.field16554_K)
		{
			return true;
		}
		if (method == Type1927_A.field16555_k)
		{
			return true;
		}
		if (method == Type1927_A.field16556_L)
		{
			return true;
		}
		if (method == Type1927_A.field16557_l)
		{
			return true;
		}
		if (method == Type1927_A.field16558_M)
		{
			return true;
		}
		if (method == Type1927_A.field16559_m)
		{
			return true;
		}
		if (method == Type1927_A.field16560_N)
		{
			return true;
		}
		if (method == Type1927_A.field16561_n)
		{
			return true;
		}
		if (method == Type1927_A.field16562_O)
		{
			return true;
		}
		if (method == Type1927_A.field16563_o)
		{
			return true;
		}
		if (method == Type1927_A.field16564_P)
		{
			return true;
		}
		if (method == Type1927_A.field16565_p)
		{
			return true;
		}
		if (method == Type1927_A.field16566_Q)
		{
			return true;
		}
		if (method == Type1927_A.field16567_q)
		{
			return true;
		}
		if (method == Type1927_A.field16568_R)
		{
			return true;
		}
		if (method == Type1927_A.field16569_r)
		{
			return true;
		}
		if (method == Type1927_A.field16570_S)
		{
			return true;
		}
		if (method == Type1927_A.field16571_s)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1928_a.field16572_A)
		{
			Page = VariantUtils.ConvertTo<PcPage>(in value);
			return true;
		}
		if (name == Type1928_a.field16573_a)
		{
			Slot = VariantUtils.ConvertTo<PcSlot>(in value);
			return true;
		}
		if (name == Type1928_a.field16574_B)
		{
			DetailId = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type1928_a.field16575_b)
		{
			Express = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1928_a.field16577_c)
		{
			Ask = VariantUtils.ConvertTo<long>(in value);
			return true;
		}
		if (name == Type1928_a.field16578_D)
		{
			BackButton = VariantUtils.ConvertTo<Type1446_h>(in value);
			return true;
		}
		if (name == Type1928_a.field16579_d)
		{
			CheckoutButton = VariantUtils.ConvertTo<Type1446_h>(in value);
			return true;
		}
		if (name == Type1928_a.field16580_E)
		{
			CheckoutReason = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1928_a.field16581_e)
		{
			OrderButton = VariantUtils.ConvertTo<Type1446_h>(in value);
			return true;
		}
		if (name == Type1928_a.field16582_F)
		{
			OrderReason = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1928_a.field16583_f)
		{
			PickButton = VariantUtils.ConvertTo<Type1446_h>(in value);
			return true;
		}
		if (name == Type1928_a.field16584_G)
		{
			CheckCard = VariantUtils.ConvertTo<Type2088_v>(in value);
			return true;
		}
		if (name == Type1928_a.field16585_g)
		{
			NeedStrip = VariantUtils.ConvertTo<Type2088_v>(in value);
			return true;
		}
		if (name == Type1928_a.field16586_H)
		{
			SheetCard = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type1928_a.field16587_h)
		{
			CatalogScroll = VariantUtils.ConvertTo<ScrollContainer>(in value);
			return true;
		}
		if (name == Type1928_a.field16588_I)
		{
			ListScroll = VariantUtils.ConvertTo<ScrollContainer>(in value);
			return true;
		}
		if (name == Type1928_a.field16589_i)
		{
			Guide = VariantUtils.ConvertTo<PcGuide>(in value);
			return true;
		}
		if (name == Type1928_a.field16592_K)
		{
			field16524_A = VariantUtils.ConvertTo<VBoxContainer>(in value);
			return true;
		}
		if (name == Type1928_a.field16593_k)
		{
			field16525_B = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1928_a.field16594_L)
		{
			field16526_b = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1928_a.field16595_l)
		{
			field16527_a = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type1928_a.field16596_M)
		{
			field16530_a = VariantUtils.ConvertTo<PcPage>(in value);
			return true;
		}
		if (name == Type1928_a.field16597_m)
		{
			field16531_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1928_a.field16598_N)
		{
			field16532_B = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1928_a.field16572_A)
		{
			value = VariantUtils.CreateFrom<PcPage>(Page);
			return true;
		}
		if (name == Type1928_a.field16573_a)
		{
			value = VariantUtils.CreateFrom<PcSlot>(Slot);
			return true;
		}
		if (name == Type1928_a.field16574_B)
		{
			value = VariantUtils.CreateFrom<string>(DetailId);
			return true;
		}
		bool from;
		if (name == Type1928_a.field16575_b)
		{
			from = Express;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1928_a.field16576_C)
		{
			from = Tracking;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1928_a.field16577_c)
		{
			value = VariantUtils.CreateFrom<long>(Ask);
			return true;
		}
		Type1446_h from2;
		if (name == Type1928_a.field16578_D)
		{
			from2 = BackButton;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type1928_a.field16579_d)
		{
			from2 = CheckoutButton;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		Label from3;
		if (name == Type1928_a.field16580_E)
		{
			from3 = CheckoutReason;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type1928_a.field16581_e)
		{
			from2 = OrderButton;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type1928_a.field16582_F)
		{
			from3 = OrderReason;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type1928_a.field16583_f)
		{
			from2 = PickButton;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		Type2088_v from4;
		if (name == Type1928_a.field16584_G)
		{
			from4 = CheckCard;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type1928_a.field16585_g)
		{
			from4 = NeedStrip;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type1928_a.field16586_H)
		{
			value = VariantUtils.CreateFrom<Control>(SheetCard);
			return true;
		}
		ScrollContainer from5;
		if (name == Type1928_a.field16587_h)
		{
			from5 = CatalogScroll;
			value = VariantUtils.CreateFrom(in from5);
			return true;
		}
		if (name == Type1928_a.field16588_I)
		{
			from5 = ListScroll;
			value = VariantUtils.CreateFrom(in from5);
			return true;
		}
		if (name == Type1928_a.field16589_i)
		{
			value = VariantUtils.CreateFrom<PcGuide>(Guide);
			return true;
		}
		if (name == Type1928_a.field16590_J)
		{
			from = Locked;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1928_a.field16591_j)
		{
			from = IsLocked;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1928_a.field16592_K)
		{
			value = VariantUtils.CreateFrom(in field16524_A);
			return true;
		}
		if (name == Type1928_a.field16593_k)
		{
			value = VariantUtils.CreateFrom(in field16525_B);
			return true;
		}
		if (name == Type1928_a.field16594_L)
		{
			value = VariantUtils.CreateFrom(in field16526_b);
			return true;
		}
		if (name == Type1928_a.field16595_l)
		{
			value = VariantUtils.CreateFrom(in field16527_a);
			return true;
		}
		if (name == Type1928_a.field16596_M)
		{
			value = VariantUtils.CreateFrom(in field16530_a);
			return true;
		}
		if (name == Type1928_a.field16597_m)
		{
			value = VariantUtils.CreateFrom(in field16531_a);
			return true;
		}
		if (name == Type1928_a.field16598_N)
		{
			value = VariantUtils.CreateFrom(in field16532_B);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, Type1928_a.field16572_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1928_a.field16573_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1928_a.field16574_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1928_a.field16575_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1928_a.field16576_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1928_a.field16577_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1928_a.field16578_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1928_a.field16579_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1928_a.field16580_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1928_a.field16581_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1928_a.field16582_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1928_a.field16583_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1928_a.field16584_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1928_a.field16585_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1928_a.field16586_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1928_a.field16587_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1928_a.field16588_I, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1928_a.field16589_i, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1928_a.field16592_K, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1928_a.field16593_k, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1928_a.field16594_L, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1928_a.field16595_l, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1928_a.field16596_M, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1928_a.field16597_m, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1928_a.field16598_N, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1928_a.field16590_J, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1928_a.field16591_j, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1928_a.field16572_A, Variant.From<PcPage>(Page));
		P_0.AddProperty(Type1928_a.field16573_a, Variant.From<PcSlot>(Slot));
		P_0.AddProperty(Type1928_a.field16574_B, Variant.From<string>(DetailId));
		P_0.AddProperty(Type1928_a.field16575_b, Variant.From<bool>(Express));
		P_0.AddProperty(Type1928_a.field16577_c, Variant.From<long>(Ask));
		P_0.AddProperty(Type1928_a.field16578_D, Variant.From<Type1446_h>(BackButton));
		P_0.AddProperty(Type1928_a.field16579_d, Variant.From<Type1446_h>(CheckoutButton));
		P_0.AddProperty(Type1928_a.field16580_E, Variant.From<Label>(CheckoutReason));
		P_0.AddProperty(Type1928_a.field16581_e, Variant.From<Type1446_h>(OrderButton));
		P_0.AddProperty(Type1928_a.field16582_F, Variant.From<Label>(OrderReason));
		P_0.AddProperty(Type1928_a.field16583_f, Variant.From<Type1446_h>(PickButton));
		P_0.AddProperty(Type1928_a.field16584_G, Variant.From<Type2088_v>(CheckCard));
		P_0.AddProperty(Type1928_a.field16585_g, Variant.From<Type2088_v>(NeedStrip));
		P_0.AddProperty(Type1928_a.field16586_H, Variant.From<Control>(SheetCard));
		P_0.AddProperty(Type1928_a.field16587_h, Variant.From<ScrollContainer>(CatalogScroll));
		P_0.AddProperty(Type1928_a.field16588_I, Variant.From<ScrollContainer>(ListScroll));
		P_0.AddProperty(Type1928_a.field16589_i, Variant.From<PcGuide>(Guide));
		P_0.AddProperty(Type1928_a.field16592_K, Variant.From(in field16524_A));
		P_0.AddProperty(Type1928_a.field16593_k, Variant.From(in field16525_B));
		P_0.AddProperty(Type1928_a.field16594_L, Variant.From(in field16526_b));
		P_0.AddProperty(Type1928_a.field16595_l, Variant.From(in field16527_a));
		P_0.AddProperty(Type1928_a.field16596_M, Variant.From(in field16530_a));
		P_0.AddProperty(Type1928_a.field16597_m, Variant.From(in field16531_a));
		P_0.AddProperty(Type1928_a.field16598_N, Variant.From(in field16532_B));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1928_a.field16572_A, out var value))
		{
			Page = value.As<PcPage>();
		}
		if (P_0.TryGetProperty(Type1928_a.field16573_a, out var value2))
		{
			Slot = value2.As<PcSlot>();
		}
		if (P_0.TryGetProperty(Type1928_a.field16574_B, out var value3))
		{
			DetailId = value3.As<string>();
		}
		if (P_0.TryGetProperty(Type1928_a.field16575_b, out var value4))
		{
			Express = value4.As<bool>();
		}
		if (P_0.TryGetProperty(Type1928_a.field16577_c, out var value5))
		{
			Ask = value5.As<long>();
		}
		if (P_0.TryGetProperty(Type1928_a.field16578_D, out var value6))
		{
			BackButton = value6.As<Type1446_h>();
		}
		if (P_0.TryGetProperty(Type1928_a.field16579_d, out var value7))
		{
			CheckoutButton = value7.As<Type1446_h>();
		}
		if (P_0.TryGetProperty(Type1928_a.field16580_E, out var value8))
		{
			CheckoutReason = value8.As<Label>();
		}
		if (P_0.TryGetProperty(Type1928_a.field16581_e, out var value9))
		{
			OrderButton = value9.As<Type1446_h>();
		}
		if (P_0.TryGetProperty(Type1928_a.field16582_F, out var value10))
		{
			OrderReason = value10.As<Label>();
		}
		if (P_0.TryGetProperty(Type1928_a.field16583_f, out var value11))
		{
			PickButton = value11.As<Type1446_h>();
		}
		if (P_0.TryGetProperty(Type1928_a.field16584_G, out var value12))
		{
			CheckCard = value12.As<Type2088_v>();
		}
		if (P_0.TryGetProperty(Type1928_a.field16585_g, out var value13))
		{
			NeedStrip = value13.As<Type2088_v>();
		}
		if (P_0.TryGetProperty(Type1928_a.field16586_H, out var value14))
		{
			SheetCard = value14.As<Control>();
		}
		if (P_0.TryGetProperty(Type1928_a.field16587_h, out var value15))
		{
			CatalogScroll = value15.As<ScrollContainer>();
		}
		if (P_0.TryGetProperty(Type1928_a.field16588_I, out var value16))
		{
			ListScroll = value16.As<ScrollContainer>();
		}
		if (P_0.TryGetProperty(Type1928_a.field16589_i, out var value17))
		{
			Guide = value17.As<PcGuide>();
		}
		if (P_0.TryGetProperty(Type1928_a.field16592_K, out var value18))
		{
			field16524_A = value18.As<VBoxContainer>();
		}
		if (P_0.TryGetProperty(Type1928_a.field16593_k, out var value19))
		{
			field16525_B = value19.As<Label>();
		}
		if (P_0.TryGetProperty(Type1928_a.field16594_L, out var value20))
		{
			field16526_b = value20.As<Label>();
		}
		if (P_0.TryGetProperty(Type1928_a.field16595_l, out var value21))
		{
			field16527_a = value21.As<Control>();
		}
		if (P_0.TryGetProperty(Type1928_a.field16596_M, out var value22))
		{
			field16530_a = value22.As<PcPage>();
		}
		if (P_0.TryGetProperty(Type1928_a.field16597_m, out var value23))
		{
			field16531_a = value23.As<bool>();
		}
		if (P_0.TryGetProperty(Type1928_a.field16598_N, out var value24))
		{
			field16532_B = value24.As<bool>();
		}
	}

	[CompilerGenerated]
	private void Method17131_N()
	{
		Method17082_A(Slot, null);
		Method17086_G();
	}

	[CompilerGenerated]
	private void Method17132_n()
	{
		Method17084_A(PcPage.Sheet);
	}

	[CompilerGenerated]
	private void Method17133_O()
	{
		field16528_A.Clear();
		Page = PcPage.Build;
		Method17087_a(PcSlot.Mobo);
	}

	[CompilerGenerated]
	private static void Method17134_A(string P_0, bool P_1, bool P_2, ref Type1933_D P_3)
	{
		P_3.field16646_A.AddChild(Type1419_p.Method14071_A(P_0, P_1 ? 16 : 19, P_1 ? Type1419_p.field13941_D : (P_2 ? Type1419_p.field13939_C : Type1419_p.field13940_c), P_2, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
	}

	[CompilerGenerated]
	private void Method17135_o()
	{
		Method17081_A(null);
	}

	[CompilerGenerated]
	private void Method17136_P()
	{
		field16531_a = false;
		if (GodotObject.IsInstanceValid(this) && !base.IsClosing)
		{
			Method17105_i();
		}
	}

	[CompilerGenerated]
	private void Method17137_p()
	{
		Method17084_A(PcPage.Needs);
	}

	[CompilerGenerated]
	private void Method17138_Q()
	{
		Method17084_A(PcPage.Jobs);
	}

	[CompilerGenerated]
	private void Method17139_q()
	{
		Method17084_A(PcPage.Tracking);
	}

	[CompilerGenerated]
	private void Method17140_R()
	{
		Method17084_A(PcPage.Sheet);
	}

	[CompilerGenerated]
	private void Method17141_r()
	{
		Method17084_A(PcPage.Order);
	}

	[CompilerGenerated]
	private void Method17142_S()
	{
		Method17084_A(PcPage.Check);
	}

	[CompilerGenerated]
	private void Method17143_s()
	{
		Method17092_H();
	}
}
