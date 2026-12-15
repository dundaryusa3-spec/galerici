using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_C;
using Recovered_M;
using Recovered_a;
using Recovered_b;
using Recovered_c;
using Recovered_r;

namespace Recovered_D;

public class Type1889_M : PanelContainer
{
	public class Type1890_A : MethodName
	{
		public static readonly StringName field16282_A = "Mark";

		public static readonly StringName field16283_a = "Build";

		public static readonly StringName field16284_B = "PriceTextRect";

		public static readonly StringName field16285_b = "PunchStock";

		public static readonly StringName field16286_C = "PunchMin";

		public static readonly StringName field16287_c = "PunchPrice";
	}

	public class Type1891_a : PropertyName
	{
		public static readonly StringName field16288_A = "Smart";

		public static readonly StringName field16289_a = "StockLabel";

		public static readonly StringName field16290_B = "StockCell";

		public static readonly StringName field16291_b = "MinLabel";

		public static readonly StringName field16292_C = "Minus";

		public static readonly StringName field16293_c = "Plus";

		public static readonly StringName field16294_D = "Order1";

		public static readonly StringName field16295_d = "Order5";

		public static readonly StringName field16296_E = "Fill";

		public static readonly StringName field16297_e = "Status";

		public static readonly StringName field16298_F = "Low";

		public static readonly StringName field16299_f = "Out";

		public static readonly StringName field16300_G = "Needed";

		public static readonly StringName field16301_g = "Missing";

		public static readonly StringName field16302_H = "NeedShown";

		public static readonly StringName field16303_h = "MissingText";

		public static readonly StringName field16304_I = "KwText";

		public static readonly StringName field16305_i = "PriceText";

		public static readonly StringName field16306_J = "Kw";

		public static readonly StringName field16307_j = "Retur";

		public static readonly StringName field16308_K = "ReturOnly";

		public static readonly StringName field16309_k = "Returnable";

		public static readonly StringName field16310_L = "ShownStock";

		public static readonly StringName field16311_l = "LastRow";

		public static readonly StringName field16312_M = "PriceCell";

		public static readonly StringName field16313_m = "_lastRow";

		public static readonly StringName field16314_N = "_box";

		public static readonly StringName field16315_n = "_chip";

		public static readonly StringName field16316_O = "_needChip";

		public static readonly StringName field16317_o = "_kwChip";

		public static readonly StringName field16318_P = "_chipText";

		public static readonly StringName field16319_p = "_missLabel";

		public static readonly StringName field16320_Q = "_packLabel";

		public static readonly StringName field16321_q = "_chipBox";

		public static readonly StringName field16322_R = "_price";

		public static readonly StringName field16323_r = "_priceUnit";
	}

	public class Type1892_B : SignalName
	{
	}

	[CompilerGenerated]
	private readonly Type1091_D field16247_A;

	[CompilerGenerated]
	private readonly bool field16248_A;

	[CompilerGenerated]
	private Label field16249_A;

	[CompilerGenerated]
	private Control field16250_A;

	[CompilerGenerated]
	private Label field16251_a;

	[CompilerGenerated]
	private Type1893_G field16252_A;

	[CompilerGenerated]
	private Type1893_G field16253_a;

	[CompilerGenerated]
	private Type1893_G field16254_B;

	[CompilerGenerated]
	private Type1893_G field16255_b;

	[CompilerGenerated]
	private Type1893_G field16256_C;

	[CompilerGenerated]
	private string field16257_A = "";

	[CompilerGenerated]
	private bool field16258_a;

	[CompilerGenerated]
	private bool field16259_B;

	[CompilerGenerated]
	private int field16260_A;

	[CompilerGenerated]
	private int field16261_a;

	[CompilerGenerated]
	private bool field16262_b;

	[CompilerGenerated]
	private bool field16263_C;

	[CompilerGenerated]
	private readonly bool field16264_c;

	[CompilerGenerated]
	private int field16265_B;

	[CompilerGenerated]
	private int field16266_b;

	private bool field16267_D;

	private StyleBoxFlat field16268_A;

	[CompilerGenerated]
	private Action<Type1889_M, int> field16269_A;

	[CompilerGenerated]
	private Action<Type1889_M, int> field16270_a;

	[CompilerGenerated]
	private Action<Type1889_M> field16271_A;

	private PanelContainer field16272_A;

	private PanelContainer field16273_a;

	private PanelContainer field16274_B;

	private Label field16275_B;

	private Label field16276_b;

	private Label field16277_C;

	private StyleBoxFlat field16278_a;

	private Label field16279_c;

	private Label field16280_D;

	[CompilerGenerated]
	private Control field16281_a;

	public Type1091_D Part
	{
		[CompilerGenerated]
		get
		{
			return field16247_A;
		}
	}

	public bool Smart
	{
		[CompilerGenerated]
		get
		{
			return field16248_A;
		}
	}

	public Label StockLabel
	{
		[CompilerGenerated]
		get
		{
			return field16249_A;
		}
		[CompilerGenerated]
		private set
		{
			field16249_A = value;
		}
	}

	public Control StockCell
	{
		[CompilerGenerated]
		get
		{
			return field16250_A;
		}
		[CompilerGenerated]
		private set
		{
			field16250_A = value;
		}
	}

	public Label MinLabel
	{
		[CompilerGenerated]
		get
		{
			return field16251_a;
		}
		[CompilerGenerated]
		private set
		{
			field16251_a = value;
		}
	}

	public Type1893_G Minus
	{
		[CompilerGenerated]
		get
		{
			return field16252_A;
		}
		[CompilerGenerated]
		private set
		{
			field16252_A = value;
		}
	}

	public Type1893_G Plus
	{
		[CompilerGenerated]
		get
		{
			return field16253_a;
		}
		[CompilerGenerated]
		private set
		{
			field16253_a = value;
		}
	}

	public Type1893_G Order1
	{
		[CompilerGenerated]
		get
		{
			return field16254_B;
		}
		[CompilerGenerated]
		private set
		{
			field16254_B = value;
		}
	}

