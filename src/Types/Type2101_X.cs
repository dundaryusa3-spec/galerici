using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_c;

namespace Recovered_D;

public class Type2101_X : Control
{
	public class Type2102_A : MethodName
	{
		public static readonly StringName field17478_A = "_Ready";

		public static readonly StringName field17479_a = "_Draw";

		public static readonly StringName field17480_B = "Paint";
	}

	public class Type2103_a : PropertyName
	{
		public static readonly StringName field17481_A = "Up";

		public static readonly StringName field17482_a = "Color";

		public static readonly StringName field17483_B = "ArrowSize";
	}

	public class Type2104_B : SignalName
	{
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct Type2105_b
	{
		public Rect2 field17484_A;
	}

	public bool field17475_A = true;

	public Color field17476_A = Type1419_p.field13945_F;

	public float field17477_A = 18f;

	public override void _Ready()
	{
		base.MouseFilter = MouseFilterEnum.Ignore;
		base.CustomMinimumSize = new Vector2(field17477_A, field17477_A);
		base.SizeFlagsVertical = SizeFlags.ShrinkCenter;
	}

	public override void _Draw()
	{
		Method18103_A(this, new Rect2(Vector2.Zero, base.Size), field17475_A, field17476_A);
	}

	public static void Method18103_A(CanvasItem P_0, Rect2 P_1, bool P_2, Color P_3)
	{
		Type2105_b type2105_b = default(Type2105_b);
		type2105_b.field17484_A = P_1;
		if (P_2)
		{
			P_0.DrawColoredPolygon(new Vector2[3]
			{
				Method18114_A(0.5f, 0.1f, ref type2105_b),
				Method18114_A(0.95f, 0.85f, ref type2105_b),
				Method18114_A(0.05f, 0.85f, ref type2105_b)
			}, P_3);
		}
		else
		{
			P_0.DrawColoredPolygon(new Vector2[3]
			{
				Method18114_A(0.05f, 0.15f, ref type2105_b),
				Method18114_A(0.95f, 0.15f, ref type2105_b),
				Method18114_A(0.5f, 0.9f, ref type2105_b)
			}, P_3);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(Type2102_A.field17478_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2102_A.field17479_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2102_A.field17480_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "ci", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("CanvasItem"), exported: false),
				new PropertyInfo(Variant.Type.Rect2, "r", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "up", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "col", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type2102_A.field17478_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2102_A.field17479_a && P_1.Count == 0)
		{
			_Draw();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2102_A.field17480_B && P_1.Count == 4)
		{
			Method18103_A(VariantUtils.ConvertTo<CanvasItem>(in P_1[0]), VariantUtils.ConvertTo<Rect2>(in P_1[1]), VariantUtils.ConvertTo<bool>(in P_1[2]), VariantUtils.ConvertTo<Color>(in P_1[3]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method18106_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type2102_A.field17480_B && P_1.Count == 4)
		{
			Method18103_A(VariantUtils.ConvertTo<CanvasItem>(in P_1[0]), VariantUtils.ConvertTo<Rect2>(in P_1[1]), VariantUtils.ConvertTo<bool>(in P_1[2]), VariantUtils.ConvertTo<Color>(in P_1[3]));
			P_2 = default(godot_variant);
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type2102_A.field17478_A)
		{
			return true;
		}
		if (method == Type2102_A.field17479_a)
		{
			return true;
		}
		if (method == Type2102_A.field17480_B)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type2103_a.field17481_A)
		{
			field17475_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2103_a.field17482_a)
		{
			field17476_A = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		if (name == Type2103_a.field17483_B)
		{
			field17477_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type2103_a.field17481_A)
		{
			value = VariantUtils.CreateFrom(in field17475_A);
			return true;
		}
		if (name == Type2103_a.field17482_a)
		{
			value = VariantUtils.CreateFrom(in field17476_A);
			return true;
		}
		if (name == Type2103_a.field17483_B)
		{
			value = VariantUtils.CreateFrom(in field17477_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, Type2103_a.field17481_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Color, Type2103_a.field17482_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type2103_a.field17483_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type2103_a.field17481_A, Variant.From(in field17475_A));
		P_0.AddProperty(Type2103_a.field17482_a, Variant.From(in field17476_A));
		P_0.AddProperty(Type2103_a.field17483_B, Variant.From(in field17477_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type2103_a.field17481_A, out var value))
		{
			field17475_A = value.As<bool>();
		}
		if (P_0.TryGetProperty(Type2103_a.field17482_a, out var value2))
		{
			field17476_A = value2.As<Color>();
		}
		if (P_0.TryGetProperty(Type2103_a.field17483_B, out var value3))
		{
			field17477_A = value3.As<float>();
		}
	}

	[CompilerGenerated]
	private static Vector2 Method18114_A(float P_0, float P_1, ref Type2105_b P_2)
	{
		return P_2.field17484_A.Position + new Vector2(P_0 * P_2.field17484_A.Size.X, P_1 * P_2.field17484_A.Size.Y);
	}
}
