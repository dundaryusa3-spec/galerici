using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Godot;
using Recovered_b;

namespace Recovered_A;

public static class Type108_h
{

	private static readonly Dictionary<string, Texture2D> field1265_A = new Dictionary<string, Texture2D>();

	public static Texture2D Method982_A(string P_0, bool P_1 = false)
	{
		if (string.IsNullOrEmpty(P_0))
		{
			return null;
		}
		string key = P_0 + (P_1 ? "|lift" : "");
		if (field1265_A.TryGetValue(key, out var value) && GodotObject.IsInstanceValid(value))
		{
			return value;
		}
		Texture2D texture2D = (Type128_j.field1397_A ? null : Type1080_A.Method10170_b(P_0));
		if (texture2D == null)
		{
			return null;
		}
		Texture2D texture2D2 = texture2D;
		try
		{
			Image image = texture2D.GetImage();
			if (image != null && !image.IsEmpty())
			{
				if (image.IsCompressed())
				{
					image.Decompress();
				}
				if (image.GetFormat() != Image.Format.Rgba8)
				{
					image.Convert(Image.Format.Rgba8);
				}
				Rect2I usedRect = image.GetUsedRect();
				if (usedRect.Size.X > 4 && usedRect.Size.Y > 4)
				{
					float num;
					Rect2I rect2I = Method984_A(image, usedRect, out num);
					int num2 = Mathf.Max(rect2I.Size.X, rect2I.Size.Y);
					int num3 = Mathf.Max(3, Mathf.RoundToInt((float)num2 * 0.05f));
					num2 += num3 * 2;
					Vector2I vector2I = rect2I.Position + rect2I.Size / 2;
					Rect2I srcRect = new Rect2I(vector2I.X - num2 / 2, vector2I.Y - num2 / 2, num2, num2).Intersection(new Rect2I(0, 0, image.GetWidth(), image.GetHeight()));
					Image image2 = Image.CreateEmpty(num2, num2, useMipmaps: false, Image.Format.Rgba8);
					image2.Fill(new Color(0f, 0f, 0f, 0f));
					image2.BlitRect(image, srcRect, srcRect.Position - new Vector2I(vector2I.X - num2 / 2, vector2I.Y - num2 / 2));
					bool flag = rect2I.Size.X < usedRect.Size.X - 2 || rect2I.Size.Y < usedRect.Size.Y - 2;
					int num4 = ((num < 0.05f) ? 3 : ((num < 0.1f) ? 2 : ((num < 0.17f) ? 1 : 0)));
					Method985_A(image2, num4, flag ? (num3 * 2) : 0, P_1);
					image2.GenerateMipmaps();
					texture2D2 = ImageTexture.CreateFromImage(image2);
				}
			}
		}
		catch (Exception ex)
		{
			GD.PushWarning("[Bench] icon " + P_0 + ": " + ex.Message);
		}
		field1265_A[key] = texture2D2;
		return texture2D2;
	}

	public static void Method983_A()
	{
		field1265_A.Clear();
	}

	private static Rect2I Method984_A(Image P_0, Rect2I P_1, out float P_2)
	{
		byte[] data = P_0.GetData();
		int width = P_0.GetWidth();
		int[] array = new int[P_1.Size.X];
		int[] array2 = new int[P_1.Size.Y];
		for (int i = 0; i < P_1.Size.Y; i++)
		{
			int num = ((P_1.Position.Y + i) * width + P_1.Position.X) * 4 + 3;
			int num2 = 0;
			while (num2 < P_1.Size.X)
			{
				if (data[num] > 96)
				{
					array[num2]++;
					array2[i]++;
				}
				num2++;
				num += 4;
			}
		}
		(int from, int to) tuple = Method989_A(array);
		int item = tuple.from;
		int item2 = tuple.to;
		(int from, int to) tuple2 = Method989_A(array2);
		int item3 = tuple2.from;
		int item4 = tuple2.to;
		int num3 = 0;
		for (int j = item; j < item2; j++)
		{
			num3 += array[j];
		}
		P_2 = (float)num3 / (float)Mathf.Max(1, P_1.Size.X * P_1.Size.Y);
		return new Rect2I(P_1.Position.X + item, P_1.Position.Y + item3, item2 - item, item4 - item3);
	}

	private static void Method985_A(Image P_0, int P_1, int P_2, bool P_3)
	{
		int width = P_0.GetWidth();
		int height = P_0.GetHeight();
		byte[] array = P_0.GetData();
		if (P_1 > 0)
		{
			array = Method986_A(array, width, height, P_1);
		}
		if (P_2 > 0)
		{
			for (int i = 0; i < height; i++)
			{
				for (int j = 0; j < width; j++)
				{
					int num = Mathf.Min(Mathf.Min(j, width - 1 - j), Mathf.Min(i, height - 1 - i));
					if (num < P_2)
					{
						int num2 = (i * width + j) * 4 + 3;
						float num3 = (float)num / (float)P_2;
						array[num2] = (byte)((float)(int)array[num2] * num3 * num3);
					}
				}
			}
		}
		if (P_3)
		{
			Method987_A(array);
		}
		P_0.SetData(width, height, useMipmaps: false, Image.Format.Rgba8, array);
	}

