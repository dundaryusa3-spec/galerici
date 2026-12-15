using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Godot;
using Recovered_b;

namespace Recovered_c;

public static class Type1565_X
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct Type1566_A
	{
		public int field14611_A;

		public float field14612_A;

		public List<Vector2> field14613_A;
	}

	private static readonly Dictionary<(Font, int), Font> field14608_A = new Dictionary<(Font, int), Font>();

	private static readonly Dictionary<string, Texture2D> field14609_A = new Dictionary<string, Texture2D>();

	private static readonly Dictionary<Texture2D, Rect2> field14610_A = new Dictionary<Texture2D, Rect2>();

	public static Font Method14827_A(Font P_0, int P_1)
	{
		if (P_0 == null)
		{
			return null;
		}
		if (field14608_A.TryGetValue((P_0, P_1), out var value))
		{
			return value;
		}
		FontVariation fontVariation = new FontVariation
		{
			SpacingGlyph = P_1
		};
		if (P_0 is FontVariation fontVariation2)
		{
			fontVariation.BaseFont = fontVariation2.BaseFont;
			fontVariation.VariationOpentype = fontVariation2.VariationOpentype;
		}
		else
		{
			fontVariation.BaseFont = P_0;
		}
		field14608_A[(P_0, P_1)] = fontVariation;
		return fontVariation;
	}

	public static Vector2 Method14828_A(float P_0)
	{
		return new Vector2(Mathf.Cos(P_0), Mathf.Sin(P_0));
	}

	public static Texture2D Method14829_A(string P_0)
	{
		if (string.IsNullOrEmpty(P_0))
		{
			return null;
		}
		if (field14609_A.TryGetValue(P_0, out var value))
		{
			return value;
		}
		value = Type1080_A.Method10170_b(Type1082_a.Method10182_A(P_0));
		field14609_A[P_0] = value;
		return value;
	}

	public static void Method14830_A(CanvasItem P_0, Vector2[] P_1, Color P_2)
	{
		if (P_1 != null && P_1.Length >= 3)
		{
			P_0.DrawColoredPolygon(P_1, P_2);
			Vector2[] array = new Vector2[P_1.Length + 1];
			P_1.CopyTo(array, 0);
			array[^1] = P_1[0];
			P_0.DrawPolyline(array, P_2, 1.2f, antialiased: true);
		}
	}

	public static Vector2[] Method14831_A(Rect2 P_0, float P_1, int P_2 = 5)
	{
		Type1566_A type1566_A = default(Type1566_A);
		type1566_A.field14611_A = P_2;
		type1566_A.field14612_A = P_1;
		type1566_A.field14612_A = Mathf.Max(0.01f, Mathf.Min(type1566_A.field14612_A, Mathf.Min(P_0.Size.X, P_0.Size.Y) * 0.5f));
		type1566_A.field14613_A = new List<Vector2>((type1566_A.field14611_A + 1) * 4);
		Method14843_A(new Vector2(P_0.End.X - type1566_A.field14612_A, P_0.Position.Y + type1566_A.field14612_A), -(float)Math.PI / 2f, ref type1566_A);
		Method14843_A(new Vector2(P_0.End.X - type1566_A.field14612_A, P_0.End.Y - type1566_A.field14612_A), 0f, ref type1566_A);
		Method14843_A(new Vector2(P_0.Position.X + type1566_A.field14612_A, P_0.End.Y - type1566_A.field14612_A), (float)Math.PI / 2f, ref type1566_A);
		Method14843_A(new Vector2(P_0.Position.X + type1566_A.field14612_A, P_0.Position.Y + type1566_A.field14612_A), (float)Math.PI, ref type1566_A);
		if (type1566_A.field14613_A.Count > 1)
		{
			Vector2 vector = type1566_A.field14613_A[0];
			List<Vector2> list = type1566_A.field14613_A;
			if (vector.DistanceSquaredTo(list[list.Count - 1]) < 0.01f)
			{
				type1566_A.field14613_A.RemoveAt(type1566_A.field14613_A.Count - 1);
			}
		}
		return type1566_A.field14613_A.ToArray();
	}

	public static void Method14832_A(CanvasItem P_0, Rect2 P_1, float P_2, Color P_3)
	{
		if (!(P_1.Size.X < 0.5f) && !(P_1.Size.Y < 0.5f))
		{
			if (P_2 < 1.5f || P_1.Size.X < 4f || P_1.Size.Y < 4f)
			{
				P_0.DrawRect(P_1, P_3);
			}
			else
			{
				Method14830_A(P_0, Method14831_A(P_1, P_2), P_3);
			}
		}
	}

	public static Vector2[] Method14833_A(Vector2 P_0, Vector2 P_1, float P_2, float P_3, float P_4)
	{
		Vector2 vector = new Vector2(0f - P_1.Y, P_1.X) * (P_4 * 0.5f);
		return new Vector2[4]
		{
			P_0 + P_1 * P_2 - vector,
			P_0 + P_1 * P_3 - vector,
			P_0 + P_1 * P_3 + vector,
			P_0 + P_1 * P_2 + vector
		};
	}

	public static void Method14834_A(CanvasItem P_0, Texture2D P_1, Vector2 P_2, float P_3, Color? P_4 = null)
	{
		if (P_1 == null)
		{
			P_0.DrawCircle(P_2, P_3 * 0.28f, new Color(1f, 1f, 1f, 0.1f), filled: true, -1f, antialiased: true);
		}
		else
		{
			P_0.DrawTextureRect(P_1, new Rect2(P_2 - new Vector2(P_3, P_3) * 0.5f, new Vector2(P_3, P_3)), tile: false, P_4 ?? Colors.White);
		}
	}

	public static Rect2 Method14835_A(Texture2D P_0)
	{
		if (P_0 == null)
		{
			return default(Rect2);
		}
		if (field14610_A.TryGetValue(P_0, out var value))
		{
			return value;
		}
		value = new Rect2(Vector2.Zero, P_0.GetSize());
		try
		{
			Image image = P_0.GetImage();
			if (image != null && !image.IsEmpty())
			{
				if (image.IsCompressed())
				{
					image.Decompress();
				}
				Rect2I usedRect = image.GetUsedRect();
				if (usedRect.Size.X > 0 && usedRect.Size.Y > 0)
				{
					value = new Rect2(usedRect.Position, usedRect.Size);
				}
			}
		}
		catch (Exception ex)
		{
			GD.PushWarning("[Menus] cannot measure icon: " + ex.Message);
		}
		field14610_A[P_0] = value;
		return value;
	}

	public static void Method14836_a(CanvasItem P_0, Texture2D P_1, Vector2 P_2, float P_3, Color? P_4 = null)
	{
		if (P_1 == null)
		{
			P_0.DrawCircle(P_2, P_3 * 0.28f, new Color(1f, 1f, 1f, 0.1f), filled: true, -1f, antialiased: true);
			return;
		}
		Rect2 srcRect = Method14835_A(P_1);
		float num = Mathf.Max(srcRect.Size.X, srcRect.Size.Y);
		if (!(num < 1f))
		{
			Vector2 vector = srcRect.Size * (P_3 / num);
			P_0.DrawTextureRectRegion(P_1, new Rect2(P_2 - vector * 0.5f, vector), srcRect, P_4 ?? Colors.White);
		}
	}

	public static float Method14837_A(CanvasItem P_0, Font P_1, string P_2, Vector2 P_3, int P_4, Color P_5)
	{
		if (string.IsNullOrEmpty(P_2))
		{
			return 0f;
		}
		float y = P_3.Y + (P_1.GetAscent(P_4) - P_1.GetDescent(P_4)) * 0.5f;
		P_0.DrawString(P_1, new Vector2(P_3.X, y), P_2, HorizontalAlignment.Left, -1f, P_4, P_5, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
		return P_1.GetStringSize(P_2, HorizontalAlignment.Left, -1f, P_4, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal).X;
	}

	public static void Method14838_a(CanvasItem P_0, Font P_1, string P_2, Vector2 P_3, int P_4, Color P_5)
	{
		if (!string.IsNullOrEmpty(P_2))
		{
			Type1419_p.Method14093_A(P_0, P_1, P_2, P_3, P_4, P_5);
		}
	}

	public static float Method14839_A(Font P_0, string P_1, int P_2)
	{
		if (!string.IsNullOrEmpty(P_1))
		{
			return P_0.GetStringSize(P_1, HorizontalAlignment.Left, -1f, P_2, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal).X;
		}
		return 0f;
	}

	public static void Method14840_A(CanvasItem P_0, Vector2 P_1, string P_2, int P_3, Color P_4, Color P_5, float P_6 = 9f, float P_7 = 0f)
	{
		Font fontBold = Type1419_p.FontBold;
		float num = Method14839_A(fontBold, P_2, P_3) + P_6 * 2f;
		if (P_7 <= 0f)
		{
			P_7 = P_3 + 10;
		}
		Rect2 rect = new Rect2(P_1.X - num * 0.5f, P_1.Y - P_7 * 0.5f, num, P_7);
		Method14832_A(P_0, new Rect2(rect.Position + new Vector2(0f, 2f), rect.Size), 5f, new Color(0f, 0f, 0f, 0.22f));
		Method14832_A(P_0, rect, 5f, P_4);
		Method14838_a(P_0, fontBold, P_2, P_1 + new Vector2(0f, -1f), P_3, P_5);
	}

	public static void Method14841_A(CanvasItem P_0, Rect2 P_1, Color P_2, Color P_3, Color P_4)
	{
		float num = P_1.Size.X * 0.48f;
		Method14832_A(P_0, new Rect2(P_1.Position + new Vector2(0f, P_1.Size.Y * 0.03f), P_1.Size), num, new Color(0f, 0f, 0f, 0.25f));
		Method14832_A(P_0, P_1, num, P_2);
		float y = P_1.Position.Y + P_1.Size.Y * 0.42f;
		float num2 = P_1.Position.X + P_1.Size.X * 0.5f;
		List<Vector2> list = new List<Vector2>();
		Vector2 vector = new Vector2(P_1.Position.X + num, P_1.Position.Y + num);
		for (int i = 0; i <= 10; i++)
		{
			list.Add(vector + Method14828_A((float)Math.PI + (float)Math.PI / 2f * (float)i / 10f) * num);
		}
		list.Add(new Vector2(num2, P_1.Position.Y));
		list.Add(new Vector2(num2, y));
		list.Add(new Vector2(P_1.Position.X, y));
		Method14830_A(P_0, list.ToArray(), P_3);
		float num3 = Mathf.Max(2f, P_1.Size.X * 0.035f);
		P_0.DrawLine(new Vector2(P_1.Position.X + num3, y), new Vector2(P_1.End.X - num3, y), P_4, num3, antialiased: true);
		P_0.DrawLine(new Vector2(num2, P_1.Position.Y + num3), new Vector2(num2, y), P_4, num3, antialiased: true);
		Rect2 rect = new Rect2(num2 - P_1.Size.X * 0.07f, P_1.Position.Y + P_1.Size.Y * 0.13f, P_1.Size.X * 0.14f, P_1.Size.Y * 0.2f);
		Method14832_A(P_0, rect.Grow(num3), rect.Size.X, P_2);
		Method14832_A(P_0, rect, rect.Size.X * 0.5f, P_4);
	}

	[CompilerGenerated]
	private static void Method14843_A(Vector2 P_0, float P_1, ref Type1566_A P_2)
	{
		for (int i = 0; i <= P_2.field14611_A; i++)
		{
			Vector2 item = P_0 + Method14828_A(P_1 + (float)Math.PI / 2f * (float)i / (float)P_2.field14611_A) * P_2.field14612_A;
			if (P_2.field14613_A.Count > 0)
			{
				List<Vector2> list = P_2.field14613_A;
				if (item.DistanceSquaredTo(list[list.Count - 1]) < 0.01f)
				{
					continue;
				}
			}
			P_2.field14613_A.Add(item);
		}
	}
}
