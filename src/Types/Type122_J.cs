using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_C;
using Recovered_a;
using Recovered_b;
using Recovered_c;
using ServisJaya;

namespace Recovered_A;

public class Type122_J : Control
{
	public class Type123_A : MethodName
	{
		public static readonly StringName field1370_A = "SetNote";

		public static readonly StringName field1371_a = "_Ready";

		public static readonly StringName field1372_B = "StyleBuy";

		public static readonly StringName field1373_b = "Refresh";

		public static readonly StringName field1374_C = "SetWanted";

		public static readonly StringName field1375_c = "SetGrabbed";

		public static readonly StringName field1376_D = "Buy";

		public static readonly StringName field1377_d = "_Process";

		public static readonly StringName field1378_E = "_GuiInput";

		public static readonly StringName field1379_e = "_Draw";
	}

	public class Type124_a : PropertyName
	{
		public static readonly StringName field1380_A = "PartId";

		public static readonly StringName field1381_a = "IconPart";

		public static readonly StringName field1382_B = "Old";

		public static readonly StringName field1383_b = "_drawer";

		public static readonly StringName field1384_C = "_iconTex";

		public static readonly StringName field1385_c = "_name";

		public static readonly StringName field1386_D = "_count";

		public static readonly StringName field1387_d = "_buy";

		public static readonly StringName field1388_E = "_hover";

		public static readonly StringName field1389_e = "_wanted";

		public static readonly StringName field1390_F = "_grabbed";

		public static readonly StringName field1391_f = "_pulse";

		public static readonly StringName field1392_G = "_note";

		public static readonly StringName field1393_g = "_noteGood";
	}

	public class Type125_B : SignalName
	{
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct Type127_C
	{
		public Color field1396_A;
	}

	[CompilerGenerated]
	private readonly string field1354_A;

	private readonly Type116_i field1355_A;

	private Texture2D field1356_A;

	private Label field1357_A;

	private Label field1358_a;

	private Button field1359_A;

	private bool field1360_A;

	private bool field1361_a;

	private bool field1362_B;

	private float field1363_A;

	public const float field1364_a = 150f;

	public const float field1365_B = 164f;

	[CompilerGenerated]
	private readonly string field1366_a;

	public static readonly Color field1367_A = new Color(0.86f, 0.7f, 0.48f);

	private string field1368_B;

	private bool field1369_b;

	public string PartId
	{
		[CompilerGenerated]
		get
		{
			return field1354_A;
		}
	}

	public string IconPart
	{
		[CompilerGenerated]
		get
		{
			return field1366_a;
		}
	}

	public bool Old => Type116_i.Method1044_a(PartId);

	public Type122_J()
	{
	}

	public Type122_J(Type116_i P_0, string P_1, string P_2 = null)
	{
		field1355_A = P_0;
		field1354_A = P_1;
		field1366_a = P_2 ?? P_1;
	}

	public void Method1091_A(string P_0, bool P_1)
	{
		field1368_B = (string.IsNullOrEmpty(P_0) ? null : P_0);
		field1369_b = P_1;
		QueueRedraw();
	}

