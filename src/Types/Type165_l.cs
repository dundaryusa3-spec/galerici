using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Godot;
using Recovered_b;

namespace Recovered_A;

public static class Type165_l
{

	public static float field1503_A = 0.5f;

	public static float field1504_a = 0.95f;

	public static float field1505_B = 0.3f;

	public static float field1506_b = 0.42f;

	public static float field1507_C = 0.62f;

	public static float field1508_c = 0.64f;

	public static float field1509_D = 2.3f;

	public static float field1510_d = 1.1f;

	public static float field1511_E = 0.85f;

	public static float field1512_e = 0.5f;

	public static float field1513_F = 0.75f;

	public static float field1514_f = 0.58f;

	public static float field1515_G = 0.8f;

	public static float field1516_g = 0.93f;

	public static Color field1517_A = new Color(0.93f, 0.85f, 0.83f);

	private static readonly Dictionary<(ulong, int), StandardMaterial3D> field1518_A = new Dictionary<(ulong, int), StandardMaterial3D>();

	public static void Method1333_A(Node3D P_0)
	{
		if (!(field1515_G >= 0.999f) || !(field1516_g >= 0.999f))
		{
			Method1335_A(P_0, 1, delegate(Color color)
			{
				color.ToHsv(out var hue, out var saturation, out var value);
				return (hue < 0.045f || hue > 0.105f || saturation < 0.5f || saturation > 0.7f || value < 0.33f) ? ((Color?)null) : new Color?(Color.FromHsv(hue, saturation * field1515_G, value * field1516_g, color.A));
			});
		}
	}

	public static void Method1334_a(Node3D P_0)
	{
		if (!(field1517_A.R >= 0.999f) || !(field1517_A.G >= 0.999f) || !(field1517_A.B >= 0.999f))
		{
			Method1335_A(P_0, 2, delegate(Color color)
			{
				color.ToHsv(out var hue, out var saturation, out var value);
				return (hue < 0.04f || hue > 0.095f || saturation < 0.18f || saturation > 0.48f || value < 0.78f) ? ((Color?)null) : new Color?(new Color(color.R * field1517_A.R, color.G * field1517_A.G, color.B * field1517_A.B, color.A));
			});
		}
	}

	private static void Method1335_A(Node3D P_0, int P_1, Func<Color, Color?> P_2)
	{
		if (P_0 == null)
		{
			return;
		}
		foreach (MeshInstance3D item in P_0.Method10164_A<MeshInstance3D>())
		{
			if (item.Mesh == null)
			{
				continue;
			}
			for (int i = 0; i < item.Mesh.GetSurfaceCount(); i++)
			{
				if (item.GetSurfaceOverrideMaterial(i) != null || !(item.Mesh.SurfaceGetMaterial(i) is StandardMaterial3D { EmissionEnabled: false } standardMaterial3D))
				{
					continue;
				}
				(ulong, int) key = (standardMaterial3D.GetInstanceId(), P_1);
				if (!field1518_A.TryGetValue(key, out var value) || (value != null && !GodotObject.IsInstanceValid(value)))
				{
					value = null;
					Color? color = P_2(standardMaterial3D.AlbedoColor);
					if (color.HasValue)
					{
						Color valueOrDefault = color.GetValueOrDefault();
						value = (StandardMaterial3D)standardMaterial3D.Duplicate();
						value.AlbedoColor = valueOrDefault;
					}
					field1518_A[key] = value;
				}
				if (value != null)
				{
					item.SetSurfaceOverrideMaterial(i, value);
				}
			}
		}
	}

	public static void Method1336_A()
	{
		field1518_A.Clear();
	}
}
