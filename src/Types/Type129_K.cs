using System;
using System.Collections.Generic;
using System.Text.Json;
using Godot;

namespace Recovered_A;

public sealed class Type129_K
{
	public const string field1398_A = "res://assets/data/bench_layout.json";

	public string field1399_a = "res://assets/models/bench_dev/bench_desk.glb";

	public Vector3 field1400_A = new Vector3(0f, 0.62f, 0.3f);

	public Vector3 field1401_a = new Vector3(0f, 0f, -0.02f);

	public float field1402_A = 40f;

	public float field1403_a = -12f;

	public float field1404_B = -4f;

	public float field1405_b;

	public Rect2 field1406_A = new Rect2(-0.17f, -0.14f, 0.4f, 0.32f);

	public Vector3 field1407_B = new Vector3(-0.45f, 0.8f, 0.25f);

	public Color field1408_A = new Color("#FFE2B8");

	public float field1409_C = 1.25f;

	public Color field1410_a = new Color("#C9D6F0");

	public float field1411_c = 0.35f;

	public Color field1412_B = new Color("#5A4A40");

	public bool field1413_A;

	public readonly Dictionary<string, Vector3> field1414_A = new Dictionary<string, Vector3>
	{
		["device"] = new Vector3(0f, 0f, 0f),
		["multimeter"] = new Vector3(0.3f, 0f, -0.02f),
		["organizer"] = new Vector3(0f, 0f, -0.3f),
		["jig"] = new Vector3(0f, 0f, 0.05f),
		["cover_rest"] = new Vector3(0.13f, 0f, 0f),
		["tool_rest"] = new Vector3(0.36f, 0f, 0.16f),
		["hand_l_rest"] = new Vector3(-0.22f, 0f, 0.26f),
		["hand_r_rest"] = new Vector3(0.22f, 0f, 0.26f)
	};

	private static readonly HashSet<string> field1415_A = new HashSet<string>();

	public Vector3 Method1122_A(string P_0)
	{
		if (P_0 != null && field1414_A.TryGetValue(P_0, out var value))
		{
			return value;
		}
		if (field1415_A.Add(P_0 ?? "<null>"))
		{
			GD.PushWarning("[Bench] unknown anchor '" + P_0 + "'");
		}
		return field1414_A["device"];
	}

	public bool Method1123_a(string P_0)
	{
		if (P_0 != null)
		{
			return field1414_A.ContainsKey(P_0);
		}
		return false;
	}

	public static Type129_K Method1124_B(string P_0 = "res://assets/data/bench_layout.json")
	{
		Type129_K type129_K = new Type129_K();
		try
		{
			if (!Type128_j.field1397_A)
			{
				if (FileAccess.FileExists(P_0))
				{
					using FileAccess fileAccess = FileAccess.Open(P_0, FileAccess.ModeFlags.Read);
					using JsonDocument jsonDocument = JsonDocument.Parse(fileAccess.GetAsText());
					type129_K.Method1125_A(jsonDocument.RootElement);
					type129_K.field1413_A = true;
				}
				else
				{
					GD.PushWarning("[Bench] bench_layout.json missing, using the built-in layout");
				}
			}
		}
		catch (Exception ex)
		{
			GD.PushWarning("[Bench] cannot read bench_layout.json: " + ex.Message);
		}
		type129_K.Method1126_A();
		return type129_K;
	}

