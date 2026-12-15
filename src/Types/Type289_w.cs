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

namespace Recovered_A;

public class Type289_w : PanelContainer
{
	public class Type290_A : MethodName
	{
	}

	public class Type291_a : PropertyName
	{
		public static readonly StringName field2241_A = "Title";

		public static readonly StringName field2242_a = "Body";

		public static readonly StringName field2243_B = "NextButton";
	}

	public class Type292_B : SignalName
	{
	}

	[CompilerGenerated]
	private Action field2234_A;

	[CompilerGenerated]
	private Action field2235_a;

	[CompilerGenerated]
	private readonly string field2236_A;

	[CompilerGenerated]
	private readonly string field2237_a;

	[CompilerGenerated]
	private Button field2238_A;

	public const float field2239_A = 760f;

	public const float field2240_a = 304f;

	public string Title
	{
		[CompilerGenerated]
		get
		{
			return field2236_A;
		}
	}

	public string Body
	{
		[CompilerGenerated]
		get
		{
			return field2237_a;
		}
	}

	public Button NextButton
	{
		[CompilerGenerated]
		get
		{
			return field2238_A;
		}
		[CompilerGenerated]
		private set
		{
			field2238_A = value;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public void A(Action P_0)
	{
		Action action = field2234_A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field2234_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void a(Action P_0)
	{
		Action action = field2234_A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field2234_A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void B(Action P_0)
	{
		Action action = field2235_a;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref field2235_a, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void b(Action P_0)
	{
		Action action = field2235_a;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref field2235_a, value, action2);
		}
		while ((object)action != action2);
	}

	public Type289_w()
		: this("", "", "", null)
	{
	}

	public Type289_w(string P_0, string P_1, string P_2, string P_3, float P_4 = 760f)
	{
		base.Name = "FreeGuideCard";
		field2236_A = P_1;
		field2237_a = P_2;
		bool flag = P_4 < 500f;
		StyleBoxFlat styleBoxFlat = Type1419_p.Method14062_A(new Color(0.11f, 0.125f, 0.155f, 0.93f), 16, 3, Type1419_p.field13943_E, 10, 16f);
		styleBoxFlat.ContentMarginLeft = (styleBoxFlat.ContentMarginRight = (flag ? 18 : 22));
		AddThemeStyleboxOverride("panel", styleBoxFlat);
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(4);
		vBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
		AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		BoxContainer boxContainer = (flag ? ((BoxContainer)Type1419_p.Method14078_a(0)) : ((BoxContainer)Type1419_p.Method14077_A(12)));
		boxContainer.MouseFilter = MouseFilterEnum.Ignore;
		boxContainer.AddChild(Type1419_p.Method14071_A(P_0, 19, Type1419_p.field13943_E, true, HorizontalAlignment.Left), forceReadableName: false, InternalMode.Disabled);
		Label label = Type1419_p.Method14071_A(P_1, flag ? 26 : 30, Type1419_p.field13956_k, false, HorizontalAlignment.Left, true);
		label.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		if (flag)
		{
			label.AutowrapMode = TextServer.AutowrapMode.WordSmart;
			label.CustomMinimumSize = new Vector2(P_4, 0f);
		}
		boxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(boxContainer, forceReadableName: false, InternalMode.Disabled);
		RichTextLabel richTextLabel = Type1419_p.Method14074_A(P_2, flag ? 21 : 23, Type1419_p.field13956_k);
		richTextLabel.MouseFilter = MouseFilterEnum.Ignore;
		richTextLabel.FitContent = true;
		richTextLabel.AutowrapMode = TextServer.AutowrapMode.WordSmart;
		richTextLabel.CustomMinimumSize = new Vector2(P_4, 0f);
		vBoxContainer.AddChild(richTextLabel, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(10);
		hBoxContainer.MouseFilter = MouseFilterEnum.Ignore;
		hBoxContainer.Alignment = BoxContainer.AlignmentMode.End;
		Type1446_h type1446_h = Type1419_p.Method14075_A(Type870_c.Method6855_b("Lewati Panduan"), BtnStyle.Dark, 19, delegate
		{
			Type814_X.Method6304_A(field2235_a, delegate(Action action)
			{
				action();
			});
		});
		type1446_h.Name = "GuideSkip";
		type1446_h.TooltipText = Type870_c.Method6855_b("Tutup panduan ini; tidak muncul lagi di permainan ini");
		hBoxContainer.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
		if (!string.IsNullOrEmpty(P_3))
		{
			Type1446_h type1446_h2 = Type1419_p.Method14075_A(P_3, BtnStyle.Yellow, 22, delegate
			{
				Type814_X.Method6304_A(field2234_A, delegate(Action action)
				{
					action();
				});
			});
			type1446_h2.Name = "GuideNext";
			hBoxContainer.AddChild(type1446_h2, forceReadableName: false, InternalMode.Disabled);
			NextButton = type1446_h2;
		}
		vBoxContainer.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type291_a.field2243_B)
		{
			NextButton = VariantUtils.ConvertTo<Button>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		string from;
		if (name == Type291_a.field2241_A)
		{
			from = Title;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type291_a.field2242_a)
		{
			from = Body;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type291_a.field2243_B)
		{
			value = VariantUtils.CreateFrom<Button>(NextButton);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.String, Type291_a.field2241_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type291_a.field2242_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type291_a.field2243_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type291_a.field2243_B, Variant.From<Button>(NextButton));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type291_a.field2243_B, out var value))
		{
			NextButton = value.As<Button>();
		}
	}

	[CompilerGenerated]
	private void Method2157_A()
	{
		Type814_X.Method6304_A(field2235_a, delegate(Action P_0)
		{
			P_0();
		});
	}

	[CompilerGenerated]
	private void Method2158_a()
	{
		Type814_X.Method6304_A(field2234_A, delegate(Action P_0)
		{
			P_0();
		});
	}
}
