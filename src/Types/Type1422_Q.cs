using System;
using System.Collections.Generic;
using System.ComponentModel;
using Container = Godot.Container;
using System.Runtime.CompilerServices;
using System.Threading;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_a;

namespace Recovered_c;

public class Type1422_Q : Control
{
	public class Type1423_A : MethodName
	{
		public static readonly StringName field13988_A = "Build";

		public static readonly StringName field13989_a = "OnClosed";

		public static readonly StringName field13990_B = "Open";

		public static readonly StringName field13991_b = "_Ready";

		public static readonly StringName field13992_C = "_UnhandledKeyInput";

		public static readonly StringName field13993_c = "IsTopMost";

		public static readonly StringName field13994_D = "TitleRow";

		public static readonly StringName field13995_d = "Close";

		public static readonly StringName field13996_E = "ReleaseCounters";

		public static readonly StringName field13997_e = "_ExitTree";

		public static readonly StringName field13998_F = "ResetCounter";
	}

	public class Type1424_a : PropertyName
	{
		public static readonly StringName field13999_A = "GuideHost";

		public static readonly StringName field14000_a = "Leaving";

		public static readonly StringName field14001_B = "TrailName";

		public static readonly StringName field14002_b = "PauseSim";

		public static readonly StringName field14003_C = "CloseOnEsc";

		public static readonly StringName field14004_c = "CloseOnBackdrop";

		public static readonly StringName field14005_D = "SheetWidth";

		public static readonly StringName field14006_d = "SheetMinHeight";

		public static readonly StringName field14007_E = "SheetTape";

		public static readonly StringName field14008_e = "OpenSound";

		public static readonly StringName field14009_F = "CloseSound";

		public static readonly StringName field14010_f = "Backdrop";

		public static readonly StringName field14011_G = "Sheet";

		public static readonly StringName field14012_g = "Body";

		public static readonly StringName field14013_H = "_closing";

		public static readonly StringName field14014_h = "_counted";

		public static readonly StringName field14015_I = "_paused";
	}

	public class Type1425_B : SignalName
	{
	}

	[CompilerGenerated]
	private static int field13972_A;

	public bool field13973_A = true;

	public bool field13974_a = true;

	public bool field13975_B;

	public float field13976_A = 900f;

	public float field13977_a;

	public bool field13978_b = true;

	public string field13979_A = "ui_open";

	public string field13980_a = "ui_close";

	[CompilerGenerated]
	private Action field13981_A;

	protected ColorRect field13982_A;

	protected Type1441_S field13983_A;

	protected VBoxContainer field13984_A;

	private bool field13985_C;

	private bool field13986_c;

	private bool field13987_D;

	public static int OpenCount
	{
		[CompilerGenerated]
		get
		{
			return field13972_A;
		}
		[CompilerGenerated]
		private set
		{
			field13972_A = value;
		}
	}

	public static bool AnyOpen => OpenCount > 0;

	public virtual Godot.Container GuideHost => field13984_A;

	public bool Leaving => field13985_C;

	protected virtual string TrailName
	{
		get
		{
			try
			{
				string text = GetScript().As<Script>()?.ResourcePath ?? "";
				int num = text.LastIndexOf('/');
				string text2 = ((num >= 0) ? text.Substring(num + 1) : text);
				return text2.EndsWith(".cs") ? text2.Substring(0, text2.Length - 3) : ((text2 == "") ? "?" : text2);
			}
			catch (Exception)
			{
				return "?";
			}
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public void A(Action P_0)
	{
		Action action = field13981_A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field13981_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void a(Action P_0)
	{
		Action action = field13981_A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field13981_A, value, action2);
		}
		while ((object)action != action2);
	}

	protected virtual void Virtual_A(VBoxContainer P_0)
	{
	}

	protected virtual void Virtual_A()
	{
	}

	public void Method14110_B()
	{
		if (Type841_x.Root != null)
		{
			Type841_x.Root.ModalLayer.AddChild(this, forceReadableName: false, InternalMode.Disabled);
		}
	}

	public override void _Ready()
	{
		SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect, LayoutPresetMode.Minsize);
		base.MouseFilter = MouseFilterEnum.Stop;
		field13982_A = new ColorRect
		{
			Color = Type1419_p.field13957_L,
			MouseFilter = MouseFilterEnum.Stop
		};
		Type1419_p.Method14083_A(field13982_A);
		AddChild(field13982_A, forceReadableName: false, InternalMode.Disabled);
		field13982_A.GuiInput += delegate(InputEvent P_0)
		{
			if (field13975_B && P_0 is InputEventMouseButton { Pressed: not false } inputEventMouseButton && inputEventMouseButton.ButtonIndex == MouseButton.Left)
			{
				Method14116_C();
			}
		};
		CenterContainer centerContainer = new CenterContainer
		{
			MouseFilter = MouseFilterEnum.Ignore
		};
		Type1419_p.Method14083_A(centerContainer);
		AddChild(centerContainer, forceReadableName: false, InternalMode.Disabled);
		field13983_A = new Type1441_S
		{
			field14050_A = field13978_b,
			field14051_a = true,
			field14054_A = 34,
			CustomMinimumSize = new Vector2(field13976_A, field13977_a)
		};
		centerContainer.AddChild(field13983_A, forceReadableName: false, InternalMode.Disabled);
		field13984_A = Type1419_p.Method14078_a(16);
		field13983_A.AddChild(field13984_A, forceReadableName: false, InternalMode.Disabled);
		Type979_Q.Method7718_a("dialog " + TrailName);
		Virtual_A(field13984_A);
		if (Type976_p.IsMobile)
		{
			AddChild(new Type1427_q
			{
				Name = "Fit",
				field14018_A = centerContainer,
				field14019_a = field13983_A
			}, forceReadableName: false, InternalMode.Disabled);
		}
		OpenCount++;
		field13986_c = true;
		if (field13973_A && Type841_x.Sim != null)
		{
			Type841_x.Sim.Method12160_ar();
			field13987_D = true;
		}
		Type841_x.Audio?.Method561_A(field13979_A, -6f);
		Type1419_p.Method14086_A(field13982_A, 0.18f);
		Type1419_p.Method14085_A(field13983_A, 0f, 0.86f, 0.26f);
	}

