using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_a;
using Recovered_c;
using Recovered_k;
using ServisJaya;

namespace Recovered_Q;

public class Type1414_L : Type1446_h
{
	public class Type1415_A : Type1447_A
	{
		public static readonly StringName field13900_A = "MakeIconRoom";

		public static readonly StringName field13901_a = "_Draw";

		public static readonly StringName field13902_B = "_Ready";

		public static readonly StringName field13903_b = "_Process";

		public static readonly StringName field13904_C = "Wanted";

		public static readonly StringName field13905_c = "Sync";

		public static readonly StringName field13906_D = "Arm";

		public static readonly StringName field13907_d = "Disarm";

		public static readonly StringName field13908_E = "Watch";

		public static readonly StringName field13909_e = "_ExitTree";

		public static readonly StringName field13910_F = "Row";
	}

	public class Type1416_a : Type1448_a
	{
		public static readonly StringName field13911_A = "Live";

		public static readonly StringName field13912_a = "Pending";

		public static readonly StringName field13913_B = "Armed";

		public static readonly StringName field13914_b = "IconSide";

		public static readonly StringName field13915_C = "IconGap";

		public static readonly StringName field13916_c = "KeepRoom";

		public static readonly StringName field13917_D = "Delay";

		public static readonly StringName field13918_d = "ConfirmText";

		public static readonly StringName field13919_E = "FreeText";

		public static readonly StringName field13920_e = "_busy";

		public static readonly StringName field13921_F = "_free";

		public static readonly StringName field13922_f = "_age";

		public static readonly StringName field13923_G = "_armedFor";

		public static readonly StringName field13924_g = "_plain";

		public static readonly StringName field13925_H = "_plainStyle";

		public static readonly StringName field13926_h = "_fade";

		public static readonly StringName field13927_I = "ShowIcon";
	}

	public class Type1417_B : Type1449_B
	{
	}

	public Func<bool> field13882_A;

	public Action field13883_A;

	public bool field13884_A = true;

	public float field13885_A = 0.4f;

	[CompilerGenerated]
	private bool field13886_a;

	public string field13887_A;

	[CompilerGenerated]
	private bool field13888_B;

	public const float field13889_a = 4f;

	public const float field13890_B = 0.35f;

	public string field13891_a;

	private bool field13892_b;

	private bool field13893_C;

	private float field13894_b;

	private float field13895_C;

	private string field13896_B;

	private BtnStyle field13897_A;

	private Tween field13898_A;

	public bool field13899_c = true;

	public bool Live
	{
		[CompilerGenerated]
		get
		{
			return field13886_a;
		}
		[CompilerGenerated]
		private set
		{
			field13886_a = value;
		}
	}

	public bool Pending
	{
		get
		{
			if (!field13892_b)
			{
				if (Live)
				{
					return Type767_S.Showing;
				}
				return false;
			}
			return true;
		}
	}

	public bool Armed
	{
		[CompilerGenerated]
		get
		{
			return field13888_B;
		}
		[CompilerGenerated]
		private set
		{
			field13888_B = value;
		}
	}

	private float IconSide => (float)base.FontSize * 1.15f;

	private float IconGap => (float)base.FontSize * 0.4f;

	public Type1414_L()
	{
	}

	public Type1414_L(string P_0, Func<bool> P_1, Action P_2, int P_3 = 22, BtnStyle P_4 = BtnStyle.Cream)
	{
		base.Text = P_0;
		base.Style = P_4;
		base.FontSize = P_3;
		field13882_A = P_1;
		field13883_A = P_2;
	}

	private void Method14029_A()
	{
		if (!field13899_c)
		{
			return;
		}
		string[] array = new string[4] { "normal", "hover", "pressed", "disabled" };
		foreach (string text in array)
		{
			if (GetThemeStylebox(text)?.Duplicate() is StyleBox styleBox)
			{
				styleBox.ContentMarginLeft = styleBox.GetMargin(Side.Left) + IconSide + IconGap;
				AddThemeStyleboxOverride(text, styleBox);
			}
		}
	}

