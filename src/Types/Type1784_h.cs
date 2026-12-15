using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_c;

namespace Recovered_D;

public class Type1784_h : PanelContainer
{
	public class Type1785_A : MethodName
	{
		public static readonly StringName field15516_A = "_Ready";

		public static readonly StringName field15517_a = "ShowFor";

		public static readonly StringName field15518_B = "SetText";

		public static readonly StringName field15519_b = "Dismiss";

		public static readonly StringName field15520_C = "_Process";

		public static readonly StringName field15521_c = "Place";

		public static readonly StringName field15522_D = "_Draw";
	}

	public class Type1786_a : PropertyName
	{
		public static readonly StringName field15523_A = "Showing";

		public static readonly StringName field15524_a = "Text";

		public static readonly StringName field15525_B = "_label";

		public static readonly StringName field15526_b = "_tween";

		public static readonly StringName field15527_C = "_anchor";

		public static readonly StringName field15528_c = "_pointerX";
	}

	public class Type1787_B : SignalName
	{
	}

	private Label field15510_A;

	private Tween field15511_A;

	private Control field15512_A;

	private float field15513_A;

	private const float field15514_a = 14f;

	private const float field15515_B = 16f;

	public bool Showing => field15512_A != null;

	public string Text => field15510_A?.Text ?? "";

	public override void _Ready()
	{
		base.MouseFilter = MouseFilterEnum.Ignore;
		StyleBoxFlat styleBoxFlat = Type1419_p.Method14062_A(Type1419_p.field13953_J, 10, 2, Type1419_p.field13952_i, 6);
		float contentMarginLeft = (styleBoxFlat.ContentMarginRight = 16f);
		styleBoxFlat.ContentMarginLeft = contentMarginLeft;
		styleBoxFlat.ContentMarginTop = 6f;
		styleBoxFlat.ContentMarginBottom = 9f;
		AddThemeStyleboxOverride("panel", styleBoxFlat);
		field15510_A = Type1419_p.Method14071_A("", 22, Type1419_p.field13956_k, true, HorizontalAlignment.Left);
		AddChild(field15510_A, forceReadableName: false, InternalMode.Disabled);
		base.Visible = false;
		base.Modulate = new Color(1f, 1f, 1f, 0f);
	}

	public void Method16032_A(Control P_0, string P_1, float P_2 = 0.28f)
	{
		if (field15510_A != null && P_0 != null && IsInsideTree())
		{
			bool num = base.Visible && base.Modulate.A > 0.5f;
			field15512_A = P_0;
			field15510_A.Text = P_1 ?? "";
			base.Visible = true;
			Method16036_a();
			field15511_A?.Kill();
			field15511_A = CreateTween();
			if (!num)
			{
				field15511_A.TweenInterval(P_2);
			}
			field15511_A.TweenProperty(this, "modulate:a", 1f, 0.11999999731779099);
		}
	}

	public void Method16033_A(string P_0)
	{
		if (field15510_A != null && field15512_A != null && !(field15510_A.Text == P_0))
		{
			field15510_A.Text = P_0 ?? "";
			Method16036_a();
		}
	}

	public void Method16034_A()
	{
		if (field15512_A == null)
		{
			return;
		}
		field15512_A = null;
		field15511_A?.Kill();
		field15511_A = null;
		if (!IsInsideTree())
		{
			base.Visible = false;
			return;
		}
		field15511_A = CreateTween();
		field15511_A.TweenProperty(this, "modulate:a", 0f, 0.10000000149011612);
		field15511_A.TweenCallback(Callable.From(() => base.Visible = false));
	}

	public override void _Process(double P_0)
	{
		if (field15512_A != null)
		{
			if (!GodotObject.IsInstanceValid(field15512_A) || !field15512_A.IsVisibleInTree())
			{
				Method16034_A();
			}
			else
			{
				Method16036_a();
			}
		}
	}

	private void Method16036_a()
	{
		if (field15512_A != null && GodotObject.IsInstanceValid(field15512_A) && GetParent() is Control control)
		{
			Vector2 combinedMinimumSize = GetCombinedMinimumSize();
			if (!base.Size.IsEqualApprox(combinedMinimumSize))
			{
				base.Size = combinedMinimumSize;
			}
			Rect2 globalRect = field15512_A.GetGlobalRect();
			float num = globalRect.GetCenter().X - control.GlobalPosition.X;
			float s = Mathf.Clamp(num - combinedMinimumSize.X * 0.5f, 16f, Mathf.Max(16f, control.Size.X - combinedMinimumSize.X - 16f));
			Vector2 vector = new Vector2(Mathf.Round(s), Mathf.Round(globalRect.Position.Y - control.GlobalPosition.Y - combinedMinimumSize.Y - 14f));
			if (!base.Position.IsEqualApprox(vector))
			{
				base.Position = vector;
			}
			float a = Mathf.Clamp(num - vector.X, 18f, combinedMinimumSize.X - 18f);
			if (!Mathf.IsEqualApprox(a, field15513_A))
			{
				field15513_A = a;
				QueueRedraw();
			}
		}
	}

