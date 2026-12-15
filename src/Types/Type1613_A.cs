using System;
using System.Runtime.CompilerServices;
using Godot;
using Recovered_B;
using Recovered_L;
using Recovered_c;
using Recovered_k;
using ServisJaya;

namespace Recovered_D;

public static class Type1613_A
{

	public static Type1446_h Method15099_A(Type920_g P_0, int P_1, Action P_2)
	{
		Type1446_h type1446_h = Type1419_p.Method14075_A(Type870_c.Method6859_A("Masuk dengan {0}", P_0.Label), BtnStyle.Cream, P_1, P_2);
		type1446_h.CustomMinimumSize = new Vector2(460f, 0f);
		if (P_0.Provider != "google")
		{
			return type1446_h;
		}
		float field14787_A = (float)P_1 * 1.3f;
		Control field14786_A = new Control
		{
			Name = "GoogleMark",
			MouseFilter = Control.MouseFilterEnum.Ignore
		};
		field14786_A.SetAnchorsPreset(Control.LayoutPreset.CenterLeft);
		field14786_A.OffsetLeft = 20f;
		field14786_A.OffsetRight = 20f + field14787_A;
		field14786_A.OffsetTop = (0f - field14787_A) * 0.5f - 2f;
		field14786_A.OffsetBottom = field14787_A * 0.5f - 2f;
		field14786_A.Draw += delegate
		{
			Vector2 vector = field14786_A.Size / 2f;
			field14786_A.DrawCircle(vector, field14787_A * 0.62f, Colors.White);
			float num = field14787_A * 0.72f;
			Method15100_A(field14786_A, new Rect2(vector - new Vector2(num, num) * 0.5f, new Vector2(num, num)));
		};
		type1446_h.AddChild(field14786_A, forceReadableName: false, Node.InternalMode.Disabled);
		return type1446_h;
	}

	private static void Method15100_A(CanvasItem P_0, Rect2 P_1)
	{
		Vector2 center = P_1.GetCenter();
		float num = Mathf.Min(P_1.Size.X, P_1.Size.Y) * 0.5f;
		float num2 = num * 0.42f;
		float radius = num - num2 * 0.5f;
		Color color = new Color("#EA4335");
		Color color2 = new Color("#FBBC05");
		Color color3 = new Color("#34A853");
		Color color4 = new Color("#4285F4");
		P_0.DrawArc(center, radius, Method15106_A(-46f), Method15106_A(30f), 16, color4, num2, antialiased: true);
		P_0.DrawArc(center, radius, Method15106_A(28f), Method15106_A(152f), 24, color3, num2, antialiased: true);
		P_0.DrawArc(center, radius, Method15106_A(150f), Method15106_A(212f), 16, color2, num2, antialiased: true);
		P_0.DrawArc(center, radius, Method15106_A(210f), Method15106_A(318f), 24, color, num2, antialiased: true);
		P_0.DrawColoredPolygon(new Vector2[3]
		{
			center + new Vector2(num * 0.2f, (0f - num2) * 0.5f),
			center + new Vector2(num * 1.1f, (0f - num2) * 0.5f),
			center + new Vector2(num * 1.1f, (0f - num) * 0.86f)
		}, Colors.White);
		P_0.DrawRect(new Rect2(center.X, center.Y - num2 * 0.5f, num * 0.98f, num2), color4);
	}

	public static HBoxContainer Method15101_A(string P_0, string P_1, Action P_2)
	{
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(16);
		hBoxContainer.AddChild(Type1419_p.Method14071_A(P_0, 48, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, Node.InternalMode.Disabled);
		if (!string.IsNullOrEmpty(P_1))
		{
			Label label = Type1419_p.Method14071_A(P_1, 24, Type1419_p.field13940_c, true, HorizontalAlignment.Left);
			label.SizeFlagsVertical = Control.SizeFlags.ShrinkEnd;
			hBoxContainer.AddChild(Type1419_p.Method14079_A(label, 0, 0, 0, 7), forceReadableName: false, Node.InternalMode.Disabled);
		}
		hBoxContainer.AddChild(Type1419_p.Method14080_A(0f, 0f, true), forceReadableName: false, Node.InternalMode.Disabled);
		if (P_2 != null)
		{
			Type1593_m type1593_m = new Type1593_m();
			type1593_m.A(P_2);
			hBoxContainer.AddChild(type1593_m, forceReadableName: false, Node.InternalMode.Disabled);
		}
		return hBoxContainer;
	}

	public static Control Method15102_A(string P_0)
	{
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(4);
		Label label = Type1419_p.Method14071_A(P_0.ToUpperInvariant(), 20, Type1419_p.field13940_c, true, HorizontalAlignment.Left);
		label.AddThemeFontOverride("font", Type1565_X.Method14827_A(Type1419_p.FontBold, 3));
		vBoxContainer.AddChild(label, forceReadableName: false, Node.InternalMode.Disabled);
		ColorRect colorRect = new ColorRect
		{
			Color = Type1419_p.field13943_E,
			CustomMinimumSize = new Vector2(54f, 5f),
			SizeFlagsHorizontal = Control.SizeFlags.ShrinkBegin
		};
		colorRect.MouseFilter = Control.MouseFilterEnum.Ignore;
		vBoxContainer.AddChild(colorRect, forceReadableName: false, Node.InternalMode.Disabled);
		return Type1419_p.Method14079_A(vBoxContainer, 0, 8, 0, 2);
	}

	public static Type1446_h Method15103_A(string P_0, BtnStyle P_1, int P_2, Type1472_V.Kind P_3, Action P_4, Color? P_5 = null)
	{
		Type1446_h type1446_h = Type1419_p.Method14075_A(P_0, P_1, P_2, P_4);
		Color item = Type1419_p.Method14063_A(P_1).font;
		float num = Mathf.Round((float)P_2 * 0.95f);
		Type1472_V type1472_V = new Type1472_V
		{
			field14189_A = P_3,
			field14190_A = (P_5 ?? item),
			field14191_A = num
		};
		type1472_V.SetAnchorsPreset(Control.LayoutPreset.CenterLeft);
		type1472_V.OffsetLeft = 26f;
		type1472_V.OffsetRight = 26f + num;
		type1472_V.OffsetTop = (0f - num) * 0.5f - 3f;
		type1472_V.OffsetBottom = num * 0.5f - 3f;
		type1446_h.AddChild(type1472_V, forceReadableName: false, Node.InternalMode.Disabled);
		return type1446_h;
	}

	public static Control Method15104_A()
	{
		return new ColorRect
		{
			Color = new Color(Type1419_p.field13939_C, 0.18f),
			CustomMinimumSize = new Vector2(2f, 0f),
			MouseFilter = Control.MouseFilterEnum.Ignore
		};
	}

	public static Control Method15105_A(Type1472_V.Kind P_0, float P_1, Color? P_2 = null, Color? P_3 = null)
	{
		return new Type1615_a
		{
			field14788_A = P_0,
			field14789_A = P_1,
			field14790_A = (P_2 ?? Type1419_p.field13951_I),
			field14791_a = (P_3 ?? Type1419_p.field13956_k)
		};
	}

	[CompilerGenerated]
	internal static float Method15106_A(float P_0)
	{
		return Mathf.DegToRad(P_0);
	}
}
