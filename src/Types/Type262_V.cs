using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Godot;
using Recovered_B;
using Recovered_C;
using Recovered_F;
using Recovered_G;
using Recovered_a;
using Recovered_b;
using Recovered_c;
using Recovered_f;
using Recovered_g;
using ServisJaya;

namespace Recovered_A;

public sealed class Type262_V
{
	private sealed class Type263_A
	{
		public Node3D field2134_A;

		public Vector3 field2135_A;

		public string field2136_A;

		public Action field2137_A;

		public float field2138_A = 44f;

		public bool field2139_A = true;

		public bool field2140_a;

		public bool field2141_B;

		public string field2142_a;
	}

	private readonly BenchScene field2112_A;

	private readonly Type1103_I field2113_A;

	private readonly List<Type263_A> field2114_A = new List<Type263_A>();

	private bool field2115_A = true;

	private Type263_A field2116_A;

	private Type263_A field2117_a;

	private float field2118_A;

	private float field2119_a;

	private Type268_v field2120_A;

	private Type273_W field2121_A;

	private Type277_S field2122_A;

	private Node3D field2123_A;

	private Type1102_h field2124_A;

	private Vector3 field2125_A;

	private float field2126_B;

	private float field2127_b;

	private float field2128_C;

	private float field2129_c = -1f;

	private bool field2130_a;

	private readonly Random field2131_A = new Random();

	[CompilerGenerated]
	private bool field2132_B;

	private bool field2133_b;

	public bool Active
	{
		[CompilerGenerated]
		get
		{
			return field2132_B;
		}
		[CompilerGenerated]
		private set
		{
			field2132_B = value;
		}
	}

	public string HoverText
	{
		get
		{
			if (field2117_a == null)
			{
				return field2116_A?.field2136_A;
			}
			return Type1076_Y.Method10137_a(field2117_a.field2142_a ?? Type870_c.Method6859_A("{0}: klik lagi", field2117_a.field2136_A));
		}
	}

	public bool Armed => field2117_a != null;

	public Vector3 HoverWorld => (field2117_a ?? field2116_A)?.field2135_A ?? Vector3.Zero;

	public bool SchematicShown
	{
		get
		{
			if (Active && field2120_A != null && GodotObject.IsInstanceValid(field2120_A))
			{
				return field2120_A.SchematicShown;
			}
			return false;
		}
	}

	public Type1102_h Measuring => field2124_A;

	public Type1103_I Device => field2113_A;

	public Type277_S Guide => field2122_A;

	private Type863_A Prop245_T => field2112_A.Ticket;

	private Type1105_J Prop246_F => field2112_A.Ticket.Free;

	private Type73_F Ctx => field2112_A.Ctx;

	private BenchHud Hud => field2112_A.Hud;

	private Type256_U Prop249_D => field2112_A.Dresser;

	private bool AsksItself => field2112_A.CurrentTool == "pinset";

	private int SolderIndex => 1000 + Prop246_F.PadsDone.Count;

	public bool Dirty
	{
		get
		{
			if (!Prop246_F.Cleaned)
			{
				Type1101_H type1101_H = Type1106_j.Method10748_a(Prop245_T);
				if (type1101_H != null)
				{
					return type1101_H.Target == "Dust";
				}
				return false;
			}
			return false;
		}
	}

	internal Type262_V(BenchScene P_0)
	{
		field2112_A = P_0;
		field2113_A = Type1106_j.Method10740_A(P_0.Ticket.DeviceId);
	}

	public static Type1087_B Method1955_A(bool P_0)
	{
		return new Type1087_B
		{
			Kind = StepKind.Screws,
			Tool = "obeng",
			Count = 4,
			Closing = P_0,
			Target = "CoverScrew",
			Title = (P_0 ? Type870_c.Method6860_d("Pasang Cover Belakang") : Type870_c.Method6860_d("Buka Cover Belakang")),
			Instruction = (P_0 ? Type870_c.Method6860_d("[Tahan LMB] di tiap lubang sekrup. Lepas saat jarum di zona HIJAU agar tidak slek.") : Type870_c.Method6860_d("[Tahan LMB] di tiap sekrup. Lepas saat jarum di zona HIJAU agar kepala sekrup tidak rusak."))
		};
	}

	private static Type1087_B Method1956_A()
	{
		return new Type1087_B
		{
			Kind = StepKind.Clean,
			Tool = "kuas",
			Title = Type870_c.Method6860_d("Bersihkan Debu & Kotoran"),
			Instruction = Type870_c.Method6860_d("[Tahan LMB] dan sapukan kuas ke seluruh papan sampai bersih.")
		};
	}

