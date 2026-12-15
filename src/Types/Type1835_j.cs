using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Godot;
using Recovered_B;
using Recovered_C;
using Recovered_c;
using Recovered_d;
using ServisJaya;

namespace Recovered_D;

public static class Type1835_j
{
	public static void Method16269_A(VBoxContainer P_0, Type1218_G P_1)
	{
		Type1292_O k = P_1.Prop2158_K;
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(10);
		hBoxContainer.AddChild(Method16273_A(Type870_c.Method6855_b("KEAHLIAN")), forceReadableName: false, Node.InternalMode.Disabled);
		HFlowContainer hFlowContainer = new HFlowContainer
		{
			SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
			MouseFilter = Control.MouseFilterEnum.Ignore
		};
		hFlowContainer.AddThemeConstantOverride("h_separation", 6);
		hFlowContainer.AddThemeConstantOverride("v_separation", 4);
		string[] array = new string[2] { "teliti", "tawar" };
		foreach (string text in array)
		{
			string text2 = Type870_c.Method6855_b(Type1218_G.Method11792_j(text));
			if (P_1.Method11791_J(text))
			{
				hFlowContainer.AddChild(Type2049_R.Method17855_A(text2, Type1419_p.field13946_f, Type1419_p.field13955_K, 16, Type1472_V.Kind.Check), forceReadableName: false, Node.InternalMode.Disabled);
			}
			else if (k.Course == text)
			{
				hFlowContainer.AddChild(Type2049_R.Method17855_A(Type870_c.Method6859_A("{0}: kursus", text2), Type1419_p.field13950_h.Darkened(0.08f), Type1419_p.field13955_K, 16, Type1472_V.Kind.Clock), forceReadableName: false, Node.InternalMode.Disabled);
			}
			else
			{
				hFlowContainer.AddChild(Type2049_R.Method17855_A(Type870_c.Method6859_A("{0}: belum", text2), new Color(0f, 0f, 0f, 0.12f), Type1419_p.field13940_c, 16), forceReadableName: false, Node.InternalMode.Disabled);
			}
		}
		hBoxContainer.AddChild(hFlowContainer, forceReadableName: false, Node.InternalMode.Disabled);
		P_0.AddChild(hBoxContainer, forceReadableName: false, Node.InternalMode.Disabled);
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(10);
		hBoxContainer2.AddChild(Method16273_A(Type870_c.Method6855_b("PERINTAH")), forceReadableName: false, Node.InternalMode.Disabled);
		Label label = Type1419_p.Method14073_A(Method16270_A(P_1), 20, Type1419_p.field13939_C);
		label.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
		label.CustomMinimumSize = new Vector2(240f, 0f);
		hBoxContainer2.AddChild(label, forceReadableName: false, Node.InternalMode.Disabled);
		P_0.AddChild(hBoxContainer2, forceReadableName: false, Node.InternalMode.Disabled);
		Label label2 = Type1419_p.Method14073_A(Method16271_a(P_1), 20, P_1.KasirHome ? Type1419_p.field13948_g : Type1419_p.field13940_c, P_1.KasirHome);
		label2.CustomMinimumSize = new Vector2(240f, 0f);
		P_0.AddChild(label2, forceReadableName: false, Node.InternalMode.Disabled);
	}

	public static string Method16270_A(Type1218_G P_0)
	{
		string text = P_0.KasirAcceptRule switch
		{
			KasirAccept.Sanggup => Type870_c.Method6855_b("servis yang sanggup teknisi"), 
			KasirAccept.Tanya => Type870_c.Method6855_b("servis: panggil saya"), 
			_ => Type870_c.Method6855_b("semua servis"), 
		};
		string text2 = P_0.KasirHaggleRule switch
		{
			KasirHaggle.Bertahan => Type870_c.Method6855_b("ditawar: bertahan"), 
			KasirHaggle.Tanya => Type870_c.Method6855_b("ditawar: panggil saya"), 
			_ => Type870_c.Method6855_b("ditawar: turun ke murah"), 
		};
		string text3 = P_0.KasirClaimOrder switch
		{
			KasirClaimRule.Periksa => Type870_c.Method6855_b("klaim: periksa sendiri"), 
			KasirClaimRule.Tanya => Type870_c.Method6855_b("klaim: panggil saya"), 
			_ => Type870_c.Method6855_b("klaim: terima semua"), 
		};
		string text4 = P_0.KasirFullRule switch
		{
			KasirFull.Besok => Type870_c.Method6855_b("rak penuh: balik besok"), 
			KasirFull.Tunggu => Type870_c.Method6855_b("rak penuh: tunggu dulu"), 
			_ => Type870_c.Method6855_b("rak penuh: tolak"), 
		};
		InlineArray4<string> buffer = default(InlineArray4<string>);
		Type2251_K.Method19078_a<InlineArray4<string>, string>(ref buffer, 0) = text;
		Type2251_K.Method19078_a<InlineArray4<string>, string>(ref buffer, 1) = text2;
		Type2251_K.Method19078_a<InlineArray4<string>, string>(ref buffer, 2) = text3;
		Type2251_K.Method19078_a<InlineArray4<string>, string>(ref buffer, 3) = text4;
		string text5 = string.Join(" · ", Type2251_K.Method19077_A<InlineArray4<string>, string>(in buffer, 4));
		if (P_0.KasirReserve <= 0)
		{
			return text5;
		}
		return text5 + " · " + Type870_c.Method6859_A("sisakan {0} tempat", P_0.KasirReserve);
	}

