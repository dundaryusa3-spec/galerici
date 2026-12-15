using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Godot;
using Recovered_B;
using Recovered_a;
using Recovered_b;
using Recovered_c;
using ServisJaya;

namespace Recovered_A;

public sealed class Type73_F
{
	[CompilerGenerated]
	private readonly BenchScene field833_A;

	[CompilerGenerated]
	private Random field834_A = new Random(1);

	public BenchScene Scene
	{
		[CompilerGenerated]
		get
		{
			return field833_A;
		}
	}

	public Type863_A Ticket => Scene.Ticket;

	public Type1089_C Device => Scene.Ticket.Device;

	public Node3D DeviceRoot => Scene.DeviceRoot;

	public Camera3D Camera => Scene.Camera;

	public BenchHud Hud => Scene.Hud;

	public BenchHands Hands => Scene.Hands;

	public BenchFx Fx => Scene.Fx;

	public Type256_U Fault => Scene.Dresser;

	public Type129_K Layout => Scene.Layout;

	public Type161_L Multimeter => Scene.Multimeter;

	public Random Rng
	{
		[CompilerGenerated]
		get
		{
			return field834_A;
		}
		[CompilerGenerated]
		internal set
		{
			field834_A = value;
		}
	}

	public float DeskY => Scene.GlobalPosition.Y;

	public Vector2 MouseScreen => Scene.MouseScreen;

	public Vector2 PointerLift
	{
		get
		{
			return Scene.PointerLift;
		}
		set
		{
			Scene.PointerLift = value;
		}
	}

	public bool MouseDown => Scene.MouseDown;

	public bool MouseOverUi => Scene.MouseOverUi;

	public string CurrentTool => Scene.CurrentTool;

	public string RequiredTool => Scene.RequiredTool;

	public bool ToolOk => Scene.ToolOk;

	internal Type73_F(BenchScene P_0)
	{
		field833_A = P_0;
	}

	public float Method624_A(string P_0)
	{
		return Type841_x.Sim?.Method12182_aE(P_0) ?? 1f;
	}

	public float Method625_a(string P_0)
	{
		return Type841_x.Sim?.Method12371_aL(P_0) ?? 0f;
	}

	public Vector3 Method627_A(Vector3 P_0)
	{
		return Scene.ToGlobal(P_0);
	}

	public Vector3 Method628_a(Vector3 P_0)
	{
		return Scene.ToLocal(P_0);
	}

	public Vector3 Method629_A(float P_0, float P_1, float P_2 = 0f)
	{
		return Scene.ToGlobal(new Vector3(P_0, P_2, P_1));
	}

	public Vector3 Method630_B(string P_0)
	{
		if (!(P_0 == "tray"))
		{
			return Scene.ToGlobal(Layout.Method1122_A(P_0));
		}
		return Scene.Method1456_I();
	}

	public Vector3 Method636_A(float P_0 = 0f)
	{
		return Scene.Method1422_A(Scene.MouseScreen, P_0);
	}

	public Vector3 Method637_A(Vector2 P_0, float P_1 = 0f)
	{
		return Scene.Method1422_A(P_0, P_1);
	}

	public Vector2 Method638_B(Vector3 P_0)
	{
		return Scene.Method1423_a(P_0);
	}

	public float Method639_b(Vector3 P_0)
	{
		return Scene.MouseScreen.DistanceTo(Scene.Method1423_a(P_0));
	}

	public float Method640_C(Vector3 P_0)
	{
		return Scene.Method1423_a(P_0).DistanceTo(Scene.Method1423_a(P_0 + Scene.Camera.GlobalTransform.Basis.X * 0.01f)) * 100f;
	}

	public Node3D Method641_b(string P_0)
	{
		return Scene.Dresser?.Method1854_a(P_0);
	}

	public IReadOnlyList<Node3D> Method642_C(string P_0)
	{
		return Scene.Dresser?.Method1855_B(P_0) ?? new List<Node3D>();
	}

	public Vector3 Method643_A(Node3D P_0)
	{
		if (P_0 == null)
		{
			return Scene.GlobalPosition;
		}
		Aabb aabb = Type260_u.Method1930_C(P_0);
		return new Vector3(aabb.Position.X + aabb.Size.X * 0.5f, aabb.End.Y, aabb.Position.Z + aabb.Size.Z * 0.5f);
	}

