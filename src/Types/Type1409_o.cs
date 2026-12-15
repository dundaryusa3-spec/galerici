using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_C;
using Recovered_Q;
using Recovered_a;

namespace Recovered_c;

public class Type1409_o : Node
{
	public class Type1410_A : MethodName
	{
		public static readonly StringName field13876_A = "Install";

		public static readonly StringName field13877_a = "_Ready";

		public static readonly StringName field13878_B = "_ExitTree";

		public static readonly StringName field13879_b = "OnDayStarted";

		public static readonly StringName field13880_C = "_Process";
	}

	public class Type1411_a : PropertyName
	{
		public static readonly StringName field13881_A = "_wait";
	}

	public class Type1412_B : SignalName
	{
	}

	public static bool field13874_A;

	private double field13875_A = 1.6;

	public static bool Enabled
	{
		get
		{
			if (Type1045_v.Active)
			{
				return field13874_A;
			}
			return true;
		}
	}

	[Type842_Y(60)]
	private static void Method13996_A(GameRoot P_0)
	{
		if (P_0?.TopLayer != null)
		{
			P_0.TopLayer.AddChild(new Type1409_o
			{
				Name = "ConflictDirector"
			}, forceReadableName: false, InternalMode.Disabled);
		}
	}

	public override void _Ready()
	{
		base.ProcessMode = ProcessModeEnum.Always;
		Type814_X.B(Method13999_A);
	}

	public override void _ExitTree()
	{
		Type814_X.b(Method13999_A);
	}

	private void Method13999_A(int P_0)
	{
		field13875_A = 3.4;
	}

	public override void _Process(double P_0)
	{
		Type1218_G sim = Type841_x.Sim;
		GameRoot root = Type841_x.Root;
		if (!Enabled || sim == null || root == null || !sim.ConflictOn)
		{
			return;
		}
		if (root.Current != GameRoot.Screen.Shop || root.Transitioning || Type1422_Q.AnyOpen || !sim.DayActive)
		{
			field13875_A = Mathf.Max(field13875_A, 0.7);
		}
		else if (sim.PendingCards.Count != 0)
		{
			field13875_A -= P_0;
			if (!(field13875_A > 0.0))
			{
				field13875_A = 0.7;
				new StoryCardDialog(sim.PendingCards[0]).Method14110_B();
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(5)
		{
			new MethodInfo(Type1410_A.field13876_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "root", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node"), exported: false)
			}, null),
			new MethodInfo(Type1410_A.field13877_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1410_A.field13878_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type1410_A.field13879_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "day", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type1410_A.field13880_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1410_A.field13876_A && P_1.Count == 1)
		{
			Method13996_A(VariantUtils.ConvertTo<GameRoot>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1410_A.field13877_a && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1410_A.field13878_B && P_1.Count == 0)
		{
			_ExitTree();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1410_A.field13879_b && P_1.Count == 1)
		{
			Method13999_A(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type1410_A.field13880_C && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method14003_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type1410_A.field13876_A && P_1.Count == 1)
		{
			Method13996_A(VariantUtils.ConvertTo<GameRoot>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type1410_A.field13876_A)
		{
			return true;
		}
		if (method == Type1410_A.field13877_a)
		{
			return true;
		}
		if (method == Type1410_A.field13878_B)
		{
			return true;
		}
		if (method == Type1410_A.field13879_b)
		{
			return true;
		}
		if (method == Type1410_A.field13880_C)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type1411_a.field13881_A)
		{
			field13875_A = VariantUtils.ConvertTo<double>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type1411_a.field13881_A)
		{
			value = VariantUtils.CreateFrom(in field13875_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, Type1411_a.field13881_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type1411_a.field13881_A, Variant.From(in field13875_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type1411_a.field13881_A, out var value))
		{
			field13875_A = value.As<double>();
		}
	}
}
