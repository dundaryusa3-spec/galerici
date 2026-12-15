using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_A;
using Recovered_B;
using Recovered_C;
using Recovered_D;
using Recovered_a;
using Recovered_b;
using Recovered_c;
using Recovered_d;
using Recovered_k;
using Recovered_l;
using Recovered_m;
using ServisJaya;

namespace Recovered_r;

public class Type2141_w : Type2110_U
{
	public class Type2142_A : Type2111_A
	{
		public static readonly StringName field17605_A = "Mul";

		public static readonly StringName field17606_a = "Build";

		public static readonly StringName field17607_B = "Choose";
	}

	public class Type2143_a : Type2112_a
	{
		public static readonly StringName field17608_A = "GuideButton";

		public static readonly StringName field17609_a = "_guided";

		public static readonly StringName field17610_B = "_yes";

		public static readonly StringName field17611_b = "_no";

		public static readonly StringName field17612_C = "_answer";

		public static readonly StringName field17613_c = "_builtAt";
	}

	public class Type2144_B : Type2113_B
	{
	}

	[CompilerGenerated]
	private sealed class Type2145_b
	{
		public Type2141_w field17614_A;

		public Type1689_d field17615_A;

		public GridContainer field17616_A;

		public Type1198_z field17617_A;

		public string field17618_A;

		internal void Method18292_A()
		{
			Type2155_a.Method18358_A();
			field17614_A.field17600_A = false;
			field17615_A.Visible = false;
			field17614_A.field13975_B = true;
		}

		internal void Method18293_A(string P_0, Control P_1, Control P_2)
		{
			Label label = Type1419_p.Method14071_A(P_0, 23, Type1419_p.field13940_c, true, HorizontalAlignment.Left);
			label.SizeFlagsHorizontal = SizeFlags.ExpandFill;
			field17616_A.AddChild(label, forceReadableName: false, InternalMode.Disabled);
			P_1.SizeFlagsHorizontal = SizeFlags.ShrinkEnd;
			field17616_A.AddChild(P_1, forceReadableName: false, InternalMode.Disabled);
			field17616_A.AddChild(new Type1472_V
			{
				field14189_A = Type1472_V.Kind.ArrowRight,
				field14190_A = Type1419_p.field13946_f,
				field14191_A = 22f,
				SizeFlagsVertical = SizeFlags.ShrinkCenter
			}, forceReadableName: false, InternalMode.Disabled);
			field17616_A.AddChild(P_2, forceReadableName: false, InternalMode.Disabled);
		}

		internal void Method18294_a()
		{
			if (field17614_A.field17600_A)
			{
				Type2155_a.Method18356_B(field17617_A);
			}
			field17614_A.Method14116_C();
		}

		internal void Method18295_B()
		{
			if (field17614_A.IsClosing)
			{
				return;
			}
			bool field17600_A = field17614_A.field17600_A;
			if (Type841_x.Sim != null && Type841_x.Sim.Method12334_A(field17617_A))
			{
				if (field17600_A)
				{
					Type2155_a.Method18355_a(field17617_A);
				}
				else
				{
					Type2155_a.Method18359_a();
				}
			}
			field17614_A.Method14116_C();
		}

		internal bool Method18296_b()
		{
			if (field17614_A.field17600_A && field17614_A.AcceptsKeys)
			{
				return Time.GetTicksMsec() - field17614_A.field17604_A >= 320;
			}
			return false;
		}

		internal Rect2? Method18297_C()
		{
			return Type1688_B.Method15547_A(field17614_A.field17603_B);
		}

		internal Vector2 Method18298_A(Rect2 P_0)
		{
			if (!(field17614_A.GetViewportRect().Size.Y - P_0.End.Y >= 164f))
			{
				if (field17614_A.field17603_B != field17614_A.field17602_a)
				{
					if (!(field17614_A.GetViewportRect().Size.X - P_0.End.X >= Type1688_B.Method15548_A(field17618_A) + 8f))
					{
						return Vector2.Up;
					}
					return Vector2.Right;
				}
				return Vector2.Left;
			}
			return Vector2.Down;
		}
	}

	private readonly Type1198_z field17599_A;

	private bool field17600_A;

	private Control field17601_A;

	private Control field17602_a;

	private Control field17603_B;

	private ulong field17604_A;

	public string GuideButton
	{
		get
		{
			if (!field17600_A || field17603_B == null || !GodotObject.IsInstanceValid(field17603_B))
			{
				return null;
			}
			return field17603_B.Name.ToString();
		}
	}

	public Type2141_w(Type1198_z P_0)
	{
		field17599_A = P_0;
		field13976_A = 900f;
		field13975_B = true;
		field13979_A = "paper_rustle";
	}

