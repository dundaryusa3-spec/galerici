using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Godot;
using Recovered_B;
using Recovered_a;
using ServisJaya;

namespace Recovered_b;

public static class Type1106_j
{

	public static bool field11567_A = true;

	public const float field11568_A = 0.15f;

	public const float field11569_a = 0.08f;

	private static readonly float[] field11570_A = new float[6];

	public static readonly Type1103_I[] field11571_A = new Type1103_I[1]
	{
		new Type1103_I
		{
			DeviceId = "radio",
			Works = Type870_c.Method6860_d("Radio menyala, suaranya jernih."),
			SupplyRows = 2,
			GuideCause = new Dictionary<string, string>
			{
				["radio_mati"] = "radio_m_reg",
				["radio_suara"] = "radio_s_pre",
				["radio_kresek"] = "radio_k_q"
			},
			StillBroken = new Dictionary<string, string>
			{
				["radio_mati"] = Type870_c.Method6860_d("Tidak ada reaksi. Radio masih mati."),
				["radio_suara"] = Type870_c.Method6860_d("Menyala, tapi suaranya masih kecil sekali."),
				["radio_kresek"] = Type870_c.Method6860_d("Menyala, tapi masih kresek-kresek.")
			},
			Points = new Type1102_h[6]
			{
				Method10739_A(3, "TP4", Type870_c.Method6860_d("Masuk dari baterai (F1)"), 9f),
				Method10739_A(1, "TP2", Type870_c.Method6860_d("Sesudah regulator (Q2, C1)"), 6f),
				Method10739_A(5, "TP6", Type870_c.Method6860_d("Detektor (IC1)"), 0.7f),
				Method10739_A(4, "TP5", Type870_c.Method6860_d("Penguat awal (Q3, C4)"), 1.5f),
				Method10739_A(2, "TP3", Type870_c.Method6860_d("Driver (Q1, C2)"), 3f),
				Method10739_A(0, "TP1", Type870_c.Method6860_d("Ke speaker (R3, C3)"), 4.5f)
			},
			Causes = new Type1101_H[16]
			{
				new Type1101_H
				{
					Id = "radio_m_fuse",
					Symptom = "radio_mati",
					Name = Type870_c.Method6860_d("Sekring putus"),
					Target = "Fuse",
					Index = 0,
					Tp = field11570_A,
					Finding = Type870_c.Method6860_d("Sekring F1 putus: tidak ada tegangan yang masuk ke papan.")
				},
				new Type1101_H
				{
					Id = "radio_m_batt",
					Symptom = "radio_mati",
					Name = Type870_c.Method6860_d("Solderan kabel baterai retak"),
					Target = "Pad",
					Pads = new int[2] { 4, 5 },
					Tp = field11570_A,
					Finding = Type870_c.Method6860_d("Dua solderan kabel baterai retak: sekringnya utuh, tapi arus tidak sampai.")
				},
				new Type1101_H
				{
					Id = "radio_m_reg",
					Symptom = "radio_mati",
					Name = Type870_c.Method6860_d("Transistor regulator jebol"),
					Target = "Q",
					Index = 1,
					Tp = new float[6] { 0f, 0f, 0f, 1f, 0f, 0f },
					Finding = Type870_c.Method6860_d("Transistor regulator Q2 jebol: 9 V masuk, tapi tidak ada yang keluar ke rangkaian.")
				},
				new Type1101_H
				{
					Id = "radio_m_filter",
					Symptom = "radio_mati",
					Name = Type870_c.Method6860_d("Elko catu daya kembung"),
					Target = "C",
					Index = 0,
					Tp = new float[6] { 0.2f, 0.22f, 0.2f, 1f, 0.2f, 0.2f },
					Unsteady = new int[1] { 1 },
					Finding = Type870_c.Method6860_d("Elko C1 kembung dan bocor: tegangan sesudah regulator ambruk.")
				},
				new Type1101_H
				{
					Id = "radio_m_ic",
					Symptom = "radio_mati",
					Name = Type870_c.Method6860_d("IC korslet"),
					Target = "IC",
					Index = 0,
					Tp = new float[6] { 0f, 0.15f, 0f, 1f, 0f, 0f },
					Finding = Type870_c.Method6860_d("IC1 korslet dan menarik habis catu daya: regulatornya hidup, tapi tegangannya tinggal sisa.")
				},
				new Type1101_H
				{
					Id = "radio_s_spk",
					Symptom = "radio_suara",
					Name = Type870_c.Method6860_d("Solderan kabel speaker retak"),
					Target = "Pad",
					Pads = new int[2] { 2, 3 },
					Finding = Type870_c.Method6860_d("Solderan kabel speaker retak: semua tegangan normal, suaranya tidak sampai ke speaker.")
				},
				new Type1101_H
				{
					Id = "radio_s_r",
					Symptom = "radio_suara",
					Name = Type870_c.Method6860_d("Resistor keluaran gosong"),
					Target = "R",
					Index = 2,
					Scorched = true,
					Tp = new float[6] { 0.35f, 1f, 1f, 1f, 1f, 1f },
					Finding = Type870_c.Method6860_d("Resistor R3 gosong: tegangan keluaran ke speaker tinggal sepertiga.")
				},
				new Type1101_H
				{
					Id = "radio_s_drv",
					Symptom = "radio_suara",
					Name = Type870_c.Method6860_d("Transistor driver lemah"),
					Target = "Q",
					Index = 0,
					Tp = new float[6] { 0.5f, 1f, 0.1f, 1f, 1f, 1f },
					Finding = Type870_c.Method6860_d("Transistor driver Q1 rusak: tegangan di tahap driver hampir nol.")
				},
				new Type1101_H
				{
					Id = "radio_s_c",
					Symptom = "radio_suara",
					Name = Type870_c.Method6860_d("Elko kopling kembung"),
					Target = "C",
					Index = 2,
					Finding = Type870_c.Method6860_d("Elko kopling C3 kembung: tegangannya normal, tapi sinyal suara tertahan di situ.")
				},
				new Type1101_H
				{
					Id = "radio_s_pre",
					Symptom = "radio_suara",
					Name = Type870_c.Method6860_d("Transistor penguat awal lemah"),
					Target = "Q",
					Index = 2,
					Tp = new float[6] { 1f, 1f, 1f, 1f, 0.2f, 1f },
					Finding = Type870_c.Method6860_d("Transistor penguat awal Q3 lemah: tegangan di tahap pertama tinggal seperlima.")
				},
				new Type1101_H
				{
					Id = "radio_s_cone",
					Symptom = "radio_suara",
					Name = Type870_c.Method6860_d("Konus speaker sobek"),
					Target = "Speaker",
					Index = 0,
					Finding = Type870_c.Method6860_d("Konus speaker sobek: semua tegangan normal, tapi suaranya pecah dan nyaris tidak keluar.")
				},
				new Type1101_H
				{
					Id = "radio_k_dust",
					Symptom = "radio_kresek",
					Name = Type870_c.Method6860_d("Papan kotor dan berkarat"),
					Target = "Dust",
					Finding = Type870_c.Method6860_d("Debu dan karat di papan membuat kontaknya putus-nyambung.")
				},
				new Type1101_H
				{
					Id = "radio_k_joint",
					Symptom = "radio_kresek",
					Name = Type870_c.Method6860_d("Solderan kumparan antena retak"),
					Target = "Pad",
					Pads = new int[2] { 0, 1 },
					Finding = Type870_c.Method6860_d("Solderan kawat kumparan antena retak: sinyalnya putus-nyambung.")
				},
				new Type1101_H
				{
					Id = "radio_k_c",
					Symptom = "radio_kresek",
					Name = Type870_c.Method6860_d("Elko penguat awal kembung"),
					Target = "C",
					Index = 3,
					Tp = new float[6] { 1f, 1f, 1f, 1f, 1f, 1f },
					Unsteady = new int[1] { 4 },
					Finding = Type870_c.Method6860_d("Elko C4 kembung: tegangan penguat awal naik-turun.")
				},
				new Type1101_H
				{
					Id = "radio_k_ic",
					Symptom = "radio_kresek",
					Name = Type870_c.Method6860_d("IC detektor rusak"),
					Target = "IC",
					Index = 0,
					Tp = new float[6] { 1f, 1f, 1f, 1f, 1f, 1f },
					Unsteady = new int[1] { 5 },
					Finding = Type870_c.Method6860_d("IC1 rusak: keluaran detektornya tidak pernah diam.")
				},
				new Type1101_H
				{
					Id = "radio_k_q",
					Symptom = "radio_kresek",
					Name = Type870_c.Method6860_d("Transistor penguat awal bocor"),
					Target = "Q",
					Index = 2,
					Tp = new float[6] { 1f, 1f, 1f, 1f, 1f, 1f },
					Unsteady = new int[1] { 4 },
					Finding = Type870_c.Method6860_d("Transistor penguat awal Q3 bocor: tegangannya naik-turun padahal elkonya utuh.")
				}
			}
		}
	};

