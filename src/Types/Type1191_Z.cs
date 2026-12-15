using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Recovered_B;
using Recovered_C;
using ServisJaya;

namespace Recovered_b;

public static class Type1191_Z
{

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct Type1195_b
	{
		public Type1186_Y field12035_A;

		public HashSet<string> field12036_A;
	}

	public static bool field12023_A;

	public const int field12024_A = 4;

	public const int field12025_a = 5;

	public const int field12026_B = 5;

	public const int field12027_b = 3;

	public const string field12028_A = "tear_guide_done";

	public static readonly Type1186_Y[] field12029_A = new Type1186_Y[3]
	{
		new Type1186_Y
		{
			Id = "r_transistor",
			Model = "res://assets/models/tear/tear_r_transistor.glb",
			Tune = "Knob_0",
			Parts = new Type1185_x[20]
			{
				new Type1185_x
				{
					Node = "CoverScrew_0",
					Kind = TearKind.Screw,
					Name = Type870_c.Method6860_d("Sekrup tutup")
				},
				new Type1185_x
				{
					Node = "CoverScrew_1",
					Kind = TearKind.Screw,
					Name = Type870_c.Method6860_d("Sekrup tutup")
				},
				new Type1185_x
				{
					Node = "CoverScrew_2",
					Kind = TearKind.Screw,
					Name = Type870_c.Method6860_d("Sekrup tutup")
				},
				new Type1185_x
				{
					Node = "CoverScrew_3",
					Kind = TearKind.Screw,
					Name = Type870_c.Method6860_d("Sekrup tutup")
				},
				new Type1185_x
				{
					Node = "BackCover",
					Kind = TearKind.Cover,
					Name = Type870_c.Method6860_d("Tutup belakang"),
					Under = new string[4] { "CoverScrew_0", "CoverScrew_1", "CoverScrew_2", "CoverScrew_3" }
				},
				new Type1185_x
				{
					Node = "Fuse_0",
					Kind = TearKind.Socket,
					Name = Type870_c.Method6860_d("Sekring"),
					Swap = "Fuse",
					Part = "part_fuse",
					Layer = "sekring",
					Power = true,
					Under = new string[1] { "BackCover" }
				},
				new Type1185_x
				{
					Node = "ShieldScrew_0",
					Kind = TearKind.Screw,
					Name = Type870_c.Method6860_d("Sekrup pelindung"),
					Under = new string[1] { "BackCover" }
				},
				new Type1185_x
				{
					Node = "ShieldScrew_1",
					Kind = TearKind.Screw,
					Name = Type870_c.Method6860_d("Sekrup pelindung"),
					Under = new string[1] { "BackCover" }
				},
				new Type1185_x
				{
					Node = "Shield",
					Kind = TearKind.Cover,
					Name = Type870_c.Method6860_d("Pelindung transistor"),
					Under = new string[2] { "ShieldScrew_0", "ShieldScrew_1" }
				},
				new Type1185_x
				{
					Node = "Q_0",
					Kind = TearKind.Socket,
					Name = Type870_c.Method6860_d("Transistor Q1"),
					Swap = "Q",
					Part = "part_transistor",
					Layer = "transistor",
					Power = true,
					Under = new string[1] { "Shield" }
				},
				new Type1185_x
				{
					Node = "Q_1",
					Kind = TearKind.Socket,
					Name = Type870_c.Method6860_d("Transistor Q2"),
					Swap = "Q",
					Part = "part_transistor",
					Layer = "transistor",
					Power = true,
					Under = new string[1] { "Shield" }
				},
				new Type1185_x
				{
					Node = "Q_2",
					Kind = TearKind.Socket,
					Name = Type870_c.Method6860_d("Transistor Q3"),
					Swap = "Q",
					Part = "part_transistor",
					Layer = "transistor",
					Power = true,
					Under = new string[1] { "Shield" }
				},
				new Type1185_x
				{
					Node = "Lug",
					Kind = TearKind.Joint,
					Name = Type870_c.Method6860_d("Terminal speaker"),
					Layer = "resistor",
					Under = new string[1] { "BackCover" }
				},
				new Type1185_x
				{
					Node = "BatteryDoor",
					Kind = TearKind.Cover,
					Name = Type870_c.Method6860_d("Pintu baterai"),
					Face = TearFace.Bottom
				},
				new Type1185_x
				{
					Node = "Battery_0",
					Kind = TearKind.Piece,
					Name = Type870_c.Method6860_d("Baterai"),
					Face = TearFace.Bottom,
					Power = true,
					Under = new string[1] { "BatteryDoor" }
				},
				new Type1185_x
				{
					Node = "Battery_1",
					Kind = TearKind.Piece,
					Name = Type870_c.Method6860_d("Baterai"),
					Face = TearFace.Bottom,
					Power = true,
					Under = new string[1] { "BatteryDoor" }
				},
				new Type1185_x
				{
					Node = "Rust_0",
					Kind = TearKind.Rub,
					Name = Type870_c.Method6860_d("Kontak baterai"),
					Face = TearFace.Bottom,
					Layer = "kotor",
					Under = new string[1] { "Battery_0" }
				},
				new Type1185_x
				{
					Node = "Rust_1",
					Kind = TearKind.Rub,
					Name = Type870_c.Method6860_d("Kontak baterai"),
					Face = TearFace.Bottom,
					Layer = "kotor",
					Under = new string[1] { "Battery_1" }
				},
				new Type1185_x
				{
					Node = "Knob_0",
					Kind = TearKind.Piece,
					Name = Type870_c.Method6860_d("Kenop gelombang"),
					Face = TearFace.Front
				},
				new Type1185_x
				{
					Node = "Knob_1",
					Kind = TearKind.Piece,
					Name = Type870_c.Method6860_d("Kenop volume"),
					Face = TearFace.Front
				}
			},
			Faults = new Dictionary<string, string>
			{
				["sekring"] = Type870_c.Method6860_d("Sekring putus"),
				["transistor"] = Type870_c.Method6860_d("Transistor penguat mati"),
				["kotor"] = Type870_c.Method6860_d("Kontak baterai berkarat"),
				["resistor"] = Type870_c.Method6860_d("Kabel speaker lepas")
			},
			Looks = new Dictionary<string, (string, string)>
			{
				["sekring"] = ("Fuse_0_Bad", "Fuse_0"),
				["resistor"] = ("Wire_Loose", "Wire_Ok")
			}
		},
		new Type1186_Y
		{
			Id = "r_tape",
			Model = "res://assets/models/tear/tear_r_tape.glb",
			Scale = 0.74f,
			Tune = "Knob_0",
			Parts = new Type1185_x[20]
			{
				new Type1185_x
				{
					Node = "CoverScrew_0",
					Kind = TearKind.Screw,
					Name = Type870_c.Method6860_d("Sekrup tutup")
				},
				new Type1185_x
				{
					Node = "CoverScrew_1",
					Kind = TearKind.Screw,
					Name = Type870_c.Method6860_d("Sekrup tutup")
				},
				new Type1185_x
				{
					Node = "CoverScrew_2",
					Kind = TearKind.Screw,
					Name = Type870_c.Method6860_d("Sekrup tutup")
				},
				new Type1185_x
				{
					Node = "CoverScrew_3",
					Kind = TearKind.Screw,
					Name = Type870_c.Method6860_d("Sekrup tutup")
				},
				new Type1185_x
				{
					Node = "BackCover",
					Kind = TearKind.Cover,
					Name = Type870_c.Method6860_d("Tutup belakang"),
					Under = new string[4] { "CoverScrew_0", "CoverScrew_1", "CoverScrew_2", "CoverScrew_3" }
				},
				new Type1185_x
				{
					Node = "Fuse_0",
					Kind = TearKind.Socket,
					Name = Type870_c.Method6860_d("Sekring"),
					Swap = "Fuse",
					Part = "part_fuse",
					Layer = "sekring",
					Power = true,
					Under = new string[1] { "BackCover" }
				},
				new Type1185_x
				{
					Node = "C_0",
					Kind = TearKind.Socket,
					Name = Type870_c.Method6860_d("Elko C1"),
					Swap = "C",
					Part = "part_capacitor",
					Layer = "elko",
					Power = true,
					Polar = true,
					Under = new string[1] { "BackCover" }
				},
				new Type1185_x
				{
					Node = "C_1",
					Kind = TearKind.Socket,
					Name = Type870_c.Method6860_d("Elko C2"),
					Swap = "C",
					Part = "part_capacitor",
					Layer = "elko",
					Power = true,
					Polar = true,
					Under = new string[1] { "BackCover" }
				},
				new Type1185_x
				{
					Node = "C_2",
					Kind = TearKind.Socket,
					Name = Type870_c.Method6860_d("Elko C3"),
					Swap = "C",
					Part = "part_capacitor",
					Layer = "elko",
					Power = true,
					Polar = true,
					Under = new string[1] { "BackCover" }
				},
				new Type1185_x
				{
					Node = "QScrew_0",
					Kind = TearKind.Screw,
					Name = Type870_c.Method6860_d("Sekrup transistor"),
					Under = new string[1] { "BackCover" }
				},
				new Type1185_x
				{
					Node = "QScrew_1",
					Kind = TearKind.Screw,
					Name = Type870_c.Method6860_d("Sekrup transistor"),
					Under = new string[1] { "BackCover" }
				},
				new Type1185_x
				{
					Node = "Q_0",
					Kind = TearKind.Socket,
					Name = Type870_c.Method6860_d("Transistor Q1"),
					Swap = "Q",
					Part = "part_transistor",
					Layer = "transistor",
					Power = true,
					Under = new string[1] { "QScrew_0" }
				},
				new Type1185_x
				{
					Node = "Q_1",
					Kind = TearKind.Socket,
					Name = Type870_c.Method6860_d("Transistor Q2"),
					Swap = "Q",
					Part = "part_transistor",
					Layer = "transistor",
					Power = true,
					Under = new string[1] { "QScrew_1" }
				},
				new Type1185_x
				{
					Node = "Lug",
					Kind = TearKind.Joint,
					Name = Type870_c.Method6860_d("Terminal speaker"),
					Layer = "resistor",
					Under = new string[1] { "BackCover" }
				},
				new Type1185_x
				{
					Node = "CassetteDoor",
					Kind = TearKind.Cover,
					Name = Type870_c.Method6860_d("Pintu kaset"),
					Face = TearFace.Front
				},
				new Type1185_x
				{
					Node = "Cassette",
					Kind = TearKind.Piece,
					Name = Type870_c.Method6860_d("Kaset"),
					Face = TearFace.Front,
					Under = new string[1] { "CassetteDoor" }
				},
				new Type1185_x
				{
					Node = "Head_Dirt",
					Kind = TearKind.Rub,
					Name = Type870_c.Method6860_d("Head tape"),
					Face = TearFace.Front,
					Layer = "kotor",
					Under = new string[1] { "Cassette" }
				},
				new Type1185_x
				{
					Node = "Roller_Dirt",
					Kind = TearKind.Rub,
					Name = Type870_c.Method6860_d("Karet penjepit pita"),
					Face = TearFace.Front,
					Layer = "kotor",
					Under = new string[1] { "Cassette" }
				},
				new Type1185_x
				{
					Node = "Knob_0",
					Kind = TearKind.Piece,
					Name = Type870_c.Method6860_d("Kenop gelombang"),
					Face = TearFace.Front
				},
				new Type1185_x
				{
					Node = "Knob_1",
					Kind = TearKind.Piece,
					Name = Type870_c.Method6860_d("Kenop volume"),
					Face = TearFace.Front
				}
			},
			Faults = new Dictionary<string, string>
			{
				["kotor"] = Type870_c.Method6860_d("Head tape kotor"),
				["resistor"] = Type870_c.Method6860_d("Kabel speaker lepas")
			},
			Symptoms = new Dictionary<string, string> { ["kotor"] = Type870_c.Method6860_d("Radionya jernih, tapi suara kasetnya mendem dan kresek-kresek.") },
			Looks = new Dictionary<string, (string, string)>
			{
				["sekring"] = ("Fuse_0_Bad", "Fuse_0"),
				["resistor"] = ("Wire_Loose", "Wire_Ok")
			},
			RubSay = Type870_c.Method6860_d("Kerak pita menempel di sini. Ambil kuas, lalu gosok sampai bersih.")
		},
		new Type1186_Y
		{
			Id = "r_tv",
			Model = "res://assets/models/tear/tear_r_tv.glb",
			Scale = 0.58f,
			Picture = "Screen",
			Hold = "Knob_2",
			Discharge = "Anode",
			Parts = new Type1185_x[17]
			{
				new Type1185_x
				{
					Node = "CoverScrew_0",
					Kind = TearKind.Screw,
					Name = Type870_c.Method6860_d("Sekrup tutup")
				},
				new Type1185_x
				{
					Node = "CoverScrew_1",
					Kind = TearKind.Screw,
					Name = Type870_c.Method6860_d("Sekrup tutup")
				},
				new Type1185_x
				{
					Node = "CoverScrew_2",
					Kind = TearKind.Screw,
					Name = Type870_c.Method6860_d("Sekrup tutup")
				},
				new Type1185_x
				{
					Node = "CoverScrew_3",
					Kind = TearKind.Screw,
					Name = Type870_c.Method6860_d("Sekrup tutup")
				},
				new Type1185_x
				{
					Node = "BackCover",
					Kind = TearKind.Cover,
					Name = Type870_c.Method6860_d("Tutup belakang"),
					Under = new string[4] { "CoverScrew_0", "CoverScrew_1", "CoverScrew_2", "CoverScrew_3" }
				},
				new Type1185_x
				{
					Node = "Anode",
					Kind = TearKind.Cap,
					Name = Type870_c.Method6860_d("Kop anoda"),
					Under = new string[1] { "BackCover" }
				},
				new Type1185_x
				{
					Node = "Fuse_0",
					Kind = TearKind.Socket,
					Name = Type870_c.Method6860_d("Sekring"),
					Swap = "Fuse",
					Part = "part_fuse",
					Layer = "sekring",
					Power = true,
					Under = new string[1] { "BackCover" }
				},
				new Type1185_x
				{
					Node = "C_0",
					Kind = TearKind.Socket,
					Name = Type870_c.Method6860_d("Elko C1"),
					Swap = "C",
					Part = "part_capacitor",
					Layer = "elko",
					Power = true,
					Polar = true,
					Under = new string[1] { "BackCover" }
				},
				new Type1185_x
				{
					Node = "C_1",
					Kind = TearKind.Socket,
					Name = Type870_c.Method6860_d("Elko C2"),
					Swap = "C",
					Part = "part_capacitor",
					Layer = "elko",
					Power = true,
					Polar = true,
					Under = new string[1] { "BackCover" }
				},
				new Type1185_x
				{
					Node = "C_2",
					Kind = TearKind.Socket,
					Name = Type870_c.Method6860_d("Elko C3"),
					Swap = "C",
					Part = "part_capacitor",
					Layer = "elko",
					Power = true,
					Polar = true,
					Under = new string[1] { "BackCover" }
				},
				new Type1185_x
				{
					Node = "IC_0",
					Kind = TearKind.Socket,
					Name = Type870_c.Method6860_d("IC suara"),
					Swap = "IC",
					Part = "part_ic",
					Layer = "ic",
					Power = true,
					Legs = 7,
					LegPitch = 0.0118f,
					Under = new string[1] { "BackCover" }
				},
				new Type1185_x
				{
					Node = "TunerCover",
					Kind = TearKind.Cover,
					Name = Type870_c.Method6860_d("Tutup tuner"),
					Under = new string[1] { "BackCover" }
				},
				new Type1185_x
				{
					Node = "Tuner_Dirt_0",
					Kind = TearKind.Rub,
					Name = Type870_c.Method6860_d("Kontak tuner"),
					Layer = "kotor",
					Under = new string[1] { "TunerCover" }
				},
				new Type1185_x
				{
					Node = "Tuner_Dirt_1",
					Kind = TearKind.Rub,
					Name = Type870_c.Method6860_d("Kontak tuner"),
					Layer = "kotor",
					Under = new string[1] { "TunerCover" }
				},
				new Type1185_x
				{
					Node = "Knob_0",
					Kind = TearKind.Piece,
					Name = Type870_c.Method6860_d("Kenop kanal"),
					Face = TearFace.Front
				},
				new Type1185_x
				{
					Node = "Knob_1",
					Kind = TearKind.Piece,
					Name = Type870_c.Method6860_d("Kenop volume"),
					Face = TearFace.Front
				},
				new Type1185_x
				{
					Node = "Knob_2",
					Kind = TearKind.Piece,
					Name = Type870_c.Method6860_d("Kenop V-Hold"),
					Face = TearFace.Front
				}
			},
			Faults = new Dictionary<string, string> { ["kotor"] = Type870_c.Method6860_d("Kontak tuner kotor") },
			Looks = new Dictionary<string, (string, string)> { ["sekring"] = ("Fuse_0_Bad", "Fuse_0") },
			RubSay = Type870_c.Method6860_d("Kontak tunernya berkerak. Ambil kuas, lalu gosok sampai bersih.")
		}
	};

