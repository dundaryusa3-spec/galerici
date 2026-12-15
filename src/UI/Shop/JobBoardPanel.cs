using System;
using System.Collections.Generic;
using System.ComponentModel;
using Container = Godot.Container;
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
using Recovered_l;
using Recovered_m;

namespace Recovered_r;

[ScriptPath("res://src/UI/Shop/JobBoardPanel.cs")]
public class JobBoardPanel : Type2110_U
{
	public class Type1793_A : Type2111_A
	{
		public static readonly StringName field15566_A = "Build";

		public static readonly StringName field15567_a = "_ExitTree";

		public static readonly StringName field15568_B = "OnInventory";

		public static readonly StringName field15569_b = "_Process";

		public static readonly StringName field15570_C = "Rebuild";

		public static readonly StringName field15571_c = "SyncGuide";

		public static readonly StringName field15572_D = "_UnhandledKeyInput";
	}

	public class Type1794_a : Type2112_a
	{
		public static readonly StringName field15573_A = "GuideHost";

		public static readonly StringName field15574_a = "StartTab";

		public static readonly StringName field15575_B = "_tabs";

		public static readonly StringName field15576_b = "_grid";

		public static readonly StringName field15577_C = "_emptyHolder";

		public static readonly StringName field15578_c = "_more";

		public static readonly StringName field15579_D = "_tab";

		public static readonly StringName field15580_d = "_dirty";

		public static readonly StringName field15581_E = "_boardBox";

		public static readonly StringName field15582_e = "_strip";

		public static readonly StringName field15583_F = "_guideWho";

		public static readonly StringName field15584_f = "_guideDirty";

		public static readonly StringName field15585_G = "_builtAt";
	}

	public class Type1795_B : Type2113_B
	{
	}


	public int field15551_A;

	private Type2096_w field15552_A;

	private GridContainer field15553_A;

	private CenterContainer field15554_A;

	private Label field15555_A;

	private const int field15556_a = 6;

	private int field15557_B;

	private bool field15558_A;

	private VBoxContainer field15559_A;

	private Type1689_d field15560_A;

	private Type863_A field15561_A;

	private Control field15562_A;

	private List<Type863_A> field15563_A = new List<Type863_A>();

	private bool field15564_a;

	private ulong field15565_A;

	public Type863_A GuideTicket => field15561_A;

	public override Godot.Container GuideHost => field15559_A;

	public Control Method16076_A(Type863_A P_0)
	{
		if (field15557_B == 0 && field15553_A != null)
		{
			return field15553_A.Method10164_A<Type1803_J>().FirstOrDefault((Type1803_J type1803_J) => !type1803_J.IsQueuedForDeletion() && type1803_J.Ticket == P_0)?.WorkButton;
		}
		return null;
	}

	public JobBoardPanel()
	{
		field13976_A = 1456f;
		field13978_b = false;
		field13975_B = true;
		field13979_A = "paper_rustle";
		A(Type1687_D.Method15536_a);
	}

