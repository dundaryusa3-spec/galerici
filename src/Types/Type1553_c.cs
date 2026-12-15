using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_C;
using Recovered_D;
using Recovered_T;
using Recovered_a;
using Recovered_b;
using Recovered_c;
using Recovered_k;
using Recovered_r;
using Recovered_t;
using ServisJaya;

namespace Recovered_L;

public class Type1553_c : Type1422_Q
{
	public class Type1554_A : Type1423_A
	{
		public static readonly StringName field14590_A = "_EnterTree";

		public static readonly StringName field14591_a = "_ExitTree";

		public static readonly StringName field14592_B = "Build";

		public static readonly StringName field14593_b = "StatusStrip";

		public static readonly StringName field14594_C = "SaveNote";

		public static readonly StringName field14595_c = "AskMenu";

		public static readonly StringName field14596_D = "AskQuit";

		public static readonly StringName field14597_d = "Lock";
	}

	public class Type1555_a : Type1424_a
	{
		public static readonly StringName field14598_A = "_leaving";
	}

	public class Type1556_B : Type1425_B
	{
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct Type1559_c
	{
		public HBoxContainer field14604_A;
	}

	private bool field14588_A;

	private static int field14589_A;

	public static bool Showing => field14589_A > 0;

	public Type1553_c()
	{
		field13976_A = 660f;
	}

	public override void _EnterTree()
	{
		field14589_A++;
	}

	public override void _ExitTree()
	{
		field14589_A = Math.Max(0, field14589_A - 1);
		base._ExitTree();
	}