	public const float field12030_A = 0.34f;

	public static bool Enabled
	{
		get
		{
			if (Type1045_v.Active)
			{
				return field12023_A;
			}
			return true;
		}
	}

	public static Type1186_Y Method11423_A(string P_0)
	{
		return field12029_A.FirstOrDefault((Type1186_Y type1186_Y) => type1186_Y.Id == P_0);
	}

	public static Type1186_Y Method11424_A(Type1308_t P_0)
	{
		if (P_0?.Item != null)
		{
			return Method11423_A(P_0.Item.DefId);
		}
		return null;
	}

	public static bool Method11425_a(Type1308_t P_0)
	{
		if (P_0 != null && !P_0.Done && Method11424_A(P_0) != null)
		{
			if (P_0.Tear == null)
			{
				if (Enabled)
				{
					return P_0.StepIndex == 0;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	public static string Method11426_A(Type1308_t P_0, string P_1)
	{
		Type1186_Y type1186_Y = Method11424_A(P_0);
		if (type1186_Y == null || P_0.Item.Layers == null || !P_0.Item.Layers.Contains(P_1))
		{
			return null;
		}
		List<Type1185_x> list = type1186_Y.Parts.Where((Type1185_x type1185_x) => type1185_x.Kind == TearKind.Socket && type1185_x.Layer == P_1).ToList();
		if (list.Count == 0)
		{
			return null;
		}
		return list[new Random(P_0.Item.Seed * 7919 + 13).Next(list.Count)].Node;
	}

	public static List<string> Method11427_a(Type1308_t P_0, string P_1)
	{
		Type1186_Y type1186_Y = Method11424_A(P_0);
		List<string> list = new List<string>();
		if (type1186_Y == null)
		{
			return list;
		}
		string text = Method11426_A(P_0, P_1);
		if (text != null)
		{
			list.Add(text);
		}
		else
		{
			list.AddRange(from type1185_x in type1186_Y.Parts.Where(delegate(Type1185_x type1185_x)
				{
					bool flag = type1185_x.Layer == P_1;
					if (flag)
					{
						TearKind kind = type1185_x.Kind;
						bool flag2 = (uint)(kind - 4) <= 1u;
						flag = flag2;
					}
					return flag;
				})
				select type1185_x.Node);
		}
		return list;
	}

	public static HashSet<string> Method11428_A(Type1186_Y P_0, string P_1)
	{
		Type1195_b type1195_b = default(Type1195_b);
		type1195_b.field12035_A = P_0;
		type1195_b.field12036_A = new HashSet<string>();
		Method11438_A(P_1, ref type1195_b);
		return type1195_b.field12036_A;
	}

	public static HashSet<string> Method11429_B(Type1308_t P_0)
	{
		HashSet<string> hashSet = new HashSet<string>();
		Type1186_Y type1186_Y = Method11424_A(P_0);
		if (type1186_Y == null)
		{
			return hashSet;
		}
		foreach (string layer in P_0.Item.Layers)
		{
			foreach (string item in Method11427_a(P_0, layer))
			{
				hashSet.UnionWith(Method11428_A(type1186_Y, item));
				Type1185_x type1185_x = type1186_Y.Method11380_A(item);
				if (type1185_x != null && type1185_x.Kind == TearKind.Socket)
				{
					hashSet.Add(item);
				}
			}
		}
		return hashSet;
	}

	public static int Method11430_b(Type1308_t P_0)
	{
		if (P_0?.Tear == null)
		{
			return 0;
		}
		HashSet<string> field12037_A = Method11429_B(P_0);
		return P_0.Tear.Ever.Count((string item) => !field12037_A.Contains(item));
	}

	public static int Method11431_C(Type1308_t P_0)
	{
		if (P_0?.Tear == null)
		{
			return -1;
		}
		for (int i = 0; i < P_0.Item.Layers.Count; i++)
		{
			if (!P_0.Tear.Fixed.Contains(P_0.Item.Layers[i]))
			{
				return i;
			}
		}
		return -1;
	}

	public static string Method11432_B(Type1308_t P_0, string P_1)
	{
		return Method11424_A(P_0)?.Faults.GetValueOrDefault(P_1) ?? Type1161_t.Method11170_a(P_1)?.Fault ?? "";
	}

	public static string Method11433_b(Type1308_t P_0, string P_1)
	{
		return Method11424_A(P_0)?.Symptoms.GetValueOrDefault(P_1) ?? Type1161_t.Method11173_A(Type1161_t.Method11169_A(P_0?.Item?.DefId), Type1161_t.Method11170_a(P_1));
	}

	public static bool Method11434_A(Type1185_x P_0)
	{
		if (P_0 != null && P_0.Kind == TearKind.Socket)
		{
			return Type1161_t.Method11170_a(P_0.Layer)?.Scope ?? false;
		}
		return false;
	}

	public static bool Method11435_a(Type1186_Y P_0, string P_1)
	{
		if (P_0 != null && P_0.Discharge != null && P_1 != null && !(P_1 == P_0.Discharge))
		{
			Type1185_x type1185_x = P_0.Method11380_A(P_0.Discharge);
			if (type1185_x != null)
			{
				HashSet<string> hashSet = Method11428_A(P_0, P_1);
				return type1185_x.Under.Any(hashSet.Contains);
			}
		}
		return false;
	}

	public static int Method11436_A(Type1308_t P_0, bool P_1, bool P_2 = false)
	{
		Type1190_y type1190_y = P_0?.Tear;
		if (type1190_y == null)
		{
			return -1;
		}
		if (type1190_y.Scores.Count == 0 && !P_2)
		{
			return -1;
		}
		float value = ((type1190_y.Scores.Count == 0) ? 1f : type1190_y.Scores.Average());
		int num = ((!P_1) ? (4 * Math.Min(5, Method11430_b(P_0)) + 5 * Math.Min(3, type1190_y.Zaps)) : 0);
		return Math.Clamp((int)Math.Round(Math.Clamp(value, 0f, 1f) * 100f) - num, 0, 100);
	}

	[CompilerGenerated]
	private static void Method11438_A(string P_0, ref Type1195_b P_1)
	{
		string[] array = P_1.field12035_A.Method11380_A(P_0)?.Under ?? Array.Empty<string>();
		foreach (string text in array)
		{
			if (P_1.field12036_A.Add(text))
			{
				Method11438_A(text, ref P_1);
			}
		}
	}
}
