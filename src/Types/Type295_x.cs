using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_c;

namespace Recovered_A;

public class Type295_x : Control
{
	public class Type296_A : MethodName
	{
		public static readonly StringName field2255_A = "Outline";

		public static readonly StringName field2256_a = "_Process";

		public static readonly StringName field2257_B = "Ring";

		public static readonly StringName field2258_b = "RadiusOf";

		public static readonly StringName field2259_C = "SideFor";

		public static readonly StringName field2260_c = "_Draw";
	}

	public class Type297_a : PropertyName
	{
		public static readonly StringName field2261_A = "LastArrow";

		public static readonly StringName field2262_a = "LastPill";

		public static readonly StringName field2263_B = "LastFrame";

		public static readonly StringName field2264_b = "_t";

		public static readonly StringName field2265_C = "_frameInk";

		public static readonly StringName field2266_c = "_frameYellow";
	}

	public class Type298_B : SignalName
	{
	}

	private readonly Type294_X field2247_A;

	private float field2248_A;

	[CompilerGenerated]
	private Rect2 field2249_A;

	[CompilerGenerated]
	private Rect2 field2250_a;

	[CompilerGenerated]
	private Rect2 field2251_B;

	private static readonly Color field2252_A = new Color(0.07f, 0.08f, 0.11f, 0.95f);

	private StyleBoxFlat field2253_A;

	private StyleBoxFlat field2254_a;

	public Rect2 LastArrow
	{
		[CompilerGenerated]
		get
		{
			return field2249_A;
		}
		[CompilerGenerated]
		private set
		{
			field2249_A = value;
		}
	}

	public Rect2 LastPill
	{
		[CompilerGenerated]
		get
		{
			return field2250_a;
		}
		[CompilerGenerated]
		private set
		{
			field2250_a = value;
		}
	}

	public Rect2 LastFrame
	{
		[CompilerGenerated]
		get
		{
			return field2251_B;
		}
		[CompilerGenerated]
		private set
		{
			field2251_B = value;
		}
	}

	private static StyleBoxFlat Method2181_A(Color P_0, int P_1)
	{
		StyleBoxFlat styleBoxFlat = new StyleBoxFlat();
		styleBoxFlat.DrawCenter = false;
		styleBoxFlat.BorderColor = P_0;
		styleBoxFlat.AntiAliasing = true;
		styleBoxFlat.SetBorderWidthAll(P_1);
		styleBoxFlat.SetCornerRadiusAll(14);
		return styleBoxFlat;
	}

	public Type295_x()
		: this(null)
	{
	}

