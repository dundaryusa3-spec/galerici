using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using Godot;
using Recovered_B;

namespace Recovered_d;

public sealed class Type2220_g
{

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct Type2224_b
	{
		public Type2220_g field17946_A;
	}

	public const string field17920_A = "res://assets/data/shop_layout.json";

	public const string field17921_a = "res://assets/data/shop_layout_kios.json";

	public const string field17922_B = "res://assets/data/shop_layout_loft.json";

	public string field17923_b = "full";

	public bool field17924_A;

	public string field17925_C = "res://assets/models/shop/shop_static.glb";

	public Aabb field17926_A = new Aabb(new Vector3(-2.6f, -0.3f, -3.2f), new Vector3(15.2f, 3.3f, 10.4f));

	public Vector3 field17927_A = new Vector3(6f, 0.9f, 1.7f);

	public float field17928_A = 10.4f;

	public Dictionary<string, Type2214_d> field17929_A = new Dictionary<string, Type2214_d>();

	public List<Type2215_E> field17930_A = new List<Type2215_E>();

	public Dictionary<string, List<Type2216_e>> field17931_A = new Dictionary<string, List<Type2216_e>>();

	public List<Type2217_F> field17932_A = new List<Type2217_F>();

	public List<Type2218_f> field17933_A = new List<Type2218_f>();

	public List<Type2219_G> field17934_A = new List<Type2219_G>();

	public Dictionary<string, Vector3> field17935_A = new Dictionary<string, Vector3>();

	public Dictionary<string, Aabb> field17936_A = new Dictionary<string, Aabb>();

	public Dictionary<string, List<Rect2>> field17937_A = new Dictionary<string, List<Rect2>>();

	public Type2213_D field17938_A;

	private static readonly HashSet<string> field17939_A = new HashSet<string>();

	public bool IsKios => field17923_b == "kios";

	public bool IsLoft => field17923_b == "loft";

	public int BaseSeatCount => field17930_A.FindAll((Type2215_E P_0) => P_0.field17900_a == null).Count;

	public static string Method18695_A(Type867_b P_0)
	{
		if (P_0 == null || P_0.Stage != 0)
		{
			return "res://assets/data/shop_layout.json";
		}
		return "res://assets/data/shop_layout_kios.json";
	}

	public Type2214_d Method18698_A(string P_0)
	{
		if (P_0 != null && field17929_A.TryGetValue(P_0, out var value))
		{
			return value;
		}
		if (field17939_A.Add(P_0 ?? "<null>"))
		{
			GD.PushWarning("[Layout] unknown marker '" + P_0 + "'");
		}
		if (!field17929_A.TryGetValue("door_in", out var value2))
		{
			return new Type2214_d
			{
				field17894_A = P_0,
				field17895_A = new Vector3(1f, 0f, 4f),
				field17896_A = 90f
			};
		}
		return value2;
	}

	public bool Method18699_a(string P_0)
	{
		if (P_0 != null)
		{
			return field17929_A.ContainsKey(P_0);
		}
		return false;
	}

	public Type2214_d Method18700_A(int P_0)
	{
		return Method18698_A("queue_" + Mathf.Clamp(P_0, 0, 2));
	}

	public Type2216_e Method18701_A(string P_0, int P_1)
	{
		if (!field17931_A.TryGetValue(P_0, out var value) || value.Count == 0)
		{
			return null;
		}
		if (P_1 < 0 || P_1 >= value.Count)
		{
			return null;
		}
		return value[P_1];
	}

	public Type2217_F Method18702_B(string P_0)
	{
		return field17932_A.Find((Type2217_F type2217_F) => type2217_F.field17904_A == P_0);
	}

	public List<Type2215_E> Method18703_A(Func<string, bool> P_0)
	{
		List<Type2215_E> list = new List<Type2215_E>();
		foreach (Type2215_E item in field17930_A)
		{
			if (item.field17900_a == null)
			{
				list.Add(item);
			}
		}
		foreach (Type2215_E item2 in field17930_A)
		{
			if (item2.field17900_a != null && P_0(item2.field17900_a))
			{
				list.Add(item2);
			}
		}
		return list;
	}

