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

namespace Recovered_R;

[ScriptPath("res://src/UI/Shop/CashBookDialog.cs")]
public class CashBookDialog : Type2110_U
{
	public class Type1695_A : Type2111_A
	{
		public static readonly StringName field15153_A = "Build";

		public static readonly StringName field15154_a = "ShowDay";

		public static readonly StringName field15155_B = "Fill";

		public static readonly StringName field15156_b = "Line";

		public static readonly StringName field15157_C = "Tile";
	}

	public class Type1696_a : Type2112_a
	{
		public static readonly StringName field15158_A = "_wantDay";

		public static readonly StringName field15159_a = "_index";

		public static readonly StringName field15160_B = "_content";
	}

	public class Type1697_B : Type2113_B
	{
	}

	private readonly int field15147_A;

	private List<Type866_B> field15148_A = new List<Type866_B>();

	private int field15149_a;

	private VBoxContainer field15150_A;

	public readonly List<Control> field15151_A = new List<Control>();

	private const float field15152_A = 400f;

	public Type866_B Shown
	{
		get
		{
			if (field15149_a < 0 || field15149_a >= field15148_A.Count)
			{
				return null;
			}
			return field15148_A[field15149_a];
		}
	}

	public CashBookDialog(int P_0 = 0)
	{
		field15147_A = P_0;
		field13976_A = 1000f;
		field13975_B = true;
		field13979_A = "paper_rustle";
		base.ZIndex = 2;
	}

	protected override void Virtual_A(VBoxContainer P_0)
	{
		P_0.AddThemeConstantOverride("separation", 12);
		field15148_A = Type841_x.Sim?.Method12138_aR() ?? new List<Type866_B>();
		field15149_a = field15148_A.Count - 1;
		for (int i = 0; i < field15148_A.Count; i++)
		{
			if (field15148_A[i].Day == field15147_A)
			{
				field15149_a = i;
			}
		}
		field15150_A = Type1419_p.Method14078_a(12);
		P_0.AddChild(field15150_A, forceReadableName: false, InternalMode.Disabled);
		Method15576_a();
	}

	private void Method15575_A(int P_0)
	{
		if (P_0 != field15149_a && P_0 >= 0 && P_0 < field15148_A.Count && !base.IsClosing)
		{
			field15149_a = P_0;
			Method15576_a();
		}
	}

