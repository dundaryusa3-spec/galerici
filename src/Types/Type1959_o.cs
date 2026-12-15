using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_a;
using Recovered_c;

namespace Recovered_D;

public class Type1959_o : Control
{
	public class Type1960_A : MethodName
	{
		public static readonly StringName field16769_A = "_Ready";

		public static readonly StringName field16770_a = "_Draw";
	}

	public class Type1961_a : PropertyName
	{
		public static readonly StringName field16771_A = "Portrait";

		public static readonly StringName field16772_a = "Tilt";

		public static readonly StringName field16773_B = "_modelPath";

		public static readonly StringName field16774_b = "_backdrop";

		public static readonly StringName field16775_C = "_photo";

		public static readonly StringName field16776_c = "_caption";
	}

	public class Type1962_B : SignalName
	{
	}

	[CompilerGenerated]
	private Portrait3D field16760_A;

	public float field16761_A = -2.5f;

	private readonly Type862_z field16762_A;

	private readonly string field16763_A;

	private readonly Color field16764_A;

	private readonly Vector2 field16765_A;

	private readonly string field16766_a;

	private const float field16767_a = 12f;

	private const float field16768_B = 46f;

	public Portrait3D Portrait
	{
		[CompilerGenerated]
		get
		{
			return field16760_A;
		}
		[CompilerGenerated]
		private set
		{
			field16760_A = value;
		}
	}

	public Type1959_o(Type862_z P_0, Vector2 P_1, string P_2 = null)
	{
		field16762_A = P_0;
		field16765_A = P_1;
		field16766_a = P_2 ?? P_0?.Name ?? "";
	}

	public Type1959_o(string P_0, string P_1, Vector2 P_2, Color P_3)
	{
		field16763_A = P_0 ?? "";
		field16764_A = P_3;
		field16765_A = P_2;
		field16766_a = P_1 ?? "";
	}

	public override void _Ready()
	{
		base.MouseFilter = MouseFilterEnum.Ignore;
		Vector2 vector = field16765_A + new Vector2(24f, 58f);
		base.CustomMinimumSize = vector + new Vector2(10f, 22f);
		Portrait = ((field16763_A != null) ? new Portrait3D
		{
			field16695_A = field16763_A,
			field16696_a = field16766_a,
			field16697_A = field16764_A,
			CustomMinimumSize = field16765_A
		} : new Portrait3D(field16762_A, field16765_A));
		AddChild(Portrait, forceReadableName: false, InternalMode.Disabled);
		Portrait.Position = new Vector2(17f, 28f);
		Portrait.Size = field16765_A;
		Portrait.PivotOffset = new Vector2(vector.X * 0.5f - 12f, vector.Y * 0.5f - 12f);
		Portrait.RotationDegrees = field16761_A;
	}

	public override void _Draw()
	{
		Rect2 rect = new Rect2(5f, 16f, field16765_A.X + 24f, field16765_A.Y + 12f + 46f);
		DrawSetTransform(rect.GetCenter(), Mathf.DegToRad(field16761_A), Vector2.One);
		Rect2 rect2 = new Rect2(-rect.Size * 0.5f, rect.Size);
		for (int num = 3; num >= 1; num--)
		{
			DrawStyleBox(Type1419_p.Method14062_A(new Color(0f, 0f, 0f, 0.07f), 4), new Rect2(rect2.Position + new Vector2(-num, (float)num * 3f), rect2.Size + new Vector2(num * 2, num * 2)));
		}
		DrawRect(rect2, Type1419_p.field13956_k);
		DrawRect(new Rect2(rect2.Position, new Vector2(rect2.Size.X, 4f)), new Color(1f, 1f, 1f, 0.5f));
		DrawRect(rect2, new Color(Type1419_p.field13938_b, 0.9f), filled: false, 1.5f);
		Type1419_p.Method14093_A(this, Type1419_p.FontBold, field16766_a, new Vector2(0f, rect2.End.Y - 23f - 1f), 24, Type1419_p.field13939_C);
		DrawSetTransform(rect.GetCenter() + new Vector2(0f, (0f - rect.Size.Y) * 0.5f + 2f).Rotated(Mathf.DegToRad(field16761_A)), Mathf.DegToRad(field16761_A + 3f), Vector2.One);
		DrawRect(new Rect2(-52f, -18f, 104f, 28f), Type1419_p.field13942_d);
		DrawRect(new Rect2(-52f, -18f, 6f, 28f), new Color(1f, 1f, 1f, 0.16f));
		DrawSetTransform(Vector2.Zero, 0f, Vector2.One);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(2)
		{
			new MethodInfo(Type1960_A.field16769_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1960_A.field16770_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1960_A.field16769_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1960_A.field16770_a && P_1.Count == 0)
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
		if (method == Type1960_A.field16769_A)
		{
			return true;
		}
		if (method == Type1960_A.field16770_a)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1961_a.field16771_A)
		{
			Portrait = VariantUtils.ConvertTo<Portrait3D>(in value);
			return true;
		}
		if (name == Type1961_a.field16772_a)
		{
			field16761_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1961_a.field16771_A)
		{
			value = VariantUtils.CreateFrom<Portrait3D>(Portrait);
			return true;
		}
		if (name == Type1961_a.field16772_a)
		{
			value = VariantUtils.CreateFrom(in field16761_A);
			return true;
		}
		if (name == Type1961_a.field16773_B)
		{
			value = VariantUtils.CreateFrom(in field16763_A);
			return true;
		}
		if (name == Type1961_a.field16774_b)
		{
			value = VariantUtils.CreateFrom(in field16764_A);
			return true;
		}
		if (name == Type1961_a.field16775_C)
		{
			value = VariantUtils.CreateFrom(in field16765_A);
			return true;
		}
		if (name == Type1961_a.field16776_c)
		{
			value = VariantUtils.CreateFrom(in field16766_a);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type1961_a.field16771_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1961_a.field16772_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1961_a.field16773_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Color, Type1961_a.field16774_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type1961_a.field16775_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1961_a.field16776_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1961_a.field16771_A, Variant.From<Portrait3D>(Portrait));
		P_0.AddProperty(Type1961_a.field16772_a, Variant.From(in field16761_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1961_a.field16771_A, out var value))
		{
			Portrait = value.As<Portrait3D>();
		}
		if (P_0.TryGetProperty(Type1961_a.field16772_a, out var value2))
		{
			field16761_A = value2.As<float>();
		}
	}
}
