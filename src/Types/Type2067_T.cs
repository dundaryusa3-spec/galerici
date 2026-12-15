using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_c;

namespace Recovered_D;

public class Type2067_T : Control
{
	public class Type2068_A : MethodName
	{
		public static readonly StringName field17331_A = "_Ready";

		public static readonly StringName field17332_a = "_Draw";

		public static readonly StringName field17333_B = "Paint";
	}

	public class Type2069_a : PropertyName
	{
		public static readonly StringName field17334_A = "Key";

		public static readonly StringName field17335_a = "FontSize";

		public static readonly StringName field17336_B = "Light";
	}

	public class Type2070_B : SignalName
	{
	}

	public string field17328_A = "K";

	public int field17329_A = 18;

	public bool field17330_A;

	public Type2067_T()
	{
	}

	public Type2067_T(string P_0, int P_1 = 18, bool P_2 = false)
	{
		field17328_A = P_0;
		field17329_A = P_1;
		field17330_A = P_2;
	}

	public override void _Ready()
	{
		base.MouseFilter = MouseFilterEnum.Ignore;
		if (Type976_p.IsMobile)
		{
			base.Visible = false;
			return;
		}
		Vector2 stringSize = Type1419_p.FontBold.GetStringSize(field17328_A, HorizontalAlignment.Left, -1f, field17329_A, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal);
		float num = field17329_A + 10;
		base.CustomMinimumSize = new Vector2(Mathf.Max(num, stringSize.X + 14f), num + 3f);
		base.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		base.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
	}

	public override void _Draw()
	{
		Method17941_A(this, new Rect2(Vector2.Zero, base.Size), field17328_A, field17329_A, field17330_A);
	}

	public static void Method17941_A(CanvasItem P_0, Rect2 P_1, string P_2, int P_3, bool P_4 = false, float P_5 = 1f)
	{
		Color c = (P_4 ? Type1419_p.field13936_a : new Color("#3B4759"));
		Color c2 = (P_4 ? Type1419_p.field13938_b : Type1419_p.field13953_J);
		Color c3 = (P_4 ? Type1419_p.field13939_C : Type1419_p.field13956_k);
		P_0.DrawStyleBox(Type1419_p.Method14062_A(new Color(c2, P_5), 6), P_1);
		P_0.DrawStyleBox(Type1419_p.Method14062_A(new Color(c, P_5), 6, 2, new Color(P_4 ? Type1419_p.field13938_b : new Color("#66768F"), P_5)), new Rect2(P_1.Position, new Vector2(P_1.Size.X, P_1.Size.Y - 3f)));
		Type1419_p.Method14093_A(P_0, Type1419_p.FontBold, P_2, P_1.Position + new Vector2(P_1.Size.X * 0.5f, (P_1.Size.Y - 3f) * 0.5f), P_3, new Color(c3, P_5));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(Type2068_A.field17331_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2068_A.field17332_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2068_A.field17333_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "ci", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("CanvasItem"), exported: false),
				new PropertyInfo(Variant.Type.Rect2, "r", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "key", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "fontSize", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "light", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "alpha", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type2068_A.field17331_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2068_A.field17332_a && P_1.Count == 0)
		{
			_Draw();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2068_A.field17333_B && P_1.Count == 6)
		{
			Method17941_A(VariantUtils.ConvertTo<CanvasItem>(in P_1[0]), VariantUtils.ConvertTo<Rect2>(in P_1[1]), VariantUtils.ConvertTo<string>(in P_1[2]), VariantUtils.ConvertTo<int>(in P_1[3]), VariantUtils.ConvertTo<bool>(in P_1[4]), VariantUtils.ConvertTo<float>(in P_1[5]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method17944_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type2068_A.field17333_B && P_1.Count == 6)
		{
			Method17941_A(VariantUtils.ConvertTo<CanvasItem>(in P_1[0]), VariantUtils.ConvertTo<Rect2>(in P_1[1]), VariantUtils.ConvertTo<string>(in P_1[2]), VariantUtils.ConvertTo<int>(in P_1[3]), VariantUtils.ConvertTo<bool>(in P_1[4]), VariantUtils.ConvertTo<float>(in P_1[5]));
			P_2 = default(godot_variant);
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type2068_A.field17331_A)
		{
			return true;
		}
		if (method == Type2068_A.field17332_a)
		{
			return true;
		}
		if (method == Type2068_A.field17333_B)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type2069_a.field17334_A)
		{
			field17328_A = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type2069_a.field17335_a)
		{
			field17329_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type2069_a.field17336_B)
		{
			field17330_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type2069_a.field17334_A)
		{
			value = VariantUtils.CreateFrom(in field17328_A);
			return true;
		}
		if (name == Type2069_a.field17335_a)
		{
			value = VariantUtils.CreateFrom(in field17329_A);
			return true;
		}
		if (name == Type2069_a.field17336_B)
		{
			value = VariantUtils.CreateFrom(in field17330_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.String, Type2069_a.field17334_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type2069_a.field17335_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2069_a.field17336_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type2069_a.field17334_A, Variant.From(in field17328_A));
		P_0.AddProperty(Type2069_a.field17335_a, Variant.From(in field17329_A));
		P_0.AddProperty(Type2069_a.field17336_B, Variant.From(in field17330_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type2069_a.field17334_A, out var value))
		{
			field17328_A = value.As<string>();
		}
		if (P_0.TryGetProperty(Type2069_a.field17335_a, out var value2))
		{
			field17329_A = value2.As<int>();
		}
		if (P_0.TryGetProperty(Type2069_a.field17336_B, out var value3))
		{
			field17330_A = value3.As<bool>();
		}
	}
}