	private static Type1087_B Method1957_A(int P_0)
	{
		return new Type1087_B
		{
			Kind = StepKind.Solder,
			Tool = "solder",
			Count = P_0,
			Target = "Pad",
			Part = "part_solder",
			Title = Type870_c.Method6860_d("Solder Ulang Sambungan"),
			Instruction = Type870_c.Method6860_d("[Tahan LMB] di titik solder sampai timah meleleh. Lepas di zona HIJAU, jangan sampai gosong.")
		};
	}

	private static Type1087_B Method1958_A(string P_0, int P_1)
	{
		return new Type1087_B
		{
			Kind = StepKind.Install,
			Tool = "pinset",
			Part = Type1106_j.Method10741_a(P_0),
			Target = P_0,
			Title = Type1106_j.Method10745_B(P_0, P_1),
			Instruction = Type870_c.Method6860_d("[Seret] part dari Laci Part ke posisi yang berkedip, lalu tekan sampai terpasang.")
		};
	}

	internal void Method1959_a()
	{
		while (Prop246_F.Readings.Count < 6)
		{
			Prop246_F.Readings.Add(-1f);
		}
		field2112_A.Method1467_K();
		Method1988_f();
		if (Type277_S.Pending && Prop246_F.Guided && field2113_A != null)
		{
			field2122_A = new Type277_S(field2112_A, this, field2113_A);
		}
	}

	internal void Method1960_B()
	{
		Active = true;
		field2115_A = true;
		field2116_A = (field2117_a = null);
		field2124_A = null;
		field2129_c = -1f;
		Prop249_D.Method1880_B();
		field2112_A.Method1467_K();
		Method1988_f();
		field2120_A = Hud.Method896_A(HudSlot.Note, new Type268_v(this, Prop245_T));
		field2120_A.A(Method1991_G);
		field2120_A.B(Method1992_g);
		field2121_A = new Type273_W(this, field2112_A);
		Hud.World.AddChild(field2121_A, forceReadableName: false, Node.InternalMode.Disabled);
		Method1962_A(field2112_A.CurrentTool);
		field2122_A?.Method2084_b();
	}

	internal void Method1961_b()
	{
		if (Active)
		{
			Active = false;
			field2122_A?.Method2085_C();
			Method1968_A(null);
			field2117_a = null;
			field2124_A = null;
			if (field2120_A != null && GodotObject.IsInstanceValid(field2120_A))
			{
				field2120_A.QueueFree();
			}
			if (field2121_A != null && GodotObject.IsInstanceValid(field2121_A))
			{
				field2121_A.QueueFree();
			}
			field2120_A = null;
			field2121_A = null;
			Method1974_E();
			Hud.Method921_c(null);
			Hud.Method918_b(null);
		}
	}

	internal void Method1962_A(string P_0)
	{
		if (Active)
		{
			field2115_A = true;
			Method1968_A(null);
			field2117_a = null;
			field2124_A = null;
			field2129_c = -1f;
			Method1974_E();
			Type86_g right = field2112_A.Hands.Right;
			if (P_0 == "multimeter")
			{
				right.GripBack = 0.034f;
				right.field899_B = 9f;
				right.field898_a = 16f;
				right.Method800_a(Method1963_C());
				field2112_A.Multimeter.Method1314_A(58f);
				field2112_A.Multimeter.Method1312_A("----", "V");
			}
			field2120_A?.Method2014_A(P_0 == "multimeter" && Prop246_F.CoverOff);
			Hud.Method876_B();
			Hud.Method921_c(Method1964_a(P_0));
		}
	}

	private float Method1963_C()
	{
		IReadOnlyList<Node3D> readOnlyList = Prop249_D.Method1855_B("TP");
		if (readOnlyList.Count <= 0)
		{
			return 0.016f;
		}
		return Mathf.Max(0.006f, Ctx.Method628_a(Ctx.Method643_A(readOnlyList[0])).Y + 0.007f);
	}