	public Vector3 Method644_a(Node3D P_0)
	{
		if (P_0 != null)
		{
			return Type260_u.Method1930_C(P_0).GetCenter();
		}
		return Scene.GlobalPosition;
	}

	public Aabb Method645_B(Node3D P_0)
	{
		if (P_0 != null)
		{
			return Type260_u.Method1930_C(P_0);
		}
		return new Aabb(Scene.GlobalPosition, Vector3.Zero);
	}

	public Node3D Method646_A(IEnumerable<Node3D> P_0, float P_1 = 44f)
	{
		Node3D result = null;
		float num = (Type976_p.IsMobile ? (P_1 * 1.7f) : P_1);
		if (P_0 == null)
		{
			return null;
		}
		foreach (Node3D item in P_0)
		{
			if (item != null && GodotObject.IsInstanceValid(item) && item.IsVisibleInTree())
			{
				float num2 = Method639_b(Method643_A(item));
				if (num2 <= num)
				{
					num = num2;
					result = item;
				}
			}
		}
		return result;
	}

	public void Method647_A(Node3D P_0, bool P_1, Color? P_2 = null)
	{
		Scene.Fx.Method687_A(P_0, P_1, P_2);
	}

	public void Method648_A()
	{
		Scene.Fx.Method689_A();
	}

	public Node3D Method649_A(Node3D P_0, Color? P_1 = null)
	{
		return Scene.Fx.Method691_A(P_0, (P_0 != null && Scene.Dresser != null) ? new Transform3D?(Scene.Dresser.Method1876_a(P_0)) : ((Transform3D?)null), P_1);
	}

	public Node3D Method650_A(Vector3 P_0, float P_1 = 0.008f, Color? P_2 = null)
	{
		return Scene.Fx.Method693_A(P_0, P_1, P_2);
	}

	public MeshInstance3D Method651_A(Vector3 P_0, float P_1, Color P_2, bool P_3 = true, bool P_4 = false)
	{
		return Scene.Fx.Method694_A(P_0, P_1, P_2, P_3, P_4);
	}

	public void Method652_A(Node3D P_0, Color P_1)
	{
		Type260_u.Method1921_A(P_0, P_1);
	}

	public void Method653_a(Node3D P_0, Color P_1)
	{
		Type260_u.Method1922_A(P_0, P_1);
	}

	public void Method654_b(Node3D P_0)
	{
		Type260_u.Method1924_B(P_0);
	}

	public void Method655_A(string P_0, Color P_1, Vector3? P_2 = null, int P_3 = 36)
	{
		Vector2 vector = (P_2.HasValue ? (Scene.Method1423_a(P_2.Value) + new Vector2(0f, -38f)) : Scene.Hud.PopupAnchor);
		Scene.Hud.Method922_A(P_0, P_1, vector, P_3);
	}

	public void Method656_A(Hit P_0, Vector3? P_1 = null, string P_2 = null)
	{
		var (text, color, text2) = P_0 switch
		{
			Hit.Perfect => (Type870_c.Method6855_b("PERFECT!"), Type1419_p.field13945_F, "qte_perfect"), 
			Hit.Good => (Type870_c.Method6855_b("BAGUS!"), new Color("#8FCB3A"), "qte_hit"), 
			Hit.Ok => (Type870_c.Method6855_b("LUMAYAN"), Type1419_p.field13943_E, "qte_hit"), 
			_ => (Type870_c.Method6855_b("MELESET!"), Type1419_p.field13947_G, "qte_miss"), 
		};
		Scene.Hud.Method915_a(P_2 ?? text, color);
		Type841_x.Audio?.Method561_A(text2, -3f);
		if (P_0 == Hit.Miss)
		{
			Method657_a(0.35f);
		}
		bool flag = P_1.HasValue;
		if (flag)
		{
			bool flag2 = (uint)P_0 <= 1u;
			flag = flag2;
		}
		if (flag)
		{
			Method660_A(P_1.Value, color.Lightened(0.45f), 0.016f);
		}
	}

