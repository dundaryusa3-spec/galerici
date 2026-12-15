using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_b;
using Recovered_c;

namespace Recovered_A;

public class Type273_W : Control
{
	public class Type274_A : MethodName
	{
		public static readonly StringName field2170_A = "_Process";

		public static readonly StringName field2171_a = "Tag";

		public static readonly StringName field2172_B = "_Draw";
	}

	public class Type275_a : PropertyName
	{
		public static readonly StringName field2173_A = "_scene";
	}

	public class Type276_B : SignalName
	{
	}

	private readonly Type262_V field2168_A;

	private readonly BenchScene field2169_A;

	public Type273_W()
		: this(null, null)
	{
	}

	public Type273_W(Type262_V P_0, BenchScene P_1)
	{
		field2168_A = P_0;
		field2169_A = P_1;
		base.Name = "FreeOverlay";
		base.MouseFilter = MouseFilterEnum.Ignore;
		SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect, LayoutPresetMode.Minsize);
	}

	public override void _Process(double P_0)
	{
		QueueRedraw();
	}

	private void Method2039_A(Vector2 P_0, string P_1, int P_2, Color P_3, Color P_4)
	{
		Font fontBold = Type1419_p.FontBold;
		float num = fontBold.GetStringSize(P_1, HorizontalAlignment.Left, -1f, P_2, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal).X + 20f;
		float num2 = (float)P_2 + 12f;
		Rect2 rect = new Rect2(P_0.X - num * 0.5f, P_0.Y - num2 * 0.5f, num, num2);
		float num3 = 8f;
		float num4 = base.Size.X - num - 8f;
		if (field2169_A?.Hud != null)
		{
			(float Left, float Right) tuple = field2169_A.Hud.Method902_A(rect.Position.Y, rect.End.Y);
			float item = tuple.Left;
			float item2 = tuple.Right;
			num3 = Mathf.Max(num3, item + 8f);
			num4 = Mathf.Min(num4, item2 - num - 8f);
		}
		rect.Position = new Vector2(Mathf.Clamp(rect.Position.X, num3, Mathf.Max(num3, num4)), Mathf.Max(8f, rect.Position.Y));
		DrawStyleBox(Type1419_p.Method14062_A(P_3, 8, 2, new Color(P_4, 0.35f)), rect);
		float y = rect.GetCenter().Y + (fontBold.GetAscent(P_2) - fontBold.GetDescent(P_2)) * 0.5f;
		DrawString(fontBold, new Vector2(rect.Position.X + 10f, y), P_1, HorizontalAlignment.Left, -1f, P_2, P_4, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
	}

	public override void _Draw()
	{
		if (field2168_A == null || field2169_A == null || !field2168_A.Active || field2169_A.Ticket?.Free == null)
		{
			return;
		}
		Color color = new Color(Type1419_p.field13953_J, 0.9f);
		if (field2169_A.CurrentTool == "multimeter" && field2169_A.Ticket.Free.CoverOff)
		{
			IReadOnlyList<Node3D> readOnlyList = field2169_A.Dresser.Method1855_B("TP");
			Type1102_h[] points = field2168_A.Device.Points;
			foreach (Type1102_h type1102_h in points)
			{
				if (type1102_h.Index >= 0 && type1102_h.Index < readOnlyList.Count)
				{
					Vector2 vector = field2169_A.Method1423_a(field2169_A.Ctx.Method643_A(readOnlyList[type1102_h.Index]));
					Method2039_A(vector + new Vector2(0f, -30f), type1102_h.Name, 19, color, (field2168_A.Measuring == type1102_h) ? Type1419_p.field13943_E : Type1419_p.field13956_k);
				}
			}
		}
		string hoverText = field2168_A.HoverText;
		if (!string.IsNullOrEmpty(hoverText) && (!(field2169_A.CurrentTool == "multimeter") || !field2169_A.Ticket.Free.CoverOff))
		{
			Method2039_A(field2169_A.Method1423_a(field2168_A.HoverWorld) + new Vector2(0f, -46f), hoverText, 22, color, Type1419_p.field13943_E);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(Type274_A.field2170_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type274_A.field2171_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "centre", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "size", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "back", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "ink", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type274_A.field2172_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type274_A.field2170_A && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type274_A.field2171_a && P_1.Count == 5)
		{
			Method2039_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]), VariantUtils.ConvertTo<int>(in P_1[2]), VariantUtils.ConvertTo<Color>(in P_1[3]), VariantUtils.ConvertTo<Color>(in P_1[4]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type274_A.field2172_B && P_1.Count == 0)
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
		if (method == Type274_A.field2170_A)
		{
			return true;
		}
		if (method == Type274_A.field2171_a)
		{
			return true;
		}
		if (method == Type274_A.field2172_B)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type275_a.field2173_A)
		{
			value = VariantUtils.CreateFrom(in field2169_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type275_a.field2173_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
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
