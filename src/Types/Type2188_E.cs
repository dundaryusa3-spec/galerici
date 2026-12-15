using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_D;
using Recovered_c;
using Recovered_k;
using Recovered_m;
using ServisJaya;

namespace Recovered_S;

public abstract class Type2188_E : Type2110_U
{
	public class Type2189_A : Type2111_A
	{
		public static readonly StringName field17796_A = "BuildSheet";

		public static readonly StringName field17797_a = "Press";
	}

	public class Type2190_a : Type2112_a
	{
		public static readonly StringName field17798_A = "Line";

		public static readonly StringName field17799_a = "Model";

		public static readonly StringName field17800_B = "Who";

		public static readonly StringName field17801_b = "Tag";

		public static readonly StringName field17802_C = "TagColor";

		public static readonly StringName field17803_c = "Note";

		public static readonly StringName field17804_D = "_line";

		public static readonly StringName field17805_d = "_foot";
	}

	public class Type2191_B : Type2113_B
	{
	}

	private Label field17793_A;

	private Control field17794_A;

	[CompilerGenerated]
	private readonly List<Type1446_h> field17795_A = new List<Type1446_h>();

	public string Line => field17793_A?.Text ?? "";

	public List<Type1446_h> Buttons
	{
		[CompilerGenerated]
		get
		{
			return field17795_A;
		}
	}

	protected abstract string Model { get; }

	protected abstract string Who { get; }

	protected abstract string Tag { get; }

	protected abstract Color TagColor { get; }

	protected abstract string Note { get; }

	protected Type2188_E()
	{
		field13976_A = 960f;
		field13975_B = false;
		field13979_A = "paper_rustle";
	}

