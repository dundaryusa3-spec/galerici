using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Godot;
using Recovered_A;
using Recovered_B;
using Recovered_b;
using ServisJaya;

namespace Recovered_a;

public static class Type424_C
{

	public static readonly string[] field3516_A = new string[6] { "ATX24", "CPU8", "PCIE", "SATA", "FAN", "PANEL" };

	private static readonly string[] field3517_a = new string[28]
	{
		"Mobo", "BoardScrew_0", "BoardScrew_1", "BoardScrew_2", "BoardScrew_3", "RamSlotMesh_0", "RamSlotMesh_1", "RamSlotMesh_2", "RamSlotMesh_3", "SocketLever",
		"Cpu", "Cooler", "CoolerScrew_0", "CoolerScrew_1", "CoolerScrew_2", "CoolerScrew_3", "Ram_0", "Ram_1", "M2", "Drive",
		"Gpu", "Psu", "Plug_ATX24", "Plug_CPU8", "Plug_PCIE", "Plug_SATA", "Plug_FAN", "Plug_PANEL"
	};

	public static string Method3122_A(string P_0)
	{
		return P_0 switch
		{
			"ATX24" => Type870_c.Method6855_b("24-pin motherboard"), 
			"CPU8" => Type870_c.Method6855_b("CPU 8-pin"), 
			"PCIE" => Type870_c.Method6855_b("PCIe kartu grafis"), 
			"SATA" => Type870_c.Method6855_b("SATA disk"), 
			"FAN" => Type870_c.Method6861_a("konektor", "kipas"), 
			_ => Type870_c.Method6855_b("panel depan"), 
		};
	}

	private static IReadOnlyDictionary<string, string> Method3123_A(Type863_A P_0)
	{
		return P_0?.Pc?.Parts ?? new Dictionary<string, string>();
	}

	public static List<string> Method3124_a(Type863_A P_0)
	{
		IReadOnlyDictionary<string, string> readOnlyDictionary = Method3123_A(P_0);
		List<string> list = new List<string> { "ATX24", "CPU8" };
		Type1151_q type1151_q = readOnlyDictionary.Method10881_A(PcSlot.Gpu);
		if (type1151_q != null && type1151_q.Plugs > 0)
		{
			list.Add("PCIE");
		}
		if (readOnlyDictionary.Method10885_B().Any((Type1151_q type1151_q2) => !type1151_q2.IsM2))
		{
			list.Add("SATA");
		}
		list.Add("FAN");
		list.Add("PANEL");
		int num = Math.Clamp(Type841_x.Sim?.Diff.PcCables ?? 5, 3, 6);
		while (list.Count > num)
		{
			list.RemoveAt(list.Count - 1);
		}
		return list;
	}

	public static List<string> Method3125_A(Type863_A P_0, string P_1)
	{
		IReadOnlyDictionary<string, string> readOnlyDictionary = Method3123_A(P_0);
		List<string> list = new List<string>();
		switch (P_1)
		{
		case "Board":
		{
			list.Add("Mobo");
			for (int num2 = 0; num2 < 4; num2++)
			{
				list.Add("BoardScrew_" + num2);
			}
			bool flag = (readOnlyDictionary.Method10881_A(PcSlot.Mobo)?.RamSlots ?? 4) >= 4;
			for (int num3 = 0; num3 < 4; num3++)
			{
				if (flag || num3 % 2 == 1)
				{
					list.Add("RamSlotMesh_" + num3);
				}
			}
			list.Add("SocketLever");
			break;
		}
		case "Cpu":
			list.Add("Cpu");
			break;
		case "Cooler":
		{
			list.Add("Cooler");
			for (int num = 0; num < 4; num++)
			{
				list.Add("CoolerScrew_" + num);
			}
			break;
		}
		case "Ram":
			list.Add("Ram_0");
			if ((readOnlyDictionary.Method10881_A(PcSlot.Ram)?.Sticks ?? 2) >= 2)
			{
				list.Add("Ram_1");
			}
			break;
		case "Storage":
			if (readOnlyDictionary.Method10885_B().Any((Type1151_q type1151_q2) => type1151_q2.IsM2))
			{
				list.Add("M2");
			}
			if (readOnlyDictionary.Method10885_B().Any((Type1151_q type1151_q2) => !type1151_q2.IsM2))
			{
				list.Add("Drive");
			}
			break;
		case "Gpu":
			list.Add("Gpu");
			break;
		case "Cable":
		{
			list.Add("Psu");
			string[] array = field3516_A;
			foreach (string text in array)
			{
				if (text == "PCIE")
				{
					Type1151_q type1151_q = readOnlyDictionary.Method10881_A(PcSlot.Gpu);
					if (type1151_q == null || type1151_q.Plugs <= 0)
					{
						continue;
					}
				}
				if (!(text == "SATA") || readOnlyDictionary.Method10885_B().Any((Type1151_q type1151_q2) => !type1151_q2.IsM2))
				{
					list.Add("Plug_" + text);
				}
			}
			break;
		}
		}
		return list;
	}

	public static string Method3126_A(Type1087_B P_0)
	{
		if (P_0 == null)
		{
			return null;
		}
		return P_0.Kind switch
		{
			StepKind.PcCable => "Cable", 
			StepKind.PcTest => "Test", 
			_ => P_0.Target, 
		};
	}

	public static void Method3127_A(Type256_U P_0)
	{
		string[] array = field3517_a;
		foreach (string text in array)
		{
			Node3D node3D = P_0.Method1854_a(text);
			if (node3D != null)
			{
				P_0.Method1877_B(node3D);
				node3D.Visible = false;
			}
		}
		Node3D node3D2 = P_0.Method1854_a("CaseFan_0");
		if (node3D2 != null)
		{
			node3D2.Visible = Method3123_A(P_0.Ticket).Method10888_c() > 0;
		}
		Method3129_A(P_0, false);
	}

	public static void Method3128_A(Type256_U P_0, Type1087_B P_1)
	{
		string text = Method3126_A(P_1);
		foreach (string item in Method3125_A(P_0.Ticket, text))
		{
			Node3D node3D = P_0.Method1854_a(item);
			if (node3D != null)
			{
				P_0.Method1877_B(node3D);
				node3D.Visible = true;
			}
		}
		if (text == "Test")
		{
			Method3129_A(P_0, true);
		}
	}

	public static void Method3129_A(Type256_U P_0, bool P_1)
	{
		Node3D node3D = P_0.Method1854_a("PowerLed");
		if (node3D != null)
		{
			node3D.Visible = P_1;
		}
	}
}
