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
using Recovered_b;
using Recovered_c;
using Recovered_k;
using ServisJaya;

namespace Recovered_L;

[ScriptPath("res://src/UI/Menus/SlotDialog.cs")]
public class SlotDialog : Type1422_Q
{
	public enum Mode
	{
		New,
		Continue
	}

	public class Type1644_a : Type1423_A
	{
		public static readonly StringName field14914_A = "Playable";

		public static readonly StringName field14915_a = "Build";

		public static readonly StringName field14916_B = "PlayTime";

		public static readonly StringName field14917_b = "Describe";

		public static readonly StringName field14918_C = "Card";

		public static readonly StringName field14919_c = "FirstFree";

		public static readonly StringName field14920_D = "Pick";

		public static readonly StringName field14921_d = "Finish";

		public static readonly StringName field14922_E = "_UnhandledKeyInput";
	}

	public class Type1645_B : Type1424_a
	{
		public static readonly StringName field14923_A = "_mode";

		public static readonly StringName field14924_a = "_done";
	}

	public class Type1646_b : Type1425_B
	{
	}

	[CompilerGenerated]
	private sealed class Type1647_C
	{
		public VBoxContainer field14925_A;

		public SlotDialog field14926_A;

		public int field14927_A;

		internal void Method15287_A(string P_0, string P_1, bool P_2 = false)
		{
			HBoxContainer hBoxContainer = Type1419_p.Method14077_A(8);
			hBoxContainer.AddChild(Type1419_p.Method14071_A(P_0, 21, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			hBoxContainer.AddChild(Type1419_p.Method14080_A(0f, 0f, true), forceReadableName: false, InternalMode.Disabled);
			hBoxContainer.AddChild(Type1419_p.Method14071_A(P_1, 22, P_2 ? Type1419_p.field13948_g : Type1419_p.field13939_C, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
			field14925_A.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		}

		internal void Method15288_A()
		{
			field14926_A.Method15269_b(field14927_A);
		}

		internal void Method15289_a()
		{
			field14926_A.Method15269_b(field14927_A);
		}
	}

	private readonly Mode field14906_A;

	private readonly Action<int> field14907_A;

	private readonly Type867_b[] field14908_A = new Type867_b[4];

	private readonly bool[] field14909_A = new bool[4];

	private bool field14910_A;

	public SlotDialog(Mode P_0, Action<int> P_1)
	{
		field14906_A = P_0;
		field14907_A = P_1;
		field13976_A = 1240f;
		field13975_B = true;
		field13980_a = "ui_cancel";
		for (int i = 1; i <= Type1041_u.Slots; i++)
		{
			field14909_A[i] = Type1041_u.Method9924_c(i);
			if (field14909_A[i])
			{
				try
				{
					field14908_A[i] = Type1041_u.Method9925_D(i);
				}
				catch (Exception ex)
				{
					GD.PushWarning($"[SlotDialog] cannot read slot {i}: {ex.Message}");
				}
			}
		}
	}

	public bool Method15263_A(int P_0)
	{
		if (P_0 >= 1 && P_0 <= Type1041_u.Slots)
		{
			return field14908_A[P_0] != null;
		}
		return false;
	}

	protected override void Virtual_A(VBoxContainer P_0)
	{
		P_0.AddThemeConstantOverride("separation", 16);
		P_0.AddChild(Type1613_A.Method15101_A((field14906_A == Mode.New) ? Type870_c.Method6855_b("MULAI DI SLOT MANA?") : Type870_c.Method6855_b("LANJUTKAN TOKO YANG MANA?"), null, base.Method14116_C), forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(Type1419_p.Method14073_A((field14906_A == Mode.New) ? Type870_c.Method6855_b("Tiap slot menyimpan satu toko. Mulai di slot kosong supaya toko yang sudah ada tetap aman, misalnya untuk mencoba tingkat kesulitan lain.") : Type870_c.Method6855_b("Tiap slot menyimpan satu toko dengan tingkat kesulitannya sendiri. Toko di slot lain tidak berubah."), 24, Type1419_p.field13940_c), forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(18);
		for (int i = 1; i <= Type1041_u.Slots; i++)
		{
			hBoxContainer.AddChild(Method15267_B(i), forceReadableName: false, InternalMode.Disabled);
		}
		P_0.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		string text = (Type976_p.IsMobile ? "" : Type870_c.Method6855_b("   [1] [2] [3] pilih  ·  [Esc] kembali"));
		string text2 = ((!Type792_W.SignedIn) ? Type870_c.Method6855_b("Simpanan hanya ada di perangkat ini.") : (Type792_W.OnServer ? Type870_c.Method6855_b("Simpanan juga dicadangkan ke server Sosy's Workbench.") : Type870_c.Method6855_b("Simpanan juga dicadangkan ke akun Google Play Games-mu.")));
		P_0.AddChild(Type1419_p.Method14071_A(text2 + text, 20, Type1419_p.field13941_D, false, HorizontalAlignment.Center), forceReadableName: false, InternalMode.Disabled);
	}

	private static string Method15265_A(double P_0)
	{
		int num = (int)(P_0 / 60.0);
		if (num < 1)
		{
			return Type870_c.Method6855_b("baru mulai");
		}
		if (num >= 60)
		{
			return Type870_c.Method6859_A("{0} jam {1} menit", num / 60, num % 60);
		}
		return Type870_c.Method6859_A("{0} menit", num);
	}

	private string Method15266_a(int P_0)
	{
		Type867_b type867_b = field14908_A[P_0];
		if (type867_b != null)
		{
			return $"{Type870_c.Method6855_b(Type1100_g.Method10659_A(type867_b).Name)} · {Type1041_u.Method9947_C(type867_b)} · {Type1077_y.Method10139_A(type867_b.Money)} · Level {type867_b.Level}";
		}
		return Type870_c.Method6855_b("tidak terbaca");
	}

	private Control Method15267_B(int P_0)
	{
		Type1647_C CS_0024_003C_003E8__locals29 = new Type1647_C();
		CS_0024_003C_003E8__locals29.field14926_A = this;
		CS_0024_003C_003E8__locals29.field14927_A = P_0;
		Type867_b type867_b = field14908_A[CS_0024_003C_003E8__locals29.field14927_A];
		bool flag = field14909_A[CS_0024_003C_003E8__locals29.field14927_A];
		bool flag2 = type867_b != null && CS_0024_003C_003E8__locals29.field14927_A == Type1041_u.Slot;
		Type1099_G type1099_G = ((type867_b != null) ? Type1100_g.Method10659_A(type867_b) : null);
		Color color = ((type867_b != null) ? (type1099_G.Id switch
		{
			Difficulty.Mudah => Type1419_p.field13946_f, 
			Difficulty.Wni => Type1419_p.field13948_g, 
			_ => Type1419_p.field13951_I, 
		}) : Type1419_p.field13941_D);
		Color color2 = color;
		PanelContainer panelContainer = Type1419_p.Method14082_A(new Color(Type1419_p.field13937_B, flag ? 0.75f : 0.38f), 14, 18);
		panelContainer.Name = "Slot" + CS_0024_003C_003E8__locals29.field14927_A;
		panelContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		CS_0024_003C_003E8__locals29.field14925_A = Type1419_p.Method14078_a(8);
		panelContainer.AddChild(CS_0024_003C_003E8__locals29.field14925_A, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(8);
		Label label = Type1419_p.Method14071_A("SLOT " + CS_0024_003C_003E8__locals29.field14927_A, 17, color2, true, HorizontalAlignment.Left);
		label.AddThemeFontOverride("font", Type1565_X.Method14827_A(Type1419_p.FontBold, 3));
		hBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(Type1419_p.Method14080_A(0f, 0f, true), forceReadableName: false, InternalMode.Disabled);
		if (flag2)
		{
			Label label2 = Type1419_p.Method14071_A(Type870_c.Method6855_b("TERAKHIR DIMAINKAN"), 15, Type1419_p.field13944_e, true, HorizontalAlignment.Left);
			label2.Name = "Last";
			label2.AddThemeFontOverride("font", Type1565_X.Method14827_A(Type1419_p.FontBold, 2));
			hBoxContainer.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
		}
		CS_0024_003C_003E8__locals29.field14925_A.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		CS_0024_003C_003E8__locals29.field14925_A.AddChild(Type1419_p.Method14071_A((type867_b != null) ? Type870_c.Method6855_b(type1099_G.Name).ToUpperInvariant() : (flag ? Type870_c.Method6855_b("RUSAK") : Type870_c.Method6855_b("KOSONG")), 50, (type867_b != null) ? Type1419_p.field13939_C : Type1419_p.field13941_D, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		CS_0024_003C_003E8__locals29.field14925_A.AddChild(new ColorRect
		{
			Color = color2,
			CustomMinimumSize = new Vector2(72f, 6f),
			SizeFlagsHorizontal = SizeFlags.ShrinkBegin,
			MouseFilter = MouseFilterEnum.Ignore
		}, forceReadableName: false, InternalMode.Disabled);
		Label label3 = Type1419_p.Method14073_A((type867_b == null) ? (flag ? Type870_c.Method6855_b("Simpanan di slot ini tidak terbaca.") : Type870_c.Method6855_b("Belum ada toko di slot ini.")) : ((type867_b.Rintisan && type867_b.Stage == 0) ? Type870_c.Method6855_b("Masih kios kecil.") : Type870_c.Method6855_b("Toko dengan ruang bengkel.")), 22, Type1419_p.field13940_c);
		label3.CustomMinimumSize = new Vector2(240f, 32f);
		CS_0024_003C_003E8__locals29.field14925_A.AddChild(label3, forceReadableName: false, InternalMode.Disabled);
		CS_0024_003C_003E8__locals29.field14925_A.AddChild(Type1419_p.Method14081_a(), forceReadableName: false, InternalMode.Disabled);
		if (type867_b != null)
		{
			CS_0024_003C_003E8__locals29.Method15287_A(Type870_c.Method6855_b("Dibuka lagi di"), Type1041_u.Method9947_C(type867_b));
			CS_0024_003C_003E8__locals29.Method15287_A(Type870_c.Method6855_b("Kas"), Type1077_y.Method10139_A(type867_b.Money), type867_b.Money < 0);
			CS_0024_003C_003E8__locals29.Method15287_A("Level", $"{type867_b.Level} · {Type870_c.Method6855_b(type867_b.LevelDef.Title)}");
			CS_0024_003C_003E8__locals29.Method15287_A(Type870_c.Method6855_b("Reputasi"), Type870_c.Method6859_A("{0} bintang", Type2049_R.Method17868_a(type867_b.Stars)));
			CS_0024_003C_003E8__locals29.Method15287_A(Type870_c.Method6855_b("Servisan selesai"), type867_b.TotalServed.ToString());
			CS_0024_003C_003E8__locals29.Method15287_A(Type870_c.Method6855_b("Lama main"), Method15265_A(type867_b.PlaySeconds));
		}
		else if (field14906_A == Mode.New)
		{
			Label label4 = Type1419_p.Method14073_A(flag ? Type870_c.Method6855_b("Toko baru di sini menggantikan simpanan yang rusak itu.") : Type870_c.Method6855_b("Toko baru di sini tidak mengganggu toko di slot lain."), 21, Type1419_p.field13940_c);
			label4.CustomMinimumSize = new Vector2(240f, 0f);
			CS_0024_003C_003E8__locals29.field14925_A.AddChild(label4, forceReadableName: false, InternalMode.Disabled);
		}
		CS_0024_003C_003E8__locals29.field14925_A.AddChild(Type1419_p.Method14080_A(0f, 4f), forceReadableName: false, InternalMode.Disabled);
		Control control = Type1419_p.Method14080_A();
		control.SizeFlagsVertical = SizeFlags.ExpandFill;
		CS_0024_003C_003E8__locals29.field14925_A.AddChild(control, forceReadableName: false, InternalMode.Disabled);
		Type1446_h type1446_h;
		if (field14906_A == Mode.Continue)
		{
			type1446_h = Type1419_p.Method14075_A((type867_b != null) ? Type870_c.Method6855_b("Lanjutkan") : (flag ? Type870_c.Method6855_b("Rusak") : Type870_c.Method6855_b("Kosong")), flag2 ? BtnStyle.Yellow : BtnStyle.Cream, 28, delegate
			{
				CS_0024_003C_003E8__locals29.field14926_A.Method15269_b(CS_0024_003C_003E8__locals29.field14927_A);
			});
			type1446_h.Disabled = type867_b == null;
			if (type867_b == null)
			{
				type1446_h.Modulate = new Color(1f, 1f, 1f, 0.45f);
			}
		}
		else
		{
			bool flag3 = type867_b == null;
			type1446_h = Type1419_p.Method14075_A(flag3 ? Type870_c.Method6855_b("Mulai di Sini") : Type870_c.Method6855_b("Timpa Toko Ini"), (!flag3) ? BtnStyle.Red : ((CS_0024_003C_003E8__locals29.field14927_A == Method15268_a()) ? BtnStyle.Yellow : BtnStyle.Cream), 28, delegate
			{
				CS_0024_003C_003E8__locals29.field14926_A.Method15269_b(CS_0024_003C_003E8__locals29.field14927_A);
			});
		}
		type1446_h.Name = "Pick";
		type1446_h.field14069_A = "ui_click";
		CS_0024_003C_003E8__locals29.field14925_A.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
		return panelContainer;
	}

	private int Method15268_a()
	{
		for (int i = 1; i <= Type1041_u.Slots; i++)
		{
			if (field14908_A[i] == null)
			{
				return i;
			}
		}
		return 0;
	}

	public void Method15269_b(int P_0)
	{
		if (field14910_A || P_0 < 1 || P_0 > Type1041_u.Slots)
		{
			return;
		}
		if (field14906_A == Mode.Continue)
		{
			if (field14908_A[P_0] != null)
			{
				Method15270_C(P_0);
			}
			return;
		}
		if (field14908_A[P_0] == null)
		{
			Method15270_C(P_0);
			return;
		}
		new Type1534_a(Type870_c.Method6859_A("TIMPA SLOT {0}?", P_0), Type870_c.Method6859_A("Toko di slot {0} ({1}) akan ditimpa dan tidak bisa dikembalikan.", P_0, Method15266_a(P_0)), Type870_c.Method6855_b("Ya, Timpa"), delegate
		{
			Method15270_C(P_0);
		}, Type870_c.Method6855_b("Batal"), true, Type1472_V.Kind.Warning).Method14110_B();
	}

	private void Method15270_C(int P_0)
	{
		if (!field14910_A)
		{
			field14910_A = true;
			field13980_a = null;
			Method14116_C();
			field14907_A?.Invoke(P_0);
		}
	}

	public override void _UnhandledKeyInput(InputEvent P_0)
	{
		base._UnhandledKeyInput(P_0);
		if (field14910_A || !(P_0 is InputEventKey { Pressed: not false, Echo: false } inputEventKey) || !Method14114_b())
		{
			return;
		}
		Key keycode = inputEventKey.Keycode;
		Key num = keycode - 49;
		if ((ulong)num <= 2uL)
		{
			switch (num)
			{
			case Key.None:
				goto IL_0088;
			case (Key)1L:
				goto IL_008c;
			case (Key)2L:
				goto IL_0090;
			}
		}
		if ((ulong)(keycode - 4194309) > 1uL)
		{
			Key num2 = keycode - 4194439;
			if ((ulong)num2 > 2uL)
			{
				goto IL_00bd;
			}
			switch (num2)
			{
			case Key.None:
				break;
			case (Key)1L:
				goto IL_008c;
			case (Key)2L:
				goto IL_0090;
			default:
				goto IL_00bd;
			}
			goto IL_0088;
		}
		int num3 = ((field14906_A != Mode.Continue) ? Method15268_a() : (Method15263_A(Type1041_u.Slot) ? Type1041_u.Slot : 0));
		goto IL_00bf;
		IL_008c:
		num3 = 2;
		goto IL_00bf;
		IL_00bd:
		num3 = 0;
		goto IL_00bf;
		IL_0088:
		num3 = 1;
		goto IL_00bf;
		IL_0090:
		num3 = 3;
		goto IL_00bf;
		IL_00bf:
		int num4 = num3;
		if (num4 != 0)
		{
			GetViewport().SetInputAsHandled();
			if (num4 <= Type1041_u.Slots && (field14906_A != Mode.Continue || Method15263_A(num4)))
			{
				Type841_x.Audio?.Method561_A("ui_click", -4f);
				Method15269_b(num4);
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(9)
		{
			new MethodInfo(Type1644_a.field14914_A, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "slot", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1644_a.field14915_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null),
			new MethodInfo(Type1644_a.field14916_B, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "seconds", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1644_a.field14917_b, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "slot", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1644_a.field14918_C, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "slot", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1644_a.field14919_c, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1644_a.field14920_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "slot", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1644_a.field14921_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "slot", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1644_a.field14922_E, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1644_a.field14914_A && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method15263_A(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type1644_a.field14915_a && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1644_a.field14916_B && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method15265_A(VariantUtils.ConvertTo<double>(in P_1[0])));
			return true;
		}
		if (method == Type1644_a.field14917_b && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method15266_a(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type1644_a.field14918_C && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method15267_B(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type1644_a.field14919_c && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<int>(Method15268_a());
			return true;
		}
		if (method == Type1644_a.field14920_D && P_1.Count == 1)
		{
			Method15269_b(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1644_a.field14921_d && P_1.Count == 1)
		{
			Method15270_C(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1644_a.field14922_E && P_1.Count == 1)
		{
			_UnhandledKeyInput(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method15274_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1644_a.field14916_B && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method15265_A(VariantUtils.ConvertTo<double>(in P_1[0])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1644_a.field14914_A)
		{
			return true;
		}
		if (method == Type1644_a.field14915_a)
		{
			return true;
		}
		if (method == Type1644_a.field14916_B)
		{
			return true;
		}
		if (method == Type1644_a.field14917_b)
		{
			return true;
		}
		if (method == Type1644_a.field14918_C)
		{
			return true;
		}
		if (method == Type1644_a.field14919_c)
		{
			return true;
		}
		if (method == Type1644_a.field14920_D)
		{
			return true;
		}
		if (method == Type1644_a.field14921_d)
		{
			return true;
		}
		if (method == Type1644_a.field14922_E)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1645_B.field14924_a)
		{
			field14910_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1645_B.field14923_A)
		{
			value = VariantUtils.CreateFrom(in field14906_A);
			return true;
		}
		if (name == Type1645_B.field14924_a)
		{
			value = VariantUtils.CreateFrom(in field14910_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, Type1645_B.field14923_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1645_B.field14924_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1645_B.field14924_a, Variant.From(in field14910_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1645_B.field14924_a, out var value))
		{
			field14910_A = value.As<bool>();
		}
	}
}