	public Type1893_G Order5
	{
		[CompilerGenerated]
		get
		{
			return field16255_b;
		}
		[CompilerGenerated]
		private set
		{
			field16255_b = value;
		}
	}

	public Type1893_G Fill
	{
		[CompilerGenerated]
		get
		{
			return field16256_C;
		}
		[CompilerGenerated]
		private set
		{
			field16256_C = value;
		}
	}

	public string Status
	{
		[CompilerGenerated]
		get
		{
			return field16257_A;
		}
		[CompilerGenerated]
		private set
		{
			field16257_A = value;
		}
	}

	public bool Low
	{
		[CompilerGenerated]
		get
		{
			return field16258_a;
		}
		[CompilerGenerated]
		private set
		{
			field16258_a = value;
		}
	}

	public bool Out
	{
		[CompilerGenerated]
		get
		{
			return field16259_B;
		}
		[CompilerGenerated]
		private set
		{
			field16259_B = value;
		}
	}

	public int Needed
	{
		[CompilerGenerated]
		get
		{
			return field16260_A;
		}
		[CompilerGenerated]
		private set
		{
			field16260_A = value;
		}
	}

	public int Missing
	{
		[CompilerGenerated]
		get
		{
			return field16261_a;
		}
		[CompilerGenerated]
		private set
		{
			field16261_a = value;
		}
	}

	public bool NeedShown => field16273_a?.Visible ?? false;

	public string MissingText
	{
		get
		{
			Label label = field16276_b;
			if (label == null || !label.Visible)
			{
				return "";
			}
			return field16276_b.Text;
		}
	}

	public string KwText
	{
		get
		{
			PanelContainer panelContainer = field16274_B;
			if (panelContainer == null || !panelContainer.Visible)
			{
				return "";
			}
			return field16274_B.Method10162_A<Label>("Text")?.Text ?? "";
		}
	}

	public string PriceText => field16279_c?.Text ?? "";

	public bool Kw
	{
		[CompilerGenerated]
		get
		{
			return field16262_b;
		}
		[CompilerGenerated]
		private set
		{
			field16262_b = value;
		}
	}

	public bool Retur
	{
		[CompilerGenerated]
		get
		{
			return field16263_C;
		}
		[CompilerGenerated]
		private set
		{
			field16263_C = value;
		}
	}

	public bool ReturOnly
	{
		[CompilerGenerated]
		get
		{
			return field16264_c;
		}
		[CompilerGenerated]
		init
		{
			field16264_c = value;
		}
	}

	public int Returnable
	{
		[CompilerGenerated]
		get
		{
			return field16265_B;
		}
		[CompilerGenerated]
		private set
		{
			field16265_B = value;
		}
	}

	public int ShownStock
	{
		[CompilerGenerated]
		get
		{
			return field16266_b;
		}
		[CompilerGenerated]
		private set
		{
			field16266_b = value;
		}
	}

	public bool LastRow
	{
		get
		{
			return field16267_D;
		}
		set
		{
			field16267_D = value;
			if (field16268_A != null)
			{
				field16268_A.BorderWidthBottom = ((!value) ? 2 : 0);
			}
		}
	}

