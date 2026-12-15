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
using Recovered_R;
using Recovered_a;
using Recovered_b;
using Recovered_c;
using Recovered_k;
using Recovered_r;
using ServisJaya;

namespace Recovered_D;

public class Type1803_J : Control
{
	public class Type1804_A : MethodName
	{
		public static readonly StringName field15607_A = "_Ready";

		public static readonly StringName field15608_a = "Appear";

		public static readonly StringName field15609_B = "WhoButton";

		public static readonly StringName field15610_b = "Header";

		public static readonly StringName field15611_C = "DeviceRow";

		public static readonly StringName field15612_c = "TwoLines";

		public static readonly StringName field15613_D = "BuildQueued";

		public static readonly StringName field15614_d = "Compact";

		public static readonly StringName field15615_E = "PartPill";

		public static readonly StringName field15616_e = "BuildDone";
	}

	public class Type1805_a : PropertyName
	{
		public static readonly StringName field15617_A = "WhoGroup";

		public static readonly StringName field15618_a = "WorkButton";

		public static readonly StringName field15619_B = "_doneTab";

		public static readonly StringName field15620_b = "_card";

		public static readonly StringName field15621_C = "_patience";
	}

	public class Type1806_B : SignalName
	{
	}

	public static readonly Vector2 field15598_A = new Vector2(444f, 352f);

	private readonly Type863_A field15599_A;

	private readonly bool field15600_A;

	private readonly Action<Type863_A> field15601_A;

	[CompilerGenerated]
	private Control field15602_A;

	[CompilerGenerated]
	private Control field15603_a;

	private Type2088_v field15604_A;

	private Type2071_t field15605_A;

	private static readonly Color[] field15606_A = new Color[4]
	{
		Type1419_p.field13947_G,
		Type1419_p.field13949_H,
		Type1419_p.field13943_E,
		Type1419_p.field13945_F
	};

	public Type863_A Ticket => field15599_A;

	public Control WhoGroup
	{
		[CompilerGenerated]
		get
		{
			return field15602_A;
		}
		[CompilerGenerated]
		private set
		{
			field15602_A = value;
		}
	}

	public Control WorkButton
	{
		[CompilerGenerated]
		get
		{
			return field15603_a;
		}
		[CompilerGenerated]
		private set
		{
			field15603_a = value;
		}
	}

	public Type1803_J(Type863_A P_0, bool P_1, Action<Type863_A> P_2)
	{
		field15599_A = P_0;
		field15600_A = P_1;
		field15601_A = P_2;
	}

	public override void _Ready()
	{
		base.CustomMinimumSize = field15598_A;
		base.MouseFilter = MouseFilterEnum.Ignore;
		float rotationDegrees = (float)(field15599_A.No * 37 % 5 - 2) * 0.45f;
		field15604_A = new Type2088_v
		{
			field17398_A = 16,
			field17399_a = 22,
			field17400_B = 4,
			field17401_b = 9,
			field17402_A = true,
			field17403_B = field15606_A[Math.Abs(field15599_A.No) % field15606_A.Length],
			field17396_A = ((field15600_A && field15599_A.State == TicketState.Failed) ? new Color("#F6DFD3") : Type1419_p.field13936_a)
		};
		bool field15627_A = Type841_x.Sim?.AnyTech ?? false;
		bool flag = field15599_A.IsPc && Type841_x.Sim != null && Type841_x.Sim.Method12056_F(field15599_A) != PcStage.Ready;
		if (Type976_p.IsMobile && !field15600_A && flag && Type841_x.Sim.Method12056_F(field15599_A) == PcStage.Design && Type841_x.Sim.Method12178_n(field15599_A) == null)
		{
			field15604_A.field17406_B = true;
			field15604_A.A(delegate
			{
				new PcShopPanel(field15599_A).Method14110_B();
			});
		}
		else if (Type976_p.IsMobile && !field15600_A && !flag && (!field15599_A.ByAssistant || field15627_A) && Type841_x.Sim?.Method12178_n(field15599_A) == null)
		{
			field15604_A.field17406_B = true;
			field15604_A.field17408_A = "";
			field15604_A.A(delegate
			{
				if (field15627_A && !field15599_A.IsPc)
				{
					Method16137_A(field15601_A);
				}
				else
				{
					field15601_A?.Invoke(field15599_A);
				}
			});
			WorkButton = field15604_A;
		}
		AddChild(field15604_A, forceReadableName: false, InternalMode.Disabled);
		field15604_A.Position = Vector2.Zero;
		field15604_A.Size = field15598_A;
		field15604_A.PivotOffset = field15598_A / 2f;
		field15604_A.RotationDegrees = rotationDegrees;
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(7);
		field15604_A.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		if (field15600_A)
		{
			Method16147_a(vBoxContainer);
		}
		else
		{
			Method16142_A(vBoxContainer);
		}
	}

	public void Method16136_A(float P_0)
	{
		base.Modulate = new Color(1f, 1f, 1f, 0f);
		Tween tween = CreateTween();
		tween.TweenInterval(Mathf.Max(0.001f, P_0));
		tween.TweenProperty(this, "modulate:a", 1f, 0.1599999964237213);
	}