	private string Method1964_a(string P_0)
	{
		if (P_0 == null)
		{
			return Type870_c.Method6859_A("Tidak ada daftar langkah. Pilih {0}, lalu klik bagian radio yang mau dikerjakan.", Method1993_B(Type870_c.Method6861_a("bebas", "alat")));
		}
		if (!Prop246_F.CoverOff && P_0 != "obeng")
		{
			return Type870_c.Method6859_A("Cover belakangnya masih terpasang. Buka dulu sekrupnya dengan {0}.", Method1993_B(Type870_c.Method6861_a("bebas", "obeng")));
		}
		return P_0 switch
		{
			"obeng" => Prop246_F.CoverOff ? Type870_c.Method6859_A("{0}: klik dudukan sekrup di sudut radio untuk memasang cover belakangnya kembali.", Method1993_B(Type870_c.Method6855_b("Obeng"))) : Type870_c.Method6859_A("{0}: klik sekrup cover untuk melepasnya.", Method1993_B(Type870_c.Method6855_b("Obeng"))), 
			"kuas" => Type870_c.Method6859_A("{0}: klik papan untuk menyapu debu dan karatnya.", Method1993_B(Type870_c.Method6861_a("bebas", "Kuas"))), 
			"multimeter" => Type870_c.Method6859_A("{0}: klik titik uji (TP), lalu bandingkan angkanya dengan kartu {1}.", Method1993_B(Type870_c.Method6855_b("Multimeter")), Method1993_B(Type870_c.Method6855_b("Skema"))), 
			"solder" => Type870_c.Method6859_A("{0}: klik solderan yang kusam atau retak untuk menyoldernya ulang.", Method1993_B(Type870_c.Method6861_a("panduan", "Solder"))), 
			"pinset" => Type870_c.Method6859_A("{0}: klik komponen yang mau diganti, lalu klik sekali lagi untuk yakin.", Method1993_B(Type870_c.Method6861_a("bebas", "Pinset"))), 
			_ => null, 
		};
	}

	private Vector3 Method1965_A(Node3D P_0)
	{
		Transform3D transform3D = Prop249_D.Method1876_a(P_0);
		if (!(P_0.GetParent() is Node3D node3D))
		{
			return transform3D.Origin;
		}
		return node3D.GlobalTransform * transform3D.Origin;
	}

	private void Method1966_c()
	{
		field2115_A = false;
		field2114_A.Clear();
		string currentTool = field2112_A.CurrentTool;
		if (currentTool == null)
		{
			return;
		}
		if (!Prop246_F.CoverOff)
		{
			if (currentTool != "obeng")
			{
				return;
			}
			{
				foreach (Node3D item in Prop249_D.Method1855_B("CoverScrew"))
				{
					field2114_A.Add(new Type263_A
					{
						field2134_A = item,
						field2135_A = Ctx.Method643_A(item),
						field2136_A = Type870_c.Method6855_b("Sekrup cover"),
						field2137_A = delegate
						{
							Method1976_A(Method1955_A(false));
						}
					});
				}
				return;
			}
		}
		switch (currentTool)
		{
		case "obeng":
		{
			foreach (Node3D item2 in Prop249_D.Method1855_B("CoverScrew"))
			{
				field2114_A.Add(new Type263_A
				{
					field2134_A = item2,
					field2135_A = Method1965_A(item2) + Vector3.Down * 0.014f,
					field2136_A = Type870_c.Method6855_b("Dudukan sekrup cover"),
					field2139_A = false,
					field2141_B = true,
					field2142_a = Type870_c.Method6859_A("{0}: klik lagi untuk memasang cover", Type870_c.Method6855_b("Dudukan sekrup cover")),
					field2137_A = Method1977_e
				});
			}
			break;
		}
		case "multimeter":
		{
			IReadOnlyList<Node3D> readOnlyList2 = Prop249_D.Method1855_B("TP");
			Type1102_h[] points = field2113_A.Points;
			foreach (Type1102_h type1102_h in points)
			{
				if (type1102_h.Index >= 0 && type1102_h.Index < readOnlyList2.Count)
				{
					Type1102_h field2145_A = type1102_h;
					Vector3 field2146_A = Ctx.Method643_A(readOnlyList2[type1102_h.Index]);
					field2114_A.Add(new Type263_A
					{
						field2134_A = readOnlyList2[type1102_h.Index],
						field2135_A = field2146_A,
						field2136_A = type1102_h.Name,
						field2138_A = 40f,
						field2140_a = true,
						field2137_A = delegate
						{
							Method1984_A(field2145_A, field2146_A);
						}
					});
				}
			}
			break;
		}
		case "solder":
		{
			IReadOnlyList<Node3D> readOnlyList3 = Prop249_D.Method1855_B("Pad");
			for (int num3 = 0; num3 < readOnlyList3.Count; num3++)
			{
				int field2148_A = num3;
				Node3D node3D2 = (readOnlyList3[num3].Visible ? readOnlyList3[num3] : (Prop249_D.Method1854_a(string.Concat(readOnlyList3[num3].Name, "_Bad")) ?? readOnlyList3[num3]));
				field2114_A.Add(new Type263_A
				{
					field2134_A = node3D2,
					field2135_A = Ctx.Method643_A(node3D2),
					field2136_A = Type1106_j.Method10742_A("Pad", num3),
					field2138_A = 38f,
					field2137_A = delegate
					{
						Method1979_a(field2148_A);
					}
				});
			}
			break;
		}
		case "pinset":
		{
			string[] array = new string[6] { "Fuse", "C", "Q", "IC", "R", "Speaker" };
			foreach (string text in array)
			{
				IReadOnlyList<Node3D> readOnlyList = Prop249_D.Method1855_B(text);
				for (int num2 = 0; num2 < readOnlyList.Count; num2++)
				{
					string field2151_A = text;
					int field2152_A = num2;
					Node3D node3D = (readOnlyList[num2].Visible ? readOnlyList[num2] : (Prop249_D.Method1854_a(string.Concat(readOnlyList[num2].Name, "_Bad")) ?? readOnlyList[num2]));
					string text2 = Type1106_j.Method10742_A(text, num2) + " · " + Type870_c.Method6855_b(Type1106_j.Method10743_B(text));
					Type263_A field2150_A = new Type263_A
					{
						field2134_A = node3D,
						field2135_A = Ctx.Method643_A(node3D),
						field2136_A = text2,
						field2142_a = Type870_c.Method6859_A("{0}: klik lagi untuk mengganti", text2)
					};
					field2150_A.field2137_A = delegate
					{
						Method1982_A(field2150_A, field2151_A, field2152_A);
					};
					field2114_A.Add(field2150_A);
				}
			}
			break;
		}
		}
	}