	private void Method15576_a()
	{
		foreach (Node child in field15150_A.GetChildren())
		{
			field15150_A.RemoveChild(child);
			child.QueueFree();
		}
		field15151_A.Clear();
		Type866_B shown = Shown;
		Type867_b state = Type841_x.State;
		bool flag = shown != null && state != null && shown.Day == state.Day && (Type841_x.Sim?.DayActive ?? false);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(14);
		hBoxContainer.AddChild(new Type2063_s
		{
			field17311_A = Type1472_V.Kind.Coin,
			field17310_A = 58f
		}, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(0);
		vBoxContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		vBoxContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		vBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("BUKU KAS"), 38, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		string text = ((shown == null) ? Type870_c.Method6855_b("Catatan uang masuk dan keluar") : (Type870_c.Method6859_A("Hari {0}  ·  {1}", shown.Day, Type870_c.Method6855_b(Type1207_C.Method11551_A(shown.Day))) + (flag ? ("  ·  " + Type870_c.Method6855_b("hari ini, sampai sekarang")) : "")));
		vBoxContainer.AddChild(Type1419_p.Method14071_A(text, 22, Type1419_p.field13940_c, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		if (field15148_A.Count > 1)
		{
			for (int i = 0; i < field15148_A.Count; i++)
			{
				int field15161_A = i;
				Type1446_h type1446_h = Type1419_p.Method14075_A(Type870_c.Method6859_A("Hari {0}", field15148_A[i].Day), (i == field15149_a) ? BtnStyle.Yellow : BtnStyle.Cream, 20, delegate
				{
					Method15575_A(field15161_A);
				});
				type1446_h.Name = "Day" + field15148_A[i].Day;
				type1446_h.SizeFlagsVertical = SizeFlags.ShrinkCenter;
				hBoxContainer.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
			}
		}
		Type2122_x type2122_x = new Type2122_x();
		type2122_x.A(base.Method14116_C);
		hBoxContainer.AddChild(type2122_x, forceReadableName: false, InternalMode.Disabled);
		field15150_A.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		if (shown?.Cash == null)
		{
			Label label = Type1419_p.Method14073_A(Type870_c.Method6855_b("Belum ada catatan kas. Buku Kas mulai mencatat sejak versi ini: uang masuk dan keluar berikutnya akan muncul di sini."), 24, Type1419_p.field13940_c);
			label.CustomMinimumSize = new Vector2(880f, 0f);
			field15150_A.AddChild(label, forceReadableName: false, InternalMode.Disabled);
			return;
		}
		long num = 0L;
		long num2 = 0L;
		foreach (Type1327_B item in shown.Cash)
		{
			if (item.Prop2628_D > 0)
			{
				num += item.Prop2628_D;
			}
			else
			{
				num2 -= item.Prop2628_D;
			}
		}
		long num3 = shown.CashStart + num - num2;
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(10);
		hBoxContainer2.AddChild(Method15578_A("Start", (shown.CashSince > 0f) ? Type870_c.Method6859_A("Kas jam {0}", Type1077_y.Method10143_A(shown.CashSince)) : Type870_c.Method6855_b("Kas awal hari"), Type1077_y.Method10139_A(shown.CashStart), Type1419_p.field13939_C), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer2.AddChild(Method15578_A("In", Type870_c.Method6855_b("Uang masuk"), Type1077_y.Method10139_A(num), Type1419_p.field13946_f), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer2.AddChild(Method15578_A("Out", Type870_c.Method6855_b("Uang keluar"), Type1077_y.Method10139_A(-num2), (num2 > 0) ? Type1419_p.field13948_g : Type1419_p.field13940_c), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer2.AddChild(Method15578_A("End", flag ? Type870_c.Method6855_b("Kas sekarang") : Type870_c.Method6855_b("Kas akhir hari"), Type1077_y.Method10139_A(num3), (num3 < 0) ? Type1419_p.field13948_g : Type1419_p.field13939_C), forceReadableName: false, InternalMode.Disabled);
		field15150_A.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		if (shown.CashSince > 0f)
		{
			Label label2 = Type1419_p.Method14073_A(Type870_c.Method6859_A("Hari ini dilanjutkan dari simpanan versi lama: yang tercatat hanya sejak jam {0}.", Type1077_y.Method10143_A(shown.CashSince)), 20, Type1419_p.field13940_c);
			label2.CustomMinimumSize = new Vector2(880f, 0f);
			field15150_A.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
		}
		HBoxContainer hBoxContainer3 = Method15577_A(Type870_c.Method6855_b("Jam"), Type870_c.Method6855_b("Keterangan"), Type870_c.Method6855_b("Jumlah"), Type870_c.Method6855_b("Sisa kas"), 19, Type1419_p.field13940_c, Type1419_p.field13940_c, true);
		field15150_A.AddChild(Type1419_p.Method14079_A(hBoxContainer3, 10, 0, 22, 0), forceReadableName: false, InternalMode.Disabled);
		field15150_A.AddChild(Type2049_R.Method17872_A(6f), forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer2 = Type1419_p.Method14078_a(2);
		vBoxContainer2.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		long[] array = new long[shown.Cash.Count];
		long num4 = shown.CashStart;
		for (int num5 = 0; num5 < shown.Cash.Count; num5++)
		{
			num4 = (array[num5] = num4 + shown.Cash[num5].Prop2628_D);
		}
		for (int num6 = shown.Cash.Count - 1; num6 >= 0; num6--)
		{
			Type1327_B type1327_B = shown.Cash[num6];
			HBoxContainer node = Method15577_A(Type1077_y.Method10143_A(type1327_B.Prop2627_M), string.IsNullOrEmpty(type1327_B.Prop2629_R) ? Type870_c.Method6855_b("Lain-lain") : type1327_B.Prop2629_R, Type1077_y.Method10142_b(type1327_B.Prop2628_D), Type1077_y.Method10139_A(array[num6]), 22, (type1327_B.Prop2628_D > 0) ? Type1419_p.field13946_f : Type1419_p.field13948_g, (array[num6] < 0) ? Type1419_p.field13948_g : Type1419_p.field13940_c, false);
			PanelContainer panelContainer = new PanelContainer
			{
				Name = "Row" + num6
			};
			StyleBoxFlat styleBoxFlat = Type1419_p.Method14062_A(new Color(0f, 0f, 0f, ((shown.Cash.Count - 1 - num6) % 2 == 0) ? 0.05f : 0f), 8);
			styleBoxFlat.ContentMarginLeft = 10f;
			styleBoxFlat.ContentMarginRight = 10f;
			styleBoxFlat.ContentMarginTop = 3f;
			styleBoxFlat.ContentMarginBottom = 5f;
			panelContainer.AddThemeStyleboxOverride("panel", styleBoxFlat);
			panelContainer.AddChild(node, forceReadableName: false, InternalMode.Disabled);
			vBoxContainer2.AddChild(panelContainer, forceReadableName: false, InternalMode.Disabled);
			field15151_A.Add(panelContainer);
		}
		if (shown.Cash.Count == 0)
		{
			vBoxContainer2.AddChild(Type1419_p.Method14071_A(flag ? Type870_c.Method6855_b("Belum ada uang masuk atau keluar hari ini.") : Type870_c.Method6855_b("Tidak ada uang masuk atau keluar di hari ini."), 22, Type1419_p.field13940_c, false, HorizontalAlignment.Center), forceReadableName: false, InternalMode.Disabled);
		}
		ScrollContainer scrollContainer = new ScrollContainer
		{
			Name = "List",
			CustomMinimumSize = new Vector2(0f, 400f),
			HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
			FollowFocus = false
		};
		scrollContainer.AddChild(Type1419_p.Method14079_A(vBoxContainer2, 0, 0, 12, 0), forceReadableName: false, InternalMode.Disabled);
		((Control)scrollContainer.GetChild(0)).SizeFlagsHorizontal = SizeFlags.ExpandFill;
		field15150_A.AddChild(Type1419_p.Method14084_A(scrollContainer), forceReadableName: false, InternalMode.Disabled);
	}

	private static HBoxContainer Method15577_A(string P_0, string P_1, string P_2, string P_3, int P_4, Color P_5, Color P_6, bool P_7)
	{
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(12);
		Label label = Type1419_p.Method14071_A(P_0, P_4, Type1419_p.field13940_c, true, HorizontalAlignment.Left);
		label.CustomMinimumSize = new Vector2(74f, 0f);
		hBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		Label label2 = Type1419_p.Method14071_A(P_1, P_4, P_7 ? Type1419_p.field13940_c : Type1419_p.field13939_C, P_7, HorizontalAlignment.Left);
		label2.Name = "What";
		label2.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		label2.ClipText = true;
		label2.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
		hBoxContainer.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
		Label label3 = Type1419_p.Method14071_A(P_2, P_4, P_5, true, HorizontalAlignment.Right);
		label3.Name = "Amount";
		label3.CustomMinimumSize = new Vector2(190f, 0f);
		hBoxContainer.AddChild(label3, forceReadableName: false, InternalMode.Disabled);
		Label label4 = Type1419_p.Method14071_A(P_3, P_4, P_6, P_7, HorizontalAlignment.Right);
		label4.Name = "Till";
		label4.CustomMinimumSize = new Vector2(190f, 0f);
		hBoxContainer.AddChild(label4, forceReadableName: false, InternalMode.Disabled);
		return hBoxContainer;
	}

	private static Control Method15578_A(string P_0, string P_1, string P_2, Color P_3)
	{
		PanelContainer obj = new PanelContainer
		{
			Name = P_0,
			SizeFlagsHorizontal = SizeFlags.ExpandFill
		};
		StyleBoxFlat styleBoxFlat = Type1419_p.Method14062_A(new Color(0f, 0f, 0f, 0.05f), 12);
		float contentMarginLeft = (styleBoxFlat.ContentMarginRight = 16f);
		styleBoxFlat.ContentMarginLeft = contentMarginLeft;
		styleBoxFlat.ContentMarginTop = 8f;
		styleBoxFlat.ContentMarginBottom = 10f;
		obj.AddThemeStyleboxOverride("panel", styleBoxFlat);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(0);
		vBoxContainer.AddChild(Type1419_p.Method14071_A(P_1, 19, Type1419_p.field13940_c, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		Label label = Type1419_p.Method14071_A(P_2, 28, P_3, false, HorizontalAlignment.Left, true);
		label.Name = "Value";
		vBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		obj.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		return obj;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(5)
		{
			new MethodInfo(Type1695_A.field15153_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null),
			new MethodInfo(Type1695_A.field15154_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1695_A.field15155_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1695_A.field15156_b, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("HBoxContainer"), exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "time", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "what", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "amount", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "till", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "size", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "amountColor", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "tillColor", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "header", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1695_A.field15157_C, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "name", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "caption", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "value", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "color", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1695_A.field15153_A && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1695_A.field15154_a && P_1.Count == 1)
		{
			Method15575_A(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1695_A.field15155_B && P_1.Count == 0)
		{
			Method15576_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1695_A.field15156_b && P_1.Count == 8)
		{
			P_2 = VariantUtils.CreateFrom<HBoxContainer>(Method15577_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]), VariantUtils.ConvertTo<string>(in P_1[2]), VariantUtils.ConvertTo<string>(in P_1[3]), VariantUtils.ConvertTo<int>(in P_1[4]), VariantUtils.ConvertTo<Color>(in P_1[5]), VariantUtils.ConvertTo<Color>(in P_1[6]), VariantUtils.ConvertTo<bool>(in P_1[7])));
			return true;
		}
		if (method == Type1695_A.field15157_C && P_1.Count == 4)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method15578_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]), VariantUtils.ConvertTo<string>(in P_1[2]), VariantUtils.ConvertTo<Color>(in P_1[3])));
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method15581_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1695_A.field15156_b && P_1.Count == 8)
		{
			P_2 = VariantUtils.CreateFrom<HBoxContainer>(Method15577_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]), VariantUtils.ConvertTo<string>(in P_1[2]), VariantUtils.ConvertTo<string>(in P_1[3]), VariantUtils.ConvertTo<int>(in P_1[4]), VariantUtils.ConvertTo<Color>(in P_1[5]), VariantUtils.ConvertTo<Color>(in P_1[6]), VariantUtils.ConvertTo<bool>(in P_1[7])));
			return true;
		}
		if (method == Type1695_A.field15157_C && P_1.Count == 4)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method15578_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]), VariantUtils.ConvertTo<string>(in P_1[2]), VariantUtils.ConvertTo<Color>(in P_1[3])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1695_A.field15153_A)
		{
			return true;
		}
		if (method == Type1695_A.field15154_a)
		{
			return true;
		}
		if (method == Type1695_A.field15155_B)
		{
			return true;
		}
		if (method == Type1695_A.field15156_b)
		{
			return true;
		}
		if (method == Type1695_A.field15157_C)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1696_a.field15159_a)
		{
			field15149_a = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type1696_a.field15160_B)
		{
			field15150_A = VariantUtils.ConvertTo<VBoxContainer>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1696_a.field15158_A)
		{
			value = VariantUtils.CreateFrom(in field15147_A);
			return true;
		}
		if (name == Type1696_a.field15159_a)
		{
			value = VariantUtils.CreateFrom(in field15149_a);
			return true;
		}
		if (name == Type1696_a.field15160_B)
		{
			value = VariantUtils.CreateFrom(in field15150_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, Type1696_a.field15158_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1696_a.field15159_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1696_a.field15160_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1696_a.field15159_a, Variant.From(in field15149_a));
		P_0.AddProperty(Type1696_a.field15160_B, Variant.From(in field15150_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1696_a.field15159_a, out var value))
		{
			field15149_a = value.As<int>();
		}
		if (P_0.TryGetProperty(Type1696_a.field15160_B, out var value2))
		{
			field15150_A = value2.As<VBoxContainer>();
		}
	}
}