	private static string Method16271_a(Type1218_G P_0)
	{
		Type1292_O k = P_0.Prop2158_K;
		if (P_0.KasirComingBack)
		{
			return Type870_c.Method6855_b("Sudah dikabari. Besok pagi ia masuk lagi.");
		}
		if (P_0.KasirPaidToday)
		{
			return Type870_c.Method6855_b("Dirumahkan hari ini. Gaji hari ini tetap dibayar. Ia menunggu kabar darimu.");
		}
		if (P_0.KasirHome)
		{
			return Type870_c.Method6859_A("Dirumahkan sejak hari {0}. Tidak digaji. Ia menunggu kabar darimu.", k.HomeFrom);
		}
		if (P_0.KasirOnCourse)
		{
			return Type870_c.Method6859_A("Hari ini ia kursus {0} dan tidak masuk. Besok ia kembali.", Type870_c.Method6855_b(Type1218_G.Method11792_j(k.Course)));
		}
		if (k.Course != null)
		{
			return Type870_c.Method6859_A("Besok ia kursus {0}. Konter kamu yang layani.", Type870_c.Method6855_b(Type1218_G.Method11792_j(k.Course)));
		}
		Type1293_o kasir = P_0.State.Today.Kasir;
		int kasirReturnsDue = P_0.KasirReturnsDue;
		string text = ((kasir == null || !kasir.Any) ? Type870_c.Method6855_b("Hari ini belum ada yang ia layani sendiri.") : Type870_c.Method6859_A("Hari ini: {0} servis diterima, {1} kali memanggilmu.", kasir.Taken, kasir.Calls));
		if (kasirReturnsDue <= 0)
		{
			return text;
		}
		return text + " " + Type870_c.Method6859_A("{0} pelanggan dijanjikan datang lagi.", kasirReturnsDue);
	}

	public static (string Head, string Sub)? Method16272_A(Type1293_o P_0, bool P_1)
	{
		if (P_0 == null)
		{
			return null;
		}
		if (P_0.Home)
		{
			return (Type870_c.Method6859_A("{0} dirumahkan", "Pak Budi"), Type870_c.Method6855_b("Gajinya hari ini tidak dibayar. Ia menunggu kabar darimu."));
		}
		List<string> list = new List<string>();
		if (P_0.Taken > 0)
		{
			list.Add(Type870_c.Method6859_A("{0} servis diterima", P_0.Taken));
		}
		if (P_0.Discounts > 0)
		{
			list.Add(P_1 ? Type870_c.Method6859_A("{0} kali turun harga ({1})", P_0.Discounts, Type1077_y.Method10139_A(-P_0.Discount)) : Type870_c.Method6859_A("{0} kali turun harga", P_0.Discounts));
		}
		if (P_0.Held > 0)
		{
			list.Add(Type870_c.Method6859_A("{0} penawar setuju harga wajar", P_0.Held));
		}
		if (P_0.Walked > 0)
		{
			list.Add(Type870_c.Method6859_A("{0} penawar pergi", P_0.Walked));
		}
		if (P_0.Turned > 0)
		{
			list.Add(Type870_c.Method6859_A("{0} ditolak karena rak penuh", P_0.Turned));
		}
		if (P_0.Tomorrow > 0)
		{
			list.Add(Type870_c.Method6859_A("{0} diminta balik besok", P_0.Tomorrow));
		}
		if (P_0.Claims > 0)
		{
			list.Add(Type870_c.Method6859_A("{0} klaim garansi diterima", P_0.Claims));
		}
		if (P_0.Caught > 0)
		{
			list.Add(Type870_c.Method6859_A("{0} klaim palsu ditolak", P_0.Caught));
		}
		if (P_0.Calls > 0)
		{
			list.Add(Type870_c.Method6859_A("{0} kali memanggilmu", P_0.Calls));
		}
		if (list.Count == 0 && !P_0.LastDay)
		{
			return null;
		}
		string text = ((list.Count > 0) ? (string.Join(", ", list) + ". ") : "");
		text += (P_0.LastDay ? Type870_c.Method6855_b("Ia dirumahkan hari ini; gaji hari ini tetap dibayar.") : Type870_c.Method6855_b("Perintahnya diatur di Upgrade, tab Staf."));
		return (Type870_c.Method6859_A("Laporan {0}", "Pak Budi"), text);
	}

	[CompilerGenerated]
	internal static Label Method16273_A(string P_0)
	{
		Label label = Type2049_R.Method17864_A(P_0, 17, Type1419_p.field13941_D);
		label.CustomMinimumSize = new Vector2(132f, 0f);
		label.SizeFlagsVertical = Control.SizeFlags.ShrinkCenter;
		return label;
	}
}