	private Type263_A Method1967_D()
	{
		Type263_A result = null;
		float num = float.MaxValue;
		float num2 = (Type976_p.IsMobile ? 1.7f : 1f);
		foreach (Type263_A item in field2114_A)
		{
			float num3 = Ctx.Method639_b(item.field2135_A);
			if (!(num3 > item.field2138_A * num2) && !(num3 >= num))
			{
				num = num3;
				result = item;
			}
		}
		return result;
	}

	private void Method1968_A(Type263_A P_0)
	{
		if (P_0 != field2116_A)
		{
			Type263_A type263_A = field2116_A;
			if (type263_A != null && type263_A.field2139_A && type263_A.field2134_A != null)
			{
				Ctx.Method647_A(field2116_A.field2134_A, false);
			}
			field2116_A = P_0;
			if (P_0 != null && P_0.field2139_A && P_0.field2134_A != null)
			{
				Ctx.Method647_A(P_0.field2134_A, true);
			}
		}
	}

	private bool Method1969_d()
	{
		IReadOnlyList<Node3D> readOnlyList = Prop249_D.Method1855_B("Screw");
		if (readOnlyList.Count < 3)
		{
			return false;
		}
		Vector3 vector = Ctx.Method636_A(Ctx.Method628_a(Method1965_A(readOnlyList[0])).Y);
		float num = float.MaxValue;
		float num2 = float.MinValue;
		float num3 = float.MaxValue;
		float num4 = float.MinValue;
		foreach (Node3D item in readOnlyList)
		{
			Vector3 vector2 = Method1965_A(item);
			num = Mathf.Min(num, vector2.X);
			num2 = Mathf.Max(num2, vector2.X);
			num3 = Mathf.Min(num3, vector2.Z);
			num4 = Mathf.Max(num4, vector2.Z);
		}
		if (vector.X >= num - 0.008f && vector.X <= num2 + 0.008f && vector.Z >= num3 - 0.008f)
		{
			return vector.Z <= num4 + 0.008f;
		}
		return false;
	}

	internal void Method1970_A(float P_0)
	{
		if (Active)
		{
			if (field2115_A)
			{
				Method1966_c();
			}
			if (field2119_a > 0f)
			{
				field2119_a -= P_0;
			}
			if (field2117_a != null && (field2118_A -= P_0) <= 0f)
			{
				field2117_a = null;
			}
			if (field2133_b && (Type841_x.State?.Method6802_A("part_solder") ?? 0) > 0)
			{
				Method1974_E();
			}
			bool flag = field2112_A.PointerOnDesk && (!Type976_p.IsMobile || field2112_A.MouseDown);
			Method1968_A(flag ? Method1967_D() : null);
			Method1986_b(P_0);
			field2122_A?.Method2091_A(P_0);
		}
	}

