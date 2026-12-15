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
using Recovered_b;
using Recovered_c;
using Recovered_k;
using ServisJaya;

namespace Recovered_N;

public class Type2174_G : Type2088_v
{
	public class Type2175_A : Type2089_A
	{
		public static readonly StringName field17745_A = "_Ready";

		public static readonly StringName field17746_a = "Picture";

		public static readonly StringName field17747_B = "RightColumn";

		public static readonly StringName field17748_b = "Note";

		public static readonly StringName field17749_C = "OwnedMark";

		public static readonly StringName field17750_c = "BuildUpgrade";

		public static readonly StringName field17751_D = "BuildTool";
	}

	public class Type2176_a : Type2090_a
	{
		public static readonly StringName field17752_A = "EffectText";
	}

	public class Type2177_B : Type2091_B
	{
	}

	public const float field17741_A = 152f;

	private Type1095_e field17742_A;

	private Type1093_E field17743_A;

	[CompilerGenerated]
	private string field17744_A;

	public Type1093_E Tool => field17743_A;

	public string EffectText
	{
		[CompilerGenerated]
		get
		{
			return field17744_A;
		}
		[CompilerGenerated]
		private set
		{
			field17744_A = value;
		}
	}

	private Type2174_G()
	{
		field17398_A = 14;
		field17399_a = 12;
		field17400_B = 10;
		field17401_b = 5;
		field17396_A = Type1419_p.field13936_a;
	}

	public static Type2174_G Method18463_A(Type1095_e P_0)
	{
		return new Type2174_G
		{
			field17742_A = P_0
		};
	}

	public static Type2174_G Method18464_A(Type1093_E P_0)
	{
		return new Type2174_G
		{
			field17743_A = P_0
		};
	}

	public override void _Ready()
	{
		base._Ready();
		base.CustomMinimumSize = new Vector2(610f, 152f);
		base.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(14);
		AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		if (field17742_A != null)
		{
			Method18471_A(hBoxContainer);
		}
		else if (field17743_A != null)
		{
			Method18472_a(hBoxContainer);
		}
	}

	private static Control Method18466_A(string P_0, Type1472_V.Kind P_1, bool P_2)
	{
		PanelContainer panelContainer = new PanelContainer
		{
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		};
		StyleBoxFlat styleBoxFlat = Type1419_p.Method14062_A(new Color(0f, 0f, 0f, 0.06f));
		styleBoxFlat.SetContentMarginAll(4f);
		panelContainer.AddThemeStyleboxOverride("panel", styleBoxFlat);
		if (Type2049_R.Method17842_A(P_0))
		{
			TextureRect textureRect = Type1419_p.Method14076_A(P_0, 104f);
			textureRect.TextureFilter = TextureFilterEnum.LinearWithMipmaps;
			if (P_2)
			{
				textureRect.Modulate = new Color(1f, 1f, 1f, 0.55f);
			}
			panelContainer.AddChild(textureRect, forceReadableName: false, InternalMode.Disabled);
		}
		else
		{
			panelContainer.AddChild(new Type2063_s
			{
				field17311_A = P_1,
				field17310_A = 96f,
				field17316_A = P_2,
				CustomMinimumSize = new Vector2(104f, 104f)
			}, forceReadableName: false, InternalMode.Disabled);
		}
		return panelContainer;
	}

	private static VBoxContainer Method18467_A()
	{
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(6);
		vBoxContainer.CustomMinimumSize = new Vector2(178f, 0f);
		vBoxContainer.Alignment = BoxContainer.AlignmentMode.Center;
		return vBoxContainer;
	}

	internal static Type1446_h Method18468_A(string P_0, Action P_1)
	{
		Type1446_h field17753_A = Type1419_p.Method14075_A(P_0, BtnStyle.Yellow, 24, P_1);
		field17753_A.field14069_A = "";
		field17753_A.Ready += delegate
		{
			string[] array = new string[4] { "normal", "hover", "pressed", "disabled" };
			foreach (string text in array)
			{
				if (field17753_A.GetThemeStylebox(text) is StyleBoxFlat styleBoxFlat)
				{
					bool flag = text == "pressed";
					float contentMarginLeft = (styleBoxFlat.ContentMarginRight = 14f);
					styleBoxFlat.ContentMarginLeft = contentMarginLeft;
					styleBoxFlat.ContentMarginTop = (flag ? 10 : 7);
					styleBoxFlat.ContentMarginBottom = (flag ? 8 : 11);
					styleBoxFlat.BorderWidthBottom = (flag ? 2 : 5);
					styleBoxFlat.BorderWidthTop = (flag ? 3 : 0);
				}
			}
		};
		return field17753_A;
	}

