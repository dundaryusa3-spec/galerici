using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_c;

namespace Recovered_A;

public class Type202_O : HBoxContainer
{
	public class Type203_A : MethodName
	{
		public static readonly StringName field1886_A = "SetDone";
	}

	public class Type204_a : PropertyName
	{
		public static readonly StringName field1887_A = "Done";

		public static readonly StringName field1888_a = "_mark";

		public static readonly StringName field1889_B = "_label";
	}

	public class Type205_B : SignalName
	{
	}

	private readonly Type206_o field1883_A = new Type206_o();

	private readonly Label field1884_A;

	[CompilerGenerated]
	private bool field1885_A;

	public bool Done
	{
		[CompilerGenerated]
		get
		{
			return field1885_A;
		}
		[CompilerGenerated]
		private set
		{
			field1885_A = value;
		}
	}

	public Type202_O(string P_0, int P_1 = 27)
	{
		AddThemeConstantOverride("separation", 12);
		base.MouseFilter = MouseFilterEnum.Ignore;
		field1883_A.CustomMinimumSize = new Vector2(P_1 + 2, P_1 + 2);
		field1883_A.SizeFlagsVertical = SizeFlags.ShrinkBegin;
		AddChild(field1883_A, forceReadableName: false, InternalMode.Disabled);
		field1884_A = Type1419_p.Method14073_A(P_0, P_1, Type1419_p.field13939_C);
		field1884_A.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		AddChild(field1884_A, forceReadableName: false, InternalMode.Disabled);
	}

	public Type202_O()
		: this("")
	{
	}

	public void Method1606_A(bool P_0)
	{
		if (Done != P_0)
		{
			Done = P_0;
			field1883_A.field1890_A = P_0;
			field1883_A.QueueRedraw();
			field1884_A.AddThemeColorOverride("font_color", P_0 ? Type1419_p.field13940_c : Type1419_p.field13939_C);
			if (P_0)
			{
				Type1419_p.Method14089_A(field1883_A, 1.35f, 0.26f);
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(1)
		{
			new MethodInfo(Type203_A.field1886_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "done", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type203_A.field1886_A && P_1.Count == 1)
		{
			Method1606_A(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type203_A.field1886_A)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type204_a.field1887_A)
		{
			Done = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type204_a.field1887_A)
		{
			value = VariantUtils.CreateFrom<bool>(Done);
			return true;
		}
		if (name == Type204_a.field1888_a)
		{
			value = VariantUtils.CreateFrom(in field1883_A);
			return true;
		}
		if (name == Type204_a.field1889_B)
		{
			value = VariantUtils.CreateFrom(in field1884_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type204_a.field1888_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type204_a.field1889_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type204_a.field1887_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type204_a.field1887_A, Variant.From<bool>(Done));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type204_a.field1887_A, out var value))
		{
			Done = value.As<bool>();
		}
	}
}
