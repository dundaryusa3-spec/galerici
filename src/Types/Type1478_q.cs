using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_D;
using Recovered_L;
using Recovered_a;
using Recovered_c;
using ServisJaya;
using ServisJaya.Shared.Wire;

namespace Recovered_k;

public class Type1478_q : Type1422_Q
{
	public class Type1479_A : Type1423_A
	{
		public static readonly StringName field14244_A = "CountDevices";

		public static readonly StringName field14245_a = "Build";

		public static readonly StringName field14246_B = "_ExitTree";

		public static readonly StringName field14247_b = "Tell";

		public static readonly StringName field14248_C = "Fill";

		public static readonly StringName field14249_c = "LinkNames";

		public static readonly StringName field14250_D = "Why";

		public static readonly StringName field14251_d = "SignIn";

		public static readonly StringName field14252_E = "AskInvite";

		public static readonly StringName field14253_e = "AskSignOut";

		public static readonly StringName field14254_F = "SignOut";

		public static readonly StringName field14255_f = "AskDelete";

		public static readonly StringName field14256_G = "Delete";

		public static readonly StringName field14257_g = "Resume";

		public static readonly StringName field14258_H = "ShowNotice";
	}

	public class Type1480_a : Type1424_a
	{
		public static readonly StringName field14259_A = "Message";

		public static readonly StringName field14260_a = "Busy";

		public static readonly StringName field14261_B = "_content";

		public static readonly StringName field14262_b = "_message";

		public static readonly StringName field14263_C = "_bad";

		public static readonly StringName field14264_c = "_asking";

		public static readonly StringName field14265_D = "_deviceCount";

		public static readonly StringName field14266_d = "_countedFor";

		public static readonly StringName field14267_E = "_askedFor";
	}

	public class Type1481_B : Type1425_B
	{
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct Type1484_c
	{
		public Type1478_q field14273_A;

		public VBoxContainer field14274_A;

		public Type920_g field14275_A;
	}

	private VBoxContainer field14237_A;

	private string field14238_A;

	private bool field14239_A;

	private bool field14240_a;

	private int field14241_A;

	private string field14242_a = "";

	private string field14243_B = "";

	public string Message => field14238_A ?? "";

	public bool Busy
	{
		get
		{
			if (!field14240_a)
			{
				return Type898_F.Working;
			}
			return true;
		}
	}

	public Type1478_q()
	{
		field13976_A = 900f;
		field13975_B = true;
		field13980_a = "ui_cancel";
	}

	private void Method14373_a()
	{
		string field14272_A = ((Type898_F.SignedIn && Type898_F.Linked) ? Type898_F.Id : "");
		if (field14272_A.Length == 0 || field14272_A == field14243_B || Type898_F.Working)
		{
			return;
		}
		field14243_B = field14272_A;
		Type898_F.Method7029_A(delegate(List<DeviceInfo> P_0)
		{
			if (!GodotObject.IsInstanceValid(this) || P_0 == null)
			{
				if (field14243_B == field14272_A)
				{
					field14243_B = "";
				}
			}
			else
			{
				field14241_A = P_0.Count;
				field14242_a = field14272_A;
				Method14377_B();
			}
		});
	}

	protected override void Virtual_A(VBoxContainer P_0)
	{
		P_0.AddThemeConstantOverride("separation", 14);
		P_0.AddChild(Type1613_A.Method15101_A(Type870_c.Method6855_b("AKUN"), null, base.Method14116_C), forceReadableName: false, InternalMode.Disabled);
		field14237_A = Type1419_p.Method14078_a(12);
		P_0.AddChild(field14237_A, forceReadableName: false, InternalMode.Disabled);
		Method14377_B();
		Type924_h.A(Method14377_B);
		Type898_F.Method7021_A();
	}

	public override void _ExitTree()
	{
		Type924_h.a(Method14377_B);
		base._ExitTree();
	}

	private void Method14376_A(string P_0, bool P_1)
	{
		field14238_A = P_0;
		field14239_A = P_1;
		Method14377_B();
	}

