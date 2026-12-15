using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_A;
using Recovered_B;
using Recovered_c;
using Recovered_k;
using ServisJaya;

namespace Recovered_f;

public class Type377_H : Type1441_S
{
	public class Type378_A : Type1442_A
	{
		public static readonly StringName field3274_A = "_Ready";

		public static readonly StringName field3275_a = "Refresh";
	}

	public class Type379_a : Type1443_a
	{
		public static readonly StringName field3276_A = "Button";

		public static readonly StringName field3277_a = "_game";

		public static readonly StringName field3278_B = "_title";

		public static readonly StringName field3279_b = "_big";

		public static readonly StringName field3280_C = "_note";

		public static readonly StringName field3281_c = "_keys";
	}

	public class Type380_B : Type1444_B
	{
	}

	private PasteGame field3268_A;

	private Label field3269_A;

	private Label field3270_a;

	private Label field3271_B;

	private Control field3272_A;

	[CompilerGenerated]
	private Type1446_h field3273_A;

	public Type1446_h Button
	{
		[CompilerGenerated]
		get
		{
			return field3273_A;
		}
		[CompilerGenerated]
		private set
		{
			field3273_A = value;
		}
	}

	public Type377_H()
		: this(null)
	{
	}

	public Type377_H(PasteGame P_0)
	{
		field3268_A = P_0;
		field14050_A = false;
		field14051_a = false;
		field14054_A = 20;
		base.CustomMinimumSize = new Vector2(452f, 0f);
		base.MouseFilter = MouseFilterEnum.Stop;
	}

	public override void _Ready()
	{
		base._Ready();
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(6);
		vBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
		AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		field3269_A = Type1419_p.Method14071_A("", 30, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true);
		vBoxContainer.AddChild(field3269_A, forceReadableName: false, InternalMode.Disabled);
		field3270_a = Type1419_p.Method14071_A("", 44, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true);
		vBoxContainer.AddChild(field3270_a, forceReadableName: false, InternalMode.Disabled);
		field3271_B = Type1419_p.Method14071_A("", 22, Type1419_p.field13940_c, true, HorizontalAlignment.Left);
		field3271_B.AutowrapMode = TextServer.AutowrapMode.WordSmart;
		vBoxContainer.AddChild(field3271_B, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Type1419_p.Method14080_A(0f, 2f), forceReadableName: false, InternalMode.Disabled);
		Button = Type1419_p.Method14075_A("", BtnStyle.Yellow, 30, delegate
		{
			if (field3268_A != null)
			{
				if (field3268_A.State == PasteGame.Stage.Clean)
				{
					field3268_A.Method2810_d();
				}
				else
				{
					field3268_A.Method2815_F();
				}
			}
		});
		Button.Name = "PasteButton";
		Button.CustomMinimumSize = new Vector2(0f, 88f);
		vBoxContainer.AddChild(Button, forceReadableName: false, InternalMode.Disabled);
		if (!Type976_p.IsMobile)
		{
			field3272_A = Type1419_p.Method14074_A("[center]" + BenchHud.Method873_a(Type870_c.Method6855_b("[Spasi] Lanjut")) + "[/center]", 22);
			vBoxContainer.AddChild(field3272_A, forceReadableName: false, InternalMode.Disabled);
		}
		Method2860_A();
	}

