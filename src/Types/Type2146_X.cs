using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_A;
using Recovered_B;
using Recovered_C;
using Recovered_D;
using Recovered_N;
using Recovered_a;
using Recovered_b;
using Recovered_c;
using Recovered_d;
using Recovered_k;
using Recovered_l;
using Recovered_m;
using ServisJaya;

namespace Recovered_r;

public class Type2146_X : Type2110_U
{
	public class Type2147_A : Type2111_A
	{
		public static readonly StringName field17627_A = "Build";

		public static readonly StringName field17628_a = "_Process";

		public static readonly StringName field17629_B = "Book";

		public static readonly StringName field17630_b = "Choose";
	}

	public class Type2148_a : Type2112_a
	{
		public static readonly StringName field17631_A = "GuideDevice";

		public static readonly StringName field17632_a = "_guided";

		public static readonly StringName field17633_B = "_answer";

		public static readonly StringName field17634_b = "_builtAt";

		public static readonly StringName field17635_C = "_scroll";

		public static readonly StringName field17636_c = "_bringIntoView";
	}

	public class Type2149_B : Type2113_B
	{
	}

	private readonly Type1198_z field17619_A;

	private bool field17620_A;

	private Control field17621_A;

	private ulong field17622_A;

	private readonly Dictionary<string, Type1446_h> field17623_A = new Dictionary<string, Type1446_h>();

	[CompilerGenerated]
	private string field17624_A;

	private ScrollContainer field17625_A;

	private int field17626_A;

	public string GuideDevice
	{
		[CompilerGenerated]
		get
		{
			return field17624_A;
		}
		[CompilerGenerated]
		private set
		{
			field17624_A = value;
		}
	}

	public IEnumerable<string> Bookable => field17623_A.Keys;

	public Type2146_X(Type1198_z P_0)
	{
		field17619_A = P_0;
		field13976_A = 940f;
		field13975_B = true;
		field13979_A = "paper_rustle";
	}