	internal void Method1971_a(float P_0)
	{
		field2122_A?.Method2092_A(P_0, field2112_A.Game);
	}

	internal void Method1972_A(InputEvent P_0)
	{
		if (!Active || !(P_0 is InputEventMouseButton inputEventMouseButton) || inputEventMouseButton.ButtonIndex != MouseButton.Left || !inputEventMouseButton.Pressed)
		{
			return;
		}
		if (field2115_A)
		{
			Method1966_c();
		}
		string currentTool = field2112_A.CurrentTool;
		Type263_A type263_A = Method1967_D();
		if (type263_A != null)
		{
			if (field2117_a != null && type263_A != field2117_a)
			{
				field2117_a = null;
			}
			if ((Type976_p.IsMobile || type263_A.field2141_B) && !type263_A.field2140_a && field2117_a != type263_A && !AsksItself)
			{
				field2117_a = type263_A;
				field2118_A = 4f;
				Ctx.Method663_A("ui_click", -8f);
				return;
			}
			bool num = field2117_a == type263_A;
			type263_A.field2137_A?.Invoke();
			if (num && field2117_a == type263_A && !AsksItself)
			{
				field2117_a = null;
			}
			return;
		}
		field2117_a = null;
		if (currentTool == null)
		{
			Method1975_A(Type870_c.Method6855_b("Pilih alat dulu"), Ctx.Method636_A(0.02f));
		}
		else if (!Prop246_F.CoverOff)
		{
			if (currentTool != "obeng")
			{
				Method1975_A(Type870_c.Method6855_b("Covernya masih terpasang"), Ctx.Method636_A(0.04f));
			}
		}
		else if (currentTool == "kuas" && Method1969_d())
		{
			Method1978_F();
		}
	}

	private void Method1974_E()
	{
		if (field2133_b)
		{
			field2133_b = false;
			Hud.Method926_a(null);
			if (Hud.Drawer.Wanted == "part_solder")
			{
				Hud.Drawer.Method1054_D(null);
			}
		}
	}

	private void Method1975_A(string P_0, Vector3 P_1, bool P_2 = true)
	{
		if (!(field2119_a > 0f))
		{
			field2119_a = 0.9f;
			Ctx.Method655_A(Type1076_Y.Method10137_a(P_0), Type1419_p.field13943_E, P_1, 30);
			if (P_2)
			{
				Ctx.Method663_A("ui_error", -10f);
			}
		}
	}

	private void Method1976_A(Type1087_B P_0)
	{
		Method1968_A(null);
		field2112_A.Method1469_a(P_0);
	}

	private void Method1977_e()
	{
		ScrewsGame.Method4155_a(Ctx, Prop249_D.Method1854_a("BackCover"));
		if (field2123_A != null)
		{
			field2123_A.Visible = false;
		}
		Method1976_A(Method1955_A(true));
	}

	private void Method1978_F()
	{
		if (!Dirty)
		{
			Method1975_A(Type870_c.Method6855_b("Papannya sudah bersih"), Ctx.Method636_A(0.03f), false);
			return;
		}
		if (field2123_A != null)
		{
			field2123_A.Visible = false;
		}
		Method1976_A(Method1956_A());
	}

	private void Method1979_a(int P_0)
	{
		Vector3 vector = field2116_A?.field2135_A ?? Ctx.Method636_A(0.02f);
		Type1101_H type1101_H = Type1106_j.Method10748_a(Prop245_T);
		if (type1101_H == null || !(type1101_H.Target == "Pad") || !((ReadOnlySpan<int>)type1101_H.Pads).Contains(P_0) || Prop246_F.PadsDone.Contains(P_0))
		{
			Method1975_A(Type870_c.Method6855_b("Solderan ini masih bagus"), vector, false);
			return;
		}
		Type1218_G sim = Type841_x.Sim;
		if (sim != null && sim.OutageNow)
		{
			Method1975_A(Type870_c.Method6855_b("Listrik padam: solder tidak panas"), vector);
		}
		else if ((Type841_x.State?.Method6802_A("part_solder") ?? 0) <= 0 && !SolderGame.Method4803_A(Prop245_T, SolderIndex))
		{
			Method1975_A(Type870_c.Method6855_b("Timah solder habis"), vector);
			Hud.Drawer.Method1054_D("part_solder");
			Hud.Drawer.Method1055_A(true);
			string text = Type1082_a.Method10206_b("part_solder")?.Name ?? Type870_c.Method6860_d("Timah Solder");
			Hud.Method926_a(BenchHud.Method925_D(Type870_c.Method6855_b(text)), true);
			field2133_b = true;
		}
		else
		{
			List<int> list = type1101_H.Pads.Where((int item) => !Prop246_F.PadsDone.Contains(item)).ToList();
			Prop249_D.Method1861_A(list);
			Method1976_A(Method1957_A(list.Count));
		}
	}