	public Control PriceCell
	{
		[CompilerGenerated]
		get
		{
			return field16281_a;
		}
		[CompilerGenerated]
		private set
		{
			field16281_a = value;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public void A(Action<Type1889_M, int> P_0)
	{
		Action<Type1889_M, int> action = field16269_A;
		Action<Type1889_M, int> action2;
		do
		{
			action2 = action;
			Action<Type1889_M, int> value = (Action<Type1889_M, int>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field16269_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void a(Action<Type1889_M, int> P_0)
	{
		Action<Type1889_M, int> action = field16269_A;
		Action<Type1889_M, int> action2;
		do
		{
			action2 = action;
			Action<Type1889_M, int> value = (Action<Type1889_M, int>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field16269_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void B(Action<Type1889_M, int> P_0)
	{
		Action<Type1889_M, int> action = field16270_a;
		Action<Type1889_M, int> action2;
		do
		{
			action2 = action;
			Action<Type1889_M, int> value = (Action<Type1889_M, int>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field16270_a, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void b(Action<Type1889_M, int> P_0)
	{
		Action<Type1889_M, int> action = field16270_a;
		Action<Type1889_M, int> action2;
		do
		{
			action2 = action;
			Action<Type1889_M, int> value = (Action<Type1889_M, int>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field16270_a, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void A(Action<Type1889_M> P_0)
	{
		Action<Type1889_M> action = field16271_A;
		Action<Type1889_M> action2;
		do
		{
			action2 = action;
			Action<Type1889_M> value = (Action<Type1889_M>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field16271_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void a(Action<Type1889_M> P_0)
	{
		Action<Type1889_M> action = field16271_A;
		Action<Type1889_M> action2;
		do
		{
			action2 = action;
			Action<Type1889_M> value = (Action<Type1889_M>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field16271_A, value, action2);
		}
		while ((object)action != action2);
	}

	public Type1889_M(Type1091_D P_0, bool P_1)
	{
		field16247_A = P_0;
		field16248_A = P_1;
		Method16811_A();
	}

	public static string Method16809_A(Type1091_D P_0)
	{
		if (P_0 == null || P_0.PackQty <= 1)
		{
			return Type870_c.Method6855_b("biji");
		}
		return Type870_c.Method6855_b("pak");
	}

	internal static PanelContainer Method16810_A(string P_0, Color P_1)
	{
		PanelContainer panelContainer = Type2049_R.Method17855_A(P_0, P_1, Type1872_l.field15824_d, 15);
		panelContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		return panelContainer;
	}

	private void Method16811_A()
	{
		base.Name = "Row_" + Part.Id;
		base.MouseFilter = MouseFilterEnum.Ignore;
		base.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		base.CustomMinimumSize = new Vector2(0f, LapakPosPanel.RowH);
		field16268_A = new StyleBoxFlat
		{
			BgColor = Colors.Transparent,
			BorderColor = Type1872_l.field15825_E,
			BorderWidthBottom = ((!field16267_D) ? 2 : 0)
		};
		StyleBoxFlat styleBoxFlat = field16268_A;
		float contentMarginLeft = (field16268_A.ContentMarginRight = 22f);
		styleBoxFlat.ContentMarginLeft = contentMarginLeft;
		AddThemeStyleboxOverride("panel", field16268_A);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(LapakPosPanel.ColGap);
		AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		bool isMobile = Type976_p.IsMobile;
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(14);
		hBoxContainer2.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		float num2 = (isMobile ? 56f : 48f);
		PanelContainer panelContainer = new PanelContainer
		{
			SizeFlagsVertical = SizeFlags.ShrinkCenter,
			MouseFilter = MouseFilterEnum.Ignore
		};
		StyleBoxFlat styleBoxFlat2 = Type1419_p.Method14062_A(Type1872_l.field15823_D, 12);
		styleBoxFlat2.SetContentMarginAll(4f);
		panelContainer.AddThemeStyleboxOverride("panel", styleBoxFlat2);
		if (Type2049_R.Method17842_A(Type1082_a.Method10211_E(Part.Id)))
		{
			TextureRect textureRect = Type1419_p.Method14076_A(Type1082_a.Method10211_E(Part.Id), num2);
			textureRect.TextureFilter = TextureFilterEnum.LinearWithMipmaps;
			panelContainer.AddChild(textureRect, forceReadableName: false, InternalMode.Disabled);
		}
		else
		{
			panelContainer.AddChild(new Type1472_V
			{
				field14189_A = Type1472_V.Kind.Box,
				field14190_A = Type1872_l.field15822_c,
				field14191_A = num2
			}, forceReadableName: false, InternalMode.Disabled);
		}
		hBoxContainer2.AddChild(panelContainer, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(0);
		vBoxContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		vBoxContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		vBoxContainer.ClipContents = true;
		Label label = Type1419_p.Method14071_A(Type870_c.Method6855_b(Part.Name), 25, Type1872_l.field15820_b, true, HorizontalAlignment.Left);
		label.ClipText = true;
		label.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
		label.TooltipText = Type870_c.Method6855_b(Part.Desc ?? "");
		label.MouseFilter = (MouseFilterEnum)(string.IsNullOrEmpty(Part.Desc) ? 2 : 1);
		vBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		Control control = new Control
		{
			Name = "MarksBox",
			ClipContents = true,
			MouseFilter = MouseFilterEnum.Ignore,
			CustomMinimumSize = new Vector2(0f, 24f)
		};
		control.SizeFlagsHorizontal = SizeFlags.Fill;
		HBoxContainer hBoxContainer3 = Type1419_p.Method14077_A(8);
		hBoxContainer3.Name = "Marks";
		hBoxContainer3.CustomMinimumSize = new Vector2(0f, 24f);
		field16277_C = Type1419_p.Method14071_A((Part.PackQty > 1) ? Type870_c.Method6859_A("Isi {0}", Part.PackQty) : Type870_c.Method6861_a("pos", "Satuan"), 18, Type1872_l.field15821_C, false, HorizontalAlignment.Left);
		hBoxContainer3.AddChild(field16277_C, forceReadableName: false, InternalMode.Disabled);
		field16273_a = Method16810_A(Type870_c.Method6855_b("DIBUTUHKAN"), Type1872_l.field15828_f);
		field16273_a.Name = "Need";
		field16273_a.Visible = false;
		hBoxContainer3.AddChild(field16273_a, forceReadableName: false, InternalMode.Disabled);
		field16276_b = Type1419_p.Method14071_A("", 18, Type1872_l.field15829_G, true, HorizontalAlignment.Left);
		field16276_b.Name = "Missing";
		field16276_b.Visible = false;
		hBoxContainer3.AddChild(field16276_b, forceReadableName: false, InternalMode.Disabled);
		field16274_B = Method16810_A("KW", Type1872_l.field15829_G);
		field16274_B.Name = "Kw";
		field16274_B.TooltipText = Type870_c.Method6855_b("Part tiruan di laci: dipakai lebih dulu");
		field16274_B.MouseFilter = MouseFilterEnum.Pass;
		field16274_B.Visible = false;
		hBoxContainer3.AddChild(field16274_B, forceReadableName: false, InternalMode.Disabled);
		control.AddChild(hBoxContainer3, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(control, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer2.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer4 = Type1419_p.Method14077_A(12);
		hBoxContainer4.CustomMinimumSize = new Vector2(LapakPosPanel.Method16447_A(Smart), 0f);
		StockCell = hBoxContainer4;
		StockLabel = Type1419_p.Method14071_A("0", 30, Type1872_l.field15820_b, false, HorizontalAlignment.Right, true);
		StockLabel.CustomMinimumSize = new Vector2(48f, 0f);
		StockLabel.TooltipText = Type870_c.Method6855_b("Stok di Laci Part");
		StockLabel.MouseFilter = MouseFilterEnum.Pass;
		hBoxContainer4.AddChild(StockLabel, forceReadableName: false, InternalMode.Disabled);
		if (Smart)
		{
			field16272_A = new PanelContainer
			{
				MouseFilter = MouseFilterEnum.Ignore,
				SizeFlagsVertical = SizeFlags.ShrinkCenter
			};
			field16278_a = Type1419_p.Method14062_A(Type1872_l.field15831_H, 16);
			StyleBoxFlat styleBoxFlat3 = field16278_a;
			contentMarginLeft = (field16278_a.ContentMarginRight = 12f);
			styleBoxFlat3.ContentMarginLeft = contentMarginLeft;
			field16278_a.ContentMarginTop = 2f;
			field16278_a.ContentMarginBottom = 4f;
			field16272_A.AddThemeStyleboxOverride("panel", field16278_a);
			field16275_B = Type1419_p.Method14071_A("", 19, Type1872_l.field15818_a, true, HorizontalAlignment.Left);
			field16272_A.AddChild(field16275_B, forceReadableName: false, InternalMode.Disabled);
			hBoxContainer4.AddChild(field16272_A, forceReadableName: false, InternalMode.Disabled);
		}
		hBoxContainer.AddChild(hBoxContainer4, forceReadableName: false, InternalMode.Disabled);
		if (Smart)
		{
			float stepSize = LapakPosPanel.StepSize;
			HBoxContainer hBoxContainer5 = Type1419_p.Method14077_A(0);
			hBoxContainer5.CustomMinimumSize = new Vector2(LapakPosPanel.ColMin, 0f);
			hBoxContainer5.SizeFlagsVertical = SizeFlags.ShrinkCenter;
			Minus = new Type1893_G
			{
				Name = "Minus",
				Look = Type1893_G.Style.Quiet,
				field16327_A = Type1893_G.Sign.Minus,
				CustomMinimumSize = new Vector2(stepSize, stepSize),
				field16328_A = "",
				TooltipText = Type870_c.Method6855_b("Kurangi stok minimum")
			};
			Minus.Pressed += delegate
			{
				field16269_A?.Invoke(this, -1);
			};
			hBoxContainer5.AddChild(Minus, forceReadableName: false, InternalMode.Disabled);
			MinLabel = Type1419_p.Method14071_A("—", 27, Type1872_l.field15820_b, true, HorizontalAlignment.Center);
			MinLabel.CustomMinimumSize = new Vector2(64f, 0f);
			hBoxContainer5.AddChild(MinLabel, forceReadableName: false, InternalMode.Disabled);
			Plus = new Type1893_G
			{
				Name = "Plus",
				Look = Type1893_G.Style.Quiet,
				field16327_A = Type1893_G.Sign.Plus,
				CustomMinimumSize = new Vector2(stepSize, stepSize),
				field16328_A = "",
				TooltipText = Type870_c.Method6855_b("Tambah stok minimum")
			};
			Plus.Pressed += delegate
			{
				field16269_A?.Invoke(this, 1);
			};
			hBoxContainer5.AddChild(Plus, forceReadableName: false, InternalMode.Disabled);
			hBoxContainer.AddChild(hBoxContainer5, forceReadableName: false, InternalMode.Disabled);
		}
		VBoxContainer vBoxContainer2 = Type1419_p.Method14078_a(0);
		vBoxContainer2.CustomMinimumSize = new Vector2(LapakPosPanel.ColPrice, 0f);
		vBoxContainer2.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		field16279_c = Type1419_p.Method14071_A("", 24, Type1872_l.field15820_b, true, HorizontalAlignment.Right);
		vBoxContainer2.AddChild(field16279_c, forceReadableName: false, InternalMode.Disabled);
		field16280_D = Type1419_p.Method14071_A(Type870_c.Method6859_A("per {0}", Method16809_A(Part)), 17, Type1872_l.field15821_C, false, HorizontalAlignment.Right);
		vBoxContainer2.AddChild(field16280_D, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(vBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		PriceCell = vBoxContainer2;
		HBoxContainer hBoxContainer6 = Type1419_p.Method14077_A(8);
		hBoxContainer6.CustomMinimumSize = new Vector2(LapakPosPanel.Method16452_a(Smart), 0f);
		hBoxContainer6.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		if (Smart)
		{
			MarginContainer marginContainer = new MarginContainer
			{
				MouseFilter = MouseFilterEnum.Ignore,
				CustomMinimumSize = new Vector2(LapakPosPanel.FillW, 0f)
			};
			Fill = new Type1893_G
			{
				Name = "Fill",
				Look = Type1893_G.Style.Primary,
				FontSize = 22,
				field16328_A = "",
				ClipText = true,
				Visible = false
			};
			Fill.Pressed += delegate
			{
				field16271_A?.Invoke(this);
			};
			marginContainer.AddChild(Fill, forceReadableName: false, InternalMode.Disabled);
			hBoxContainer6.AddChild(marginContainer, forceReadableName: false, InternalMode.Disabled);
		}
		Order1 = new Type1893_G
		{
			Name = "Order1",
			Text = Type1966_p.OrderWord,
			Look = Type1893_G.Style.Quiet,
			FontSize = 22,
			field16328_A = ""
		};
		Order1.CustomMinimumSize = new Vector2(LapakPosPanel.BtnW, 0f);
		Order1.Pressed += delegate
		{
			field16270_a?.Invoke(this, 1);
		};
		hBoxContainer6.AddChild(Order1, forceReadableName: false, InternalMode.Disabled);
		Order5 = new Type1893_G
		{
			Name = "Order5",
			Text = Type870_c.Method6855_b("Pesan 5"),
			Look = Type1893_G.Style.Quiet,
			FontSize = 22,
			field16328_A = ""
		};
		Order5.CustomMinimumSize = new Vector2(LapakPosPanel.BtnW, 0f);
		Order5.Pressed += delegate
		{
			field16270_a?.Invoke(this, 5);
		};
		hBoxContainer6.AddChild(Order5, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(hBoxContainer6, forceReadableName: false, InternalMode.Disabled);
		Minus?.Method16846_A();
		Plus?.Method16846_A();
		Fill?.Method16846_A();
		Order1.Method16846_A();
		Order5.Method16846_A();
		if (Type841_x.Sim != null && Type841_x.State != null)
		{
			Method16815_A(Type841_x.Sim, Type841_x.State, Kw, Needed, Missing);
		}
	}

	public Rect2 Method16814_a()
	{
		if (PriceCell == null)
		{
			return default(Rect2);
		}
		Rect2 globalRect = PriceCell.GetGlobalRect();
		float num = Mathf.Max(field16279_c.GetMinimumSize().X, field16280_D.GetMinimumSize().X);
		return new Rect2(globalRect.End.X - num, globalRect.Position.Y, num, globalRect.Size.Y);
	}

	public void Method16815_A(Type1218_G P_0, Type867_b P_1, bool P_2, int P_3, int P_4, bool P_5 = false)
	{
		string id = Part.Id;
		int num = P_1.Method6802_A(id);
		int num2 = (Smart ? P_0.Method12105_Y(id) : 0);
		Kw = P_2;
		Retur = P_5;
		Returnable = (P_5 ? P_0.Method12123_ac(id) : 0);
		Needed = P_3;
		Missing = P_4;
		Low = Smart && P_0.Method12109_Z(id);
		Out = Low && num <= 0;
		ShownStock = num;
		Status = ((num2 <= 0) ? "" : (Out ? "Habis" : (Low ? "Menipis" : "Aman")));
		StockLabel.Text = num.ToString();
		StockLabel.AddThemeColorOverride("font_color", (num <= 0 && (Out || !Smart || num2 <= 0)) ? Type1872_l.field15829_G : (Low ? Type1872_l.field15826_e : Type1872_l.field15820_b));
		if (field16273_a.Visible != P_3 > 0)
		{
			field16273_a.Visible = P_3 > 0;
		}
		bool flag = !Type976_p.IsMobile || !Smart || P_3 <= 0;
		if (field16277_C.Visible != flag)
		{
			field16277_C.Visible = flag;
		}
		if (field16276_b.Visible != P_4 > 0)
		{
			field16276_b.Visible = P_4 > 0;
		}
		if (P_4 > 0)
		{
			field16276_b.Text = Type870_c.Method6859_A("kurang {0}", P_4);
		}
		int num3 = P_0.Method11683_f(id);
		if (field16274_B.Visible != num3 > 0)
		{
			field16274_B.Visible = num3 > 0;
		}
		if (num3 > 0)
		{
			Type2049_R.Method17856_A(field16274_B, Type870_c.Method6859_A("{0} KW", num3), Type1872_l.field15829_G);
		}
		if (Smart)
		{
			field16272_A.Modulate = new Color(1f, 1f, 1f, (num2 > 0) ? 1f : 0f);
			if (num2 > 0)
			{
				field16275_B.Text = Type870_c.Method6861_a("pos", Status);
				field16275_B.AddThemeColorOverride("font_color", Out ? Type1872_l.field15829_G : (Low ? Type1872_l.field15826_e : Type1872_l.field15818_a));
				field16278_a.BgColor = (Out ? Type1872_l.field15830_g : (Low ? Type1872_l.field15827_F : Type1872_l.field15831_H));
			}
			MinLabel.Text = ((num2 > 0) ? num2.ToString() : "—");
			MinLabel.AddThemeColorOverride("font_color", (num2 > 0) ? Type1872_l.field15820_b : Type1872_l.field15822_c);
			Minus.Method16843_A(num2 > 0);
			Plus.Method16843_A(num2 < 20);
		}
		string text = (P_5 ? Type870_c.Method6855_b("Retur 1") : Type1966_p.OrderWord);
		string text2 = (P_5 ? Type870_c.Method6855_b("Retur 5") : Type870_c.Method6855_b("Pesan 5"));
		if (Order1.Text != text)
		{
			Order1.Text = text;
		}
		if (Order5.Text != text2)
		{
			Order5.Text = text2;
		}
		string text3 = (P_5 ? Type870_c.Method6855_b("per biji") : Type870_c.Method6859_A("per {0}", Method16809_A(Part)));
		if (field16280_D.Text != text3)
		{
			field16280_D.Text = text3;
		}
		if (P_5)
		{
			long num4 = P_0.Method12119_ab(id);
			field16279_c.Text = "+" + Type1077_y.Method10139_A(num4);
			field16279_c.AddThemeColorOverride("font_color", Type1872_l.field15818_a);
			string text4 = ((num <= 0) ? Type870_c.Method6855_b("Stok kosong") : ((num - P_0.Method11683_f(id) <= 0) ? Type870_c.Method6855_b("Part tiruan tidak diterima grosir") : ((P_0.ReturLeftToday <= 0) ? Type870_c.Method6855_b("Jatah retur hari ini habis") : Type870_c.Method6855_b("Masih dipakai servisan di rak antrian"))));
			Order1.Method16843_A(Returnable >= 1);
			Order1.TooltipText = ((Returnable >= 1) ? Type870_c.Method6859_A("Retur 1 biji: +{0}", Type1077_y.Method10139_A(num4)) : text4);
			Order5.Method16843_A(Returnable >= 5);
			Order5.TooltipText = ((Returnable >= 5) ? Type870_c.Method6859_A("Retur 5 biji: +{0}", Type1077_y.Method10139_A(num4 * 5)) : ((Returnable >= 1) ? Type870_c.Method6859_A("Hanya {0} biji yang bisa diretur", Returnable) : text4));
			Type1893_G fill = Fill;
			if (fill != null && fill.Visible)
			{
				Fill.Visible = false;
			}
			return;
		}
		long num5 = P_0.Method12245_A(id, false, P_2);
		long num6 = P_0.Method12365_ak(id);
		field16279_c.Text = Type1077_y.Method10139_A(num5);
		field16279_c.AddThemeColorOverride("font_color", (P_2 || num5 > num6) ? Type1872_l.field15829_G : ((num5 < num6) ? Type1872_l.field15818_a : Type1872_l.field15820_b));
		string text5 = Method16809_A(Part);
		Order1.Method16843_A(P_1.Money >= num5);
		Order1.TooltipText = ((P_1.Money >= num5) ? Type870_c.Method6859_A("Pesan 1 {0}: {1}", text5, Type1077_y.Method10139_A(num5)) : Type870_c.Method6855_b("Uang kas tidak cukup"));
		Order5.Method16843_A(P_1.Money >= num5 * 5);
		Order5.TooltipText = ((P_1.Money >= num5 * 5) ? Type870_c.Method6859_A("Pesan 5 {0}: {1}", text5, Type1077_y.Method10139_A(num5 * 5)) : Type870_c.Method6855_b("Uang kas tidak cukup"));
		if (Fill != null)
		{
			bool flag2 = Low && !P_2;
			if (Fill.Visible != flag2)
			{
				Fill.Visible = flag2;
			}
			if (flag2)
			{
				int num7 = P_0.Method12112_aA(id);
				long num8 = P_0.Method12113_aa(id);
				Fill.Text = Type1963_P.RestockWord + " · " + Type1077_y.Method10139_A(num8);
				Fill.Method16843_A(P_1.Money >= num8);
				Fill.TooltipText = ((P_1.Money >= num8) ? Type870_c.Method6859_A("Pesan {0} {1} supaya stok kembali ke batas {2}", num7, text5, num2) : Type870_c.Method6855_b("Uang kas tidak cukup"));
			}
		}
	}

	public void Method16816_B()
	{
		if (StockLabel != null && IsInsideTree())
		{
			Type1419_p.Method14089_A(StockLabel, 1.3f, 0.24f);
		}
	}

	public void Method16817_b()
	{
		if (MinLabel != null && IsInsideTree())
		{
			Type1419_p.Method14089_A(MinLabel, 1.16f, 0.16f);
		}
	}

	public void Method16818_C()
	{
		if (field16279_c != null && IsInsideTree() && IsVisibleInTree())
		{
			Type1419_p.Method14089_A(field16279_c, 1.1f, 0.2f);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(6)
		{
			new MethodInfo(Type1890_A.field16282_A, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("PanelContainer"), exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "bg", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1890_A.field16283_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1890_A.field16284_B, new PropertyInfo(Variant.Type.Rect2, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1890_A.field16285_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1890_A.field16286_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1890_A.field16287_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1890_A.field16282_A && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<PanelContainer>(Method16810_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<Color>(in P_1[1])));
			return true;
		}
		if (method == Type1890_A.field16283_a && P_1.Count == 0)
		{
			Method16811_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1890_A.field16284_B && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Rect2>(Method16814_a());
			return true;
		}
		if (method == Type1890_A.field16285_b && P_1.Count == 0)
		{
			Method16816_B();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1890_A.field16286_C && P_1.Count == 0)
		{
			Method16817_b();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1890_A.field16287_c && P_1.Count == 0)
		{
			Method16818_C();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method16821_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1890_A.field16282_A && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<PanelContainer>(Method16810_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<Color>(in P_1[1])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1890_A.field16282_A)
		{
			return true;
		}
		if (method == Type1890_A.field16283_a)
		{
			return true;
		}
		if (method == Type1890_A.field16284_B)
		{
			return true;
		}
		if (method == Type1890_A.field16285_b)
		{
			return true;
		}
		if (method == Type1890_A.field16286_C)
		{
			return true;
		}
		if (method == Type1890_A.field16287_c)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1891_a.field16289_a)
		{
			StockLabel = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1891_a.field16290_B)
		{
			StockCell = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type1891_a.field16291_b)
		{
			MinLabel = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1891_a.field16292_C)
		{
			Minus = VariantUtils.ConvertTo<Type1893_G>(in value);
			return true;
		}
		if (name == Type1891_a.field16293_c)
		{
			Plus = VariantUtils.ConvertTo<Type1893_G>(in value);
			return true;
		}
		if (name == Type1891_a.field16294_D)
		{
			Order1 = VariantUtils.ConvertTo<Type1893_G>(in value);
			return true;
		}
		if (name == Type1891_a.field16295_d)
		{
			Order5 = VariantUtils.ConvertTo<Type1893_G>(in value);
			return true;
		}
		if (name == Type1891_a.field16296_E)
		{
			Fill = VariantUtils.ConvertTo<Type1893_G>(in value);
			return true;
		}
		if (name == Type1891_a.field16297_e)
		{
			Status = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type1891_a.field16298_F)
		{
			Low = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1891_a.field16299_f)
		{
			Out = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1891_a.field16300_G)
		{
			Needed = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type1891_a.field16301_g)
		{
			Missing = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type1891_a.field16306_J)
		{
			Kw = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1891_a.field16307_j)
		{
			Retur = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1891_a.field16309_k)
		{
			Returnable = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type1891_a.field16310_L)
		{
			ShownStock = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type1891_a.field16311_l)
		{
			LastRow = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1891_a.field16312_M)
		{
			PriceCell = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type1891_a.field16313_m)
		{
			field16267_D = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1891_a.field16314_N)
		{
			field16268_A = VariantUtils.ConvertTo<StyleBoxFlat>(in value);
			return true;
		}
		if (name == Type1891_a.field16315_n)
		{
			field16272_A = VariantUtils.ConvertTo<PanelContainer>(in value);
			return true;
		}
		if (name == Type1891_a.field16316_O)
		{
			field16273_a = VariantUtils.ConvertTo<PanelContainer>(in value);
			return true;
		}
		if (name == Type1891_a.field16317_o)
		{
			field16274_B = VariantUtils.ConvertTo<PanelContainer>(in value);
			return true;
		}
		if (name == Type1891_a.field16318_P)
		{
			field16275_B = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1891_a.field16319_p)
		{
			field16276_b = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1891_a.field16320_Q)
		{
			field16277_C = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1891_a.field16321_q)
		{
			field16278_a = VariantUtils.ConvertTo<StyleBoxFlat>(in value);
			return true;
		}
		if (name == Type1891_a.field16322_R)
		{
			field16279_c = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1891_a.field16323_r)
		{
			field16280_D = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		bool from;
		if (name == Type1891_a.field16288_A)
		{
			from = Smart;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		Label from2;
		if (name == Type1891_a.field16289_a)
		{
			from2 = StockLabel;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		Control from3;
		if (name == Type1891_a.field16290_B)
		{
			from3 = StockCell;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type1891_a.field16291_b)
		{
			from2 = MinLabel;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		Type1893_G from4;
		if (name == Type1891_a.field16292_C)
		{
			from4 = Minus;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type1891_a.field16293_c)
		{
			from4 = Plus;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type1891_a.field16294_D)
		{
			from4 = Order1;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type1891_a.field16295_d)
		{
			from4 = Order5;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		if (name == Type1891_a.field16296_E)
		{
			from4 = Fill;
			value = VariantUtils.CreateFrom(in from4);
			return true;
		}
		string from5;
		if (name == Type1891_a.field16297_e)
		{
			from5 = Status;
			value = VariantUtils.CreateFrom(in from5);
			return true;
		}
		if (name == Type1891_a.field16298_F)
		{
			from = Low;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1891_a.field16299_f)
		{
			from = Out;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		int from6;
		if (name == Type1891_a.field16300_G)
		{
			from6 = Needed;
			value = VariantUtils.CreateFrom(in from6);
			return true;
		}
		if (name == Type1891_a.field16301_g)
		{
			from6 = Missing;
			value = VariantUtils.CreateFrom(in from6);
			return true;
		}
		if (name == Type1891_a.field16302_H)
		{
			from = NeedShown;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1891_a.field16303_h)
		{
			from5 = MissingText;
			value = VariantUtils.CreateFrom(in from5);
			return true;
		}
		if (name == Type1891_a.field16304_I)
		{
			from5 = KwText;
			value = VariantUtils.CreateFrom(in from5);
			return true;
		}
		if (name == Type1891_a.field16305_i)
		{
			from5 = PriceText;
			value = VariantUtils.CreateFrom(in from5);
			return true;
		}
		if (name == Type1891_a.field16306_J)
		{
			from = Kw;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1891_a.field16307_j)
		{
			from = Retur;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1891_a.field16308_K)
		{
			from = ReturOnly;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1891_a.field16309_k)
		{
			from6 = Returnable;
			value = VariantUtils.CreateFrom(in from6);
			return true;
		}
		if (name == Type1891_a.field16310_L)
		{
			from6 = ShownStock;
			value = VariantUtils.CreateFrom(in from6);
			return true;
		}
		if (name == Type1891_a.field16311_l)
		{
			from = LastRow;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1891_a.field16312_M)
		{
			from3 = PriceCell;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type1891_a.field16313_m)
		{
			value = VariantUtils.CreateFrom(in field16267_D);
			return true;
		}
		if (name == Type1891_a.field16314_N)
		{
			value = VariantUtils.CreateFrom(in field16268_A);
			return true;
		}
		if (name == Type1891_a.field16315_n)
		{
			value = VariantUtils.CreateFrom(in field16272_A);
			return true;
		}
		if (name == Type1891_a.field16316_O)
		{
			value = VariantUtils.CreateFrom(in field16273_a);
			return true;
		}
		if (name == Type1891_a.field16317_o)
		{
			value = VariantUtils.CreateFrom(in field16274_B);
			return true;
		}
		if (name == Type1891_a.field16318_P)
		{
			value = VariantUtils.CreateFrom(in field16275_B);
			return true;
		}
		if (name == Type1891_a.field16319_p)
		{
			value = VariantUtils.CreateFrom(in field16276_b);
			return true;
		}
		if (name == Type1891_a.field16320_Q)
		{
			value = VariantUtils.CreateFrom(in field16277_C);
			return true;
		}
		if (name == Type1891_a.field16321_q)
		{
			value = VariantUtils.CreateFrom(in field16278_a);
			return true;
		}
		if (name == Type1891_a.field16322_R)
		{
			value = VariantUtils.CreateFrom(in field16279_c);
			return true;
		}
		if (name == Type1891_a.field16323_r)
		{
			value = VariantUtils.CreateFrom(in field16280_D);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, Type1891_a.field16288_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1891_a.field16289_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1891_a.field16290_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1891_a.field16291_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1891_a.field16292_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1891_a.field16293_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1891_a.field16294_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1891_a.field16295_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1891_a.field16296_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1891_a.field16297_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1891_a.field16298_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1891_a.field16299_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1891_a.field16300_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1891_a.field16301_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1891_a.field16302_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1891_a.field16303_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1891_a.field16304_I, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1891_a.field16305_i, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1891_a.field16306_J, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1891_a.field16307_j, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1891_a.field16308_K, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1891_a.field16309_k, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1891_a.field16310_L, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1891_a.field16311_l, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1891_a.field16313_m, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1891_a.field16314_N, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1891_a.field16315_n, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1891_a.field16316_O, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1891_a.field16317_o, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1891_a.field16318_P, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1891_a.field16319_p, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1891_a.field16320_Q, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1891_a.field16321_q, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1891_a.field16322_R, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1891_a.field16323_r, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1891_a.field16312_M, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1891_a.field16289_a, Variant.From<Label>(StockLabel));
		P_0.AddProperty(Type1891_a.field16290_B, Variant.From<Control>(StockCell));
		P_0.AddProperty(Type1891_a.field16291_b, Variant.From<Label>(MinLabel));
		P_0.AddProperty(Type1891_a.field16292_C, Variant.From<Type1893_G>(Minus));
		P_0.AddProperty(Type1891_a.field16293_c, Variant.From<Type1893_G>(Plus));
		P_0.AddProperty(Type1891_a.field16294_D, Variant.From<Type1893_G>(Order1));
		P_0.AddProperty(Type1891_a.field16295_d, Variant.From<Type1893_G>(Order5));
		P_0.AddProperty(Type1891_a.field16296_E, Variant.From<Type1893_G>(Fill));
		P_0.AddProperty(Type1891_a.field16297_e, Variant.From<string>(Status));
		P_0.AddProperty(Type1891_a.field16298_F, Variant.From<bool>(Low));
		P_0.AddProperty(Type1891_a.field16299_f, Variant.From<bool>(Out));
		P_0.AddProperty(Type1891_a.field16300_G, Variant.From<int>(Needed));
		P_0.AddProperty(Type1891_a.field16301_g, Variant.From<int>(Missing));
		P_0.AddProperty(Type1891_a.field16306_J, Variant.From<bool>(Kw));
		P_0.AddProperty(Type1891_a.field16307_j, Variant.From<bool>(Retur));
		P_0.AddProperty(Type1891_a.field16309_k, Variant.From<int>(Returnable));
		P_0.AddProperty(Type1891_a.field16310_L, Variant.From<int>(ShownStock));
		P_0.AddProperty(Type1891_a.field16311_l, Variant.From<bool>(LastRow));
		P_0.AddProperty(Type1891_a.field16312_M, Variant.From<Control>(PriceCell));
		P_0.AddProperty(Type1891_a.field16313_m, Variant.From(in field16267_D));
		P_0.AddProperty(Type1891_a.field16314_N, Variant.From(in field16268_A));
		P_0.AddProperty(Type1891_a.field16315_n, Variant.From(in field16272_A));
		P_0.AddProperty(Type1891_a.field16316_O, Variant.From(in field16273_a));
		P_0.AddProperty(Type1891_a.field16317_o, Variant.From(in field16274_B));
		P_0.AddProperty(Type1891_a.field16318_P, Variant.From(in field16275_B));
		P_0.AddProperty(Type1891_a.field16319_p, Variant.From(in field16276_b));
		P_0.AddProperty(Type1891_a.field16320_Q, Variant.From(in field16277_C));
		P_0.AddProperty(Type1891_a.field16321_q, Variant.From(in field16278_a));
		P_0.AddProperty(Type1891_a.field16322_R, Variant.From(in field16279_c));
		P_0.AddProperty(Type1891_a.field16323_r, Variant.From(in field16280_D));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1891_a.field16289_a, out var value))
		{
			StockLabel = value.As<Label>();
		}
		if (P_0.TryGetProperty(Type1891_a.field16290_B, out var value2))
		{
			StockCell = value2.As<Control>();
		}
		if (P_0.TryGetProperty(Type1891_a.field16291_b, out var value3))
		{
			MinLabel = value3.As<Label>();
		}
		if (P_0.TryGetProperty(Type1891_a.field16292_C, out var value4))
		{
			Minus = value4.As<Type1893_G>();
		}
		if (P_0.TryGetProperty(Type1891_a.field16293_c, out var value5))
		{
			Plus = value5.As<Type1893_G>();
		}
		if (P_0.TryGetProperty(Type1891_a.field16294_D, out var value6))
		{
			Order1 = value6.As<Type1893_G>();
		}
		if (P_0.TryGetProperty(Type1891_a.field16295_d, out var value7))
		{
			Order5 = value7.As<Type1893_G>();
		}
		if (P_0.TryGetProperty(Type1891_a.field16296_E, out var value8))
		{
			Fill = value8.As<Type1893_G>();
		}
		if (P_0.TryGetProperty(Type1891_a.field16297_e, out var value9))
		{
			Status = value9.As<string>();
		}
		if (P_0.TryGetProperty(Type1891_a.field16298_F, out var value10))
		{
			Low = value10.As<bool>();
		}
		if (P_0.TryGetProperty(Type1891_a.field16299_f, out var value11))
		{
			Out = value11.As<bool>();
		}
		if (P_0.TryGetProperty(Type1891_a.field16300_G, out var value12))
		{
			Needed = value12.As<int>();
		}
		if (P_0.TryGetProperty(Type1891_a.field16301_g, out var value13))
		{
			Missing = value13.As<int>();
		}
		if (P_0.TryGetProperty(Type1891_a.field16306_J, out var value14))
		{
			Kw = value14.As<bool>();
		}
		if (P_0.TryGetProperty(Type1891_a.field16307_j, out var value15))
		{
			Retur = value15.As<bool>();
		}
		if (P_0.TryGetProperty(Type1891_a.field16309_k, out var value16))
		{
			Returnable = value16.As<int>();
		}
		if (P_0.TryGetProperty(Type1891_a.field16310_L, out var value17))
		{
			ShownStock = value17.As<int>();
		}
		if (P_0.TryGetProperty(Type1891_a.field16311_l, out var value18))
		{
			LastRow = value18.As<bool>();
		}
		if (P_0.TryGetProperty(Type1891_a.field16312_M, out var value19))
		{
			PriceCell = value19.As<Control>();
		}
		if (P_0.TryGetProperty(Type1891_a.field16313_m, out var value20))
		{
			field16267_D = value20.As<bool>();
		}
		if (P_0.TryGetProperty(Type1891_a.field16314_N, out var value21))
		{
			field16268_A = value21.As<StyleBoxFlat>();
		}
		if (P_0.TryGetProperty(Type1891_a.field16315_n, out var value22))
		{
			field16272_A = value22.As<PanelContainer>();
		}
		if (P_0.TryGetProperty(Type1891_a.field16316_O, out var value23))
		{
			field16273_a = value23.As<PanelContainer>();
		}
		if (P_0.TryGetProperty(Type1891_a.field16317_o, out var value24))
		{
			field16274_B = value24.As<PanelContainer>();
		}
		if (P_0.TryGetProperty(Type1891_a.field16318_P, out var value25))
		{
			field16275_B = value25.As<Label>();
		}
		if (P_0.TryGetProperty(Type1891_a.field16319_p, out var value26))
		{
			field16276_b = value26.As<Label>();
		}
		if (P_0.TryGetProperty(Type1891_a.field16320_Q, out var value27))
		{
			field16277_C = value27.As<Label>();
		}
		if (P_0.TryGetProperty(Type1891_a.field16321_q, out var value28))
		{
			field16278_a = value28.As<StyleBoxFlat>();
		}
		if (P_0.TryGetProperty(Type1891_a.field16322_R, out var value29))
		{
			field16279_c = value29.As<Label>();
		}
		if (P_0.TryGetProperty(Type1891_a.field16323_r, out var value30))
		{
			field16280_D = value30.As<Label>();
		}
	}

	[CompilerGenerated]
	private void Method16828_c()
	{
		field16269_A?.Invoke(this, -1);
	}

	[CompilerGenerated]
	private void Method16829_D()
	{
		field16269_A?.Invoke(this, 1);
	}

	[CompilerGenerated]
	private void Method16830_d()
	{
		field16271_A?.Invoke(this);
	}

	[CompilerGenerated]
	private void Method16831_E()
	{
		field16270_a?.Invoke(this, 1);
	}

	[CompilerGenerated]
	private void Method16832_e()
	{
		field16270_a?.Invoke(this, 5);
	}
}
