using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_D;
using Recovered_a;
using ServisJaya;

namespace Recovered_c;

public class Type1435_r : Control
{
	public class Type1436_A : MethodName
	{
		public static readonly StringName field14039_A = "_Ready";

		public static readonly StringName field14040_a = "_ExitTree";

		public static readonly StringName field14041_B = "OnToast";

		public static readonly StringName field14042_b = "_Process";

		public static readonly StringName field14043_C = "Show";
	}

	public class Type1437_a : PropertyName
	{
		public static readonly StringName field14044_A = "_stack";

		public static readonly StringName field14045_a = "_cooldown";

		public static readonly StringName field14046_B = "_row";
	}

	public class Type1438_B : SignalName
	{
	}

	private BoxContainer field14028_A;

	private readonly Queue<(string text, ToastKind kind, string key)> field14029_A = new Queue<(string, ToastKind, string)>();
	private readonly HashSet<string> visibleErrors = new(StringComparer.Ordinal);

	private double field14030_A;

	private const float field14031_A = 118f;

	private const float field14032_a = 14f;

	private HBoxContainer field14033_A;

	public static Func<Rect2?> field14034_A;

	private static readonly StringName field14035_A = "toast_key";

	private readonly List<Label> field14036_A = new List<Label>();

	private static readonly StringName field14037_a = "toast_line_width";

	private const float field14038_B = 100f;

