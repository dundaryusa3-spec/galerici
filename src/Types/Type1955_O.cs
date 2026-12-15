using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

namespace Recovered_D;

public class Type1955_O : Control
{
	public class Type1956_A : MethodName
	{
		public static readonly StringName field16758_A = "_Ready";

		public static readonly StringName field16759_a = "_Draw";
	}

	public class Type1957_a : PropertyName
	{
	}

	public class Type1958_B : SignalName
	{
	}

	private static GradientTexture2D field16757_A;

	public override void _Ready()
	{
		base.Resized += base.QueueRedraw;
	}

	public override void _Draw()
	{
		if (field16757_A == null)
		{
			Gradient gradient = new Gradient();
			gradient.SetColor(0, new Color(0f, 0f, 0f, 0f));
			gradient.SetColor(1, new Color(0f, 0f, 0f, 0.34f));
			gradient.SetOffset(0, 0.55f);
			gradient.SetOffset(1, 1f);
			field16757_A = new GradientTexture2D
			{
				Gradient = gradient,
				Width = 128,
				Height = 128,
				Fill = GradientTexture2D.FillEnum.Radial,
				FillFrom = new Vector2(0.5f, 0.45f),
				FillTo = new Vector2(1.1f, 1.05f)
			};
		}
		DrawTextureRect(field16757_A, new Rect2(Vector2.Zero, base.Size), tile: false);
		DrawRect(new Rect2(0f, 0f, base.Size.X, 3f), new Color(1f, 1f, 1f, 0.12f));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(2)
		{
			new MethodInfo(Type1956_A.field16758_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1956_A.field16759_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1956_A.field16758_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1956_A.field16759_a && P_1.Count == 0)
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
		if (method == Type1956_A.field16758_A)
		{
			return true;
		}
		if (method == Type1956_A.field16759_a)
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
