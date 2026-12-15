using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_D;
using Recovered_a;
using Recovered_c;
using Recovered_k;
using ServisJaya;

namespace Recovered_L;

[ScriptPath("res://src/UI/Menus/SupportDialog.cs")]
public class SupportDialog : Type1422_Q
{
	public class Type1650_A : Type1423_A
	{
		public static readonly StringName field14939_A = "InviteDue";

		public static readonly StringName field14940_a = "OpenInvite";

		public static readonly StringName field14941_B = "Build";

		public static readonly StringName field14942_b = "_ExitTree";

		public static readonly StringName field14943_C = "Signature";

		public static readonly StringName field14944_c = "_Process";

		public static readonly StringName field14945_D = "Fill";

		public static readonly StringName field14946_d = "Listed";

		public static readonly StringName field14947_E = "Gives";

		public static readonly StringName field14948_e = "ArtPath";

		public static readonly StringName field14949_F = "Picture";

		public static readonly StringName field14950_f = "Card";

		public static readonly StringName field14951_G = "Say";

		public static readonly StringName field14952_g = "BuyTier";

		public static readonly StringName field14953_H = "RestorePurchases";

		public static readonly StringName field14954_h = "SaweriaRow";
	}

	public class Type1651_a : Type1424_a
	{
		public static readonly StringName field14955_A = "_cards";

		public static readonly StringName field14956_a = "_status";

		public static readonly StringName field14957_B = "_restore";

		public static readonly StringName field14958_b = "_shown";

		public static readonly StringName field14959_C = "_statusText";

		public static readonly StringName field14960_c = "_statusColor";
	}

	public class Type1652_B : Type1425_B
	{
	}


	private HBoxContainer field14930_A;

	private Label field14931_A;

	private Type1446_h field14932_A;

	private string field14933_A = "";

	private string field14934_a = "";

	private Color field14935_A = Type1419_p.field13940_c;

	public const int field14936_A = 3;

	private const float field14937_A = 72f;

	public const string field14938_B = "res://assets/brand/saweria.png";

	private static string StoreName
	{
		get
		{
			if (!Type976_p.IsIos)
			{
				return "Google Play";
			}
			return "App Store";
		}
	}

	public SupportDialog()
	{
		field13976_A = 1240f;
		field13975_B = true;
		field13980_a = "ui_cancel";
	}

	public static bool Method15293_A(int P_0)
	{
		if (Type841_x.Settings != null && !Type841_x.Settings.SupportShown && P_0 >= 3 && Type1072_X.Tier == SupportTier.None && !Type1072_X.Busy)
		{
			if (!Type1072_X.Configured)
			{
				return Type1072_X.SaweriaAvailable;
			}
			if (Type1072_X.Ready)
			{
				return Array.Exists(Type1072_X.field11181_A, Type1072_X.Method10112_B);
			}
			return false;
		}
		return false;
	}

	public static SupportDialog Method15294_a()
	{
		if (Type841_x.Settings != null && !Type841_x.Settings.SupportShown)
		{
			Type841_x.Settings.SupportShown = true;
			if (!Type1045_v.Active)
			{
				Type841_x.Settings.Method9903_B();
			}
		}
		GD.Print("[Support] the dialog opens by itself, once");
		SupportDialog supportDialog = new SupportDialog();
		supportDialog.Method14110_B();
		return supportDialog;
	}