	public override void _Ready()
	{
		base.CustomMinimumSize = new Vector2(150f, 164f);
		base.MouseFilter = MouseFilterEnum.Stop;
		base.MouseDefaultCursorShape = CursorShape.PointingHand;
		Type1091_D type1091_D = Type1082_a.Method10206_b(PartId);
		field1356_A = Type108_h.Method982_A(Type1082_a.Method10211_E(IconPart));
		base.TextureFilter = TextureFilterEnum.LinearWithMipmaps;
		string text = (Old ? Type870_c.Method6855_b(Type1161_t.Method11171_B(PartId.Substring(PartId.IndexOf(':') + 1))) : ((type1091_D != null) ? Type870_c.Method6861_a("laci", type1091_D.Name) : (PartId ?? "")));
		int num = 20;
		while (num > 15 && Type1419_p.FontBold.GetStringSize(text, HorizontalAlignment.Left, -1f, num, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal).X > 140f)
		{
			num--;
		}
		field1357_A = Type1419_p.Method14071_A(text, num, Type1419_p.field13939_C, true, HorizontalAlignment.Center);
		field1357_A.Position = new Vector2(0f, 94f);
		field1357_A.Size = new Vector2(150f, 26f);
		AddChild(field1357_A, forceReadableName: false, InternalMode.Disabled);
		field1358_a = Type1419_p.Method14071_A("", 20, Type1419_p.field13940_c, false, HorizontalAlignment.Center);
		field1358_a.Position = new Vector2(0f, 122f);
		field1358_a.Size = new Vector2(150f, 26f);
		AddChild(field1358_a, forceReadableName: false, InternalMode.Disabled);
		field1359_A = new Button
		{
			FocusMode = FocusModeEnum.None,
			MouseDefaultCursorShape = CursorShape.PointingHand,
			Visible = false
		};
		field1359_A.Position = new Vector2(5f, 120f);
		field1359_A.Size = new Vector2(140f, 38f);
		field1359_A.TooltipText = Type870_c.Method6859_A("Kurir kilat: harga +25% dan ongkos antar {0}", Type1077_y.Method10139_A(5000L));
		field1359_A.Pressed += Method1097_B;
		field1359_A.MouseEntered += delegate
		{
			Type841_x.Audio?.Method561_A("ui_hover", -14f);
		};
		AddChild(field1359_A, forceReadableName: false, InternalMode.Disabled);
		base.MouseEntered += delegate
		{
			field1360_A = true;
			QueueRedraw();
			if (!field1362_B)
			{
				Type841_x.Audio?.Method561_A("ui_hover", -14f);
			}
		};
		base.MouseExited += delegate
		{
			field1360_A = false;
			QueueRedraw();
		};
		Method1094_a();
	}

	private void Method1093_A()
	{
		int num;
		if (field1361_a)
		{
			Type1218_G sim = Type841_x.Sim;
			if (sim == null || sim.BuyHints)
			{
				num = 1;
				goto IL_0020;
			}
		}
		num = 0;
		goto IL_0020;
		IL_0020:
		Color color;
		Type127_C type127_C = default(Type127_C);
		Color color2;
		(color, type127_C.field1396_A, color2) = Type1419_p.Method14063_A((BtnStyle)num);
		field1359_A.AddThemeStyleboxOverride("normal", Method1112_A(color, 0, ref type127_C));
		field1359_A.AddThemeStyleboxOverride("hover", Method1112_A(color.Lightened(0.12f), 0, ref type127_C));
		field1359_A.AddThemeStyleboxOverride("pressed", Method1112_A(color.Darkened(0.08f), 1, ref type127_C));
		field1359_A.AddThemeStyleboxOverride("focus", new StyleBoxEmpty());
		string[] array = new string[5] { "font_color", "font_hover_color", "font_pressed_color", "font_focus_color", "font_hover_pressed_color" };
		foreach (string text in array)
		{
			field1359_A.AddThemeColorOverride(text, color2);
		}
		field1359_A.AddThemeFontOverride("font", Type1419_p.FontBold);
		field1359_A.AddThemeFontSizeOverride("font_size", 17);
	}

	public void Method1094_a()
	{
		if (field1358_a != null)
		{
			int num = Type116_i.Method1046_b(PartId);
			bool flag = num <= 0;
			field1358_a.Visible = !flag;
			field1358_a.Text = $"({num}x)";
			field1359_A.Visible = flag && !Old;
			if (field1359_A.Visible)
			{
				field1359_A.Text = Type870_c.Method6859_A("Beli {0}", Type1077_y.Method10139_A(Type841_x.Sim?.Method12245_A(PartId, true) ?? 0));
				Method1093_A();
			}
			base.MouseDefaultCursorShape = (CursorShape)(flag ? 0 : 2);
			QueueRedraw();
		}
	}

	public void Method1095_A(bool P_0)
	{
		if (field1361_a != P_0)
		{
			field1361_a = P_0;
			Method1094_a();
		}
	}

	public void Method1096_a(bool P_0)
	{
		field1362_B = P_0;
		Method1094_a();
	}

