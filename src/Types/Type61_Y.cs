using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_A;
using ServisJaya;

namespace Recovered_d;

public sealed class Type61_Y : Actor
{
	public enum Kind
	{
		Reader,
		Talker
	}

	public class Type63_a : Type6_B
	{
		public static readonly StringName field746_A = "Tick";
	}

	public class Type64_B : Type7_b
	{
		public static readonly StringName field747_A = "Role";

		public static readonly StringName field748_a = "Partner";

		public static readonly StringName field749_B = "_clock";
	}

	public class Type65_b : Type8_C
	{
	}

	public Kind field740_A;

	public Actor field741_A;

	private float field742_A;

	public override void Virtual_A(float P_0, bool P_1)
	{
		field742_A += P_0;
		if (field740_A == Kind.Reader)
		{
			float num = field742_A % 34f;
			base.Rig.Method295_A((num < 27f) ? Anim.SitRead : Anim.Sit, 0.5f);
		}
		else
		{
			float num2 = field742_A % 19f;
			field11_A = field741_A?.HeadAnchor;
			base.Rig.Method295_A((num2 < 6f) ? Anim.Talk : Anim.Listen, 0.4f);
		}
		base.Virtual_A(P_0, P_1);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(1)
		{
			new MethodInfo(Type63_a.field746_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "visible", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type63_a.field746_A && P_1.Count == 2)
		{
			Virtual_A(VariantUtils.ConvertTo<float>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type63_a.field746_A)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type64_B.field747_A)
		{
			field740_A = VariantUtils.ConvertTo<Kind>(in value);
			return true;
		}
		if (name == Type64_B.field748_a)
		{
			field741_A = VariantUtils.ConvertTo<Actor>(in value);
			return true;
		}
		if (name == Type64_B.field749_B)
		{
			field742_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type64_B.field747_A)
		{
			value = VariantUtils.CreateFrom(in field740_A);
			return true;
		}
		if (name == Type64_B.field748_a)
		{
			value = VariantUtils.CreateFrom(in field741_A);
			return true;
		}
		if (name == Type64_B.field749_B)
		{
			value = VariantUtils.CreateFrom(in field742_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, Type64_B.field747_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type64_B.field748_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type64_B.field749_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type64_B.field747_A, Variant.From(in field740_A));
		P_0.AddProperty(Type64_B.field748_a, Variant.From(in field741_A));
		P_0.AddProperty(Type64_B.field749_B, Variant.From(in field742_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type64_B.field747_A, out var value))
		{
			field740_A = value.As<Kind>();
		}
		if (P_0.TryGetProperty(Type64_B.field748_a, out var value2))
		{
			field741_A = value2.As<Actor>();
		}
		if (P_0.TryGetProperty(Type64_B.field749_B, out var value3))
		{
			field742_A = value3.As<float>();
		}
	}
}