	private void Method14377_B()
	{
		Type1484_c type1484_c = default(Type1484_c);
		type1484_c.field14273_A = this;
		if (field14237_A == null || !GodotObject.IsInstanceValid(field14237_A))
		{
			return;
		}
		Method14373_a();
		foreach (Node child in field14237_A.GetChildren())
		{
			field14237_A.RemoveChild(child);
			child.QueueFree();
		}
		type1484_c.field14275_A = Type921_H.Provider;
		bool signedIn = Type898_F.SignedIn;
		bool linked = Type898_F.Linked;
		bool stopped = Type898_F.Stopped;
		bool field8128_A = Type898_F.field8128_A;
		Label label = Type1419_p.Method14073_A((stopped && !field8128_A) ? Type870_c.Method6855_b("Belum masuk.") : (stopped ? Type870_c.Method6855_b("Akun di server sudah dihapus. Perangkat ini tidak tersambung ke server.") : ((!signedIn) ? Type870_c.Method6855_b("Belum tersambung ke server.") : (linked ? Type870_c.Method6859_A("Akun ini tertaut ke {0}.", Method14378_b()) : Type870_c.Method6855_b("Akun tamu.")))), 28, Type1419_p.field13939_C, true);
		label.Name = "Status";
		field14237_A.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		string text = ((!stopped || field8128_A) ? (stopped ? Type870_c.Method6855_b("Toko di perangkat ini tetap ada, tetapi tidak dicadangkan. Menyambungkan lagi membuat akun baru dan mencadangkan toko di perangkat ini ke akun itu.") : ((!signedIn) ? Type870_c.Method6855_b("Akun dibuat sendiri saat perangkat tersambung ke server. Periksa internet, lalu buka lagi.") : (linked ? Type870_c.Method6855_b("Masuk dengan akun yang sama di perangkat lain untuk melanjutkan toko yang sama di sana.") : ((type1484_c.field14275_A != null) ? Type870_c.Method6859_A("Simpanan cloud akun tamu hanya bisa dibuka dari perangkat ini. Masuk dengan {0} supaya toko bisa dilanjutkan di perangkat lain, atau untuk mengambil toko dari perangkat lamamu.", type1484_c.field14275_A.Label) : Type870_c.Method6855_b("Simpanan cloud akun tamu hanya bisa dibuka dari perangkat ini. Di perangkat ini belum ada cara menautkan akun."))))) : ((type1484_c.field14275_A != null) ? Type870_c.Method6859_A("Simpanan di server Sosy's Workbench hanya untuk pemain yang masuk. Masuk dengan {0} supaya toko dicadangkan ke server dan bisa dilanjutkan di perangkat lain, atau untuk mengambil toko dari perangkat lamamu.", type1484_c.field14275_A.Label) : Type870_c.Method6855_b("Simpanan di server Sosy's Workbench hanya untuk pemain yang masuk. Di perangkat ini belum ada cara masuk.")));
		field14237_A.AddChild(Type1419_p.Method14073_A(text, 23, Type1419_p.field13940_c), forceReadableName: false, InternalMode.Disabled);
		if (signedIn)
		{
			Label label2 = Type1419_p.Method14071_A(Type870_c.Method6859_A("ID akun: {0}", Type898_F.Id), 20, Type1419_p.field13941_D, false, HorizontalAlignment.Left);
			label2.Name = "Id";
			field14237_A.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
		}
		if (Busy || !string.IsNullOrEmpty(field14238_A))
		{
			Label label3 = Type1419_p.Method14073_A(Busy ? Type870_c.Method6855_b("Sebentar...") : field14238_A, 24, (!Busy && field14239_A) ? Type1419_p.field13948_g : Type1419_p.field13946_f, true);
			label3.Name = "Message";
			field14237_A.AddChild(label3, forceReadableName: false, InternalMode.Disabled);
		}
		field14237_A.AddChild(Type1419_p.Method14081_a(), forceReadableName: false, InternalMode.Disabled);
		type1484_c.field14274_A = Type1419_p.Method14078_a(10);
		type1484_c.field14274_A.Name = "Actions";
		field14237_A.AddChild(type1484_c.field14274_A, forceReadableName: false, InternalMode.Disabled);
		if (stopped && !field8128_A)
		{
			if (type1484_c.field14275_A != null)
			{
				Method14399_A(ref type1484_c);
			}
		}
		else if (stopped)
		{
			Method14398_A("Resume", Type870_c.Method6855_b("Sambungkan Lagi"), BtnStyle.Yellow, Method14387_e, ref type1484_c);
		}
		else if (signedIn)
		{
			if (!linked && type1484_c.field14275_A != null)
			{
				Method14399_A(ref type1484_c);
			}
			if (linked)
			{
				if (field14242_a == Type898_F.Id && field14241_A > 1)
				{
					Method14398_A("Devices", Type870_c.Method6855_b("Perangkat di Akun Ini"), BtnStyle.Cream, delegate
					{
						new Type1487_R().Method14110_B();
					}, ref type1484_c);
				}
				Method14398_A("SignOut", Type870_c.Method6855_b("Keluar dari Akun Ini"), BtnStyle.Cream, Method14383_c, ref type1484_c);
			}
			Method14398_A("Delete", Type870_c.Method6855_b("Hapus Akun"), BtnStyle.Red, Method14385_d, ref type1484_c);
		}
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(16);
		hBoxContainer.Alignment = BoxContainer.AlignmentMode.End;
		Type1446_h type1446_h = Type1419_p.Method14075_A(Type870_c.Method6855_b("Tutup"), BtnStyle.Cream, 28, base.Method14116_C);
		type1446_h.field14069_A = null;
		type1446_h.CustomMinimumSize = new Vector2(170f, 0f);
		hBoxContainer.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
		field14237_A.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
	}