	internal int Method1981_a(Type1087_B P_0)
	{
		if (P_0.Kind != StepKind.Solder)
		{
			return Prop246_F.Log.Count;
		}
		return SolderIndex;
	}

	private void Method1982_A(Type263_A P_0, string P_1, int P_2)
	{
		if (field2117_a != P_0)
		{
			field2117_a = P_0;
			field2118_A = 4f;
			Ctx.Method663_A("ui_click", -8f);
		}
		else
		{
			field2117_a = null;
			Prop249_D.Method1860_a(P_1, P_2);
			Method1976_A(Method1958_A(P_1, P_2));
		}
	}

	public static string Method1983_B(float P_0)
	{
		return ProbeGame.Method3323_A(P_0);
	}

	private void Method1984_A(Type1102_h P_0, Vector3 P_1)
	{
		if (field2124_A != P_0)
		{
			field2124_A = P_0;
			field2125_A = P_1;
			field2126_B = 0f;
			field2128_C = 0f;
			field2129_c = -1f;
			field2127_b = 0.9f / Mathf.Max(0.5f, Ctx.Method624_A("multimeter"));
			Type1106_j.Method10754_A(Prop245_T, P_0.Index, out field2130_a);
			Type86_g right = field2112_A.Hands.Right;
			right.Method799_A(P_1 + Vector3.Up * 0.0006f);
			right.Method802_A(0.0008f);
			right.field901_C = 0.5f;
			Ctx.Method663_A("probe_touch", -6f);
			Ctx.Method659_A(P_1, 5);
		}
	}

	private float Method1985_A(Type1102_h P_0)
	{
		bool flag;
		float num = Type1106_j.Method10754_A(Prop245_T, P_0.Index, out flag);
		Random random = new Random(Prop245_T.Seed * 31 + P_0.Index * 131 + 7);
		float num2 = ((float)random.NextDouble() * 2f - 1f) * 0.018f;
		if (!(num <= 0.001f))
		{
			return P_0.Nominal * num * (1f + num2);
		}
		return 0.01f + (float)random.NextDouble() * 0.02f;
	}

	private void Method1986_b(float P_0)
	{
		Type86_g right = field2112_A.Hands.Right;
		if (field2129_c >= 0f && (field2129_c -= P_0) < 0f)
		{
			right.Method802_A(0f);
			right.field901_C = 1f;
			right.Method800_a(Method1963_C());
		}
		if (field2124_A == null)
		{
			return;
		}
		field2126_B += P_0;
		field2128_C -= P_0;
		float num = Method1985_A(field2124_A);
		bool flag = field2126_B >= field2127_b;
		if (!flag || field2130_a)
		{
			if (field2128_C <= 0f)
			{
				field2128_C = 0.07f;
				float num2 = ((field2130_a && flag) ? 0.55f : (0.35f * (1f - field2126_B / field2127_b)));
				float num3 = Mathf.Max(0f, num * (1f + ((float)field2131_A.NextDouble() * 2f - 1f) * num2) + ((float)field2131_A.NextDouble() - 0.5f) * 0.04f);
				field2112_A.Multimeter.Method1312_A(Method1983_B(num3), "V");
			}
			if (!flag || field2126_B < field2127_b + 1.5f)
			{
				return;
			}
			Prop246_F.Readings[field2124_A.Index] = -2f;
			Ctx.Method655_A(Type870_c.Method6855_b("TIDAK STABIL"), Type1419_p.field13943_E, field2112_A.Multimeter.ScreenPos, 28);
		}
		else
		{
			field2112_A.Multimeter.Method1312_A(Method1983_B(num), "V");
			Prop246_F.Readings[field2124_A.Index] = num;
			Ctx.Method663_A("multimeter_beep", -8f);
		}
		field2124_A = null;
		field2129_c = 0.35f;
		field2120_A?.Method2015_A();
	}

