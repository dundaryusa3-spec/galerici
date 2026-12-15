using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_a;
using Recovered_c;
using Recovered_k;
using ServisJaya;

namespace Recovered_D;

public class Type1689_d : PanelContainer
{
	public class Type1690_A : MethodName
	{
	}

	public class Type1691_a : PropertyName
	{
		public static readonly StringName field15142_A = "Text";

		public static readonly StringName field15143_a = "Closing";
	}

	public class Type1692_B : SignalName
	{
	}

	[CompilerGenerated]
	private Action field15138_A;

	[CompilerGenerated]
	private Action field15139_a;

	[CompilerGenerated]
	private readonly string field15140_A;

	[CompilerGenerated]
	private readonly bool field15141_A;

	public string Text
	{
		[CompilerGenerated]
		get
		{
			return field15140_A;
		}
	}

	public bool Closing
	{
		[CompilerGenerated]
		get
		{
			return field15141_A;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public void A(Action P_0)
	{
		Action action = field15138_A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field15138_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void a(Action P_0)
	{
		Action action = field15138_A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field15138_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void B(Action P_0)
	{
		Action action = field15139_a;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field15139_a, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void b(Action P_0)
	{
		Action action = field15139_a;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field15139_a, value, action2);
		}
		while ((object)action != action2);
	}

	public Type1689_d()
		: this("", false, 600f)
	{
	}

	public Type1689_d(string P_0, bool P_1, float P_2)
	{
		base.Name = "GuideStrip";
		field15140_A = P_0;
		field15141_A = P_1;
		StyleBoxFlat styleBoxFlat = Type1419_p.Method14062_A(new Color(0.11f, 0.125f, 0.155f, 0.96f), 14, 3, Type1419_p.field13943_E, 6, 10f);
		styleBoxFlat.ContentMarginLeft = 18f;
		styleBoxFlat.ContentMarginRight = 14f;
		AddThemeStyleboxOverride("panel", styleBoxFlat);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(16);
		hBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
		AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		Label label = Type1419_p.Method14071_A(Type870_c.Method6855_b("PANDUAN"), 18, Type1419_p.field13943_E, true, HorizontalAlignment.Left);
		label.AddThemeFontOverride("font", Type1565_X.Method14827_A(Type1419_p.FontBold, 3));
		label.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		hBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		RichTextLabel richTextLabel = Type1419_p.Method14074_A(P_0, 22, Type1419_p.field13956_k);
		richTextLabel.AutowrapMode = TextServer.AutowrapMode.WordSmart;
		richTextLabel.CustomMinimumSize = new Vector2(P_2, 0f);
		richTextLabel.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		richTextLabel.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		hBoxContainer.AddChild(richTextLabel, forceReadableName: false, InternalMode.Disabled);
		Type1446_h type1446_h = (P_1 ? Type1419_p.Method14075_A(Type870_c.Method6855_b("Mengerti"), BtnStyle.Yellow, 21, delegate
		{
			Type814_X.Method6304_A(field15139_a, delegate(Action action)
			{
				action();
			});
		}) : Type1419_p.Method14075_A(Type870_c.Method6855_b("Lewati"), BtnStyle.Dark, 19, delegate
		{
			Type814_X.Method6304_A(field15138_A, delegate(Action action)
			{
				action();
			});
		}));
		type1446_h.Name = (P_1 ? "GuideOk" : "GuideSkip");
		type1446_h.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		if (!P_1)
		{
			type1446_h.TooltipText = Type870_c.Method6855_b("Tutup panduan ini; tidak muncul lagi di permainan ini");
		}
		hBoxContainer.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1691_a.field15142_A)
		{
			value = VariantUtils.CreateFrom<string>(Text);
			return true;
		}
		if (name == Type1691_a.field15143_a)
		{
			value = VariantUtils.CreateFrom<bool>(Closing);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.String, Type1691_a.field15142_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1691_a.field15143_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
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

	[CompilerGenerated]
	private void Method15562_A()
	{
		Type814_X.Method6304_A(field15139_a, delegate(Action P_0)
		{
			P_0();
		});
	}

	[CompilerGenerated]
	private void Method15563_a()
	{
		Type814_X.Method6304_A(field15138_A, delegate(Action P_0)
		{
			P_0();
		});
	}
}
