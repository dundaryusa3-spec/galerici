using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

namespace Recovered_D;

public class Type1799_i : PanelContainer
{
	public class Type1800_A : MethodName
	{
		public static readonly StringName field15594_A = "_Ready";

		public static readonly StringName field15595_a = "_Draw";
	}

	public class Type1801_a : PropertyName
	{
		public static readonly StringName field15596_A = "Frame";

		public static readonly StringName field15597_a = "Inset";
	}

	public class Type1802_B : SignalName
	{
	}

	public float field15592_A = 22f;

	public float field15593_a = 22f;

	public override void _Ready()
	{
		StyleBoxEmpty styleBoxEmpty = new StyleBoxEmpty();
		styleBoxEmpty.SetContentMarginAll(field15592_A + field15593_a);
		styleBoxEmpty.ContentMarginTop = field15592_A + field15593_a - 4f;
		AddThemeStyleboxOverride("panel", styleBoxEmpty);
		base.Resized += base.QueueRedraw;
	}

	public override void _Draw()
	{
		float x = base.Size.X;
		float y = base.Size.Y;
		float num = field15592_A;
		DrawColoredPolygon(new Vector2[4]
		{
			new Vector2(0f, 0f),
			new Vector2(x, 0f),
			new Vector2(x - num, num),
			new Vector2(num, num)
		}, Type2049_R.field17276_b);
		DrawColoredPolygon(new Vector2[4]
		{
			new Vector2(0f, 0f),
			new Vector2(num, num),
			new Vector2(num, y - num),
			new Vector2(0f, y)
		}, Type2049_R.field17275_B.Lightened(0.06f));
		DrawColoredPolygon(new Vector2[4]
		{
			new Vector2(x, 0f),
			new Vector2(x, y),
			new Vector2(x - num, y - num),
			new Vector2(x - num, num)
		}, Type2049_R.field17275_B.Darkened(0.06f));
		DrawColoredPolygon(new Vector2[4]
		{
			new Vector2(0f, y),
			new Vector2(num, y - num),
			new Vector2(x - num, y - num),
			new Vector2(x, y)
		}, Type2049_R.field17277_C);
		Color color = new Color(0f, 0f, 0f, 0.08f);
		for (int i = 1; i <= 3; i++)
		{
			float num2 = num * (float)i / 4f;
			DrawLine(new Vector2(num2 + 4f, num2), new Vector2(x - num2 - 4f, num2), color, 1f);
			DrawLine(new Vector2(num2 + 4f, y - num2), new Vector2(x - num2 - 4f, y - num2), color, 1f);
			DrawLine(new Vector2(num2, num2 + 4f), new Vector2(num2, y - num2 - 4f), color, 1f);
			DrawLine(new Vector2(x - num2, num2 + 4f), new Vector2(x - num2, y - num2 - 4f), color, 1f);
		}
		DrawLine(new Vector2(0f, 1f), new Vector2(x, 1f), new Color(1f, 1f, 1f, 0.18f), 2f);
		Rect2 rect = new Rect2(num, num, x - num * 2f, y - num * 2f);
		DrawRect(rect, Type2049_R.field17273_A);
		Random random = new Random(7741);
		int num3 = Mathf.Clamp((int)(rect.Size.X * rect.Size.Y / 1500f), 100, 900);
		for (int j = 0; j < num3; j++)
		{
			Vector2 position = rect.Position + new Vector2((float)random.NextDouble() * rect.Size.X, (float)random.NextDouble() * rect.Size.Y);
			float radius = 1f + (float)random.NextDouble() * 2.2f;
			bool flag = random.NextDouble() < 0.6;
			DrawCircle(position, radius, flag ? new Color(Type2049_R.field17274_a, 0.55f) : new Color(1f, 0.93f, 0.8f, 0.16f));
		}
		for (int k = 0; k < 5; k++)
		{
			float num4 = 0.085f * (1f - (float)k / 5f);
			DrawRect(new Rect2(rect.Position.X, rect.Position.Y + (float)(k * 3), rect.Size.X, 3f), new Color(0f, 0f, 0f, num4));
			DrawRect(new Rect2(rect.Position.X + (float)(k * 3), rect.Position.Y, 3f, rect.Size.Y), new Color(0f, 0f, 0f, num4 * 0.7f));
		}
		DrawRect(rect, new Color(0f, 0f, 0f, 0.3f), filled: false, 1.5f);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(2)
		{
			new MethodInfo(Type1800_A.field15594_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1800_A.field15595_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1800_A.field15594_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1800_A.field15595_a && P_1.Count == 0)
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
		if (method == Type1800_A.field15594_A)
		{
			return true;
		}
		if (method == Type1800_A.field15595_a)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1801_a.field15596_A)
		{
			field15592_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type1801_a.field15597_a)
		{
			field15593_a = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1801_a.field15596_A)
		{
			value = VariantUtils.CreateFrom(in field15592_A);
			return true;
		}
		if (name == Type1801_a.field15597_a)
		{
			value = VariantUtils.CreateFrom(in field15593_a);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, Type1801_a.field15596_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1801_a.field15597_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1801_a.field15596_A, Variant.From(in field15592_A));
		P_0.AddProperty(Type1801_a.field15597_a, Variant.From(in field15593_a));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1801_a.field15596_A, out var value))
		{
			field15592_A = value.As<float>();
		}
		if (P_0.TryGetProperty(Type1801_a.field15597_a, out var value2))
		{
			field15593_a = value2.As<float>();
		}
	}
}
