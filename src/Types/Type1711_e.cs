using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_c;

namespace Recovered_D;

public class Type1711_e : Control
{
	public class Type1712_A : MethodName
	{
		public static readonly StringName field15235_A = "_Ready";

		public static readonly StringName field15236_a = "_Draw";
	}

	public class Type1713_a : PropertyName
	{
		public static readonly StringName field15237_A = "Seed";
	}

	public class Type1714_B : SignalName
	{
	}

	public int field15234_A = 1;

	public override void _Ready()
	{
		base.MouseFilter = MouseFilterEnum.Ignore;
		base.Resized += base.QueueRedraw;
	}

	public override void _Draw()
	{
		Random random = new Random(field15234_A);
		float num = Mathf.Min(base.Size.X, 300f);
		float num2 = (base.Size.X - num) * 0.5f;
		float num3 = num2 + num;
		Color color = new Color(Type1419_p.field13939_C, 0.8f);
		float num4;
		for (; num2 < num3; num2 += num4 + 2f + (float)random.Next(3) * 2f)
		{
			num4 = 2f + (float)random.Next(3) * 2f;
			if (!(num2 + num4 > num3))
			{
				DrawRect(new Rect2(num2, 2f, num4, base.Size.Y - 4f), color);
				continue;
			}
			break;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(2)
		{
			new MethodInfo(Type1712_A.field15235_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1712_A.field15236_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1712_A.field15235_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1712_A.field15236_a && P_1.Count == 0)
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
		if (method == Type1712_A.field15235_A)
		{
			return true;
		}
		if (method == Type1712_A.field15236_a)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1713_a.field15237_A)
		{
			field15234_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1713_a.field15237_A)
		{
			value = VariantUtils.CreateFrom(in field15234_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, Type1713_a.field15237_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1713_a.field15237_A, Variant.From(in field15234_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1713_a.field15237_A, out var value))
		{
			field15234_A = value.As<int>();
		}
	}
}