	public override void _Ready()
	{
		SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect, LayoutPresetMode.Minsize);
		base.MouseFilter = MouseFilterEnum.Ignore;
		HBoxContainer hBoxContainer = new HBoxContainer
		{
			MouseFilter = MouseFilterEnum.Ignore,
			Alignment = BoxContainer.AlignmentMode.Center
		};
		hBoxContainer.SetAnchorsAndOffsetsPreset(LayoutPreset.TopWide, LayoutPresetMode.Minsize);
		hBoxContainer.OffsetTop = 118f;
		field14033_A = hBoxContainer;
		AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		field14028_A = new BoxContainer
		{
			Name = "Stack",
			Vertical = true
		};
		field14028_A.AddThemeConstantOverride("separation", 10);
		field14028_A.MouseFilter = MouseFilterEnum.Ignore;
		field14028_A.Alignment = BoxContainer.AlignmentMode.Begin;
		hBoxContainer.AddChild(field14028_A, forceReadableName: false, InternalMode.Disabled);
		Type814_X.A(Method14171_A);
	}

	public override void _ExitTree()
	{
		Type814_X.a(Method14171_A);
	}

	private void Method14171_A(string P_0, ToastKind P_1, string P_2)
	{
		if (P_1 == ToastKind.Bad)
		{
			if (visibleErrors.Contains(P_0)) return;
			foreach (var queued in field14029_A)
			{
				if (queued.kind == ToastKind.Bad && queued.text == P_0) return;
			}
		}
		if (P_2 != null && field14029_A.Count > 0)
		{
			List<(string, ToastKind, string)> list = new List<(string, ToastKind, string)>(field14029_A);
			list.RemoveAll(((string, ToastKind, string) tuple) => tuple.Item3 == P_2);
			field14029_A.Clear();
			foreach (var item in list)
			{
				field14029_A.Enqueue(item);
			}
		}
		field14029_A.Enqueue((P_0, P_1, P_2));
	}

	public override void _Process(double P_0)
	{
		if (field14033_A != null)
		{
			bool anyOpen = Type1422_Q.AnyOpen;
			if (field14028_A.Vertical == anyOpen)
			{
				field14028_A.Vertical = !anyOpen;
			}
			Rect2? rect = ((!anyOpen) ? ((Rect2?)null) : field14034_A?.Invoke());
			int childCount = field14028_A.GetChildCount();
			for (int i = 0; i < childCount; i++)
			{
				if (field14028_A.GetChild(i) is Control control && control.Visible != (!rect.HasValue || i == childCount - 1))
				{
					control.Visible = !control.Visible;
				}
			}
			(float, float)? obj;
			if (!anyOpen)
			{
				obj = ShopHud.TopGap;
			}
			else if (rect.HasValue)
			{
				Rect2 valueOrDefault = rect.GetValueOrDefault();
				obj = (valueOrDefault.Position.X, valueOrDefault.End.X);
			}
			else
			{
				obj = null;
			}
			(float, float)? tuple = obj;
			Rect2 globalRect = GetGlobalRect();
			field14033_A.OffsetLeft = ((!tuple.HasValue) ? 0f : (tuple.GetValueOrDefault().Item1 - globalRect.Position.X));
			field14033_A.OffsetRight = ((!tuple.HasValue) ? 0f : (tuple.GetValueOrDefault().Item2 - globalRect.End.X));
			float num;
			if (tuple.HasValue)
			{
				(float, float) valueOrDefault2 = tuple.GetValueOrDefault();
				num = valueOrDefault2.Item2 - valueOrDefault2.Item1;
			}
			else
			{
				num = globalRect.Size.X - 80f;
			}
			float num2 = num - 100f;
			field14036_A.RemoveAll((Label instance) => !GodotObject.IsInstanceValid(instance));
			foreach (Label item in field14036_A)
			{
				if (!item.HasMeta(field14037_a))
				{
					item.SetMeta(field14037_a, item.GetMinimumSize().X);
				}
				float num3 = item.GetMeta(field14037_a).AsSingle();
				bool flag = num2 > 120f && num3 > num2;
				TextServer.AutowrapMode autowrapMode = (TextServer.AutowrapMode)(flag ? 3 : 0);
				if (item.AutowrapMode != autowrapMode)
				{
					item.AutowrapMode = autowrapMode;
				}
				Vector2 vector = new Vector2(flag ? num2 : 0f, 0f);
				if (item.CustomMinimumSize != vector)
				{
					item.CustomMinimumSize = vector;
				}
			}
			float num4;
			if (!rect.HasValue)
			{
				num4 = (anyOpen ? 14f : 118f);
			}
			else
			{
				Rect2 valueOrDefault3 = rect.GetValueOrDefault();
				num4 = valueOrDefault3.Position.Y + Mathf.Max(0f, (valueOrDefault3.Size.Y - field14028_A.Size.Y) * 0.5f) - globalRect.Position.Y;
			}
			float num5 = num4;
			if (!Mathf.IsEqualApprox(field14033_A.OffsetTop, num5))
			{
				field14033_A.OffsetTop = ((Mathf.Abs(field14033_A.OffsetTop - num5) < 0.5f) ? num5 : Mathf.Lerp(field14033_A.OffsetTop, num5, 1f - Mathf.Exp(-14f * (float)P_0)));
			}
		}
		field14030_A -= P_0;
		if (field14030_A > 0.0 || field14029_A.Count == 0 || (Type1757_G.Showing && !Type1422_Q.AnyOpen))
		{
			return;
		}
		field14030_A = 0.18;
		var (text, toastKind, text2) = field14029_A.Dequeue();
		if (text2 != null)
		{
			foreach (Node child2 in field14028_A.GetChildren())
			{
				if (child2.HasMeta(field14035_A) && child2.GetMeta(field14035_A).AsString() == text2)
				{
					field14028_A.RemoveChild(child2);
					child2.QueueFree();
				}
			}
		}
		while (field14028_A.GetChildCount() >= 4)
		{
			Node child = field14028_A.GetChild(0);
			field14028_A.RemoveChild(child);
			child.QueueFree();
		}
		Control control2 = Method14173_A(text, toastKind);
		if (toastKind == ToastKind.Bad)
		{
			visibleErrors.Add(text);
			control2.TreeExiting += () => visibleErrors.Remove(text);
		}
		if (text2 != null)
		{
			control2.SetMeta(field14035_A, text2);
		}
	}

	private Control Method14173_A(string P_0, ToastKind P_1)
	{
		Color color = P_1 switch
		{
			ToastKind.Good => Type1419_p.field13945_F, 
			ToastKind.Bad => Type1419_p.field13947_G, 
			ToastKind.Money => Type1419_p.field13943_E, 
			ToastKind.Level => Type1419_p.field13950_h, 
			_ => Type1419_p.field13949_H, 
		};
		Type1472_V.Kind field14189_A = P_1 switch
		{
			ToastKind.Good => Type1472_V.Kind.Check, 
			ToastKind.Bad => Type1472_V.Kind.Warning, 
			ToastKind.Money => Type1472_V.Kind.Coin, 
			ToastKind.Level => Type1472_V.Kind.Star, 
			_ => Type1472_V.Kind.Info, 
		};
		PanelContainer panelContainer = new PanelContainer
		{
			MouseFilter = MouseFilterEnum.Ignore,
			SizeFlagsHorizontal = SizeFlags.ShrinkCenter
		};
		StyleBoxFlat styleBoxFlat = Type1419_p.Method14062_A(Type1419_p.field13953_J, 14, 0, null, 8, 12f);
		styleBoxFlat.BorderWidthLeft = 8;
		styleBoxFlat.BorderColor = color;
		styleBoxFlat.ContentMarginLeft = 22f;
		styleBoxFlat.ContentMarginRight = 26f;
		panelContainer.AddThemeStyleboxOverride("panel", styleBoxFlat);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(14);
		hBoxContainer.AddChild(new Type1472_V
		{
			field14189_A = field14189_A,
			field14190_A = color,
			field14191_A = 30f,
			SizeFlagsVertical = SizeFlags.ShrinkCenter
		}, forceReadableName: false, InternalMode.Disabled);
		Label label = Type1419_p.Method14071_A(P_0, 26, Type1419_p.field13956_k, true, HorizontalAlignment.Left);
		field14036_A.Add(label);
		hBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		panelContainer.AddChild(hBoxContainer, forceReadableName: false, InternalMode.Disabled);
		field14028_A.AddChild(panelContainer, forceReadableName: false, InternalMode.Disabled);
		Type1419_p.Method14085_A(panelContainer, 0f, 0.9f, 0.22f);
		Tween tween = panelContainer.CreateTween();
		tween.TweenInterval((P_1 == ToastKind.Bad) ? 4.2 : 3.2);
		tween.TweenProperty(panelContainer, "modulate:a", 0f, 0.3499999940395355);
		tween.TweenCallback(Callable.From(panelContainer.QueueFree));
		return panelContainer;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(5)
		{
			new MethodInfo(Type1436_A.field14039_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1436_A.field14040_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1436_A.field14041_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "kind", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "key", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1436_A.field14042_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1436_A.field14043_C, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "kind", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1436_A.field14039_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1436_A.field14040_a && P_1.Count == 0)
		{
			_ExitTree();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1436_A.field14041_B && P_1.Count == 3)
		{
			Method14171_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<ToastKind>(in P_1[1]), VariantUtils.ConvertTo<string>(in P_1[2]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1436_A.field14042_b && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1436_A.field14043_C && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<Control>(Method14173_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<ToastKind>(in P_1[1])));
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1436_A.field14039_A)
		{
			return true;
		}
		if (method == Type1436_A.field14040_a)
		{
			return true;
		}
		if (method == Type1436_A.field14041_B)
		{
			return true;
		}
		if (method == Type1436_A.field14042_b)
		{
			return true;
		}
		if (method == Type1436_A.field14043_C)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1437_a.field14044_A)
		{
			field14028_A = VariantUtils.ConvertTo<BoxContainer>(in value);
			return true;
		}
		if (name == Type1437_a.field14045_a)
		{
			field14030_A = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		if (name == Type1437_a.field14046_B)
		{
			field14033_A = VariantUtils.ConvertTo<HBoxContainer>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1437_a.field14044_A)
		{
			value = VariantUtils.CreateFrom(in field14028_A);
			return true;
		}
		if (name == Type1437_a.field14045_a)
		{
			value = VariantUtils.CreateFrom(in field14030_A);
			return true;
		}
		if (name == Type1437_a.field14046_B)
		{
			value = VariantUtils.CreateFrom(in field14033_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type1437_a.field14044_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1437_a.field14045_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1437_a.field14046_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1437_a.field14044_A, Variant.From(in field14028_A));
		P_0.AddProperty(Type1437_a.field14045_a, Variant.From(in field14030_A));
		P_0.AddProperty(Type1437_a.field14046_B, Variant.From(in field14033_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1437_a.field14044_A, out var value))
		{
			field14028_A = value.As<BoxContainer>();
		}
		if (P_0.TryGetProperty(Type1437_a.field14045_a, out var value2))
		{
			field14030_A = value2.As<double>();
		}
		if (P_0.TryGetProperty(Type1437_a.field14046_B, out var value3))
		{
			field14033_A = value3.As<HBoxContainer>();
		}
	}
}
