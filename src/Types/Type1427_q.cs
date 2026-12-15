using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;

namespace Recovered_c;

public class Type1427_q : Node
{
	public class Type1428_A : MethodName
	{
		public static readonly StringName field14022_A = "_Process";
	}

	public class Type1429_a : PropertyName
	{
		public static readonly StringName field14023_A = "Centre";

		public static readonly StringName field14024_a = "Sheet";
	}

	public class Type1430_B : SignalName
	{
	}

	public Control field14018_A;

	public Control field14019_a;

	public const float field14020_A = 18f;

	public const float field14021_a = 34f;

	public override void _Process(double P_0)
	{
		if (field14018_A == null || field14019_a == null || !GodotObject.IsInstanceValid(field14018_A) || !GodotObject.IsInstanceValid(field14019_a))
		{
			return;
		}
		Vector2 size = field14018_A.GetViewportRect().Size;
		Vector2 size2 = field14018_A.Size;
		Vector2 size3 = field14019_a.Size;
		if (!(size.X < 2f) && !(size.Y < 2f) && !(size3.X < 2f) && !(size3.Y < 2f))
		{
			float num = Mathf.Max(18f, Type976_p.SafeSide);
			float num2 = Mathf.Max(34f, Mathf.Max(Type976_p.SafeTop, Type976_p.SafeBottom));
			float b = Mathf.Min(1f, Mathf.Min((size.X - 2f * num) / size3.X, (size.Y - 2f * num2) / size3.Y));
			b = Mathf.Max(0.5f, b);
			Vector2 vector = (size - size2) * 0.5f;
			if (!Mathf.IsEqualApprox(field14018_A.Scale.X, b) || !field14018_A.Position.IsEqualApprox(vector) || !field14018_A.PivotOffset.IsEqualApprox(size2 * 0.5f))
			{
				field14018_A.PivotOffset = size2 * 0.5f;
				field14018_A.Scale = new Vector2(b, b);
				field14018_A.Position = vector;
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(1)
		{
			new MethodInfo(Type1428_A.field14022_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1428_A.field14022_A && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1428_A.field14022_A)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1429_a.field14023_A)
		{
			field14018_A = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type1429_a.field14024_a)
		{
			field14019_a = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1429_a.field14023_A)
		{
			value = VariantUtils.CreateFrom(in field14018_A);
			return true;
		}
		if (name == Type1429_a.field14024_a)
		{
			value = VariantUtils.CreateFrom(in field14019_a);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type1429_a.field14023_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1429_a.field14024_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1429_a.field14023_A, Variant.From(in field14018_A));
		P_0.AddProperty(Type1429_a.field14024_a, Variant.From(in field14019_a));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1429_a.field14023_A, out var value))
		{
			field14018_A = value.As<Control>();
		}
		if (P_0.TryGetProperty(Type1429_a.field14024_a, out var value2))
		{
			field14019_a = value2.As<Control>();
		}
	}
}
