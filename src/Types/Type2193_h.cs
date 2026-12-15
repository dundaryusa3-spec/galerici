using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_C;
using Recovered_D;
using Recovered_S;
using Recovered_a;
using Recovered_c;
using ServisJaya;

namespace Recovered_U;

public class Type2193_h : Type2188_E
{
	public class Type2194_A : Type2189_A
	{
		public static readonly StringName field17810_A = "Build";

		public static readonly StringName field17811_a = "Ask";

		public static readonly StringName field17812_B = "Refuse";

		public static readonly StringName field17813_b = "Pay";

		public static readonly StringName field17814_C = "End";

		public static readonly StringName field17815_c = "OnClosed";
	}

	public class Type2195_a : Type2190_a
	{
		public static readonly StringName field17816_A = "Over";

		public static readonly StringName field17817_a = "Model";

		public static readonly StringName field17818_B = "Who";

		public static readonly StringName field17819_b = "Tag";

		public static readonly StringName field17820_C = "TagColor";

		public static readonly StringName field17821_c = "Note";

		public static readonly StringName field17822_D = "_over";
	}

	public class Type2196_B : Type2191_B
	{
	}

	private readonly Type1279_k field17808_A;

	private bool field17809_A;

	public bool Over => field17809_A;

	protected override string Model => "res://assets/models/chars/char_oknum.glb";

	protected override string Who => "Mas Jeki";

	protected override string Tag => Type870_c.Method6855_b("TIM WONG BAIM?");

	protected override Color TagColor => Type1419_p.field13950_h.Darkened(0.1f);

	protected override string Note => Type870_c.Method6859_A("{0} tidak membawa barang rusak. Ia memakai tanda pengenal bertulisan CREW dan mengaku diutus Wong Baim.", "Mas Jeki");

	public Type2193_h(Type1279_k P_0)
	{
		field17808_A = P_0;
	}

	protected override void Virtual_A(VBoxContainer P_0)
	{
		Type1218_G field17824_A = Type841_x.Sim;
		if (field17824_A == null || !field17824_A.Method12474_t(field17808_A))
		{
			Type2049_R.Method17870_A(this, 0.05f, base.Method14116_C);
			return;
		}
		Method18552_a(P_0);
		if (field17808_A.Scam == ScamStage.Coax)
		{
			Method18579_A(Type870_c.Method6859_A("Gimana, Bos? {0} aja, khusus hari ini. Kuotanya tinggal dua.", Type1077_y.Method10139_A(field17824_A.Method12475_U(field17808_A))));
			return;
		}
		Method18553_A(Type870_c.Method6855_b("Misi, Bos. Saya dari timnya Wong Baim. Tau kan, yang lagi ngevlog di daerah sini?"), Method18554_A(delegate
		{
			Method18579_A(Type870_c.Method6859_A("Toko Bos kepilih dapet kode plakat dari Wong Baim. Cuma ada biaya admin {0}, biar kodenya aktif. Tunai boleh, transfer boleh.", Type1077_y.Method10139_A(field17824_A.Method12475_U(field17808_A))));
		}));
	}

	private void Method18579_A(string P_0)
	{
		Type1218_G sim = Type841_x.Sim;
		long num = sim.Method12475_U(field17808_A);
		bool flag = sim.Method12476_u(field17808_A);
		Method18553_A(P_0, (Type870_c.Method6861_a("oknum", "Tolak"), BtnStyle.Cream, Type870_c.Method6855_b("Kamu tidak membayar apa-apa."), true, Method18580_B), (Type870_c.Method6859_A("Bayar {0}", Type1077_y.Method10139_A(num)), BtnStyle.Green, flag ? Type870_c.Method6855_b("Uang keluar dari kas sekarang juga.") : Type870_c.Method6855_b("Kas toko tidak cukup."), flag, Method18581_b));
	}

	private void Method18580_B()
	{
		if (!field17809_A)
		{
			string text = Type841_x.Sim?.Method12477_V(field17808_A);
			if (text == null)
			{
				Method14116_C();
			}
			else if (field17808_A.Scam == ScamStage.Coax)
			{
				Method18579_A(text);
			}
			else
			{
				Method18582_a(text);
			}
		}
	}

	private void Method18581_b()
	{
		if (!field17809_A)
		{
			string text = Type841_x.Sim?.Method12478_v(field17808_A);
			if (text == null)
			{
				Method14116_C();
				return;
			}
			Type841_x.Audio?.Method561_A("cash_register", -6f);
			Method18582_a(text);
		}
	}

	private void Method18582_a(string P_0)
	{
		field17809_A = true;
		field13974_a = true;
		Method18553_A(P_0, Method18554_A(base.Method14116_C));
	}

	protected override void Virtual_A()
	{
		if (!field17809_A)
		{
			Type841_x.Sim?.Method12226_p(field17808_A);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(6)
		{
			new MethodInfo(Type2194_A.field17810_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null),
			new MethodInfo(Type2194_A.field17811_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "line", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2194_A.field17812_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2194_A.field17813_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2194_A.field17814_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "said", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type2194_A.field17815_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type2194_A.field17810_A && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2194_A.field17811_a && P_1.Count == 1)
		{
			Method18579_A(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2194_A.field17812_B && P_1.Count == 0)
		{
			Method18580_B();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2194_A.field17813_b && P_1.Count == 0)
		{
			Method18581_b();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2194_A.field17814_C && P_1.Count == 1)
		{
			Method18582_a(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2194_A.field17815_c && P_1.Count == 0)
		{
			Virtual_A();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type2194_A.field17810_A)
		{
			return true;
		}
		if (method == Type2194_A.field17811_a)
		{
			return true;
		}
		if (method == Type2194_A.field17812_B)
		{
			return true;
		}
		if (method == Type2194_A.field17813_b)
		{
			return true;
		}
		if (method == Type2194_A.field17814_C)
		{
			return true;
		}
		if (method == Type2194_A.field17815_c)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type2195_a.field17822_D)
		{
			field17809_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type2195_a.field17816_A)
		{
			value = VariantUtils.CreateFrom<bool>(Over);
			return true;
		}
		string from;
		if (name == Type2195_a.field17817_a)
		{
			from = Model;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type2195_a.field17818_B)
		{
			from = Who;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type2195_a.field17819_b)
		{
			from = Tag;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type2195_a.field17820_C)
		{
			value = VariantUtils.CreateFrom<Color>(TagColor);
			return true;
		}
		if (name == Type2195_a.field17821_c)
		{
			from = Note;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type2195_a.field17822_D)
		{
			value = VariantUtils.CreateFrom(in field17809_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, Type2195_a.field17822_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type2195_a.field17816_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type2195_a.field17817_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type2195_a.field17818_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type2195_a.field17819_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Color, Type2195_a.field17820_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type2195_a.field17821_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type2195_a.field17822_D, Variant.From(in field17809_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type2195_a.field17822_D, out var value))
		{
			field17809_A = value.As<bool>();
		}
	}
}
