using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_c;
using Recovered_g;

namespace Recovered_a;

public class Type723_O : Control
{
	public class Type724_A : MethodName
	{
		public static readonly StringName field6985_A = "_Process";

		public static readonly StringName field6986_a = "RingRadius";

		public static readonly StringName field6987_B = "_Draw";
	}

	public class Type725_a : PropertyName
	{
		public static readonly StringName field6988_A = "_game";

		public static readonly StringName field6989_a = "_t";
	}

	public class Type726_B : SignalName
	{
	}

	private WindGame field6982_A;

	private float field6983_A;

	private static readonly Color field6984_A = new Color(0.07f, 0.08f, 0.11f, 0.9f);

	public Type723_O()
		: this(null)
	{
	}

	public Type723_O(WindGame P_0)
	{
		field6982_A = P_0;
		base.Name = "WindOverlay";
		base.MouseFilter = MouseFilterEnum.Ignore;
		SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect, LayoutPresetMode.Minsize);
	}

	public override void _Process(double P_0)
	{
		field6983_A += (float)P_0;
		QueueRedraw();
	}

	public static float Method5578_A(WindGame P_0)
	{
		return Mathf.Max(96f, P_0.HandleRadius * 1.75f * P_0.Ctx.Method640_C(P_0.HubWorld));
	}

	public override void _Draw()
	{
		if (field6982_A != null && GodotObject.IsInstanceValid(field6982_A) && field6982_A.Ctx != null && field6982_A.State == WindGame.Stage.Wind && !field6982_A.Cranking && !field6982_A.Locked && !(Mathf.Abs(field6982_A.Turns - (float)field6982_A.Target) <= field6982_A.Tolerance))
		{
			Vector2 vector = field6982_A.Ctx.Method638_B(field6982_A.HubWorld);
			float num = Method5578_A(field6982_A);
			float num2 = ((!field6982_A.Turned || field6982_A.Guide != null) ? 1f : 0.5f);
			for (int i = 0; i < 14; i++)
			{
				float num3 = (float)Math.PI * 2f * (float)i / 14f;
				float endAngle = num3 + 0.24683943f;
				DrawArc(vector, num, num3, endAngle, 8, new Color(field6984_A, field6984_A.A * num2), 10f, antialiased: true);
				DrawArc(vector, num, num3, endAngle, 8, new Color(Type1419_p.field13943_E, num2), 5f, antialiased: true);
			}
			float[] array = new float[2]
			{
				-(float)Math.PI / 2f,
				(float)Math.PI / 2f
			};
			foreach (float s in array)
			{
				Vector2 vector2 = vector + new Vector2(Mathf.Cos(s), Mathf.Sin(s)) * num;
				Vector2 vector3 = new Vector2(0f - Mathf.Sin(s), Mathf.Cos(s));
				Vector2 vector4 = new Vector2(Mathf.Cos(s), Mathf.Sin(s));
				DrawColoredPolygon(new Vector2[3]
				{
					vector2 + vector3 * 26f,
					vector2 - vector3 * 8f + vector4 * 19f,
					vector2 - vector3 * 8f - vector4 * 19f
				}, new Color(field6984_A, field6984_A.A * num2));
				DrawColoredPolygon(new Vector2[3]
				{
					vector2 + vector3 * 19f,
					vector2 - vector3 * 4f + vector4 * 13f,
					vector2 - vector3 * 4f - vector4 * 13f
				}, new Color(Type1419_p.field13943_E, num2));
			}
			float s2 = field6983_A * 2.6f;
			Vector2 position = vector + new Vector2(Mathf.Cos(s2), Mathf.Sin(s2)) * num;
			DrawCircle(position, 15f, new Color(field6984_A, field6984_A.A * num2));
			DrawCircle(position, 11f, new Color(Type1419_p.field13943_E, num2));
			if (!(num2 < 1f))
			{
				string text = Type1076_Y.Method10137_a(Type870_c.Method6855_b("Seret melingkar"));
				Font fontHeavy = Type1419_p.FontHeavy;
				Vector2 stringSize = fontHeavy.GetStringSize(text, HorizontalAlignment.Left, -1f, 28, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal);
				Vector2 pos = new Vector2(vector.X - stringSize.X * 0.5f, vector.Y - num - 26f);
				DrawStringOutline(fontHeavy, pos, text, HorizontalAlignment.Left, -1f, 28, 9, field6984_A, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
				DrawString(fontHeavy, pos, text, HorizontalAlignment.Left, -1f, 28, Type1419_p.field13943_E, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(Type724_A.field6985_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type724_A.field6986_a, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "g", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(Type724_A.field6987_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type724_A.field6985_A && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type724_A.field6986_a && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method5578_A(VariantUtils.ConvertTo<WindGame>(in P_1[0])));
			return true;
		}
		if (method == Type724_A.field6987_B && P_1.Count == 0)
		{
			_Draw();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method5582_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type724_A.field6986_a && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method5578_A(VariantUtils.ConvertTo<WindGame>(in P_1[0])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type724_A.field6985_A)
		{
			return true;
		}
		if (method == Type724_A.field6986_a)
		{
			return true;
		}
		if (method == Type724_A.field6987_B)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type725_a.field6988_A)
		{
			field6982_A = VariantUtils.ConvertTo<WindGame>(in value);
			return true;
		}
		if (name == Type725_a.field6989_a)
		{
			field6983_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type725_a.field6988_A)
		{
			value = VariantUtils.CreateFrom(in field6982_A);
			return true;
		}
		if (name == Type725_a.field6989_a)
		{
			value = VariantUtils.CreateFrom(in field6983_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type725_a.field6988_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type725_a.field6989_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type725_a.field6988_A, Variant.From(in field6982_A));
		P_0.AddProperty(Type725_a.field6989_a, Variant.From(in field6983_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type725_a.field6988_A, out var value))
		{
			field6982_A = value.As<WindGame>();
		}
		if (P_0.TryGetProperty(Type725_a.field6989_a, out var value2))
		{
			field6983_A = value2.As<float>();
		}
	}
}