	private static string Method14378_b()
	{
		List<string> list = new List<string>();
		foreach (string link in Type898_F.Links)
		{
			list.Add(Type921_H.Method7152_A(link));
		}
		return string.Join(", ", list);
	}

	internal static string Method14379_A(string P_0, string P_1)
	{
		if (!(P_0 == ""))
		{
			switch (P_0)
			{
			case null:
				break;
			case "bukti_identitas_ditolak":
				return Type870_c.Method6859_A("Bukti dari {0} ditolak server. Coba lagi.", P_1);
			case "identitas_tidak_tersedia":
				return Type870_c.Method6859_A("Server sedang tidak bisa bertanya ke {0}. Coba lagi nanti.", P_1);
			case "identitas_milik_akun_lain":
				return Type870_c.Method6859_A("Akun {0} itu sudah tertaut ke akun lain.", P_1);
			case "penyedia_sudah_tertaut":
				return Type870_c.Method6859_A("Akun ini sudah tertaut ke akun {0} yang lain.", P_1);
			case "akun_belum_tertaut":
				return Type870_c.Method6855_b("Akun ini belum tertaut ke mana pun; keluar akan menghilangkannya.");
			case "fitur_mati":
				return Type870_c.Method6855_b("Fitur akun sedang dimatikan di server. Coba lagi nanti.");
			case "undangan_diperlukan":
				return Type870_c.Method6855_b("Isi kode undangannya dulu.");
			case "undangan_tidak_berlaku":
				return Type870_c.Method6855_b("Kode itu tidak dikenal. Periksa lagi huruf dan angkanya.");
			case "undangan_habis":
				return Type870_c.Method6855_b("Kuota kode itu sudah habis. Tunggu kode berikutnya.");
			default:
				return Type870_c.Method6859_A("Server menolak permintaan ({0}).", P_0);
			}
		}
		return Type870_c.Method6855_b("Tidak ada jawaban dari server. Periksa internet, lalu coba lagi.");
	}

	public void Method14380_C()
	{
		Type920_g field14277_A = Type921_H.Provider;
		if (field14277_A == null || Busy || (!Type898_F.SignedIn && !Type898_F.Stopped))
		{
			return;
		}
		field14240_a = true;
		field14238_A = null;
		Method14377_B();
		string field14278_A = Type921_H.Method7152_A(field14277_A.Provider);
		field14277_A.Virtual_A(delegate(IdentityRequest P_0, string P_1)
		{
			field14240_a = false;
			if (GodotObject.IsInstanceValid(this))
			{
				if (P_0 == null)
				{
					GD.Print("[Account] no proof of identity: " + P_1);
					Method14376_A(Type870_c.Method6859_A("Tidak jadi masuk dengan {0}.", field14277_A.Label), true);
				}
				else
				{
					Type898_F.Method7023_A(P_0, delegate(Type898_F.Type900_a type900_a)
					{
						if (GodotObject.IsInstanceValid(this))
						{
							if (type900_a.field8156_b)
							{
								Method14382_A(field14278_A);
							}
							else
							{
								Method14381_A(type900_a, field14278_A);
							}
						}
					});
					Method14377_B();
				}
			}
		});
	}

