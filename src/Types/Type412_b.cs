using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

namespace Recovered_a;

public class Type412_b : Control
{
	public class Type413_A : MethodName
	{
		public static readonly StringName field3454_A = "_Draw";
	}

	public class Type414_a : PropertyName
	{
	}

	public class Type415_B : SignalName
	{
	}

	public override void _Draw()
	{
		Color color = new Color(0f, 0f, 0f, 0.1f);
		for (float num = 1f; num < base.Size.Y; num += 3f)
		{
			DrawLine(new Vector2(0f, num), new Vector2(base.Size.X, num), color, 1f);
		}
		DrawRect(new Rect2(0f, 0f, base.Size.X, base.Size.Y * 0.16f), new Color(1f, 1f, 1f, 0.025f));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(1)
		{
			new MethodInfo(Type413_A.field3454_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type413_A.field3454_A && P_1.Count == 0)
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
		if (method == Type413_A.field3454_A)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
	}
}
