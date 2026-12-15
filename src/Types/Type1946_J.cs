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
using Recovered_r;
using ServisJaya;

namespace Recovered_M;

public class Type1946_J : Type2088_v
{
	public class Type1947_A : Type2089_A
	{
		public static readonly StringName field16677_A = "_Ready";

		public static readonly StringName field16678_a = "Toggle";
	}

	public class Type1948_a : Type2090_a
	{
		public static readonly StringName field16679_A = "Verdict";

		public static readonly StringName field16680_a = "Selected";

		public static readonly StringName field16681_B = "Unavailable";

		public static readonly StringName field16682_b = "DetailButton";

		public static readonly StringName field16683_C = "_panel";

		public static readonly StringName field16684_c = "_slot";
	}

	public class Type1949_B : Type2091_B
	{
	}

	[CompilerGenerated]
	private readonly Type1151_q field16670_A;

	[CompilerGenerated]
	private PcSeverity field16671_A;

	[CompilerGenerated]
	private bool field16672_A;

	[CompilerGenerated]
	private bool field16673_a;

	[CompilerGenerated]
	private Type1446_h field16674_A;

	private readonly PcShopPanel field16675_A;

	private readonly PcSlot field16676_A;

	public Type1151_q Part
	{
		[CompilerGenerated]
		get
		{
			return field16670_A;
		}
	}

	public PcSeverity Verdict
	{
		[CompilerGenerated]
		get
		{
			return field16671_A;
		}
		[CompilerGenerated]
		private set
		{
			field16671_A = value;
		}
	}

	public bool Selected
	{
		[CompilerGenerated]
		get
		{
			return field16672_A;
		}
		[CompilerGenerated]
		private set
		{
			field16672_A = value;
		}
	}

	public bool Unavailable
	{
		[CompilerGenerated]
		get
		{
			return field16673_a;
		}
		[CompilerGenerated]
		private set
		{
			field16673_a = value;
		}
	}

	public Type1446_h DetailButton
	{
		[CompilerGenerated]
		get
		{
			return field16674_A;
		}
		[CompilerGenerated]
		set
		{
			field16674_A = value;
		}
	}

	public Type1946_J(PcShopPanel P_0, Type1151_q P_1, PcSlot P_2)
	{
		field16675_A = P_0;
		field16670_A = P_1;
		field16676_A = P_2;
		field17398_A = 12;
		field17399_a = 8;
		field17400_B = 8;
		field17401_b = 3;
		base.Name = "Part_" + P_1.Id;
		base.SizeFlagsHorizontal = SizeFlags.ExpandFill;
	}