	protected override void Virtual_A(VBoxContainer P_0)
	{
		P_0.AddThemeConstantOverride("separation", 12);
		string text = Type870_c.Method6855_b("JEDA");
		GameRoot root = Type841_x.Root;
		P_0.AddChild(Type1613_A.Method15101_A(text, (root != null && root.Current == GameRoot.Screen.Bench) ? Type870_c.Method6855_b("di meja kerja") : null, base.Method14116_C), forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(Method14783_a(), forceReadableName: false, InternalMode.Disabled);
		Type863_A type863_A = Type841_x.Sim?.PlayerTicket;
		if (type863_A != null && type863_A.Device != null)
		{
			P_0.AddChild(Type1419_p.Method14071_A(Type870_c.Method6859_A("Sedang dikerjakan: {0}  {1}", Type1077_y.Method10145_A(type863_A.No), Type870_c.Method6855_b(type863_A.Device.Name)), 22, Type1419_p.field13940_c, true, HorizontalAlignment.Center), forceReadableName: false, InternalMode.Disabled);
		}
		P_0.AddChild(Type1419_p.Method14080_A(0f, 2f), forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(Type1613_A.Method15103_A(Type870_c.Method6855_b("Lanjutkan"), BtnStyle.Yellow, 32, Type1472_V.Kind.Play, base.Method14116_C), forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(Type1613_A.Method15103_A(Type870_c.Method6855_b("Cara Bermain"), BtnStyle.Cream, 30, Type1472_V.Kind.Info, delegate
		{
			new HowToPlayPanel().Method14110_B();
		}), forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(Type1613_A.Method15103_A(Type870_c.Method6855_b("Pengaturan"), BtnStyle.Cream, 30, Type1472_V.Kind.Gear, delegate
		{
			new SettingsPanel().Method14110_B();
		}), forceReadableName: false, InternalMode.Disabled);
		if (Type841_x.Sim != null && !Type841_x.Sim.IsGameOver && Type841_x.Sim.LetterActive)
		{
			P_0.AddChild(Type1613_A.Method15103_A(Type870_c.Method6855_b("Buka Surat"), BtnStyle.Cream, 30, Type1472_V.Kind.List, delegate
			{
				Method14116_C();
				new LetterDialog().Method14110_B();
			}), forceReadableName: false, InternalMode.Disabled);
		}
		Type1218_G sim = Type841_x.Sim;
		if (sim != null && !sim.IsGameOver && sim.LoakHere && (sim.LoakOffer.Count > 0 || sim.LoakParts.Count > 0))
		{
			P_0.AddChild(Type1613_A.Method15103_A(Type870_c.Method6855_b("Bawaan Pak Loak"), BtnStyle.Cream, 30, Type1472_V.Kind.Cart, delegate
			{
				Method14116_C();
				new Type1985_p().Method14110_B();
			}), forceReadableName: false, InternalMode.Disabled);
		}
		Type1218_G sim2 = Type841_x.Sim;
		if (sim2 != null && !sim2.IsGameOver && sim2.CollectorHere && !sim2.InBench)
		{
			Type1113_K collector = sim2.Collector;
			if (collector != null)
			{
				GameRoot field14603_A = Type841_x.Root;
				if (field14603_A != null && field14603_A.Current == GameRoot.Screen.Shop)
				{
					P_0.AddChild(Type1613_A.Method15103_A(Type870_c.Method6859_A("Temui {0}", collector.Name), BtnStyle.Cream, 30, Type1472_V.Kind.Person, delegate
					{
						Method14116_C();
						if (field14603_A.Upstairs)
						{
							new Type1847_K().Method14110_B();
						}
						else
						{
							field14603_A.Method6489_g();
						}
					}), forceReadableName: false, InternalMode.Disabled);
				}
			}
		}
		Type1218_G sim3 = Type841_x.Sim;
		if (sim3 != null && !sim3.IsGameOver && sim3.BookOpen && !sim3.InBench)
		{
			GameRoot root2 = Type841_x.Root;
			if (root2 != null && root2.Current == GameRoot.Screen.Shop)
			{
				P_0.AddChild(Type1613_A.Method15103_A(Type870_c.Method6855_b("Buku Koleksi"), BtnStyle.Cream, 30, Type1472_V.Kind.List, delegate
				{
					Method14116_C();
					new Type1866_m().Method14110_B();
				}), forceReadableName: false, InternalMode.Disabled);
			}
		}
		P_0.AddChild(Type1419_p.Method14081_a(), forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(Type1613_A.Method15103_A(Type870_c.Method6855_b("Simpan & ke Menu Utama"), BtnStyle.Cream, 30, Type1472_V.Kind.Home, Method14785_b), forceReadableName: false, InternalMode.Disabled);
		if (!Type976_p.IsMobile)
		{
			P_0.AddChild(Type1613_A.Method15103_A(Type870_c.Method6855_b("Keluar dari Game"), BtnStyle.Dark, 30, Type1472_V.Kind.Door, Method14786_C, Type1419_p.field13943_E), forceReadableName: false, InternalMode.Disabled);
		}
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(8);
		hBoxContainer.Alignment = BoxContainer.AlignmentMode.Center;
		hBoxContainer.AddChild(new Type1472_V
		{
			field14189_A = Type1472_V.Kind.Check,
			field14190_A = Type1419_p.field13946_f,
			field14191_A = 18f,
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		}, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Permainan tersimpan otomatis sepanjang hari"), 21, Type1419_p.field13940_c, false, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(Type1419_p.Method14079_A(hBoxContainer, 0, 4, 0, 0), forceReadableName: false, InternalMode.Disabled);
	}

	private static Control Method14783_a()
	{
		PanelContainer panelContainer = Type1419_p.Method14082_A(new Color(Type1419_p.field13937_B, 0.75f), 12, 12);
		Type1559_c type1559_c = default(Type1559_c);
		type1559_c.field14604_A = Type1419_p.Method14077_A(10);
		panelContainer.AddChild(type1559_c.field14604_A, forceReadableName: false, InternalMode.Disabled);
		Type867_b state = Type841_x.State;
		if (state == null)
		{
			Method14797_A(Type1472_V.Kind.Info, Type1419_p.field13940_c, "Sosy's Workbench", 1f, ref type1559_c);
			return panelContainer;
		}
		Method14797_A(Type1472_V.Kind.Calendar, Type1419_p.field13940_c, Type870_c.Method6859_A("Hari {0} · {1}", state.Day, Type870_c.Method6855_b(Type1207_C.Method11551_A(state.Day))), 1.25f, ref type1559_c);
		type1559_c.field14604_A.AddChild(Type1613_A.Method15104_A(), forceReadableName: false, InternalMode.Disabled);
		Method14797_A(Type1472_V.Kind.Clock, Type1419_p.field13940_c, Type1077_y.Method10143_A(state.Minute), 0.75f, ref type1559_c);
		type1559_c.field14604_A.AddChild(Type1613_A.Method15104_A(), forceReadableName: false, InternalMode.Disabled);
		Method14797_A(Type1472_V.Kind.Coin, Type1419_p.field13939_C, Type1077_y.Method10139_A(state.Money), 1.2f, ref type1559_c);
		return panelContainer;
	}

	private static string Method14784_B()
	{
		if (Type841_x.State != null)
		{
			Type1218_G sim = Type841_x.Sim;
			if (sim != null && sim.DayActive)
			{
				string text = Type870_c.Method6859_A("Permainan disimpan di jam {0}. Pelanggan yang sedang di toko pulang dulu; yang menunggu servisannya datang lagi nanti.", Type1077_y.Method10143_A(Type841_x.State.Minute));
				if (Type841_x.Sim.PlayerTicket != null)
				{
					text += Type870_c.Method6855_b(" Servisan di meja kerja kembali ke rak antrian; langkah yang sudah selesai tidak hilang.");
				}
				return text;
			}
		}
		return Type870_c.Method6855_b("Kemajuanmu disimpan. Kamu bisa melanjutkannya kapan saja dari menu utama.");
	}

	private void Method14785_b()
	{
		new Type1534_a(Type870_c.Method6855_b("KE MENU UTAMA?"), Method14784_B(), Type870_c.Method6855_b("Ya, ke Menu"), delegate
		{
			if (!Type841_x.Root.Transitioning)
			{
				Method14787_c();
				Type841_x.Root.Method6496_I();
			}
		}, Type870_c.Method6855_b("Batal"), false, Type1472_V.Kind.Home).Method14110_B();
	}

	private void Method14786_C()
	{
		new Type1534_a(Type870_c.Method6855_b("KELUAR DARI GAME?"), Method14784_B(), Type870_c.Method6855_b("Keluar"), delegate
		{
			Method14787_c();
			Type841_x.Root.Method6500_J();
			Type841_x.Root.Method6501_j();
		}, Type870_c.Method6855_b("Batal"), true, Type1472_V.Kind.Door).Method14110_B();
	}

	private void Method14787_c()
	{
		if (!field14588_A)
		{
			field14588_A = true;
			field13974_a = false;
			Control control = new Control
			{
				Name = "InputBlock",
				MouseFilter = MouseFilterEnum.Stop
			};
			Type1419_p.Method14083_A(control);
			AddChild(control, forceReadableName: false, InternalMode.Disabled);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(8)
		{
			new MethodInfo(Type1554_A.field14590_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1554_A.field14591_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1554_A.field14592_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null),
			new MethodInfo(Type1554_A.field14593_b, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal | MethodFlags.Static, null, null),
			new MethodInfo(Type1554_A.field14594_C, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, null, null),
			new MethodInfo(Type1554_A.field14595_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1554_A.field14596_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1554_A.field14597_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1554_A.field14590_A && P_1.Count == 0)
		{
			_EnterTree();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1554_A.field14591_a && P_1.Count == 0)
		{
			_ExitTree();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1554_A.field14592_B && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1554_A.field14593_b && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method14783_a());
			return true;
		}
		if (method == Type1554_A.field14594_C && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method14784_B());
			return true;
		}
		if (method == Type1554_A.field14595_c && P_1.Count == 0)
		{
			Method14785_b();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1554_A.field14596_D && P_1.Count == 0)
		{
			Method14786_C();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1554_A.field14597_d && P_1.Count == 0)
		{
			Method14787_c();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method14790_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1554_A.field14593_b && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method14783_a());
			return true;
		}
		if (method == Type1554_A.field14594_C && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method14784_B());
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1554_A.field14590_A)
		{
			return true;
		}
		if (method == Type1554_A.field14591_a)
		{
			return true;
		}
		if (method == Type1554_A.field14592_B)
		{
			return true;
		}
		if (method == Type1554_A.field14593_b)
		{
			return true;
		}
		if (method == Type1554_A.field14594_C)
		{
			return true;
		}
		if (method == Type1554_A.field14595_c)
		{
			return true;
		}
		if (method == Type1554_A.field14596_D)
		{
			return true;
		}
		if (method == Type1554_A.field14597_d)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1555_a.field14598_A)
		{
			field14588_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1555_a.field14598_A)
		{
			value = VariantUtils.CreateFrom(in field14588_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, Type1555_a.field14598_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1555_a.field14598_A, Variant.From(in field14588_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1555_a.field14598_A, out var value))
		{
			field14588_A = value.As<bool>();
		}
	}

	[CompilerGenerated]
	private static void Method14797_A(Type1472_V.Kind P_0, Color P_1, string P_2, float P_3, ref Type1559_c P_4)
	{
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(8);
		hBoxContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		hBoxContainer.SizeFlagsStretchRatio = P_3;
		hBoxContainer.Alignment = BoxContainer.AlignmentMode.Center;
		hBoxContainer.AddChild(new Type1472_V
		{
			field14189_A = P_0,
			field14190_A = P_1,
			field14191_A = 26f,
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		}, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(Type1419_p.Method14071_A(P_2, 25, Type1419_p.field13939_C, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		P_4.field14604_A.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
	}

	[CompilerGenerated]
	private void Method14798_D()
	{
		if (!Type841_x.Root.Transitioning)
		{
			Method14787_c();
			Type841_x.Root.Method6496_I();
		}
	}

	[CompilerGenerated]
	private void Method14799_d()
	{
		Method14787_c();
		Type841_x.Root.Method6500_J();
		Type841_x.Root.Method6501_j();
	}
}
