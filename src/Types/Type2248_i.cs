using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using Godot;
using Recovered_B;

namespace Recovered_d;

public static class Type2248_i
{
	public static float field18661_A = 1f;

	public static float field18662_a = 1f;

	public static float field18663_B = 1f;

	public static float field18664_b = 1.3f;

	public static float field18665_C = 1f;

	public static float field18666_c = 1f;

	public static float field18667_D = 1f;

	public static float field18668_d = 40f;

	public static float field18669_E = 62f;

	public static float field18670_e = 0.9f;

	public static float field18671_F = 20f;

	public static float field18672_f = -14f;

	public static float field18673_G = 0.95f;

	public static float field18674_g = 1.3f;

	public static float field18675_H = 1f;

	public static float field18676_h = 1f;

	public static float field18677_I = 2.6f;

	public static float field18678_i = 1f;

	public static Color field18679_A = new Color("#525461");

	public static float field18680_J = 1f;

	public static float field18681_j = 1f;

	public static float field18682_K = 5.5f;

	public static float field18683_k = 1.06f;

	public static float field18684_L = 1.08f;

	public static float field18685_l = 1f;

	public static float field18686_M = 0.55f;

	public static float field18687_m = 1f;

	public static float field18688_N = 0.16f;

	public static float field18689_n = 2.4f;

	public static float field18690_O = 0.85f;

	public static float field18691_o = 0.42f;

	public static int field18692_A = 0;

	public static float field18693_P = 0.035f;

	public static float field18694_p = 1.4f;

	public static float field18695_Q = 2.2f;

	public static float field18696_q = 1.4f;

	public static int field18697_a = 0;

	public static int field18698_B = 0;

	public static int field18699_b = 0;

	public static float field18700_R = 0f;

	public static int field18701_C = -1;

	public static int field18702_c = 0;

	public static int field18703_D = -1;

	public static int field18704_d = -1;

	public static int field18705_E = -1;

	public static int field18706_e = -1;

	public static int field18707_F = -1;

	public static int field18708_f = -1;

	public static int field18709_G = -1;

	public static int field18710_g = -1;

	public static int field18711_H = -1;

	public static int field18712_h = -1;

	public static float field18713_r = 1f;

	public static float field18714_S = 1f;

	public static int field18715_I = 7;

	public static float field18716_s = 1f;

	public static float field18717_T = -1f;

	public static float field18718_t = -1f;

	public static int field18719_i = -1;

	public static bool Method19053_A(string P_0, string P_1)
	{
		FieldInfo field = typeof(Type2248_i).GetField(P_0, BindingFlags.IgnoreCase | BindingFlags.Static | BindingFlags.Public);
		if (field == null)
		{
			return false;
		}
		try
		{
			if (field.FieldType == typeof(int))
			{
				field.SetValue(null, int.Parse(P_1, CultureInfo.InvariantCulture));
			}
			else if (field.FieldType == typeof(float))
			{
				field.SetValue(null, float.Parse(P_1, CultureInfo.InvariantCulture));
			}
			else
			{
				if (!(field.FieldType == typeof(Color)))
				{
					return false;
				}
				field.SetValue(null, new Color(P_1));
			}
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public static string[] Method19054_A()
	{
		List<string> list = new List<string>(Type1045_v.Extra);
		string environmentVariable = System.Environment.GetEnvironmentVariable("SJ_ARGS");
		if (!string.IsNullOrWhiteSpace(environmentVariable))
		{
			list.AddRange(environmentVariable.Split(' ', StringSplitOptions.RemoveEmptyEntries));
		}
		return list.ToArray();
	}

	public static string Method19055_A(string[] P_0)
	{
		string text = "";
		if (P_0 == null)
		{
			return text;
		}
		for (int i = 0; i + 1 < P_0.Length; i++)
		{
			if (P_0[i].StartsWith("--") && Method19053_A(P_0[i].Substring(2), P_0[i + 1]))
			{
				text = text + " " + P_0[i].Substring(2) + "=" + P_0[i + 1];
			}
		}
		return text.Trim();
	}
}