	protected override void Virtual_A(VBoxContainer P_0)
	{
		P_0.AddThemeConstantOverride("separation", 14);
		P_0.AddChild(Type1613_A.Method15101_A(Type870_c.Method6855_b("DUKUNG DEVELOPER"), null, base.Method14116_C), forceReadableName: false, InternalMode.Disabled);
		int num;
		string text;
		if (!Type1072_X.Configured)
		{
			num = ((Type1072_X.Tier > SupportTier.None) ? 1 : 0);
			if (num == 0)
			{
				text = Type870_c.Method6855_b("Sosy's Workbench dibuat tim kecil. Kalau kamu menikmati game ini dan ingin membantu kami terus mengembangkannya, kamu bisa mendukung lewat Saweria.");
				goto IL_0062;
			}
		}
		else
		{
			num = 1;
		}
		text = Type870_c.Method6855_b("Sosy's Workbench dibuat tim kecil, dan iklan di game ini selalu pilihanmu. Kalau kamu ingin membantu kami terus mengembangkannya, pilih satu paket: sekali bayar, berlaku selamanya.");
		goto IL_0062;
		IL_0062:
		Label label = Type1419_p.Method14073_A(text, 23, Type1419_p.field13940_c);
		label.Name = "Intro";
		P_0.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		if (num != 0)
		{
			field14930_A = Type1419_p.Method14077_A(16);
			field14930_A.Name = "Cards";
			P_0.AddChild(field14930_A, forceReadableName: false, InternalMode.Disabled);
			Label label2 = Type1419_p.Method14073_A(Type870_c.Method6855_b("Isi paket sama persis dengan yang didapat dari menonton video, dengan batas yang sama. Tidak ada yang lain yang dijual."), 19, Type1419_p.field13941_D);
			label2.Name = "Fair";
			P_0.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
			field14931_A = Type1419_p.Method14073_A("", 22, Type1419_p.field13940_c, true);
			field14931_A.Name = "Status";
			field14931_A.HorizontalAlignment = HorizontalAlignment.Center;
			field14931_A.Visible = false;
			P_0.AddChild(field14931_A, forceReadableName: false, InternalMode.Disabled);
		}
		if (Type1072_X.SaweriaAvailable)
		{
			P_0.AddChild(Method15309_c(), forceReadableName: false, InternalMode.Disabled);
		}
		if (Type1072_X.Configured)
		{
			HBoxContainer hBoxContainer = Type1419_p.Method14077_A(16);
			Label label3 = Type1419_p.Method14071_A(Type870_c.Method6859_A("Pembayaran lewat {0}.", StoreName), 19, Type1419_p.field13941_D, false, HorizontalAlignment.Left);
			label3.SizeFlagsVertical = SizeFlags.ShrinkCenter;
			hBoxContainer.AddChild(label3, forceReadableName: false, InternalMode.Disabled);
			hBoxContainer.AddChild(Type1419_p.Method14080_A(0f, 0f, true), forceReadableName: false, InternalMode.Disabled);
			field14932_A = Type1419_p.Method14075_A(Type870_c.Method6855_b("Pulihkan Pembelian"), BtnStyle.Cream, 22, Method15308_C);
			field14932_A.Name = "Restore";
			field14932_A.SizeFlagsVertical = SizeFlags.ShrinkCenter;
			hBoxContainer.AddChild(field14932_A, forceReadableName: false, InternalMode.Disabled);
			P_0.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		}
		Method15300_b();
		Type1072_X.A(Method15300_b);
		if (!Type1072_X.Ready)
		{
			Type1072_X.Method10109_b();
		}
	}

	public override void _ExitTree()
	{
		Type1072_X.a(Method15300_b);
		base._ExitTree();
	}

	private static string Method15298_B()
	{
		string text = (int)Type1072_X.Tier + "|" + Type1072_X.Ready + "|" + Type1072_X.Busy;
		SupportTier[] field11181_A = Type1072_X.field11181_A;
		foreach (SupportTier supportTier in field11181_A)
		{
			text = text + "|" + Type1072_X.Method10111_a(supportTier);
		}
		return text;
	}

	public override void _Process(double P_0)
	{
		if (field14930_A != null && Method15298_B() != field14933_A)
		{
			Method15300_b();
		}
	}

	private void Method15300_b()
	{
		if (field14930_A == null || !GodotObject.IsInstanceValid(field14930_A))
		{
			return;
		}
		field14933_A = Method15298_B();
		foreach (Node child in field14930_A.GetChildren())
		{
			field14930_A.RemoveChild(child);
			child.QueueFree();
		}
		SupportTier[] field11181_A = Type1072_X.field11181_A;
		foreach (SupportTier supportTier in field11181_A)
		{
			if (Method15301_A(supportTier))
			{
				field14930_A.AddChild(Method15305_C(supportTier), forceReadableName: false, InternalMode.Disabled);
			}
		}
		if (field14932_A != null)
		{
			field14932_A.Disabled = Type1072_X.Busy;
		}
		if (field14931_A != null)
		{
			bool flag = Type1072_X.Configured && !Type1072_X.Ready && field14934_a == "";
			field14931_A.Text = (flag ? Type870_c.Method6859_A("{0} belum menjawab. Periksa sambungan internet, lalu buka lagi layar ini.", StoreName) : field14934_a);
			field14931_A.AddThemeColorOverride("font_color", flag ? Type1419_p.field13940_c : field14935_A);
			field14931_A.Visible = field14931_A.Text.Length > 0;
		}
	}