	private void Method14381_A(Type898_F.Type900_a P_0, string P_1)
	{
		if (!P_0.field8152_A)
		{
			Method14376_A(Method14379_A(P_0.field8153_A, P_1), true);
		}
		else if (P_0.field8154_a)
		{
			Method14376_A(Type870_c.Method6859_A("Perangkat ini sekarang memakai akun yang tertaut ke {0}. Simpanan di cloud sedang diperiksa; slot yang berbeda akan ditanyakan satu per satu.", P_1), false);
		}
		else
		{
			Method14376_A(Type870_c.Method6859_A("Akun ini sekarang tertaut ke {0}. Masuk dengan {0} yang sama di perangkat lain untuk melanjutkan toko.", P_1), false);
		}
	}

	private void Method14382_A(string P_0)
	{
		field14238_A = null;
		Method14377_B();
		new Type1492_r(delegate(Type898_F.Type900_a type900_a)
		{
			if (GodotObject.IsInstanceValid(this))
			{
				if (type900_a == null)
				{
					Method14376_A(Type870_c.Method6855_b("Tidak jadi masuk: kode undangan tidak diisi."), true);
				}
				else
				{
					Method14381_A(type900_a, P_0);
				}
			}
		}).Method14110_B();
	}

	private void Method14383_c()
	{
		new Type1534_a(Type870_c.Method6855_b("KELUAR DARI AKUN INI?"), Type870_c.Method6855_b("Toko di perangkat ini tidak lagi dicadangkan ke server. Akun dan simpanannya tetap ada: masuk lagi untuk membukanya."), Type870_c.Method6855_b("Ya, Keluar"), Method14384_D, Type870_c.Method6855_b("Batal"), false, Type1472_V.Kind.Door).Method14110_B();
	}

	public void Method14384_D()
	{
		if (Busy)
		{
			return;
		}
		field14238_A = null;
		Type898_F.Method7026_A(delegate(Type898_F.Type900_a P_0)
		{
			if (GodotObject.IsInstanceValid(this))
			{
				if (P_0.field8152_A)
				{
					Method14376_A(Type870_c.Method6855_b("Perangkat ini sudah keluar. Tokonya tidak lagi dicadangkan ke server."), false);
				}
				else
				{
					Method14376_A(Method14379_A(P_0.field8153_A, ""), true);
				}
			}
		});
	}

	private void Method14385_d()
	{
		new Type1534_a(Type870_c.Method6855_b("HAPUS AKUN?"), Type870_c.Method6855_b("Semua simpanan cloud dan data akun ini dihapus dari server, untuk semua perangkat yang memakainya, dan tidak bisa dikembalikan. Toko yang ada di perangkat ini tidak ikut terhapus."), Type870_c.Method6855_b("Ya, Hapus Akun"), Method14386_E, Type870_c.Method6855_b("Batal"), true, Type1472_V.Kind.Warning).Method14110_B();
	}

	public void Method14386_E()
	{
		if (Busy)
		{
			return;
		}
		field14238_A = null;
		Type898_F.Method7028_a(delegate(Type898_F.Type900_a P_0)
		{
			if (GodotObject.IsInstanceValid(this))
			{
				if (P_0.field8152_A)
				{
					Method14376_A(Type870_c.Method6855_b("Akun dan semua simpanannya di server sudah dihapus."), false);
				}
				else
				{
					Method14376_A(Method14379_A(P_0.field8153_A, ""), true);
				}
			}
		});
	}

	public void Method14387_e()
	{
		field14238_A = null;
		Type898_F.Method7018_e();
		Type792_W.Method6038_C();
		Method14377_B();
	}