	protected override void Virtual_A(VBoxContainer P_0)
	{
		field13983_A.field14051_a = false;
		field13983_A.field14055_A = Type2049_R.field17277_C;
		StyleBoxEmpty stylebox = new StyleBoxEmpty();
		field13983_A.AddThemeStyleboxOverride("panel", stylebox);
		P_0.AddThemeConstantOverride("separation", 0);
		Type1799_i type1799_i = new Type1799_i();
		P_0.AddChild(type1799_i, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(14);
		type1799_i.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		field15559_A = vBoxContainer;
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(18);
		vBoxContainer.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		Type2088_v type2088_v = new Type2088_v
		{
			field17398_A = 10,
			field17399_a = 6,
			field17400_B = 6,
			field17401_b = 5,
			field17404_a = false,
			field17396_A = Type1419_p.field13935_A
		};
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(10);
		hBoxContainer2.AddChild(new Type1472_V
		{
			field14189_A = Type1472_V.Kind.List,
			field14190_A = Type1419_p.field13939_C,
			field14191_A = 30f,
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		}, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer2.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("PAPAN SERVIS"), 40, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		type2088_v.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(type2088_v, forceReadableName: false, InternalMode.Disabled);
		field15552_A = new Type2096_w
		{
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		};
		field15552_A.Method18083_A(Type870_c.Method6855_b("Antrian"));
		field15552_A.Method18083_A(Type870_c.Method6855_b("Siap Diambil"));
		field15552_A.A(delegate(int num)
		{
			field15557_B = num;
			Method16083_a();
		});
		hBoxContainer.AddChild(field15552_A, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(Type2049_R.Method17853_A(Type1419_p.Method14080_A()), forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer3 = Type1419_p.Method14077_A(8);
		hBoxContainer3.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		hBoxContainer3.AddChild(new Type2067_T("Tab", 16), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer3.AddChild(Type1419_p.Method14072_A(Type870_c.Method6855_b("Tutup"), 20, Type1419_p.field13956_k), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(hBoxContainer3, forceReadableName: false, InternalMode.Disabled);
		Type2122_x type2122_x = new Type2122_x();
		type2122_x.A(base.Method14116_C);
		hBoxContainer.AddChild(type2122_x, forceReadableName: false, InternalMode.Disabled);
		Control control = new Control
		{
			CustomMinimumSize = new Vector2(Type1803_J.field15598_A.X * 3f + 40f, Type1803_J.field15598_A.Y * 2f + 22f),
			MouseFilter = MouseFilterEnum.Ignore
		};
		vBoxContainer.AddChild(control, forceReadableName: false, InternalMode.Disabled);
		field15553_A = new GridContainer
		{
			Columns = 3,
			MouseFilter = MouseFilterEnum.Ignore
		};
		field15553_A.AddThemeConstantOverride("h_separation", 20);
		field15553_A.AddThemeConstantOverride("v_separation", 22);
		Type1419_p.Method14083_A(field15553_A);
		control.AddChild(field15553_A, forceReadableName: false, InternalMode.Disabled);
		field15554_A = new CenterContainer
		{
			MouseFilter = MouseFilterEnum.Ignore
		};
		Type1419_p.Method14083_A(field15554_A);
		control.AddChild(field15554_A, forceReadableName: false, InternalMode.Disabled);
		field15555_A = Type1419_p.Method14071_A("", 21, new Color(Type1419_p.field13956_k, 0.9f), true, HorizontalAlignment.Right);
		field15555_A.Visible = false;
		vBoxContainer.AddChild(field15555_A, forceReadableName: false, InternalMode.Disabled);
		field15557_B = Mathf.Clamp(field15551_A, 0, 1);
		field15552_A.Method18085_A(field15557_B, false);
		Method16083_a();
		field15565_A = Time.GetTicksMsec();
		if (Type1687_D.Pending)
		{
			AddChild(new Type295_x(new Type1688_B
			{
				Label = Type1687_D.Click,
				field15130_A = () => field15561_A != null && base.AcceptsKeys && Type1687_D.Pending && Time.GetTicksMsec() - field15565_A >= 320,
				field15131_A = Method16085_b,
				field15132_A = (Rect2 rect) => (!(rect.Position.Y >= 164f)) ? Vector2.Down : Vector2.Up
			}), forceReadableName: false, InternalMode.Disabled);
		}
		Type814_X.B(Method16080_a);
		Type814_X.A(Method16080_a);
		Type814_X.A(Method16081_A);
	}

	public override void _ExitTree()
	{
		Type814_X.b(Method16080_a);
		Type814_X.a(Method16080_a);
		Type814_X.a(Method16081_A);
		base._ExitTree();
	}

	private void Method16080_a(Type863_A P_0)
	{
		field15558_A = true;
	}

	private void Method16081_A(string P_0)
	{
		field15558_A = true;
	}

	public override void _Process(double P_0)
	{
		if (field15560_A != null && !field15560_A.Closing && !Type1687_D.Pending)
		{
			field15564_a = true;
		}
		if (field15558_A)
		{
			field15558_A = false;
			Method16083_a();
		}
		else if (field15564_a)
		{
			Method16084_B();
		}
		field15564_a = false;
	}

	private void Method16083_a()
	{
		Type1218_G sim = Type841_x.Sim;
		if (sim == null || field15553_A == null)
		{
			return;
		}
		field15553_A.Method10165_a();
		field15554_A.Method10165_a();
		List<Type863_A> list = sim.QueuedTickets.ToList();
		List<Type863_A> list2 = (from P_0 in sim.DoneTickets
			orderby P_0.DueDay, P_0.DueMinute
			select P_0).ToList();
		field15552_A.Method18084_A(0, Type870_c.Method6859_A("Antrian  {0}/{1}", list.Count, sim.QueueCapacity));
		field15552_A.Method18084_A(1, Type870_c.Method6859_A("Siap Diambil  {0}", list2.Count));
		List<Type863_A> list3 = ((field15557_B == 0) ? list : list2);
		int num = 0;
		foreach (Type863_A item in list3.Take(6))
		{
			Type1803_J type1803_J = new Type1803_J(item, field15557_B == 1, Method16086_B);
			field15553_A.AddChild(type1803_J, forceReadableName: false, InternalMode.Disabled);
			type1803_J.Method16136_A(0.03f * (float)num++);
		}
		field15555_A.Visible = list3.Count > 6;
		if (list3.Count > 6)
		{
			field15555_A.Text = Type870_c.Method6859_A("+{0} nota lagi belum muat di papan. Selesaikan yang ada dulu.", list3.Count - 6);
		}
		if (list3.Count == 0)
		{
			Type2088_v type2088_v = new Type2088_v
			{
				field17398_A = 26,
				field17400_B = 6,
				field17402_A = true,
				field17403_B = Type1419_p.field13949_H,
				field17401_b = 8,
				CustomMinimumSize = new Vector2(560f, 0f)
			};
			VBoxContainer vBoxContainer = Type1419_p.Method14078_a(10);
			vBoxContainer.Alignment = BoxContainer.AlignmentMode.Center;
			vBoxContainer.AddChild(Type2049_R.Method17854_a(new Type1472_V
			{
				field14189_A = ((field15557_B == 0) ? Type1472_V.Kind.Bell : Type1472_V.Kind.Box),
				field14190_A = Type1419_p.field13941_D,
				field14191_A = 64f
			}, true, false), forceReadableName: false, InternalMode.Disabled);
			vBoxContainer.AddChild(Type1419_p.Method14071_A((field15557_B == 0) ? Type870_c.Method6855_b("Rak antrian kosong") : Type870_c.Method6855_b("Belum ada yang selesai"), 36, Type1419_p.field13939_C, false, HorizontalAlignment.Center, true), forceReadableName: false, InternalMode.Disabled);
			Label label = Type1419_p.Method14073_A((field15557_B == 0) ? Type870_c.Method6855_b("Belum ada perangkat yang harus diservis. Layani pelanggan di konter untuk menerima servisan baru.") : Type870_c.Method6855_b("Perangkat yang selesai diperbaiki menunggu di sini sampai diambil pemiliknya di konter."), 24, Type1419_p.field13940_c);
			label.HorizontalAlignment = HorizontalAlignment.Center;
			label.CustomMinimumSize = new Vector2(500f, 0f);
			vBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
			type2088_v.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
			field15554_A.AddChild(type2088_v, forceReadableName: false, InternalMode.Disabled);
		}
		field15563_A = list3.Take(6).ToList();
		Method16084_B();
	}

	private void Method16084_B()
	{
		string text = null;
		bool flag = false;
		field15561_A = null;
		field15562_A = null;
		if (field15557_B == 0 && !base.IsClosing)
		{
			string outro = Type1687_D.Outro;
			if (outro != null)
			{
				text = outro;
				flag = true;
			}
			else if (Type1687_D.Pending && (field15561_A = Type1687_D.Method15529_A(Type841_x.Sim, field15563_A)) != null)
			{
				text = Type1687_D.Method15530_a(field15561_A);
			}
		}
		if (field15560_A != null && (text == null || field15560_A.Text != text))
		{
			field15559_A.RemoveChild(field15560_A);
			field15560_A.QueueFree();
			field15560_A = null;
		}
		if (text != null && field15560_A == null)
		{
			field15560_A = new Type1689_d(text, flag, 1000f);
			field15560_A.A(delegate
			{
				Type1687_D.Method15535_A();
				field15564_a = true;
			});
			field15560_A.B(delegate
			{
				Type1687_D.Method15536_a();
				field15564_a = true;
			});
			field15559_A.AddChild(field15560_A, forceReadableName: false, InternalMode.Disabled);
		}
	}

	private Rect2? Method16085_b()
	{
		if (field15561_A == null)
		{
			return null;
		}
		if (field15562_A == null || !GodotObject.IsInstanceValid(field15562_A) || field15562_A.IsQueuedForDeletion())
		{
			field15562_A = field15553_A.Method10164_A<Type1803_J>().FirstOrDefault((Type1803_J P_0) => !P_0.IsQueuedForDeletion() && P_0.Ticket == field15561_A)?.WhoGroup;
		}
		return Type1688_B.Method15547_A(field15562_A);
	}

	private void Method16086_B(Type863_A P_0)
	{
		if (P_0 != null && Type841_x.Root != null)
		{
			Method14116_C();
			Type841_x.Root.Method6478_A(P_0);
		}
	}

	public override void _UnhandledKeyInput(InputEvent P_0)
	{
		if (P_0 is InputEventKey { Pressed: not false, Echo: false } inputEventKey && base.AcceptsKeys)
		{
			if (inputEventKey.Keycode == Key.Tab)
			{
				GetViewport().SetInputAsHandled();
				Method14116_C();
				return;
			}
			if (inputEventKey.Keycode == Key.Q || inputEventKey.Keycode == Key.E || inputEventKey.Keycode == Key.Left || inputEventKey.Keycode == Key.Right)
			{
				GetViewport().SetInputAsHandled();
				Type841_x.Audio?.Method561_A("ui_tab", -4f);
				field15552_A.Method18085_A(1 - field15557_B);
				return;
			}
		}
		base._UnhandledKeyInput(P_0);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(7)
		{
			new MethodInfo(Type1793_A.field15566_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null),
			new MethodInfo(Type1793_A.field15567_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1793_A.field15568_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "id", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1793_A.field15569_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1793_A.field15570_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1793_A.field15571_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1793_A.field15572_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1793_A.field15566_A && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1793_A.field15567_a && P_1.Count == 0)
		{
			_ExitTree();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1793_A.field15568_B && P_1.Count == 1)
		{
			Method16081_A(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1793_A.field15569_b && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1793_A.field15570_C && P_1.Count == 0)
		{
			Method16083_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1793_A.field15571_c && P_1.Count == 0)
		{
			Method16084_B();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1793_A.field15572_D && P_1.Count == 1)
		{
			_UnhandledKeyInput(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1793_A.field15566_A)
		{
			return true;
		}
		if (method == Type1793_A.field15567_a)
		{
			return true;
		}
		if (method == Type1793_A.field15568_B)
		{
			return true;
		}
		if (method == Type1793_A.field15569_b)
		{
			return true;
		}
		if (method == Type1793_A.field15570_C)
		{
			return true;
		}
		if (method == Type1793_A.field15571_c)
		{
			return true;
		}
		if (method == Type1793_A.field15572_D)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1794_a.field15574_a)
		{
			field15551_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type1794_a.field15575_B)
		{
			field15552_A = VariantUtils.ConvertTo<Type2096_w>(in value);
			return true;
		}
		if (name == Type1794_a.field15576_b)
		{
			field15553_A = VariantUtils.ConvertTo<GridContainer>(in value);
			return true;
		}
		if (name == Type1794_a.field15577_C)
		{
			field15554_A = VariantUtils.ConvertTo<CenterContainer>(in value);
			return true;
		}
		if (name == Type1794_a.field15578_c)
		{
			field15555_A = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1794_a.field15579_D)
		{
			field15557_B = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type1794_a.field15580_d)
		{
			field15558_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1794_a.field15581_E)
		{
			field15559_A = VariantUtils.ConvertTo<VBoxContainer>(in value);
			return true;
		}
		if (name == Type1794_a.field15582_e)
		{
			field15560_A = VariantUtils.ConvertTo<Type1689_d>(in value);
			return true;
		}
		if (name == Type1794_a.field15583_F)
		{
			field15562_A = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type1794_a.field15584_f)
		{
			field15564_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1794_a.field15585_G)
		{
			field15565_A = VariantUtils.ConvertTo<ulong>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1794_a.field15573_A)
		{
			value = VariantUtils.CreateFrom<Container>(GuideHost);
			return true;
		}
		if (name == Type1794_a.field15574_a)
		{
			value = VariantUtils.CreateFrom(in field15551_A);
			return true;
		}
		if (name == Type1794_a.field15575_B)
		{
			value = VariantUtils.CreateFrom(in field15552_A);
			return true;
		}
		if (name == Type1794_a.field15576_b)
		{
			value = VariantUtils.CreateFrom(in field15553_A);
			return true;
		}
		if (name == Type1794_a.field15577_C)
		{
			value = VariantUtils.CreateFrom(in field15554_A);
			return true;
		}
		if (name == Type1794_a.field15578_c)
		{
			value = VariantUtils.CreateFrom(in field15555_A);
			return true;
		}
		if (name == Type1794_a.field15579_D)
		{
			value = VariantUtils.CreateFrom(in field15557_B);
			return true;
		}
		if (name == Type1794_a.field15580_d)
		{
			value = VariantUtils.CreateFrom(in field15558_A);
			return true;
		}
		if (name == Type1794_a.field15581_E)
		{
			value = VariantUtils.CreateFrom(in field15559_A);
			return true;
		}
		if (name == Type1794_a.field15582_e)
		{
			value = VariantUtils.CreateFrom(in field15560_A);
			return true;
		}
		if (name == Type1794_a.field15583_F)
		{
			value = VariantUtils.CreateFrom(in field15562_A);
			return true;
		}
		if (name == Type1794_a.field15584_f)
		{
			value = VariantUtils.CreateFrom(in field15564_a);
			return true;
		}
		if (name == Type1794_a.field15585_G)
		{
			value = VariantUtils.CreateFrom(in field15565_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, Type1794_a.field15574_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1794_a.field15575_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1794_a.field15576_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1794_a.field15577_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1794_a.field15578_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1794_a.field15579_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1794_a.field15580_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1794_a.field15581_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1794_a.field15582_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1794_a.field15583_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1794_a.field15584_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1794_a.field15585_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1794_a.field15573_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1794_a.field15574_a, Variant.From(in field15551_A));
		P_0.AddProperty(Type1794_a.field15575_B, Variant.From(in field15552_A));
		P_0.AddProperty(Type1794_a.field15576_b, Variant.From(in field15553_A));
		P_0.AddProperty(Type1794_a.field15577_C, Variant.From(in field15554_A));
		P_0.AddProperty(Type1794_a.field15578_c, Variant.From(in field15555_A));
		P_0.AddProperty(Type1794_a.field15579_D, Variant.From(in field15557_B));
		P_0.AddProperty(Type1794_a.field15580_d, Variant.From(in field15558_A));
		P_0.AddProperty(Type1794_a.field15581_E, Variant.From(in field15559_A));
		P_0.AddProperty(Type1794_a.field15582_e, Variant.From(in field15560_A));
		P_0.AddProperty(Type1794_a.field15583_F, Variant.From(in field15562_A));
		P_0.AddProperty(Type1794_a.field15584_f, Variant.From(in field15564_a));
		P_0.AddProperty(Type1794_a.field15585_G, Variant.From(in field15565_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1794_a.field15574_a, out var value))
		{
			field15551_A = value.As<int>();
		}
		if (P_0.TryGetProperty(Type1794_a.field15575_B, out var value2))
		{
			field15552_A = value2.As<Type2096_w>();
		}
		if (P_0.TryGetProperty(Type1794_a.field15576_b, out var value3))
		{
			field15553_A = value3.As<GridContainer>();
		}
		if (P_0.TryGetProperty(Type1794_a.field15577_C, out var value4))
		{
			field15554_A = value4.As<CenterContainer>();
		}
		if (P_0.TryGetProperty(Type1794_a.field15578_c, out var value5))
		{
			field15555_A = value5.As<Label>();
		}
		if (P_0.TryGetProperty(Type1794_a.field15579_D, out var value6))
		{
			field15557_B = value6.As<int>();
		}
		if (P_0.TryGetProperty(Type1794_a.field15580_d, out var value7))
		{
			field15558_A = value7.As<bool>();
		}
		if (P_0.TryGetProperty(Type1794_a.field15581_E, out var value8))
		{
			field15559_A = value8.As<VBoxContainer>();
		}
		if (P_0.TryGetProperty(Type1794_a.field15582_e, out var value9))
		{
			field15560_A = value9.As<Type1689_d>();
		}
		if (P_0.TryGetProperty(Type1794_a.field15583_F, out var value10))
		{
			field15562_A = value10.As<Control>();
		}
		if (P_0.TryGetProperty(Type1794_a.field15584_f, out var value11))
		{
			field15564_a = value11.As<bool>();
		}
		if (P_0.TryGetProperty(Type1794_a.field15585_G, out var value12))
		{
			field15565_A = value12.As<ulong>();
		}
	}

	[CompilerGenerated]
	private void Method16096_A(int P_0)
	{
		field15557_B = P_0;
		Method16083_a();
	}

	[CompilerGenerated]
	private bool Method16097_C()
	{
		if (field15561_A != null && base.AcceptsKeys && Type1687_D.Pending)
		{
			return Time.GetTicksMsec() - field15565_A >= 320;
		}
		return false;
	}

	[CompilerGenerated]
	private void Method16098_c()
	{
		Type1687_D.Method15535_A();
		field15564_a = true;
	}

	[CompilerGenerated]
	private void Method16099_D()
	{
		Type1687_D.Method15536_a();
		field15564_a = true;
	}

	[CompilerGenerated]
	private bool Method16100_A(Type1803_J P_0)
	{
		if (!P_0.IsQueuedForDeletion())
		{
			return P_0.Ticket == field15561_A;
		}
		return false;
	}
}