	public static bool Method15301_A(SupportTier P_0)
	{
		if (Type1072_X.Tier < P_0 && Type1072_X.Ready)
		{
			return !string.IsNullOrEmpty(Type1072_X.Method10111_a(P_0));
		}
		return true;
	}

	private static string[] Method15302_a(SupportTier P_0)
	{
		return P_0 switch
		{
			SupportTier.Kopi => new string[2]
			{
				Type870_c.Method6855_b("Ucapan terima kasih dari kami"),
				Type870_c.Method6855_b("Tanda Pendukung di layar judul dan Kredit")
			}, 
			SupportTier.Sponsor => new string[2]
			{
				Type870_c.Method6855_b("Semua isi Sumbang Timah Solder"),
				Type870_c.Method6855_b("Uang sponsor tutup toko masuk sendiri tiap malam, tanpa video")
			}, 
			SupportTier.Penuh => new string[3]
			{
				Type870_c.Method6855_b("Semua isi Sponsor Tetap"),
				Type870_c.Method6855_b("Petunjuk, Ulangi Servis, dan Kebut Paket tanpa video"),
				Type870_c.Method6855_b("Tidak ada iklan sama sekali")
			}, 
			_ => new string[3]
			{
				Type870_c.Method6855_b("Semua isi Mitra Bengkel"),
				Type870_c.Method6855_b("Tanda Pendukung berwarna emas di layar judul dan Kredit"),
				Type870_c.Method6855_b("Selisih harganya murni dukungan untuk kami")
			}, 
		};
	}

	public static string Method15303_B(SupportTier P_0)
	{
		return "res://assets/brand/support_" + P_0 switch
		{
			SupportTier.Kopi => "kopi", 
			SupportTier.Sponsor => "sponsor", 
			SupportTier.Penuh => "penuh", 
			_ => "juragan", 
		} + ".png";
	}

	private static Control Method15304_b(SupportTier P_0)
	{
		string text = Method15303_B(P_0);
		if (!Type2049_R.Method17842_A(text))
		{
			return new Type1472_V
			{
				field14189_A = P_0 switch
				{
					SupportTier.Penuh => Type1472_V.Kind.Star, 
					SupportTier.Sponsor => Type1472_V.Kind.Coin, 
					SupportTier.Kopi => Type1472_V.Kind.Heart, 
					_ => Type1472_V.Kind.Trophy, 
				},
				field14190_A = ((P_0 == SupportTier.Kopi) ? Type1419_p.field13947_G : Type1419_p.field13944_e),
				field14191_A = 30f,
				SizeFlagsVertical = SizeFlags.ShrinkCenter
			};
		}
		PanelContainer panelContainer = Type1419_p.Method14082_A(Type1419_p.field13955_K, 14, 0);
		panelContainer.Name = "Art_" + P_0;
		panelContainer.ClipChildren = ClipChildrenMode.Only;
		panelContainer.MouseFilter = MouseFilterEnum.Ignore;
		panelContainer.CustomMinimumSize = new Vector2(72f, 72f);
		panelContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		panelContainer.AddChild(Type1419_p.Method14076_A(text, 72f), forceReadableName: false, InternalMode.Disabled);
		return panelContainer;
	}

