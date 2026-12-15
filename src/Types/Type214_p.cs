using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Recovered_c;

namespace Recovered_A;

public class Type214_p : PanelContainer
{
	public class Type215_A : MethodName
	{
	}

	public class Type216_a : PropertyName
	{
	}

	public class Type217_B : SignalName
	{
	}

	public Type214_p()
		: this(18, 22)
	{
	}

	public Type214_p(int P_0, int P_1)
	{
		StyleBoxFlat stylebox = Type1419_p.Method14062_A(new Color(0.11f, 0.125f, 0.155f, 0.86f), P_0, 3, new Color(0.24f, 0.28f, 0.34f, 0.9f), 10, P_1);
		AddThemeStyleboxOverride("panel", stylebox);
		base.MouseFilter = MouseFilterEnum.Ignore;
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