	private void Method1988_f()
	{
		if (!Dirty || !Prop246_F.CoverOff)
		{
			if (field2123_A != null && GodotObject.IsInstanceValid(field2123_A))
			{
				field2123_A.Visible = false;
			}
			if (!Dirty && field2123_A != null && GodotObject.IsInstanceValid(field2123_A))
			{
				field2123_A.QueueFree();
				field2123_A = null;
			}
			return;
		}
		if (field2123_A != null && GodotObject.IsInstanceValid(field2123_A))
		{
			field2123_A.Visible = true;
			return;
		}
		IReadOnlyList<Node3D> readOnlyList = Prop249_D.Method1855_B("Screw");
		IReadOnlyList<Node3D> readOnlyList2 = Prop249_D.Method1855_B("TP");
		if (readOnlyList.Count < 3 || field2112_A.DeviceHolder == null)
		{
			return;
		}
		Node3D deviceHolder = field2112_A.DeviceHolder;
		field2123_A = new Node3D
		{
			Name = "FreeDust"
		};
		deviceHolder.AddChild(field2123_A, forceReadableName: false, Node.InternalMode.Disabled);
		float num = float.MaxValue;
		float num2 = float.MinValue;
		float num3 = float.MaxValue;
		float num4 = float.MinValue;
		foreach (Node3D item in readOnlyList)
		{
			Vector3 vector = deviceHolder.ToLocal(Method1965_A(item));
			num = Mathf.Min(num, vector.X);
			num2 = Mathf.Max(num2, vector.X);
			num3 = Mathf.Min(num3, vector.Z);
			num4 = Mathf.Max(num4, vector.Z);
		}
		float num5 = ((readOnlyList2.Count > 0) ? deviceHolder.ToLocal(readOnlyList2[0].GlobalPosition).Y : (deviceHolder.ToLocal(Method1965_A(readOnlyList[0])).Y - 0.0016f));
		Random random = new Random(Prop245_T.Seed * 17 + 5);
		SphereMesh mesh = new SphereMesh
		{
			Radius = 1f,
			Height = 2f,
			RadialSegments = 7,
			Rings = 4
		};
		StandardMaterial3D[] array = new Color[3]
		{
			new Color("#8F897E"),
			new Color("#7F796F"),
			new Color("#9C958A")
		}.Select((Color P_0) => new StandardMaterial3D
		{
			AlbedoColor = P_0,
			Roughness = 0.95f
		}).ToArray();
		StandardMaterial3D standardMaterial3D = new StandardMaterial3D
		{
			AlbedoColor = new Color("#4FA890"),
			Roughness = 0.9f
		};
		for (int num6 = 0; num6 < 54; num6++)
		{
			bool flag = num6 >= 50;
			float num7 = (flag ? (0.0055f + (float)random.NextDouble() * 0.002f) : (0.0028f + (float)random.NextDouble() * 0.0038f));
			MeshInstance3D node = new MeshInstance3D
			{
				Mesh = mesh,
				MaterialOverride = (flag ? standardMaterial3D : array[num6 % array.Length]),
				CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
				Position = new Vector3(Mathf.Lerp(num, num2, (float)random.NextDouble()), num5 + 0.0004f, Mathf.Lerp(num3, num4, (float)random.NextDouble())),
				Scale = new Vector3(num7, num7 * (flag ? 0.12f : 0.3f), num7 * (0.75f + (float)random.NextDouble() * 0.5f)),
				RotationDegrees = new Vector3(0f, (float)random.NextDouble() * 360f, 0f)
			};
			field2123_A.AddChild(node, forceReadableName: false, Node.InternalMode.Disabled);
		}
	}