	public void Method2860_A()
	{
		if (field3268_A == null || field3270_a == null || !GodotObject.IsInstanceValid(field3270_a))
		{
			return;
		}
		if (field3268_A.State == PasteGame.Stage.Dose)
		{
			field3269_A.Text = Type870_c.Method6855_b("PASTA BARU");
			Button.Text = Type870_c.Method6855_b("Pasang Pendingin");
			if (field3268_A.Gauge)
			{
				bool flag = field3268_A.Amount < field3268_A.ZoneLo;
				bool flag2 = field3268_A.Amount > field3268_A.ZoneHi;
				field3270_a.Text = ((field3268_A.Amount <= 0f) ? Type870_c.Method6855_b("Belum ada") : (flag ? Type870_c.Method6855_b("KURANG") : (flag2 ? Type870_c.Method6855_b("KEBANYAKAN") : Type870_c.Method6855_b("PAS"))));
				field3270_a.AddThemeColorOverride("font_color", (field3268_A.Amount <= 0f) ? Type1419_p.field13939_C : (flag ? Type1419_p.field13950_h : (flag2 ? Type1419_p.field13948_g : Type1419_p.field13946_f)));
				field3271_B.Text = Type870_c.Method6855_b("Tahan di tengah chip, lepas di zona PAS.");
			}
			else
			{
				field3270_a.Text = Type870_c.Method6855_b("Takar sendiri");
				field3270_a.AddThemeColorOverride("font_color", Type1419_p.field13939_C);
				field3271_B.Text = Type870_c.Method6855_b("Seukuran kacang polong: tetesnya sepertiga lebar chip.");
			}
		}
		else
		{
			field3269_A.Text = Type870_c.Method6855_b("PASTA LAMA");
			Button.Text = Type870_c.Method6855_b("Sudah Bersih");
			if (field3268_A.Subtle)
			{
				field3270_a.Text = Type870_c.Method6855_b("Periksa sendiri");
				field3270_a.AddThemeColorOverride("font_color", Type1419_p.field13939_C);
				field3271_B.Text = Type870_c.Method6855_b("Chip yang bersih mengilap seperti cermin. Selaput tipis pun masih pasta lama.");
			}
			else
			{
				int num = Mathf.RoundToInt((1f - field3268_A.Residue) * 100f);
				field3270_a.Text = Type870_c.Method6859_A("Bersih {0}%", num);
				field3270_a.AddThemeColorOverride("font_color", (num >= 100) ? Type1419_p.field13946_f : Type1419_p.field13939_C);
				field3271_B.Text = ((num >= 100) ? Type870_c.Method6855_b("Chip sudah mengilap.") : Type870_c.Method6855_b("Gosok sampai tidak ada yang tersisa."));
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(2)
		{
			new MethodInfo(Type378_A.field3274_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type378_A.field3275_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type378_A.field3274_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type378_A.field3275_a && P_1.Count == 0)
		{
			Method2860_A();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type378_A.field3274_A)
		{
			return true;
		}
		if (method == Type378_A.field3275_a)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type379_a.field3276_A)
		{
			Button = VariantUtils.ConvertTo<Type1446_h>(in value);
			return true;
		}
		if (name == Type379_a.field3277_a)
		{
			field3268_A = VariantUtils.ConvertTo<PasteGame>(in value);
			return true;
		}
		if (name == Type379_a.field3278_B)
		{
			field3269_A = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type379_a.field3279_b)
		{
			field3270_a = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type379_a.field3280_C)
		{
			field3271_B = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type379_a.field3281_c)
		{
			field3272_A = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type379_a.field3276_A)
		{
			value = VariantUtils.CreateFrom<Type1446_h>(Button);
			return true;
		}
		if (name == Type379_a.field3277_a)
		{
			value = VariantUtils.CreateFrom(in field3268_A);
			return true;
		}
		if (name == Type379_a.field3278_B)
		{
			value = VariantUtils.CreateFrom(in field3269_A);
			return true;
		}
		if (name == Type379_a.field3279_b)
		{
			value = VariantUtils.CreateFrom(in field3270_a);
			return true;
		}
		if (name == Type379_a.field3280_C)
		{
			value = VariantUtils.CreateFrom(in field3271_B);
			return true;
		}
		if (name == Type379_a.field3281_c)
		{
			value = VariantUtils.CreateFrom(in field3272_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type379_a.field3277_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type379_a.field3278_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type379_a.field3279_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type379_a.field3280_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type379_a.field3281_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type379_a.field3276_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type379_a.field3276_A, Variant.From<Type1446_h>(Button));
		P_0.AddProperty(Type379_a.field3277_a, Variant.From(in field3268_A));
		P_0.AddProperty(Type379_a.field3278_B, Variant.From(in field3269_A));
		P_0.AddProperty(Type379_a.field3279_b, Variant.From(in field3270_a));
		P_0.AddProperty(Type379_a.field3280_C, Variant.From(in field3271_B));
		P_0.AddProperty(Type379_a.field3281_c, Variant.From(in field3272_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type379_a.field3276_A, out var value))
		{
			Button = value.As<Type1446_h>();
		}
		if (P_0.TryGetProperty(Type379_a.field3277_a, out var value2))
		{
			field3268_A = value2.As<PasteGame>();
		}
		if (P_0.TryGetProperty(Type379_a.field3278_B, out var value3))
		{
			field3269_A = value3.As<Label>();
		}
		if (P_0.TryGetProperty(Type379_a.field3279_b, out var value4))
		{
			field3270_a = value4.As<Label>();
		}
		if (P_0.TryGetProperty(Type379_a.field3280_C, out var value5))
		{
			field3271_B = value5.As<Label>();
		}
		if (P_0.TryGetProperty(Type379_a.field3281_c, out var value6))
		{
			field3272_A = value6.As<Control>();
		}
	}

	[CompilerGenerated]
	private void Method2869_a()
	{
		if (field3268_A != null)
		{
			if (field3268_A.State == PasteGame.Stage.Clean)
			{
				field3268_A.Method2810_d();
			}
			else
			{
				field3268_A.Method2815_F();
			}
		}
	}
}