	private void Method16137_A(Action<Type863_A> P_0 = null)
	{
		Type841_x.Audio?.Method561_A("ui_click", -4f);
		new AssignDialog(field15599_A, P_0).Method14110_B();
	}

	private Control Method16138_A()
	{
		Type1218_G sim = Type841_x.Sim;
		Type1446_h type1446_h = Type1419_p.Method14075_A(field15599_A.ByAssistant ? field15599_A.WorkerName : sim.Method12387_v(field15599_A), (field15599_A.Assign != null || field15599_A.ByAssistant) ? BtnStyle.Dark : BtnStyle.Cream, 17, delegate
		{
			Method16137_A();
		});
		type1446_h.Name = "Who";
		type1446_h.field14069_A = "";
		type1446_h.ClipText = true;
		type1446_h.CustomMinimumSize = new Vector2(96f, 0f);
		type1446_h.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		type1446_h.TooltipText = Type870_c.Method6855_b("Petugas: siapa yang mengerjakan servisan ini. Klik untuk mengatur.");
		Method16144_A(type1446_h, 10f);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(4);
		hBoxContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		hBoxContainer.AddChild(new Type1472_V
		{
			field14189_A = Type1472_V.Kind.Person,
			field14190_A = Type1419_p.field13940_c,
			field14191_A = 20f,
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		}, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
		WhoGroup = hBoxContainer;
		return hBoxContainer;
	}

	private Control Method16139_A(Control P_0)
	{
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(10);
		hBoxContainer.AddChild(Type1419_p.Method14071_A(Type1077_y.Method10145_A(field15599_A.No), 36, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		if (!field15600_A)
		{
			Type1218_G sim = Type841_x.Sim;
			if (sim != null && sim.AnyTech)
			{
				hBoxContainer.AddChild(Method16138_A(), forceReadableName: false, InternalMode.Disabled);
			}
		}
		hBoxContainer.AddChild(Type2049_R.Method17853_A(Type1419_p.Method14080_A()), forceReadableName: false, InternalMode.Disabled);
		if (P_0 != null)
		{
			hBoxContainer.AddChild(P_0, forceReadableName: false, InternalMode.Disabled);
		}
		return hBoxContainer;
	}

	private Control Method16140_A(string P_0, Control P_1)
	{
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(14);
		hBoxContainer.AddChild(new Type2058_S(field15599_A.Device, 72f, true), forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(3);
		vBoxContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		vBoxContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		Label label = Type1419_p.Method14071_A(Type870_c.Method6855_b(field15599_A.Device?.Name ?? Type870_c.Method6860_d("Perangkat")), 26, Type1419_p.field13939_C, true, HorizontalAlignment.Left);
		label.ClipText = true;
		vBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		if (P_1 != null)
		{
			vBoxContainer.AddChild(P_1, forceReadableName: false, InternalMode.Disabled);
		}
		else if (P_0 != null)
		{
			Label label2 = Type1419_p.Method14071_A(P_0, 20, Type1419_p.field13940_c, false, HorizontalAlignment.Left);
			label2.ClipText = true;
			vBoxContainer.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
		}
		hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		return hBoxContainer;
	}

	private static Label Method16141_A(string P_0, Color P_1)
	{
		Label label = Type1419_p.Method14073_A(P_0, 20, P_1);
		label.MaxLinesVisible = 2;
		label.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
		label.CustomMinimumSize = new Vector2(0f, 54f);
		label.SizeFlagsVertical = SizeFlags.ShrinkBegin;
		label.ClipText = false;
		return label;
	}

	private void Method16142_A(VBoxContainer P_0)
	{
		Type1218_G sim = Type841_x.Sim;
		Type863_A type863_A = field15599_A;
		Type1279_k type1279_k = Type2049_R.Method17843_A(type863_A);
		bool flag = type863_A.WaitInShop && type1279_k != null;
		bool flag2 = Type2049_R.Method17844_a(type863_A);
		bool flag3 = type863_A.Rush && sim != null && sim.Method11681_b(type863_A);
		Control control = (type863_A.Rush ? Type2049_R.Method17855_A(flag3 ? Type870_c.Method6855_b("KILAT TELAT!") : Type870_c.Method6859_A("KILAT s/d {0}", Type1077_y.Method10143_A(type863_A.RushMinute)), flag3 ? Type1419_p.field13947_G : Type1419_p.field13950_h, Type1419_p.field13955_K, 18, Type1472_V.Kind.Bolt) : (flag ? Type2049_R.Method17855_A(Type870_c.Method6855_b("DITUNGGU"), Type1419_p.field13947_G, Type1419_p.field13955_K, 18, Type1472_V.Kind.Person) : Type2049_R.Method17855_A(flag2 ? Type870_c.Method6859_A("Telat! {0}", Type2049_R.Method17845_B(type863_A)) : Type2049_R.Method17845_B(type863_A), flag2 ? Type1419_p.field13947_G : Type1419_p.field13951_I, flag2 ? Type1419_p.field13955_K : Type1419_p.field13956_k, 18, Type1472_V.Kind.Clock)));
		P_0.AddChild(Method16139_A(control), forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(8);
		hBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Kesulitan"), 19, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(new Type2079_u
		{
			field17368_a = (type863_A.Fault?.Difficulty ?? 1),
			field17369_A = 17f
		}, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(Method16140_A(null, hBoxContainer), forceReadableName: false, InternalMode.Disabled);
		string text = type863_A.Fault?.Diagnosis ?? type863_A.Fault?.Name;
		P_0.AddChild(type863_A.IsPc ? Method16141_A((!type863_A.Pc.Own) ? Type870_c.Method6859_A("Untuk {0}. Budget komponen {1}.", string.Join(Type870_c.Method6855_b(" dan "), type863_A.Pc.NeedDefs.Select((Type1156_r type1156_r) => Type870_c.Method6855_b(type1156_r.Name))), Type1077_y.Method10139_A(type863_A.Pc.Budget)) : ((type863_A.Pc.Needs.Count > 0) ? Type870_c.Method6859_A("Rakitan toko untuk dipajang. Target: {0}.", string.Join(", ", type863_A.Pc.NeedDefs.Select((Type1156_r type1156_r) => Type870_c.Method6855_b(type1156_r.Name)))) : Type870_c.Method6855_b("Rakitan toko untuk dipajang.")), Type1419_p.field13939_C) : (type863_A.Diagnosed ? Method16141_A(Type870_c.Method6859_A("Diagnosis: {0}", (text != null) ? Type870_c.Method6855_b(text) : "-"), Type1419_p.field13939_C) : Method16141_A("“" + Type1218_G.Method12066_h(type863_A) + "”", Type1419_p.field13940_c)), forceReadableName: false, InternalMode.Disabled);
		if (Type1106_j.Method10747_A(type863_A))
		{
			HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(10);
			hBoxContainer2.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Langkah"), 19, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			Type1105_J free = type863_A.Free;
			hBoxContainer2.AddChild(Type1419_p.Method14071_A((free != null && free.CoverOff) ? Type870_c.Method6855_b("sedang dibongkar") : (Type1106_j.Method10752_C(type863_A) ? Type870_c.Method6855_b("sudah dikerjakan sebagian") : Type870_c.Method6855_b("belum dibuka")), 19, Type1419_p.field13939_C, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			P_0.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
			HBoxContainer hBoxContainer3 = Type1419_p.Method14077_A(6);
			hBoxContainer3.CustomMinimumSize = new Vector2(0f, 44f);
			hBoxContainer3.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Part"), 19, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			hBoxContainer3.AddChild(Type1419_p.Method14080_A(2f), forceReadableName: false, InternalMode.Disabled);
			hBoxContainer3.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("cari dulu kerusakannya"), 19, Type1419_p.field13941_D, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			P_0.AddChild(hBoxContainer3, forceReadableName: false, InternalMode.Disabled);
			Method16143_A(P_0, type863_A, type1279_k, flag);
			return;
		}
		Type1087_B[] steps = type863_A.Steps;
		HBoxContainer hBoxContainer4 = Type1419_p.Method14077_A(10);
		hBoxContainer4.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Langkah"), 19, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer4.AddChild(new Type2075_U
		{
			field17351_A = steps.Length,
			field17352_a = type863_A.StepIndex,
			field17353_A = 17f,
			field17354_a = 6f
		}, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer4.AddChild(Type1419_p.Method14071_A($"{Mathf.Min(type863_A.StepIndex, steps.Length)}/{steps.Length}", 19, Type1419_p.field13939_C, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(hBoxContainer4, forceReadableName: false, InternalMode.Disabled);
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		for (int num = type863_A.StepIndex; num < steps.Length; num++)
		{
			if (!string.IsNullOrEmpty(steps[num].Part))
			{
				dictionary[steps[num].Part] = dictionary.GetValueOrDefault(steps[num].Part) + 1;
			}
		}
		List<Type1088_b> field15629_A = sim?.Method12234_P(type863_A) ?? new List<Type1088_b>();
		HBoxContainer hBoxContainer5 = Type1419_p.Method14077_A(6);
		hBoxContainer5.CustomMinimumSize = new Vector2(0f, 44f);
		hBoxContainer5.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Part"), 19, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer5.AddChild(Type1419_p.Method14080_A(2f), forceReadableName: false, InternalMode.Disabled);
		if (dictionary.Count == 0)
		{
			hBoxContainer5.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("tidak perlu part"), 19, Type1419_p.field13941_D, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		}
		foreach (KeyValuePair<string, int> item in dictionary)
		{
			hBoxContainer5.AddChild(Method16145_A(item.Key, item.Value, Type841_x.State?.Method6802_A(item.Key) ?? 0), forceReadableName: false, InternalMode.Disabled);
		}
		hBoxContainer5.AddChild(Type2049_R.Method17853_A(Type1419_p.Method14080_A()), forceReadableName: false, InternalMode.Disabled);
		if (field15629_A.Count > 0 && !type863_A.ByAssistant && (sim == null || sim.BuyHints))
		{
			long num2 = 0L;
			foreach (Type1088_b item2 in field15629_A)
			{
				num2 += (sim?.Method12245_A(item2.Id, false) ?? 0) * Type2049_R.Method17869_A(Type1082_a.Method10206_b(item2.Id), item2.Qty);
			}
			Type1446_h type1446_h = Type1419_p.Method14075_A((sim != null && sim.OutageNow) ? Type870_c.Method6855_b("Listrik padam") : Type870_c.Method6859_A("Beli {0}", Type1077_y.Method10139_A(num2)), BtnStyle.Green, 19, delegate
			{
				Method16146_A(field15629_A);
			});
			type1446_h.field14068_A = true;
			type1446_h.field14069_A = "";
			bool flag4 = sim?.OutageNow ?? false;
			type1446_h.TooltipText = ((!flag4) ? Type870_c.Method6859_A("Beli part yang kurang: {0}", string.Join(", ", field15629_A.Select(delegate(Type1088_b type1088_b)
			{
				string text2 = Type1082_a.Method10206_b(type1088_b.Id)?.Name;
				return (text2 == null) ? type1088_b.Id : Type870_c.Method6855_b(text2);
			}))) : (sim.Method11752_D(type863_A) ? Type870_c.Method6855_b("Listrik padam: Lapak POS mati, dan servisan ini butuh listrik.") : Type870_c.Method6855_b("Listrik padam: Lapak POS mati. Kurir kilat di meja kerja tetap bisa.")));
			type1446_h.Disabled = flag4 || (Type841_x.State?.Money ?? 0) < num2;
			Method16144_A(type1446_h);
			hBoxContainer5.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
		}
		P_0.AddChild(hBoxContainer5, forceReadableName: false, InternalMode.Disabled);
		Method16143_A(P_0, type863_A, type1279_k, flag, field15629_A.Count > 0);
	}

	private void Method16143_A(VBoxContainer P_0, Type863_A P_1, Type1279_k P_2, bool P_3, bool P_4 = false)
	{
		P_0.AddChild(Type2049_R.Method17853_A(Type1419_p.Method14080_A(), false, true), forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(10);
		if (P_1.IsWarranty)
		{
			hBoxContainer.AddChild(Type2049_R.Method17855_A(Type870_c.Method6855_b("GARANSI"), Type1419_p.field13947_G, Type1419_p.field13955_K, 18, Type1472_V.Kind.None, true), forceReadableName: false, InternalMode.Disabled);
		}
		else
		{
			hBoxContainer.AddChild(Type1419_p.Method14071_A(Type1077_y.Method10139_A(P_1.Price), 30, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		}
		hBoxContainer.AddChild(Type2049_R.Method17853_A(Type1419_p.Method14080_A()), forceReadableName: false, InternalMode.Disabled);
		if (P_3)
		{
			VBoxContainer vBoxContainer = Type1419_p.Method14078_a(1);
			vBoxContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
			vBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Kesabaran"), 16, Type1419_p.field13940_c, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			field15605_A = new Type2071_t
			{
				field17339_A = true,
				field17340_A = 12f,
				CustomMinimumSize = new Vector2(96f, 12f),
				Value = P_2.Patience01
			};
			vBoxContainer.AddChild(field15605_A, forceReadableName: false, InternalMode.Disabled);
			hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		}
		if (P_1.ByAssistant)
		{
			PanelContainer panelContainer = new PanelContainer();
			StyleBoxFlat styleBoxFlat = Type1419_p.Method14062_A(new Color(Type1419_p.field13949_H, 0.14f), 10, 2, Type1419_p.field13949_H);
			float contentMarginLeft = (styleBoxFlat.ContentMarginRight = 12f);
			styleBoxFlat.ContentMarginLeft = contentMarginLeft;
			styleBoxFlat.ContentMarginTop = 5f;
			styleBoxFlat.ContentMarginBottom = 7f;
			panelContainer.AddThemeStyleboxOverride("panel", styleBoxFlat);
			VBoxContainer vBoxContainer2 = Type1419_p.Method14078_a(3);
			HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(6);
			hBoxContainer2.AddChild(new Type1472_V
			{
				field14189_A = Type1472_V.Kind.Lock,
				field14190_A = Type1419_p.field13949_H.Darkened(0.25f),
				field14191_A = 18f,
				SizeFlagsVertical = SizeFlags.ShrinkCenter
			}, forceReadableName: false, InternalMode.Disabled);
			hBoxContainer2.AddChild(Type1419_p.Method14071_A(Type870_c.Method6859_A("Dikerjakan {0} {1}", P_1.WorkerName, Type1077_y.Method10146_B(P_1.AssistProgress)), 19, Type1419_p.field13949_H.Darkened(0.3f), true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			vBoxContainer2.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
			vBoxContainer2.AddChild(new Type2071_t
			{
				field17338_a = Type1419_p.field13949_H,
				field17340_A = 8f,
				CustomMinimumSize = new Vector2(150f, 8f),
				Value = P_1.AssistProgress
			}, forceReadableName: false, InternalMode.Disabled);
			panelContainer.AddChild(vBoxContainer2, forceReadableName: false, InternalMode.Disabled);
			hBoxContainer.AddChild(panelContainer, forceReadableName: false, InternalMode.Disabled);
		}
		else
		{
			Type1093_E type1093_E = Type841_x.Sim?.Method12178_n(P_1);
			if (type1093_E != null)
			{
				PanelContainer panelContainer2 = new PanelContainer
				{
					Name = "ToolWait"
				};
				StyleBoxFlat styleBoxFlat2 = Type1419_p.Method14062_A(new Color(Type1419_p.field13950_h, 0.16f), 10, 2, Type1419_p.field13950_h);
				float contentMarginLeft = (styleBoxFlat2.ContentMarginRight = 12f);
				styleBoxFlat2.ContentMarginLeft = contentMarginLeft;
				styleBoxFlat2.ContentMarginTop = 5f;
				styleBoxFlat2.ContentMarginBottom = 7f;
				panelContainer2.AddThemeStyleboxOverride("panel", styleBoxFlat2);
				HBoxContainer hBoxContainer3 = Type1419_p.Method14077_A(6);
				hBoxContainer3.AddChild(new Type1472_V
				{
					field14189_A = Type1472_V.Kind.Wrench,
					field14190_A = Type1419_p.field13950_h.Darkened(0.25f),
					field14191_A = 18f,
					SizeFlagsVertical = SizeFlags.ShrinkCenter
				}, forceReadableName: false, InternalMode.Disabled);
				string text = Type1218_G.Method12180_A(type1093_E);
				hBoxContainer3.AddChild(Type1419_p.Method14071_A(Type870_c.Method6859_A("Butuh {0}", text), 19, Type1419_p.field13950_h.Darkened(0.35f), true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
				panelContainer2.AddChild(hBoxContainer3, forceReadableName: false, InternalMode.Disabled);
				panelContainer2.TooltipText = Type870_c.Method6859_A("Toko belum punya {0}: beli di menu Upgrade, tab Alat. Sampai itu servisan ini menunggu di rak.", text);
				hBoxContainer.AddChild(panelContainer2, forceReadableName: false, InternalMode.Disabled);
			}
			else if (P_1.IsPc && Type841_x.Sim != null && Type841_x.Sim.Method12056_F(P_1) == PcStage.Design)
			{
				Type1446_h type1446_h = Type1419_p.Method14075_A(Type870_c.Method6855_b("Rancang"), BtnStyle.Yellow, 24, delegate
				{
					new PcShopPanel(P_1).Method14110_B();
				});
				type1446_h.Name = "PcPlan";
				type1446_h.TooltipText = Type870_c.Method6855_b("Buka Toko Komponen: pilih komponennya dan pesan");
				Method16144_A(type1446_h, 18f);
				hBoxContainer.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
			}
			else if (P_1.IsPc && Type841_x.Sim != null && Type841_x.Sim.Method12056_F(P_1) == PcStage.Ordered)
			{
				PanelContainer panelContainer3 = new PanelContainer
				{
					Name = "ParcelWait"
				};
				StyleBoxFlat styleBoxFlat3 = Type1419_p.Method14062_A(new Color(Type1419_p.field13949_H, 0.14f), 10, 2, Type1419_p.field13949_H);
				float contentMarginLeft = (styleBoxFlat3.ContentMarginRight = 12f);
				styleBoxFlat3.ContentMarginLeft = contentMarginLeft;
				styleBoxFlat3.ContentMarginTop = 5f;
				styleBoxFlat3.ContentMarginBottom = 7f;
				panelContainer3.AddThemeStyleboxOverride("panel", styleBoxFlat3);
				HBoxContainer hBoxContainer4 = Type1419_p.Method14077_A(6);
				hBoxContainer4.AddChild(new Type1472_V
				{
					field14189_A = Type1472_V.Kind.Box,
					field14190_A = Type1419_p.field13949_H.Darkened(0.25f),
					field14191_A = 18f,
					SizeFlagsVertical = SizeFlags.ShrinkCenter
				}, forceReadableName: false, InternalMode.Disabled);
				(int Have, int Total) tuple = Type841_x.Sim.Method12057_f(P_1);
				int item = tuple.Have;
				int item2 = tuple.Total;
				int num4 = Type841_x.Sim.Method12061_H(P_1) - (Type841_x.State?.Day ?? 0);
				hBoxContainer4.AddChild(Type1419_p.Method14071_A(Type870_c.Method6859_A("Menunggu paket {0}/{1}", item, item2), 19, Type1419_p.field13949_H.Darkened(0.3f), true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
				panelContainer3.AddChild(hBoxContainer4, forceReadableName: false, InternalMode.Disabled);
				panelContainer3.TooltipText = ((num4 <= 0) ? Type870_c.Method6855_b("Komponennya masih di jalan: kurir datang hari ini.") : ((num4 == 1) ? Type870_c.Method6855_b("Komponennya masih di jalan: paket terakhir tiba besok.") : Type870_c.Method6859_A("Komponennya masih di jalan: paket terakhir tiba {0} hari lagi.", num4)));
				hBoxContainer.AddChild(panelContainer3, forceReadableName: false, InternalMode.Disabled);
			}
			else
			{
				Type1446_h type1446_h2 = Type1419_p.Method14075_A((P_1.StepIndex > 0 || Type1106_j.Method10752_C(P_1)) ? Type870_c.Method6855_b("Lanjutkan") : Type870_c.Method6855_b("Kerjakan"), BtnStyle.Yellow, 24, delegate
				{
					field15601_A?.Invoke(P_1);
				});
				type1446_h2.field14069_A = "";
				type1446_h2.TooltipText = (P_4 ? Type870_c.Method6855_b("Part belum lengkap: di meja kerja part dibeli lewat kurir kilat (lebih mahal)") : Type870_c.Method6855_b("Bawa ke meja kerja"));
				Method16144_A(type1446_h2, 18f);
				hBoxContainer.AddChild(type1446_h2, forceReadableName: false, InternalMode.Disabled);
				if (WorkButton == null)
				{
					Control control = (WorkButton = type1446_h2);
				}
			}
		}
		P_0.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
	}

	private static void Method16144_A(Type1446_h P_0, float P_1 = 12f)
	{
		P_0.Ready += delegate
		{
			string[] array = new string[4] { "normal", "hover", "pressed", "disabled" };
			foreach (string text in array)
			{
				if (P_0.GetThemeStylebox(text) is StyleBoxFlat styleBoxFlat)
				{
					bool flag = text == "pressed";
					float contentMarginLeft = (styleBoxFlat.ContentMarginRight = P_1);
					styleBoxFlat.ContentMarginLeft = contentMarginLeft;
					styleBoxFlat.ContentMarginTop = (flag ? 8 : 5) + Type1419_p.ButtonTouchPad;
					styleBoxFlat.ContentMarginBottom = (flag ? 6 : 9) + Type1419_p.ButtonTouchPad;
					styleBoxFlat.BorderWidthBottom = (flag ? 2 : 5);
					styleBoxFlat.BorderWidthTop = (flag ? 3 : 0);
				}
			}
		};
	}

	private static Control Method16145_A(string P_0, int P_1, int P_2)
	{
		bool flag = P_2 >= P_1;
		Type1091_D type1091_D = Type1082_a.Method10206_b(P_0);
		PanelContainer panelContainer = new PanelContainer
		{
			MouseFilter = MouseFilterEnum.Stop
		};
		StyleBoxFlat styleBoxFlat = Type1419_p.Method14062_A(flag ? new Color(0f, 0f, 0f, 0.06f) : new Color(Type1419_p.field13947_G, 0.14f), 8, (!flag) ? 2 : 0, Type1419_p.field13947_G);
		styleBoxFlat.ContentMarginLeft = 5f;
		styleBoxFlat.ContentMarginRight = 7f;
		styleBoxFlat.ContentMarginTop = 2f;
		styleBoxFlat.ContentMarginBottom = 2f;
		panelContainer.AddThemeStyleboxOverride("panel", styleBoxFlat);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(3);
		hBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
		if (Type2049_R.Method17842_A(Type1082_a.Method10211_E(P_0)))
		{
			TextureRect textureRect = Type1419_p.Method14076_A(Type1082_a.Method10211_E(P_0), 38f);
			textureRect.TextureFilter = TextureFilterEnum.LinearWithMipmaps;
			hBoxContainer.AddChild(textureRect, forceReadableName: false, InternalMode.Disabled);
		}
		else
		{
			hBoxContainer.AddChild(new Type1472_V
			{
				field14189_A = Type1472_V.Kind.Box,
				field14190_A = Type1419_p.field13940_c,
				field14191_A = 24f,
				SizeFlagsVertical = SizeFlags.ShrinkCenter
			}, forceReadableName: false, InternalMode.Disabled);
		}
		if (P_1 > 1)
		{
			hBoxContainer.AddChild(Type1419_p.Method14071_A("x" + P_1, 17, Type1419_p.field13939_C, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		}
		hBoxContainer.AddChild(new Type1472_V
		{
			field14189_A = (flag ? Type1472_V.Kind.Check : Type1472_V.Kind.Cross),
			field14190_A = (flag ? Type1419_p.field13946_f : Type1419_p.field13947_G),
			field14191_A = 16f,
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		}, forceReadableName: false, InternalMode.Disabled);
		panelContainer.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		object[] array = new object[3];
		string text = type1091_D?.Name;
		array[0] = ((text != null) ? Type870_c.Method6855_b(text) : P_0);
		array[1] = P_1;
		array[2] = P_2;
		panelContainer.TooltipText = Type870_c.Method6859_A("{0}: butuh {1}, stok {2}", array);
		panelContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		return panelContainer;
	}

	private void Method16146_A(List<Type1088_b> P_0)
	{
		Type1218_G sim = Type841_x.Sim;
		if (sim == null || sim.OutageNow)
		{
			return;
		}
		foreach (Type1088_b item in P_0)
		{
			Type1091_D type1091_D = Type1082_a.Method10206_b(item.Id);
			if (type1091_D != null && !sim.Method12246_A(item.Id, Type2049_R.Method17869_A(type1091_D, item.Qty)))
			{
				break;
			}
		}
	}

	private void Method16147_a(VBoxContainer P_0)
	{
		Type863_A type863_A = field15599_A;
		bool flag = type863_A.State == TicketState.Failed;
		Type1279_k type1279_k = Type2049_R.Method17843_A(type863_A);
		P_0.AddChild(Method16139_A(Type2049_R.Method17855_A(flag ? Type870_c.Method6855_b("GAGAL") : Type870_c.Method6855_b("SIAP DIAMBIL"), flag ? Type1419_p.field13947_G : Type1419_p.field13946_f, Type1419_p.field13955_K, 18, flag ? Type1472_V.Kind.Cross : Type1472_V.Kind.Check)), forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(Method16140_A(Type870_c.Method6855_b(type863_A.Fault?.Name ?? ""), null), forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(Type2049_R.Method17872_A(10f, new Color(Type1419_p.field13939_C, 0.2f)), forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(10);
		hBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Hasil servis"), 21, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(Type2049_R.Method17853_A(Type1419_p.Method14080_A()), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(Type2049_R.Method17855_A(flag ? Type870_c.Method6855_b("GAGAL") : Type870_c.Method6855_b(Type1207_C.Method11547_a(type863_A.Quality)), Type2049_R.Method17849_B(flag ? 0f : type863_A.Quality), Type1419_p.field13955_K, 19, Type1472_V.Kind.None, true), forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(new Type2071_t
		{
			field17338_a = Type2049_R.Method17849_B(flag ? 0f : type863_A.Quality),
			field17340_A = 10f,
			CustomMinimumSize = new Vector2(0f, 10f),
			Value = Mathf.Clamp(type863_A.Quality, 0.03f, 1f)
		}, forceReadableName: false, InternalMode.Disabled);
		string text;
		if (type1279_k != null)
		{
			VisitPhase phase = type1279_k.Phase;
			bool flag2 = (uint)(phase - 2) <= 1u;
			text = (flag2 ? Type870_c.Method6855_b("Pemiliknya sudah di konter") : Type870_c.Method6855_b("Pemiliknya sedang menunggu giliran"));
		}
		else
		{
			text = Type870_c.Method6859_A("Diambil: {0}", Type2049_R.Method17845_B(type863_A).ToLowerInvariant());
		}
		string text2 = text;
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(8);
		hBoxContainer2.AddChild(new Type1472_V
		{
			field14189_A = ((type1279_k != null) ? Type1472_V.Kind.Person : Type1472_V.Kind.Clock),
			field14190_A = ((type1279_k != null) ? Type1419_p.field13946_f : Type1419_p.field13940_c),
			field14191_A = 22f,
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		}, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer2.AddChild(Type1419_p.Method14071_A(text2, 21, (type1279_k != null) ? Type1419_p.field13946_f : Type1419_p.field13940_c, type1279_k != null, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(Type1419_p.Method14080_A(0f, 2f), forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer3 = Type1419_p.Method14077_A(8);
		hBoxContainer3.AddChild(new Type1472_V
		{
			field14189_A = Type1472_V.Kind.Person,
			field14190_A = Type1419_p.field13941_D,
			field14191_A = 22f,
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		}, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer3.AddChild(Type1419_p.Method14071_A(Type870_c.Method6859_A("Pemilik: {0}", type863_A.Customer?.Name ?? "-"), 21, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(hBoxContainer3, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(Type2049_R.Method17853_A(Type1419_p.Method14080_A(), false, true), forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer4 = Type1419_p.Method14077_A(10);
		hBoxContainer4.AddChild(Type1419_p.Method14071_A(flag ? Type1077_y.Method10139_A(0L) : Type1077_y.Method10139_A(type863_A.Price), 30, flag ? Type1419_p.field13948_g : Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		if (type863_A.IsWarranty)
		{
			hBoxContainer4.AddChild(Type2049_R.Method17855_A(Type870_c.Method6855_b("GARANSI"), Type1419_p.field13947_G, Type1419_p.field13955_K, 17), forceReadableName: false, InternalMode.Disabled);
		}
		else
		{
			hBoxContainer4.AddChild(Type2049_R.Method17855_A(Type870_c.Method6855_b(Type1207_C.Method11549_A(type863_A.Tier)), Type2049_R.Method17848_A(type863_A.Tier), (type863_A.Tier == PriceTier.Wajar) ? Type1419_p.field13939_C : Type1419_p.field13955_K, 17), forceReadableName: false, InternalMode.Disabled);
		}
		hBoxContainer4.AddChild(Type2049_R.Method17853_A(Type1419_p.Method14080_A()), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer4.AddChild(Type1419_p.Method14071_A(flag ? Type870_c.Method6855_b("Tidak dibayar") : (type863_A.IsWarranty ? Type870_c.Method6855_b("Servis ulang, gratis") : Type870_c.Method6855_b("Dibayar saat diambil")), 19, Type1419_p.field13941_D, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(hBoxContainer4, forceReadableName: false, InternalMode.Disabled);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(10)
		{
			new MethodInfo(Type1804_A.field15607_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1804_A.field15608_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delay", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1804_A.field15609_B, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1804_A.field15610_b, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "right", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false)
			}, null),
			new MethodInfo(Type1804_A.field15611_C, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "sub", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Object, "extra", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false)
			}, null),
			new MethodInfo(Type1804_A.field15612_c, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Label"), exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "color", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1804_A.field15613_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "v", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null),
			new MethodInfo(Type1804_A.field15614_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "b", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Button"), exported: false),
				new PropertyInfo(Variant.Type.Float, "side", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1804_A.field15615_E, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "partId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "need", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "have", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1804_A.field15616_e, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "v", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1804_A.field15607_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1804_A.field15608_a && P_1.Count == 1)
		{
			Method16136_A(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1804_A.field15609_B && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method16138_A());
			return true;
		}
		if (method == Type1804_A.field15610_b && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method16139_A(VariantUtils.ConvertTo<Control>(in P_1[0])));
			return true;
		}
		if (method == Type1804_A.field15611_C && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method16140_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<Control>(in P_1[1])));
			return true;
		}
		if (method == Type1804_A.field15612_c && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<Label>(Method16141_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<Color>(in P_1[1])));
			return true;
		}
		if (method == Type1804_A.field15613_D && P_1.Count == 1)
		{
			Method16142_A(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1804_A.field15614_d && P_1.Count == 2)
		{
			Method16144_A(VariantUtils.ConvertTo<Type1446_h>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1804_A.field15615_E && P_1.Count == 3)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method16145_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<int>(in P_1[1]), VariantUtils.ConvertTo<int>(in P_1[2])));
			return true;
		}
		if (method == Type1804_A.field15616_e && P_1.Count == 1)
		{
			Method16147_a(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method16150_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1804_A.field15612_c && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<Label>(Method16141_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<Color>(in P_1[1])));
			return true;
		}
		if (method == Type1804_A.field15614_d && P_1.Count == 2)
		{
			Method16144_A(VariantUtils.ConvertTo<Type1446_h>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1804_A.field15615_E && P_1.Count == 3)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method16145_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<int>(in P_1[1]), VariantUtils.ConvertTo<int>(in P_1[2])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1804_A.field15607_A)
		{
			return true;
		}
		if (method == Type1804_A.field15608_a)
		{
			return true;
		}
		if (method == Type1804_A.field15609_B)
		{
			return true;
		}
		if (method == Type1804_A.field15610_b)
		{
			return true;
		}
		if (method == Type1804_A.field15611_C)
		{
			return true;
		}
		if (method == Type1804_A.field15612_c)
		{
			return true;
		}
		if (method == Type1804_A.field15613_D)
		{
			return true;
		}
		if (method == Type1804_A.field15614_d)
		{
			return true;
		}
		if (method == Type1804_A.field15615_E)
		{
			return true;
		}
		if (method == Type1804_A.field15616_e)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1805_a.field15617_A)
		{
			WhoGroup = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type1805_a.field15618_a)
		{
			WorkButton = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type1805_a.field15620_b)
		{
			field15604_A = VariantUtils.ConvertTo<Type2088_v>(in value);
			return true;
		}
		if (name == Type1805_a.field15621_C)
		{
			field15605_A = VariantUtils.ConvertTo<Type2071_t>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		Control from;
		if (name == Type1805_a.field15617_A)
		{
			from = WhoGroup;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1805_a.field15618_a)
		{
			from = WorkButton;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1805_a.field15619_B)
		{
			value = VariantUtils.CreateFrom(in field15600_A);
			return true;
		}
		if (name == Type1805_a.field15620_b)
		{
			value = VariantUtils.CreateFrom(in field15604_A);
			return true;
		}
		if (name == Type1805_a.field15621_C)
		{
			value = VariantUtils.CreateFrom(in field15605_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, Type1805_a.field15619_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1805_a.field15617_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1805_a.field15618_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1805_a.field15620_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1805_a.field15621_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1805_a.field15617_A, Variant.From<Control>(WhoGroup));
		P_0.AddProperty(Type1805_a.field15618_a, Variant.From<Control>(WorkButton));
		P_0.AddProperty(Type1805_a.field15620_b, Variant.From(in field15604_A));
		P_0.AddProperty(Type1805_a.field15621_C, Variant.From(in field15605_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1805_a.field15617_A, out var value))
		{
			WhoGroup = value.As<Control>();
		}
		if (P_0.TryGetProperty(Type1805_a.field15618_a, out var value2))
		{
			WorkButton = value2.As<Control>();
		}
		if (P_0.TryGetProperty(Type1805_a.field15620_b, out var value3))
		{
			field15604_A = value3.As<Type2088_v>();
		}
		if (P_0.TryGetProperty(Type1805_a.field15621_C, out var value4))
		{
			field15605_A = value4.As<Type2071_t>();
		}
	}

	[CompilerGenerated]
	private void Method16158_a()
	{
		Method16137_A();
	}
}