	internal void Method1989_A(Type1087_B P_0, float P_1)
	{
		switch (P_0.Kind)
		{
		case StepKind.Screws:
			Prop246_F.CoverOff = !P_0.Closing;
			break;
		case StepKind.Clean:
			Prop246_F.Cleaned = true;
			break;
		case StepKind.Solder:
			foreach (int item2 in Prop249_D.Method1862_C("Pad"))
			{
				if (!Prop246_F.PadsDone.Contains(item2))
				{
					Prop246_F.PadsDone.Add(item2);
				}
			}
			break;
		case StepKind.Install:
		{
			string item = $"{P_0.Target}_{Prop249_D.Method1859_b(P_0.Target)}";
			if (!Prop246_F.Replaced.Contains(item))
			{
				Prop246_F.Replaced.Add(item);
			}
			break;
		}
		}
		string key = P_0.Kind switch
		{
			StepKind.Screws => P_0.Closing ? "cover-close" : "cover-open", 
			StepKind.Install => $"install:{P_0.Target}_{Prop249_D.Method1859_b(P_0.Target)}", 
			StepKind.Solder => "solder:" + string.Join(",", Prop249_D.Method1862_C("Pad")), 
			_ => P_0.Kind.ToString(), 
		};
		string title = ((P_0.Kind == StepKind.Install) ? Type1106_j.Method10744_a(P_0.Target, Prop249_D.Method1859_b(P_0.Target)) : P_0.Title);
		Prop246_F.Log.Add(new Type1104_i
		{
			Title = title,
			Key = key,
			Score = Mathf.Clamp(P_1, 0f, 1f),
			Part = P_0.Part
		});
		StepKind kind = P_0.Kind;
		if ((uint)(kind - 7) <= 2u)
		{
			Prop246_F.LastTest = 0;
			for (int i = 0; i < Prop246_F.Readings.Count; i++)
			{
				Prop246_F.Readings[i] = -1f;
			}
		}
		Type814_X.Method6298_a(Prop245_T);
	}

	internal void Method1990_B(Type1087_B P_0)
	{
		if (P_0.Kind == StepKind.Screws && !(P_0.Target != "CoverScrew") && !P_0.Closing)
		{
			Node3D node3D = Prop249_D.Method1854_a("BackCover");
			if (node3D != null && node3D.Visible)
			{
				ScrewsGame.Method4154_A(Ctx, node3D);
			}
		}
	}

	public void Method1991_G()
	{
		if (!Active)
		{
			return;
		}
		bool flag = Type1106_j.Method10751_b(Prop245_T);
		Prop246_F.Tests++;
		Prop246_F.LastTest = ((!flag) ? 1 : 2);
		string title = (flag ? Type870_c.Method6860_d("Tes nyala: normal") : Type870_c.Method6860_d("Tes nyala: masih rusak"));
		if (Prop246_F.Log.Count > 0)
		{
			List<Type1104_i> log = Prop246_F.Log;
			if (log[log.Count - 1].Score < 0f)
			{
				List<Type1104_i> log2 = Prop246_F.Log;
				log2[log2.Count - 1].Title = title;
				goto IL_00c9;
			}
		}
		Prop246_F.Log.Add(new Type1104_i
		{
			Title = title
		});
		goto IL_00c9;
		IL_00c9:
		Hud.Method915_a(flag ? Type870_c.Method6855_b("NYALA!") : Type870_c.Method6855_b("MASIH RUSAK"), flag ? Type1419_p.field13945_F : Type1419_p.field13947_G);
		Hud.Method918_b(Type1106_j.Method10755_D(Prop245_T));
		Type841_x.Audio?.Method561_A(flag ? "quiz_correct" : "quiz_wrong", -4f);
		if (!flag)
		{
			field2112_A.Method1405_A(0.15f);
		}
		Hud.Method876_B();
		Type814_X.Method6298_a(Prop245_T);
	}

	public void Method1992_g()
	{
		if (!Active)
		{
			return;
		}
		if (Prop246_F.CoverOff)
		{
			Hud.Method918_b(Type1076_Y.Method10137_a(Type870_c.Method6859_A("Cover belakangnya belum dipasang: klik dudukan sekrup cover dengan {0}.", BenchHud.Method874_A(Type870_c.Method6861_a("bebas", "obeng"), Type1419_p.field13943_E))));
			Type841_x.Audio?.Method561_A("ui_error", -8f);
			return;
		}
		if (Type1106_j.Method10751_b(Prop245_T) && Prop246_F.Guided)
		{
			field2122_A?.Method2087_D();
			Type841_x.State?.Method6805_A("free_tour_done");
		}
		field2112_A.Method1472_M();
	}

	[CompilerGenerated]
	internal static string Method1993_B(string P_0)
	{
		return BenchHud.Method874_A(P_0, Type1419_p.field13943_E);
	}

	[CompilerGenerated]
	private void Method1994_H()
	{
		Method1976_A(Method1955_A(false));
	}

	[CompilerGenerated]
	private bool Method1995_B(int P_0)
	{
		return !Prop246_F.PadsDone.Contains(P_0);
	}
}