	private Control Method15305_C(SupportTier P_0)
	{
		bool flag = Type1072_X.Tier >= P_0;
		PanelContainer panelContainer = Type1419_p.Method14082_A(new Color(Type1419_p.field13937_B, flag ? 0.45f : 0.75f), 14);
		panelContainer.Name = "Card_" + P_0;
		panelContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(8);
		panelContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(10);
		hBoxContainer.AddChild(Method15304_b(P_0), forceReadableName: false, InternalMode.Disabled);
		Label label = Type1419_p.Method14071_A(Type870_c.Method6855_b(Type1072_X.Method10102_A(P_0)), 28, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true);
		label.AutowrapMode = TextServer.AutowrapMode.WordSmart;
		label.VerticalAlignment = VerticalAlignment.Center;
		label.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		label.CustomMinimumSize = new Vector2(150f, 0f);
		hBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		string[] array = Method15302_a(P_0);
		foreach (string obj in array)
		{
			HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(8);
			hBoxContainer2.AddChild(new Type1472_V
			{
				field14189_A = Type1472_V.Kind.Check,
				field14190_A = Type1419_p.field13946_f,
				field14191_A = 20f,
				SizeFlagsVertical = SizeFlags.ShrinkBegin
			}, forceReadableName: false, InternalMode.Disabled);
			Label label2 = Type1419_p.Method14073_A(obj, 20, Type1419_p.field13939_C);
			label2.SizeFlagsHorizontal = SizeFlags.ExpandFill;
			label2.CustomMinimumSize = new Vector2(200f, 0f);
			hBoxContainer2.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
			vBoxContainer.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		}
		Control control = Type1419_p.Method14080_A(0f, 2f);
		control.SizeFlagsVertical = SizeFlags.ExpandFill;
		vBoxContainer.AddChild(control, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer3 = Type1419_p.Method14077_A(0);
		hBoxContainer3.Alignment = BoxContainer.AlignmentMode.Center;
		hBoxContainer3.CustomMinimumSize = new Vector2(0f, Type976_p.IsMobile ? 68 : 60);
		if (Type1072_X.Tier == P_0)
		{
			PanelContainer panelContainer2 = Type2049_R.Method17855_A(Type870_c.Method6855_b("MILIKMU"), Type1419_p.field13946_f, Type1419_p.field13955_K, 20, Type1472_V.Kind.Check, true);
			panelContainer2.Name = "Owned_" + P_0;
			panelContainer2.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
			hBoxContainer3.AddChild(panelContainer2, forceReadableName: false, InternalMode.Disabled);
		}
		else if (flag)
		{
			Label label3 = Type1419_p.Method14071_A(Type870_c.Method6855_b("Sudah termasuk"), 20, Type1419_p.field13941_D, true, HorizontalAlignment.Left);
			label3.Name = "Included_" + P_0;
			hBoxContainer3.AddChild(label3, forceReadableName: false, InternalMode.Disabled);
		}
		else if (Type1072_X.Busy)
		{
			hBoxContainer3.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Menunggu toko..."), 20, Type1419_p.field13941_D, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		}
		else if (Type1072_X.Method10112_B(P_0))
		{
			SupportTier field14964_A = P_0;
			Type1446_h type1446_h = Type1419_p.Method14075_A(Type1072_X.Method10111_a(P_0), BtnStyle.Yellow, 26, delegate
			{
				Method15307_c(field14964_A);
			});
			type1446_h.Name = "Buy_" + P_0;
			type1446_h.field14069_A = "ui_confirm";
			type1446_h.CustomMinimumSize = new Vector2(220f, 0f);
			hBoxContainer3.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
		}
		vBoxContainer.AddChild(hBoxContainer3, forceReadableName: false, InternalMode.Disabled);
		return panelContainer;
	}

	private void Method15306_A(string P_0, Color P_1)
	{
		field14934_a = P_0 ?? "";
		field14935_A = P_1;
		field14933_A = "";
	}

	private void Method15307_c(SupportTier P_0)
	{
		if (base.Leaving || !Type1072_X.Method10112_B(P_0))
		{
			return;
		}
		Method15306_A("", Type1419_p.field13940_c);
		Type1072_X.Method10113_A(P_0, delegate(BuyResult buyResult)
		{
			if (GodotObject.IsInstanceValid(this) && IsInsideTree())
			{
				switch (buyResult)
				{
				case BuyResult.Bought:
					Method15306_A(Type870_c.Method6859_A("Terima kasih! {0} sudah aktif.", Type870_c.Method6855_b(Type1072_X.Method10102_A(Type1072_X.Tier))), Type1419_p.field13946_f);
					Type841_x.Audio?.Method561_A("coins", -8f);
					break;
				case BuyResult.Pending:
					Method15306_A(Type870_c.Method6855_b("Pembayaran sedang diproses toko. Paketmu aktif sendiri begitu lunas."), Type1419_p.field13940_c);
					break;
				case BuyResult.Failed:
					Method15306_A(Type870_c.Method6855_b("Pembelian belum berhasil, dan tidak ada yang ditagih. Coba lagi nanti."), Type1419_p.field13948_g);
					break;
				default:
					Method15306_A("", Type1419_p.field13940_c);
					break;
				}
			}
		});
		field14933_A = "";
	}

	private void Method15308_C()
	{
		if (base.Leaving || Type1072_X.Busy)
		{
			return;
		}
		Method15306_A("", Type1419_p.field13940_c);
		SupportTier field14966_A = Type1072_X.Tier;
		Type1072_X.Method10114_A(delegate(bool P_0)
		{
			if (GodotObject.IsInstanceValid(this) && IsInsideTree())
			{
				if (!P_0)
				{
					Method15306_A(Type870_c.Method6859_A("{0} belum menjawab. Coba lagi nanti.", StoreName), Type1419_p.field13948_g);
				}
				else if (Type1072_X.Tier > SupportTier.None)
				{
					Method15306_A(Type870_c.Method6859_A("Pembelian dipulihkan: {0}.", Type870_c.Method6855_b(Type1072_X.Method10102_A(Type1072_X.Tier))), Type1419_p.field13946_f);
				}
				else
				{
					Method15306_A((field14966_A > SupportTier.None) ? Type870_c.Method6855_b("Akun toko ini tidak lagi memiliki paket.") : Type870_c.Method6855_b("Belum ada paket di akun toko ini."), Type1419_p.field13940_c);
				}
			}
		});
		field14933_A = "";
	}

	private Control Method15309_c()
	{
		PanelContainer panelContainer = Type1419_p.Method14082_A(new Color(0f, 0f, 0f, 0.05f), 12, 14);
		panelContainer.Name = "SaweriaRow";
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(14);
		if (Type2049_R.Method17842_A("res://assets/brand/saweria.png"))
		{
			TextureRect textureRect = Type1419_p.Method14076_A("res://assets/brand/saweria.png", 44f);
			textureRect.Name = "SaweriaMark";
			textureRect.TextureFilter = TextureFilterEnum.Linear;
			textureRect.SizeFlagsVertical = SizeFlags.ShrinkCenter;
			hBoxContainer.AddChild(textureRect, forceReadableName: false, InternalMode.Disabled);
		}
		else
		{
			hBoxContainer.AddChild(new Type1472_V
			{
				field14189_A = Type1472_V.Kind.Heart,
				field14190_A = Type1419_p.field13947_G,
				field14191_A = 32f,
				SizeFlagsVertical = SizeFlags.ShrinkCenter
			}, forceReadableName: false, InternalMode.Disabled);
		}
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(0);
		vBoxContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		vBoxContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		vBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Dukung lewat Saweria"), 26, Type1419_p.field13939_C, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		Label label = Type1419_p.Method14073_A(Type870_c.Method6855_b("Dukungan sukarela lewat QRIS, e-wallet, atau transfer bank, dibuka di browser. Tidak mengubah apa pun di dalam game."), 20, Type1419_p.field13940_c);
		label.CustomMinimumSize = new Vector2(300f, 0f);
		vBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		Type1446_h type1446_h = Type1419_p.Method14075_A(Type870_c.Method6855_b("Buka Saweria"), BtnStyle.Yellow, 24, Type1072_X.Method10117_C);
		type1446_h.Name = "Saweria";
		type1446_h.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		hBoxContainer.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
		panelContainer.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		return panelContainer;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(16)
		{
			new MethodInfo(Type1650_A.field14939_A, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "daysDone", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1650_A.field14940_a, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal | MethodFlags.Static, null, null),
			new MethodInfo(Type1650_A.field14941_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null),
			new MethodInfo(Type1650_A.field14942_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1650_A.field14943_C, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, null, null),
			new MethodInfo(Type1650_A.field14944_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1650_A.field14945_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1650_A.field14946_d, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "t", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1650_A.field14947_E, new PropertyInfo(Variant.Type.PackedStringArray, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "t", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1650_A.field14948_e, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "t", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1650_A.field14949_F, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "t", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1650_A.field14950_f, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "t", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1650_A.field14951_G, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "color", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1650_A.field14952_g, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "t", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1650_A.field14953_H, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1650_A.field14954_h, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1650_A.field14939_A && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method15293_A(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type1650_A.field14940_a && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<SupportDialog>(Method15294_a());
			return true;
		}
		if (method == Type1650_A.field14941_B && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1650_A.field14942_b && P_1.Count == 0)
		{
			_ExitTree();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1650_A.field14943_C && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method15298_B());
			return true;
		}
		if (method == Type1650_A.field14944_c && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1650_A.field14945_D && P_1.Count == 0)
		{
			Method15300_b();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1650_A.field14946_d && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method15301_A(VariantUtils.ConvertTo<SupportTier>(in P_1[0])));
			return true;
		}
		if (method == Type1650_A.field14947_E && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string[]>(Method15302_a(VariantUtils.ConvertTo<SupportTier>(in P_1[0])));
			return true;
		}
		if (method == Type1650_A.field14948_e && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method15303_B(VariantUtils.ConvertTo<SupportTier>(in P_1[0])));
			return true;
		}
		if (method == Type1650_A.field14949_F && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method15304_b(VariantUtils.ConvertTo<SupportTier>(in P_1[0])));
			return true;
		}
		if (method == Type1650_A.field14950_f && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method15305_C(VariantUtils.ConvertTo<SupportTier>(in P_1[0])));
			return true;
		}
		if (method == Type1650_A.field14951_G && P_1.Count == 2)
		{
			Method15306_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<Color>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1650_A.field14952_g && P_1.Count == 1)
		{
			Method15307_c(VariantUtils.ConvertTo<SupportTier>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1650_A.field14953_H && P_1.Count == 0)
		{
			Method15308_C();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1650_A.field14954_h && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method15309_c());
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method15312_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1650_A.field14939_A && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method15293_A(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type1650_A.field14940_a && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<SupportDialog>(Method15294_a());
			return true;
		}
		if (method == Type1650_A.field14943_C && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method15298_B());
			return true;
		}
		if (method == Type1650_A.field14946_d && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method15301_A(VariantUtils.ConvertTo<SupportTier>(in P_1[0])));
			return true;
		}
		if (method == Type1650_A.field14947_E && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string[]>(Method15302_a(VariantUtils.ConvertTo<SupportTier>(in P_1[0])));
			return true;
		}
		if (method == Type1650_A.field14948_e && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method15303_B(VariantUtils.ConvertTo<SupportTier>(in P_1[0])));
			return true;
		}
		if (method == Type1650_A.field14949_F && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method15304_b(VariantUtils.ConvertTo<SupportTier>(in P_1[0])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1650_A.field14939_A)
		{
			return true;
		}
		if (method == Type1650_A.field14940_a)
		{
			return true;
		}
		if (method == Type1650_A.field14941_B)
		{
			return true;
		}
		if (method == Type1650_A.field14942_b)
		{
			return true;
		}
		if (method == Type1650_A.field14943_C)
		{
			return true;
		}
		if (method == Type1650_A.field14944_c)
		{
			return true;
		}
		if (method == Type1650_A.field14945_D)
		{
			return true;
		}
		if (method == Type1650_A.field14946_d)
		{
			return true;
		}
		if (method == Type1650_A.field14947_E)
		{
			return true;
		}
		if (method == Type1650_A.field14948_e)
		{
			return true;
		}
		if (method == Type1650_A.field14949_F)
		{
			return true;
		}
		if (method == Type1650_A.field14950_f)
		{
			return true;
		}
		if (method == Type1650_A.field14951_G)
		{
			return true;
		}
		if (method == Type1650_A.field14952_g)
		{
			return true;
		}
		if (method == Type1650_A.field14953_H)
		{
			return true;
		}
		if (method == Type1650_A.field14954_h)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1651_a.field14955_A)
		{
			field14930_A = VariantUtils.ConvertTo<HBoxContainer>(in value);
			return true;
		}
		if (name == Type1651_a.field14956_a)
		{
			field14931_A = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1651_a.field14957_B)
		{
			field14932_A = VariantUtils.ConvertTo<Type1446_h>(in value);
			return true;
		}
		if (name == Type1651_a.field14958_b)
		{
			field14933_A = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type1651_a.field14959_C)
		{
			field14934_a = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type1651_a.field14960_c)
		{
			field14935_A = VariantUtils.ConvertTo<Color>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1651_a.field14955_A)
		{
			value = VariantUtils.CreateFrom(in field14930_A);
			return true;
		}
		if (name == Type1651_a.field14956_a)
		{
			value = VariantUtils.CreateFrom(in field14931_A);
			return true;
		}
		if (name == Type1651_a.field14957_B)
		{
			value = VariantUtils.CreateFrom(in field14932_A);
			return true;
		}
		if (name == Type1651_a.field14958_b)
		{
			value = VariantUtils.CreateFrom(in field14933_A);
			return true;
		}
		if (name == Type1651_a.field14959_C)
		{
			value = VariantUtils.CreateFrom(in field14934_a);
			return true;
		}
		if (name == Type1651_a.field14960_c)
		{
			value = VariantUtils.CreateFrom(in field14935_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type1651_a.field14955_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1651_a.field14956_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1651_a.field14957_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1651_a.field14958_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1651_a.field14959_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Color, Type1651_a.field14960_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1651_a.field14955_A, Variant.From(in field14930_A));
		P_0.AddProperty(Type1651_a.field14956_a, Variant.From(in field14931_A));
		P_0.AddProperty(Type1651_a.field14957_B, Variant.From(in field14932_A));
		P_0.AddProperty(Type1651_a.field14958_b, Variant.From(in field14933_A));
		P_0.AddProperty(Type1651_a.field14959_C, Variant.From(in field14934_a));
		P_0.AddProperty(Type1651_a.field14960_c, Variant.From(in field14935_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1651_a.field14955_A, out var value))
		{
			field14930_A = value.As<HBoxContainer>();
		}
		if (P_0.TryGetProperty(Type1651_a.field14956_a, out var value2))
		{
			field14931_A = value2.As<Label>();
		}
		if (P_0.TryGetProperty(Type1651_a.field14957_B, out var value3))
		{
			field14932_A = value3.As<Type1446_h>();
		}
		if (P_0.TryGetProperty(Type1651_a.field14958_b, out var value4))
		{
			field14933_A = value4.As<string>();
		}
		if (P_0.TryGetProperty(Type1651_a.field14959_C, out var value5))
		{
			field14934_a = value5.As<string>();
		}
		if (P_0.TryGetProperty(Type1651_a.field14960_c, out var value6))
		{
			field14935_A = value6.As<Color>();
		}
	}

	[CompilerGenerated]
	private void Method15319_A(BuyResult P_0)
	{
		if (GodotObject.IsInstanceValid(this) && IsInsideTree())
		{
			switch (P_0)
			{
			case BuyResult.Bought:
				Method15306_A(Type870_c.Method6859_A("Terima kasih! {0} sudah aktif.", Type870_c.Method6855_b(Type1072_X.Method10102_A(Type1072_X.Tier))), Type1419_p.field13946_f);
				Type841_x.Audio?.Method561_A("coins", -8f);
				break;
			case BuyResult.Pending:
				Method15306_A(Type870_c.Method6855_b("Pembayaran sedang diproses toko. Paketmu aktif sendiri begitu lunas."), Type1419_p.field13940_c);
				break;
			case BuyResult.Failed:
				Method15306_A(Type870_c.Method6855_b("Pembelian belum berhasil, dan tidak ada yang ditagih. Coba lagi nanti."), Type1419_p.field13948_g);
				break;
			default:
				Method15306_A("", Type1419_p.field13940_c);
				break;
			}
		}
	}
}