	public Type295_x(Type294_X P_0)
	{
		field2247_A = P_0;
		base.Name = "FreeGuidePointer";
		base.MouseFilter = MouseFilterEnum.Ignore;
		SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect, LayoutPresetMode.Minsize);
	}

	public override void _Process(double P_0)
	{
		field2248_A += (float)P_0;
		QueueRedraw();
	}

	private void Method2185_A(Vector2 P_0, float P_1, float P_2)
	{
		DrawArc(P_0, P_1, 0f, (float)Math.PI * 2f, 48, field2252_A, P_2 + 5f, antialiased: true);
		DrawArc(P_0, P_1, 0f, (float)Math.PI * 2f, 48, Type1419_p.field13943_E, P_2, antialiased: true);
	}

	private static float Method2186_A(Rect2 P_0)
	{
		return Mathf.Max(P_0.Size.X, P_0.Size.Y) * 0.5f + 8f;
	}

	public static Vector2 Method2187_A(Vector2 P_0, float P_1, Vector2 P_2, float P_3 = 0f)
	{
		if (P_0.X < P_2.X * 0.3f)
		{
			return Vector2.Right;
		}
		if (P_0.X > P_2.X * 0.78f)
		{
			return Vector2.Left;
		}
		if (!(P_0.Y - P_1 - 150f > Mathf.Max(P_2.Y * 0.2f, P_3 + 6f)))
		{
			return Vector2.Down;
		}
		return Vector2.Up;
	}

	public override void _Draw()
	{
		Rect2 rect = (LastFrame = default(Rect2));
		Rect2 lastArrow = (LastPill = rect);
		LastArrow = lastArrow;
		if (field2247_A == null || !field2247_A.Live)
		{
			return;
		}
		Rect2? target = field2247_A.Target;
		if (!target.HasValue)
		{
			return;
		}
		Rect2 rect4 = (LastFrame = target.GetValueOrDefault());
		Vector2 center = rect4.GetCenter();
		float num = Method2186_A(rect4);
		float num2 = 0.5f + 0.5f * Mathf.Sin(field2248_A * 5.2f);
		bool framed = field2247_A.Framed;
		if (framed)
		{
			Rect2 rect5 = rect4.Grow(6f + 3f * num2);
			DrawStyleBox(field2253_A ?? (field2253_A = Method2181_A(field2252_A, 10)), rect5.Grow(2.5f));
			DrawStyleBox(field2254_a ?? (field2254_a = Method2181_A(Type1419_p.field13943_E, 5)), rect5);
		}
		else
		{
			Method2185_A(center, num + 3f * num2, 5f);
		}
		target = field2247_A.DragFrom;
		if (target.HasValue)
		{
			Rect2 valueOrDefault2 = target.GetValueOrDefault();
			Vector2 center2 = valueOrDefault2.GetCenter();
			Method2185_A(center2, Method2186_A(valueOrDefault2) * 0.75f, 4f);
			Vector2 vector = center - center2;
			float num3 = vector.Length();
			if (num3 > 40f)
			{
				Vector2 vector2 = vector / num3;
				for (float num4 = Method2186_A(valueOrDefault2) * 0.75f + 8f; num4 < num3 - num - 8f; num4 += 26f)
				{
					Vector2 vector3 = center2 + vector2 * num4;
					Vector2 to = center2 + vector2 * Mathf.Min(num4 + 14f, num3 - num - 8f);
					DrawLine(vector3, to, field2252_A, 9f, antialiased: true);
					DrawLine(vector3, to, Type1419_p.field13943_E, 5f, antialiased: true);
				}
				float num5 = Mathf.PosMod(field2248_A * 0.75f, 1f);
				Vector2 position = center2.Lerp(center, Type1078_Z.Method10155_B(num5));
				DrawCircle(position, 15f, field2252_A);
				DrawCircle(position, 11f, Type1419_p.field13943_E);
			}
		}
		if (!field2247_A.FrameOnly)
		{
			Vector2 vector4 = field2247_A.Side ?? Method2187_A(center, framed ? (rect4.Size.Y * 0.5f + 8f) : num, base.Size, field2247_A.CardBottom);
			if (framed)
			{
				num = ((vector4.X != 0f) ? rect4.Size.X : rect4.Size.Y) * 0.5f + 8f;
			}
			float num6 = 10f * num2;
			Vector2 vector5 = center + vector4 * (num + 12f + num6);
			Vector2 vector6 = vector5 + vector4 * 64f;
			Vector2 vector7 = new Vector2(0f - vector4.Y, vector4.X);
			LastArrow = new Rect2(vector5 - vector4 * 7f - vector7 * 29f, Vector2.Zero).Expand(vector5 - vector4 * 7f + vector7 * 29f).Expand(vector6 + vector7 * 29f).Expand(vector6 - vector7 * 29f);
			Vector2[] points = new Vector2[3]
			{
				vector5,
				vector5 + vector4 * 30f + vector7 * 21f,
				vector5 + vector4 * 30f - vector7 * 21f
			};
			Vector2[] points2 = new Vector2[3]
			{
				vector5 - vector4 * 7f,
				vector5 + vector4 * 35f + vector7 * 29f,
				vector5 + vector4 * 35f - vector7 * 29f
			};
			DrawLine(vector5 + vector4 * 24f, vector6, field2252_A, 19f, antialiased: true);
			DrawColoredPolygon(points2, field2252_A);
			DrawLine(vector5 + vector4 * 24f, vector6, Type1419_p.field13943_E, 11f, antialiased: true);
			DrawColoredPolygon(points, Type1419_p.field13943_E);
			string label = field2247_A.Label;
			if (!string.IsNullOrEmpty(label))
			{
				Font fontBold = Type1419_p.FontBold;
				Vector2 vector8 = new Vector2(fontBold.GetStringSize(label, HorizontalAlignment.Left, -1f, 26, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal).X + 28f, 44f);
				Vector2 vector9 = vector6 + vector4 * ((vector4.X != 0f) ? (vector8.X * 0.5f + 6f) : (vector8.Y * 0.5f + 6f)) - vector8 * 0.5f;
				vector9 = new Vector2(Mathf.Clamp(vector9.X, 8f, Mathf.Max(8f, base.Size.X - vector8.X - 8f)), Mathf.Clamp(vector9.Y, 8f, Mathf.Max(8f, base.Size.Y - vector8.Y - 8f)));
				Rect2 rect6 = (LastPill = new Rect2(vector9, vector8));
				DrawStyleBox(Type1419_p.Method14062_A(Type1419_p.field13943_E, 12, 3, field2252_A), rect6);
				float y = rect6.GetCenter().Y + (fontBold.GetAscent(26) - fontBold.GetDescent(26)) * 0.5f;
				DrawString(fontBold, new Vector2(rect6.Position.X + 14f, y), label, HorizontalAlignment.Left, -1f, 26, field2252_A, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(6)
		{
			new MethodInfo(Type296_A.field2255_A, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("StyleBoxFlat"), exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Color, "color", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "width", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type296_A.field2256_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type296_A.field2257_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "c", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "r", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "width", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type296_A.field2258_b, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Rect2, "r", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type296_A.field2259_C, new PropertyInfo(Variant.Type.Vector2, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "c", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "r", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2, "view", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "cardBottom", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type296_A.field2260_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type296_A.field2255_A && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<StyleBoxFlat>(Method2181_A(VariantUtils.ConvertTo<Color>(in P_1[0]), VariantUtils.ConvertTo<int>(in P_1[1])));
			return true;
		}
		if (method == Type296_A.field2256_a && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type296_A.field2257_B && P_1.Count == 3)
		{
			Method2185_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type296_A.field2258_b && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method2186_A(VariantUtils.ConvertTo<Rect2>(in P_1[0])));
			return true;
		}
		if (method == Type296_A.field2259_C && P_1.Count == 4)
		{
			P_2 = VariantUtils.CreateFrom<Vector2>(Method2187_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<Vector2>(in P_1[2]), VariantUtils.ConvertTo<float>(in P_1[3])));
			return true;
		}
		if (method == Type296_A.field2260_c && P_1.Count == 0)
		{
			_Draw();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method2191_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type296_A.field2255_A && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<StyleBoxFlat>(Method2181_A(VariantUtils.ConvertTo<Color>(in P_1[0]), VariantUtils.ConvertTo<int>(in P_1[1])));
			return true;
		}
		if (method == Type296_A.field2258_b && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method2186_A(VariantUtils.ConvertTo<Rect2>(in P_1[0])));
			return true;
		}
		if (method == Type296_A.field2259_C && P_1.Count == 4)
		{
			P_2 = VariantUtils.CreateFrom<Vector2>(Method2187_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<Vector2>(in P_1[2]), VariantUtils.ConvertTo<float>(in P_1[3])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type296_A.field2255_A)
		{
			return true;
		}
		if (method == Type296_A.field2256_a)
		{
			return true;
		}
		if (method == Type296_A.field2257_B)
		{
			return true;
		}
		if (method == Type296_A.field2258_b)
		{
			return true;
		}
		if (method == Type296_A.field2259_C)
		{
			return true;
		}
		if (method == Type296_A.field2260_c)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type297_a.field2261_A)
		{
			LastArrow = VariantUtils.ConvertTo<Rect2>(in value);
			return true;
		}
		if (name == Type297_a.field2262_a)
		{
			LastPill = VariantUtils.ConvertTo<Rect2>(in value);
			return true;
		}
		if (name == Type297_a.field2263_B)
		{
			LastFrame = VariantUtils.ConvertTo<Rect2>(in value);
			return true;
		}
		if (name == Type297_a.field2264_b)
		{
			field2248_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type297_a.field2265_C)
		{
			field2253_A = VariantUtils.ConvertTo<StyleBoxFlat>(in value);
			return true;
		}
		if (name == Type297_a.field2266_c)
		{
			field2254_a = VariantUtils.ConvertTo<StyleBoxFlat>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		Rect2 from;
		if (name == Type297_a.field2261_A)
		{
			from = LastArrow;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type297_a.field2262_a)
		{
			from = LastPill;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type297_a.field2263_B)
		{
			from = LastFrame;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type297_a.field2264_b)
		{
			value = VariantUtils.CreateFrom(in field2248_A);
			return true;
		}
		if (name == Type297_a.field2265_C)
		{
			value = VariantUtils.CreateFrom(in field2253_A);
			return true;
		}
		if (name == Type297_a.field2266_c)
		{
			value = VariantUtils.CreateFrom(in field2254_a);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, Type297_a.field2264_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Rect2, Type297_a.field2261_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Rect2, Type297_a.field2262_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Rect2, Type297_a.field2263_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type297_a.field2265_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type297_a.field2266_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type297_a.field2261_A, Variant.From<Rect2>(LastArrow));
		P_0.AddProperty(Type297_a.field2262_a, Variant.From<Rect2>(LastPill));
		P_0.AddProperty(Type297_a.field2263_B, Variant.From<Rect2>(LastFrame));
		P_0.AddProperty(Type297_a.field2264_b, Variant.From(in field2248_A));
		P_0.AddProperty(Type297_a.field2265_C, Variant.From(in field2253_A));
		P_0.AddProperty(Type297_a.field2266_c, Variant.From(in field2254_a));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type297_a.field2261_A, out var value))
		{
			LastArrow = value.As<Rect2>();
		}
		if (P_0.TryGetProperty(Type297_a.field2262_a, out var value2))
		{
			LastPill = value2.As<Rect2>();
		}
		if (P_0.TryGetProperty(Type297_a.field2263_B, out var value3))
		{
			LastFrame = value3.As<Rect2>();
		}
		if (P_0.TryGetProperty(Type297_a.field2264_b, out var value4))
		{
			field2248_A = value4.As<float>();
		}
		if (P_0.TryGetProperty(Type297_a.field2265_C, out var value5))
		{
			field2253_A = value5.As<StyleBoxFlat>();
		}
		if (P_0.TryGetProperty(Type297_a.field2266_c, out var value6))
		{
			field2254_a = value6.As<StyleBoxFlat>();
		}
	}
}
