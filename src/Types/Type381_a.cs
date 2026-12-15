using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_c;
using Recovered_f;

namespace Recovered_a;

public class Type381_a : Control
{
	public class Type382_A : MethodName
	{
		public static readonly StringName field3285_A = "_Process";

		public static readonly StringName field3286_a = "Text";

		public static readonly StringName field3287_B = "_Draw";

		public static readonly StringName field3288_b = "DieHalfPx";

		public static readonly StringName field3289_C = "DrawGauge";
	}

	public class Type383_a : PropertyName
	{
		public static readonly StringName field3290_A = "_game";

		public static readonly StringName field3291_a = "_t";
	}

	public class Type384_B : SignalName
	{
	}

	private PasteGame field3282_A;

	private float field3283_A;

	private static readonly Color field3284_A = new Color(0.07f, 0.08f, 0.11f, 0.9f);

	public Type381_a()
		: this(null)
	{
	}

	public Type381_a(PasteGame P_0)
	{
		field3282_A = P_0;
		base.Name = "PasteOverlay";
		base.MouseFilter = MouseFilterEnum.Ignore;
		SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect, LayoutPresetMode.Minsize);
	}

	public override void _Process(double P_0)
	{
		field3283_A += (float)P_0;
		QueueRedraw();
	}

	private void Method2878_A(Vector2 P_0, string P_1, int P_2, Color P_3)
	{
		Font fontHeavy = Type1419_p.FontHeavy;
		Vector2 stringSize = fontHeavy.GetStringSize(P_1, HorizontalAlignment.Left, -1f, P_2, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal);
		Vector2 pos = new Vector2(P_0.X - stringSize.X * 0.5f, P_0.Y);
		DrawStringOutline(fontHeavy, pos, P_1, HorizontalAlignment.Left, -1f, P_2, 9, field3284_A, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
		DrawString(fontHeavy, pos, P_1, HorizontalAlignment.Left, -1f, P_2, P_3, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
	}

	public override void _Draw()
	{
		PasteGame pasteGame = field3282_A;
		if (pasteGame == null || !GodotObject.IsInstanceValid(pasteGame) || pasteGame.Ctx == null)
		{
			return;
		}
		float num = 1f + 0.12f * Mathf.Sin(field3283_A * 6f);
		switch (pasteGame.State)
		{
		case PasteGame.Stage.Loosen:
		{
			for (int k = 0; k < pasteGame.ScrewCount; k++)
			{
				if (!pasteGame.Method2750_B(k))
				{
					Vector2 center2 = pasteGame.Ctx.Method638_B(pasteGame.Method2748_A(k));
					DrawArc(center2, 22f * num, 0f, (float)Math.PI * 2f, 24, field3284_A, 7f, antialiased: true);
					DrawArc(center2, 22f * num, 0f, (float)Math.PI * 2f, 24, Type1419_p.field13943_E, 4f, antialiased: true);
				}
			}
			break;
		}
		case PasteGame.Stage.Tighten:
		{
			int num2 = ((pasteGame.Round < pasteGame.Rounds) ? 1 : 2);
			for (int i = 0; i < pasteGame.ScrewCount; i++)
			{
				Vector2 vector = pasteGame.Ctx.Method638_B(pasteGame.Method2748_A(i));
				bool flag = pasteGame.Method2749_a(i) >= num2;
				if (pasteGame.Arrow && i == pasteGame.NextScrew)
				{
					DrawArc(vector, 24f * num, 0f, (float)Math.PI * 2f, 24, field3284_A, 8f, antialiased: true);
					DrawArc(vector, 24f * num, 0f, (float)Math.PI * 2f, 24, Type1419_p.field13943_E, 5f, antialiased: true);
				}
				if (pasteGame.Badges)
				{
					Vector2 vector2 = (vector - pasteGame.Ctx.Method638_B(pasteGame.DieWorld)).Normalized();
					Vector2 vector3 = vector + vector2 * 40f;
					DrawCircle(vector3, 19f, field3284_A);
					DrawCircle(vector3, 16f, flag ? Type1419_p.field13945_F : Type1419_p.field13956_k);
					Font fontHeavy = Type1419_p.FontHeavy;
					string text = (i + 1).ToString();
					DrawString(fontHeavy, vector3 + new Vector2((0f - fontHeavy.GetStringSize(text, HorizontalAlignment.Left, -1f, 24, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal).X) * 0.5f, 9f), text, HorizontalAlignment.Left, -1f, 24, new Color("#1B2230"), TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
				}
			}
			break;
		}
		case PasteGame.Stage.Clean:
			if (pasteGame.Marks && pasteGame.Wiped && !pasteGame.Wiping)
			{
				for (int j = 0; j < pasteGame.CellCount; j++)
				{
					if (!(pasteGame.Method2769_b(j) <= 0f))
					{
						Vector2 center = pasteGame.Ctx.Method638_B(pasteGame.Method2770_C(j));
						DrawArc(center, 13f * num, 0f, (float)Math.PI * 2f, 16, field3284_A, 6f, antialiased: true);
						DrawArc(center, 13f * num, 0f, (float)Math.PI * 2f, 16, Type1419_p.field13947_G, 3f, antialiased: true);
					}
				}
			}
			if (!pasteGame.Wiped)
			{
				Method2878_A(pasteGame.Ctx.Method638_B(pasteGame.DieWorld) + new Vector2(0f, 0f - Method2880_A(pasteGame) - 26f), Type1076_Y.Method10137_a(Type870_c.Method6855_b("Tahan LMB, gosok bolak-balik")), 28, Type1419_p.field13943_E);
			}
			break;
		case PasteGame.Stage.Dose:
			if (pasteGame.Gauge)
			{
				Method2881_a(pasteGame);
			}
			if (pasteGame.Amount <= 0f)
			{
				Method2878_A(pasteGame.Ctx.Method638_B(pasteGame.DieWorld) + new Vector2(0f, 0f - Method2880_A(pasteGame) - 26f), Type1076_Y.Method10137_a(Type870_c.Method6855_b("Tahan LMB di tengah chip")), 28, Type1419_p.field13943_E);
			}
			break;
		case PasteGame.Stage.Lift:
		case PasteGame.Stage.Lower:
			break;
		}
	}

	private static float Method2880_A(PasteGame P_0)
	{
		return P_0.Ctx.Method638_B(P_0.DieWorld).DistanceTo(P_0.Ctx.Method638_B(P_0.DieEdge));
	}

	private void Method2881_a(PasteGame P_0)
	{
		Vector2 vector = P_0.Ctx.Method638_B(P_0.DieWorld);
		float num = Method2880_A(P_0);
		Rect2 rect = new Rect2(vector.X - num - 54f - 26f, vector.Y - 115f, 26f, 230f);
		DrawRect(rect.Grow(5f), field3284_A);
		float num2 = rect.End.Y - 230f * P_0.ZoneLo;
		float num3 = rect.End.Y - 230f * P_0.ZoneHi;
		DrawRect(new Rect2(rect.Position.X, num2, 26f, rect.End.Y - num2), Type1419_p.field13943_E);
		DrawRect(new Rect2(rect.Position.X, num3, 26f, num2 - num3), Type1419_p.field13945_F);
		DrawRect(new Rect2(rect.Position.X, rect.Position.Y, 26f, num3 - rect.Position.Y), Type1419_p.field13947_G);
		float y = rect.End.Y - 230f * Mathf.Clamp(P_0.Amount, 0f, 1f);
		DrawLine(new Vector2(rect.Position.X - 10f, y), new Vector2(rect.End.X + 10f, y), field3284_A, 9f);
		DrawLine(new Vector2(rect.Position.X - 9f, y), new Vector2(rect.End.X + 9f, y), Colors.White, 5f);
		Method2878_A(new Vector2(rect.GetCenter().X, rect.Position.Y - 14f), Type870_c.Method6855_b("PASTA"), 22, Type1419_p.field13943_E);
		Method2878_A(new Vector2(rect.Position.X - 44f, (num2 + num3) * 0.5f + 8f), Type870_c.Method6855_b("PAS"), 22, Type1419_p.field13945_F);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(5)
		{
			new MethodInfo(Type382_A.field3285_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type382_A.field3286_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "at", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "fs", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "c", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type382_A.field3287_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type382_A.field3288_b, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "g", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(Type382_A.field3289_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "g", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type382_A.field3285_A && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type382_A.field3286_a && P_1.Count == 4)
		{
			Method2878_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]), VariantUtils.ConvertTo<int>(in P_1[2]), VariantUtils.ConvertTo<Color>(in P_1[3]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type382_A.field3287_B && P_1.Count == 0)
		{
			_Draw();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type382_A.field3288_b && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method2880_A(VariantUtils.ConvertTo<PasteGame>(in P_1[0])));
			return true;
		}
		if (method == Type382_A.field3289_C && P_1.Count == 1)
		{
			Method2881_a(VariantUtils.ConvertTo<PasteGame>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method2884_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type382_A.field3288_b && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method2880_A(VariantUtils.ConvertTo<PasteGame>(in P_1[0])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type382_A.field3285_A)
		{
			return true;
		}
		if (method == Type382_A.field3286_a)
		{
			return true;
		}
		if (method == Type382_A.field3287_B)
		{
			return true;
		}
		if (method == Type382_A.field3288_b)
		{
			return true;
		}
		if (method == Type382_A.field3289_C)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type383_a.field3290_A)
		{
			field3282_A = VariantUtils.ConvertTo<PasteGame>(in value);
			return true;
		}
		if (name == Type383_a.field3291_a)
		{
			field3283_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type383_a.field3290_A)
		{
			value = VariantUtils.CreateFrom(in field3282_A);
			return true;
		}
		if (name == Type383_a.field3291_a)
		{
			value = VariantUtils.CreateFrom(in field3283_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type383_a.field3290_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type383_a.field3291_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type383_a.field3290_A, Variant.From(in field3282_A));
		P_0.AddProperty(Type383_a.field3291_a, Variant.From(in field3283_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type383_a.field3290_A, out var value))
		{
			field3282_A = value.As<PasteGame>();
		}
		if (P_0.TryGetProperty(Type383_a.field3291_a, out var value2))
		{
			field3283_A = value2.As<float>();
		}
	}
}