	private void Method1097_B()
	{
		if (Type841_x.Sim != null)
		{
			if (Type841_x.Sim.Method12246_A(PartId, 1, true))
			{
				Type814_X.Method6302_A(Type870_c.Method6859_A("{0} diantar kurir kilat", Type870_c.Method6855_b(Type1082_a.Method10206_b(PartId)?.Name)), ToastKind.Money);
			}
			else
			{
				Type1419_p.Method14090_a(this, 6f, 0.25f);
			}
		}
	}

	public override void _Process(double P_0)
	{
		if (field1361_a)
		{
			field1363_A += (float)P_0 * 5f;
			QueueRedraw();
		}
	}

	public override void _GuiInput(InputEvent P_0)
	{
		if (field1355_A != null && P_0 is InputEventMouseButton inputEventMouseButton && inputEventMouseButton.ButtonIndex == MouseButton.Left && inputEventMouseButton.Pressed)
		{
			AcceptEvent();
			field1355_A.Method1059_A(PartId, inputEventMouseButton.GlobalPosition, true);
		}
	}

	public override void _Draw()
	{
		Rect2 rect = new Rect2(Vector2.Zero, base.Size);
		int num = Type116_i.Method1046_b(PartId);
		Color color = ((field1360_A && num > 0) ? Type1419_p.field13956_k : Type1419_p.field13936_a);
		Color value = Type1419_p.field13938_b;
		int num2 = 2;
		if (field1361_a)
		{
			float num3 = 0.5f + 0.5f * Mathf.Sin(field1363_A);
			value = Type1419_p.field13944_e.Lerp(Type1419_p.field13943_E, num3);
			num2 = 4;
			DrawStyleBox(Type1419_p.Method14062_A(new Color(Type1419_p.field13943_E, 0.2f + 0.25f * num3)), rect.Grow(4f + 2f * num3));
		}
		else if (field1360_A && num > 0)
		{
			value = Type1419_p.field13944_e;
			num2 = 3;
		}
		DrawStyleBox(Type1419_p.Method14062_A(color, 10, num2, value), rect);
		if (field1356_A != null)
		{
			Rect2 rect2 = ((field1368_B != null) ? new Rect2(22f, 28f, base.Size.X - 44f, 64f) : new Rect2(22f, 9f, base.Size.X - 44f, 82f));
			Vector2 size = field1356_A.GetSize();
			float num4 = Mathf.Min(rect2.Size.X / Mathf.Max(1f, size.X), rect2.Size.Y / Mathf.Max(1f, size.Y));
			Vector2 vector = size * num4 * ((field1360_A && num > 0 && !field1362_B) ? 1.06f : 1f);
			Color c = (Old ? field1367_A : Colors.White);
			DrawTextureRect(field1356_A, new Rect2(rect2.GetCenter() - vector / 2f, vector), tile: false, new Color(c, (num <= 0) ? 0.3f : (field1362_B ? 0.35f : 1f)));
		}
		if (field1368_B != null)
		{
			Rect2 rect3 = new Rect2(6f, 5f, base.Size.X - 12f, 22f);
			DrawStyleBox(Type1419_p.Method14062_A(field1369_b ? Type1419_p.field13946_f : Type1419_p.field13948_g, 7), rect3);
			int num5 = 16;
			while (num5 > 12 && Type1419_p.FontBold.GetStringSize(field1368_B, HorizontalAlignment.Left, -1f, num5, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal).X > rect3.Size.X - 8f)
			{
				num5--;
			}
			Type1419_p.Method14093_A(this, Type1419_p.FontBold, field1368_B, rect3.GetCenter(), num5, Type1419_p.field13955_K);
		}
		if (num <= 0)
		{
			Vector2 position = new Vector2(base.Size.X / 2f, 50f);
			DrawSetTransform(position, Mathf.DegToRad(-9f), Vector2.One);
			DrawStyleBox(Type1419_p.Method14062_A(Type1419_p.field13947_G, 6, 2, Type1419_p.field13948_g), new Rect2(-46f, -16f, 92f, 32f));
			Type1419_p.Method14093_A(this, Type1419_p.FontHeavy, Type870_c.Method6855_b("HABIS"), Vector2.Zero, 22, Type1419_p.field13955_K);
			DrawSetTransform(Vector2.Zero, 0f, Vector2.One);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(10)
		{
			new MethodInfo(Type123_A.field1370_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "note", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "good", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type123_A.field1371_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type123_A.field1372_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type123_A.field1373_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type123_A.field1374_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "wanted", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type123_A.field1375_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "grabbed", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type123_A.field1376_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type123_A.field1377_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type123_A.field1378_E, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type123_A.field1379_e, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type123_A.field1370_A && P_1.Count == 2)
		{
			Method1091_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type123_A.field1371_a && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type123_A.field1372_B && P_1.Count == 0)
		{
			Method1093_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type123_A.field1373_b && P_1.Count == 0)
		{
			Method1094_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type123_A.field1374_C && P_1.Count == 1)
		{
			Method1095_A(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type123_A.field1375_c && P_1.Count == 1)
		{
			Method1096_a(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type123_A.field1376_D && P_1.Count == 0)
		{
			Method1097_B();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type123_A.field1377_d && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type123_A.field1378_E && P_1.Count == 1)
		{
			_GuiInput(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type123_A.field1379_e && P_1.Count == 0)
		{
			_Draw();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type123_A.field1370_A)
		{
			return true;
		}
		if (method == Type123_A.field1371_a)
		{
			return true;
		}
		if (method == Type123_A.field1372_B)
		{
			return true;
		}
		if (method == Type123_A.field1373_b)
		{
			return true;
		}
		if (method == Type123_A.field1374_C)
		{
			return true;
		}
		if (method == Type123_A.field1375_c)
		{
			return true;
		}
		if (method == Type123_A.field1376_D)
		{
			return true;
		}
		if (method == Type123_A.field1377_d)
		{
			return true;
		}
		if (method == Type123_A.field1378_E)
		{
			return true;
		}
		if (method == Type123_A.field1379_e)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type124_a.field1384_C)
		{
			field1356_A = VariantUtils.ConvertTo<Texture2D>(in value);
			return true;
		}
		if (name == Type124_a.field1385_c)
		{
			field1357_A = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type124_a.field1386_D)
		{
			field1358_a = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type124_a.field1387_d)
		{
			field1359_A = VariantUtils.ConvertTo<Button>(in value);
			return true;
		}
		if (name == Type124_a.field1388_E)
		{
			field1360_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type124_a.field1389_e)
		{
			field1361_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type124_a.field1390_F)
		{
			field1362_B = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type124_a.field1391_f)
		{
			field1363_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type124_a.field1392_G)
		{
			field1368_B = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type124_a.field1393_g)
		{
			field1369_b = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		string from;
		if (name == Type124_a.field1380_A)
		{
			from = PartId;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type124_a.field1381_a)
		{
			from = IconPart;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type124_a.field1382_B)
		{
			value = VariantUtils.CreateFrom<bool>(Old);
			return true;
		}
		if (name == Type124_a.field1383_b)
		{
			value = VariantUtils.CreateFrom(in field1355_A);
			return true;
		}
		if (name == Type124_a.field1384_C)
		{
			value = VariantUtils.CreateFrom(in field1356_A);
			return true;
		}
		if (name == Type124_a.field1385_c)
		{
			value = VariantUtils.CreateFrom(in field1357_A);
			return true;
		}
		if (name == Type124_a.field1386_D)
		{
			value = VariantUtils.CreateFrom(in field1358_a);
			return true;
		}
		if (name == Type124_a.field1387_d)
		{
			value = VariantUtils.CreateFrom(in field1359_A);
			return true;
		}
		if (name == Type124_a.field1388_E)
		{
			value = VariantUtils.CreateFrom(in field1360_A);
			return true;
		}
		if (name == Type124_a.field1389_e)
		{
			value = VariantUtils.CreateFrom(in field1361_a);
			return true;
		}
		if (name == Type124_a.field1390_F)
		{
			value = VariantUtils.CreateFrom(in field1362_B);
			return true;
		}
		if (name == Type124_a.field1391_f)
		{
			value = VariantUtils.CreateFrom(in field1363_A);
			return true;
		}
		if (name == Type124_a.field1392_G)
		{
			value = VariantUtils.CreateFrom(in field1368_B);
			return true;
		}
		if (name == Type124_a.field1393_g)
		{
			value = VariantUtils.CreateFrom(in field1369_b);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.String, Type124_a.field1380_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type124_a.field1383_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type124_a.field1384_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type124_a.field1385_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type124_a.field1386_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type124_a.field1387_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type124_a.field1388_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type124_a.field1389_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type124_a.field1390_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type124_a.field1391_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type124_a.field1381_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type124_a.field1382_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type124_a.field1392_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type124_a.field1393_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type124_a.field1384_C, Variant.From(in field1356_A));
		P_0.AddProperty(Type124_a.field1385_c, Variant.From(in field1357_A));
		P_0.AddProperty(Type124_a.field1386_D, Variant.From(in field1358_a));
		P_0.AddProperty(Type124_a.field1387_d, Variant.From(in field1359_A));
		P_0.AddProperty(Type124_a.field1388_E, Variant.From(in field1360_A));
		P_0.AddProperty(Type124_a.field1389_e, Variant.From(in field1361_a));
		P_0.AddProperty(Type124_a.field1390_F, Variant.From(in field1362_B));
		P_0.AddProperty(Type124_a.field1391_f, Variant.From(in field1363_A));
		P_0.AddProperty(Type124_a.field1392_G, Variant.From(in field1368_B));
		P_0.AddProperty(Type124_a.field1393_g, Variant.From(in field1369_b));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type124_a.field1384_C, out var value))
		{
			field1356_A = value.As<Texture2D>();
		}
		if (P_0.TryGetProperty(Type124_a.field1385_c, out var value2))
		{
			field1357_A = value2.As<Label>();
		}
		if (P_0.TryGetProperty(Type124_a.field1386_D, out var value3))
		{
			field1358_a = value3.As<Label>();
		}
		if (P_0.TryGetProperty(Type124_a.field1387_d, out var value4))
		{
			field1359_A = value4.As<Button>();
		}
		if (P_0.TryGetProperty(Type124_a.field1388_E, out var value5))
		{
			field1360_A = value5.As<bool>();
		}
		if (P_0.TryGetProperty(Type124_a.field1389_e, out var value6))
		{
			field1361_a = value6.As<bool>();
		}
		if (P_0.TryGetProperty(Type124_a.field1390_F, out var value7))
		{
			field1362_B = value7.As<bool>();
		}
		if (P_0.TryGetProperty(Type124_a.field1391_f, out var value8))
		{
			field1363_A = value8.As<float>();
		}
		if (P_0.TryGetProperty(Type124_a.field1392_G, out var value9))
		{
			field1368_B = value9.As<string>();
		}
		if (P_0.TryGetProperty(Type124_a.field1393_g, out var value10))
		{
			field1369_b = value10.As<bool>();
		}
	}

	[CompilerGenerated]
	private void Method1110_b()
	{
		field1360_A = true;
		QueueRedraw();
		if (!field1362_B)
		{
			Type841_x.Audio?.Method561_A("ui_hover", -14f);
		}
	}

	[CompilerGenerated]
	private void Method1111_C()
	{
		field1360_A = false;
		QueueRedraw();
	}

	[CompilerGenerated]
	private static StyleBoxFlat Method1112_A(Color P_0, int P_1, ref Type127_C P_2)
	{
		StyleBoxFlat styleBoxFlat = Type1419_p.Method14070_A(P_0, P_2.field1396_A, P_1);
		styleBoxFlat.SetCornerRadiusAll(9);
		float contentMarginLeft = (styleBoxFlat.ContentMarginRight = 6f);
		styleBoxFlat.ContentMarginLeft = contentMarginLeft;
		styleBoxFlat.ContentMarginTop = ((P_1 == 1) ? 6 : 3);
		styleBoxFlat.ContentMarginBottom = ((P_1 == 1) ? 3 : 6);
		styleBoxFlat.BorderWidthBottom = ((P_1 == 1) ? 1 : 4);
		styleBoxFlat.BorderWidthTop = ((P_1 == 1) ? 3 : 0);
		styleBoxFlat.ShadowSize = 0;
		return styleBoxFlat;
	}
}