	public override void _Draw()
	{
		float num = base.Size.Y - 2f;
		DrawColoredPolygon(new Vector2[3]
		{
			new Vector2(field15513_A - 11f, num),
			new Vector2(field15513_A + 11f, num),
			new Vector2(field15513_A, num + 11f)
		}, Type1419_p.field13952_i);
		DrawColoredPolygon(new Vector2[3]
		{
			new Vector2(field15513_A - 8f, num - 1f),
			new Vector2(field15513_A + 8f, num - 1f),
			new Vector2(field15513_A, num + 7f)
		}, Type1419_p.field13953_J);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(7)
		{
			new MethodInfo(Type1785_A.field15516_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1785_A.field15517_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "anchor", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false),
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "delay", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1785_A.field15518_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1785_A.field15519_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1785_A.field15520_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1785_A.field15521_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1785_A.field15522_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1785_A.field15516_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1785_A.field15517_a && P_1.Count == 3)
		{
			Method16032_A(VariantUtils.ConvertTo<Control>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1785_A.field15518_B && P_1.Count == 1)
		{
			Method16033_A(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1785_A.field15519_b && P_1.Count == 0)
		{
			Method16034_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1785_A.field15520_C && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1785_A.field15521_c && P_1.Count == 0)
		{
			Method16036_a();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1785_A.field15522_D && P_1.Count == 0)
		{
			_Draw();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1785_A.field15516_A)
		{
			return true;
		}
		if (method == Type1785_A.field15517_a)
		{
			return true;
		}
		if (method == Type1785_A.field15518_B)
		{
			return true;
		}
		if (method == Type1785_A.field15519_b)
		{
			return true;
		}
		if (method == Type1785_A.field15520_C)
		{
			return true;
		}
		if (method == Type1785_A.field15521_c)
		{
			return true;
		}
		if (method == Type1785_A.field15522_D)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1786_a.field15525_B)
		{
			field15510_A = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == Type1786_a.field15526_b)
		{
			field15511_A = VariantUtils.ConvertTo<Tween>(in value);
			return true;
		}
		if (name == Type1786_a.field15527_C)
		{
			field15512_A = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type1786_a.field15528_c)
		{
			field15513_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1786_a.field15523_A)
		{
			value = VariantUtils.CreateFrom<bool>(Showing);
			return true;
		}
		if (name == Type1786_a.field15524_a)
		{
			value = VariantUtils.CreateFrom<string>(Text);
			return true;
		}
		if (name == Type1786_a.field15525_B)
		{
			value = VariantUtils.CreateFrom(in field15510_A);
			return true;
		}
		if (name == Type1786_a.field15526_b)
		{
			value = VariantUtils.CreateFrom(in field15511_A);
			return true;
		}
		if (name == Type1786_a.field15527_C)
		{
			value = VariantUtils.CreateFrom(in field15512_A);
			return true;
		}
		if (name == Type1786_a.field15528_c)
		{
			value = VariantUtils.CreateFrom(in field15513_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type1786_a.field15525_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1786_a.field15526_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type1786_a.field15527_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type1786_a.field15528_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type1786_a.field15523_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type1786_a.field15524_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1786_a.field15525_B, Variant.From(in field15510_A));
		P_0.AddProperty(Type1786_a.field15526_b, Variant.From(in field15511_A));
		P_0.AddProperty(Type1786_a.field15527_C, Variant.From(in field15512_A));
		P_0.AddProperty(Type1786_a.field15528_c, Variant.From(in field15513_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1786_a.field15525_B, out var value))
		{
			field15510_A = value.As<Label>();
		}
		if (P_0.TryGetProperty(Type1786_a.field15526_b, out var value2))
		{
			field15511_A = value2.As<Tween>();
		}
		if (P_0.TryGetProperty(Type1786_a.field15527_C, out var value3))
		{
			field15512_A = value3.As<Control>();
		}
		if (P_0.TryGetProperty(Type1786_a.field15528_c, out var value4))
		{
			field15513_A = value4.As<float>();
		}
	}

	[CompilerGenerated]
	private bool Method16047_B()
	{
		return base.Visible = false;
	}
}