	private static Type1102_h Method10739_A(int P_0, string P_1, string P_2, float P_3)
	{
		return new Type1102_h
		{
			Index = P_0,
			Name = P_1,
			Label = P_2,
			Nominal = P_3
		};
	}

	public static Type1103_I Method10740_A(string P_0)
	{
		return field11571_A.FirstOrDefault((Type1103_I type1103_I) => type1103_I.DeviceId == P_0);
	}

	public static string Method10741_a(string P_0)
	{
		return P_0 switch
		{
			"Fuse" => "part_fuse", 
			"C" => "part_capacitor", 
			"Q" => "part_transistor", 
			"IC" => "part_ic", 
			"R" => "part_resistor", 
			"Speaker" => "part_speaker", 
			_ => null, 
		};
	}

	public static string Method10742_A(string P_0, int P_1)
	{
		return P_0 switch
		{
			"Fuse" => "F" + (P_1 + 1), 
			"Pad" => Type870_c.Method6859_A("Solderan {0}", P_1 + 1), 
			"Speaker" => "SP" + (P_1 + 1), 
			_ => P_0 + (P_1 + 1), 
		};
	}

	public static string Method10743_B(string P_0)
	{
		return P_0 switch
		{
			"Fuse" => Type870_c.Method6860_d("Sekring"), 
			"C" => Type870_c.Method6860_d("Elko"), 
			"Q" => Type870_c.Method6860_d("Transistor"), 
			"IC" => Type870_c.Method6860_d("IC"), 
			"R" => Type870_c.Method6860_d("Resistor"), 
			"Pad" => Type870_c.Method6860_d("Solderan"), 
			"TP" => Type870_c.Method6860_d("Titik uji"), 
			_ => P_0, 
		};
	}

