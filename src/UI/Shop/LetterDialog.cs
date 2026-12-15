using System;
using System.Collections.Generic;
using System.ComponentModel;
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

[ScriptPath("res://src/UI/Shop/LetterDialog.cs")]
public class LetterDialog : Type2110_U
{
	private enum Page
	{
		Form,
		Won,
		Void
	}

	public class Type1904_a : Type2111_A
	{
		public static readonly StringName field16392_A = "Build";

		public static readonly StringName field16393_a = "Fill";

		public static readonly StringName field16394_B = "FillForm";

		public static readonly StringName field16395_b = "FillWon";

		public static readonly StringName field16396_C = "FillVoid";

		public static readonly StringName field16397_c = "Refresh";

		public static readonly StringName field16398_D = "TypeCard";

		public static readonly StringName field16399_d = "Press";

		public static readonly StringName field16400_E = "Erase";

		public static readonly StringName field16401_e = "Submit";

		public static readonly StringName field16402_F = "_UnhandledKeyInput";
	}

	public class Type1905_B : Type2112_a
	{
		public static readonly StringName field16403_A = "Typed";

		public static readonly StringName field16404_a = "SubmitButton";

		public static readonly StringName field16405_B = "Won";

		public static readonly StringName field16406_b = "Void";

		public static readonly StringName field16407_C = "_page";

		public static readonly StringName field16408_c = "_typed";

		public static readonly StringName field16409_D = "_note";

		public static readonly StringName field16410_d = "_voidText";

		public static readonly StringName field16411_E = "_reward";

		public static readonly StringName field16412_e = "_noteBad";

		public static readonly StringName field16413_F = "_host";

		public static readonly StringName field16414_f = "_noteLabel";
	}

	public class Type1906_b : Type2113_B
	{
	}


	private Page field16377_A;

	private string field16378_A = "";

	private string field16379_a;

	private string field16380_B;

	private string field16381_b;

	private bool field16382_A;

	private VBoxContainer field16383_A;

	private Label field16384_A;

	private readonly List<Label> field16385_A = new List<Label>();

	[CompilerGenerated]
	private readonly List<Type1446_h> field16386_A = new List<Type1446_h>();

	[CompilerGenerated]
	private Type1446_h field16387_A;

	private static string GoneText => Type870_c.Method6855_b("Surat itu sudah tidak ada di toko.");

	public List<Type1446_h> Cards
	{
		[CompilerGenerated]
		get
		{
			return field16386_A;
		}
	}

	public string Typed => field16378_A;

	public Type1446_h SubmitButton
	{
		[CompilerGenerated]
		get
		{
			return field16387_A;
		}
		[CompilerGenerated]
		private set
		{
			field16387_A = value;
		}
	}

	public bool Won => field16377_A == Page.Won;

	public bool Void => field16377_A == Page.Void;

	public LetterDialog()
	{
		field13976_A = 900f;
		field13979_A = "paper_rustle";
	}

	protected override void Virtual_A(VBoxContainer P_0)
	{
		P_0.AddThemeConstantOverride("separation", 12);
		field16383_A = P_0;
		if (Type841_x.Sim == null || !Type841_x.Sim.LetterActive)
		{
			field16377_A = Page.Void;
			field16380_B = GoneText;
		}
		Method16882_a();
	}

	private void Method16882_a()
	{
		foreach (Node child in field16383_A.GetChildren())
		{
			field16383_A.RemoveChild(child);
			child.QueueFree();
		}
		field16385_A.Clear();
		Cards.Clear();
		field16384_A = null;
		SubmitButton = null;
		switch (field16377_A)
		{
		case Page.Form:
			Method16883_B();
			break;
		case Page.Won:
			Method16884_b();
			break;
		default:
			Method16885_C();
			break;
		}
	}