	internal static Control Method18469_A(Type1472_V.Kind P_0, string P_1, Color P_2)
	{
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(6);
		hBoxContainer.Alignment = BoxContainer.AlignmentMode.Center;
		hBoxContainer.AddChild(new Type1472_V
		{
			field14189_A = P_0,
			field14190_A = P_2,
			field14191_A = 18f,
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		}, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(Type1419_p.Method14071_A(P_1, 19, P_2, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		return hBoxContainer;
	}

	internal static Control Method18470_A(string P_0)
	{
		PanelContainer panelContainer = Type2049_R.Method17855_A(P_0, Type1419_p.field13946_f, Type1419_p.field13955_K, 20, Type1472_V.Kind.Check, true);
		panelContainer.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
		return panelContainer;
	}

	private void Method18471_A(HBoxContainer P_0)
	{
		Type867_b state = Type841_x.State;
		Type1218_G sim = Type841_x.Sim;
		Type1095_e field17754_A = field17742_A;
		bool flag = sim.Method12350_aK(field17754_A.Id);
		string text;
		bool flag2 = sim.Method12247_A(field17754_A, out text);
		bool flag3 = !flag && (state.Level < field17754_A.UnlockLevel || sim.Method12351_C(field17754_A));
		long num = sim.Method12362_c(field17754_A);
		bool flag4 = flag && field17754_A.Group != null && sim.Method11932_p(field17754_A.Group) != field17754_A.Id;
		if (flag && !flag4)
		{
			field17396_A = new Color("#EEF3D9");
		}
		P_0.AddChild(Method18466_A(field17754_A.Icon, Type2049_R.Method17850_A(field17754_A), flag3), forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(4);
		vBoxContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		vBoxContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		Label label = Type1419_p.Method14071_A(Type870_c.Method6855_b(field17754_A.Name), 26, flag3 ? Type1419_p.field13940_c : Type1419_p.field13939_C, true, HorizontalAlignment.Left);
		label.ClipText = true;
		vBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		Label label2 = Type1419_p.Method14073_A(Type870_c.Method6855_b(field17754_A.Desc ?? ""), 20, Type1419_p.field13940_c);
		label2.MaxLinesVisible = 2;
		label2.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
		label2.CustomMinimumSize = new Vector2(220f, 0f);
		vBoxContainer.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
		if (field17754_A.DailyCost > 0)
		{
			vBoxContainer.AddChild(Type2049_R.Method17855_A((field17754_A.Category == UpgradeCategory.Staf) ? Type870_c.Method6859_A("Gaji {0} / hari", Type1077_y.Method10139_A(field17754_A.DailyCost)) : Type870_c.Method6859_A("Biaya {0} / hari", Type1077_y.Method10139_A(field17754_A.DailyCost)), Type1419_p.field13950_h.Darkened(0.08f), Type1419_p.field13955_K, 16, Type1472_V.Kind.Calendar), forceReadableName: false, InternalMode.Disabled);
		}
		P_0.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer2 = Method18467_A();
		P_0.AddChild(vBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		if (flag)
		{
			if (flag4)
			{
				vBoxContainer2.AddChild(Method18469_A(Type1472_V.Kind.Check, Type870_c.Method6855_b("Dimiliki"), Type1419_p.field13946_f), forceReadableName: false, InternalMode.Disabled);
				vBoxContainer2.AddChild(Method18468_A(Type870_c.Method6861_a("kamar", "Pasang"), delegate
				{
					Type841_x.Sim?.Method11933_Q(field17754_A.Id);
				}), forceReadableName: false, InternalMode.Disabled);
			}
			else if (field17754_A.Id == "lantai2" && sim.LoftBuilding)
			{
				vBoxContainer2.AddChild(Method18470_A(Type870_c.Method6855_b("DIBANGUN")), forceReadableName: false, InternalMode.Disabled);
				vBoxContainer2.AddChild(Method18469_A(Type1472_V.Kind.Calendar, Type870_c.Method6859_A("{0} hari lagi", sim.LoftDaysLeft), Type1419_p.field13940_c), forceReadableName: false, InternalMode.Disabled);
			}
			else
			{
				vBoxContainer2.AddChild(Method18470_A((field17754_A.Group != null) ? Type870_c.Method6861_a("kamar", "TERPASANG") : Type870_c.Method6855_b("DIMILIKI")), forceReadableName: false, InternalMode.Disabled);
			}
			return;
		}
		bool flag5 = !flag2 && state.Money < num && (text == null || text == Type870_c.Method6855_b("Uang tidak cukup"));
		vBoxContainer2.AddChild(Type1419_p.Method14071_A(Type1077_y.Method10139_A(num), 28, (flag2 || flag3 || !flag5) ? Type1419_p.field13939_C : Type1419_p.field13948_g, false, HorizontalAlignment.Center, true), forceReadableName: false, InternalMode.Disabled);
		if (flag3)
		{
			vBoxContainer2.AddChild(Method18469_A(Type1472_V.Kind.Lock, text ?? Type870_c.Method6859_A("Butuh Level {0}", field17754_A.UnlockLevel), Type1419_p.field13940_c), forceReadableName: false, InternalMode.Disabled);
			base.Modulate = new Color(1f, 1f, 1f, 0.82f);
			return;
		}
		Type1446_h type1446_h = Method18468_A((field17754_A.Category == UpgradeCategory.Staf) ? Type870_c.Method6855_b("Rekrut") : Type870_c.Method6855_b("Beli"), delegate
		{
			Type841_x.Sim?.Method12248_aG(field17754_A.Id);
		});
		type1446_h.Disabled = !flag2;
		vBoxContainer2.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
		if (!flag2)
		{
			vBoxContainer2.AddChild(Method18469_A(flag5 ? Type1472_V.Kind.Coin : Type1472_V.Kind.Lock, text ?? Type870_c.Method6855_b("Uang tidak cukup"), Type1419_p.field13948_g), forceReadableName: false, InternalMode.Disabled);
		}
	}

	private void Method18472_a(HBoxContainer P_0)
	{
		Type867_b state = Type841_x.State;
		Type1218_G sim = Type841_x.Sim;
		Type1093_E field17755_A = field17743_A;
		bool flag = sim.Method12177_ad(field17755_A.Id);
		int num = (flag ? sim.Method12176_aD(field17755_A.Id) : 0);
		Type1092_d type1092_d = field17755_A.Levels[Mathf.Clamp(num, 1, field17755_A.Levels.Length) - 1];
		Type1092_d type1092_d2 = sim.Method12249_ag(field17755_A.Id);
		P_0.AddChild(Method18466_A(field17755_A.Icon, Type1472_V.Kind.Wrench, false), forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(3);
		vBoxContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		vBoxContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(10);
		hBoxContainer.AddChild(Type2049_R.Method17864_A(Type870_c.Method6855_b(field17755_A.Name), 17, Type1419_p.field13941_D), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(new Type2079_u
		{
			field17367_A = field17755_A.Levels.Length,
			field17368_a = num,
			field17369_A = 16f,
			field17372_A = Type1472_V.Kind.Star,
			field17370_A = Type1419_p.field13944_e
		}, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		Label label = Type1419_p.Method14071_A(flag ? Type870_c.Method6855_b(type1092_d.Name) : Type870_c.Method6855_b("Belum punya"), 26, flag ? Type1419_p.field13939_C : Type1419_p.field13941_D, true, HorizontalAlignment.Left);
		label.ClipText = true;
		vBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		if (type1092_d2 != null)
		{
			HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(6);
			hBoxContainer2.AddChild(new Type1472_V
			{
				field14189_A = Type1472_V.Kind.ArrowRight,
				field14190_A = Type1419_p.field13946_f,
				field14191_A = 16f,
				SizeFlagsVertical = SizeFlags.ShrinkCenter
			}, forceReadableName: false, InternalMode.Disabled);
			Label label2 = Type1419_p.Method14071_A(Type870_c.Method6855_b(type1092_d2.Name), 21, Type1419_p.field13946_f, true, HorizontalAlignment.Left);
			label2.ClipText = true;
			label2.SizeFlagsHorizontal = SizeFlags.ExpandFill;
			hBoxContainer2.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
			vBoxContainer.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
			List<string> list = (flag ? Type762_q.Method5828_A(sim, field17755_A.Id, num, num + 1) : null);
			Label label3 = Type1419_p.Method14073_A((list != null) ? (string.Join(". ", list) + ".") : Type870_c.Method6855_b(type1092_d2.Desc ?? ""), 19, (list != null) ? Type1419_p.field13939_C : Type1419_p.field13940_c);
			EffectText = ((list != null) ? label3.Text : null);
			label3.MaxLinesVisible = 2;
			label3.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
			label3.CustomMinimumSize = new Vector2(220f, 0f);
			vBoxContainer.AddChild(label3, forceReadableName: false, InternalMode.Disabled);
		}
		else
		{
			Label label4 = Type1419_p.Method14073_A(Type870_c.Method6855_b(type1092_d.Desc ?? ""), 20, Type1419_p.field13940_c);
			label4.MaxLinesVisible = 2;
			label4.CustomMinimumSize = new Vector2(220f, 0f);
			vBoxContainer.AddChild(label4, forceReadableName: false, InternalMode.Disabled);
		}
		P_0.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer2 = Method18467_A();
		P_0.AddChild(vBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		if (type1092_d2 == null)
		{
			if (field17755_A.Levels.Length > 1)
			{
				field17396_A = new Color("#EEF3D9");
				vBoxContainer2.AddChild(Method18470_A(Type870_c.Method6855_b("MAKSIMAL")), forceReadableName: false, InternalMode.Disabled);
			}
			else
			{
				vBoxContainer2.AddChild(Method18469_A(Type1472_V.Kind.Check, Type870_c.Method6855_b("Alat standar"), Type1419_p.field13940_c), forceReadableName: false, InternalMode.Disabled);
			}
			return;
		}
		long num2 = sim.Method12363_A(type1092_d2);
		bool flag2 = state.Money >= num2;
		vBoxContainer2.AddChild(Type1419_p.Method14071_A(Type1077_y.Method10139_A(num2), 28, flag2 ? Type1419_p.field13939_C : Type1419_p.field13948_g, false, HorizontalAlignment.Center, true), forceReadableName: false, InternalMode.Disabled);
		Type1446_h type1446_h = Method18468_A(flag ? Type870_c.Method6855_b("Upgrade") : Type870_c.Method6855_b("Beli"), delegate
		{
			Type841_x.Sim?.Method12250_aH(field17755_A.Id);
		});
		type1446_h.Disabled = !flag2;
		vBoxContainer2.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
		if (!flag2)
		{
			vBoxContainer2.AddChild(Method18469_A(Type1472_V.Kind.Coin, Type870_c.Method6855_b("Uang tidak cukup"), Type1419_p.field13948_g), forceReadableName: false, InternalMode.Disabled);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(7)
		{
			new MethodInfo(Type2175_A.field17745_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2175_A.field17746_a, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "iconPath", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "glyph", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "dim", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2175_A.field17747_B, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false), MethodFlags.Normal | MethodFlags.Static, null, null),
			new MethodInfo(Type2175_A.field17748_b, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "icon", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "color", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2175_A.field17749_C, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2175_A.field17750_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "row", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("HBoxContainer"), exported: false)
			}, null),
			new MethodInfo(Type2175_A.field17751_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "row", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("HBoxContainer"), exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type2175_A.field17745_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2175_A.field17746_a && P_1.Count == 3)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method18466_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<Type1472_V.Kind>(in P_1[1]), VariantUtils.ConvertTo<bool>(in P_1[2])));
			return true;
		}
		if (method == Type2175_A.field17747_B && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<VBoxContainer>(Method18467_A());
			return true;
		}
		if (method == Type2175_A.field17748_b && P_1.Count == 3)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method18469_A(VariantUtils.ConvertTo<Type1472_V.Kind>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]), VariantUtils.ConvertTo<Color>(in P_1[2])));
			return true;
		}
		if (method == Type2175_A.field17749_C && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method18470_A(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		if (method == Type2175_A.field17750_c && P_1.Count == 1)
		{
			Method18471_A(VariantUtils.ConvertTo<HBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2175_A.field17751_D && P_1.Count == 1)
		{
			Method18472_a(VariantUtils.ConvertTo<HBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method18475_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type2175_A.field17746_a && P_1.Count == 3)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method18466_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<Type1472_V.Kind>(in P_1[1]), VariantUtils.ConvertTo<bool>(in P_1[2])));
			return true;
		}
		if (method == Type2175_A.field17747_B && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<VBoxContainer>(Method18467_A());
			return true;
		}
		if (method == Type2175_A.field17748_b && P_1.Count == 3)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method18469_A(VariantUtils.ConvertTo<Type1472_V.Kind>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]), VariantUtils.ConvertTo<Color>(in P_1[2])));
			return true;
		}
		if (method == Type2175_A.field17749_C && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method18470_A(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type2175_A.field17745_A)
		{
			return true;
		}
		if (method == Type2175_A.field17746_a)
		{
			return true;
		}
		if (method == Type2175_A.field17747_B)
		{
			return true;
		}
		if (method == Type2175_A.field17748_b)
		{
			return true;
		}
		if (method == Type2175_A.field17749_C)
		{
			return true;
		}
		if (method == Type2175_A.field17750_c)
		{
			return true;
		}
		if (method == Type2175_A.field17751_D)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type2176_a.field17752_A)
		{
			EffectText = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type2176_a.field17752_A)
		{
			value = VariantUtils.CreateFrom<string>(EffectText);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.String, Type2176_a.field17752_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type2176_a.field17752_A, Variant.From<string>(EffectText));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type2176_a.field17752_A, out var value))
		{
			EffectText = value.As<string>();
		}
	}
}