	internal static string Method18274_A(float P_0)
	{
		return "×" + P_0.ToString("0.00", Type2049_R.Culture);
	}

	protected override void Virtual_A(VBoxContainer P_0)
	{
		Type2145_b CS_0024_003C_003E8__locals47 = new Type2145_b();
		CS_0024_003C_003E8__locals47.field17614_A = this;
		Type1218_G sim = Type841_x.Sim;
		CS_0024_003C_003E8__locals47.field17617_A = field17599_A;
		P_0.AddThemeConstantOverride("separation", 12);
		if (sim == null || CS_0024_003C_003E8__locals47.field17617_A == null)
		{
			return;
		}
		Type1201_B type1201_B = sim.Method12319_b(CS_0024_003C_003E8__locals47.field17617_A);
		string text;
		bool flag = sim.Method12333_A(CS_0024_003C_003E8__locals47.field17617_A, out text);
		Type1199_A type1199_A = Type1200_a.Method11506_A(type1201_B.Rank);
		Type1199_A type1199_A2 = Type1200_a.Method11506_A(Math.Min(CS_0024_003C_003E8__locals47.field17617_A.MaxRank, type1201_B.Rank + 1));
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(14);
		hBoxContainer.AddChild(new Type2063_s
		{
			field17311_A = Type1472_V.Kind.ArrowUp,
			field17310_A = 58f
		}, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(0);
		vBoxContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		vBoxContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		vBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("NAIK PANGKAT"), 38, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6859_A("{0}  ·  {1} jadi {2}", CS_0024_003C_003E8__locals47.field17617_A.Name, Type870_c.Method6855_b(type1199_A.Name), Type870_c.Method6855_b(type1199_A2.Name)), 22, Type1419_p.field13940_c, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		Type2122_x type2122_x = new Type2122_x();
		type2122_x.A(base.Method14116_C);
		hBoxContainer.AddChild(type2122_x, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		CS_0024_003C_003E8__locals47.field17615_A = null;
		bool flag2 = false;
		if (flag && Type2155_a.Method18340_A(out var step) == CS_0024_003C_003E8__locals47.field17617_A && step == Type2155_a.Step.Promote)
		{
			field17600_A = true;
			field13975_B = false;
			CS_0024_003C_003E8__locals47.field17615_A = new Type1689_d(Type2155_a.Method18350_A(sim, CS_0024_003C_003E8__locals47.field17617_A, out flag2), false, 520f);
			CS_0024_003C_003E8__locals47.field17615_A.A(delegate
			{
				Type2155_a.Method18358_A();
				CS_0024_003C_003E8__locals47.field17614_A.field17600_A = false;
				CS_0024_003C_003E8__locals47.field17615_A.Visible = false;
				CS_0024_003C_003E8__locals47.field17614_A.field13975_B = true;
			});
			P_0.AddChild(CS_0024_003C_003E8__locals47.field17615_A, forceReadableName: false, InternalMode.Disabled);
		}
		CS_0024_003C_003E8__locals47.field17616_A = new GridContainer
		{
			Columns = 4,
			SizeFlagsHorizontal = SizeFlags.ExpandFill
		};
		CS_0024_003C_003E8__locals47.field17616_A.AddThemeConstantOverride("h_separation", 18);
		CS_0024_003C_003E8__locals47.field17616_A.AddThemeConstantOverride("v_separation", 10);
		CS_0024_003C_003E8__locals47.Method18293_A(Type870_c.Method6855_b("Pangkat"), Type1419_p.Method14071_A(Type870_c.Method6855_b(type1199_A.Name), 24, Type1419_p.field13939_C, false, HorizontalAlignment.Left), Type1419_p.Method14071_A(Type870_c.Method6855_b(type1199_A2.Name), 26, Type1419_p.field13946_f, false, HorizontalAlignment.Left, true));
		CS_0024_003C_003E8__locals47.Method18293_A(Type870_c.Method6855_b("Kesulitan tertinggi"), new Type2079_u
		{
			field17368_a = type1199_A.MaxDifficulty,
			field17369_A = 19f
		}, new Type2079_u
		{
			field17368_a = type1199_A2.MaxDifficulty,
			field17369_A = 19f
		});
		CS_0024_003C_003E8__locals47.Method18293_A(Type870_c.Method6855_b("Kerapian hasil"), Type1419_p.Method14071_A(Type1077_y.Method10146_B(type1199_A.Quality), 24, Type1419_p.field13939_C, false, HorizontalAlignment.Left), Type1419_p.Method14071_A(Type1077_y.Method10146_B(type1199_A2.Quality), 26, Type1419_p.field13946_f, false, HorizontalAlignment.Left, true));
		CS_0024_003C_003E8__locals47.Method18293_A(Type870_c.Method6855_b("Lama kerja (dari waktu standar)"), Type1419_p.Method14071_A(Method18274_A(type1199_A.TimeMul), 24, Type1419_p.field13939_C, false, HorizontalAlignment.Left), Type1419_p.Method14071_A(Method18274_A(type1199_A2.TimeMul), 26, Type1419_p.field13946_f, false, HorizontalAlignment.Left, true));
		CS_0024_003C_003E8__locals47.Method18293_A(Type870_c.Method6855_b("Gaji per hari"), Type1419_p.Method14071_A(Type1077_y.Method10139_A(sim.Method12326_D(CS_0024_003C_003E8__locals47.field17617_A)), 24, Type1419_p.field13939_C, false, HorizontalAlignment.Left), Type1419_p.Method14071_A(Type1077_y.Method10139_A(sim.Method12332_e(CS_0024_003C_003E8__locals47.field17617_A)), 26, Type1419_p.field13948_g, false, HorizontalAlignment.Left, true));
		PanelContainer panelContainer = new PanelContainer
		{
			MouseFilter = MouseFilterEnum.Ignore
		};
		StyleBoxFlat styleBoxFlat = Type1419_p.Method14062_A(new Color(0f, 0f, 0f, 0.05f), 12);
		float contentMarginLeft = (styleBoxFlat.ContentMarginRight = 20f);
		styleBoxFlat.ContentMarginLeft = contentMarginLeft;
		styleBoxFlat.ContentMarginTop = 14f;
		styleBoxFlat.ContentMarginBottom = 16f;
		panelContainer.AddThemeStyleboxOverride("panel", styleBoxFlat);
		panelContainer.AddChild(CS_0024_003C_003E8__locals47.field17616_A, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(panelContainer, forceReadableName: false, InternalMode.Disabled);
		string text2 = ((type1201_B.Skills.Count > 0) ? Type1202_b.Method11533_A(type1201_B.Skills) : Type870_c.Method6855_b("belum ada"));
		Label label = Type1419_p.Method14073_A(Type870_c.Method6859_A("Berlaku untuk keahliannya: {0}. Perangkat lain tetap hanya yang ringan (kesulitan 1-{1}).", text2, CS_0024_003C_003E8__locals47.field17617_A.MaxDifficulty), 21, Type1419_p.field13940_c);
		label.CustomMinimumSize = new Vector2(400f, 0f);
		P_0.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(Type2154_A.Method18334_A(Type1472_V.Kind.Warning, flag ? Type870_c.Method6855_b("Gaji baru dibayar tiap hari, seterusnya. Kenaikan ini tidak bisa dibatalkan.") : Type870_c.Method6859_A("Belum bisa: {0}.", text ?? "?"), Type1419_p.field13950_h.Darkened(0.15f)), forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(14);
		hBoxContainer2.Alignment = BoxContainer.AlignmentMode.End;
		Type1446_h type1446_h = Type1419_p.Method14075_A(Type870_c.Method6855_b("Nanti saja"), BtnStyle.Cream, 26, delegate
		{
			if (CS_0024_003C_003E8__locals47.field17614_A.field17600_A)
			{
				Type2155_a.Method18356_B(CS_0024_003C_003E8__locals47.field17617_A);
			}
			CS_0024_003C_003E8__locals47.field17614_A.Method14116_C();
		});
		type1446_h.Name = "PromoteNo";
		hBoxContainer2.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
		Type1446_h type1446_h2 = Type1419_p.Method14075_A(Type870_c.Method6855_b("Naikkan pangkat"), BtnStyle.Yellow, 26, delegate
		{
			if (!CS_0024_003C_003E8__locals47.field17614_A.IsClosing)
			{
				bool flag3 = CS_0024_003C_003E8__locals47.field17614_A.field17600_A;
				if (Type841_x.Sim != null && Type841_x.Sim.Method12334_A(CS_0024_003C_003E8__locals47.field17617_A))
				{
					if (flag3)
					{
						Type2155_a.Method18355_a(CS_0024_003C_003E8__locals47.field17617_A);
					}
					else
					{
						Type2155_a.Method18359_a();
					}
				}
				CS_0024_003C_003E8__locals47.field17614_A.Method14116_C();
			}
		});
		type1446_h2.Name = "PromoteYes";
		type1446_h2.field14069_A = "";
		type1446_h2.Disabled = !flag;
		hBoxContainer2.AddChild(type1446_h2, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		field17601_A = type1446_h2;
		field17602_a = type1446_h;
		if (field17600_A)
		{
			field17603_B = (flag2 ? field17601_A : field17602_a);
			CS_0024_003C_003E8__locals47.field17618_A = Type2155_a.Click;
			field17604_A = Time.GetTicksMsec();
			AddChild(new Type295_x(new Type1688_B
			{
				Label = CS_0024_003C_003E8__locals47.field17618_A,
				field15130_A = () => CS_0024_003C_003E8__locals47.field17614_A.field17600_A && CS_0024_003C_003E8__locals47.field17614_A.AcceptsKeys && Time.GetTicksMsec() - CS_0024_003C_003E8__locals47.field17614_A.field17604_A >= 320,
				field15131_A = () => Type1688_B.Method15547_A(CS_0024_003C_003E8__locals47.field17614_A.field17603_B),
				field15132_A = (Rect2 rect) => (!(CS_0024_003C_003E8__locals47.field17614_A.GetViewportRect().Size.Y - rect.End.Y >= 164f)) ? ((CS_0024_003C_003E8__locals47.field17614_A.field17603_B != CS_0024_003C_003E8__locals47.field17614_A.field17602_a) ? ((!(CS_0024_003C_003E8__locals47.field17614_A.GetViewportRect().Size.X - rect.End.X >= Type1688_B.Method15548_A(CS_0024_003C_003E8__locals47.field17618_A) + 8f)) ? Vector2.Up : Vector2.Right) : Vector2.Left) : Vector2.Down
			}), forceReadableName: false, InternalMode.Disabled);
		}
	}

	public bool Method18276_A(bool P_0)
	{
		if (!((P_0 ? field17601_A : field17602_a) is Type1446_h { Disabled: false } type1446_h))
		{
			return false;
		}
		type1446_h.EmitSignal(BaseButton.SignalName.Pressed);
		return true;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(Type2142_A.field17605_A, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "m", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2142_A.field17606_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null),
			new MethodInfo(Type2142_A.field17607_B, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "raise", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type2142_A.field17605_A && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method18274_A(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		if (method == Type2142_A.field17606_a && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2142_A.field17607_B && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method18276_A(VariantUtils.ConvertTo<bool>(in P_1[0])));
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method18279_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type2142_A.field17605_A && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method18274_A(VariantUtils.ConvertTo<float>(in P_1[0])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type2142_A.field17605_A)
		{
			return true;
		}
		if (method == Type2142_A.field17606_a)
		{
			return true;
		}
		if (method == Type2142_A.field17607_B)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type2143_a.field17609_a)
		{
			field17600_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2143_a.field17610_B)
		{
			field17601_A = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type2143_a.field17611_b)
		{
			field17602_a = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type2143_a.field17612_C)
		{
			field17603_B = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type2143_a.field17613_c)
		{
			field17604_A = VariantUtils.ConvertTo<ulong>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type2143_a.field17608_A)
		{
			value = VariantUtils.CreateFrom<string>(GuideButton);
			return true;
		}
		if (name == Type2143_a.field17609_a)
		{
			value = VariantUtils.CreateFrom(in field17600_A);
			return true;
		}
		if (name == Type2143_a.field17610_B)
		{
			value = VariantUtils.CreateFrom(in field17601_A);
			return true;
		}
		if (name == Type2143_a.field17611_b)
		{
			value = VariantUtils.CreateFrom(in field17602_a);
			return true;
		}
		if (name == Type2143_a.field17612_C)
		{
			value = VariantUtils.CreateFrom(in field17603_B);
			return true;
		}
		if (name == Type2143_a.field17613_c)
		{
			value = VariantUtils.CreateFrom(in field17604_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, Type2143_a.field17609_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2143_a.field17610_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2143_a.field17611_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2143_a.field17612_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type2143_a.field17613_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type2143_a.field17608_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type2143_a.field17609_a, Variant.From(in field17600_A));
		P_0.AddProperty(Type2143_a.field17610_B, Variant.From(in field17601_A));
		P_0.AddProperty(Type2143_a.field17611_b, Variant.From(in field17602_a));
		P_0.AddProperty(Type2143_a.field17612_C, Variant.From(in field17603_B));
		P_0.AddProperty(Type2143_a.field17613_c, Variant.From(in field17604_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type2143_a.field17609_a, out var value))
		{
			field17600_A = value.As<bool>();
		}
		if (P_0.TryGetProperty(Type2143_a.field17610_B, out var value2))
		{
			field17601_A = value2.As<Control>();
		}
		if (P_0.TryGetProperty(Type2143_a.field17611_b, out var value3))
		{
			field17602_a = value3.As<Control>();
		}
		if (P_0.TryGetProperty(Type2143_a.field17612_C, out var value4))
		{
			field17603_B = value4.As<Control>();
		}
		if (P_0.TryGetProperty(Type2143_a.field17613_c, out var value5))
		{
			field17604_A = value5.As<ulong>();
		}
	}
}