	public override void _Draw()
	{
		if (field13899_c)
		{
			StyleBox themeStylebox = GetThemeStylebox("normal");
			float num = themeStylebox?.GetMargin(Side.Left) ?? 0f;
			float num2 = themeStylebox?.GetMargin(Side.Right) ?? 0f;
			float num3 = themeStylebox?.GetMargin(Side.Top) ?? 0f;
			float num4 = themeStylebox?.GetMargin(Side.Bottom) ?? 0f;
			float x = Type1419_p.FontBold.GetStringSize(base.Text, HorizontalAlignment.Left, -1f, base.FontSize, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal).X;
			float num5 = (num + base.Size.X - num2 - x) * 0.5f;
			float num6 = (num3 + base.Size.Y - num4) * 0.5f;
			Color item = Type1419_p.Method14063_A(base.Style).font;
			Type1472_V.Method14352_A(this, Type1472_V.Kind.Video, new Rect2(num5 - IconGap - IconSide, num6 - IconSide * 0.5f, IconSide, IconSide), item);
		}
	}

	public override void _Ready()
	{
		base._Ready();
		field13893_C = Type1413_P.Free;
		if (field13893_C)
		{
			if (!string.IsNullOrEmpty(field13891_a))
			{
				base.Text = field13891_a;
			}
			field13899_c = false;
		}
		Method14029_A();
		base.Pressed += Method14037_c;
		base.MouseFilter = MouseFilterEnum.Ignore;
		base.Modulate = new Color(1f, 1f, 1f, 0f);
		if (!field13884_A)
		{
			base.Visible = false;
		}
		Type767_S.Method5890_B();
	}

	public override void _Process(double P_0)
	{
		field13894_b += (float)P_0;
		Method14034_B();
		if (Armed)
		{
			field13895_C += (float)P_0;
			if (!Live || field13895_C > 4f)
			{
				Method14036_C();
			}
		}
	}

	private bool Method14033_a()
	{
		if (field13892_b || field13894_b < field13885_A)
		{
			return false;
		}
		if (field13893_C != Type1413_P.Free)
		{
			return false;
		}
		if (!field13893_C && (Type767_S.Showing || !Type767_S.Available))
		{
			return false;
		}
		try
		{
			return field13882_A?.Invoke() ?? true;
		}
		catch (Exception ex)
		{
			GD.PushError("[SponsorButton] " + ex.Message);
			return false;
		}
	}

	private void Method14034_B()
	{
		bool flag = Method14033_a();
		if (flag != Live)
		{
			Live = flag;
			base.MouseFilter = (MouseFilterEnum)(flag ? 0 : 2);
			field13898_A?.Kill();
			if (!field13884_A)
			{
				base.Visible = flag;
				base.Modulate = Colors.White;
			}
			else
			{
				field13898_A = CreateTween();
				field13898_A.TweenProperty(this, "modulate:a", flag ? 1f : 0f, 0.15000000596046448);
			}
		}
	}

	private void Method14035_b()
	{
		field13896_B = base.Text;
		field13897_A = base.Style;
		Armed = true;
		field13895_C = 0f;
		base.Text = field13887_A;
		base.Style = BtnStyle.Yellow;
		Method14029_A();
	}

	private void Method14036_C()
	{
		if (Armed)
		{
			Armed = false;
			base.Text = field13896_B;
			base.Style = field13897_A;
			Method14029_A();
		}
	}

	private void Method14037_c()
	{
		if (!Live || field13892_b || Type767_S.Showing)
		{
			return;
		}
		if (!string.IsNullOrEmpty(field13887_A))
		{
			if (!Armed)
			{
				Method14035_b();
				return;
			}
			if (field13895_C < 0.35f)
			{
				return;
			}
			Method14036_C();
		}
		if (field13893_C)
		{
			try
			{
				field13883_A?.Invoke();
				return;
			}
			catch (Exception ex)
			{
				GD.PushError("[SponsorButton] reward: " + ex);
				return;
			}
		}
		field13892_b = true;
		Method14034_B();
		Type767_S.Method5892_A(delegate(bool P_0)
		{
			field13892_b = false;
			if (!P_0)
			{
				Type767_S.Method5890_B();
			}
			else if (GodotObject.IsInstanceValid(this) && IsInsideTree())
			{
				try
				{
					field13883_A?.Invoke();
				}
				catch (Exception ex2)
				{
					GD.PushError("[SponsorButton] reward: " + ex2);
				}
				Type767_S.Method5890_B();
			}
		});
	}

