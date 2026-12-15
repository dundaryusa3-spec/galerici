using System;
using System.Runtime.CompilerServices;
using Godot;
using Recovered_A;
using Recovered_c;

namespace Recovered_l;

public sealed class Type1688_B : Type294_X
{
	public Func<bool> field15130_A;

	public Func<Rect2?> field15131_A;

	public Func<Rect2, Vector2> field15132_A;

	[CompilerGenerated]
	private string field15133_A;

	private Rect2? field15134_A;

	[CompilerGenerated]
	private bool field15135_A;

	public const int field15136_A = 320;

	public const float field15137_A = 156f;

	public string Label
	{
		[CompilerGenerated]
		get
		{
			return field15133_A;
		}
		[CompilerGenerated]
		set
		{
			field15133_A = value;
		}
	}

	public bool Live => field15130_A?.Invoke() ?? false;

	public Rect2? Target => field15134_A = field15131_A?.Invoke();

	public Rect2? DragFrom => null;

	public float CardBottom => 0f;

	public bool Framed => true;

	public bool FrameOnly
	{
		[CompilerGenerated]
		get
		{
			return field15135_A;
		}
		[CompilerGenerated]
		set
		{
			field15135_A = value;
		}
	}

	public Vector2? Side
	{
		get
		{
			Rect2? rect = field15134_A;
			if (rect.HasValue)
			{
				Rect2 valueOrDefault = rect.GetValueOrDefault();
				if (field15132_A != null)
				{
					return field15132_A(valueOrDefault);
				}
			}
			return null;
		}
	}

	public static Rect2? Method15547_A(Control P_0)
	{
		if (P_0 == null || !GodotObject.IsInstanceValid(P_0) || P_0.IsQueuedForDeletion() || !P_0.IsVisibleInTree())
		{
			return null;
		}
		Transform2D globalTransformWithCanvas = P_0.GetGlobalTransformWithCanvas();
		return new Rect2(globalTransformWithCanvas.Origin, new Vector2(P_0.Size.X * globalTransformWithCanvas.X.Length(), P_0.Size.Y * globalTransformWithCanvas.Y.Length()));
	}

	public static float Method15548_A(string P_0)
	{
		return 108f + Type1419_p.FontBold.GetStringSize(P_0 ?? "", HorizontalAlignment.Left, -1f, 26, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal).X + 28f;
	}
}
