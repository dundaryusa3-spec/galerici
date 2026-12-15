using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_c;

namespace Recovered_a;

public class Type431_c : Control
{
	public class Type432_A : MethodName
	{
		public static readonly StringName field3549_A = "_Ready";

		public static readonly StringName field3550_a = "_Process";

		public static readonly StringName field3551_B = "_Draw";
	}

	public class Type433_a : PropertyName
	{
		public static readonly StringName field3552_A = "Text";

		public static readonly StringName field3553_a = "_t";
	}

	public class Type434_B : SignalName
	{
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct Type435_b
	{
		public Vector2 field3554_A;
	}

	public const float field3546_A = 58f;

	public string field3547_A;

	private float field3548_a;

	public override void _Ready()
	{
		base.Name = "PcArrow";
		base.MouseFilter = MouseFilterEnum.Ignore;
		Vector2 customMinimumSize = (base.Size = new Vector2(64f, 64f));
		base.CustomMinimumSize = customMinimumSize;
		if (!string.IsNullOrEmpty(field3547_A))
		{
			Label label = Type1419_p.Method14072_A(field3547_A, 20, Type1419_p.field13943_E, true, 7);
			label.MouseFilter = MouseFilterEnum.Ignore;
			label.HorizontalAlignment = HorizontalAlignment.Center;
			label.SetAnchorsAndOffsetsPreset(LayoutPreset.CenterTop, LayoutPresetMode.Minsize);
			label.GrowHorizontal = GrowDirection.Both;
			label.Position = new Vector2(label.Position.X, -24f);
			AddChild(label, forceReadableName: false, InternalMode.Disabled);
		}
	}

	public override void _Process(double P_0)
	{
		field3548_a += (float)P_0;
		QueueRedraw();
	}

	public override void _Draw()
	{
		float y = 7f * Mathf.Sin(field3548_a * 6f);
		Type435_b type435_b = default(Type435_b);
		type435_b.field3554_A = base.Size / 2f + new Vector2(0f, y);
		DrawColoredPolygon(Method3191_A(1.22f, ref type435_b), new Color("#1B2230"));
		DrawColoredPolygon(Method3191_A(1f, ref type435_b), Type1419_p.field13943_E);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(Type432_A.field3549_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type432_A.field3550_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type432_A.field3551_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type432_A.field3549_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type432_A.field3550_a && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type432_A.field3551_B && P_1.Count == 0)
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
		if (method == Type432_A.field3549_A)
		{
			return true;
		}
		if (method == Type432_A.field3550_a)
		{
			return true;
		}
		if (method == Type432_A.field3551_B)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type433_a.field3552_A)
		{
			field3547_A = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type433_a.field3553_a)
		{
			field3548_a = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type433_a.field3552_A)
		{
			value = VariantUtils.CreateFrom(in field3547_A);
			return true;
		}
		if (name == Type433_a.field3553_a)
		{
			value = VariantUtils.CreateFrom(in field3548_a);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.String, Type433_a.field3552_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type433_a.field3553_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type433_a.field3552_A, Variant.From(in field3547_A));
		P_0.AddProperty(Type433_a.field3553_a, Variant.From(in field3548_a));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type433_a.field3552_A, out var value))
		{
			field3547_A = value.As<string>();
		}
		if (P_0.TryGetProperty(Type433_a.field3553_a, out var value2))
		{
			field3548_a = value2.As<float>();
		}
	}

	[CompilerGenerated]
	private static Vector2[] Method3191_A(float P_0, ref Type435_b P_1)
	{
		return new Vector2[7]
		{
			P_1.field3554_A + new Vector2(-9f, -24f) * P_0,
			P_1.field3554_A + new Vector2(9f, -24f) * P_0,
			P_1.field3554_A + new Vector2(9f, 0f) * P_0,
			P_1.field3554_A + new Vector2(20f, 0f) * P_0,
			P_1.field3554_A + new Vector2(0f, 24f) * P_0,
			P_1.field3554_A + new Vector2(-20f, 0f) * P_0,
			P_1.field3554_A + new Vector2(-9f, 0f) * P_0
		};
	}
}