	public override void _UnhandledKeyInput(InputEvent P_0)
	{
		if (!field13985_C && field13974_a && P_0 is InputEventKey { Pressed: not false } inputEventKey && inputEventKey.Keycode == Key.Escape && Method14114_b())
		{
			GetViewport().SetInputAsHandled();
			Method14116_C();
		}
	}

	public static void Method14113_A(List<Rect2> P_0)
	{
		Control control = Type841_x.Root?.ModalLayer;
		if (control == null || OpenCount == 0)
		{
			return;
		}
		int childCount = control.GetChildCount();
		for (int i = 0; i < childCount; i++)
		{
			if (control.GetChild(i) is Type1422_Q { field13985_C: false, field13983_A: not null } type1422_Q)
			{
				P_0.Add(type1422_Q.field13983_A.GetGlobalRect());
			}
		}
	}

	protected bool Method14114_b()
	{
		Node parent = GetParent();
		if (parent == null)
		{
			return true;
		}
		for (int num = parent.GetChildCount() - 1; num >= 0; num--)
		{
			if (parent.GetChild(num) is Type1422_Q { field13985_C: false } type1422_Q)
			{
				return type1422_Q == this;
			}
		}
		return true;
	}

	protected Control Method14115_A(string P_0, string P_1 = null)
	{
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(16);
		hBoxContainer.AddChild(Type1419_p.Method14071_A(P_0, 46, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(Type1419_p.Method14080_A(0f, 0f, true), forceReadableName: false, InternalMode.Disabled);
		if (!string.IsNullOrEmpty(P_1))
		{
			hBoxContainer.AddChild(Type1419_p.Method14071_A(P_1, 28, Type1419_p.field13940_c, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		}
		return hBoxContainer;
	}

	public void Method14116_C()
	{
		if (!field13985_C)
		{
			field13985_C = true;
			Type979_Q.Method7718_a("tutup " + TrailName);
			Type841_x.Audio?.Method561_A(field13980_a, -8f);
			Method14117_c();
			Virtual_A();
			Type814_X.Method6304_A(field13981_A, delegate(Action P_0)
			{
				P_0();
			});
			base.MouseFilter = MouseFilterEnum.Ignore;
			field13982_A.MouseFilter = MouseFilterEnum.Ignore;
			Tween tween = CreateTween().SetParallel();
			field13983_A.PivotOffset = field13983_A.Size / 2f;
			tween.TweenProperty(field13983_A, "scale", new Vector2(0.9f, 0.9f), 0.14000000059604645);
			tween.TweenProperty(this, "modulate:a", 0f, 0.14000000059604645);
			tween.Chain().TweenCallback(Callable.From(base.QueueFree));
		}
	}

	private void Method14117_c()
	{
		if (field13986_c)
		{
			OpenCount = Math.Max(0, OpenCount - 1);
			field13986_c = false;
		}
		if (field13987_D)
		{
			Type841_x.Sim?.Method12161_aS();
			field13987_D = false;
		}
	}

	public override void _ExitTree()
	{
		Method14117_c();
	}

	public static void Method14119_D()
	{
		OpenCount = 0;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(11)
		{
			new MethodInfo(Type1423_A.field13988_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null),
			new MethodInfo(Type1423_A.field13989_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1423_A.field13990_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1423_A.field13991_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1423_A.field13992_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type1423_A.field13993_c, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1423_A.field13994_D, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "title", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "right", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1423_A.field13995_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1423_A.field13996_E, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1423_A.field13997_e, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1423_A.field13998_F, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1423_A.field13988_A && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1423_A.field13989_a && P_1.Count == 0)
		{
			Virtual_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1423_A.field13990_B && P_1.Count == 0)
		{
			Method14110_B();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1423_A.field13991_b && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1423_A.field13992_C && P_1.Count == 1)
		{
			_UnhandledKeyInput(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1423_A.field13993_c && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method14114_b());
			return true;
		}
		if (method == Type1423_A.field13994_D && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method14115_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1])));
			return true;
		}
		if (method == Type1423_A.field13995_d && P_1.Count == 0)
		{
			Method14116_C();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1423_A.field13996_E && P_1.Count == 0)
		{
			Method14117_c();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1423_A.field13997_e && P_1.Count == 0)
		{
			_ExitTree();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1423_A.field13998_F && P_1.Count == 0)
		{
			Method14119_D();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method14122_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1423_A.field13998_F && P_1.Count == 0)
		{
			Method14119_D();
			P_2 = default(godot_variant);
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1423_A.field13988_A)
		{
			return true;
		}
		if (method == Type1423_A.field13989_a)
		{
			return true;
		}
		if (method == Type1423_A.field13990_B)
		{
			return true;
		}
		if (method == Type1423_A.field13991_b)
		{
			return true;
		}
		if (method == Type1423_A.field13992_C)
		{
			return true;
		}
		if (method == Type1423_A.field13993_c)
		{
			return true;
		}
		if (method == Type1423_A.field13994_D)
		{
			return true;
		}
		if (method == Type1423_A.field13995_d)
		{
			return true;
		}
		if (method == Type1423_A.field13996_E)
		{
			return true;
		}
		if (method == Type1423_A.field13997_e)
		{
			return true;
		}
		if (method == Type1423_A.field13998_F)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1424_a.field14002_b)
		{
			field13973_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1424_a.field14003_C)
		{
			field13974_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1424_a.field14004_c)
		{
			field13975_B = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1424_a.field14005_D)
		{
			field13976_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1424_a.field14006_d)
		{
			field13977_a = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1424_a.field14007_E)
		{
			field13978_b = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1424_a.field14008_e)
		{
			field13979_A = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type1424_a.field14009_F)
		{
			field13980_a = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type1424_a.field14010_f)
		{
			field13982_A = VariantUtils.ConvertTo<ColorRect>(in value);
			return true;
		}
		if (name == Type1424_a.field14011_G)
		{
			field13983_A = VariantUtils.ConvertTo<Type1441_S>(in value);
			return true;
		}
		if (name == Type1424_a.field14012_g)
		{
			field13984_A = VariantUtils.ConvertTo<VBoxContainer>(in value);
			return true;
		}
		if (name == Type1424_a.field14013_H)
		{
			field13985_C = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1424_a.field14014_h)
		{
			field13986_c = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1424_a.field14015_I)
		{
			field13987_D = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1424_a.field13999_A)
		{
			value = VariantUtils.CreateFrom<Container>(GuideHost);
			return true;
		}
		if (name == Type1424_a.field14000_a)
		{
			value = VariantUtils.CreateFrom<bool>(Leaving);
			return true;
		}
		if (name == Type1424_a.field14001_B)
		{
			value = VariantUtils.CreateFrom<string>(TrailName);
			return true;
		}
		if (name == Type1424_a.field14002_b)
		{
			value = VariantUtils.CreateFrom(in field13973_A);
			return true;
		}
		if (name == Type1424_a.field14003_C)
		{
			value = VariantUtils.CreateFrom(in field13974_a);
			return true;
		}
		if (name == Type1424_a.field14004_c)
		{
			value = VariantUtils.CreateFrom(in field13975_B);
			return true;
		}
		if (name == Type1424_a.field14005_D)
		{
			value = VariantUtils.CreateFrom(in field13976_A);
			return true;
		}
		if (name == Type1424_a.field14006_d)
		{
			value = VariantUtils.CreateFrom(in field13977_a);
			return true;
		}
		if (name == Type1424_a.field14007_E)
		{
			value = VariantUtils.CreateFrom(in field13978_b);
			return true;
		}
		if (name == Type1424_a.field14008_e)
		{
			value = VariantUtils.CreateFrom(in field13979_A);
			return true;
		}
		if (name == Type1424_a.field14009_F)
		{
			value = VariantUtils.CreateFrom(in field13980_a);
			return true;
		}
		if (name == Type1424_a.field14010_f)
		{
			value = VariantUtils.CreateFrom(in field13982_A);
			return true;
		}
		if (name == Type1424_a.field14011_G)
		{
			value = VariantUtils.CreateFrom(in field13983_A);
			return true;
		}
		if (name == Type1424_a.field14012_g)
		{
			value = VariantUtils.CreateFrom(in field13984_A);
			return true;
		}
		if (name == Type1424_a.field14013_H)
		{
			value = VariantUtils.CreateFrom(in field13985_C);
			return true;
		}
		if (name == Type1424_a.field14014_h)
		{
			value = VariantUtils.CreateFrom(in field13986_c);
			return true;
		}
		if (name == Type1424_a.field14015_I)
		{
			value = VariantUtils.CreateFrom(in field13987_D);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, Type1424_a.field14002_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1424_a.field14003_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1424_a.field14004_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1424_a.field14005_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1424_a.field14006_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1424_a.field14007_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1424_a.field14008_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1424_a.field14009_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1424_a.field14010_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1424_a.field14011_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1424_a.field14012_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1424_a.field14013_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1424_a.field14014_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1424_a.field14015_I, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1424_a.field13999_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1424_a.field14000_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1424_a.field14001_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1424_a.field14002_b, Variant.From(in field13973_A));
		P_0.AddProperty(Type1424_a.field14003_C, Variant.From(in field13974_a));
		P_0.AddProperty(Type1424_a.field14004_c, Variant.From(in field13975_B));
		P_0.AddProperty(Type1424_a.field14005_D, Variant.From(in field13976_A));
		P_0.AddProperty(Type1424_a.field14006_d, Variant.From(in field13977_a));
		P_0.AddProperty(Type1424_a.field14007_E, Variant.From(in field13978_b));
		P_0.AddProperty(Type1424_a.field14008_e, Variant.From(in field13979_A));
		P_0.AddProperty(Type1424_a.field14009_F, Variant.From(in field13980_a));
		P_0.AddProperty(Type1424_a.field14010_f, Variant.From(in field13982_A));
		P_0.AddProperty(Type1424_a.field14011_G, Variant.From(in field13983_A));
		P_0.AddProperty(Type1424_a.field14012_g, Variant.From(in field13984_A));
		P_0.AddProperty(Type1424_a.field14013_H, Variant.From(in field13985_C));
		P_0.AddProperty(Type1424_a.field14014_h, Variant.From(in field13986_c));
		P_0.AddProperty(Type1424_a.field14015_I, Variant.From(in field13987_D));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1424_a.field14002_b, out var value))
		{
			field13973_A = value.As<bool>();
		}
		if (P_0.TryGetProperty(Type1424_a.field14003_C, out var value2))
		{
			field13974_a = value2.As<bool>();
		}
		if (P_0.TryGetProperty(Type1424_a.field14004_c, out var value3))
		{
			field13975_B = value3.As<bool>();
		}
		if (P_0.TryGetProperty(Type1424_a.field14005_D, out var value4))
		{
			field13976_A = value4.As<float>();
		}
		if (P_0.TryGetProperty(Type1424_a.field14006_d, out var value5))
		{
			field13977_a = value5.As<float>();
		}
		if (P_0.TryGetProperty(Type1424_a.field14007_E, out var value6))
		{
			field13978_b = value6.As<bool>();
		}
		if (P_0.TryGetProperty(Type1424_a.field14008_e, out var value7))
		{
			field13979_A = value7.As<string>();
		}
		if (P_0.TryGetProperty(Type1424_a.field14009_F, out var value8))
		{
			field13980_a = value8.As<string>();
		}
		if (P_0.TryGetProperty(Type1424_a.field14010_f, out var value9))
		{
			field13982_A = value9.As<ColorRect>();
		}
		if (P_0.TryGetProperty(Type1424_a.field14011_G, out var value10))
		{
			field13983_A = value10.As<Type1441_S>();
		}
		if (P_0.TryGetProperty(Type1424_a.field14012_g, out var value11))
		{
			field13984_A = value11.As<VBoxContainer>();
		}
		if (P_0.TryGetProperty(Type1424_a.field14013_H, out var value12))
		{
			field13985_C = value12.As<bool>();
		}
		if (P_0.TryGetProperty(Type1424_a.field14014_h, out var value13))
		{
			field13986_c = value13.As<bool>();
		}
		if (P_0.TryGetProperty(Type1424_a.field14015_I, out var value14))
		{
			field13987_D = value14.As<bool>();
		}
	}

	[CompilerGenerated]
	private void Method14130_A(InputEvent P_0)
	{
		if (field13975_B && P_0 is InputEventMouseButton { Pressed: not false } inputEventMouseButton && inputEventMouseButton.ButtonIndex == MouseButton.Left)
		{
			Method14116_C();
		}
	}
}
