using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_c;

namespace Recovered_A;

public class Type198_n : Control
{
	public class Type199_A : MethodName
	{
		public static readonly StringName field1873_A = "Setup";

		public static readonly StringName field1874_a = "_Notification";

		public static readonly StringName field1875_B = "_Process";

		public static readonly StringName field1876_b = "_ExitTree";

		public static readonly StringName field1877_C = "_Draw";
	}

	public class Type200_a : PropertyName
	{
		public static readonly StringName field1878_A = "_scene";

		public static readonly StringName field1879_a = "_alpha";

		public static readonly StringName field1880_B = "_press";

		public static readonly StringName field1881_b = "_hidCursor";

		public static readonly StringName field1882_C = "_inside";
	}

	public class Type201_B : SignalName
	{
	}

	private BenchScene field1868_A;

	private float field1869_A;

	private float field1870_a;

	private bool field1871_A;

	private bool field1872_a = true;

	internal void Method1583_A(BenchScene P_0)
	{
		field1868_A = P_0;
		base.Name = "Pointer";
		base.MouseFilter = MouseFilterEnum.Ignore;
		Type1419_p.Method14083_A(this);
	}

	public override void _Notification(int P_0)
	{
		if ((long)P_0 == 1002)
		{
			field1872_a = true;
		}
		else if ((long)P_0 == 1003)
		{
			field1872_a = false;
		}
	}

	public override void _Process(double P_0)
	{
		if (field1868_A != null)
		{
			float num = (float)P_0;
			bool hasValue = field1868_A.ScriptedPointer.HasValue;
			bool flag = field1868_A.PointerOnDesk && (field1872_a || hasValue);
			float num2 = Mathf.MoveToward(field1869_A, flag ? 1f : 0f, num * 10f);
			float num3 = Mathf.Lerp(field1870_a, field1868_A.MouseDown ? 1f : 0f, Type1078_Z.Method10151_A(24f, num));
			bool flag2 = flag && !hasValue;
			if (flag2 != field1871_A)
			{
				field1871_A = flag2;
				Input.MouseMode = (Input.MouseModeEnum)(flag2 ? 1 : 0);
			}
			if (num2 > 0.001f || field1869_A > 0.001f)
			{
				QueueRedraw();
			}
			field1869_A = num2;
			field1870_a = num3;
		}
	}

	public override void _ExitTree()
	{
		if (field1871_A)
		{
			Input.MouseMode = Input.MouseModeEnum.Visible;
		}
		field1871_A = false;
	}

	public override void _Draw()
	{
		if (!(field1869_A <= 0.001f) && field1868_A != null)
		{
			Vector2 workScreen = field1868_A.WorkScreen;
			float radius = Mathf.Lerp(11f, 7.5f, field1870_a);
			Color color = new Color(0.07f, 0.08f, 0.11f, 0.55f * field1869_A);
			Color color2 = new Color(Type1419_p.field13956_k, 0.95f * field1869_A);
			DrawArc(workScreen, radius, 0f, (float)Math.PI * 2f, 36, color, 5.5f, antialiased: true);
			DrawArc(workScreen, radius, 0f, (float)Math.PI * 2f, 36, color2, 2.4f, antialiased: true);
			DrawCircle(workScreen, 3.2f, color);
			DrawCircle(workScreen, 1.8f, color2);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(5)
		{
			new MethodInfo(Type199_A.field1873_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "scene", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(Type199_A.field1874_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "what", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type199_A.field1875_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type199_A.field1876_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type199_A.field1877_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type199_A.field1873_A && P_1.Count == 1)
		{
			Method1583_A(VariantUtils.ConvertTo<BenchScene>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type199_A.field1874_a && P_1.Count == 1)
		{
			_Notification(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type199_A.field1875_B && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type199_A.field1876_b && P_1.Count == 0)
		{
			_ExitTree();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type199_A.field1877_C && P_1.Count == 0)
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
		if (method == Type199_A.field1873_A)
		{
			return true;
		}
		if (method == Type199_A.field1874_a)
		{
			return true;
		}
		if (method == Type199_A.field1875_B)
		{
			return true;
		}
		if (method == Type199_A.field1876_b)
		{
			return true;
		}
		if (method == Type199_A.field1877_C)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type200_a.field1878_A)
		{
			field1868_A = VariantUtils.ConvertTo<BenchScene>(in value);
			return true;
		}
		if (name == Type200_a.field1879_a)
		{
			field1869_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type200_a.field1880_B)
		{
			field1870_a = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type200_a.field1881_b)
		{
			field1871_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type200_a.field1882_C)
		{
			field1872_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type200_a.field1878_A)
		{
			value = VariantUtils.CreateFrom(in field1868_A);
			return true;
		}
		if (name == Type200_a.field1879_a)
		{
			value = VariantUtils.CreateFrom(in field1869_A);
			return true;
		}
		if (name == Type200_a.field1880_B)
		{
			value = VariantUtils.CreateFrom(in field1870_a);
			return true;
		}
		if (name == Type200_a.field1881_b)
		{
			value = VariantUtils.CreateFrom(in field1871_A);
			return true;
		}
		if (name == Type200_a.field1882_C)
		{
			value = VariantUtils.CreateFrom(in field1872_a);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type200_a.field1878_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type200_a.field1879_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type200_a.field1880_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type200_a.field1881_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type200_a.field1882_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type200_a.field1878_A, Variant.From(in field1868_A));
		P_0.AddProperty(Type200_a.field1879_a, Variant.From(in field1869_A));
		P_0.AddProperty(Type200_a.field1880_B, Variant.From(in field1870_a));
		P_0.AddProperty(Type200_a.field1881_b, Variant.From(in field1871_A));
		P_0.AddProperty(Type200_a.field1882_C, Variant.From(in field1872_a));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type200_a.field1878_A, out var value))
		{
			field1868_A = value.As<BenchScene>();
		}
		if (P_0.TryGetProperty(Type200_a.field1879_a, out var value2))
		{
			field1869_A = value2.As<float>();
		}
		if (P_0.TryGetProperty(Type200_a.field1880_B, out var value3))
		{
			field1870_a = value3.As<float>();
		}
		if (P_0.TryGetProperty(Type200_a.field1881_b, out var value4))
		{
			field1871_A = value4.As<bool>();
		}
		if (P_0.TryGetProperty(Type200_a.field1882_C, out var value5))
		{
			field1872_a = value5.As<bool>();
		}
	}
}
