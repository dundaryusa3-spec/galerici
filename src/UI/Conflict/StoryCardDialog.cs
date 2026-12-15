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
using Recovered_d;
using Recovered_k;
using Recovered_m;
using ServisJaya;

namespace Recovered_Q;

[ScriptPath("res://src/UI/Conflict/StoryCardDialog.cs")]
public class StoryCardDialog : Type2110_U
{
	public class Type1404_A : Type2111_A
	{
		public static readonly StringName field13855_A = "_Ready";

		public static readonly StringName field13856_a = "Say";

		public static readonly StringName field13857_B = "OnClosed";

		public static readonly StringName field13858_b = "_ExitTree";

		public static readonly StringName field13859_C = "HushEnd";

		public static readonly StringName field13860_c = "Build";

		public static readonly StringName field13861_D = "ToneStyle";

		public static readonly StringName field13862_d = "Answer";

		public static readonly StringName field13863_E = "_UnhandledKeyInput";
	}

	public class Type1405_a : Type2112_a
	{
		public static readonly StringName field13864_A = "ShowsOutcome";

		public static readonly StringName field13865_a = "Said";

		public static readonly StringName field13866_B = "_answers";

		public static readonly StringName field13867_b = "_overlay";

		public static readonly StringName field13868_C = "_answered";

		public static readonly StringName field13869_c = "_hushed";
	}

	public class Type1406_B : Type2113_B
	{
	}

	private readonly Type1276_K field13847_A;

	private readonly List<Type1446_h> field13848_A = new List<Type1446_h>();

	private VBoxContainer field13849_A;

	private Control field13850_A;

	private bool field13851_A;

	[CompilerGenerated]
	private bool field13852_a;

	private bool field13853_B;

	[CompilerGenerated]
	private string field13854_A;

	public Type1276_K Card => field13847_A;

	public IReadOnlyList<Type1446_h> Buttons => field13848_A;

	public bool ShowsOutcome
	{
		[CompilerGenerated]
		get
		{
			return field13852_a;
		}
		[CompilerGenerated]
		private set
		{
			field13852_a = value;
		}
	}

	public string Said
	{
		[CompilerGenerated]
		get
		{
			return field13854_A;
		}
		[CompilerGenerated]
		private set
		{
			field13854_A = value;
		}
	}

	public StoryCardDialog(Type1276_K P_0)
	{
		field13847_A = P_0;
		field13976_A = ((P_0.field12671_c != null) ? 1120 : 960);
		field13974_a = false;
		field13975_B = false;
		field13979_A = "paper_rustle";
	}

	public override void _Ready()
	{
		base._Ready();
		if (field13847_A.field12669_a > 0f)
		{
			field13853_B = true;
			Atmosphere.Method18630_A();
		}
		Method13969_A(field13847_A.field12670_C);
		field13850_A = new Control
		{
			MouseFilter = MouseFilterEnum.Ignore
		};
		Type1419_p.Method14083_A(field13850_A);
		AddChild(field13850_A, forceReadableName: false, InternalMode.Disabled);
		if (string.IsNullOrEmpty(field13847_A.field12673_d))
		{
			return;
		}
		Type2083_V field13871_A = new Type2083_V
		{
			field17381_A = field13847_A.field12673_d,
			field17382_A = Type1419_p.field13946_f,
			field17383_A = 64,
			field17384_A = -9f,
			field17386_A = new Color(Type1419_p.field13936_a, 0.92f)
		};
		field13871_A.Modulate = new Color(1f, 1f, 1f, 0f);
		field13850_A.AddChild(field13871_A, forceReadableName: false, InternalMode.Disabled);
		Type2049_R.Method17870_A(this, 0.55f, delegate
		{
			if (GodotObject.IsInstanceValid(field13871_A) && field13983_A != null && field13849_A != null)
			{
				Rect2 globalRect = field13849_A.GetGlobalRect();
				field13871_A.Position = new Vector2(globalRect.Position.X + 40f, globalRect.GetCenter().Y - field13871_A.Size.Y * 0.5f) - field13850_A.GlobalPosition;
				field13871_A.Method18010_A(0.05f);
			}
		});
	}

	private void Method13969_A(string P_0)
	{
		int num = P_0?.IndexOf('_') ?? (-1);
		if (num > 0 && Type841_x.Audio != null)
		{
			Said = P_0;
			Type841_x.Audio.Method585_A(P_0.Substring(0, num), P_0.Substring(num + 1), 0f);
		}
	}

	protected override void Virtual_A()
	{
		Method13972_a();
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		Method13972_a();
	}