	public void Method657_a(float P_0)
	{
		Scene.Method1405_A(P_0);
	}

	public void Method658_A(Vector3? P_0, float P_1 = 0.3f)
	{
		Scene.Method1406_A(P_0, P_1);
	}

	public void Method659_A(Vector3 P_0, int P_1 = 14, Color? P_2 = null)
	{
		Scene.Fx.Method703_A(P_0, P_1, P_2);
	}

	public void Method660_A(Vector3 P_0, Color? P_1 = null, float P_2 = 0.022f)
	{
		Scene.Fx.Method705_A(P_0, P_1, P_2);
	}

	public void Method661_A(Vector3 P_0, int P_1 = 9)
	{
		Scene.Fx.Method706_a(P_0, P_1);
	}

	public void Method662_A(Vector3 P_0, int P_1 = 12, Color? P_2 = null, Vector3? P_3 = null)
	{
		Scene.Fx.Method708_A(P_0, P_1, P_2, P_3);
	}

	public void Method663_A(string P_0, float P_1 = 0f, float P_2 = 1f)
	{
		Type841_x.Audio?.Method561_A(P_0, P_1, P_2);
	}

	public void Method664_A(string P_0, float P_1 = -4f)
	{
		Scene.Method1440_B(P_0);
		Type841_x.Audio?.Method563_A(P_0, P_1);
	}

	public void Method665_a(string P_0, float P_1, float P_2 = -1f)
	{
		Type841_x.Audio?.Method564_a(P_0, P_1, P_2);
	}

	public void Method666_c(string P_0)
	{
		Type841_x.Audio?.Method566_a(P_0);
	}

	public Tween Method667_A(Node3D P_0, float P_1 = 0.02f, float P_2 = 0.25f)
	{
		return Scene.Fx.Method711_A(P_0, P_1, P_2);
	}

	public Tween Method668_A(Node3D P_0, Vector3 P_1, float P_2 = 0.45f, float P_3 = 0.035f, float P_4 = 0f)
	{
		return Scene.Fx.Method710_A(P_0, P_1, P_2, P_3, P_4);
	}

	public Tween Method669_A(Node3D P_0, Vector3 P_1, float P_2 = 0.4f)
	{
		return Scene.Fx.Method712_A(P_0, P_1, P_2);
	}

	public Tween Method670_A(Node3D P_0, float P_1 = 0.28f)
	{
		if (P_0 != null && Scene.Dresser != null)
		{
			return Scene.Fx.Method713_A(P_0, Scene.Dresser.Method1876_a(P_0), P_1);
		}
		return null;
	}

	public Node3D Method671_a(Node3D P_0, float P_1 = 0.5f)
	{
		return Scene.Method1459_A(P_0, P_1);
	}

	public Node3D Method672_B(Node3D P_0, float P_1 = 0.5f)
	{
		return Scene.Method1459_A(P_0, P_1, true);
	}

	public Vector3 Method673_a()
	{
		return Scene.Method1458_J();
	}

	public Node3D Method674_C(Node3D P_0)
	{
		return Scene.Method1460_b(P_0);
	}

	public Tween Method675_b(Node3D P_0, float P_1 = 0.4f)
	{
		return Scene.Method1462_a(P_0, P_1);
	}

	public void Method679_D(string P_0)
	{
		Scene.Method1426_a(P_0);
	}

	public void Method680_A(bool P_0 = true, float P_1 = 0.45f)
	{
		Scene.Method1449_A(P_0, P_1);
	}

	public Node3D Method681_A(string P_0, string P_1, float P_2 = 0f, bool P_3 = true)
	{
		return Scene.Method1451_A(P_0, Layout.Method1122_A(P_1), P_2, P_3);
	}

	public Node3D Method682_A(string P_0, Vector3 P_1, float P_2 = 0f, bool P_3 = true)
	{
		return Scene.Method1451_A(P_0, P_1, P_2, P_3);
	}

	public Vector3 Method683_A(Node3D P_0, string P_1 = null)
	{
		return Scene.Method1452_A(P_0, P_1);
	}

	public void Method684_c(Node3D P_0)
	{
		Scene.Method1453_B(P_0);
	}
}