	private void Method1125_A(JsonElement P_0)
	{
		if (P_0.ValueKind != JsonValueKind.Object)
		{
			return;
		}
		if (P_0.TryGetProperty("static", out var value) && value.ValueKind == JsonValueKind.String)
		{
			field1399_a = value.GetString();
		}
		if (P_0.TryGetProperty("camera", out var value2) && value2.ValueKind == JsonValueKind.Object)
		{
			if (Method1128_A(value2, "pos", out var vector))
			{
				field1400_A = vector;
			}
			if (Method1128_A(value2, "target", out var vector2))
			{
				field1401_a = vector2;
			}
			if (Method1127_A(value2, "fov", out var num) && num > 5f && num < 120f)
			{
				field1402_A = num;
			}
		}
		if (P_0.TryGetProperty("anchors", out var value3) && value3.ValueKind == JsonValueKind.Object)
		{
			foreach (JsonProperty item in value3.EnumerateObject())
			{
				if (Method1129_A(item.Value, out var value4))
				{
					field1414_A[item.Name] = value4;
				}
			}
		}
		if (Method1127_A(P_0, "cover_rest_yaw", out var num2))
		{
			field1403_a = num2;
		}
		if (Method1127_A(P_0, "multimeter_yaw", out var num3))
		{
			field1404_B = num3;
		}
		if (Method1127_A(P_0, "organizer_yaw", out var num4))
		{
			field1405_b = num4;
		}
		if (P_0.TryGetProperty("work_area", out var value5) && value5.ValueKind == JsonValueKind.Array && value5.GetArrayLength() >= 4)
		{
			float num5 = (float)value5[0].GetDouble();
			float num6 = (float)value5[1].GetDouble();
			float num7 = (float)value5[2].GetDouble();
			float num8 = (float)value5[3].GetDouble();
			if (num7 > num5 && num8 > num6)
			{
				field1406_A = new Rect2(num5, num6, num7 - num5, num8 - num6);
			}
		}
		if (P_0.TryGetProperty("light", out var value6) && value6.ValueKind == JsonValueKind.Object)
		{
			if (Method1128_A(value6, "key_dir", out var vector3) && vector3.LengthSquared() > 1E-06f)
			{
				field1407_B = vector3;
			}
			if (Method1130_A(value6, "key_color", out var color))
			{
				field1408_A = color;
			}
			if (Method1127_A(value6, "key_energy", out var num9))
			{
				field1409_C = num9;
			}
			if (Method1130_A(value6, "fill_color", out var color2))
			{
				field1410_a = color2;
			}
			if (Method1127_A(value6, "fill_energy", out var num10))
			{
				field1411_c = num10;
			}
			if (Method1130_A(value6, "ambient", out var color3))
			{
				field1412_B = color3;
			}
		}
	}

	private void Method1126_A()
	{
		Vector3 vector = field1414_A["device"];
		if (!field1414_A.ContainsKey("aside"))
		{
			field1414_A["aside"] = new Vector3(vector.X - 0.72f, 0f, vector.Z - 0.03f);
		}
	}

	private static bool Method1127_A(JsonElement P_0, string P_1, out float P_2)
	{
		P_2 = 0f;
		if (P_0.ValueKind != JsonValueKind.Object || !P_0.TryGetProperty(P_1, out var value) || value.ValueKind != JsonValueKind.Number)
		{
			return false;
		}
		P_2 = (float)value.GetDouble();
		return true;
	}

	private static bool Method1128_A(JsonElement P_0, string P_1, out Vector3 P_2)
	{
		P_2 = Vector3.Zero;
		if (P_0.ValueKind == JsonValueKind.Object && P_0.TryGetProperty(P_1, out var value))
		{
			return Method1129_A(value, out P_2);
		}
		return false;
	}

	private static bool Method1129_A(JsonElement P_0, out Vector3 P_1)
	{
		P_1 = Vector3.Zero;
		if (P_0.ValueKind != JsonValueKind.Array || P_0.GetArrayLength() < 3)
		{
			return false;
		}
		for (int i = 0; i < 3; i++)
		{
			if (P_0[i].ValueKind != JsonValueKind.Number)
			{
				return false;
			}
		}
		P_1 = new Vector3((float)P_0[0].GetDouble(), (float)P_0[1].GetDouble(), (float)P_0[2].GetDouble());
		return true;
	}

	private static bool Method1130_A(JsonElement P_0, string P_1, out Color P_2)
	{
		P_2 = Colors.White;
		if (P_0.ValueKind != JsonValueKind.Object || !P_0.TryGetProperty(P_1, out var value) || value.ValueKind != JsonValueKind.String)
		{
			return false;
		}
		string text = value.GetString();
		if (string.IsNullOrEmpty(text) || !Color.HtmlIsValid(text.AsSpan()))
		{
			return false;
		}
		P_2 = new Color(text);
		return true;
	}
}
