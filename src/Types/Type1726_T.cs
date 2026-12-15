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
using Recovered_b;
using Recovered_c;
using Recovered_k;
using Recovered_m;
using ServisJaya;

namespace Recovered_R;

public class Type1726_T : Type2110_U
{
	public class Type1727_A : Type2111_A
	{
		public static readonly StringName field15288_A = "_Ready";

		public static readonly StringName field15289_a = "Build";

		public static readonly StringName field15290_B = "UnlockCard";

		public static readonly StringName field15291_b = "_UnhandledKeyInput";
	}

	public class Type1728_a : Type2112_a
	{
		public static readonly StringName field15292_A = "_level";
	}

	public class Type1729_B : Type2113_B
	{
	}

	private readonly int field15287_A;

	public Type1726_T(int P_0)
	{
		field15287_A = P_0;
		field13976_A = 1040f;
		field13979_A = "ui_open";
	}

	public override void _Ready()
	{
		base._Ready();
		Type2131_Z node = new Type2131_Z
		{
			field17564_A = new Vector2(GetViewportRect().Size.X * 0.5f, GetViewportRect().Size.Y * 0.42f),
			field17563_A = 90
		};
		AddChild(node, forceReadableName: false, InternalMode.Disabled);
		Type841_x.Audio?.Method561_A("star_gain", -8f, 0.9f);
	}

