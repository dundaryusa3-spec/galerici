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

public class Type2198_I : Type2188_E
{
	public class Type2199_A : Type2189_A
	{
		public static readonly StringName field17827_A = "Build";

		public static readonly StringName field17828_a = "Hand";

		public static readonly StringName field17829_B = "OnClosed";
	}

	public class Type2200_a : Type2190_a
	{
		public static readonly StringName field17830_A = "Gift";

		public static readonly StringName field17831_a = "Model";

		public static readonly StringName field17832_B = "Who";

		public static readonly StringName field17833_b = "Tag";

		public static readonly StringName field17834_C = "TagColor";

		public static readonly StringName field17835_c = "Note";

		public static readonly StringName field17836_D = "_met";
	}

	public class Type2201_B : Type2191_B
	{
	}

	private bool field17825_A;

	[CompilerGenerated]
	private VlogGift field17826_A;

	public VlogGift Gift
	{
		[CompilerGenerated]
		get
		{
			return field17826_A;
		}
		[CompilerGenerated]
		private set
		{
			field17826_A = value;
		}
	}

	protected override string Model => "res://assets/models/chars/char_wongbaim.glb";

	protected override string Who => "Wong Baim";

	protected override string Tag => Type870_c.Method6855_b("LAGI NGEVLOG");

	protected override Color TagColor => Type1419_p.field13948_g;

	protected override string Note => Type870_c.Method6855_b("Wong Baim merekam di trotoar depan toko sambil bicara ke HP-nya. Ia tidak masuk: kamu yang keluar menemuinya.");

	protected override void Virtual_A(VBoxContainer P_0)
	{
		Type1218_G sim = Type841_x.Sim;
		if (sim == null || !sim.VlogHere)
		{
			Type2049_R.Method17870_A(this, 0.05f, base.Method14116_C);
			return;
		}
		field13974_a = true;
		Method18552_a(P_0);
		Method18553_A(Type870_c.Method6855_b("Halo, guys! Balik lagi sama gue, Wong Baim. Nah, ini dia nih yang punya tokonya!"), Method18554_A(delegate
		{
			Method18553_A(Type870_c.Method6855_b("Gue denger servisan di sini jujur dan rapi. Makanya gue mampir, sekalian ngonten."), Method18554_A(Method18607_B));
		}));
	}

	private void Method18607_B()
	{
		Type1218_G sim = Type841_x.Sim;
		Gift = sim?.Method12481_Bm() ?? VlogGift.Gone;
		switch (Gift)
		{
		case VlogGift.Code:
			field17825_A = true;
			Type841_x.Audio?.Method561_A("paper_rustle", -4f);
			Method18553_A(Type870_c.Method6859_A("Nih, kartu dari gue. Kodenya {0}. Gratis, nggak pake biaya apa-apa. Tukerin di surat yang dibawa kurir, ya.", sim.VlogS.Code), Method18554_A(delegate
			{
				Method18553_A(Type870_c.Method6855_b("Inget ya: tim gue nggak pernah minta uang. Kalau ada yang minta, itu bukan dari gue. Oke guys, lanjut!"), (Type870_c.Method6855_b("Tutup"), BtnStyle.Yellow, null, true, base.Method14116_C));
			}));
			break;
		case VlogGift.Kept:
			field17825_A = true;
			Method18553_A(Type870_c.Method6859_A("Lho, kartu yang kemarin belum dipake? Masih berlaku, kok: {0}. Tinggal tunggu surat dari kurir.", sim.VlogS.Code), (Type870_c.Method6855_b("Tutup"), BtnStyle.Yellow, null, true, base.Method14116_C));
			break;
		case VlogGift.Friend:
			field17825_A = true;
			Method18553_A(Type870_c.Method6855_b("Wah, plakatnya udah dipajang! Mantap. Sehat terus tokonya, ya. Oke guys, lanjut!"), (Type870_c.Method6855_b("Tutup"), BtnStyle.Yellow, null, true, base.Method14116_C));
			break;
		default:
			Method14116_C();
			break;
		}
	}

	protected override void Virtual_A()
	{
		if (field17825_A)
		{
			Type841_x.Sim?.Method12482_BN();
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(Type2199_A.field17827_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null),
			new MethodInfo(Type2199_A.field17828_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type2199_A.field17829_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type2199_A.field17827_A && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2199_A.field17828_a && P_1.Count == 0)
		{
			Method18607_B();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2199_A.field17829_B && P_1.Count == 0)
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
		if (method == Type2199_A.field17827_A)
		{
			return true;
		}
		if (method == Type2199_A.field17828_a)
		{
			return true;
		}
		if (method == Type2199_A.field17829_B)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type2200_a.field17830_A)
		{
			Gift = VariantUtils.ConvertTo<VlogGift>(in value);
			return true;
		}
		if (name == Type2200_a.field17836_D)
		{
			field17825_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type2200_a.field17830_A)
		{
			value = VariantUtils.CreateFrom<VlogGift>(Gift);
			return true;
		}
		string from;
		if (name == Type2200_a.field17831_a)
		{
			from = Model;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type2200_a.field17832_B)
		{
			from = Who;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type2200_a.field17833_b)
		{
			from = Tag;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type2200_a.field17834_C)
		{
			value = VariantUtils.CreateFrom<Color>(TagColor);
			return true;
		}
		if (name == Type2200_a.field17835_c)
		{
			from = Note;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type2200_a.field17836_D)
		{
			value = VariantUtils.CreateFrom(in field17825_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, Type2200_a.field17836_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type2200_a.field17830_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type2200_a.field17831_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type2200_a.field17832_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type2200_a.field17833_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Color, Type2200_a.field17834_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type2200_a.field17835_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type2200_a.field17830_A, Variant.From<VlogGift>(Gift));
		P_0.AddProperty(Type2200_a.field17836_D, Variant.From(in field17825_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type2200_a.field17830_A, out var value))
		{
			Gift = value.As<VlogGift>();
		}
		if (P_0.TryGetProperty(Type2200_a.field17836_D, out var value2))
		{
			field17825_A = value2.As<bool>();
		}
	}

	[CompilerGenerated]
	private void Method18618_b()
	{
		Method18553_A(Type870_c.Method6855_b("Gue denger servisan di sini jujur dan rapi. Makanya gue mampir, sekalian ngonten."), Method18554_A(Method18607_B));
	}

	[CompilerGenerated]
	private void Method18619_C()
	{
		Method18553_A(Type870_c.Method6855_b("Inget ya: tim gue nggak pernah minta uang. Kalau ada yang minta, itu bukan dari gue. Oke guys, lanjut!"), (Type870_c.Method6855_b("Tutup"), BtnStyle.Yellow, null, true, base.Method14116_C));
	}
}