	protected override void Virtual_A(VBoxContainer P_0)
	{
		Type1218_G sim = Type841_x.Sim;
		Type1198_z type1198_z = field17619_A;
		P_0.AddThemeConstantOverride("separation", 12);
		if (sim == null || type1198_z == null)
		{
			return;
		}
		Type1201_B type1201_B = sim.Method12319_b(type1198_z);
		Type1199_A type1199_A = Type1200_a.Method11506_A(type1201_B.Rank);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(14);
		hBoxContainer.AddChild(new Type2063_s
		{
			field17311_A = Type1472_V.Kind.Star,
			field17310_A = 58f
		}, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(0);
		vBoxContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		vBoxContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		vBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("KURSUS KEAHLIAN"), 38, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		string value = ((type1201_B.Skills.Count > 0) ? Type870_c.Method6859_A("menguasai {0}", Type1202_b.Method11533_A(type1201_B.Skills)) : Type870_c.Method6855_b("belum punya keahlian"));
		vBoxContainer.AddChild(Type1419_p.Method14071_A($"{type1198_z.Name}  ·  {value}  ·  {type1201_B.Skills.Count}/{type1198_z.MaxSkills}", 22, Type1419_p.field13940_c, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		Type2122_x type2122_x = new Type2122_x();
		type2122_x.A(base.Method14116_C);
		hBoxContainer.AddChild(type2122_x, forceReadableName: false, InternalMode.Disabled);
		P_0.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		string text = null;
		if (Type2155_a.Method18340_A(out var step) == type1198_z && step == Type2155_a.Step.Course)
		{
			field17620_A = true;
			field13975_B = false;
			Type1689_d field17641_A = new Type1689_d(Type2155_a.Method18351_B(sim, type1198_z, out text), false, 560f);
			field17641_A.A(delegate
			{
				Type2155_a.Method18358_A();
				field17620_A = false;
				field17641_A.Visible = false;
				field13975_B = true;
			});
			P_0.AddChild(field17641_A, forceReadableName: false, InternalMode.Disabled);
		}
		P_0.AddChild(Type2154_A.Method18334_A(Type1472_V.Kind.Info, Type870_c.Method6859_A("Dibayar sekali. Besok {0} tidak masuk seharian (tetap digaji), lusa ia masuk lagi dengan keahlian barunya. Di perangkat yang ia kuasai, pangkatnya yang berlaku: sekarang {1}, sampai kesulitan {2}.", type1198_z.Name, Type870_c.Method6855_b(type1199_A.Name), type1199_A.MaxDifficulty), Type1419_p.field13949_H), forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer2 = Type1419_p.Method14078_a(10);
		List<string> list = sim.Method12339_g(type1198_z).ToList();
		foreach (string item in list)
		{
			vBoxContainer2.AddChild(Method18305_A(sim, type1198_z, item), forceReadableName: false, InternalMode.Disabled);
		}
		if (list.Count == 0)
		{
			vBoxContainer2.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("Semua yang bisa ia pelajari sudah dikuasai."), 24, Type1419_p.field13940_c, false, HorizontalAlignment.Center), forceReadableName: false, InternalMode.Disabled);
		}
		if (list.Count > 4)
		{
			ScrollContainer scrollContainer = new ScrollContainer
			{
				CustomMinimumSize = new Vector2(0f, 420f),
				HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
				FollowFocus = false
			};
			vBoxContainer2.SizeFlagsHorizontal = SizeFlags.ExpandFill;
			scrollContainer.AddChild(Type1419_p.Method14079_A(vBoxContainer2, 2, 2, 12, 4), forceReadableName: false, InternalMode.Disabled);
			((Control)scrollContainer.GetChild(0)).SizeFlagsHorizontal = SizeFlags.ExpandFill;
			P_0.AddChild(Type1419_p.Method14084_A(scrollContainer), forceReadableName: false, InternalMode.Disabled);
			field17625_A = scrollContainer;
		}
		else
		{
			P_0.AddChild(vBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		}
		if (field17620_A && text != null && field17623_A.TryGetValue(text, out var value2))
		{
			GuideDevice = text;
			field17621_A = value2;
			field17626_A = 4;
			string field17640_A = Type2155_a.Click;
			field17622_A = Time.GetTicksMsec();
			AddChild(new Type295_x(new Type1688_B
			{
				Label = field17640_A,
				field15130_A = () => field17620_A && base.AcceptsKeys && Time.GetTicksMsec() - field17622_A >= 320,
				field15131_A = Method18303_B,
				field15132_A = (Rect2 rect) => (!(GetViewportRect().Size.X - rect.End.X >= Type1688_B.Method15548_A(field17640_A) + 8f)) ? Vector2.Up : Vector2.Right
			}), forceReadableName: false, InternalMode.Disabled);
		}
	}

	private Rect2? Method18303_B()
	{
		Rect2? rect = Type1688_B.Method15547_A(field17621_A);
		if (rect.HasValue)
		{
			Rect2 valueOrDefault = rect.GetValueOrDefault();
			if (field17625_A == null || !GodotObject.IsInstanceValid(field17625_A))
			{
				return valueOrDefault;
			}
			rect = Type1688_B.Method15547_A(field17625_A);
			if (rect.HasValue)
			{
				Rect2 valueOrDefault2 = rect.GetValueOrDefault();
				if (valueOrDefault.Position.Y >= valueOrDefault2.Position.Y - 2f && valueOrDefault.End.Y <= valueOrDefault2.End.Y + 2f)
				{
					return valueOrDefault;
				}
			}
			return null;
		}
		return null;
	}

	public override void _Process(double P_0)
	{
		if (field17626_A > 0)
		{
			field17626_A--;
			if (field17625_A != null && GodotObject.IsInstanceValid(field17625_A) && field17621_A != null && GodotObject.IsInstanceValid(field17621_A) && field17621_A.GetParent() is Control)
			{
				field17625_A.EnsureControlVisible((field17621_A.FindParent("Course_*") as Control) ?? field17621_A);
			}
		}
	}

	private Control Method18305_A(Type1218_G P_0, Type1198_z P_1, string P_2)
	{
		Type1089_C type1089_C = Type1082_a.Method10204_a(P_2);
		Type1199_A type1199_A = Type1200_a.Method11506_A(P_0.Method12321_c(P_1));
		string text;
		bool flag = P_0.Method12341_A(P_1, P_2, out text);
		long num = P_0.Method12340_aj(P_2);
		Type2088_v type2088_v = new Type2088_v
		{
			field17398_A = 14,
			field17399_a = 10,
			field17400_B = 10,
			field17401_b = 4,
			field17396_A = Type1419_p.field13936_a,
			Name = "Course_" + P_2
		};
		type2088_v.CustomMinimumSize = new Vector2(0f, 96f);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(14);
		type2088_v.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(new Type1472_V
		{
			field14189_A = Type1472_V.Kind.Wrench,
			field14190_A = Type1419_p.field13940_c,
			field14191_A = 34f,
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		}, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(3);
		vBoxContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		vBoxContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(10);
		hBoxContainer2.AddChild(Type1419_p.Method14071_A((type1089_C != null) ? Type870_c.Method6855_b(type1089_C.Short) : P_2, 28, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true), forceReadableName: false, InternalMode.Disabled);
		int num2 = P_0.State.Tickets.Count(delegate(Type863_A type863_A)
		{
			bool flag5 = type863_A.DeviceId == P_2;
			if (flag5)
			{
				TicketState state = type863_A.State;
				bool flag6 = (uint)(state - 1) <= 1u;
				flag5 = flag6;
			}
			return flag5;
		});
		if (num2 > 0)
		{
			hBoxContainer2.AddChild(Type2049_R.Method17855_A(Type870_c.Method6859_A("{0} di rak sekarang", num2), Type1419_p.field13951_I, Type1419_p.field13956_k, 16, Type1472_V.Kind.Box), forceReadableName: false, InternalMode.Disabled);
		}
		vBoxContainer.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		int num3 = (from type1090_c in Type1082_a.field11244_A
			where type1090_c.DeviceId == P_2
			select type1090_c.Difficulty).DefaultIfEmpty(1).Max();
		int num4 = Type2155_a.Method18346_a(P_2);
		string text2 = Type1202_b.Method11534_B(P_2);
		bool flag2 = num4 > type1199_A.MaxDifficulty;
		int num5 = Math.Min(type1199_A.MaxDifficulty, num3);
		Label label = Type1419_p.Method14073_A(flag2 ? Type870_c.Method6859_A("Belum terpakai di pangkat {0}: servisan {1} mulai dari kesulitan {2}, ia baru sanggup {3}.", Type870_c.Method6855_b(type1199_A.Name), text2, num4, type1199_A.MaxDifficulty) : ((num4 == num3) ? Type870_c.Method6859_A("Servisan {0} (kesulitan {1}): ia sanggup sampai kesulitan {2}, lebih rapi dan lebih cepat.", text2, num4, num5) : Type870_c.Method6859_A("Servisan {0} (kesulitan {1}-{2}): ia sanggup sampai kesulitan {3}, lebih rapi dan lebih cepat.", text2, num4, num3, num5)), 20, flag2 ? Type1419_p.field13950_h.Darkened(0.25f) : Type1419_p.field13940_c);
		label.CustomMinimumSize = new Vector2(300f, 0f);
		vBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer2 = Type1419_p.Method14078_a(4);
		vBoxContainer2.CustomMinimumSize = new Vector2(190f, 0f);
		vBoxContainer2.Alignment = BoxContainer.AlignmentMode.Center;
		bool flag3 = !flag && text == Type870_c.Method6855_b("Uang tidak cukup");
		bool flag4 = !flag && type1089_C != null && text == Type870_c.Method6859_A("Butuh Level {0}", type1089_C.UnlockLevel);
		vBoxContainer2.AddChild(Type1419_p.Method14071_A(Type1077_y.Method10139_A(num), 26, flag3 ? Type1419_p.field13948_g : Type1419_p.field13939_C, false, HorizontalAlignment.Center, true), forceReadableName: false, InternalMode.Disabled);
		if (flag)
		{
			Type1446_h type1446_h = Type2174_G.Method18468_A(Type870_c.Method6855_b("Daftar"), delegate
			{
				Method18306_A(P_2);
			});
			type1446_h.Name = "CourseBuy_" + P_2;
			vBoxContainer2.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
			field17623_A[P_2] = type1446_h;
		}
		else
		{
			vBoxContainer2.AddChild(Type2174_G.Method18469_A(flag4 ? Type1472_V.Kind.Lock : Type1472_V.Kind.Coin, text ?? Type870_c.Method6855_b("Belum bisa"), flag3 ? Type1419_p.field13948_g : Type1419_p.field13940_c), forceReadableName: false, InternalMode.Disabled);
		}
		hBoxContainer.AddChild(vBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		if (!flag)
		{
			type2088_v.Modulate = new Color(1f, 1f, 1f, 0.86f);
		}
		return type2088_v;
	}

	private void Method18306_A(string P_0)
	{
		if (base.IsClosing)
		{
			return;
		}
		bool flag = field17620_A;
		if (Type841_x.Sim != null && Type841_x.Sim.Method12342_C(field17619_A, P_0))
		{
			if (flag)
			{
				Type2155_a.Method18357_A(field17619_A, P_0);
			}
			else
			{
				Type2155_a.Method18359_a();
			}
		}
		Method14116_C();
	}

	public bool Method18307_a(string P_0)
	{
		if (!field17623_A.TryGetValue(P_0, out var value) || value.Disabled)
		{
			return false;
		}
		value.EmitSignal(BaseButton.SignalName.Pressed);
		return true;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(4)
		{
			new MethodInfo(Type2147_A.field17627_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null),
			new MethodInfo(Type2147_A.field17628_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2147_A.field17629_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "deviceId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2147_A.field17630_b, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "deviceId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type2147_A.field17627_A && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2147_A.field17628_a && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2147_A.field17629_B && P_1.Count == 1)
		{
			Method18306_A(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2147_A.field17630_b && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method18307_a(VariantUtils.ConvertTo<string>(in P_1[0])));
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type2147_A.field17627_A)
		{
			return true;
		}
		if (method == Type2147_A.field17628_a)
		{
			return true;
		}
		if (method == Type2147_A.field17629_B)
		{
			return true;
		}
		if (method == Type2147_A.field17630_b)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type2148_a.field17631_A)
		{
			GuideDevice = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type2148_a.field17632_a)
		{
			field17620_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type2148_a.field17633_B)
		{
			field17621_A = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type2148_a.field17634_b)
		{
			field17622_A = VariantUtils.ConvertTo<ulong>(in value);
			return true;
		}
		if (name == Type2148_a.field17635_C)
		{
			field17625_A = VariantUtils.ConvertTo<ScrollContainer>(in value);
			return true;
		}
		if (name == Type2148_a.field17636_c)
		{
			field17626_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type2148_a.field17631_A)
		{
			value = VariantUtils.CreateFrom<string>(GuideDevice);
			return true;
		}
		if (name == Type2148_a.field17632_a)
		{
			value = VariantUtils.CreateFrom(in field17620_A);
			return true;
		}
		if (name == Type2148_a.field17633_B)
		{
			value = VariantUtils.CreateFrom(in field17621_A);
			return true;
		}
		if (name == Type2148_a.field17634_b)
		{
			value = VariantUtils.CreateFrom(in field17622_A);
			return true;
		}
		if (name == Type2148_a.field17635_C)
		{
			value = VariantUtils.CreateFrom(in field17625_A);
			return true;
		}
		if (name == Type2148_a.field17636_c)
		{
			value = VariantUtils.CreateFrom(in field17626_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, Type2148_a.field17632_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2148_a.field17633_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type2148_a.field17634_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type2148_a.field17631_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2148_a.field17635_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type2148_a.field17636_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type2148_a.field17631_A, Variant.From<string>(GuideDevice));
		P_0.AddProperty(Type2148_a.field17632_a, Variant.From(in field17620_A));
		P_0.AddProperty(Type2148_a.field17633_B, Variant.From(in field17621_A));
		P_0.AddProperty(Type2148_a.field17634_b, Variant.From(in field17622_A));
		P_0.AddProperty(Type2148_a.field17635_C, Variant.From(in field17625_A));
		P_0.AddProperty(Type2148_a.field17636_c, Variant.From(in field17626_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type2148_a.field17631_A, out var value))
		{
			GuideDevice = value.As<string>();
		}
		if (P_0.TryGetProperty(Type2148_a.field17632_a, out var value2))
		{
			field17620_A = value2.As<bool>();
		}
		if (P_0.TryGetProperty(Type2148_a.field17633_B, out var value3))
		{
			field17621_A = value3.As<Control>();
		}
		if (P_0.TryGetProperty(Type2148_a.field17634_b, out var value4))
		{
			field17622_A = value4.As<ulong>();
		}
		if (P_0.TryGetProperty(Type2148_a.field17635_C, out var value5))
		{
			field17625_A = value5.As<ScrollContainer>();
		}
		if (P_0.TryGetProperty(Type2148_a.field17636_c, out var value6))
		{
			field17626_A = value6.As<int>();
		}
	}
}
