using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_b;
using Recovered_c;
using ServisJaya;

namespace Recovered_G;

public class Type616_X : Type1441_S
{
	public class Type617_A : Type1442_A
	{
		public static readonly StringName field5504_A = "_Ready";
	}

	public class Type618_a : Type1443_a
	{
		public static readonly StringName field5505_A = "_game";
	}

	public class Type619_B : Type1444_B
	{
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct Type620_b
	{
		public Type616_X field5506_A;

		public VBoxContainer field5507_A;
	}

	private SoftGame field5502_A;

	[CompilerGenerated]
	private readonly List<string> field5503_A = new List<string>();

	private static float Width
	{
		get
		{
			if (!Type976_p.IsMobile)
			{
				return 452f;
			}
			return 356f;
		}
	}

	public List<string> Lines
	{
		[CompilerGenerated]
		get
		{
			return field5503_A;
		}
	}

	public Type616_X()
		: this(null)
	{
	}

	public Type616_X(SoftGame P_0)
	{
		field5502_A = P_0;
		base.Name = "SoftCard";
		field14050_A = false;
		field14051_a = false;
		field14054_A = 18;
		base.CustomMinimumSize = new Vector2(Width, 0f);
		base.MouseFilter = MouseFilterEnum.Ignore;
	}

	public override void _Ready()
	{
		Type620_b type620_b = default(Type620_b);
		type620_b.field5506_A = this;
		base._Ready();
		type620_b.field5507_A = Type1419_p.Method14078_a(5);
		type620_b.field5507_A.MouseFilter = MouseFilterEnum.Ignore;
		AddChild(type620_b.field5507_A, forceReadableName: false, InternalMode.Disabled);
		Type1172_w type1172_w = field5502_A?.Job;
		if (type1172_w == null)
		{
			return;
		}
		Type1099_G diff = field5502_A.Diff;
		string text = field5502_A.Ctx?.Ticket?.Customer?.Name;
		Method4634_A(string.IsNullOrEmpty(text) ? Type870_c.Method6855_b("PESANAN") : Type870_c.Method6859_A("PESANAN {0}", text.ToUpperInvariant()), 24, Type1419_p.field13939_C, true, ref type620_b);
		Method4634_A("\"" + Type870_c.Method6855_b((diff.SoftNeeds >= 2) ? type1172_w.Profile.Vague : type1172_w.Profile.Story) + "\"", 20, Type1419_p.field13939_C, false, ref type620_b);
		if (type1172_w.Wish)
		{
			Method4634_A("\"" + Type870_c.Method6855_b(type1172_w.Profile.Wish) + "\"", 20, Type1419_p.field13948_g, false, ref type620_b);
		}
		if (diff.SoftNeeds < 2)
		{
			SoftNeed[] needs = type1172_w.Profile.Needs;
			foreach (SoftNeed softNeed in needs)
			{
				Method4634_A("• " + Type870_c.Method6855_b(Type1173_X.Method11280_A(softNeed)), 21, Type1419_p.field13939_C, true, ref type620_b);
			}
		}
		type620_b.field5507_A.AddChild(Type1419_p.Method14081_a(), forceReadableName: false, InternalMode.Disabled);
		if (!type1172_w.Reinstall)
		{
			Method4634_A(Type870_c.Method6859_A("Laptop baru: {0}, RAM {1} GB", Type1173_X.Method11281_A(SoftPlat.J11).Name, type1172_w.Ram), 19, Type1419_p.field13940_c, false, ref type620_b);
		}
		else if (diff.SoftSpec)
		{
			Method4634_A(Type870_c.Method6859_A("Laptop: RAM {0} GB", type1172_w.Ram), 21, Type1419_p.field13939_C, true, ref type620_b);
		}
		else
		{
			Method4634_A(Type870_c.Method6855_b("RAM laptop: baca di layar BIOS."), 19, Type1419_p.field13940_c, false, ref type620_b);
		}
		if (type1172_w.Reinstall)
		{
			Method4634_A(Type870_c.Method6859_A("Data di drive D ({0} GB) jangan sampai hilang.", type1172_w.DataGb), 19, Type1419_p.field13948_g, false, ref type620_b);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(1)
		{
			new MethodInfo(Type617_A.field5504_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type617_A.field5504_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type617_A.field5504_A)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type618_a.field5505_A)
		{
			field5502_A = VariantUtils.ConvertTo<SoftGame>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type618_a.field5505_A)
		{
			value = VariantUtils.CreateFrom(in field5502_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type618_a.field5505_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type618_a.field5505_A, Variant.From(in field5502_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type618_a.field5505_A, out var value))
		{
			field5502_A = value.As<SoftGame>();
		}
	}

	[CompilerGenerated]
	private void Method4634_A(string P_0, int P_1, Color P_2, bool P_3, ref Type620_b P_4)
	{
		Label label = Type1419_p.Method14071_A(P_0, P_1, P_2, !P_3, HorizontalAlignment.Left, P_3);
		label.AutowrapMode = TextServer.AutowrapMode.WordSmart;
		label.CustomMinimumSize = new Vector2(Width - (float)(2 * field14054_A), 0f);
		P_4.field5507_A.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		Lines.Add(P_0);
	}
}
