using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_G;
using Recovered_c;

namespace Recovered_a;

public class Type596_L : Control
{
	public class Type597_A : MethodName
	{
		public static readonly StringName field5288_A = "_Process";

		public static readonly StringName field5289_a = "Text";

		public static readonly StringName field5290_B = "_Draw";
	}

	public class Type598_a : PropertyName
	{
		public static readonly StringName field5291_A = "_game";

		public static readonly StringName field5292_a = "_t";
	}

	public class Type599_B : SignalName
	{
	}

	private ShortGame field5285_A;

	private float field5286_A;

	private static readonly Color field5287_A = new Color(0.07f, 0.08f, 0.11f, 0.9f);

	public Type596_L()
		: this(null)
	{
	}

	public Type596_L(ShortGame P_0)
	{
		field5285_A = P_0;
		base.Name = "ShortOverlay";
		base.MouseFilter = MouseFilterEnum.Ignore;
		SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect, LayoutPresetMode.Minsize);
	}

	public override void _Process(double P_0)
	{
		field5286_A += (float)P_0;
		QueueRedraw();
	}

	private void Method4408_A(Vector2 P_0, string P_1, int P_2, Color P_3)
	{
		Font fontHeavy = Type1419_p.FontHeavy;
		Vector2 stringSize = fontHeavy.GetStringSize(P_1, HorizontalAlignment.Left, -1f, P_2, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal);
		Vector2 pos = new Vector2(P_0.X - stringSize.X * 0.5f, P_0.Y);
		DrawStringOutline(fontHeavy, pos, P_1, HorizontalAlignment.Left, -1f, P_2, 8, field5287_A, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
		DrawString(fontHeavy, pos, P_1, HorizontalAlignment.Left, -1f, P_2, P_3, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
	}

	public override void _Draw()
	{
		ShortGame field5293_A = field5285_A;
		if (field5293_A == null || !GodotObject.IsInstanceValid(field5293_A) || field5293_A.Ctx == null || field5293_A.State == ShortGame.Stage.Done)
		{
			return;
		}
		float num = 1f + 0.1f * Mathf.Sin(field5286_A * 6f);
		for (int i = 0; i < field5293_A.Spots.Count; i++)
		{
			ShortGame.Type581_a type581_a = field5293_A.Spots[i];
			Vector2 vector = field5293_A.Ctx.Method638_B(field5293_A.Method4310_A(i));
			if (field5293_A.Thermal && field5293_A.State == ShortGame.Stage.Hunt)
			{
				float num2 = field5293_A.Heat * type581_a.field5190_A;
				if (num2 > 0.04f)
				{
					Color c = new Color(1f, 0.82f, 0.2f).Lerp(new Color(1f, 0.16f, 0.1f), Mathf.Clamp((num2 - 0.4f) / 0.6f, 0f, 1f));
					for (int num3 = 3; num3 >= 1; num3--)
					{
						DrawCircle(vector, (14f + 16f * num2) * (float)num3 / 3f * num, new Color(c, 0.16f + 0.2f * num2));
					}
				}
			}
			Method4408_A(vector + new Vector2(0f, 34f), type581_a.field5188_A, 18, (i == field5293_A.Selected) ? Type1419_p.field13943_E : new Color(1f, 1f, 1f, 0.85f));
			if (i == field5293_A.Selected)
			{
				Color color = ((field5293_A.State == ShortGame.Stage.Hunt) ? Type1419_p.field13943_E : Type1419_p.field13947_G);
				DrawArc(vector, 24f * num, 0f, (float)Math.PI * 2f, 28, field5287_A, 8f, antialiased: true);
				DrawArc(vector, 24f * num, 0f, (float)Math.PI * 2f, 28, color, 4.5f, antialiased: true);
			}
		}
		if (field5293_A.State == ShortGame.Stage.Hunt && !field5293_A.Thermal && !field5293_A.Wiped && field5293_A.Current >= field5293_A.BandLo && !field5293_A.Wiping && field5293_A.Spots.Count > 0)
		{
			field5293_A.Ctx.Method638_B(field5293_A.Method4310_A(0));
			float num4 = field5293_A.Spots.Select((ShortGame.Type581_a P_0, int P_1) => field5293_A.Ctx.Method638_B(field5293_A.Method4310_A(P_1)).Y).Min();
			Method4408_A(new Vector2(field5293_A.Spots.Select((ShortGame.Type581_a P_0, int P_1) => field5293_A.Ctx.Method638_B(field5293_A.Method4310_A(P_1)).X).Average(), num4 - 54f), Type1076_Y.Method10137_a(Type870_c.Method6855_b("Tahan LMB, oles ke semua komponen")), 28, Type1419_p.field13943_E);
			float num5 = field5286_A * 0.5f % 1f * (float)(field5293_A.Spots.Count - 1);
			int num6 = Mathf.Clamp((int)num5, 0, field5293_A.Spots.Count - 2);
			Vector2 position = field5293_A.Ctx.Method638_B(field5293_A.Method4310_A(num6)).Lerp(field5293_A.Ctx.Method638_B(field5293_A.Method4310_A(num6 + 1)), num5 - (float)num6);
			DrawCircle(position, 13f, field5287_A);
			DrawCircle(position, 9f, Type1419_p.field13943_E);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(Type597_A.field5288_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type597_A.field5289_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "at", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "fs", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "c", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type597_A.field5290_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type597_A.field5288_A && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type597_A.field5289_a && P_1.Count == 4)
		{
			Method4408_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]), VariantUtils.ConvertTo<int>(in P_1[2]), VariantUtils.ConvertTo<Color>(in P_1[3]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type597_A.field5290_B && P_1.Count == 0)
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
		if (method == Type597_A.field5288_A)
		{
			return true;
		}
		if (method == Type597_A.field5289_a)
		{
			return true;
		}
		if (method == Type597_A.field5290_B)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type598_a.field5291_A)
		{
			field5285_A = VariantUtils.ConvertTo<ShortGame>(in value);
			return true;
		}
		if (name == Type598_a.field5292_a)
		{
			field5286_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type598_a.field5291_A)
		{
			value = VariantUtils.CreateFrom(in field5285_A);
			return true;
		}
		if (name == Type598_a.field5292_a)
		{
			value = VariantUtils.CreateFrom(in field5286_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type598_a.field5291_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type598_a.field5292_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type598_a.field5291_A, Variant.From(in field5285_A));
		P_0.AddProperty(Type598_a.field5292_a, Variant.From(in field5286_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type598_a.field5291_A, out var value))
		{
			field5285_A = value.As<ShortGame>();
		}
		if (P_0.TryGetProperty(Type598_a.field5292_a, out var value2))
		{
			field5286_A = value2.As<float>();
		}
	}
}
