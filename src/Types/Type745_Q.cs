using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_c;

namespace Recovered_a;

public class Type745_Q : Control
{
	public class Type746_A : MethodName
	{
		public static readonly StringName field7122_A = "_Ready";

		public static readonly StringName field7123_a = "Land";

		public static readonly StringName field7124_B = "_Draw";
	}

	public class Type747_a : PropertyName
	{
		public static readonly StringName field7125_A = "Text";

		public static readonly StringName field7126_a = "Ink";

		public static readonly StringName field7127_B = "_landed";
	}

	public class Type748_B : SignalName
	{
	}

	public string field7119_A = "";

	public Color field7120_A = Type1419_p.field13946_f;

	private bool field7121_A;

	public override void _Ready()
	{
		base.MouseFilter = MouseFilterEnum.Ignore;
		float x = Mathf.Max(190f, Type1419_p.FontHeavy.GetStringSize(field7119_A, HorizontalAlignment.Left, -1f, 40, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal).X + 44f);
		base.CustomMinimumSize = new Vector2(x, 86f);
		base.Modulate = new Color(1f, 1f, 1f, 0f);
	}

	public void Method5751_A()
	{
		if (!field7121_A && IsInsideTree())
		{
			field7121_A = true;
			base.PivotOffset = base.Size / 2f;
			base.Scale = new Vector2(2.2f, 2.2f);
			base.RotationDegrees = -16f;
			Tween tween = CreateTween().SetParallel();
			tween.TweenProperty(this, "scale", Vector2.One, 0.1599999964237213).SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.In);
			tween.TweenProperty(this, "rotation_degrees", -7f, 0.1599999964237213);
			tween.TweenProperty(this, "modulate:a", 1f, 0.10000000149011612);
		}
	}

	public override void _Draw()
	{
		Rect2 rect = new Rect2(4f, 6f, base.Size.X - 8f, base.Size.Y - 12f);
		DrawStyleBox(Type1419_p.Method14062_A(new Color(field7120_A, 0.08f), 12, 5, field7120_A), rect);
		DrawStyleBox(Type1419_p.Method14062_A(new Color(0f, 0f, 0f, 0f), 8, 2, new Color(field7120_A, 0.7f)), rect.Grow(-8f));
		Type1419_p.Method14093_A(this, Type1419_p.FontHeavy, field7119_A, base.Size / 2f, 40, field7120_A);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(Type746_A.field7122_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type746_A.field7123_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type746_A.field7124_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type746_A.field7122_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type746_A.field7123_a && P_1.Count == 0)
		{
			Method5751_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type746_A.field7124_B && P_1.Count == 0)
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
		if (method == Type746_A.field7122_A)
		{
			return true;
		}
		if (method == Type746_A.field7123_a)
		{
			return true;
		}
		if (method == Type746_A.field7124_B)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type747_a.field7125_A)
		{
			field7119_A = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type747_a.field7126_a)
		{
			field7120_A = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == Type747_a.field7127_B)
		{
			field7121_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type747_a.field7125_A)
		{
			value = VariantUtils.CreateFrom(in field7119_A);
			return true;
		}
		if (name == Type747_a.field7126_a)
		{
			value = VariantUtils.CreateFrom(in field7120_A);
			return true;
		}
		if (name == Type747_a.field7127_B)
		{
			value = VariantUtils.CreateFrom(in field7121_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.String, Type747_a.field7125_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Color, Type747_a.field7126_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type747_a.field7127_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type747_a.field7125_A, Variant.From(in field7119_A));
		P_0.AddProperty(Type747_a.field7126_a, Variant.From(in field7120_A));
		P_0.AddProperty(Type747_a.field7127_B, Variant.From(in field7121_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type747_a.field7125_A, out var value))
		{
			field7119_A = value.As<string>();
		}
		if (P_0.TryGetProperty(Type747_a.field7126_a, out var value2))
		{
			field7120_A = value2.As<Color>();
		}
		if (P_0.TryGetProperty(Type747_a.field7127_B, out var value3))
		{
			field7121_A = value3.As<bool>();
		}
	}
}