	public static string Method10744_a(string P_0, int P_1)
	{
		return "Ganti " + Method10743_B(P_0) + " " + Method10742_A(P_0, P_1);
	}

	public static string Method10745_B(string P_0, int P_1)
	{
		return Type870_c.Method6859_A("Ganti {0} {1}", Type870_c.Method6855_b(Method10743_B(P_0)), Method10742_A(P_0, P_1));
	}

	public static string Method10746_A(Type1104_i P_0)
	{
		if (P_0 == null)
		{
			return "";
		}
		if (P_0.Key != null && P_0.Key.StartsWith("install:", StringComparison.Ordinal))
		{
			string text = P_0.Key.Substring("install:".Length);
			int num = text.LastIndexOf('_');
			if (num > 0 && int.TryParse(text.Substring(num + 1), out var result) && result >= 0)
			{
				return Method10745_B(text.Substring(0, num), result);
			}
		}
		return Type870_c.Method6855_b(P_0.Title);
	}

	public static bool Method10747_A(Type863_A P_0)
	{
		if (P_0 == null || P_0.Resto != null)
		{
			return false;
		}
		if (P_0.Free != null)
		{
			return true;
		}
		if (!field11567_A || P_0.IsWarranty || P_0.ByAssistant || P_0.StepIndex > 0)
		{
			return false;
		}
		TicketState state = P_0.State;
		if ((uint)state > 2u)
		{
			return false;
		}
		Type1103_I type1103_I = Method10740_A(P_0.DeviceId);
		if (type1103_I == null || !type1103_I.Causes.Any((Type1101_H type1101_H) => type1101_H.Symptom == P_0.FaultId))
		{
			return false;
		}
		return Type1100_g.Method10659_A(Type841_x.State).FreeBench;
	}

	public static Type1101_H Method10748_a(Type863_A P_0)
	{
		Type1103_I type1103_I = Method10740_A(P_0?.DeviceId);
		if (type1103_I == null)
		{
			return null;
		}
		if (P_0.Free?.CauseId != null)
		{
			Type1101_H type1101_H = type1103_I.Causes.FirstOrDefault((Type1101_H type1101_H2) => type1101_H2.Id == P_0.Free.CauseId);
			if (type1101_H != null)
			{
				return type1101_H;
			}
		}
		List<Type1101_H> list = type1103_I.Causes.Where((Type1101_H type1101_H2) => type1101_H2.Symptom == P_0.FaultId).ToList();
		if (list.Count == 0)
		{
			return null;
		}
		float num = (float)new Random(P_0.Seed * 7919 + 62190).NextDouble() * list.Sum((Type1101_H type1101_H2) => type1101_H2.Weight);
		foreach (Type1101_H item in list)
		{
			num -= item.Weight;
			if (num <= 0f)
			{
				return item;
			}
		}
		return list[list.Count - 1];
	}

	public static Type1105_J Method10749_A(Type863_A P_0, bool P_1 = false)
	{
		if (P_0.Free != null)
		{
			return P_0.Free;
		}
		string value = null;
		if (P_1)
		{
			Method10740_A(P_0.DeviceId)?.GuideCause.TryGetValue(P_0.FaultId ?? "", out value);
		}
		P_0.Free = new Type1105_J
		{
			CauseId = (value ?? Method10748_a(P_0)?.Id),
			Guided = (value != null)
		};
		return P_0.Free;
	}