	public int Method18705_b(string P_0)
	{
		return field17930_A.FindAll((Type2215_E type2215_E) => type2215_E.field17900_a == P_0).Count;
	}

	public string[] Method18706_A()
	{
		return field17930_A.ConvertAll((Type2215_E P_0) => P_0.field17900_a).ToArray();
	}

	public string[] Method18707_C(string P_0)
	{
		if (!field17931_A.TryGetValue(P_0, out var value))
		{
			return Array.Empty<string>();
		}
		return value.ConvertAll((Type2216_e type2216_e) => type2216_e.field17903_A).ToArray();
	}

	public static Type2220_g Method18708_A(string P_0, bool P_1)
	{
		if (P_1)
		{
			return Method18709_c(P_0);
		}
		try
		{
			if (FileAccess.FileExists(P_0))
			{
				using FileAccess fileAccess = FileAccess.Open(P_0, FileAccess.ModeFlags.Read);
				Type2220_g type2220_g = Method18714_D(fileAccess.GetAsText());
				if (type2220_g != null)
				{
					return type2220_g;
				}
			}
		}
		catch (Exception ex)
		{
			GD.PushWarning("[Layout] cannot read " + P_0 + ": " + ex.Message);
		}
		GD.PushWarning("[Layout] " + P_0 + " is missing: an empty floor");
		return new Type2220_g
		{
			field17923_b = "loft",
			field17924_A = true,
			field17925_C = "",
			field17926_A = new Aabb(new Vector3(-0.4f, -0.3f, -3.2f), new Vector3(13.2f, 3.3f, 10f))
		};
	}

	public static Type2220_g Method18709_c(string P_0 = "res://assets/data/shop_layout.json")
	{
		try
		{
			if (FileAccess.FileExists(P_0))
			{
				using FileAccess fileAccess = FileAccess.Open(P_0, FileAccess.ModeFlags.Read);
				Type2220_g type2220_g = Method18714_D(fileAccess.GetAsText());
				if (type2220_g != null && type2220_g.field17938_A != null && type2220_g.field17929_A.Count > 0)
				{
					type2220_g.Method18715_a();
					return type2220_g;
				}
				GD.PushWarning("[Layout] shop_layout.json incomplete, using built-in layout");
			}
		}
		catch (Exception ex)
		{
			GD.PushWarning("[Layout] cannot read shop_layout.json: " + ex.Message);
		}
		return Method18716_B();
	}

	private static Vector3 Method18710_A(JsonElement P_0, Vector3 P_1)
	{
		if (P_0.ValueKind != JsonValueKind.Array || P_0.GetArrayLength() < 3)
		{
			return P_1;
		}
		return new Vector3(P_0[0].GetSingle(), P_0[1].GetSingle(), P_0[2].GetSingle());
	}

	private static float Method18711_A(JsonElement P_0, string P_1, float P_2)
	{
		if (P_0.ValueKind != JsonValueKind.Object || !P_0.TryGetProperty(P_1, out var value) || value.ValueKind != JsonValueKind.Number)
		{
			return P_2;
		}
		return value.GetSingle();
	}

	private static string Method18712_A(JsonElement P_0, string P_1, string P_2 = null)
	{
		if (P_0.ValueKind != JsonValueKind.Object || !P_0.TryGetProperty(P_1, out var value) || value.ValueKind != JsonValueKind.String)
		{
			return P_2;
		}
		return value.GetString();
	}

	private static Vector3 Method18713_A(JsonElement P_0, string P_1 = "pos")
	{
		if (P_0.ValueKind != JsonValueKind.Object || !P_0.TryGetProperty(P_1, out var value))
		{
			return Vector3.Zero;
		}
		return Method18710_A(value, Vector3.Zero);
	}

