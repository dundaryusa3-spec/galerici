using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_c;

namespace Recovered_D;

public class Type1707_E : PanelContainer
{
	public class Type1708_A : MethodName
	{
		public static readonly StringName field15231_A = "_Ready";

		public static readonly StringName field15232_a = "_Draw";
	}

	public class Type1709_a : PropertyName
	{
		public static readonly StringName field15233_A = "PaperColor";
	}

	public class Type1710_B : SignalName
	{
	}

	public Color field15229_A = new Color("#FFFDF4");

	private const float field15230_A = 14f;

	public override void _Ready()
	{
		StyleBoxEmpty styleBoxEmpty = new StyleBoxEmpty();
		float contentMarginLeft = (styleBoxEmpty.ContentMarginRight = 30f);
		styleBoxEmpty.ContentMarginLeft = contentMarginLeft;
		styleBoxEmpty.ContentMarginTop = 30f;
		styleBoxEmpty.ContentMarginBottom = 28f;
		AddThemeStyleboxOverride("panel", styleBoxEmpty);
		base.Resized += base.QueueRedraw;
	}

	public override void _Draw()
	{
		float x = base.Size.X;
		float y = base.Size.Y;
		int num = Mathf.Max(4, Mathf.RoundToInt(x / 14f));
		if (num % 2 == 1)
		{
			num++;
		}
		float num2 = x / (float)num;
		List<Vector2> list = new List<Vector2>();
		for (int i = 0; i <= num; i++)
		{
			list.Add(new Vector2((float)i * num2, (i % 2 == 0) ? 0f : 7f));
		}
		for (int num3 = num; num3 >= 0; num3--)
		{
			list.Add(new Vector2((float)num3 * num2, y - ((num3 % 2 == 0) ? 0f : 7f)));
		}
		Vector2[] array = list.ToArray();
		for (int num4 = 3; num4 >= 1; num4--)
		{
			Vector2[] array2 = new Vector2[array.Length];
			for (int j = 0; j < array.Length; j++)
			{
				array2[j] = array[j] + new Vector2((float)num4 * 1.5f, 3f + (float)num4 * 3f);
			}
			DrawColoredPolygon(array2, new Color(0f, 0f, 0f, 0.07f));
		}
		DrawRect(new Rect2(0f, 7f, x, y - 14f), field15229_A);
		for (int k = 0; k < num; k += 2)
		{
			float x2 = (float)k * num2;
			float x3 = Mathf.Min(x, (float)(k + 2) * num2);
			float x4 = (float)(k + 1) * num2;
			if (k + 1 > num)
			{
				break;
			}
			DrawColoredPolygon(new Vector2[3]
			{
				new Vector2(x2, 0f),
				new Vector2(x4, 7f),
				new Vector2(x2, 7f)
			}, field15229_A);
			DrawColoredPolygon(new Vector2[3]
			{
				new Vector2(x3, 0f),
				new Vector2(x3, 7f),
				new Vector2(x4, 7f)
			}, field15229_A);
			DrawColoredPolygon(new Vector2[3]
			{
				new Vector2(x2, y),
				new Vector2(x2, y - 7f),
				new Vector2(x4, y - 7f)
			}, field15229_A);
			DrawColoredPolygon(new Vector2[3]
			{
				new Vector2(x3, y),
				new Vector2(x4, y - 7f),
				new Vector2(x3, y - 7f)
			}, field15229_A);
		}
		Color color = new Color(Type1419_p.field13938_b, 0.7f);
		DrawLine(new Vector2(0f, 7f), new Vector2(0f, y - 7f), color, 1.5f);
		DrawLine(new Vector2(x, 7f), new Vector2(x, y - 7f), color, 1.5f);
		DrawRect(new Rect2(0f, 7f, 6f, y - 14f), new Color(0.85f, 0.3f, 0.3f, 0.1f));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(2)
		{
			new MethodInfo(Type1708_A.field15231_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1708_A.field15232_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1708_A.field15231_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1708_A.field15232_a && P_1.Count == 0)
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
		if (method == Type1708_A.field15231_A)
		{
			return true;
		}
		if (method == Type1708_A.field15232_a)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1709_a.field15233_A)
		{
			field15229_A = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1709_a.field15233_A)
		{
			value = VariantUtils.CreateFrom(in field15229_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Color, Type1709_a.field15233_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1709_a.field15233_A, Variant.From(in field15229_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1709_a.field15233_A, out var value))
		{
			field15229_A = value.As<Color>();
		}
	}
}