	public static bool Method10750_B(Type863_A P_0)
	{
		if (Type841_x.State != null)
		{
			return Type841_x.State.Tickets.Any(delegate(Type863_A type863_A)
			{
				bool flag = type863_A != P_0 && (type863_A.Free?.Guided ?? false);
				if (flag)
				{
					TicketState state = type863_A.State;
					bool flag2 = (uint)state <= 2u;
					flag = flag2;
				}
				return flag;
			});
		}
		return false;
	}

	public static bool Method10751_b(Type863_A P_0)
	{
		Type1105_J type1105_J = P_0?.Free;
		Type1101_H type1101_H = Method10748_a(P_0);
		if (type1105_J == null || type1101_H == null)
		{
			return false;
		}
		string target = type1101_H.Target;
		if (!(target == "Dust"))
		{
			if (target == "Pad")
			{
				return type1101_H.Pads.All(type1105_J.PadsDone.Contains);
			}
			return type1105_J.Replaced.Contains(type1101_H.Node);
		}
		return type1105_J.Cleaned;
	}

	public static bool Method10752_C(Type863_A P_0)
	{
		if (P_0?.Free != null)
		{
			return P_0.Free.Log.Any((Type1104_i type1104_i) => type1104_i.Score >= 0f);
		}
		return false;
	}

	public static int Method10753_c(Type863_A P_0)
	{
		Type1105_J type1105_J = P_0?.Free;
		if (type1105_J == null)
		{
			return 0;
		}
		string field11579_A = Method10748_a(P_0)?.Node;
		return type1105_J.Replaced.Count((string text) => text != field11579_A);
	}

	public static float Method10754_A(Type863_A P_0, int P_1, out bool P_2)
	{
		P_2 = false;
		Type1101_H type1101_H = Method10748_a(P_0);
		if (type1101_H == null || Method10751_b(P_0))
		{
			return 1f;
		}
		P_2 = ((ReadOnlySpan<int>)type1101_H.Unsteady).Contains(P_1);
		if (type1101_H.Tp == null || P_1 < 0 || P_1 >= type1101_H.Tp.Length)
		{
			return 1f;
		}
		return type1101_H.Tp[P_1];
	}

	public static string Method10755_D(Type863_A P_0)
	{
		Type1103_I type1103_I = Method10740_A(P_0?.DeviceId);
		if (type1103_I == null)
		{
			return "";
		}
		if (Method10751_b(P_0))
		{
			return Type870_c.Method6855_b(type1103_I.Works);
		}
		if (!type1103_I.StillBroken.TryGetValue(P_0.FaultId, out var value))
		{
			return Type870_c.Method6855_b("Masih rusak.");
		}
		return Type870_c.Method6855_b(value);
	}

	public static float Method10756_d(Type863_A P_0)
	{
		if (P_0?.Free == null)
		{
			return 0f;
		}
		if (!Method10751_b(P_0))
		{
			return 0.15f;
		}
		List<Type1104_i> list = Method10757_E(P_0);
		return Mathf.Clamp(((list.Count > 0) ? list.Average((Type1104_i type1104_i) => type1104_i.Score) : 0.6f) - 0.08f * (float)Math.Min(3, Method10753_c(P_0)), 0.32f, 1f);
	}

	public static List<Type1104_i> Method10757_E(Type863_A P_0)
	{
		List<Type1104_i> list = new List<Type1104_i>();
		List<Type1104_i> list2 = P_0?.Free?.Log;
		if (list2 == null)
		{
			return list;
		}
		for (int i = 0; i < list2.Count; i++)
		{
			Type1104_i type1104_i = list2[i];
			if (type1104_i.Score < 0f)
			{
				continue;
			}
			string text = type1104_i.Key ?? type1104_i.Title;
			bool flag = false;
			for (int j = i + 1; j < list2.Count; j++)
			{
				if (flag)
				{
					break;
				}
				flag = list2[j].Score >= 0f && (list2[j].Key ?? list2[j].Title) == text;
			}
			if (!flag)
			{
				list.Add(type1104_i);
			}
		}
		return list;
	}

	public static void Method10758_e(Type863_A P_0)
	{
		if (P_0?.Free != null)
		{
			float element = Method10756_d(P_0);
			int num = P_0.Steps.Length;
			P_0.StepScores = Enumerable.Repeat(element, num).ToList();
			P_0.StepIndex = num;
			P_0.Diagnosed = true;
		}
	}
}