	public static bool Method14388_F()
	{
		string notice = Type898_F.Notice;
		if (notice.Length == 0)
		{
			return false;
		}
		Type898_F.Method7016_E();
		bool flag = notice == "dihapus";
		new Type1534_a(flag ? Type870_c.Method6855_b("AKUN SUDAH DIHAPUS") : Type870_c.Method6855_b("PERANGKAT INI DIKELUARKAN DARI AKUN"), flag ? Type870_c.Method6855_b("Akun perangkat ini dihapus dari perangkat lain atau dari halaman web. Toko di perangkat ini tetap ada, tetapi tidak lagi dicadangkan.") : Type870_c.Method6855_b("Perangkat ini dikeluarkan dari akunnya lewat perangkat lain. Toko di perangkat ini tetap ada, tetapi tidak lagi dicadangkan. Masuk lagi untuk kembali ke akun itu."), Type870_c.Method6855_b("Buka Akun"), delegate
		{
			new Type1478_q().Method14110_B();
		}, Type870_c.Method6855_b("Tutup"), false, Type1472_V.Kind.Warning).Method14110_B();
		return true;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(15)
		{
			new MethodInfo(Type1479_A.field14244_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1479_A.field14245_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null),
			new MethodInfo(Type1479_A.field14246_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1479_A.field14247_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "message", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "bad", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1479_A.field14248_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1479_A.field14249_c, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, null, null),
			new MethodInfo(Type1479_A.field14250_D, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "code", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "provider", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1479_A.field14251_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1479_A.field14252_E, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "name", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1479_A.field14253_e, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1479_A.field14254_F, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1479_A.field14255_f, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1479_A.field14256_G, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1479_A.field14257_g, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1479_A.field14258_H, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1479_A.field14244_A && P_1.Count == 0)
		{
			Method14373_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1479_A.field14245_a && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1479_A.field14246_B && P_1.Count == 0)
		{
			_ExitTree();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1479_A.field14247_b && P_1.Count == 2)
		{
			Method14376_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1479_A.field14248_C && P_1.Count == 0)
		{
			Method14377_B();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1479_A.field14249_c && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method14378_b());
			return true;
		}
		if (method == Type1479_A.field14250_D && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method14379_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1])));
			return true;
		}
		if (method == Type1479_A.field14251_d && P_1.Count == 0)
		{
			Method14380_C();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1479_A.field14252_E && P_1.Count == 1)
		{
			Method14382_A(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1479_A.field14253_e && P_1.Count == 0)
		{
			Method14383_c();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1479_A.field14254_F && P_1.Count == 0)
		{
			Method14384_D();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1479_A.field14255_f && P_1.Count == 0)
		{
			Method14385_d();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1479_A.field14256_G && P_1.Count == 0)
		{
			Method14386_E();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1479_A.field14257_g && P_1.Count == 0)
		{
			Method14387_e();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1479_A.field14258_H && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method14388_F());
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method14391_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1479_A.field14249_c && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method14378_b());
			return true;
		}
		if (method == Type1479_A.field14250_D && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method14379_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1])));
			return true;
		}
		if (method == Type1479_A.field14258_H && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method14388_F());
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1479_A.field14244_A)
		{
			return true;
		}
		if (method == Type1479_A.field14245_a)
		{
			return true;
		}
		if (method == Type1479_A.field14246_B)
		{
			return true;
		}
		if (method == Type1479_A.field14247_b)
		{
			return true;
		}
		if (method == Type1479_A.field14248_C)
		{
			return true;
		}
		if (method == Type1479_A.field14249_c)
		{
			return true;
		}
		if (method == Type1479_A.field14250_D)
		{
			return true;
		}
		if (method == Type1479_A.field14251_d)
		{
			return true;
		}
		if (method == Type1479_A.field14252_E)
		{
			return true;
		}
		if (method == Type1479_A.field14253_e)
		{
			return true;
		}
		if (method == Type1479_A.field14254_F)
		{
			return true;
		}
		if (method == Type1479_A.field14255_f)
		{
			return true;
		}
		if (method == Type1479_A.field14256_G)
		{
			return true;
		}
		if (method == Type1479_A.field14257_g)
		{
			return true;
		}
		if (method == Type1479_A.field14258_H)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1480_a.field14261_B)
		{
			field14237_A = VariantUtils.ConvertTo<VBoxContainer>(in value);
			return true;
		}
		if (name == Type1480_a.field14262_b)
		{
			field14238_A = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type1480_a.field14263_C)
		{
			field14239_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1480_a.field14264_c)
		{
			field14240_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1480_a.field14265_D)
		{
			field14241_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type1480_a.field14266_d)
		{
			field14242_a = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type1480_a.field14267_E)
		{
			field14243_B = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1480_a.field14259_A)
		{
			value = VariantUtils.CreateFrom<string>(Message);
			return true;
		}
		if (name == Type1480_a.field14260_a)
		{
			value = VariantUtils.CreateFrom<bool>(Busy);
			return true;
		}
		if (name == Type1480_a.field14261_B)
		{
			value = VariantUtils.CreateFrom(in field14237_A);
			return true;
		}
		if (name == Type1480_a.field14262_b)
		{
			value = VariantUtils.CreateFrom(in field14238_A);
			return true;
		}
		if (name == Type1480_a.field14263_C)
		{
			value = VariantUtils.CreateFrom(in field14239_A);
			return true;
		}
		if (name == Type1480_a.field14264_c)
		{
			value = VariantUtils.CreateFrom(in field14240_a);
			return true;
		}
		if (name == Type1480_a.field14265_D)
		{
			value = VariantUtils.CreateFrom(in field14241_A);
			return true;
		}
		if (name == Type1480_a.field14266_d)
		{
			value = VariantUtils.CreateFrom(in field14242_a);
			return true;
		}
		if (name == Type1480_a.field14267_E)
		{
			value = VariantUtils.CreateFrom(in field14243_B);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type1480_a.field14261_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1480_a.field14262_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1480_a.field14263_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1480_a.field14264_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1480_a.field14259_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1480_a.field14260_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1480_a.field14265_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1480_a.field14266_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1480_a.field14267_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1480_a.field14261_B, Variant.From(in field14237_A));
		P_0.AddProperty(Type1480_a.field14262_b, Variant.From(in field14238_A));
		P_0.AddProperty(Type1480_a.field14263_C, Variant.From(in field14239_A));
		P_0.AddProperty(Type1480_a.field14264_c, Variant.From(in field14240_a));
		P_0.AddProperty(Type1480_a.field14265_D, Variant.From(in field14241_A));
		P_0.AddProperty(Type1480_a.field14266_d, Variant.From(in field14242_a));
		P_0.AddProperty(Type1480_a.field14267_E, Variant.From(in field14243_B));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1480_a.field14261_B, out var value))
		{
			field14237_A = value.As<VBoxContainer>();
		}
		if (P_0.TryGetProperty(Type1480_a.field14262_b, out var value2))
		{
			field14238_A = value2.As<string>();
		}
		if (P_0.TryGetProperty(Type1480_a.field14263_C, out var value3))
		{
			field14239_A = value3.As<bool>();
		}
		if (P_0.TryGetProperty(Type1480_a.field14264_c, out var value4))
		{
			field14240_a = value4.As<bool>();
		}
		if (P_0.TryGetProperty(Type1480_a.field14265_D, out var value5))
		{
			field14241_A = value5.As<int>();
		}
		if (P_0.TryGetProperty(Type1480_a.field14266_d, out var value6))
		{
			field14242_a = value6.As<string>();
		}
		if (P_0.TryGetProperty(Type1480_a.field14267_E, out var value7))
		{
			field14243_B = value7.As<string>();
		}
	}

	[CompilerGenerated]
	private void Method14398_A(string P_0, string P_1, BtnStyle P_2, Action P_3, ref Type1484_c P_4)
	{
		Type1446_h type1446_h = Type1419_p.Method14075_A(P_1, P_2, 26, P_3);
		type1446_h.Name = P_0;
		type1446_h.Disabled = Busy;
		P_4.field14274_A.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
	}

	[CompilerGenerated]
	private void Method14399_A(ref Type1484_c P_0)
	{
		Type1446_h type1446_h = Type1613_A.Method15099_A(P_0.field14275_A, 26, Method14380_C);
		type1446_h.Name = "SignIn";
		type1446_h.Disabled = Busy;
		P_0.field14274_A.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
	}

	[CompilerGenerated]
	private void Method14400_A(Type898_F.Type900_a P_0)
	{
		if (GodotObject.IsInstanceValid(this))
		{
			if (P_0.field8152_A)
			{
				Method14376_A(Type870_c.Method6855_b("Perangkat ini sudah keluar. Tokonya tidak lagi dicadangkan ke server."), false);
			}
			else
			{
				Method14376_A(Method14379_A(P_0.field8153_A, ""), true);
			}
		}
	}

	[CompilerGenerated]
	private void Method14401_a(Type898_F.Type900_a P_0)
	{
		if (GodotObject.IsInstanceValid(this))
		{
			if (P_0.field8152_A)
			{
				Method14376_A(Type870_c.Method6855_b("Akun dan semua simpanannya di server sudah dihapus."), false);
			}
			else
			{
				Method14376_A(Method14379_A(P_0.field8153_A, ""), true);
			}
		}
	}
}
