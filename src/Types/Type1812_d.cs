using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_C;
using Recovered_D;
using Recovered_a;
using Recovered_c;
using Recovered_k;
using Recovered_m;
using ServisJaya;

namespace Recovered_r;

public class Type1812_d : Type2110_U
{
	private sealed class Type1813_A
	{
		public string field15635_A;

		public string field15636_a;

		public string[] field15637_A;

		public string[] field15638_a;

		public Func<int> field15639_A;

		public Func<int, string> field15640_A;

		public readonly List<Type1446_h> field15641_A = new List<Type1446_h>();

		public Label field15642_A;
	}

	public class Type1814_a : Type2111_A
	{
		public static readonly StringName field15643_A = "Build";

		public static readonly StringName field15644_a = "Sync";

		public static readonly StringName field15645_B = "Choose";

		public static readonly StringName field15646_b = "Selected";

		public static readonly StringName field15647_C = "CanChoose";
	}

	public class Type1815_B : Type2112_a
	{
	}

	public class Type1816_b : Type2113_B
	{
	}

	private readonly List<Type1813_A> field15634_A = new List<Type1813_A>();

	public Type1812_d()
	{
		field13976_A = 1080f;
		field13975_B = true;
		field13979_A = "paper_rustle";
	}

	protected override void Virtual_A(VBoxContainer P_0)
	{
		Type1218_G field15650_A = Type841_x.Sim;
		P_0.AddThemeConstantOverride("separation", 12);
		if (field15650_A == null)
		{
			return;
		}
		field15650_A.Method11759_J();
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(14);
		hBoxContainer.AddChild(new Type2063_s
		{
			field17311_A = Type1472_V.Kind.List,
			field17310_A = 58f
		}, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(0);
		vBoxContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		vBoxContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		vBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("ATURAN KONTER"), 38, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6859_A("{0} mengikuti perintah ini. Bisa diubah kapan saja.", "Pak Budi"), 22, Type1419_p.field13940_c, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		Type2122_x type2122_x = new Type2122_x();
		type2122_x.A(base.Method14116_C);
		hBoxContainer.AddChild(type2122_x, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		bool anyTech = field15650_A.AnyTech;
		field15634_A.Add(new Type1813_A
		{
			field15635_A = "accept",
			field15636_a = Type870_c.Method6855_b("Terima servis"),
			field15639_A = () => (int)field15650_A.KasirAcceptRule,
			field15637_A = new string[3]
			{
				Type870_c.Method6855_b("Semua"),
				Type870_c.Method6855_b("Yang sanggup teknisi"),
				Type870_c.Method6855_b("Panggil saya")
			},
			field15638_a = new string[3]
			{
				Type870_c.Method6855_b("Ia menerima semua servis yang datang, sampai rak penuh."),
				anyTech ? Type870_c.Method6855_b("Ia menerima yang bisa dikerjakan teknisi yang masuk hari ini. Untuk yang lain ia memanggilmu.") : Type870_c.Method6855_b("Belum ada teknisi: untuk setiap servis ia memanggilmu. Serah terima dan paket data tetap ia layani."),
				Type870_c.Method6855_b("Untuk setiap servis baru ia memanggilmu. Serah terima dan paket data tetap ia layani.")
			}
		});
		field15634_A.Add(new Type1813_A
		{
			field15635_A = "haggle",
			field15636_a = Type870_c.Method6855_b("Kalau ditawar"),
			field15639_A = () => (int)field15650_A.KasirHaggleRule,
			field15637_A = new string[3]
			{
				Type870_c.Method6855_b("Turun ke Murah"),
				Type870_c.Method6855_b("Bertahan di Wajar"),
				Type870_c.Method6855_b("Panggil saya")
			},
			field15638_a = new string[3]
			{
				Type870_c.Method6855_b("Ia langsung memberi harga murah. Pelanggan jarang pergi, untungmu lebih kecil."),
				field15650_A.Prop2158_K.Tawar ? Type870_c.Method6859_A("Ia bertahan di harga wajar. Berkat kursusnya, sekitar {0} dari 10 penawar tetap setuju.", Mathf.RoundToInt(6f)) : Type870_c.Method6855_b("Ia bertahan di harga wajar. Tanpa kursus Pandai Menawar, penawar pergi."),
				Type870_c.Method6855_b("Ia memanggilmu. Kamu yang memutuskan harganya.")
			},
			field15640_A = (int num) => (!field15650_A.Method11775_A((KasirHaggle)num, out var text)) ? text : null
		});
		field15634_A.Add(new Type1813_A
		{
			field15635_A = "claim",
			field15636_a = Type870_c.Method6855_b("Klaim garansi"),
			field15639_A = () => (int)field15650_A.KasirClaimOrder,
			field15637_A = new string[3]
			{
				Type870_c.Method6855_b("Terima semua"),
				Type870_c.Method6855_b("Panggil saya"),
				Type870_c.Method6861_a("kasir", "Periksa sendiri")
			},
			field15638_a = new string[3]
			{
				Type870_c.Method6855_b("Ia menerima setiap klaim tanpa memeriksa, yang palsu juga. Servis ulangnya gratis."),
				Type870_c.Method6855_b("Ia memanggilmu. Kamu yang memeriksa dan memutuskan."),
				Type870_c.Method6859_A("Ia memeriksa nota dan segelnya. Sekitar {0} dari 10 klaim palsu ketahuan dan ditolak.", Mathf.RoundToInt(field15650_A.Diff.KasirCatch * 10f))
			},
			field15640_A = (int num) => (!field15650_A.Method11776_A((KasirClaimRule)num, out string text)) ? text : null
		});
		field15634_A.Add(new Type1813_A
		{
			field15635_A = "full",
			field15636_a = Type870_c.Method6855_b("Rak penuh"),
			field15639_A = () => (int)field15650_A.KasirFullRule,
			field15637_A = new string[3]
			{
				Type870_c.Method6855_b("Tolak"),
				Type870_c.Method6855_b("Minta balik besok"),
				Type870_c.Method6855_b("Tunggu dulu")
			},
			field15638_a = new string[3]
			{
				Type870_c.Method6855_b("Pelanggan ditolak. Servisnya hilang dan reputasi turun sedikit."),
				Type870_c.Method6855_b("Pelanggan diminta datang lagi besok pagi. Yang butuh hari ini juga tetap pergi."),
				Type870_c.Method6855_b("Kalau ada servisan yang hampir selesai, pelanggan menunggu di konter. Kalau tidak, ia diminta balik besok.")
			}
		});
		int field15651_A = Math.Min(2, Math.Max(0, field15650_A.QueueCapacity - 1));
		field15634_A.Add(new Type1813_A
		{
			field15635_A = "reserve",
			field15636_a = Type870_c.Method6855_b("Sisakan tempat rak"),
			field15639_A = () => field15650_A.KasirReserve,
			field15637_A = new string[3]
			{
				Type870_c.Method6855_b("Tidak ada"),
				Type870_c.Method6855_b("1 tempat"),
				Type870_c.Method6855_b("2 tempat")
			},
			field15638_a = new string[3]
			{
				Type870_c.Method6855_b("Ia memakai semua tempat di rak antrian."),
				Type870_c.Method6855_b("Ia menyisakan 1 tempat di rak untuk servis yang kamu terima sendiri."),
				Type870_c.Method6855_b("Ia menyisakan 2 tempat di rak untuk servis yang kamu terima sendiri.")
			},
			field15640_A = (int num) => (num > field15651_A) ? Type870_c.Method6855_b("Rak antrianmu terlalu kecil") : null
		});
		foreach (Type1813_A item in field15634_A)
		{
			P_0.AddChild(Method16181_A(item), forceReadableName: false, InternalMode.Disabled);
		}
		Method16183_a();
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(14);
		hBoxContainer2.Alignment = BoxContainer.AlignmentMode.End;
		Type1446_h type1446_h = Type1419_p.Method14075_A(Type870_c.Method6855_b("Selesai"), BtnStyle.Yellow, 26, base.Method14116_C);
		type1446_h.Name = "RulesDone";
		hBoxContainer2.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
	}

	private Control Method16181_A(Type1813_A P_0)
	{
		Type2088_v type2088_v = new Type2088_v
		{
			field17398_A = 14,
			field17399_a = 10,
			field17400_B = 10,
			field17401_b = 3,
			field17396_A = Type1419_p.field13936_a,
			Name = "Rule_" + P_0.field15635_A
		};
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(16);
		type2088_v.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		Label label = Type1419_p.Method14073_A(P_0.field15636_a, 24, Type1419_p.field13939_C, true);
		label.CustomMinimumSize = new Vector2(190f, 0f);
		label.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		hBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(6);
		vBoxContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		HFlowContainer hFlowContainer = new HFlowContainer
		{
			SizeFlagsHorizontal = SizeFlags.ExpandFill
		};
		hFlowContainer.AddThemeConstantOverride("h_separation", 8);
		hFlowContainer.AddThemeConstantOverride("v_separation", 6);
		for (int i = 0; i < P_0.field15637_A.Length; i++)
		{
			int field15654_A = i;
			Type1446_h type1446_h = Type1419_p.Method14075_A(P_0.field15637_A[i], BtnStyle.Cream, 22, delegate
			{
				Method16182_A(P_0, field15654_A);
			});
			type1446_h.Name = $"Opt_{P_0.field15635_A}_{i}";
			type1446_h.field14069_A = "ui_tab";
			P_0.field15641_A.Add(type1446_h);
			hFlowContainer.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
		}
		vBoxContainer.AddChild(hFlowContainer, forceReadableName: false, InternalMode.Disabled);
		P_0.field15642_A = Type1419_p.Method14073_A("", 20, Type1419_p.field13940_c);
		P_0.field15642_A.CustomMinimumSize = new Vector2(420f, 0f);
		vBoxContainer.AddChild(P_0.field15642_A, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		return type2088_v;
	}

	private void Method16182_A(Type1813_A P_0, int P_1)
	{
		Type1218_G sim = Type841_x.Sim;
		if (sim != null && !base.IsClosing && P_0.field15640_A?.Invoke(P_1) == null)
		{
			int num = (int)sim.KasirAcceptRule;
			int num2 = (int)sim.KasirHaggleRule;
			int num3 = sim.Prop2158_K.Claim;
			int num4 = (int)sim.KasirFullRule;
			int num5 = sim.KasirReserve;
			switch (P_0.field15635_A)
			{
			case "accept":
				num = P_1;
				break;
			case "haggle":
				num2 = P_1;
				break;
			case "claim":
				num3 = P_1;
				break;
			case "full":
				num4 = P_1;
				break;
			case "reserve":
				num5 = P_1;
				break;
			}
			sim.Method11777_A((KasirAccept)num, (KasirHaggle)num2, (KasirClaimRule)num3, (KasirFull)num4, num5);
			Method16183_a();
		}
	}

	private void Method16183_a()
	{
		foreach (Type1813_A item in field15634_A)
		{
			int num = Math.Clamp(item.field15639_A(), 0, item.field15637_A.Length - 1);
			string text = null;
			for (int i = 0; i < item.field15641_A.Count; i++)
			{
				string text2 = item.field15640_A?.Invoke(i);
				item.field15641_A[i].Style = ((i == num) ? BtnStyle.Yellow : BtnStyle.Cream);
				item.field15641_A[i].Disabled = text2 != null;
				if (text2 != null && text == null)
				{
					text = $"\"{item.field15637_A[i]}\": {text2}.";
				}
			}
			item.field15642_A.Text = ((text == null) ? item.field15638_a[num] : (item.field15638_a[num] + "  " + text));
		}
	}

	public bool Method16184_A(string P_0, int P_1)
	{
		Type1813_A type1813_A = field15634_A.FirstOrDefault((Type1813_A type1813_A2) => type1813_A2.field15635_A == P_0);
		if (type1813_A == null || P_1 < 0 || P_1 >= type1813_A.field15641_A.Count || type1813_A.field15641_A[P_1].Disabled)
		{
			return false;
		}
		type1813_A.field15641_A[P_1].EmitSignal(BaseButton.SignalName.Pressed);
		return true;
	}

	public int Method16185_A(string P_0)
	{
		return field15634_A.FirstOrDefault((Type1813_A type1813_A) => type1813_A.field15635_A == P_0)?.field15641_A.FindIndex((Type1446_h type1446_h) => type1446_h.Style == BtnStyle.Yellow) ?? (-1);
	}

	public bool Method16186_a(string P_0, int P_1)
	{
		Type1813_A type1813_A = field15634_A.FirstOrDefault((Type1813_A type1813_A2) => type1813_A2.field15635_A == P_0);
		if (type1813_A != null && P_1 >= 0 && P_1 < type1813_A.field15641_A.Count)
		{
			return !type1813_A.field15641_A[P_1].Disabled;
		}
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(5)
		{
			new MethodInfo(Type1814_a.field15643_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null),
			new MethodInfo(Type1814_a.field15644_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1814_a.field15645_B, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "rule", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "option", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1814_a.field15646_b, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "rule", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1814_a.field15647_C, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "rule", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "option", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1814_a.field15643_A && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1814_a.field15644_a && P_1.Count == 0)
		{
			Method16183_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1814_a.field15645_B && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method16184_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<int>(in P_1[1])));
			return true;
		}
		if (method == Type1814_a.field15646_b && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<int>(Method16185_A(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type1814_a.field15647_C && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method16186_a(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<int>(in P_1[1])));
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1814_a.field15643_A)
		{
			return true;
		}
		if (method == Type1814_a.field15644_a)
		{
			return true;
		}
		if (method == Type1814_a.field15645_B)
		{
			return true;
		}
		if (method == Type1814_a.field15646_b)
		{
			return true;
		}
		if (method == Type1814_a.field15647_C)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
	}
}