	private void Method13972_a()
	{
		if (field13853_B)
		{
			field13853_B = false;
			Atmosphere.Method18631_A(Mathf.Lerp(field13847_A.field12668_A, field13847_A.field12669_a, (float)Type841_x.field7594_A.NextDouble()));
		}
	}

	protected override void Virtual_A(VBoxContainer P_0)
	{
		P_0.AddThemeConstantOverride("separation", 14);
		Color field17313_A = (field13847_A.field12667_A ? Type1419_p.field13948_g : Type1419_p.field13951_I);
		float num = field13976_A - 80f;
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(24);
		P_0.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		if (field13847_A.field12671_c != null)
		{
			string text = field13847_A.field12672_D ?? "";
			if (text != "" && Type870_c.Method6862_E(text))
			{
				text = Type870_c.Method6855_b(text);
			}
			hBoxContainer.AddChild(new Type1959_o(field13847_A.field12671_c, text, new Vector2(196f, 214f), new Color("#D9CFB4"))
			{
				SizeFlagsVertical = SizeFlags.ShrinkBegin
			}, forceReadableName: false, InternalMode.Disabled);
			num -= 254f;
		}
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(8);
		vBoxContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(14);
		if (field13847_A.field12671_c == null)
		{
			hBoxContainer2.AddChild(new Type2063_s
			{
				field17311_A = field13847_A.field12666_A,
				field17310_A = 68f,
				field17313_A = field17313_A,
				field17314_a = (field13847_A.field12667_A ? Type1419_p.field13947_G : Type1419_p.field13952_i)
			}, forceReadableName: false, InternalMode.Disabled);
		}
		VBoxContainer vBoxContainer2 = Type1419_p.Method14078_a(0);
		vBoxContainer2.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		vBoxContainer2.AddChild(Type2049_R.Method17864_A(field13847_A.field12663_a ?? Type870_c.Method6855_b("KABAR"), 19, field13847_A.field12667_A ? Type1419_p.field13948_g : Type1419_p.field13941_D), forceReadableName: false, InternalMode.Disabled);
		Label label = Type1419_p.Method14073_A(field13847_A.field12664_B ?? "", 42, Type1419_p.field13939_C);
		label.AddThemeFontOverride("font", Type1419_p.FontHeavy);
		label.CustomMinimumSize = new Vector2(num - (float)((field13847_A.field12671_c == null) ? 82 : 0), 0f);
		vBoxContainer2.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer2.AddChild(vBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		RichTextLabel richTextLabel = Type1419_p.Method14074_A(field13847_A.field12665_b ?? "");
		richTextLabel.AddThemeConstantOverride("line_separation", 4);
		richTextLabel.CustomMinimumSize = new Vector2(num, 0f);
		vBoxContainer.AddChild(richTextLabel, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(Type2049_R.Method17872_A(), forceReadableName: false, InternalMode.Disabled);
		field13849_A = Type1419_p.Method14078_a(12);
		P_0.AddChild(field13849_A, forceReadableName: false, InternalMode.Disabled);
		bool flag = field13847_A.field12674_A.Count <= 1;
		for (int i = 0; i < field13847_A.field12674_A.Count; i++)
		{
			Type1275_j type1275_j = field13847_A.field12674_A[i];
			int field13872_A = i;
			Type1446_h type1446_h = Type1419_p.Method14075_A(type1275_j.field12656_A, Method13974_A(type1275_j.field12658_A), flag ? 30 : 26, delegate
			{
				Method13975_A(field13872_A);
			});
			type1446_h.field14069_A = "ui_confirm";
			type1446_h.Disabled = !type1275_j.field12659_A;
			type1446_h.Name = "Choice" + i;
			field13848_A.Add(type1446_h);
			if (flag)
			{
				type1446_h.CustomMinimumSize = new Vector2(280f, 0f);
				type1446_h.SizeFlagsHorizontal = SizeFlags.ShrinkEnd;
				field13849_A.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
				continue;
			}
			HBoxContainer hBoxContainer3 = Type1419_p.Method14077_A(18);
			type1446_h.CustomMinimumSize = new Vector2(400f, 0f);
			type1446_h.SizeFlagsVertical = SizeFlags.ShrinkCenter;
			hBoxContainer3.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
			Label label2 = Type1419_p.Method14073_A(type1275_j.field12657_a ?? "", 22, type1275_j.field12659_A ? Type1419_p.field13940_c : Type1419_p.field13941_D);
			label2.SizeFlagsHorizontal = SizeFlags.ExpandFill;
			label2.SizeFlagsVertical = SizeFlags.ShrinkCenter;
			label2.CustomMinimumSize = new Vector2(field13976_A - 80f - 400f - 18f, 0f);
			hBoxContainer3.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
			field13849_A.AddChild(hBoxContainer3, forceReadableName: false, InternalMode.Disabled);
			Type2049_R.Method17860_A(hBoxContainer3, 0.18f + 0.08f * (float)i, 0.2f);
		}
	}

	private static BtnStyle Method13974_A(ChoiceTone P_0)
	{
		return P_0 switch
		{
			ChoiceTone.Good => BtnStyle.Green, 
			ChoiceTone.Pay => BtnStyle.Yellow, 
			ChoiceTone.Risky => BtnStyle.Red, 
			_ => BtnStyle.Cream, 
		};
	}

	public void Method13975_A(int P_0)
	{
		if (field13851_A || P_0 < 0 || P_0 >= field13847_A.field12674_A.Count || !field13847_A.field12674_A[P_0].field12659_A)
		{
			return;
		}
		field13851_A = true;
		string text = Type841_x.Sim?.Method11700_A(field13847_A, P_0);
		if (string.IsNullOrEmpty(text))
		{
			Method14116_C();
			return;
		}
		ShowsOutcome = true;
		Method13969_A(field13847_A.field12674_A[P_0].field12661_B);
		foreach (Node child in field13849_A.GetChildren())
		{
			field13849_A.RemoveChild(child);
			child.QueueFree();
		}
		field13848_A.Clear();
		PanelContainer panelContainer = new PanelContainer();
		StyleBoxFlat styleBoxFlat = Type1419_p.Method14062_A(new Color(0f, 0f, 0f, 0.06f), 12);
		styleBoxFlat.SetContentMarginAll(18f);
		panelContainer.AddThemeStyleboxOverride("panel", styleBoxFlat);
		Label label = Type1419_p.Method14073_A(text, 26, Type1419_p.field13939_C);
		label.CustomMinimumSize = new Vector2(field13976_A - 80f - 36f, 0f);
		panelContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		field13849_A.AddChild(panelContainer, forceReadableName: false, InternalMode.Disabled);
		Type1419_p.Method14085_A(panelContainer, 0f, 0.94f, 0.22f);
		Type1446_h type1446_h = Type1419_p.Method14075_A(Type870_c.Method6855_b("Lanjut"), BtnStyle.Yellow, 30, base.Method14116_C);
		type1446_h.Name = "Continue";
		type1446_h.CustomMinimumSize = new Vector2(240f, 0f);
		type1446_h.SizeFlagsHorizontal = SizeFlags.ShrinkEnd;
		field13849_A.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
	}

	public override void _UnhandledKeyInput(InputEvent P_0)
	{
		if (!(P_0 is InputEventKey { Pressed: not false, Echo: false } inputEventKey) || !base.AcceptsKeys)
		{
			return;
		}
		Key keycode;
		if (ShowsOutcome)
		{
			keycode = inputEventKey.Keycode;
			if ((keycode == Key.Space || keycode == Key.Escape || (ulong)(keycode - 4194309) <= 1uL) ? true : false)
			{
				GetViewport().SetInputAsHandled();
				Method14116_C();
			}
			return;
		}
		keycode = inputEventKey.Keycode;
		Key num = keycode - 49;
		if ((ulong)num <= 2uL)
		{
			switch (num)
			{
			case Key.None:
				goto IL_00be;
			case (Key)1L:
				goto IL_00c3;
			case (Key)2L:
				goto IL_00c8;
			}
		}
		int num3;
		if ((ulong)(keycode - 4194309) > 1uL)
		{
			Key num2 = keycode - 4194439;
			if ((ulong)num2 <= 2uL)
			{
				switch (num2)
				{
				case Key.None:
					break;
				case (Key)1L:
					goto IL_00c3;
				case (Key)2L:
					goto IL_00c8;
				default:
					goto IL_00e5;
				}
				goto IL_00be;
			}
		}
		else if (field13847_A.field12674_A.Count == 1)
		{
			num3 = 0;
			goto IL_00e8;
		}
		goto IL_00e5;
		IL_00c3:
		num3 = 1;
		goto IL_00e8;
		IL_00e8:
		int num4 = num3;
		if (num4 >= 0 && num4 < field13847_A.field12674_A.Count)
		{
			GetViewport().SetInputAsHandled();
			if (field13847_A.field12674_A[num4].field12659_A)
			{
				Type841_x.Audio?.Method561_A("ui_confirm", -4f);
				Method13975_A(num4);
			}
		}
		return;
		IL_00be:
		num3 = 0;
		goto IL_00e8;
		IL_00c8:
		num3 = 2;
		goto IL_00e8;
		IL_00e5:
		num3 = -1;
		goto IL_00e8;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(9)
		{
			new MethodInfo(Type1404_A.field13855_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1404_A.field13856_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "name", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1404_A.field13857_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1404_A.field13858_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1404_A.field13859_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1404_A.field13860_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null),
			new MethodInfo(Type1404_A.field13861_D, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "tone", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1404_A.field13862_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1404_A.field13863_E, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1404_A.field13855_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1404_A.field13856_a && P_1.Count == 1)
		{
			Method13969_A(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1404_A.field13857_B && P_1.Count == 0)
		{
			Virtual_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1404_A.field13858_b && P_1.Count == 0)
		{
			_ExitTree();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1404_A.field13859_C && P_1.Count == 0)
		{
			Method13972_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1404_A.field13860_c && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1404_A.field13861_D && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<BtnStyle>(Method13974_A(VariantUtils.ConvertTo<ChoiceTone>(in P_1[0])));
			return true;
		}
		if (method == Type1404_A.field13862_d && P_1.Count == 1)
		{
			Method13975_A(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1404_A.field13863_E && P_1.Count == 1)
		{
			_UnhandledKeyInput(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method13979_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1404_A.field13861_D && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<BtnStyle>(Method13974_A(VariantUtils.ConvertTo<ChoiceTone>(in P_1[0])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1404_A.field13855_A)
		{
			return true;
		}
		if (method == Type1404_A.field13856_a)
		{
			return true;
		}
		if (method == Type1404_A.field13857_B)
		{
			return true;
		}
		if (method == Type1404_A.field13858_b)
		{
			return true;
		}
		if (method == Type1404_A.field13859_C)
		{
			return true;
		}
		if (method == Type1404_A.field13860_c)
		{
			return true;
		}
		if (method == Type1404_A.field13861_D)
		{
			return true;
		}
		if (method == Type1404_A.field13862_d)
		{
			return true;
		}
		if (method == Type1404_A.field13863_E)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1405_a.field13864_A)
		{
			ShowsOutcome = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1405_a.field13865_a)
		{
			Said = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type1405_a.field13866_B)
		{
			field13849_A = VariantUtils.ConvertTo<VBoxContainer>(in value);
			return true;
		}
		if (name == Type1405_a.field13867_b)
		{
			field13850_A = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type1405_a.field13868_C)
		{
			field13851_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1405_a.field13869_c)
		{
			field13853_B = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1405_a.field13864_A)
		{
			value = VariantUtils.CreateFrom<bool>(ShowsOutcome);
			return true;
		}
		if (name == Type1405_a.field13865_a)
		{
			value = VariantUtils.CreateFrom<string>(Said);
			return true;
		}
		if (name == Type1405_a.field13866_B)
		{
			value = VariantUtils.CreateFrom(in field13849_A);
			return true;
		}
		if (name == Type1405_a.field13867_b)
		{
			value = VariantUtils.CreateFrom(in field13850_A);
			return true;
		}
		if (name == Type1405_a.field13868_C)
		{
			value = VariantUtils.CreateFrom(in field13851_A);
			return true;
		}
		if (name == Type1405_a.field13869_c)
		{
			value = VariantUtils.CreateFrom(in field13853_B);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type1405_a.field13866_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1405_a.field13867_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1405_a.field13868_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1405_a.field13864_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1405_a.field13869_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1405_a.field13865_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1405_a.field13864_A, Variant.From<bool>(ShowsOutcome));
		P_0.AddProperty(Type1405_a.field13865_a, Variant.From<string>(Said));
		P_0.AddProperty(Type1405_a.field13866_B, Variant.From(in field13849_A));
		P_0.AddProperty(Type1405_a.field13867_b, Variant.From(in field13850_A));
		P_0.AddProperty(Type1405_a.field13868_C, Variant.From(in field13851_A));
		P_0.AddProperty(Type1405_a.field13869_c, Variant.From(in field13853_B));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1405_a.field13864_A, out var value))
		{
			ShowsOutcome = value.As<bool>();
		}
		if (P_0.TryGetProperty(Type1405_a.field13865_a, out var value2))
		{
			Said = value2.As<string>();
		}
		if (P_0.TryGetProperty(Type1405_a.field13866_B, out var value3))
		{
			field13849_A = value3.As<VBoxContainer>();
		}
		if (P_0.TryGetProperty(Type1405_a.field13867_b, out var value4))
		{
			field13850_A = value4.As<Control>();
		}
		if (P_0.TryGetProperty(Type1405_a.field13868_C, out var value5))
		{
			field13851_A = value5.As<bool>();
		}
		if (P_0.TryGetProperty(Type1405_a.field13869_c, out var value6))
		{
			field13853_B = value6.As<bool>();
		}
	}
}