	public static Type2220_g Method18714_D(string P_0)
	{
		using JsonDocument jsonDocument = JsonDocument.Parse(P_0, new JsonDocumentOptions
		{
			CommentHandling = JsonCommentHandling.Skip,
			AllowTrailingCommas = true
		});
		JsonElement rootElement = jsonDocument.RootElement;
		Type2220_g type2220_g = new Type2220_g();
		type2220_g.field17923_b = Method18712_A(rootElement, "stage", type2220_g.field17923_b);
		type2220_g.field17925_C = Method18712_A(rootElement, "static", type2220_g.field17925_C);
		if (rootElement.TryGetProperty("bounds", out var value))
		{
			Vector3 vector = Method18713_A(value, "min");
			Vector3 vector2 = Method18713_A(value, "max");
			type2220_g.field17926_A = new Aabb(vector, vector2 - vector);
		}
		if (rootElement.TryGetProperty("camera", out var value2))
		{
			type2220_g.field17927_A = Method18713_A(value2, "focus");
			type2220_g.field17928_A = Method18711_A(value2, "size", type2220_g.field17928_A);
		}
		if (rootElement.TryGetProperty("markers", out var value3) && value3.ValueKind == JsonValueKind.Object)
		{
			foreach (JsonProperty item in value3.EnumerateObject())
			{
				type2220_g.field17929_A[item.Name] = new Type2214_d
				{
					field17894_A = item.Name,
					field17895_A = Method18713_A(item.Value),
					field17896_A = Method18711_A(item.Value, "yaw", 0f)
				};
			}
		}
		if (rootElement.TryGetProperty("seats", out var value4) && value4.ValueKind == JsonValueKind.Array)
		{
			foreach (JsonElement item2 in value4.EnumerateArray())
			{
				type2220_g.field17930_A.Add(new Type2215_E
				{
					field17897_A = Method18712_A(item2, "id", "seat_" + type2220_g.field17930_A.Count),
					field17898_A = Method18713_A(item2),
					field17899_A = Method18711_A(item2, "yaw", 0f),
					field17900_a = Method18712_A(item2, "upgrade")
				});
			}
		}
		if (rootElement.TryGetProperty("slots", out var value5) && value5.ValueKind == JsonValueKind.Object)
		{
			foreach (JsonProperty item3 in value5.EnumerateObject())
			{
				List<Type2216_e> list = new List<Type2216_e>();
				if (item3.Value.ValueKind == JsonValueKind.Array)
				{
					foreach (JsonElement item4 in item3.Value.EnumerateArray())
					{
						list.Add(new Type2216_e
						{
							field17901_A = Method18713_A(item4),
							field17902_A = Method18711_A(item4, "yaw", 0f),
							field17903_A = Method18712_A(item4, "upgrade")
						});
					}
				}
				type2220_g.field17931_A[item3.Name] = list;
			}
		}
		if (rootElement.TryGetProperty("dynamic", out var value6) && value6.ValueKind == JsonValueKind.Array)
		{
			foreach (JsonElement item5 in value6.EnumerateArray())
			{
				type2220_g.field17932_A.Add(new Type2217_F
				{
					field17904_A = Method18712_A(item5, "id"),
					field17905_a = Method18712_A(item5, "model"),
					field17906_A = Method18713_A(item5),
					field17907_A = Method18711_A(item5, "yaw", 0f),
					field17908_a = Method18711_A(item5, "open_yaw", 100f),
					field17909_B = Method18711_A(item5, "seat_h", 0f)
				});
			}
		}
		if (rootElement.TryGetProperty("upgrades", out var value7) && value7.ValueKind == JsonValueKind.Array)
		{
			foreach (JsonElement item6 in value7.EnumerateArray())
			{
				type2220_g.field17933_A.Add(new Type2218_f
				{
					field17910_A = Method18712_A(item6, "upgrade"),
					field17911_a = Method18712_A(item6, "model"),
					field17912_A = Method18713_A(item6),
					field17913_A = Method18711_A(item6, "yaw", 0f)
				});
			}
		}
		if (rootElement.TryGetProperty("lights", out var value8) && value8.ValueKind == JsonValueKind.Array)
		{
			foreach (JsonElement item7 in value8.EnumerateArray())
			{
				Type2219_G type2219_G = new Type2219_G
				{
					field17914_A = Method18712_A(item7, "id"),
					field17915_a = Method18712_A(item7, "kind", "tube"),
					field17916_A = Method18713_A(item7),
					field17918_A = Method18711_A(item7, "energy", 1f),
					field17919_a = Method18711_A(item7, "range", 6f)
				};
				string text = Method18712_A(item7, "color");
				if (!string.IsNullOrEmpty(text))
				{
					try
					{
						type2219_G.field17917_A = new Color(text);
					}
					catch
					{
					}
				}
				type2220_g.field17934_A.Add(type2219_G);
			}
		}
		if (rootElement.TryGetProperty("fx", out var value9) && value9.ValueKind == JsonValueKind.Object)
		{
			foreach (JsonProperty item8 in value9.EnumerateObject())
			{
				type2220_g.field17935_A[item8.Name] = Method18710_A(item8.Value, Vector3.Zero);
			}
		}
		if (rootElement.TryGetProperty("spots", out var value10) && value10.ValueKind == JsonValueKind.Object)
		{
			foreach (JsonProperty item9 in value10.EnumerateObject())
			{
				Vector3 vector3 = Method18713_A(item9.Value, "min");
				Vector3 vector4 = Method18713_A(item9.Value, "max");
				type2220_g.field17936_A[item9.Name] = new Aabb(vector3, vector4 - vector3).Abs();
			}
		}
		if (rootElement.TryGetProperty("lanes", out var value11) && value11.ValueKind == JsonValueKind.Object)
		{
			foreach (JsonProperty item10 in value11.EnumerateObject())
			{
				List<Rect2> list2 = new List<Rect2>();
				if (item10.Value.ValueKind == JsonValueKind.Array)
				{
					foreach (JsonElement item11 in item10.Value.EnumerateArray())
					{
						if (item11.ValueKind == JsonValueKind.Array && item11.GetArrayLength() >= 4)
						{
							list2.Add(new Rect2(item11[0].GetSingle(), item11[1].GetSingle(), item11[2].GetSingle() - item11[0].GetSingle(), item11[3].GetSingle() - item11[1].GetSingle()).Abs());
						}
					}
				}
				type2220_g.field17937_A[item10.Name] = list2;
			}
		}
		if (rootElement.TryGetProperty("nav", out var value12) && value12.ValueKind == JsonValueKind.Object && value12.TryGetProperty("rows_data", out var value13))
		{
			List<string> list3 = new List<string>();
			foreach (JsonElement item12 in value13.EnumerateArray())
			{
				list3.Add(item12.GetString() ?? "");
			}
			int num = (int)Method18711_A(value12, "cols", (list3.Count > 0) ? list3[0].Length : 0);
			int num2 = (int)Method18711_A(value12, "rows", list3.Count);
			type2220_g.field17938_A = Type2213_D.Method18677_A(Method18711_A(value12, "cell", 0.2f), Method18711_A(value12, "min_x", -2.6f), Method18711_A(value12, "min_z", -3.2f), num, num2, list3);
		}
		return type2220_g;
	}

