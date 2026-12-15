using Godot;
using Recovered_A;
using Recovered_B;

namespace Recovered_a;

internal sealed class Type515_g
{
	private readonly Type73_F field4564_A;

	private readonly Vector3 field4565_A;

	private bool field4566_A;

	public static Vector3 field4567_a = new Vector3(-0.004f, 0f, 0.052f);

	public const float field4568_A = 0.3f;

	public Type515_g(Type73_F P_0)
	{
		field4564_A = P_0;
		field4565_A = P_0.Layout.Method1122_A("multimeter");
	}

	public void Method3809_A(float P_0, float P_1)
	{
		Type161_L multimeter = field4564_A.Multimeter;
		if (multimeter != null && GodotObject.IsInstanceValid(multimeter) && multimeter.Shown && !(P_1 < 0.5f))
		{
			Vector3 vector = field4565_A + ((field4564_A.Hud != null && field4564_A.Hud.AlertShown) ? field4567_a : (Type976_p.IsMobile ? (field4567_a * 0.3f) : Vector3.Zero));
			if (!(multimeter.Position.DistanceSquaredTo(vector) < 1E-09f))
			{
				field4566_A = true;
				multimeter.Position = ((multimeter.Position.DistanceTo(vector) < 0.0004f) ? vector : multimeter.Position.Lerp(vector, Type1078_Z.Method10151_A(7f, P_0)));
			}
		}
	}

	public void Method3810_A()
	{
		Type161_L multimeter = field4564_A.Multimeter;
		if (field4566_A && multimeter != null && GodotObject.IsInstanceValid(multimeter) && multimeter.IsInsideTree() && multimeter.Shown)
		{
			field4566_A = false;
			multimeter.CreateTween().TweenProperty(multimeter, "position", field4565_A, 0.25).SetTrans(Tween.TransitionType.Cubic)
				.SetEase(Tween.EaseType.Out);
		}
	}
}