	private void Method16883_B()
	{
		Type1218_G sim = Type841_x.Sim;
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(16);
		hBoxContainer.AddChild(new Type2063_s
		{
			field17311_A = Type1472_V.Kind.List,
			field17310_A = 76f
		}, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(0);
		vBoxContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		vBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("SURAT UNTUK PEMILIK TOKO"), 40, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("dari tim Wong Baim"), 22, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		field16383_A.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		field16383_A.AddChild(Type2049_R.Method17872_A(10f), forceReadableName: false, InternalMode.Disabled);
		field16383_A.AddChild(Type1419_p.Method14073_A(Type870_c.Method6855_b("\"Toko ini terpilih mendapat plakat dari Wong Baim. Isi enam kotak di bawah dengan kode dari kartu Wong Baim.\" Kode berlaku satu kali, dan surat ini menunggu sampai kamu memegang kartunya."), 23, Type1419_p.field13940_c), forceReadableName: false, InternalMode.Disabled);
		field16383_A.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("KODE DARI KARTU"), 20, Type1419_p.field13941_D, true, HorizontalAlignment.Center), forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(10);
		hBoxContainer2.Alignment = BoxContainer.AlignmentMode.Center;
		for (int i = 0; i < 6; i++)
		{
			PanelContainer panelContainer = Type1419_p.Method14082_A(Type1419_p.field13936_a, 12, 6);
			panelContainer.CustomMinimumSize = new Vector2(84f, 92f);
			Label label = Type1419_p.Method14071_A("", 50, Type1419_p.field13939_C, false, HorizontalAlignment.Center, true);
			label.VerticalAlignment = VerticalAlignment.Center;
			panelContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
			hBoxContainer2.AddChild(panelContainer, forceReadableName: false, InternalMode.Disabled);
			field16385_A.Add(label);
		}
		field16383_A.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		field16384_A = Type1419_p.Method14071_A("", 22, Type1419_p.field13940_c, true, HorizontalAlignment.Center);
		field16383_A.AddChild(field16384_A, forceReadableName: false, InternalMode.Disabled);
		GridContainer gridContainer = new GridContainer
		{
			Columns = 10,
			Name = "Keys"
		};
		gridContainer.AddThemeConstantOverride("h_separation", 8);
		gridContainer.AddThemeConstantOverride("v_separation", 8);
		gridContainer.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
		string text = "BCDFGHJKLMNPQRSTVWXZ";
		foreach (char c in text)
		{
			char field16416_A = c;
			Type1446_h type1446_h = Type1419_p.Method14075_A(field16416_A.ToString(), BtnStyle.Cream, 30, delegate
			{
				Method16888_A(field16416_A);
			});
			type1446_h.Name = "Key" + field16416_A;
			type1446_h.CustomMinimumSize = new Vector2(74f, 74f);
			gridContainer.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
		}
		field16383_A.AddChild(gridContainer, forceReadableName: false, InternalMode.Disabled);
		List<string> list = new List<string>();
		if (sim.HasVlogCode)
		{
			list.Add(sim.VlogS.Code);
		}
		if (sim.HasFakeCode)
		{
			list.Add(sim.VlogS.FakeCode);
		}
		list.Sort(string.CompareOrdinal);
		HBoxContainer hBoxContainer3 = Type1419_p.Method14077_A(12);
		hBoxContainer3.Alignment = BoxContainer.AlignmentMode.Center;
		hBoxContainer3.Name = "Cards";
		if (list.Count == 0)
		{
			hBoxContainer3.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Kamu belum memegang kartu kode."), 21, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		}
		else
		{
			Label label2 = Type1419_p.Method14071_A(Type870_c.Method6855_b("Kartu di tanganmu:"), 21, Type1419_p.field13940_c, false, HorizontalAlignment.Left);
			label2.SizeFlagsVertical = SizeFlags.ShrinkCenter;
			hBoxContainer3.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
			foreach (string item in list)
			{
				string field16418_A = item;
				Type1446_h type1446_h2 = Type1419_p.Method14075_A(field16418_A, BtnStyle.Cream, 24, delegate
				{
					Method16887_A(field16418_A);
				});
				type1446_h2.Name = "Card" + Cards.Count;
				hBoxContainer3.AddChild(type1446_h2, forceReadableName: false, InternalMode.Disabled);
				Cards.Add(type1446_h2);
			}
		}
		field16383_A.AddChild(hBoxContainer3, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer4 = Type1419_p.Method14077_A(16);
		Type1446_h type1446_h3 = Type1419_p.Method14075_A(Type870_c.Method6855_b("Nanti Dulu"), BtnStyle.Cream, 26, base.Method14116_C);
		type1446_h3.Name = "Later";
		hBoxContainer4.AddChild(type1446_h3, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer4.AddChild(Type2049_R.Method17853_A(Type1419_p.Method14080_A()), forceReadableName: false, InternalMode.Disabled);
		Type1446_h type1446_h4 = Type1419_p.Method14075_A(Type870_c.Method6855_b("Hapus"), BtnStyle.Cream, 26, Method16889_D);
		type1446_h4.Name = "Erase";
		hBoxContainer4.AddChild(type1446_h4, forceReadableName: false, InternalMode.Disabled);
		SubmitButton = Type1419_p.Method14075_A(Type870_c.Method6855_b("Tukar Kode"), BtnStyle.Yellow, 28, Method16890_d);
		SubmitButton.Name = "Submit";
		SubmitButton.CustomMinimumSize = new Vector2(240f, 0f);
		hBoxContainer4.AddChild(SubmitButton, forceReadableName: false, InternalMode.Disabled);
		field16383_A.AddChild(hBoxContainer4, forceReadableName: false, InternalMode.Disabled);
		Method16886_c();
	}

	private void Method16884_b()
	{
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(16);
		hBoxContainer.AddChild(new Type2063_s
		{
			field17311_A = Type1472_V.Kind.Star,
			field17310_A = 76f
		}, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("KODE DITERIMA"), 42, Type1419_p.field13946_f, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		field16383_A.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		field16383_A.AddChild(Type2049_R.Method17872_A(10f), forceReadableName: false, InternalMode.Disabled);
		field16383_A.AddChild(Type1419_p.Method14073_A(Type870_c.Method6855_b("Kodenya cocok: ini kartu asli dari Wong Baim. Plakat Sobat Wong Baim kini terpasang di dinding toko, di samping pintu."), 26, Type1419_p.field13939_C), forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(16);
		hBoxContainer2.AddChild(Type2049_R.Method17853_A(Type1419_p.Method14080_A()), forceReadableName: false, InternalMode.Disabled);
		Type1446_h type1446_h = Type1419_p.Method14075_A(Type870_c.Method6855_b("Lihat Plakat"), BtnStyle.Yellow, 28, base.Method14116_C);
		type1446_h.Name = "Ok";
		type1446_h.CustomMinimumSize = new Vector2(240f, 0f);
		hBoxContainer2.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
		field16383_A.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
	}

	private void Method16885_C()
	{
		field16383_A.AddChild(Method14115_A(Type870_c.Method6855_b("SURAT HANGUS")), forceReadableName: false, InternalMode.Disabled);
		field16383_A.AddChild(Type1419_p.Method14073_A(field16380_B ?? "", 26, Type1419_p.field13940_c), forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(16);
		hBoxContainer.AddChild(Type2049_R.Method17853_A(Type1419_p.Method14080_A()), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(Type1419_p.Method14075_A(Type870_c.Method6855_b("Tutup"), BtnStyle.Cream, 28, base.Method14116_C), forceReadableName: false, InternalMode.Disabled);
		field16383_A.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
	}

	private void Method16886_c()
	{
		for (int i = 0; i < field16385_A.Count; i++)
		{
			field16385_A[i].Text = ((i < field16378_A.Length) ? field16378_A[i].ToString() : "");
		}
		if (SubmitButton != null)
		{
			SubmitButton.Disabled = field16378_A.Length != 6;
		}
		if (field16384_A != null)
		{
			field16384_A.Text = field16379_a ?? Type870_c.Method6859_A("Sisa {0} percobaan", Type841_x.Sim?.LetterTriesLeft ?? 0);
			field16384_A.AddThemeColorOverride("font_color", (field16379_a != null && field16382_A) ? Type1419_p.field13948_g : Type1419_p.field13940_c);
		}
	}

	public void Method16887_A(string P_0)
	{
		if (field16377_A == Page.Form)
		{
			field16378_A = "";
			field16379_a = null;
			foreach (char c in P_0)
			{
				Method16888_A(c);
			}
		}
	}

	public void Method16888_A(char P_0)
	{
		if (field16377_A == Page.Form && field16378_A.Length < 6 && "BCDFGHJKLMNPQRSTVWXZ".IndexOf(P_0) >= 0)
		{
			field16378_A += P_0;
			field16379_a = null;
			Method16886_c();
		}
	}

	public void Method16889_D()
	{
		if (field16377_A == Page.Form && field16378_A.Length != 0)
		{
			field16378_A = field16378_A.Substring(0, field16378_A.Length - 1);
			field16379_a = null;
			Method16886_c();
		}
	}

	public void Method16890_d()
	{
		Type1218_G sim = Type841_x.Sim;
		if (field16377_A == Page.Form && sim != null && field16378_A.Length == 6)
		{
			switch (sim.Method11834_a(field16378_A, out field16381_b))
			{
			case LetterResult.Ok:
				Type841_x.Audio?.Method561_A("level_up", -4f);
				field16377_A = Page.Won;
				Method16882_a();
				break;
			case LetterResult.Wrong:
				Type841_x.Audio?.Method561_A("ui_error", -4f);
				field16378_A = "";
				field16379_a = Type870_c.Method6859_A("Kode ditolak. Sisa {0} percobaan.", sim.LetterTriesLeft);
				field16382_A = true;
				Method16886_c();
				break;
			case LetterResult.Burned:
				Type841_x.Audio?.Method561_A("ui_error", -4f);
				field16377_A = Page.Void;
				field16380_B = Type870_c.Method6855_b("Tiga kali salah: surat ini hangus. Kurir akan membawa surat baru lain hari.");
				Method16882_a();
				break;
			case LetterResult.Expired:
				field16377_A = Page.Void;
				field16380_B = GoneText;
				Method16882_a();
				break;
			case LetterResult.Short:
				break;
			}
		}
	}

	public override void _UnhandledKeyInput(InputEvent P_0)
	{
		if (P_0 is InputEventKey { Pressed: not false } inputEventKey && base.AcceptsKeys && field16377_A == Page.Form)
		{
			Key keycode = inputEventKey.Keycode;
			bool flag = (((ulong)(keycode - 4194309) <= 1uL) ? true : false);
			if (flag && !inputEventKey.Echo)
			{
				GetViewport().SetInputAsHandled();
				Method16890_d();
				return;
			}
			if (inputEventKey.Keycode == Key.Backspace)
			{
				GetViewport().SetInputAsHandled();
				Method16889_D();
				return;
			}
			char c = char.ToUpperInvariant((char)inputEventKey.Unicode);
			if ("BCDFGHJKLMNPQRSTVWXZ".IndexOf(c) >= 0)
			{
				GetViewport().SetInputAsHandled();
				Method16888_A(c);
				return;
			}
		}
		base._UnhandledKeyInput(P_0);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(11)
		{
			new MethodInfo(Type1904_a.field16392_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null),
			new MethodInfo(Type1904_a.field16393_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1904_a.field16394_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1904_a.field16395_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1904_a.field16396_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1904_a.field16397_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1904_a.field16398_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "code", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1904_a.field16399_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "letter", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1904_a.field16400_E, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1904_a.field16401_e, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1904_a.field16402_F, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1904_a.field16392_A && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1904_a.field16393_a && P_1.Count == 0)
		{
			Method16882_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1904_a.field16394_B && P_1.Count == 0)
		{
			Method16883_B();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1904_a.field16395_b && P_1.Count == 0)
		{
			Method16884_b();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1904_a.field16396_C && P_1.Count == 0)
		{
			Method16885_C();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1904_a.field16397_c && P_1.Count == 0)
		{
			Method16886_c();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1904_a.field16398_D && P_1.Count == 1)
		{
			Method16887_A(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1904_a.field16399_d && P_1.Count == 1)
		{
			Method16888_A(VariantUtils.ConvertTo<char>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1904_a.field16400_E && P_1.Count == 0)
		{
			Method16889_D();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1904_a.field16401_e && P_1.Count == 0)
		{
			Method16890_d();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1904_a.field16402_F && P_1.Count == 1)
		{
			_UnhandledKeyInput(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1904_a.field16392_A)
		{
			return true;
		}
		if (method == Type1904_a.field16393_a)
		{
			return true;
		}
		if (method == Type1904_a.field16394_B)
		{
			return true;
		}
		if (method == Type1904_a.field16395_b)
		{
			return true;
		}
		if (method == Type1904_a.field16396_C)
		{
			return true;
		}
		if (method == Type1904_a.field16397_c)
		{
			return true;
		}
		if (method == Type1904_a.field16398_D)
		{
			return true;
		}
		if (method == Type1904_a.field16399_d)
		{
			return true;
		}
		if (method == Type1904_a.field16400_E)
		{
			return true;
		}
		if (method == Type1904_a.field16401_e)
		{
			return true;
		}
		if (method == Type1904_a.field16402_F)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1905_B.field16404_a)
		{
			SubmitButton = VariantUtils.ConvertTo<Type1446_h>(in value);
			return true;
		}
		if (name == Type1905_B.field16407_C)
		{
			field16377_A = VariantUtils.ConvertTo<Page>(in value);
			return true;
		}
		if (name == Type1905_B.field16408_c)
		{
			field16378_A = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type1905_B.field16409_D)
		{
			field16379_a = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type1905_B.field16410_d)
		{
			field16380_B = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type1905_B.field16411_E)
		{
			field16381_b = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type1905_B.field16412_e)
		{
			field16382_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1905_B.field16413_F)
		{
			field16383_A = VariantUtils.ConvertTo<VBoxContainer>(in value);
			return true;
		}
		if (name == Type1905_B.field16414_f)
		{
			field16384_A = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1905_B.field16403_A)
		{
			value = VariantUtils.CreateFrom<string>(Typed);
			return true;
		}
		if (name == Type1905_B.field16404_a)
		{
			value = VariantUtils.CreateFrom<Type1446_h>(SubmitButton);
			return true;
		}
		bool from;
		if (name == Type1905_B.field16405_B)
		{
			from = Won;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1905_B.field16406_b)
		{
			from = Void;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1905_B.field16407_C)
		{
			value = VariantUtils.CreateFrom(in field16377_A);
			return true;
		}
		if (name == Type1905_B.field16408_c)
		{
			value = VariantUtils.CreateFrom(in field16378_A);
			return true;
		}
		if (name == Type1905_B.field16409_D)
		{
			value = VariantUtils.CreateFrom(in field16379_a);
			return true;
		}
		if (name == Type1905_B.field16410_d)
		{
			value = VariantUtils.CreateFrom(in field16380_B);
			return true;
		}
		if (name == Type1905_B.field16411_E)
		{
			value = VariantUtils.CreateFrom(in field16381_b);
			return true;
		}
		if (name == Type1905_B.field16412_e)
		{
			value = VariantUtils.CreateFrom(in field16382_A);
			return true;
		}
		if (name == Type1905_B.field16413_F)
		{
			value = VariantUtils.CreateFrom(in field16383_A);
			return true;
		}
		if (name == Type1905_B.field16414_f)
		{
			value = VariantUtils.CreateFrom(in field16384_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, Type1905_B.field16407_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1905_B.field16408_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1905_B.field16409_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1905_B.field16410_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1905_B.field16411_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1905_B.field16412_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1905_B.field16413_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1905_B.field16414_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1905_B.field16403_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1905_B.field16404_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1905_B.field16405_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1905_B.field16406_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1905_B.field16404_a, Variant.From<Type1446_h>(SubmitButton));
		P_0.AddProperty(Type1905_B.field16407_C, Variant.From(in field16377_A));
		P_0.AddProperty(Type1905_B.field16408_c, Variant.From(in field16378_A));
		P_0.AddProperty(Type1905_B.field16409_D, Variant.From(in field16379_a));
		P_0.AddProperty(Type1905_B.field16410_d, Variant.From(in field16380_B));
		P_0.AddProperty(Type1905_B.field16411_E, Variant.From(in field16381_b));
		P_0.AddProperty(Type1905_B.field16412_e, Variant.From(in field16382_A));
		P_0.AddProperty(Type1905_B.field16413_F, Variant.From(in field16383_A));
		P_0.AddProperty(Type1905_B.field16414_f, Variant.From(in field16384_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1905_B.field16404_a, out var value))
		{
			SubmitButton = value.As<Type1446_h>();
		}
		if (P_0.TryGetProperty(Type1905_B.field16407_C, out var value2))
		{
			field16377_A = value2.As<Page>();
		}
		if (P_0.TryGetProperty(Type1905_B.field16408_c, out var value3))
		{
			field16378_A = value3.As<string>();
		}
		if (P_0.TryGetProperty(Type1905_B.field16409_D, out var value4))
		{
			field16379_a = value4.As<string>();
		}
		if (P_0.TryGetProperty(Type1905_B.field16410_d, out var value5))
		{
			field16380_B = value5.As<string>();
		}
		if (P_0.TryGetProperty(Type1905_B.field16411_E, out var value6))
		{
			field16381_b = value6.As<string>();
		}
		if (P_0.TryGetProperty(Type1905_B.field16412_e, out var value7))
		{
			field16382_A = value7.As<bool>();
		}
		if (P_0.TryGetProperty(Type1905_B.field16413_F, out var value8))
		{
			field16383_A = value8.As<VBoxContainer>();
		}
		if (P_0.TryGetProperty(Type1905_B.field16414_f, out var value9))
		{
			field16384_A = value9.As<Label>();
		}
	}
}