	protected void Method18552_a(VBoxContainer P_0)
	{
		P_0.AddThemeConstantOverride("separation", 14);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(26);
		P_0.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(10);
		vBoxContainer.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		if (Type2049_R.Method17842_A(Model))
		{
			vBoxContainer.AddChild(new Type1959_o(Model, Who, new Vector2(200f, 236f), Portrait3D.Method17248_A(3))
			{
				field16761_A = -2f
			}, forceReadableName: false, InternalMode.Disabled);
		}
		else
		{
			vBoxContainer.AddChild(new Type2063_s
			{
				field17311_A = Type1472_V.Kind.Person,
				field17310_A = 150f
			}, forceReadableName: false, InternalMode.Disabled);
		}
		PanelContainer panelContainer = Type2049_R.Method17855_A(Tag, TagColor, Type1419_p.field13955_K, 16);
		panelContainer.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
		vBoxContainer.AddChild(panelContainer, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		VBoxContainer vBoxContainer2 = Type1419_p.Method14078_a(12);
		vBoxContainer2.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		vBoxContainer2.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		Label label = Type1419_p.Method14073_A(Note, 21, Type1419_p.field13940_c);
		label.CustomMinimumSize = new Vector2(540f, 0f);
		vBoxContainer2.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer2.AddChild(Type2049_R.Method17872_A(8f, new Color(Type1419_p.field13939_C, 0.18f)), forceReadableName: false, InternalMode.Disabled);
		field17793_A = Type1419_p.Method14073_A("", 27, Type1419_p.field13939_C, true);
		field17793_A.Name = "TalkLine";
		field17793_A.CustomMinimumSize = new Vector2(540f, 150f);
		field17793_A.VerticalAlignment = VerticalAlignment.Center;
		vBoxContainer2.AddChild(field17793_A, forceReadableName: false, InternalMode.Disabled);
		field17794_A = new Control
		{
			CustomMinimumSize = new Vector2(0f, 108f)
		};
		vBoxContainer2.AddChild(field17794_A, forceReadableName: false, InternalMode.Disabled);
		hBoxContainer.AddChild(vBoxContainer2, forceReadableName: false, InternalMode.Disabled);
	}

	protected void Method18553_A(string P_0, params (string Label, BtnStyle Style, string Hint, bool Enabled, Action Act)[] answers)
	{
		field17793_A.Text = "\"" + P_0 + "\"";
		foreach (Node child in field17794_A.GetChildren())
		{
			field17794_A.RemoveChild(child);
			child.QueueFree();
		}
		Buttons.Clear();
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(16);
		hBoxContainer.Alignment = BoxContainer.AlignmentMode.End;
		Type1419_p.Method14083_A(hBoxContainer);
		for (int i = 0; i < answers.Length; i++)
		{
			(string, BtnStyle, string, bool, Action) tuple = answers[i];
			VBoxContainer vBoxContainer = Type1419_p.Method14078_a(4);
			vBoxContainer.SizeFlagsVertical = (SizeFlags)((tuple.Item3 == null) ? 4 : 0);
			Action field17806_A = tuple.Item5;
			Type1446_h type1446_h = Type1419_p.Method14075_A(tuple.Item1, tuple.Item2, 24, delegate
			{
				if (!base.IsClosing)
				{
					field17806_A();
				}
			});
			type1446_h.Name = "Answer" + Buttons.Count;
			type1446_h.Disabled = !tuple.Item4;
			type1446_h.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
			vBoxContainer.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
			Buttons.Add(type1446_h);
			if (tuple.Item3 != null)
			{
				Label label = Type1419_p.Method14073_A(tuple.Item3, 18, Type1419_p.field13940_c);
				label.HorizontalAlignment = HorizontalAlignment.Center;
				label.CustomMinimumSize = new Vector2(250f, 0f);
				vBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
			}
			hBoxContainer.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		}
		field17794_A.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
	}

	protected (string, BtnStyle, string, bool, Action) Method18554_A(Action P_0)
	{
		return (Type870_c.Method6855_b("Lanjut"), BtnStyle.Yellow, null, true, P_0);
	}

	public bool Method18555_A(int P_0)
	{
		if (P_0 < 0 || P_0 >= Buttons.Count || Buttons[P_0].Disabled || base.IsClosing)
		{
			return false;
		}
		Buttons[P_0].EmitSignal(BaseButton.SignalName.Pressed);
		return true;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(2)
		{
			new MethodInfo(Type2189_A.field17796_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "body", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("VBoxContainer"), exported: false)
			}, null),
			new MethodInfo(Type2189_A.field17797_a, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type2189_A.field17796_A && P_1.Count == 1)
		{
			Method18552_a(VariantUtils.ConvertTo<VBoxContainer>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type2189_A.field17797_a && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method18555_A(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type2189_A.field17796_A)
		{
			return true;
		}
		if (method == Type2189_A.field17797_a)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type2190_a.field17804_D)
		{
			field17793_A = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type2190_a.field17805_d)
		{
			field17794_A = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		string from;
		if (name == Type2190_a.field17798_A)
		{
			from = Line;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type2190_a.field17799_a)
		{
			from = Model;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type2190_a.field17800_B)
		{
			from = Who;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type2190_a.field17801_b)
		{
			from = Tag;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type2190_a.field17802_C)
		{
			value = VariantUtils.CreateFrom<Color>(TagColor);
			return true;
		}
		if (name == Type2190_a.field17803_c)
		{
			from = Note;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type2190_a.field17804_D)
		{
			value = VariantUtils.CreateFrom(in field17793_A);
			return true;
		}
		if (name == Type2190_a.field17805_d)
		{
			value = VariantUtils.CreateFrom(in field17794_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type2190_a.field17804_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type2190_a.field17805_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type2190_a.field17798_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type2190_a.field17799_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type2190_a.field17800_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type2190_a.field17801_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Color, Type2190_a.field17802_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type2190_a.field17803_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type2190_a.field17804_D, Variant.From(in field17793_A));
		P_0.AddProperty(Type2190_a.field17805_d, Variant.From(in field17794_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type2190_a.field17804_D, out var value))
		{
			field17793_A = value.As<Label>();
		}
		if (P_0.TryGetProperty(Type2190_a.field17805_d, out var value2))
		{
			field17794_A = value2.As<Control>();
		}
	}
}
