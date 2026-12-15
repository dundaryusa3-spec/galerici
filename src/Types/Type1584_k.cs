using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_c;

namespace Recovered_L;

public class Type1584_k : Control, Type1445_s
{
	public class Type1585_A : MethodName
	{
		public static readonly StringName field14673_A = "_HasPoint";

		public static readonly StringName field14674_a = "_Ready";

		public static readonly StringName field14675_B = "SetSub";

		public static readonly StringName field14676_b = "_GuiInput";

		public static readonly StringName field14677_C = "Press";

		public static readonly StringName field14678_c = "_Process";

		public static readonly StringName field14679_D = "_Draw";
	}

	public class Type1586_a : PropertyName
	{
		public static readonly StringName field14680_A = "Focused";

		public static readonly StringName field14681_a = "Text";

		public static readonly StringName field14682_B = "Sub";

		public static readonly StringName field14683_b = "Icon";

		public static readonly StringName field14684_C = "Tilt";

		public static readonly StringName field14685_c = "Disabled";

		public static readonly StringName field14686_D = "_focused";

		public static readonly StringName field14687_d = "_down";

		public static readonly StringName field14688_E = "_t";

		public static readonly StringName field14689_e = "_p";
	}

	public class Type1587_B : SignalName
	{
	}

	public const float field14660_A = 44f;

	public const float field14661_a = 470f;

	public string field14662_A = "";

	public string field14663_a;

	public Type1472_V.Kind field14664_A;

	public float field14665_B;

	public bool field14666_A;

	[CompilerGenerated]
	private Action field14667_A;

	[CompilerGenerated]
	private Action field14668_a;

	private bool field14669_a;

	private bool field14670_B;

	private float field14671_b;

	private float field14672_C;

	public bool Focused
	{
		get
		{
			return field14669_a;
		}
		set
		{
			field14669_a = value;
			SetProcess(enable: true);
		}
	}

	public override bool _HasPoint(Vector2 P_0)
	{
		return Type1419_p.Method14068_A(this, P_0);
	}