	private static byte[] Method986_A(byte[] P_0, int P_1, int P_2, int P_3)
	{
		byte[] array = (byte[])P_0.Clone();
		List<(int, int)> list = new List<(int, int)>();
		for (int i = -P_3; i <= P_3; i++)
		{
			for (int j = -P_3; j <= P_3; j++)
			{
				if ((j != 0 || i != 0) && j * j + i * i <= P_3 * P_3 + 1)
				{
					list.Add((j, i));
				}
			}
		}
		list.Sort(((int dx, int dy) a, (int dx, int dy) b) => (a.dx * a.dx + a.dy * a.dy).CompareTo(b.dx * b.dx + b.dy * b.dy));
		for (int num = 0; num < P_2; num++)
		{
			for (int num2 = 0; num2 < P_1; num2++)
			{
				int num3 = (num * P_1 + num2) * 4;
				int num4 = P_0[num3 + 3];
				int num5 = -1;
				if (num4 >= 250)
				{
					continue;
				}
				foreach (var item3 in list)
				{
					int item = item3.Item1;
					int item2 = item3.Item2;
					int num6 = num2 + item;
					int num7 = num + item2;
					if (num6 >= 0 && num7 >= 0 && num6 < P_1 && num7 < P_2)
					{
						int num8 = (num7 * P_1 + num6) * 4;
						if (P_0[num8 + 3] > num4 + 8)
						{
							num4 = P_0[num8 + 3];
							num5 = num8;
						}
					}
				}
				if (num5 >= 0)
				{
					array[num3] = P_0[num5];
					array[num3 + 1] = P_0[num5 + 1];
					array[num3 + 2] = P_0[num5 + 2];
					array[num3 + 3] = (byte)num4;
				}
			}
		}
		return array;
	}

	private static void Method987_A(byte[] P_0)
	{
		double num = 0.0;
		int num2 = 0;
		for (int i = 0; i + 3 < P_0.Length; i += 4)
		{
			if (P_0[i + 3] >= 128)
			{
				num += (double)Mathf.Max(P_0[i], Mathf.Max(P_0[i + 1], P_0[i + 2])) / 255.0;
				num2++;
			}
		}
		if (num2 == 0)
		{
			return;
		}
		float num3 = (float)(num / (double)num2);
		if (num3 >= 0.72f || num3 < 0.02f)
		{
			return;
		}
		float y = Mathf.Clamp(Mathf.Log(0.72f) / Mathf.Log(num3), 0.42f, 1f);
		byte[] array = new byte[256];
		for (int j = 0; j < 256; j++)
		{
			array[j] = (byte)Mathf.Clamp(Mathf.RoundToInt(Mathf.Pow((float)j / 255f, y) * 255f), 0, 255);
		}
		for (int k = 0; k + 3 < P_0.Length; k += 4)
		{
			if (P_0[k + 3] != 0)
			{
				int num4 = Mathf.Max(P_0[k], Mathf.Max(P_0[k + 1], P_0[k + 2]));
				if (num4 == 0)
				{
					P_0[k] = (P_0[k + 1] = (P_0[k + 2] = array[0]));
					continue;
				}
				float num5 = (float)(int)array[num4] / (float)num4;
				P_0[k] = (byte)Mathf.Min(255, Mathf.RoundToInt((float)(int)P_0[k] * num5));
				P_0[k + 1] = (byte)Mathf.Min(255, Mathf.RoundToInt((float)(int)P_0[k + 1] * num5));
				P_0[k + 2] = (byte)Mathf.Min(255, Mathf.RoundToInt((float)(int)P_0[k + 2] * num5));
			}
		}
	}

	[CompilerGenerated]
	internal static (int from, int to) Method989_A(int[] P_0)
	{
		int num = 0;
		foreach (int b in P_0)
		{
			num = Mathf.Max(num, b);
		}
		if (num < 24)
		{
			return (from: 0, to: P_0.Length);
		}
		int num2 = Mathf.Max(1, Mathf.RoundToInt((float)num * 0.09f));
		int num3 = Mathf.RoundToInt((float)P_0.Length * 0.34f);
		int j = 0;
		int num4 = P_0.Length;
		for (; j < num3 && P_0[j] <= num2; j++)
		{
		}
		while (P_0.Length - num4 < num3 && P_0[num4 - 1] <= num2)
		{
			num4--;
		}
		if ((float)j < (float)P_0.Length * 0.06f)
		{
			j = 0;
		}
		if ((float)(P_0.Length - num4) < (float)P_0.Length * 0.06f)
		{
			num4 = P_0.Length;
		}
		return (from: j, to: num4);
	}
}
