using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_A;
using Recovered_B;
using Recovered_a;
using Recovered_c;
using Recovered_k;
using ServisJaya;

namespace Recovered_G;

public class Type526_E : Type1441_S
{
	public class Type527_A : Type1442_A
	{
		public static readonly StringName field4744_A = "_Ready";

		public static readonly StringName field4745_a = "Refresh";

		public static readonly StringName field4746_B = "Detach";
	}

	public class Type528_a : Type1443_a
	{
		public static readonly StringName field4747_A = "MarkButton";

		public static readonly StringName field4748_a = "_game";

		public static readonly StringName field4749_B = "_table";
	}

	public class Type529_B : Type1444_B
	{
	}

	private ScopeGame field4741_A;

	private Type530_H field4742_A;

	[CompilerGenerated]
	private Type1446_h field4743_A;

	public Type1446_h MarkButton
	{
		[CompilerGenerated]
		get
		{
			return field4743_A;
		}
		[CompilerGenerated]
		private set
		{
			field4743_A = value;
		}
	}

	public static string HealthyText => Type870_c.Method6859_A("{0} kotak di atas, {1} di bawah", 2f.ToString("0", CultureInfo.InvariantCulture), 2f.ToString("0", CultureInfo.InvariantCulture));

	public Type526_E()
		: this(null)
	{
	}

	public Type526_E(ScopeGame P_0)
	{
		field4741_A = P_0;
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
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(8);
		hBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
		Label label = Type1419_p.Method14071_A(Type870_c.Method6855_b("SKEMA SINYAL"), 33, Type1419_p.field13939_C, false, HorizontalAlignment.Left, true);
		label.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		hBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		Label label2 = Type1419_p.Method14071_A(field4741_A?.ShapeName ?? "", 23, Type1419_p.field13940_c, true, HorizontalAlignment.Left);
		label2.SizeFlagsVertical = SizeFlags.ShrinkEnd;
		hBoxContainer.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		Label label3 = Type1419_p.Method14071_A(Type870_c.Method6859_A("Sehat: {0} dari garis tengah", HealthyText), 21, Type1419_p.field13940_c, true, HorizontalAlignment.Left);
		label3.Name = "HealthySize";
		vBoxContainer.AddChild(label3, forceReadableName: false, InternalMode.Disabled);
		field4742_A = new Type530_H(field4741_A);
		vBoxContainer.AddChild(field4742_A, forceReadableName: false, InternalMode.Disabled);
		string text2;
		if (!Type976_p.IsMobile)
		{
			string text = Type870_c.Method6855_b("[LMB] Tempel probe   [RMB] Tandai Rusak\n[↑][↓] tinggi   [←][→] lebar");
			ScopeGame scopeGame = field4741_A;
			text2 = text + ((scopeGame != null && scopeGame.NeedsTrigger) ? "   [W][S] trigger" : "");
		}
		else
		{
			text2 = Type870_c.Method6855_b("[Ketuk] titik uji, lalu setel di panel kanan");
		}
		string text3 = text2;
		vBoxContainer.AddChild(Type1419_p.Method14074_A("[center]" + BenchHud.Method873_a(text3) + "[/center]", 24), forceReadableName: false, InternalMode.Disabled);
		MarkButton = Type1419_p.Method14075_A(Type870_c.Method6855_b("Tandai Rusak"), BtnStyle.Red, 30, delegate
		{
			field4741_A?.Method3911_E();
		});
		MarkButton.Name = "MarkButton";
		MarkButton.CustomMinimumSize = new Vector2(0f, Type976_p.IsMobile ? 92 : 64);
		vBoxContainer.AddChild(MarkButton, forceReadableName: false, InternalMode.Disabled);
	}

	public void Method3951_A()
	{
		field4742_A?.QueueRedraw();
	}

	public Rect2? Method3952_A(ScopeGame.Type521_C P_0)
	{
		if (field4742_A == null || !GodotObject.IsInstanceValid(field4742_A) || !field4742_A.IsVisibleInTree() || field4741_A == null)
		{
			return null;
		}
		int num = -1;
		for (int i = 0; i < field4741_A.Points.Count; i++)
		{
			if (field4741_A.Points[i] == P_0)
			{
				num = i;
			}
		}
		if (num < 0)
		{
			return null;
		}
		Transform2D globalTransformWithCanvas = field4742_A.GetGlobalTransformWithCanvas();
		Rect2 rect = field4742_A.Method3971_A(num);
		return new Rect2(globalTransformWithCanvas * rect.Position, rect.Size * new Vector2(globalTransformWithCanvas.X.Length(), globalTransformWithCanvas.Y.Length()));
	}

	internal void Method3953_a()
	{
		field4741_A = null;
		field4742_A?.Method3970_A();
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(3)
		{
			new MethodInfo(Type527_A.field4744_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type527_A.field4745_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type527_A.field4746_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type527_A.field4744_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type527_A.field4745_a && P_1.Count == 0)
		{
			Method3951_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type527_A.field4746_B && P_1.Count == 0)
		{
			Method3953_a();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type527_A.field4744_A)
		{
			return true;
		}
		if (method == Type527_A.field4745_a)
		{
			return true;
		}
		if (method == Type527_A.field4746_B)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type528_a.field4747_A)
		{
			MarkButton = VariantUtils.ConvertTo<Type1446_h>(in value);
			return true;
		}
		if (name == Type528_a.field4748_a)
		{
			field4741_A = VariantUtils.ConvertTo<ScopeGame>(in value);
			return true;
		}
		if (name == Type528_a.field4749_B)
		{
			field4742_A = VariantUtils.ConvertTo<Type530_H>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type528_a.field4747_A)
		{
			value = VariantUtils.CreateFrom<Type1446_h>(MarkButton);
			return true;
		}
		if (name == Type528_a.field4748_a)
		{
			value = VariantUtils.CreateFrom(in field4741_A);
			return true;
		}
		if (name == Type528_a.field4749_B)
		{
			value = VariantUtils.CreateFrom(in field4742_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type528_a.field4748_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type528_a.field4749_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type528_a.field4747_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type528_a.field4747_A, Variant.From<Type1446_h>(MarkButton));
		P_0.AddProperty(Type528_a.field4748_a, Variant.From(in field4741_A));
		P_0.AddProperty(Type528_a.field4749_B, Variant.From(in field4742_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type528_a.field4747_A, out var value))
		{
			MarkButton = value.As<Type1446_h>();
		}
		if (P_0.TryGetProperty(Type528_a.field4748_a, out var value2))
		{
			field4741_A = value2.As<ScopeGame>();
		}
		if (P_0.TryGetProperty(Type528_a.field4749_B, out var value3))
		{
			field4742_A = value3.As<Type530_H>();
		}
	}

	[CompilerGenerated]
	private void Method3962_B()
	{
		field4741_A?.Method3911_E();
	}
}
