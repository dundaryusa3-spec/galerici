using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_c;

namespace Recovered_m;

public class Type2110_U : Type1422_Q
{
	public class Type2111_A : Type1423_A
	{
	}

	public class Type2112_a : Type1424_a
	{
		public static readonly StringName field17501_A = "IsClosing";

		public static readonly StringName field17502_a = "AcceptsKeys";
	}

	public class Type2113_B : Type1425_B
	{
	}

	[CompilerGenerated]
	private bool field17500_A;

	protected bool IsClosing
	{
		[CompilerGenerated]
		get
		{
			return field17500_A;
		}
		[CompilerGenerated]
		private set
		{
			field17500_A = value;
		}
	}

	protected bool AcceptsKeys
	{
		get
		{
			if (!IsClosing)
			{
				return Method14114_b();
			}
			return false;
		}
	}

	public Type2110_U()
	{
		base.Theme = Type1419_p.Theme;
		A(delegate
		{
			IsClosing = true;
		});
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type2112_a.field17501_A)
		{
			IsClosing = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		bool from;
		if (name == Type2112_a.field17501_A)
		{
			from = IsClosing;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type2112_a.field17502_a)
		{
			from = AcceptsKeys;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, Type2112_a.field17501_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2112_a.field17502_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type2112_a.field17501_A, Variant.From<bool>(IsClosing));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type2112_a.field17501_A, out var value))
		{
			IsClosing = value.As<bool>();
		}
	}

	[CompilerGenerated]
	private void Method18145_B()
	{
		IsClosing = true;
	}
}