	[SpecialName]
	[CompilerGenerated]
	public void A(Action P_0)
	{
		Action action = field14667_A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field14667_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void a(Action P_0)
	{
		Action action = field14667_A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field14667_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void B(Action P_0)
	{
		Action action = field14668_a;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field14668_a, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void b(Action P_0)
	{
		Action action = field14668_a;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field14668_a, value, action2);
		}
		while ((object)action != action2);
	}

	public override void _Ready()
	{
		float y = (string.IsNullOrEmpty(field14663_a) ? 76 : 104);
		base.CustomMinimumSize = new Vector2(548f, y);
		base.Size = base.CustomMinimumSize;
		base.MouseFilter = MouseFilterEnum.Stop;
		base.MouseDefaultCursorShape = (CursorShape)(field14666_A ? 0 : 2);
		base.MouseEntered += delegate
		{
			if (!field14666_A)
			{
				field14668_a?.Invoke();
			}
		};
		base.MouseExited += delegate
		{
			field14670_B = false;
			SetProcess(enable: true);
		};
	}

	public void Method14931_A(string P_0)
	{
		field14663_a = P_0;
		QueueRedraw();
	}

	public override void _GuiInput(InputEvent P_0)
	{
		if (!field14666_A && P_0 is InputEventMouseButton inputEventMouseButton && inputEventMouseButton.ButtonIndex == MouseButton.Left)
		{
			if (inputEventMouseButton.Pressed)
			{
				field14670_B = true;
				SetProcess(enable: true);
			}
			else if (field14670_B)
			{
				field14670_B = false;
				SetProcess(enable: true);
				AcceptEvent();
				field14667_A?.Invoke();
			}
		}
	}

	public void Method14933_A()
	{
		if (!field14666_A)
		{
			field14672_C = 1f;
			SetProcess(enable: true);
			field14667_A?.Invoke();
		}
	}

	public override void _Process(double P_0)
	{
		float to = ((field14669_a && !field14666_A) ? 1f : 0f);
		float to2 = (field14670_B ? 1f : 0f);
		float num = Mathf.MoveToward(field14671_b, to, (float)P_0 * 7.5f);
		float num2 = Mathf.MoveToward(field14672_C, to2, (float)P_0 * 12f);
		bool num3 = !Mathf.IsEqualApprox(num, field14671_b) || !Mathf.IsEqualApprox(num2, field14672_C);
		field14671_b = num;
		field14672_C = num2;
		if (num3)
		{
			QueueRedraw();
		}
		else
		{
			SetProcess(enable: false);
		}
	}

	public override void _Draw()
	{
		float num = 470f;
		float y = base.Size.Y;
		float num2 = Type1078_Z.Method10154_a(field14671_b);
		float num3 = 1f - 0.035f * field14672_C;
		Vector2 position = new Vector2(44f + num * 0.5f + num2 * 20f, y * 0.5f);
		DrawSetTransform(position, Mathf.DegToRad(field14665_B * (1f - num2)), new Vector2(num3, num3));
		Rect2 rect = new Rect2((0f - num) * 0.5f, (0f - y) * 0.5f + 5f, num, y - 12f);
		for (int num4 = 3; num4 >= 1; num4--)
		{
			DrawRect(new Rect2(rect.Position + new Vector2(-num4, 2f + (float)num4 * 2.5f + num2 * 3f), rect.Size + new Vector2(num4 * 2, 0f)), new Color(0f, 0f, 0f, 0.085f));
		}
		Color color = (field14666_A ? new Color("#B8B09A") : Type1419_p.field13935_A.Lerp(Type1419_p.field13936_a, num2));
		Vector2[] array = new Vector2[5]
		{
			rect.Position,
			new Vector2(rect.End.X, rect.Position.Y),
			new Vector2(rect.End.X, rect.End.Y - 18f),
			new Vector2(rect.End.X - 18f, rect.End.Y),
			new Vector2(rect.Position.X, rect.End.Y)
		};
		DrawColoredPolygon(array, color);
		DrawRect(new Rect2(rect.Position, new Vector2(num, 5f)), new Color(1f, 1f, 1f, field14666_A ? 0.08f : 0.2f));
		DrawColoredPolygon(new Vector2[3]
		{
			new Vector2(rect.End.X, rect.End.Y - 18f),
			new Vector2(rect.End.X - 18f, rect.End.Y),
			new Vector2(rect.End.X - 18f, rect.End.Y - 18f)
		}, field14666_A ? new Color("#A39B85") : Type1419_p.field13937_B);
		DrawPolyline(new Vector2[6]
		{
			array[0],
			array[1],
			array[2],
			array[3],
			array[4],
			array[0]
		}, new Color(field14666_A ? new Color("#8F8873") : Type1419_p.field13938_b, 0.9f), 1.5f, antialiased: true);
		Vector2 vector = new Vector2(rect.Position.X + 12f, rect.Position.Y + 9f);
		Vector2 vector2 = Type1565_X.Method14828_A(Mathf.DegToRad(-38f));
		Color color2 = new Color(Type1419_p.field13942_d, field14666_A ? 0.55f : Type1419_p.field13942_d.A);
		DrawColoredPolygon(Type1565_X.Method14833_A(vector, vector2, -36f, 36f, 26f), color2);
		DrawColoredPolygon(Type1565_X.Method14833_A(vector, vector2, -36f, -30f, 26f), new Color(1f, 1f, 1f, 0.16f));
		DrawColoredPolygon(Type1565_X.Method14833_A(vector, vector2, 30f, 36f, 26f), new Color(0f, 0f, 0f, 0.06f));
		Font fontHeavy = Type1419_p.FontHeavy;
		bool num5 = !string.IsNullOrEmpty(field14663_a);
		float num6 = rect.Position.X + 62f;
		float num7 = (num5 ? (rect.Position.Y + 34f) : (rect.GetCenter().Y + 1f));
		float num8 = Type1565_X.Method14839_A(fontHeavy, field14662_A, 40);
		if (num2 > 0.02f)
		{
			Rect2 rect2 = new Rect2(num6 - 10f, num7 + 1f, (num8 + 22f) * num2, 21f);
			Type1565_X.Method14832_A(this, rect2, 4f, new Color(Type1419_p.field13943_E, 0.95f));
		}
		Type1565_X.Method14837_A(this, fontHeavy, field14662_A, new Vector2(num6, num7), 40, field14666_A ? new Color("#7A735F") : Type1419_p.field13939_C);
		if (num5)
		{
			Type1565_X.Method14837_A(this, Type1419_p.FontBold, field14663_a, new Vector2(num6 + 1f, rect.Position.Y + 71f), 22, field14666_A ? new Color("#7A735F") : Type1419_p.field13940_c);
		}
		Type1472_V.Kind kind = (field14666_A ? Type1472_V.Kind.Lock : field14664_A);
		if (kind != Type1472_V.Kind.None)
		{
			Vector2 vector3 = new Vector2(rect.End.X - 48f, rect.GetCenter().Y - 1f);
			Color color3 = (field14666_A ? new Color("#857E69") : Type1419_p.field13941_D.Lerp(Type1419_p.field13939_C, num2));
			Type1472_V.Method14352_A(this, kind, new Rect2(vector3 - new Vector2(32f, 32f) * 0.5f, new Vector2(32f, 32f)), color3);
		}
		if (num2 > 0.02f)
		{
			Vector2 vector4 = new Vector2(rect.Position.X - 30f + (1f - num2) * -14f, rect.GetCenter().Y);
			DrawCircle(vector4 + new Vector2(0f, 3f), 17f, new Color(0f, 0f, 0f, 0.25f * num2), filled: true, -1f, antialiased: true);
			DrawCircle(vector4, 17f, new Color(Type1419_p.field13943_E, num2), filled: true, -1f, antialiased: true);
			DrawColoredPolygon(new Vector2[3]
			{
				vector4 + new Vector2(-5f, -8f),
				vector4 + new Vector2(8f, 0f),
				vector4 + new Vector2(-5f, 8f)
			}, new Color(Type1419_p.field13939_C, num2));
		}
		DrawSetTransform(Vector2.Zero, 0f, Vector2.One);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(7)
		{
			new MethodInfo(Type1585_A.field14673_A, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "point", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1585_A.field14674_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1585_A.field14675_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "sub", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1585_A.field14676_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null),
			new MethodInfo(Type1585_A.field14677_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1585_A.field14678_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1585_A.field14679_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1585_A.field14673_A && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(_HasPoint(VariantUtils.ConvertTo<Vector2>(in P_1[0])));
			return true;
		}
		if (method == Type1585_A.field14674_a && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1585_A.field14675_B && P_1.Count == 1)
		{
			Method14931_A(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1585_A.field14676_b && P_1.Count == 1)
		{
			_GuiInput(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1585_A.field14677_C && P_1.Count == 0)
		{
			Method14933_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1585_A.field14678_c && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1585_A.field14679_D && P_1.Count == 0)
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
		if (method == Type1585_A.field14673_A)
		{
			return true;
		}
		if (method == Type1585_A.field14674_a)
		{
			return true;
		}
		if (method == Type1585_A.field14675_B)
		{
			return true;
		}
		if (method == Type1585_A.field14676_b)
		{
			return true;
		}
		if (method == Type1585_A.field14677_C)
		{
			return true;
		}
		if (method == Type1585_A.field14678_c)
		{
			return true;
		}
		if (method == Type1585_A.field14679_D)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1586_a.field14680_A)
		{
			Focused = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1586_a.field14681_a)
		{
			field14662_A = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type1586_a.field14682_B)
		{
			field14663_a = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type1586_a.field14683_b)
		{
			field14664_A = VariantUtils.ConvertTo<Type1472_V.Kind>(in value);
			return true;
		}
		if (name == Type1586_a.field14684_C)
		{
			field14665_B = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1586_a.field14685_c)
		{
			field14666_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1586_a.field14686_D)
		{
			field14669_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1586_a.field14687_d)
		{
			field14670_B = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1586_a.field14688_E)
		{
			field14671_b = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1586_a.field14689_e)
		{
			field14672_C = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1586_a.field14680_A)
		{
			value = VariantUtils.CreateFrom<bool>(Focused);
			return true;
		}
		if (name == Type1586_a.field14681_a)
		{
			value = VariantUtils.CreateFrom(in field14662_A);
			return true;
		}
		if (name == Type1586_a.field14682_B)
		{
			value = VariantUtils.CreateFrom(in field14663_a);
			return true;
		}
		if (name == Type1586_a.field14683_b)
		{
			value = VariantUtils.CreateFrom(in field14664_A);
			return true;
		}
		if (name == Type1586_a.field14684_C)
		{
			value = VariantUtils.CreateFrom(in field14665_B);
			return true;
		}
		if (name == Type1586_a.field14685_c)
		{
			value = VariantUtils.CreateFrom(in field14666_A);
			return true;
		}
		if (name == Type1586_a.field14686_D)
		{
			value = VariantUtils.CreateFrom(in field14669_a);
			return true;
		}
		if (name == Type1586_a.field14687_d)
		{
			value = VariantUtils.CreateFrom(in field14670_B);
			return true;
		}
		if (name == Type1586_a.field14688_E)
		{
			value = VariantUtils.CreateFrom(in field14671_b);
			return true;
		}
		if (name == Type1586_a.field14689_e)
		{
			value = VariantUtils.CreateFrom(in field14672_C);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.String, Type1586_a.field14681_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1586_a.field14682_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1586_a.field14683_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1586_a.field14684_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1586_a.field14685_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1586_a.field14686_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1586_a.field14687_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1586_a.field14688_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1586_a.field14689_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1586_a.field14680_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1586_a.field14680_A, Variant.From<bool>(Focused));
		P_0.AddProperty(Type1586_a.field14681_a, Variant.From(in field14662_A));
		P_0.AddProperty(Type1586_a.field14682_B, Variant.From(in field14663_a));
		P_0.AddProperty(Type1586_a.field14683_b, Variant.From(in field14664_A));
		P_0.AddProperty(Type1586_a.field14684_C, Variant.From(in field14665_B));
		P_0.AddProperty(Type1586_a.field14685_c, Variant.From(in field14666_A));
		P_0.AddProperty(Type1586_a.field14686_D, Variant.From(in field14669_a));
		P_0.AddProperty(Type1586_a.field14687_d, Variant.From(in field14670_B));
		P_0.AddProperty(Type1586_a.field14688_E, Variant.From(in field14671_b));
		P_0.AddProperty(Type1586_a.field14689_e, Variant.From(in field14672_C));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1586_a.field14680_A, out var value))
		{
			Focused = value.As<bool>();
		}
		if (P_0.TryGetProperty(Type1586_a.field14681_a, out var value2))
		{
			field14662_A = value2.As<string>();
		}
		if (P_0.TryGetProperty(Type1586_a.field14682_B, out var value3))
		{
			field14663_a = value3.As<string>();
		}
		if (P_0.TryGetProperty(Type1586_a.field14683_b, out var value4))
		{
			field14664_A = value4.As<Type1472_V.Kind>();
		}
		if (P_0.TryGetProperty(Type1586_a.field14684_C, out var value5))
		{
			field14665_B = value5.As<float>();
		}
		if (P_0.TryGetProperty(Type1586_a.field14685_c, out var value6))
		{
			field14666_A = value6.As<bool>();
		}
		if (P_0.TryGetProperty(Type1586_a.field14686_D, out var value7))
		{
			field14669_a = value7.As<bool>();
		}
		if (P_0.TryGetProperty(Type1586_a.field14687_d, out var value8))
		{
			field14670_B = value8.As<bool>();
		}
		if (P_0.TryGetProperty(Type1586_a.field14688_E, out var value9))
		{
			field14671_b = value9.As<float>();
		}
		if (P_0.TryGetProperty(Type1586_a.field14689_e, out var value10))
		{
			field14672_C = value10.As<float>();
		}
	}

	[CompilerGenerated]
	private void Method14945_a()
	{
		if (!field14666_A)
		{
			field14668_a?.Invoke();
		}
	}

	[CompilerGenerated]
	private void Method14946_B()
	{
		field14670_B = false;
		SetProcess(enable: true);
	}
}