	public override void _ExitTree()
	{
		if (field13892_b)
		{
			Type767_S.Method5893_C();
		}
		field13892_b = false;
	}

	public static PanelContainer Method14039_A(string P_0, string P_1, Type1414_L P_2)
	{
		return Method14040_A(P_0, P_1, P_2, Type1413_P.Free ? Type1472_V.Kind.Heart : Type1472_V.Kind.Monitor);
	}

	public static PanelContainer Method14040_A(string P_0, string P_1, Type1414_L P_2, Type1472_V.Kind P_3)
	{
		PanelContainer obj = new PanelContainer
		{
			Name = "SponsorRow"
		};
		StyleBoxFlat styleBoxFlat = Type1419_p.Method14062_A(new Color(0f, 0f, 0f, 0.06f), 10);
		float contentMarginLeft = (styleBoxFlat.ContentMarginRight = 14f);
		styleBoxFlat.ContentMarginLeft = contentMarginLeft;
		contentMarginLeft = (styleBoxFlat.ContentMarginBottom = 8f);
		styleBoxFlat.ContentMarginTop = contentMarginLeft;
		obj.AddThemeStyleboxOverride("panel", styleBoxFlat);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(12);
		hBoxContainer.AddChild(new Type1472_V
		{
			field14189_A = P_3,
			field14190_A = Type1419_p.field13940_c,
			field14191_A = 30f,
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		}, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(0);
		vBoxContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		vBoxContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		Label label = Type1419_p.Method14071_A(P_0, 24, Type1419_p.field13939_C, true, HorizontalAlignment.Left);
		label.Name = "SponsorHead";
		vBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		Label label2 = Type1419_p.Method14073_A(P_1, 19, Type1419_p.field13940_c);
		label2.Name = "SponsorSub";
		label2.CustomMinimumSize = new Vector2(300f, 0f);
		vBoxContainer.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		P_2.Name = "SponsorWatch";
		P_2.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		hBoxContainer.AddChild(P_2, forceReadableName: false, InternalMode.Disabled);
		obj.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		return obj;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(12)
		{
			new MethodInfo(Type1415_A.field13900_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1415_A.field13901_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1415_A.field13902_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1415_A.field13903_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1415_A.field13904_C, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1415_A.field13905_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1415_A.field13906_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1415_A.field13907_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1415_A.field13908_E, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1415_A.field13909_e, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1415_A.field13910_F, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("PanelContainer"), exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "head", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "sub", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Object, "button", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Button"), exported: false)
			}, null),
			new MethodInfo(Type1415_A.field13910_F, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("PanelContainer"), exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "head", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "sub", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Object, "button", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Button"), exported: false),
				new PropertyInfo(Variant.Type.Int, "icon", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1415_A.field13900_A && P_1.Count == 0)
		{
			Method14029_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1415_A.field13901_a && P_1.Count == 0)
		{
			_Draw();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1415_A.field13902_B && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1415_A.field13903_b && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1415_A.field13904_C && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method14033_a());
			return true;
		}
		if (method == Type1415_A.field13905_c && P_1.Count == 0)
		{
			Method14034_B();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1415_A.field13906_D && P_1.Count == 0)
		{
			Method14035_b();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1415_A.field13907_d && P_1.Count == 0)
		{
			Method14036_C();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1415_A.field13908_E && P_1.Count == 0)
		{
			Method14037_c();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1415_A.field13909_e && P_1.Count == 0)
		{
			_ExitTree();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1415_A.field13910_F && P_1.Count == 3)
		{
			P_2 = VariantUtils.CreateFrom<PanelContainer>(Method14039_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]), VariantUtils.ConvertTo<Type1414_L>(in P_1[2])));
			return true;
		}
		if (method == Type1415_A.field13910_F && P_1.Count == 4)
		{
			P_2 = VariantUtils.CreateFrom<PanelContainer>(Method14040_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]), VariantUtils.ConvertTo<Type1414_L>(in P_1[2]), VariantUtils.ConvertTo<Type1472_V.Kind>(in P_1[3])));
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method14043_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1415_A.field13910_F && P_1.Count == 3)
		{
			P_2 = VariantUtils.CreateFrom<PanelContainer>(Method14039_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]), VariantUtils.ConvertTo<Type1414_L>(in P_1[2])));
			return true;
		}
		if (method == Type1415_A.field13910_F && P_1.Count == 4)
		{
			P_2 = VariantUtils.CreateFrom<PanelContainer>(Method14040_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]), VariantUtils.ConvertTo<Type1414_L>(in P_1[2]), VariantUtils.ConvertTo<Type1472_V.Kind>(in P_1[3])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1415_A.field13900_A)
		{
			return true;
		}
		if (method == Type1415_A.field13901_a)
		{
			return true;
		}
		if (method == Type1415_A.field13902_B)
		{
			return true;
		}
		if (method == Type1415_A.field13903_b)
		{
			return true;
		}
		if (method == Type1415_A.field13904_C)
		{
			return true;
		}
		if (method == Type1415_A.field13905_c)
		{
			return true;
		}
		if (method == Type1415_A.field13906_D)
		{
			return true;
		}
		if (method == Type1415_A.field13907_d)
		{
			return true;
		}
		if (method == Type1415_A.field13908_E)
		{
			return true;
		}
		if (method == Type1415_A.field13909_e)
		{
			return true;
		}
		if (method == Type1415_A.field13910_F)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1416_a.field13911_A)
		{
			Live = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1416_a.field13913_B)
		{
			Armed = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1416_a.field13916_c)
		{
			field13884_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1416_a.field13917_D)
		{
			field13885_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1416_a.field13918_d)
		{
			field13887_A = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type1416_a.field13919_E)
		{
			field13891_a = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type1416_a.field13920_e)
		{
			field13892_b = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1416_a.field13921_F)
		{
			field13893_C = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1416_a.field13922_f)
		{
			field13894_b = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1416_a.field13923_G)
		{
			field13895_C = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1416_a.field13924_g)
		{
			field13896_B = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type1416_a.field13925_H)
		{
			field13897_A = VariantUtils.ConvertTo<BtnStyle>(in value);
			return true;
		}
		if (name == Type1416_a.field13926_h)
		{
			field13898_A = VariantUtils.ConvertTo<Tween>(in value);
			return true;
		}
		if (name == Type1416_a.field13927_I)
		{
			field13899_c = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		bool from;
		if (name == Type1416_a.field13911_A)
		{
			from = Live;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1416_a.field13912_a)
		{
			from = Pending;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1416_a.field13913_B)
		{
			from = Armed;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		float from2;
		if (name == Type1416_a.field13914_b)
		{
			from2 = IconSide;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type1416_a.field13915_C)
		{
			from2 = IconGap;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type1416_a.field13916_c)
		{
			value = VariantUtils.CreateFrom(in field13884_A);
			return true;
		}
		if (name == Type1416_a.field13917_D)
		{
			value = VariantUtils.CreateFrom(in field13885_A);
			return true;
		}
		if (name == Type1416_a.field13918_d)
		{
			value = VariantUtils.CreateFrom(in field13887_A);
			return true;
		}
		if (name == Type1416_a.field13919_E)
		{
			value = VariantUtils.CreateFrom(in field13891_a);
			return true;
		}
		if (name == Type1416_a.field13920_e)
		{
			value = VariantUtils.CreateFrom(in field13892_b);
			return true;
		}
		if (name == Type1416_a.field13921_F)
		{
			value = VariantUtils.CreateFrom(in field13893_C);
			return true;
		}
		if (name == Type1416_a.field13922_f)
		{
			value = VariantUtils.CreateFrom(in field13894_b);
			return true;
		}
		if (name == Type1416_a.field13923_G)
		{
			value = VariantUtils.CreateFrom(in field13895_C);
			return true;
		}
		if (name == Type1416_a.field13924_g)
		{
			value = VariantUtils.CreateFrom(in field13896_B);
			return true;
		}
		if (name == Type1416_a.field13925_H)
		{
			value = VariantUtils.CreateFrom(in field13897_A);
			return true;
		}
		if (name == Type1416_a.field13926_h)
		{
			value = VariantUtils.CreateFrom(in field13898_A);
			return true;
		}
		if (name == Type1416_a.field13927_I)
		{
			value = VariantUtils.CreateFrom(in field13899_c);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, Type1416_a.field13916_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1416_a.field13917_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1416_a.field13911_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1416_a.field13912_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1416_a.field13918_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1416_a.field13913_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1416_a.field13919_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1416_a.field13920_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1416_a.field13921_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1416_a.field13922_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1416_a.field13923_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1416_a.field13924_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1416_a.field13925_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1416_a.field13926_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1416_a.field13927_I, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1416_a.field13914_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1416_a.field13915_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1416_a.field13911_A, Variant.From<bool>(Live));
		P_0.AddProperty(Type1416_a.field13913_B, Variant.From<bool>(Armed));
		P_0.AddProperty(Type1416_a.field13916_c, Variant.From(in field13884_A));
		P_0.AddProperty(Type1416_a.field13917_D, Variant.From(in field13885_A));
		P_0.AddProperty(Type1416_a.field13918_d, Variant.From(in field13887_A));
		P_0.AddProperty(Type1416_a.field13919_E, Variant.From(in field13891_a));
		P_0.AddProperty(Type1416_a.field13920_e, Variant.From(in field13892_b));
		P_0.AddProperty(Type1416_a.field13921_F, Variant.From(in field13893_C));
		P_0.AddProperty(Type1416_a.field13922_f, Variant.From(in field13894_b));
		P_0.AddProperty(Type1416_a.field13923_G, Variant.From(in field13895_C));
		P_0.AddProperty(Type1416_a.field13924_g, Variant.From(in field13896_B));
		P_0.AddProperty(Type1416_a.field13925_H, Variant.From(in field13897_A));
		P_0.AddProperty(Type1416_a.field13926_h, Variant.From(in field13898_A));
		P_0.AddProperty(Type1416_a.field13927_I, Variant.From(in field13899_c));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1416_a.field13911_A, out var value))
		{
			Live = value.As<bool>();
		}
		if (P_0.TryGetProperty(Type1416_a.field13913_B, out var value2))
		{
			Armed = value2.As<bool>();
		}
		if (P_0.TryGetProperty(Type1416_a.field13916_c, out var value3))
		{
			field13884_A = value3.As<bool>();
		}
		if (P_0.TryGetProperty(Type1416_a.field13917_D, out var value4))
		{
			field13885_A = value4.As<float>();
		}
		if (P_0.TryGetProperty(Type1416_a.field13918_d, out var value5))
		{
			field13887_A = value5.As<string>();
		}
		if (P_0.TryGetProperty(Type1416_a.field13919_E, out var value6))
		{
			field13891_a = value6.As<string>();
		}
		if (P_0.TryGetProperty(Type1416_a.field13920_e, out var value7))
		{
			field13892_b = value7.As<bool>();
		}
		if (P_0.TryGetProperty(Type1416_a.field13921_F, out var value8))
		{
			field13893_C = value8.As<bool>();
		}
		if (P_0.TryGetProperty(Type1416_a.field13922_f, out var value9))
		{
			field13894_b = value9.As<float>();
		}
		if (P_0.TryGetProperty(Type1416_a.field13923_G, out var value10))
		{
			field13895_C = value10.As<float>();
		}
		if (P_0.TryGetProperty(Type1416_a.field13924_g, out var value11))
		{
			field13896_B = value11.As<string>();
		}
		if (P_0.TryGetProperty(Type1416_a.field13925_H, out var value12))
		{
			field13897_A = value12.As<BtnStyle>();
		}
		if (P_0.TryGetProperty(Type1416_a.field13926_h, out var value13))
		{
			field13898_A = value13.As<Tween>();
		}
		if (P_0.TryGetProperty(Type1416_a.field13927_I, out var value14))
		{
			field13899_c = value14.As<bool>();
		}
	}

	[CompilerGenerated]
	private void Method14050_A(bool P_0)
	{
		field13892_b = false;
		if (!P_0)
		{
			Type767_S.Method5890_B();
		}
		else if (GodotObject.IsInstanceValid(this) && IsInsideTree())
		{
			try
			{
				field13883_A?.Invoke();
			}
			catch (Exception ex)
			{
				GD.PushError("[SponsorButton] reward: " + ex);
			}
			Type767_S.Method5890_B();
		}
	}
}