	protected override void Virtual_A(VBoxContainer P_0)
	{
		P_0.AddThemeConstantOverride("separation", 8);
		Type1097_f type1097_f = Type1082_a.Method10213_A(field15287_A);
		CenterContainer centerContainer = new CenterContainer
		{
			MouseFilter = MouseFilterEnum.Ignore
		};
		Type1753_f type1753_f = new Type1753_f
		{
			field15368_A = 132f,
			Level = field15287_A
		};
		centerContainer.AddChild(type1753_f, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(centerContainer, forceReadableName: false, InternalMode.Disabled);
		Type1419_p.Method14085_A(type1753_f, 0.12f, 0.3f, 0.5f);
		PanelContainer panelContainer = new PanelContainer
		{
			SizeFlagsHorizontal = SizeFlags.ShrinkCenter,
			MouseFilter = MouseFilterEnum.Ignore
		};
		StyleBoxFlat styleBoxFlat = Type1419_p.Method14062_A(Type1419_p.field13943_E, 8);
		float contentMarginLeft = (styleBoxFlat.ContentMarginRight = 28f);
		styleBoxFlat.ContentMarginLeft = contentMarginLeft;
		styleBoxFlat.ContentMarginTop = 0f;
		styleBoxFlat.ContentMarginBottom = 4f;
		panelContainer.AddThemeStyleboxOverride("panel", styleBoxFlat);
		panelContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("NAIK LEVEL!"), 58, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(panelContainer, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b(type1097_f.Title), 44, Type1419_p.field13939_C, false, HorizontalAlignment.Center, true), forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(Type1419_p.Method14071_A(Type870_c.Method6859_A("{0} sekarang Level {1}", "Sosy's Workbench", field15287_A), 24, Type1419_p.field13940_c, true, HorizontalAlignment.Center), forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(Type2049_R.Method17872_A(20f), forceReadableName: false, InternalMode.Disabled);
		Type1218_G field15294_A = Type841_x.Sim;
		List<Type1089_C> list = Type1082_a.field11243_A.Where(delegate(Type1089_C type1089_C)
		{
			if (type1089_C.UnlockLevel == field15287_A)
			{
				if (type1089_C.Id == "pc")
				{
					Type867_b state = Type841_x.State;
					return state == null || state.Rintisan;
				}
				return true;
			}
			return false;
		}).ToList();
		List<Type1095_e> list2 = Type1082_a.field11245_A.Where((Type1095_e type1095_e) => type1095_e.UnlockLevel == field15287_A && (type1095_e.Category != UpgradeCategory.Perabot || field15294_A == null || !field15294_A.Method12350_aK(type1095_e.Id))).ToList();
		if (list.Count + list2.Count > 0)
		{
			Label label = Type2049_R.Method17864_A(Type870_c.Method6855_b("Sekarang terbuka"), 22);
			label.HorizontalAlignment = HorizontalAlignment.Center;
			P_0.AddChild(label, forceReadableName: false, InternalMode.Disabled);
			List<Control> list3 = new List<Control>();
			int num2 = 0;
			foreach (Type1089_C item in list)
			{
				bool flag = field15294_A != null && field15294_A.InKios && item.NeedsWorkshop;
				list3.Add(Method15730_A(new Type2058_S(item, 88f), flag ? Type870_c.Method6855_b("BUTUH BENGKEL") : Type870_c.Method6855_b("PERANGKAT BARU"), flag ? Type1419_p.field13950_h.Darkened(0.1f) : Type1419_p.field13946_f, Type870_c.Method6855_b(item.Name), 0.45f + 0.09f * (float)num2++));
			}
			foreach (Type1095_e item2 in list2)
			{
				Control control;
				if (Type1080_A.Method10170_b(item2.Icon) != null)
				{
					control = Type1419_p.Method14076_A(item2.Icon, 88f);
					((TextureRect)control).TextureFilter = TextureFilterEnum.LinearWithMipmaps;
				}
				else
				{
					control = new Type2063_s
					{
						field17311_A = Type2049_R.Method17850_A(item2),
						field17310_A = 84f
					};
				}
				bool flag2 = item2.Category == UpgradeCategory.Staf;
				Control control2 = control;
				string obj = (flag2 ? Type870_c.Method6855_b("STAF") : ((item2.Id == "lahan" || item2.Category == UpgradeCategory.Loteng) ? Type870_c.Method6855_b("EKSPANSI") : ((item2.Category == UpgradeCategory.Perabot) ? Type870_c.Method6855_b("PERABOT") : Type870_c.Method6855_b("UPGRADE"))));
				Color obj2 = (flag2 ? Type1419_p.field13950_h.Darkened(0.1f) : Type1419_p.field13949_H);
				Type1198_z type1198_z = Type1202_b.Method11532_a(item2.Id);
				list3.Add(Method15730_A(control2, obj, obj2, (type1198_z != null && !(type1198_z.Id == "asisten")) ? Type870_c.Method6859_A("Teknisi: {0}", type1198_z.Name) : Type870_c.Method6855_b(item2.Name), 0.45f + 0.09f * (float)num2++));
			}
			int num3 = ((list3.Count <= 6) ? list3.Count : Mathf.CeilToInt((float)list3.Count / 2f));
			if (num3 <= 6)
			{
				VBoxContainer vBoxContainer = Type1419_p.Method14078_a(14);
				vBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
				P_0.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
				HBoxContainer hBoxContainer = null;
				for (int num4 = 0; num4 < list3.Count; num4++)
				{
					if (num4 % num3 == 0)
					{
						hBoxContainer = Type1419_p.Method14077_A(14);
						hBoxContainer.Alignment = BoxContainer.AlignmentMode.Center;
						hBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
						vBoxContainer.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
					}
					hBoxContainer.AddChild(list3[num4], forceReadableName: false, InternalMode.Disabled);
				}
			}
			else
			{
				HFlowContainer hFlowContainer = new HFlowContainer
				{
					Alignment = FlowContainer.AlignmentMode.Center,
					MouseFilter = MouseFilterEnum.Ignore
				};
				hFlowContainer.AddThemeConstantOverride("h_separation", 14);
				hFlowContainer.AddThemeConstantOverride("v_separation", 14);
				P_0.AddChild(hFlowContainer, forceReadableName: false, InternalMode.Disabled);
				foreach (Control item3 in list3)
				{
					hFlowContainer.AddChild(item3, forceReadableName: false, InternalMode.Disabled);
				}
			}
			if (field15287_A >= Type1082_a.MaxLevel)
			{
				Label label2 = Type1419_p.Method14073_A(Type870_c.Method6859_A("Ini level tertinggi. Nama {0} sudah melegenda di seluruh kota!", "Sosy's Workbench"), 24, Type1419_p.field13940_c);
				label2.HorizontalAlignment = HorizontalAlignment.Center;
				P_0.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
			}
		}
		else
		{
			Label label3 = Type1419_p.Method14073_A((field15287_A >= Type1082_a.MaxLevel) ? Type870_c.Method6859_A("Ini level tertinggi. Nama {0} sudah melegenda di seluruh kota!", "Sosy's Workbench") : Type870_c.Method6855_b("Pelanggan makin percaya sama bengkelmu. Pertahankan kualitas servisnya!"), 26, Type1419_p.field13940_c);
			label3.HorizontalAlignment = HorizontalAlignment.Center;
			P_0.AddChild(label3, forceReadableName: false, InternalMode.Disabled);
		}
		if (field15287_A < Type1082_a.MaxLevel && Type841_x.State != null)
		{
			Type1097_f type1097_f2 = Type1082_a.Method10213_A(field15287_A + 1);
			int num5 = Mathf.Max(0, type1097_f2.XpNeeded - Type841_x.State.Xp);
			P_0.AddChild(Type1419_p.Method14080_A(0f, 4f), forceReadableName: false, InternalMode.Disabled);
			P_0.AddChild(Type1419_p.Method14071_A(Type870_c.Method6859_A("Berikutnya: {0}  ·  {1} XP lagi", Type870_c.Method6855_b(type1097_f2.Title), num5), 22, Type1419_p.field13941_D, true, HorizontalAlignment.Center), forceReadableName: false, InternalMode.Disabled);
		}
		P_0.AddChild(Type1419_p.Method14080_A(0f, 6f), forceReadableName: false, InternalMode.Disabled);
		Type1446_h type1446_h = Type1419_p.Method14075_A(Type870_c.Method6855_b("Mantap!"), BtnStyle.Yellow, 32, base.Method14116_C);
		type1446_h.field14069_A = "ui_confirm";
		type1446_h.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
		type1446_h.CustomMinimumSize = new Vector2(260f, 0f);
		P_0.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
	}

	private static Control Method15730_A(Control P_0, string P_1, Color P_2, string P_3, float P_4)
	{
		Type2088_v obj = new Type2088_v
		{
			field17398_A = 10,
			field17399_a = 12,
			field17400_B = 10,
			field17401_b = 5,
			CustomMinimumSize = new Vector2(148f, 200f)
		};
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(6);
		vBoxContainer.Alignment = BoxContainer.AlignmentMode.Begin;
		CenterContainer centerContainer = new CenterContainer
		{
			CustomMinimumSize = new Vector2(0f, 90f),
			MouseFilter = MouseFilterEnum.Ignore
		};
		centerContainer.AddChild(P_0, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(centerContainer, forceReadableName: false, InternalMode.Disabled);
		PanelContainer panelContainer = Type2049_R.Method17855_A(P_1, P_2, Type1419_p.field13955_K, 14);
		panelContainer.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
		vBoxContainer.AddChild(panelContainer, forceReadableName: false, InternalMode.Disabled);
		Label label = Type1419_p.Method14073_A(P_3, 20, Type1419_p.field13939_C, true);
		label.HorizontalAlignment = HorizontalAlignment.Center;
		label.CustomMinimumSize = new Vector2(126f, 52f);
		label.MaxLinesVisible = 2;
		label.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
		vBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		obj.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		Type2049_R.Method17860_A(obj, P_4, 0.3f);
		return obj;
	}

	public override void _UnhandledKeyInput(InputEvent P_0)
	{
		if (P_0 is InputEventKey { Pressed: not false, Echo: false } inputEventKey && (inputEventKey.Keycode == Key.Enter || inputEventKey.Keycode == Key.KpEnter || inputEventKey.Keycode == Key.Space) && base.AcceptsKeys)
		{
			GetViewport().SetInputAsHandled();
			Method14116_C();
		}
		else
		{
			base._UnhandledKeyInput(P_0);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(4)
		{
			new MethodInfo(Type1727_A.field15288_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1727_A.field15289_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null),
			new MethodInfo(Type1727_A.field15290_B, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "picture", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false),
				new PropertyInfo(Variant.Type.String, "tag", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "tagColor", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "name", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "delay", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1727_A.field15291_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "e", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("InputEvent"), exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1727_A.field15288_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1727_A.field15289_a && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1727_A.field15290_B && P_1.Count == 5)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method15730_A(VariantUtils.ConvertTo<Control>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]), VariantUtils.ConvertTo<Color>(in P_1[2]), VariantUtils.ConvertTo<string>(in P_1[3]), VariantUtils.ConvertTo<float>(in P_1[4])));
			return true;
		}
		if (method == Type1727_A.field15291_b && P_1.Count == 1)
		{
			_UnhandledKeyInput(VariantUtils.ConvertTo<InputEvent>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method15734_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1727_A.field15290_B && P_1.Count == 5)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method15730_A(VariantUtils.ConvertTo<Control>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]), VariantUtils.ConvertTo<Color>(in P_1[2]), VariantUtils.ConvertTo<string>(in P_1[3]), VariantUtils.ConvertTo<float>(in P_1[4])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1727_A.field15288_A)
		{
			return true;
		}
		if (method == Type1727_A.field15289_a)
		{
			return true;
		}
		if (method == Type1727_A.field15290_B)
		{
			return true;
		}
		if (method == Type1727_A.field15291_b)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1728_a.field15292_A)
		{
			value = VariantUtils.CreateFrom(in field15287_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, Type1728_a.field15292_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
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
