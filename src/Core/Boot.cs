using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_C;

namespace Recovered_a;

[ScriptPath("res://src/Core/Boot.cs")]
public class Boot : Node
{
	public class Type777_A : MethodName
	{
		public static readonly StringName field7296_A = "_Ready";

		public static readonly StringName field7297_a = "GpuName";
	}

	public class Type778_a : PropertyName
	{
	}

	public class Type779_B : SignalName
	{
	}

	public override void _Ready()
	{
		string[] field7300_A = Type976_p.Method7650_A(OS.GetCmdlineUserArgs());
		Type976_p.Method7651_a(field7300_A);
		Type1045_v.Method9975_A(field7300_A);
		string text = System.Environment.GetEnvironmentVariable("SJ_ARGS") ?? "";
		foreach (string item in field7300_A.Concat(text.Split(' ', StringSplitOptions.RemoveEmptyEntries)))
		{
			if (string.Equals(item, "--conflict", StringComparison.OrdinalIgnoreCase))
			{
				Type1218_G.field12245_A = true;
			}
			else if (string.Equals(item, "--noconflict", StringComparison.OrdinalIgnoreCase))
			{
				Type1218_G.field12245_A = false;
			}
			else
			{
				Type870_c.Method6847_A(item);
			}
		}
		GD.Print($"[Boot] Sosy's Workbench — Godot {Engine.GetVersionInfo()["string"]}" + (Type1045_v.Active ? (" — scenario '" + Type1045_v.ScenarioName + "'") : "") + (Type976_p.PhoneBuild ? ($" — {(Type976_p.IsPcHost ? "phone build on a PC, desktop UI" : "mobile")} ({RenderingServer.GetCurrentRenderingMethod()}, {DisplayServer.WindowGetSize()}, dpi {DisplayServer.ScreenGetDpi()}, ui x{Type976_p.UiScale:0.00}, gpu {Method5956_A()}, ram {Type976_p.Method7669_a()} MB)" + ((field7300_A.Length != 0) ? (" args: " + string.Join(" ", field7300_A)) : "")) : ""));
		if (Type976_p.IsMobile && !Mathf.IsEqualApprox(Type976_p.UiScale, 1f))
		{
			GetTree().Root.ContentScaleFactor = Type976_p.UiScale;
		}
		if (Type976_p.IsDevice)
		{
			Engine.MaxFps = 120;
		}
		if (!Type769_s.Method5898_A(out var text2))
		{
			GD.PushWarning("[Boot] not the original package: " + text2);
			Type769_s.Method5901_A(this);
			return;
		}
		GameRoot field7299_A = new GameRoot
		{
			Name = "GameRoot"
		};
		Type792_W.Method6033_A();
		Type1072_X.Method10103_A(field7300_A);
		Type767_S.Method5887_A(field7300_A);
		Type771_T.Method5909_A();
		Callable.From(delegate
		{
			GetTree().Root.AddChild(field7299_A, forceReadableName: false, InternalMode.Disabled);
			Type924_h.Method7169_A(field7299_A, field7300_A);
		}).CallDeferred();
	}

	private static string Method5956_A()
	{
		try
		{
			return RenderingServer.GetVideoAdapterName();
		}
		catch (Exception)
		{
			return "?";
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(2)
		{
			new MethodInfo(Type777_A.field7296_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type777_A.field7297_a, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type777_A.field7296_A && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type777_A.field7297_a && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method5956_A());
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method5959_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type777_A.field7297_a && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method5956_A());
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type777_A.field7296_A)
		{
			return true;
		}
		if (method == Type777_A.field7297_a)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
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
}
