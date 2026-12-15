using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_C;
using Recovered_D;
using Recovered_a;
using Recovered_c;
using Recovered_k;
using Recovered_m;
using ServisJaya;

namespace Recovered_r;

public class Type1829_e : Type2110_U
{
	public class Type1830_A : Type2111_A
	{
		public static readonly StringName field15674_A = "_Ready";

		public static readonly StringName field15675_a = "Build";

		public static readonly StringName field15676_B = "OnNext";

		public static readonly StringName field15677_b = "Next";

		public static readonly StringName field15678_C = "RevealAll";

		public static readonly StringName field15679_c = "Show";

		public static readonly StringName field15680_D = "_UnhandledKeyInput";

		public static readonly StringName field15681_d = "MusicBack";

		public static readonly StringName field15682_E = "OnClosed";

		public static readonly StringName field15683_e = "_ExitTree";

		public static readonly StringName field15684_F = "Ask";

		public static readonly StringName field15685_f = "Confirmed";
	}

	public class Type1831_a : Type2112_a
	{
		public static readonly StringName field15686_A = "Shown";

		public static readonly StringName field15687_a = "Finished";

		public static readonly StringName field15688_B = "MusicPlaying";

		public static readonly StringName field15689_b = "Message";

		public static readonly StringName field15690_C = "_text";

		public static readonly StringName field15691_c = "_page";

		public static readonly StringName field15692_D = "_next";

		public static readonly StringName field15693_d = "_skip";

		public static readonly StringName field15694_E = "_index";

		public static readonly StringName field15695_e = "_musicOn";

		public static readonly StringName field15696_F = "_swapping";

		public static readonly StringName field15697_f = "_tween";
	}

	public class Type1832_B : Type2113_B
	{
	}


	public const string field15665_A = "music_budi_pamit";

	private Label field15666_A;

	private Label field15667_a;

	private Type1446_h field15668_A;

	private Type1446_h field15669_a;

	private int field15670_A = -1;

	private bool field15671_A;

	private bool field15672_a;

	private Tween field15673_A;

	private static int Count => Type1295_p.field12880_d.Length;

	public int Shown => field15670_A + 1;

	public bool Finished => field15670_A >= Count - 1;

	public bool MusicPlaying => field15671_A;

	public string Message => field15666_A?.Text ?? "";

	public Type1829_e()
	{
		field13976_A = 1000f;
		field13974_a = false;
		field13975_B = false;
		field13979_A = "paper_rustle";
	}

	public override void _Ready()
	{
		base._Ready();
		field13982_A.Color = new Color(0.02f, 0.025f, 0.04f, 0.86f);
		if (Type841_x.Audio?.Method556_A("music", "music_budi_pamit", true) != null)
		{
			Type841_x.Audio.Method569_B("music_budi_pamit", 1.4f);
			field15671_A = true;
		}
		Type2049_R.Method17870_A(this, 0.7f, delegate
		{
			if (field15670_A < 0)
			{
				Method16243_B();
			}
		});
	}