	private void Method18715_a()
	{
		Type2220_g type2220_g = Method18716_B();
		foreach (KeyValuePair<string, Type2214_d> item in type2220_g.field17929_A)
		{
			if (!field17929_A.ContainsKey(item.Key))
			{
				GD.PushWarning("[Layout] marker '" + item.Key + "' missing in shop_layout.json, using default");
				field17929_A[item.Key] = item.Value;
			}
		}
		foreach (KeyValuePair<string, List<Type2216_e>> item2 in type2220_g.field17931_A)
		{
			if (!field17931_A.TryGetValue(item2.Key, out var value) || value.Count == 0)
			{
				GD.PushWarning("[Layout] slot group '" + item2.Key + "' missing in shop_layout.json, using default");
				field17931_A[item2.Key] = item2.Value;
			}
		}
		if (field17930_A.Count == 0)
		{
			field17930_A = type2220_g.field17930_A;
		}
		if (field17934_A.Count == 0)
		{
			field17934_A = type2220_g.field17934_A;
		}
	}

	public static Type2220_g Method18716_B()
	{
		Type2224_b type2224_b = default(Type2224_b);
		type2224_b.field17946_A = new Type2220_g
		{
			field17924_A = true
		};
		Method18719_A("spawn_n", -1.4f, -0.6f, 0f, ref type2224_b);
		Method18719_A("spawn_s", -1.4f, 7f, 180f, ref type2224_b);
		Method18719_A("door_out", -0.9f, 4f, 90f, ref type2224_b);
		Method18719_A("door_in", 0.75f, 4f, 90f, ref type2224_b);
		Method18719_A("queue_0", 3.3f, 3.45f, 180f, ref type2224_b);
		Method18719_A("queue_1", 3.3f, 4.25f, 180f, ref type2224_b);
		Method18719_A("queue_2", 3.3f, 5f, 180f, ref type2224_b);
		Method18719_A("kasir_stand", 2.6f, 1.6f, 0f, ref type2224_b);
		Method18719_A("player_counter", 3.9f, 1.6f, 0f, ref type2224_b);
		Method18719_A("asisten_shelf_front", 4.9f, 0.95f, 180f, ref type2224_b);
		Method18719_A("asisten_shelf_work", 7.35f, -1.5f, 270f, ref type2224_b);
		Method18719_A("asisten_idle", 7.6f, 1.6f, 180f, ref type2224_b);
		Method18719_A("bench_stand", 9.8f, -1.75f, 180f, ref type2224_b);
		Method18719_A("shelf_queue_spot", 7.35f, -0.8f, 270f, ref type2224_b);
		Method18719_A("shelf_done_spot", 3.6f, 0.95f, 180f, ref type2224_b);
		Method18719_A("dispenser_spot", 3.15f, 5.4f, 0f, ref type2224_b);
		Method18719_A("fridge_spot", 11.9f, -1.9f, 180f, ref type2224_b);
		Method18719_A("window_spot", 0.8f, 2.1f, 270f, ref type2224_b);
		float[] array = new float[4] { 3.9f, 4.5f, 5.1f, 5.7f };
		for (int i = 0; i < 4; i++)
		{
			type2224_b.field17946_A.field17930_A.Add(new Type2215_E
			{
				field17897_A = "seat_" + i,
				field17898_A = new Vector3(array[i], 0.45f, 5.9f),
				field17899_A = 180f
			});
		}
		type2224_b.field17946_A.field17930_A.Add(new Type2215_E
		{
			field17897_A = "seat_4",
			field17898_A = new Vector3(1.05f, 0.45f, 5.25f),
			field17899_A = 90f
		});
		type2224_b.field17946_A.field17930_A.Add(new Type2215_E
		{
			field17897_A = "seat_5",
			field17898_A = new Vector3(2.45f, 0.45f, 5.9f),
			field17899_A = 180f
		});
		type2224_b.field17946_A.field17931_A["counter"] = new List<Type2216_e>
		{
			new Type2216_e
			{
				field17901_A = new Vector3(3.3f, 1f, 2.55f),
				field17902_A = 0f
			}
		};
		List<Type2216_e> list = new List<Type2216_e>();
		for (int j = 0; j < 6; j++)
		{
			list.Add(new Type2216_e
			{
				field17901_A = new Vector3(6.67f, (j < 3) ? 0.68f : 1.22f, -2.7f + (float)(j % 3) * 0.95f),
				field17902_A = 90f
			});
		}
		type2224_b.field17946_A.field17931_A["queue"] = list;
		List<Type2216_e> list2 = new List<Type2216_e>();
		for (int k = 0; k < 6; k++)
		{
			list2.Add(new Type2216_e
			{
				field17901_A = new Vector3(2.95f + (float)(k % 3) * 0.95f, (k < 3) ? 0.64f : 1.14f, 0.3f),
				field17902_A = 0f
			});
		}
		type2224_b.field17946_A.field17931_A["done"] = list2;
		type2224_b.field17946_A.field17931_A["bench"] = new List<Type2216_e>
		{
			new Type2216_e
			{
				field17901_A = new Vector3(9.8f, 0.82f, -2.6f),
				field17902_A = 0f
			}
		};
		type2224_b.field17946_A.field17932_A.Add(new Type2217_F
		{
			field17904_A = "door",
			field17905_a = "res://assets/models/arch/door_leaf.glb",
			field17906_A = new Vector3(-0.1f, 0f, 3.5f),
			field17907_A = 270f,
			field17908_a = 360f
		});
		type2224_b.field17946_A.field17932_A.Add(new Type2217_F
		{
			field17904_A = "clock",
			field17905_a = "res://assets/models/workshop/wall_clock.glb",
			field17906_A = new Vector3(11.75f, 2.1f, -3f),
			field17907_A = 0f
		});
		type2224_b.field17946_A.field17932_A.Add(new Type2217_F
		{
			field17904_A = "office_chair",
			field17905_a = "res://assets/models/workshop/office_chair.glb",
			field17906_A = new Vector3(9.6f, 0f, -1.8f),
			field17907_A = 180f
		});
		Method18720_A("tube_chalk", "tube", 1.45f, 2.6f, 0.3f, 1f, 6f, ref type2224_b);
		Method18720_A("tube_shelf", "tube", 4.2f, 2.7f, 0.3f, 1f, 6f, ref type2224_b);
		Method18720_A("tube_store", "tube", 0.3f, 2.6f, 0.9f, 0.8f, 5f, ref type2224_b);
		Method18720_A("tube_bench", "tube", 9.9f, 2.65f, -2.7f, 1f, 6f, ref type2224_b);
		Method18720_A("bench_strip", "strip", 9.9f, 1.25f, -2.75f, 1.4f, 3.5f, ref type2224_b);
		type2224_b.field17946_A.field17935_A["solder_smoke"] = new Vector3(9.3f, 0.95f, -2.7f);
		Type2213_D type2213_D = new Type2213_D(0.2f, -2.6f, -3.2f, 76, 52);
		type2213_D.Method18684_A(0.1f, 0.1f, 6.4f, 6.3f, true);
		type2213_D.Method18684_A(6.4f, -2.9f, 12.3f, 4.3f, true);
		type2213_D.Method18684_A(-2.5f, -0.7f, -0.3f, 7.1f, true);
		type2213_D.Method18684_A(-0.4f, 3.6f, 0.2f, 4.4f, true);
		type2213_D.Method18684_A(1.45f, 2.1f, 5.15f, 3f, false);
		type2213_D.Method18684_A(2.6f, 0f, 5.9f, 0.65f, false);
		type2213_D.Method18684_A(6.4f, -3f, 7.05f, 0.05f, false);
		type2213_D.Method18684_A(8.4f, -3f, 11.2f, -2.1f, false);
		type2213_D.Method18684_A(11.5f, -3f, 12.4f, -1.4f, false);
		type2213_D.Method18684_A(3.6f, 5.55f, 6f, 6.3f, false);
		type2213_D.Method18684_A(0.7f, 4.95f, 1.4f, 5.6f, false);
		type2213_D.Method18684_A(1.45f, 5.55f, 3.35f, 6.3f, false);
		type2213_D.Method18684_A(6.5f, 0.2f, 7f, 1.45f, false);
		type2213_D.Method18684_A(10f, 2.9f, 11.8f, 3.95f, false);
		type2213_D.Method18684_A(-1.7f, 1.4f, -0.3f, 2.8f, false);
		type2224_b.field17946_A.field17938_A = type2213_D;
		return type2224_b.field17946_A;
	}

	[CompilerGenerated]
	private static void Method18719_A(string P_0, float P_1, float P_2, float P_3, ref Type2224_b P_4)
	{
		P_4.field17946_A.field17929_A[P_0] = new Type2214_d
		{
			field17894_A = P_0,
			field17895_A = new Vector3(P_1, 0f, P_2),
			field17896_A = P_3
		};
	}

	[CompilerGenerated]
	private static void Method18720_A(string P_0, string P_1, float P_2, float P_3, float P_4, float P_5, float P_6, ref Type2224_b P_7)
	{
		P_7.field17946_A.field17934_A.Add(new Type2219_G
		{
			field17914_A = P_0,
			field17915_a = P_1,
			field17916_A = new Vector3(P_2, P_3, P_4),
			field17918_A = P_5,
			field17919_a = P_6
		});
	}
}