	public override void _Ready()
	{
		Type1218_G sim = Type841_x.Sim;
		Type1151_q part = Part;
		Selected = field16675_A.Parts.Method10881_A(field16676_A)?.Id == part.Id;
		List<Type1128_n> list = field16675_A.Method17096_a(field16676_A, part.Id);
		Verdict = ((list.Count != 0) ? list[0].field11664_A : PcSeverity.Ok);
		bool num = sim.Method12053_a(part);
		bool flag = !sim.Method12049_A(field16676_A);
		Unavailable = field16675_A.Method17097_A(field16676_A, part, out var _);
		bool flag2 = sim.PcS.Spare.Contains(part.Id);
		field17396_A = (Selected ? Type1419_p.field13935_A : Type1419_p.field13936_a);
		if (Selected)
		{
			base.Accent = Type1419_p.field13946_f;
		}
		else if (Verdict == PcSeverity.Block)
		{
			base.Accent = new Color(Type1419_p.field13947_G, 0.7f);
		}
		field17406_B = !Unavailable && !flag && !field16675_A.IsLocked;
		field17408_A = "";
		A(Method17234_A);
		base._Ready();
		if (Type976_p.IsMobile)
		{
			base.MouseFilter = MouseFilterEnum.Pass;
		}
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(12);
		AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		if (Type2049_R.Method17842_A(Type1152_R.Method11071_A(part)))
		{
			hBoxContainer.AddChild(Type1419_p.Method14076_A(Type1152_R.Method11071_A(part), 56f), forceReadableName: false, InternalMode.Disabled);
		}
		else
		{
			hBoxContainer.AddChild(new Type2063_s
			{
				field17311_A = Type1472_V.Kind.Box,
				field17310_A = 52f
			}, forceReadableName: false, InternalMode.Disabled);
		}
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(2);
		vBoxContainer.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		vBoxContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		HBoxContainer hBoxContainer2 = Type1419_p.Method14077_A(8);
		hBoxContainer2.AddChild(Type2049_R.Method17855_A(part.BrandText, new Color(Type1152_R.Method11074_B(part.Brand)), Type1419_p.field13955_K, 15), forceReadableName: false, InternalMode.Disabled);
		Label label = Type1419_p.Method14071_A(part.NameText, 22, Type1419_p.field13939_C, true, HorizontalAlignment.Left);
		label.ClipText = true;
		label.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		hBoxContainer2.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(hBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		Label label2 = Type1419_p.Method14071_A(Type1152_R.Method11075_a(part), 17, Type1419_p.field13940_c, false, HorizontalAlignment.Left);
		label2.ClipText = true;
		vBoxContainer.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer3 = Type1419_p.Method14077_A(6);
		if (field16675_A.Parts.Method10881_A(PcSlot.Mobo) != null || field16676_A == PcSlot.Mobo)
		{
			if (list.Count > 0)
			{
				Type1128_n type1128_n = list[0];
				bool flag3 = type1128_n.field11664_A == PcSeverity.Block;
				hBoxContainer3.AddChild(Type2049_R.Method17855_A(flag3 ? Type870_c.Method6855_b("Tidak bisa dipasang") : Type870_c.Method6855_b("Tidak maksimal"), flag3 ? Type1419_p.field13947_G : Type1419_p.field13950_h, Type1419_p.field13955_K, 15), forceReadableName: false, InternalMode.Disabled);
				Label label3 = Type1419_p.Method14071_A(type1128_n.field11668_B, 16, flag3 ? Type1419_p.field13948_g : Type1419_p.field13940_c, false, HorizontalAlignment.Left);
				label3.ClipText = true;
				label3.SizeFlagsHorizontal = SizeFlags.ExpandFill;
				hBoxContainer3.AddChild(label3, forceReadableName: false, InternalMode.Disabled);
			}
			else if (sim.PcBlocksRefused && field16675_A.Parts.Method10881_A(PcSlot.Mobo) != null && field16676_A != PcSlot.Mobo)
			{
				hBoxContainer3.AddChild(Type2049_R.Method17855_A(Type870_c.Method6855_b("Cocok"), Type1419_p.field13946_f, Type1419_p.field13955_K, 15), forceReadableName: false, InternalMode.Disabled);
			}
		}
		(string, Color)? tuple = field16675_A.Method17098_A(part);
		if (tuple.HasValue)
		{
			(string, Color) valueOrDefault = tuple.GetValueOrDefault();
			hBoxContainer3.AddChild(Type2049_R.Method17855_A(valueOrDefault.Item1, valueOrDefault.Item2, Type1419_p.field13955_K, 15), forceReadableName: false, InternalMode.Disabled);
		}
		if (hBoxContainer3.GetChildCount() > 0)
		{
			vBoxContainer.AddChild(hBoxContainer3, forceReadableName: false, InternalMode.Disabled);
		}
		else
		{
			hBoxContainer3.Free();
		}
		hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer2 = Type1419_p.Method14078_a(4);
		vBoxContainer2.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		long num2 = sim.Method12051_A(part);
		vBoxContainer2.AddChild(Type1419_p.Method14071_A((part.Price == 0L) ? Type870_c.Method6855_b("Gratis") : Type1077_y.Method10139_A(num2), 24, (num2 > part.Price) ? Type1419_p.field13948_g : ((num2 < part.Price) ? Type1419_p.field13946_f : Type1419_p.field13939_C), false, HorizontalAlignment.Right, true), forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer4 = Type1419_p.Method14077_A(4);
		hBoxContainer4.Alignment = BoxContainer.AlignmentMode.End;
		if (num)
		{
			hBoxContainer4.AddChild(Type2049_R.Method17855_A(Type870_c.Method6855_b("Habis hari ini"), Type1419_p.field13947_G, Type1419_p.field13955_K, 14), forceReadableName: false, InternalMode.Disabled);
		}
		else if (flag2)
		{
			hBoxContainer4.AddChild(Type2049_R.Method17855_A(Type870_c.Method6855_b("Ada di gudang"), Type1419_p.field13946_f, Type1419_p.field13955_K, 14), forceReadableName: false, InternalMode.Disabled);
		}
		else if (part.Price > 0)
		{
			hBoxContainer4.AddChild(Type2049_R.Method17855_A(part.Inden ? Type870_c.Method6859_A("Inden · {0} hari", sim.Method12054_A(part, false)) : Type870_c.Method6855_b("Ready · 1 hari"), part.Inden ? Type1419_p.field13950_h : Type1419_p.field13952_i, Type1419_p.field13955_K, 14), forceReadableName: false, InternalMode.Disabled);
		}
		if (Selected)
		{
			hBoxContainer4.AddChild(Type2049_R.Method17855_A(Type870_c.Method6855_b("TERPILIH"), Type1419_p.field13946_f, Type1419_p.field13955_K, 14), forceReadableName: false, InternalMode.Disabled);
		}
		vBoxContainer2.AddChild(hBoxContainer4, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(vBoxContainer2, forceReadableName: false, InternalMode.Disabled);
		if (Unavailable)
		{
			base.Disabled = true;
		}
	}

	private void Method17234_A()
	{
		if (!Unavailable)
		{
			if (!Selected)
			{
				field16675_A.Method17082_A(field16676_A, Part.Id);
			}
			field16675_A.Method17086_G();
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(2)
		{
			new MethodInfo(Type1947_A.field16677_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1947_A.field16678_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1947_A.field16677_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1947_A.field16678_a && P_1.Count == 0)
		{
			Method17234_A();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1947_A.field16677_A)
		{
			return true;
		}
		if (method == Type1947_A.field16678_a)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1948_a.field16679_A)
		{
			Verdict = VariantUtils.ConvertTo<PcSeverity>(in value);
			return true;
		}
		if (name == Type1948_a.field16680_a)
		{
			Selected = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1948_a.field16681_B)
		{
			Unavailable = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type1948_a.field16682_b)
		{
			DetailButton = VariantUtils.ConvertTo<Type1446_h>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1948_a.field16679_A)
		{
			value = VariantUtils.CreateFrom<PcSeverity>(Verdict);
			return true;
		}
		bool from;
		if (name == Type1948_a.field16680_a)
		{
			from = Selected;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1948_a.field16681_B)
		{
			from = Unavailable;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type1948_a.field16682_b)
		{
			value = VariantUtils.CreateFrom<Type1446_h>(DetailButton);
			return true;
		}
		if (name == Type1948_a.field16683_C)
		{
			value = VariantUtils.CreateFrom(in field16675_A);
			return true;
		}
		if (name == Type1948_a.field16684_c)
		{
			value = VariantUtils.CreateFrom(in field16676_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Int, Type1948_a.field16679_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1948_a.field16680_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1948_a.field16681_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1948_a.field16682_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1948_a.field16683_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type1948_a.field16684_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1948_a.field16679_A, Variant.From<PcSeverity>(Verdict));
		P_0.AddProperty(Type1948_a.field16680_a, Variant.From<bool>(Selected));
		P_0.AddProperty(Type1948_a.field16681_B, Variant.From<bool>(Unavailable));
		P_0.AddProperty(Type1948_a.field16682_b, Variant.From<Type1446_h>(DetailButton));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1948_a.field16679_A, out var value))
		{
			Verdict = value.As<PcSeverity>();
		}
		if (P_0.TryGetProperty(Type1948_a.field16680_a, out var value2))
		{
			Selected = value2.As<bool>();
		}
		if (P_0.TryGetProperty(Type1948_a.field16681_B, out var value3))
		{
			Unavailable = value3.As<bool>();
		}
		if (P_0.TryGetProperty(Type1948_a.field16682_b, out var value4))
		{
			DetailButton = value4.As<Type1446_h>();
		}
	}
}