	protected override void Virtual_A(VBoxContainer P_0)
	{
		Type1218_G sim = Type841_x.Sim;
		P_0.AddThemeConstantOverride("separation", 14);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(28);
		P_0.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(10);
		vBoxContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		if (Type2049_R.Method17842_A("res://assets/models/chars/char_kasir.glb"))
		{
			vBoxContainer.AddChild(new Type1959_o("res://assets/models/chars/char_kasir.glb", "Pak Budi", new Vector2(230f, 270f), Portrait3D.Method17248_A(2))
			{
				field16761_A = -1.5f
			}, forceReadableName: false, InternalMode.Disabled);
		}
		else
		{
			vBoxContainer.AddChild(new Type2063_s
			{
				field17311_A = Type1472_V.Kind.Person,
				field17310_A = 160f
			}, forceReadableName: false, InternalMode.Disabled);
		}
		PanelContainer panelContainer = Type2049_R.Method17855_A(Type870_c.Method6855_b("KASIR"), Type1419_p.field13950_h.Darkened(0.1f), Type1419_p.field13955_K, 16);
		panelContainer.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
		vBoxContainer.AddChild(panelContainer, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer2 = Type1419_p.Method14078_a(12);
		vBoxContainer2.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		vBoxContainer2.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(10);
		hBoxContainer2.AddChild(Type1419_p.Method14071_A("Pak Budi", 30, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer2.AddChild(Type2049_R.Method17853_A(Type1419_p.Method14080_A()), forceReadableName: false, InternalMode.Disabled);
		field15667_a = Type1419_p.Method14071_A("", 20, Type1419_p.field13941_D, true, HorizontalAlignment.Left);
		field15667_a.Name = "FarewellPage";
		hBoxContainer2.AddChild(field15667_a, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer2.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer2.AddChild(Type2049_R.Method17872_A(8f, new Color(Type1419_p.field13939_C, 0.18f)), forceReadableName: false, InternalMode.Disabled);
		field15666_A = Type1419_p.Method14073_A("", 28, Type1419_p.field13939_C);
		field15666_A.Name = "FarewellText";
		field15666_A.CustomMinimumSize = new Vector2(600f, 210f);
		field15666_A.VerticalAlignment = VerticalAlignment.Center;
		field15666_A.Modulate = new Color(1f, 1f, 1f, 0f);
		vBoxContainer2.AddChild(field15666_A, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer3 = Type1419_p.Method14077_A(14);
		hBoxContainer3.Alignment = BoxContainer.AlignmentMode.End;
		bool visible = sim != null && sim.Prop2158_K.HomeCount > 1;
		field15669_a = Type1419_p.Method14075_A(Type870_c.Method6855_b("Lewati"), BtnStyle.Ghost, 22, Method16244_b);
		field15669_a.Name = "FarewellSkip";
		field15669_a.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		field15669_a.Visible = visible;
		hBoxContainer3.AddChild(field15669_a, forceReadableName: false, InternalMode.Disabled);
		field15668_A = Type1419_p.Method14075_A(Type870_c.Method6855_b("Lanjut"), BtnStyle.Cream, 26, Method16242_a);
		field15668_A.Name = "FarewellNext";
		field15668_A.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		hBoxContainer3.AddChild(field15668_A, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer2.AddChild(hBoxContainer3, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(vBoxContainer2, forceReadableName: false, InternalMode.Disabled);
	}

	private void Method16242_a()
	{
		if (!base.IsClosing)
		{
			if (Finished)
			{
				Method14116_C();
			}
			else
			{
				Method16243_B();
			}
		}
	}

	public void Method16243_B()
	{
		if (!base.IsClosing && !Finished)
		{
			Method16245_A(field15670_A + 1, 0.22f);
		}
	}

	public void Method16244_b()
	{
		if (!base.IsClosing && !Finished)
		{
			Method16245_A(Count - 1, 0.05f);
		}
	}

	private void Method16245_A(int P_0, float P_1)
	{
		field15670_A = P_0;
		bool field15701_A = Finished;
		field15667_a.Text = $"{P_0 + 1} / {Count}";
		field15669_a.Visible = field15669_a.Visible && !field15701_A;
		field15668_A.Text = (field15701_A ? Type870_c.Method6855_b("Hati-hati di jalan, Pak") : Type870_c.Method6855_b("Lanjut"));
		field15668_A.Style = (field15701_A ? BtnStyle.Yellow : BtnStyle.Cream);
		string field15700_A = "\"" + Type870_c.Method6855_b(Type1295_p.field12880_d[P_0]) + "\"";
		field15673_A?.Kill();
		field15673_A = CreateTween();
		field15672_a = true;
		field15673_A.TweenProperty(field15666_A, "modulate:a", 0f, (field15666_A.Modulate.A > 0.01f) ? P_1 : 0.01f);
		field15673_A.TweenCallback(Callable.From(delegate
		{
			field15666_A.Text = field15700_A;
			field15666_A.AddThemeFontOverride("font", field15701_A ? Type1419_p.FontBold : Type1419_p.FontRegular);
			field15666_A.AddThemeFontSizeOverride("font_size", field15701_A ? 36 : 28);
			field15672_a = false;
		}));
		field15673_A.TweenProperty(field15666_A, "modulate:a", 1f, field15701_A ? 1.1f : 0.45f);
	}

	public override void _UnhandledKeyInput(InputEvent P_0)
	{
		if (P_0 is InputEventKey { Pressed: not false, Echo: false } inputEventKey && (inputEventKey.Keycode == Key.Enter || inputEventKey.Keycode == Key.KpEnter || inputEventKey.Keycode == Key.Space) && base.AcceptsKeys)
		{
			GetViewport().SetInputAsHandled();
			if (!field15672_a)
			{
				Method16242_a();
			}
		}
		else
		{
			base._UnhandledKeyInput(P_0);
		}
	}

	private void Method16247_C()
	{
		if (field15671_A && Type841_x.Audio != null && Type841_x.Audio.MusicName == "music_budi_pamit")
		{
			Type841_x.Audio.Method569_B(GameRoot.ShopMusic, 2.4f);
		}
		field15671_A = false;
	}

	protected override void Virtual_A()
	{
		Method16247_C();
		Type841_x.Sim?.Method11801_m();
	}

	public override void _ExitTree()
	{
		Method16247_C();
		base._ExitTree();
	}

	public static void Method16250_c()
	{
		Type1218_G sim = Type841_x.Sim;
		if (sim != null && sim.Method11799_A(out var _))
		{
			new Type2106_T(Type870_c.Method6859_A("Rumahkan {0}?", "Pak Budi"), Type870_c.Method6855_b("Ia pulang sekarang juga. Gaji hari ini tetap dibayar; mulai besok ia tidak digaji. Konter kamu yang layani, dan ia bisa dipanggil lagi kapan saja."), Type870_c.Method6855_b("Rumahkan"), Method16251_D, null, BtnStyle.Red, Type1472_V.Kind.Home).Method14110_B();
		}
	}

	public static void Method16251_D()
	{
		if (Type841_x.Sim != null && Type841_x.Sim.Method11800_b(true))
		{
			new Type1829_e().Method14110_B();
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(12)
		{
			new MethodInfo(Type1830_A.field15674_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1830_A.field15675_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null),
			new MethodInfo(Type1830_A.field15676_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1830_A.field15677_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1830_A.field15678_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1830_A.field15679_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "fadeOut", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1830_A.field15680_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type1830_A.field15681_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1830_A.field15682_E, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1830_A.field15683_e, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1830_A.field15684_F, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, null, null),
			new MethodInfo(Type1830_A.field15685_f, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1830_A.field15674_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1830_A.field15675_a && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1830_A.field15676_B && P_1.Count == 0)
		{
			Method16242_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1830_A.field15677_b && P_1.Count == 0)
		{
			Method16243_B();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1830_A.field15678_C && P_1.Count == 0)
		{
			Method16244_b();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1830_A.field15679_c && P_1.Count == 2)
		{
			Method16245_A(VariantUtils.ConvertTo<int>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1830_A.field15680_D && P_1.Count == 1)
		{
			_UnhandledKeyInput(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1830_A.field15681_d && P_1.Count == 0)
		{
			Method16247_C();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1830_A.field15682_E && P_1.Count == 0)
		{
			Virtual_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1830_A.field15683_e && P_1.Count == 0)
		{
			_ExitTree();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1830_A.field15684_F && P_1.Count == 0)
		{
			Method16250_c();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1830_A.field15685_f && P_1.Count == 0)
		{
			Method16251_D();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method16254_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1830_A.field15684_F && P_1.Count == 0)
		{
			Method16250_c();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1830_A.field15685_f && P_1.Count == 0)
		{
			Method16251_D();
			P_2 = default(godot_variant);
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1830_A.field15674_A)
		{
			return true;
		}
		if (method == Type1830_A.field15675_a)
		{
			return true;
		}
		if (method == Type1830_A.field15676_B)
		{
			return true;
		}
		if (method == Type1830_A.field15677_b)
		{
			return true;
		}
		if (method == Type1830_A.field15678_C)
		{
			return true;
		}
		if (method == Type1830_A.field15679_c)
		{
			return true;
		}
		if (method == Type1830_A.field15680_D)
		{
			return true;
		}
		if (method == Type1830_A.field15681_d)
		{
			return true;
		}
		if (method == Type1830_A.field15682_E)
		{
			return true;
		}
		if (method == Type1830_A.field15683_e)
		{
			return true;
		}
		if (method == Type1830_A.field15684_F)
		{
			return true;
		}
		if (method == Type1830_A.field15685_f)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1831_a.field15690_C)
		{
			field15666_A = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1831_a.field15691_c)
		{
			field15667_a = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1831_a.field15692_D)
		{
			field15668_A = VariantUtils.ConvertTo<Type1446_h>(in value);
			return true;
		}
		if (name == Type1831_a.field15693_d)
		{
			field15669_a = VariantUtils.ConvertTo<Type1446_h>(in value);
			return true;
		}
		if (name == Type1831_a.field15694_E)
		{
			field15670_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type1831_a.field15695_e)
		{
			field15671_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1831_a.field15696_F)
		{
			field15672_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1831_a.field15697_f)
		{
			field15673_A = VariantUtils.ConvertTo<Tween>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1831_a.field15686_A)
		{
			value = VariantUtils.CreateFrom<int>(Shown);
			return true;
		}
		bool from;
		if (name == Type1831_a.field15687_a)
		{
			from = Finished;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1831_a.field15688_B)
		{
			from = MusicPlaying;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1831_a.field15689_b)
		{
			value = VariantUtils.CreateFrom<string>(Message);
			return true;
		}
		if (name == Type1831_a.field15690_C)
		{
			value = VariantUtils.CreateFrom(in field15666_A);
			return true;
		}
		if (name == Type1831_a.field15691_c)
		{
			value = VariantUtils.CreateFrom(in field15667_a);
			return true;
		}
		if (name == Type1831_a.field15692_D)
		{
			value = VariantUtils.CreateFrom(in field15668_A);
			return true;
		}
		if (name == Type1831_a.field15693_d)
		{
			value = VariantUtils.CreateFrom(in field15669_a);
			return true;
		}
		if (name == Type1831_a.field15694_E)
		{
			value = VariantUtils.CreateFrom(in field15670_A);
			return true;
		}
		if (name == Type1831_a.field15695_e)
		{
			value = VariantUtils.CreateFrom(in field15671_A);
			return true;
		}
		if (name == Type1831_a.field15696_F)
		{
			value = VariantUtils.CreateFrom(in field15672_a);
			return true;
		}
		if (name == Type1831_a.field15697_f)
		{
			value = VariantUtils.CreateFrom(in field15673_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type1831_a.field15690_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1831_a.field15691_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1831_a.field15692_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1831_a.field15693_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1831_a.field15694_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1831_a.field15695_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1831_a.field15696_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1831_a.field15697_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1831_a.field15686_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1831_a.field15687_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1831_a.field15688_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1831_a.field15689_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1831_a.field15690_C, Variant.From(in field15666_A));
		P_0.AddProperty(Type1831_a.field15691_c, Variant.From(in field15667_a));
		P_0.AddProperty(Type1831_a.field15692_D, Variant.From(in field15668_A));
		P_0.AddProperty(Type1831_a.field15693_d, Variant.From(in field15669_a));
		P_0.AddProperty(Type1831_a.field15694_E, Variant.From(in field15670_A));
		P_0.AddProperty(Type1831_a.field15695_e, Variant.From(in field15671_A));
		P_0.AddProperty(Type1831_a.field15696_F, Variant.From(in field15672_a));
		P_0.AddProperty(Type1831_a.field15697_f, Variant.From(in field15673_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1831_a.field15690_C, out var value))
		{
			field15666_A = value.As<Label>();
		}
		if (P_0.TryGetProperty(Type1831_a.field15691_c, out var value2))
		{
			field15667_a = value2.As<Label>();
		}
		if (P_0.TryGetProperty(Type1831_a.field15692_D, out var value3))
		{
			field15668_A = value3.As<Type1446_h>();
		}
		if (P_0.TryGetProperty(Type1831_a.field15693_d, out var value4))
		{
			field15669_a = value4.As<Type1446_h>();
		}
		if (P_0.TryGetProperty(Type1831_a.field15694_E, out var value5))
		{
			field15670_A = value5.As<int>();
		}
		if (P_0.TryGetProperty(Type1831_a.field15695_e, out var value6))
		{
			field15671_A = value6.As<bool>();
		}
		if (P_0.TryGetProperty(Type1831_a.field15696_F, out var value7))
		{
			field15672_a = value7.As<bool>();
		}
		if (P_0.TryGetProperty(Type1831_a.field15697_f, out var value8))
		{
			field15673_A = value8.As<Tween>();
		}
	}

	[CompilerGenerated]
	private void Method16261_d()
	{
		if (field15670_A < 0)
		{
			Method16243_B();
		}
	}
}
