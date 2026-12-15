using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_c;
using Recovered_g;

namespace Recovered_a;

public class Type698_N : Control
{
	public class Type699_A : MethodName
	{
		public static readonly StringName field6524_A = "_Process";

		public static readonly StringName field6525_a = "Text";

		public static readonly StringName field6526_B = "Arrow";

		public static readonly StringName field6527_b = "_Draw";
	}

	public class Type700_a : PropertyName
	{
		public static readonly StringName field6528_A = "_game";

		public static readonly StringName field6529_a = "_t";
	}

	public class Type701_B : SignalName
	{
	}

	private ThermoGame field6521_A;

	private float field6522_A;

	private static readonly Color field6523_A = new Color(0.07f, 0.08f, 0.11f, 0.9f);

	public Type698_N()
		: this(null)
	{
	}

	public Type698_N(ThermoGame P_0)
	{
		field6521_A = P_0;
		base.Name = "ThermoOverlay";
		base.MouseFilter = MouseFilterEnum.Ignore;
		SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect, LayoutPresetMode.Minsize);
	}

	public override void _Process(double P_0)
	{
		field6522_A += (float)P_0;
		QueueRedraw();
	}

	private void Method5325_A(string P_0, Vector2 P_1, int P_2, Color P_3)
	{
		Font fontHeavy = Type1419_p.FontHeavy;
		Vector2 stringSize = fontHeavy.GetStringSize(P_0, HorizontalAlignment.Left, -1f, P_2, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal);
		Vector2 pos = new Vector2(P_1.X - stringSize.X * 0.5f, P_1.Y + stringSize.Y * 0.3f);
		DrawStringOutline(fontHeavy, pos, P_0, HorizontalAlignment.Left, -1f, P_2, 8, field6523_A, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
		DrawString(fontHeavy, pos, P_0, HorizontalAlignment.Left, -1f, P_2, P_3, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
	}

	private void Method5326_A(Vector2 P_0, Vector2 P_1, float P_2, Color P_3)
	{
		Vector2 vector = new Vector2(0f - P_1.Y, P_1.X);
		DrawColoredPolygon(new Vector2[3]
		{
			P_0 + P_1 * 5f,
			P_0 - P_1 * (P_2 + 6f) + vector * (P_2 * 0.72f + 4f),
			P_0 - P_1 * (P_2 + 6f) - vector * (P_2 * 0.72f + 4f)
		}, field6523_A);
		DrawColoredPolygon(new Vector2[3]
		{
			P_0,
			P_0 - P_1 * P_2 + vector * P_2 * 0.62f,
			P_0 - P_1 * P_2 - vector * P_2 * 0.62f
		}, P_3);
	}

	public override void _Draw()
	{
		ThermoGame thermoGame = field6521_A;
		if (thermoGame == null || !GodotObject.IsInstanceValid(thermoGame) || thermoGame.Ctx == null)
		{
			return;
		}
		ThermoGame.Stage state = thermoGame.State;
		if ((uint)(state - 3) > 3u)
		{
			return;
		}
		int dialIndex = thermoGame.DialIndex;
		ThermoGame.Type689_B now = thermoGame.Now;
		Vector2 vector = thermoGame.Ctx.Method638_B(thermoGame.Method5214_A(dialIndex, 0f));
		Vector2 vector2 = thermoGame.Ctx.Method638_B(thermoGame.Method5214_A(dialIndex, 10f)) - vector;
		float num = vector2.Length();
		if (num < 8f)
		{
			return;
		}
		vector2 /= num;
		Vector2 vector3 = new Vector2(0f - vector2.Y, vector2.X);
		if (vector3.Y < 0f)
		{
			vector3 = -vector3;
		}
		int num2 = ((num / 10f >= 34f) ? 1 : ((num / 10f >= 17f) ? 2 : 5));
		if (now.Warm)
		{
			for (int i = 0; i <= 4; i++)
			{
				Method5325_A((i % 2 == 0) ? (i * 5 / 2).ToString() : ThermoGame.Method5218_A((float)i * 2.5f), vector + vector2 * (num * (float)i / 4f) + vector3 * 34f, 20, Type1419_p.field13956_k);
			}
		}
		else
		{
			for (int j = 0; j <= 10; j += num2)
			{
				Method5325_A(j.ToString(), vector + vector2 * (num * (float)j / 10f) + vector3 * 34f, 22, Type1419_p.field13956_k);
			}
		}
		if (thermoGame.Logs)
		{
			foreach (Vector2 item in now.History)
			{
				Vector2 vector4 = vector + vector2 * (num * item.X / 10f) - vector3 * 30f;
				bool flag = Mathf.Abs(item.Y - now.Target) <= thermoGame.Tolerance;
				DrawCircle(vector4 + vector3 * 14f, 7f, field6523_A);
				DrawCircle(vector4 + vector3 * 14f, 5f, flag ? Type1419_p.field13945_F : Type1419_p.field13950_h);
				Method5325_A(Mathf.RoundToInt(item.Y) + "°", vector4 - vector3 * 8f, 20, flag ? Type1419_p.field13945_F : Type1419_p.field13950_h);
			}
		}
		if (thermoGame.Ghost && now.Tests > 0 && Mathf.Abs(now.Setting - now.Answer) > 0.05f && thermoGame.State == ThermoGame.Stage.Set)
		{
			Vector2 vector5 = vector + vector2 * (num * now.Answer / 10f);
			float num3 = 4f * Mathf.Sin(field6522_A * 5f);
			Method5326_A(vector5 - vector3 * (16f + num3), vector3, 20f, Type1419_p.field13945_F);
			Method5325_A(Type870_c.Method6855_b("ke sini"), vector5 - vector3 * (58f + num3), 22, Type1419_p.field13945_F);
		}
		Vector2 vector6 = vector + vector2 * (num * thermoGame.ShownSetting / 10f);
		if ((!thermoGame.Ghost || now.Tests <= 0 || !(Mathf.Abs(now.Setting - now.Answer) > 0.05f) || !(Mathf.Abs(now.Setting - now.Answer) < 0.9f)) && !thermoGame.Logs)
		{
			Method5325_A(ThermoGame.Method5218_A(now.Setting), vector6 - vector3 * 56f, 26, Type1419_p.field13943_E);
		}
		if (thermoGame.State != ThermoGame.Stage.Set)
		{
			return;
		}
		if (!thermoGame.Moved && !thermoGame.Dragging)
		{
			float num4 = 10f * Mathf.Sin(field6522_A * 4f);
			Method5326_A(vector6 + vector2 * (46f + num4), vector2, 18f, Type1419_p.field13943_E);
			Method5326_A(vector6 - vector2 * (46f + num4), -vector2, 18f, Type1419_p.field13943_E);
		}
		if (now.Tests == 0 || !now.Tested)
		{
			Vector2 vector7 = thermoGame.Ctx.Method638_B(thermoGame.LeverWorld);
			float num5 = 6f * Mathf.Abs(Mathf.Sin(field6522_A * 3.4f));
			Method5326_A(vector7 + new Vector2(0f, -22f + num5), Vector2.Down, 20f, Type1419_p.field13943_E);
			if (now.Tests == 0)
			{
				Method5325_A(Type1076_Y.Method10137_a(Type870_c.Method6855_b("Tekan tuas COOK")), vector7 + new Vector2(0f, -74f), 24, Type1419_p.field13943_E);
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(4)
		{
			new MethodInfo(Type699_A.field6524_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type699_A.field6525_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2, "centre", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "size", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "colour", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type699_A.field6526_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "tip", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2, "dir", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "size", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "colour", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type699_A.field6527_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type699_A.field6524_A && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type699_A.field6525_a && P_1.Count == 4)
		{
			Method5325_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<Vector2>(in P_1[1]), VariantUtils.ConvertTo<int>(in P_1[2]), VariantUtils.ConvertTo<Color>(in P_1[3]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type699_A.field6526_B && P_1.Count == 4)
		{
			Method5326_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<Vector2>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]), VariantUtils.ConvertTo<Color>(in P_1[3]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type699_A.field6527_b && P_1.Count == 0)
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
		if (method == Type699_A.field6524_A)
		{
			return true;
		}
		if (method == Type699_A.field6525_a)
		{
			return true;
		}
		if (method == Type699_A.field6526_B)
		{
			return true;
		}
		if (method == Type699_A.field6527_b)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type700_a.field6528_A)
		{
			field6521_A = VariantUtils.ConvertTo<ThermoGame>(in value);
			return true;
		}
		if (name == Type700_a.field6529_a)
		{
			field6522_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type700_a.field6528_A)
		{
			value = VariantUtils.CreateFrom(in field6521_A);
			return true;
		}
		if (name == Type700_a.field6529_a)
		{
			value = VariantUtils.CreateFrom(in field6522_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type700_a.field6528_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type700_a.field6529_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type700_a.field6528_A, Variant.From(in field6521_A));
		P_0.AddProperty(Type700_a.field6529_a, Variant.From(in field6522_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type700_a.field6528_A, out var value))
		{
			field6521_A = value.As<ThermoGame>();
		}
		if (P_0.TryGetProperty(Type700_a.field6529_a, out var value2))
		{
			field6522_A = value2.As<float>();
		}
	}
}
