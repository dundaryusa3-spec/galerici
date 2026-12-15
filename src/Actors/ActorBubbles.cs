using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_B;
using Recovered_C;
using Recovered_a;
using Recovered_c;
using Recovered_d;
using ServisJaya;

namespace Recovered_A;

[ScriptPath("res://src/Actors/ActorBubbles.cs")]
public class ActorBubbles : Control
{
	public class Type10_A : MethodName
	{
		public static readonly StringName field141_A = "Bind";

		public static readonly StringName field142_a = "_Ready";

		public static readonly StringName field143_B = "Say";

		public static readonly StringName field144_b = "Forget";

		public static readonly StringName field145_C = "_Process";

		public static readonly StringName field146_c = "ClearOfNotes";

		public static readonly StringName field147_D = "Overlap";

		public static readonly StringName field148_d = "Collides";

		public static readonly StringName field149_E = "CollectPartners";

		public static readonly StringName field150_e = "AddPartner";

		public static readonly StringName field151_F = "CollectObstacles";

		public static readonly StringName field152_f = "TagText";

		public static readonly StringName field153_G = "MarkerClearance";

		public static readonly StringName field154_g = "_Draw";

		public static readonly StringName field155_H = "DrawRing";

		public static readonly StringName field156_h = "DrawPatience";

		public static readonly StringName field157_I = "DrawCounterMarker";

		public static readonly StringName field158_i = "DrawMood";

		public static readonly StringName field159_J = "DrawTag";
	}

	public class Type11_a : PropertyName
	{
		public static readonly StringName field160_A = "Hovered";

		public static readonly StringName field161_a = "BubbleCount";

		public static readonly StringName field162_B = "_mgr";

		public static readonly StringName field163_b = "_hover";

		public static readonly StringName field164_C = "_hoverText";

		public static readonly StringName field165_c = "_hoverT";

		public static readonly StringName field166_D = "_time";

		public static readonly StringName field167_d = "_camPpm";

		public static readonly StringName field168_E = "_modalFade";

		public static readonly StringName field169_e = "_camO";

		public static readonly StringName field170_F = "_toastStack";

		public static readonly StringName field171_f = "_toastSearched";
	}

	public class Type12_B : SignalName
	{
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct Type13_b
	{
		public float field172_A;

		public float field173_a;

		public ActorBubbles field174_A;

		public Vector2 field175_A;
	}

	private const float field120_A = 14f;

	private ActorManager field121_A;

	private readonly List<Type14_B> field122_A = new List<Type14_B>();

	private readonly List<Type14_B> field123_a = new List<Type14_B>();

	private Actor field124_A;

	private string field125_A = "";

	private float field126_a;

	private float field127_B;

	private float field128_b;

	private float field129_C = 1f;

	private Vector2 field130_A;

	private static StyleBoxFlat field131_A;

	private static StyleBoxFlat field132_a;

	public Vector2? field133_A;

	public readonly List<Rect2> field134_A = new List<Rect2>();

	private readonly List<Rect2> field135_a = new List<Rect2>();

	private Node field136_A;

	private bool field137_A;

	private readonly List<Rect2> field138_B = new List<Rect2>();

	private readonly List<Rect2> field139_b = new List<Rect2>();

	private const float field140_c = 2.8f;

	public Actor Hovered
	{
		get
		{
			if (!(field126_a > 0.5f))
			{
				return null;
			}
			return field124_A;
		}
	}

	public int BubbleCount => field122_A.Count;

	public void Method70_A(ActorManager P_0)
	{
		field121_A = P_0;
	}

	public override void _Ready()
	{
		SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect, LayoutPresetMode.Minsize);
		base.MouseFilter = MouseFilterEnum.Ignore;
		if (field131_A == null)
		{
			field131_A = Type1419_p.Method14062_A(Type1419_p.field13953_J, 11);
		}
		if (field132_a == null)
		{
			field132_a = Type1419_p.Method14062_A(new Color(0f, 0f, 0f, 0.22f), 12);
		}
	}

	public void Method74_A(Actor P_0, string P_1)
	{
		if (P_0 == null || string.IsNullOrWhiteSpace(P_1) || !IsInsideTree())
		{
			return;
		}
		Type14_B type14_B = null;
		foreach (Type14_B item in field122_A)
		{
			if (item.Speaker == P_0)
			{
				type14_B = item;
				break;
			}
		}
		if (type14_B == null)
		{
			type14_B = new Type14_B();
			AddChild(type14_B, forceReadableName: false, InternalMode.Disabled);
			field122_A.Add(type14_B);
		}
		P_1 = P_1.Trim();
		type14_B.Method119_A(P_0, P_0.field3_A, Type870_c.Method6862_E(P_1) ? Type870_c.Method6855_b(P_1) : P_1);
		if (field121_A != null && field121_A.Audible)
		{
			Type841_x.Audio?.Method561_A("ui_tab", -13f, 1.15f, 0.06f, 0.08f);
		}
	}

	public void Method75_A(Actor P_0)
	{
		if (field124_A == P_0)
		{
			field124_A = null;
		}
		for (int num = field122_A.Count - 1; num >= 0; num--)
		{
			if (field122_A[num].Speaker == P_0)
			{
				field122_A[num].Method120_A();
			}
		}
	}

	public override void _Process(double P_0)
	{
		if (field121_A == null || !GodotObject.IsInstanceValid(field121_A) || field121_A.Shop == null)
		{
			base.Visible = false;
			return;
		}
		bool active = field121_A.Shop.Active;
		if (base.Visible != active)
		{
			base.Visible = active;
		}
		float num = (float)P_0;
		if (!active)
		{
			for (int num2 = field122_A.Count - 1; num2 >= 0; num2--)
			{
				Type14_B type14_B = field122_A[num2];
				Actor speaker = type14_B.Speaker;
				if (speaker is CustomerActor customerActor && !speaker.Removing)
				{
					Type1279_k visit = customerActor.Visit;
					if (visit != null && visit.Phase == VisitPhase.AtCounter)
					{
						continue;
					}
				}
				if (!type14_B.Method121_A(num))
				{
					field122_A.RemoveAt(num2);
					type14_B.QueueFree();
				}
			}
			return;
		}
		field127_B += num;
		field129_C = Mathf.MoveToward(field129_C, Type1422_Q.AnyOpen ? 0f : 1f, num / 0.15f);
		if (!Mathf.IsEqualApprox(base.Modulate.A, field129_C))
		{
			base.Modulate = new Color(1f, 1f, 1f, field129_C);
		}
		Vector2 size = base.Size;
		Vector2 vector = field121_A.Method207_B(Vector3.Zero);
		float pixelsPerMetre = field121_A.PixelsPerMetre;
		bool flag = (vector - field130_A).LengthSquared() > 0.6f || Mathf.Abs(pixelsPerMetre - field128_b) > 0.02f;
		field130_A = vector;
		field128_b = pixelsPerMetre;
		field123_a.Clear();
		for (int num3 = field122_A.Count - 1; num3 >= 0; num3--)
		{
			Type14_B type14_B2 = field122_A[num3];
			if (!type14_B2.Method121_A(num))
			{
				field122_A.RemoveAt(num3);
				type14_B2.QueueFree();
			}
			else
			{
				Actor speaker2 = type14_B2.Speaker;
				Vector2 vector2 = field121_A.Method207_B(speaker2.HeadTopAnchor);
				type14_B2.field185_A = vector2 - new Vector2(0f, (speaker2 is CustomerActor customerActor2) ? Method86_A(customerActor2) : 12f);
				type14_B2.field190_A = vector2.X < -30f || vector2.X > size.X + 30f || vector2.Y < -10f || vector2.Y > size.Y + 60f;
				if (type14_B2.field190_A)
				{
					type14_B2.Method122_A(type14_B2.Rect, num, false, true);
				}
				else
				{
					int i;
					for (i = 0; i < field123_a.Count && field123_a[i].field185_A.Y >= type14_B2.field185_A.Y; i++)
					{
					}
					field123_a.Insert(i, type14_B2);
				}
			}
		}
		if (field123_a.Count > 0)
		{
			Method84_A();
		}
		for (int j = 0; j < field123_a.Count; j++)
		{
			Type14_B type14_B3 = field123_a[j];
			Vector2 bubbleSize = type14_B3.BubbleSize;
			float y = Mathf.Max(14f, type14_B3.field185_A.Y - 14f - bubbleSize.Y);
			float max = Mathf.Max(14f, size.X - bubbleSize.X - 14f);
			Method81_a(type14_B3.Speaker);
			Rect2 rect = default(Rect2);
			bool flag2 = false;
			for (int k = 0; k < 4; k++)
			{
				if (flag2)
				{
					break;
				}
				int num4 = k switch
				{
					2 => 1, 
					1 => type14_B3.field189_B, 
					0 => 0, 
					_ => 2, 
				};
				if (k <= 0 || num4 != 0)
				{
					Rect2 rect2 = new Rect2(Mathf.Clamp(num4 switch
					{
						1 => type14_B3.field185_A.X - bubbleSize.X + 36f, 
						0 => type14_B3.field185_A.X - bubbleSize.X * 0.5f, 
						_ => type14_B3.field185_A.X - 36f, 
					}, 14f, max), y, bubbleSize.X, bubbleSize.Y);
					if (!Method79_A(rect2, j))
					{
						rect = rect2;
						type14_B3.field189_B = num4;
						flag2 = true;
					}
				}
			}
			type14_B3.field191_a = !flag2;
			if (!flag2)
			{
				flag2 = Method83_A(type14_B3, j, size, out rect);
				type14_B3.field189_B = 0;
			}
			type14_B3.field192_B = !flag2;
			if (flag2)
			{
				type14_B3.field193_B = rect.Position - type14_B3.field185_A;
			}
			type14_B3.Method122_A(flag2 ? rect : new Rect2(Mathf.Clamp(type14_B3.field185_A.X - bubbleSize.X * 0.5f, 14f, max), y, bubbleSize.X, bubbleSize.Y), num, flag2, flag);
		}
		Actor actor = null;
		if (field121_A.Shop.InputEnabled && !Type1422_Q.AnyOpen && (Type841_x.Root == null || !Type841_x.Root.Transitioning))
		{
			Vector2 vector3 = field133_A ?? GetViewport().GetMousePosition();
			if (vector3.X >= 0f && vector3.Y >= 0f && vector3.X <= size.X && vector3.Y <= size.Y)
			{
				actor = field121_A.Method210_A(vector3);
			}
		}
		if (actor != field124_A)
		{
			if (actor != null)
			{
				field124_A = actor;
				field125_A = Method85_B(actor);
			}
			else if (field126_a <= 0f)
			{
				field124_A = null;
			}
		}
		field126_a = Mathf.MoveToward(field126_a, (actor != null && actor == field124_A) ? 1f : 0f, num / 0.12f);
		if (field126_a <= 0f && actor == null)
		{
			field124_A = null;
		}
		QueueRedraw();
	}

	public Vector2 Method77_A(Vector2 P_0, Vector2 P_1)
	{
		Rect2 rect = new Rect2(P_0 - P_1 * 0.5f, P_1);
		for (int i = 0; i < 3; i++)
		{
			bool flag = false;
			for (int j = 0; j < field122_A.Count; j++)
			{
				Type14_B type14_B = field122_A[j];
				if (!type14_B.field190_A && !type14_B.field192_B && !(type14_B.Target.Size.X <= 0f) && Method78_A(rect, type14_B.Target))
				{
					rect.Position = new Vector2(rect.Position.X, type14_B.Target.Position.Y - P_1.Y - 10f);
					flag = true;
				}
			}
			if (!flag)
			{
				break;
			}
		}
		rect.Position = new Vector2(rect.Position.X, Mathf.Max(14f, rect.Position.Y));
		return rect.Position + P_1 * 0.5f;
	}

	private static bool Method78_A(Rect2 P_0, Rect2 P_1)
	{
		if (P_0.Position.X < P_1.End.X + 8f && P_0.End.X > P_1.Position.X - 8f && P_0.Position.Y < P_1.End.Y + 8f)
		{
			return P_0.End.Y > P_1.Position.Y - 8f;
		}
		return false;
	}

	private bool Method79_A(Rect2 P_0, int P_1)
	{
		Rect2 rect;
		return Method80_A(P_0, P_1, out rect);
	}

	private bool Method80_A(Rect2 P_0, int P_1, out Rect2 P_2)
	{
		for (int i = 0; i < P_1; i++)
		{
			if (!field123_a[i].field192_B && Method78_A(P_0, field123_a[i].Target))
			{
				P_2 = field123_a[i].Target;
				return true;
			}
		}
		for (int j = 0; j < field135_a.Count; j++)
		{
			if (Method78_A(P_0, field135_a[j]))
			{
				P_2 = field135_a[j];
				return true;
			}
		}
		for (int k = 0; k < field138_B.Count; k++)
		{
			if (Method78_A(P_0, field138_B[k]))
			{
				P_2 = field138_B[k];
				return true;
			}
		}
		P_2 = default(Rect2);
		return false;
	}

	private void Method81_a(Actor P_0)
	{
		field138_B.Clear();
		bool flag;
		if (P_0 is CustomerActor customerActor && !P_0.Removing)
		{
			Type1279_k visit = customerActor.Visit;
			if (visit != null)
			{
				VisitPhase phase = visit.Phase;
				if ((uint)(phase - 2) <= 1u)
				{
					flag = true;
					goto IL_003a;
				}
			}
		}
		flag = false;
		goto IL_003a;
		IL_003a:
		if (flag)
		{
			Method82_A(P_0, field121_A.Player);
			Method82_A(P_0, field121_A.Kasir);
		}
	}

	private void Method82_A(Actor P_0, Actor P_1)
	{
		if (P_1 != null && GodotObject.IsInstanceValid(P_1) && !P_1.Removing)
		{
			Vector3 vector = P_1.Pos - P_0.Pos;
			if (!(vector.X * vector.X + vector.Z * vector.Z > 5.76f))
			{
				Vector2 vector2 = field121_A.Method207_B(P_1.HeadTopAnchor);
				Vector2 vector3 = field121_A.Method207_B(P_1.Pos);
				float num = 0.62f * field121_A.PixelsPerMetre;
				field138_B.Add(new Rect2(vector2.X - num * 0.5f, vector2.Y, num, Mathf.Max(20f, (vector3.Y - vector2.Y) * 0.5f)));
			}
		}
	}

	private bool Method83_A(Type14_B P_0, int P_1, Vector2 P_2, out Rect2 P_3)
	{
		Type13_b type13_b = default(Type13_b);
		type13_b.field174_A = this;
		type13_b.field175_A = P_0.BubbleSize;
		type13_b.field172_A = Mathf.Max(14f, P_2.X - type13_b.field175_A.X - 14f);
		type13_b.field173_a = Mathf.Max(14f, P_2.Y - type13_b.field175_A.Y - 14f);
		Vector2 position = Method103_A(P_0.field185_A.X - type13_b.field175_A.X * 0.5f, P_0.field185_A.Y - 14f - type13_b.field175_A.Y, ref type13_b);
		Vector2 vector = Method103_A(P_0.field185_A.X + P_0.field193_B.X, P_0.field185_A.Y + P_0.field193_B.Y, ref type13_b);
		field139_b.Clear();
		field139_b.Add(new Rect2(position, type13_b.field175_A));
		if (P_0.Target.Size.X > 0f)
		{
			Method104_a(vector.X, vector.Y, ref type13_b);
		}
		P_3 = default(Rect2);
		float num = float.MaxValue;
		for (int i = 0; i < field139_b.Count; i++)
		{
			Rect2 rect = field139_b[i];
			if (Method80_A(rect, P_1, out var rect2))
			{
				Method104_a(rect.Position.X, rect2.Position.Y - type13_b.field175_A.Y - 14f - 5f, ref type13_b);
				Method104_a(rect2.Position.X - type13_b.field175_A.X - 10f, rect.Position.Y, ref type13_b);
				Method104_a(rect2.End.X + 10f, rect.Position.Y, ref type13_b);
				Method104_a(rect.Position.X, rect2.End.Y + 10f, ref type13_b);
				continue;
			}
			float num2 = Mathf.Max(0f, Mathf.Max(rect.Position.X + 22f - P_0.field185_A.X, P_0.field185_A.X - (rect.End.X - 22f)));
			float num3 = ((rect.Position.Y > P_0.field185_A.Y) ? (rect.Position.Y - P_0.field185_A.Y) : Mathf.Max(0f, P_0.field185_A.Y - rect.End.Y));
			float num4 = num2 + num3;
			if (rect.End.Y > P_0.field185_A.Y + 4f)
			{
				num4 += ((rect.Position.X < P_0.field185_A.X + 40f && rect.End.X > P_0.field185_A.X - 40f) ? 600f : 160f);
			}
			if ((rect.Position - vector).LengthSquared() < 9f)
			{
				num4 -= 60f;
			}
			if (num4 < num)
			{
				num = num4;
				P_3 = rect;
			}
		}
		return num < float.MaxValue;
	}

	private void Method84_A()
	{
		field135_a.Clear();
		if (!field137_A)
		{
			field137_A = true;
			field136_A = Type841_x.Root?.TopLayer?.GetNodeOrNull("Toaster")?.FindChild("Stack", recursive: true, owned: false);
		}
		if (field136_A != null && GodotObject.IsInstanceValid(field136_A))
		{
			int childCount = field136_A.GetChildCount();
			for (int i = 0; i < childCount; i++)
			{
				if (field136_A.GetChild(i) is Control { Visible: not false } control && control.Modulate.A > 0.2f)
				{
					field135_a.Add(control.GetGlobalRect());
				}
			}
		}
		for (int j = 0; j < field134_A.Count; j++)
		{
			field135_a.Add(field134_A[j]);
		}
	}

	private static string Method85_B(Actor P_0)
	{
		if (!(P_0 is CustomerActor customerActor))
		{
			if (P_0 is Type47_w)
			{
				return P_0.field3_A + "  ·  " + Type870_c.Method6855_b("Teknisi");
			}
			if (P_0 is Type52_X)
			{
				return P_0.field3_A + "  ·  " + Type870_c.Method6855_b("Kasir");
			}
			if (P_0 is Type56_x type56_x)
			{
				return P_0.field3_A + "  ·  " + ((type56_x.Def.Id == "asisten") ? Type870_c.Method6855_b("Asisten") : Type870_c.Method6855_b("Teknisi"));
			}
		}
		else if (customerActor.Visit != null)
		{
			Type1279_k visit = customerActor.Visit;
			Type863_A ticket = visit.Ticket;
			if (visit.BuysShelfPc)
			{
				return customerActor.field3_A + "  ·  " + Type870_c.Method6859_A("Beli PC {0}", Type1077_y.Method10145_A(ticket.No));
			}
			if (visit.Purpose == VisitPurpose.Pickup && ticket != null && ticket.No > 0)
			{
				return customerActor.field3_A + "  ·  " + Type870_c.Method6859_A("Ambil {0}", Type1077_y.Method10145_A(ticket.No));
			}
			if (visit.Purpose == VisitPurpose.DataBuyer)
			{
				return customerActor.field3_A + "  ·  " + Type870_c.Method6855_b("Paket data");
			}
			if (visit.Purpose == VisitPurpose.Scammer)
			{
				return customerActor.field3_A + "  ·  " + Type870_c.Method6855_b("Katanya tim Wong Baim");
			}
			if (visit.Purpose == VisitPurpose.Child)
			{
				return customerActor.field3_A + "  ·  " + Type870_c.Method6859_A("Anak {0}", "Pak Budi");
			}
			if (ticket?.Device == null)
			{
				return customerActor.field3_A;
			}
			return customerActor.field3_A + "  ·  " + Type870_c.Method6855_b(ticket.Device.Short);
		}
		if (!string.IsNullOrEmpty(P_0.field3_A))
		{
			return P_0.field3_A;
		}
		return "";
	}

	private static float Method86_A(CustomerActor P_0)
	{
		Type1279_k visit = P_0.Visit;
		if (visit == null || P_0.Removing)
		{
			return 12f;
		}
		switch (visit.Phase)
		{
		case VisitPhase.AtCounter:
			if (!P_0.HasPath)
			{
				return 66f;
			}
			return 44f;
		case VisitPhase.InQueue:
		case VisitPhase.Seated:
			if (!P_0.HasPath)
			{
				return 44f;
			}
			return 12f;
		case VisitPhase.Leaving:
			if (visit.Happy || visit.Angry)
			{
				float leavingTime = P_0.LeavingTime;
				if (leavingTime >= 0f && leavingTime < 2.8f)
				{
					return 64f;
				}
			}
			return 12f;
		default:
			return 12f;
		}
	}

	public override void _Draw()
	{
		if (field121_A == null || !GodotObject.IsInstanceValid(field121_A))
		{
			return;
		}
		IReadOnlyList<CustomerActor> customers = field121_A.Customers;
		for (int i = 0; i < customers.Count; i++)
		{
			CustomerActor customerActor = customers[i];
			Type1279_k visit = customerActor.Visit;
			if (visit == null || customerActor.Removing || customerActor.Alpha < 0.6f)
			{
				continue;
			}
			Vector2 vector = field121_A.Method207_B(customerActor.HeadTopAnchor);
			switch (visit.Phase)
			{
			case VisitPhase.AtCounter:
				if (!customerActor.HasPath)
				{
					Method90_A(vector, visit.Patience01, i);
				}
				else
				{
					Method89_A(vector, visit.Patience01);
				}
				break;
			case VisitPhase.InQueue:
			case VisitPhase.Seated:
				if (!customerActor.HasPath)
				{
					Method89_A(vector, visit.Patience01);
				}
				break;
			case VisitPhase.Leaving:
				if ((visit.Happy || visit.Angry) && customerActor.LeavingTime >= 0f && customerActor.LeavingTime < 2.8f)
				{
					Method91_A(vector, visit.Happy, customerActor.LeavingTime);
				}
				break;
			}
		}
		if (field124_A != null && field126_a > 0.01f && GodotObject.IsInstanceValid(field124_A) && !field124_A.Removing && field125_A.Length > 0)
		{
			Method92_A(field121_A.Method207_B(field124_A.Pos) + new Vector2(0f, 16f), field125_A, field126_a);
		}
	}

	private void Method88_A(Vector2 P_0, float P_1, float P_2, float P_3, Color P_4)
	{
		DrawArc(P_0, P_1, 0f, (float)Math.PI * 2f, 40, new Color(1f, 1f, 1f, 0.16f), P_2, antialiased: true);
		float num = Mathf.Clamp(P_3, 0f, 1f) * ((float)Math.PI * 2f);
		if (num > 0.02f)
		{
			DrawArc(P_0, P_1, -(float)Math.PI / 2f, -(float)Math.PI / 2f + num, Mathf.Max(6, (int)(40f * P_3) + 4), P_4, P_2, antialiased: true);
		}
	}

	private void Method89_A(Vector2 P_0, float P_1)
	{
		Color color = Type1419_p.Method14094_A(P_1);
		float num = ((P_1 < 0.3f) ? (1f + 0.12f * Mathf.Sin(field127_B * 9f)) : 1f);
		Vector2 vector = P_0 - new Vector2(0f, 22f);
		float num2 = 15f * num;
		DrawCircle(vector + new Vector2(0f, 2.5f), num2 + 1.5f, new Color(0f, 0f, 0f, 0.22f));
		DrawCircle(vector, num2, Type1419_p.field13953_J);
		Method88_A(vector, num2 - 4.2f, 4.4f, P_1, color);
		DrawCircle(vector, 4.2f, color);
	}

	private void Method90_A(Vector2 P_0, float P_1, int P_2)
	{
		Color color = Type1419_p.Method14094_A(P_1);
		float num = Mathf.Abs(Mathf.Sin(field127_B * 4.4f + (float)P_2));
		Vector2 position = P_0 - new Vector2(0f, 30f + 9f * num);
		float num2 = 1f + 0.1f * (1f - num) * (1f - num);
		DrawSetTransform(P_0 - new Vector2(0f, 4f), 0f, new Vector2(1f, 0.38f));
		DrawCircle(Vector2.Zero, 12f - 4f * num, new Color(0f, 0f, 0f, 0.2f - 0.08f * num));
		DrawSetTransform(position, 0f, new Vector2(num2, 2f - num2));
		if (P_1 < 0.3f)
		{
			DrawArc(Vector2.Zero, 26f + 2f * Mathf.Sin(field127_B * 9f), 0f, (float)Math.PI * 2f, 40, new Color(Type1419_p.field13947_G, 0.55f), 3f, antialiased: true);
		}
		DrawCircle(new Vector2(0f, 2.5f), 23.5f, new Color(0f, 0f, 0f, 0.25f));
		DrawCircle(Vector2.Zero, 22f, Type1419_p.field13953_J);
		Method88_A(Vector2.Zero, 17.6f, 4.8f, P_1, color);
		DrawCircle(Vector2.Zero, 13.4f, Type1419_p.field13943_E);
		Type1419_p.Method14093_A(this, Type1419_p.FontHeavy, "!", new Vector2(0f, -0.5f), 24, Type1419_p.field13939_C);
		DrawSetTransform(Vector2.Zero, 0f, Vector2.One);
	}

	private void Method91_A(Vector2 P_0, bool P_1, float P_2)
	{
		float num = Type1078_Z.Method10153_A(Mathf.Clamp(P_2 / 0.3f, 0f, 1f));
		float num2 = 1f - Type46_E.Method432_C((P_2 - 2.3999999f) / 0.4f);
		float num3 = num * num2;
		if (!(num3 <= 0.01f))
		{
			Vector2 position = P_0 - new Vector2(0f, 30f + 10f * Type46_E.Method432_C(P_2 / 1.2f));
			float rotation = (P_1 ? (Mathf.Sin(P_2 * 6f) * 0.1f) : (Mathf.Sin(P_2 * 30f) * 0.05f * (1f - Type46_E.Method432_C(P_2 / 1.4f))));
			DrawSetTransform(position, rotation, new Vector2(num3, num3));
			DrawCircle(new Vector2(0f, 3f), 23f, new Color(0f, 0f, 0f, 0.22f));
			Type1472_V.Method14352_A(this, P_1 ? Type1472_V.Kind.FaceHappy : Type1472_V.Kind.FaceAngry, new Rect2(-22f, -22f, 44f, 44f), Type1419_p.field13939_C);
			DrawSetTransform(Vector2.Zero, 0f, Vector2.One);
		}
	}

	private void Method92_A(Vector2 P_0, string P_1, float P_2)
	{
		Font fontBold = Type1419_p.FontBold;
		float num = fontBold.GetStringSize(P_1, HorizontalAlignment.Left, -1f, 21, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal).X + 26f;
		float num2 = 32f;
		float num3 = Mathf.Clamp(P_0.X - num * 0.5f, 8f, Mathf.Max(8f, base.Size.X - num - 8f));
		float num4 = Mathf.Min(P_0.Y + (1f - P_2) * 6f, base.Size.Y - num2 - 8f);
		Rect2 rect = new Rect2(num3, num4, num, num2);
		DrawSetTransform(Vector2.Zero, 0f, Vector2.One);
		field132_a.BgColor = new Color(0f, 0f, 0f, 0.22f * P_2);
		field131_A.BgColor = new Color(Type1419_p.field13953_J, P_2);
		DrawStyleBox(field132_a, new Rect2(rect.Position + new Vector2(0f, 3f), rect.Size));
		DrawStyleBox(field131_A, rect);
		float y = num4 + num2 * 0.5f + (fontBold.GetAscent(21) - fontBold.GetDescent(21)) * 0.5f;
		DrawString(fontBold, new Vector2(num3 + 13f, y), P_1, HorizontalAlignment.Left, -1f, 21, new Color(Type1419_p.field13956_k, P_2), TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(19)
		{
			new MethodInfo(Type10_A.field141_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "mgr", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(Type10_A.field142_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type10_A.field143_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "a", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.String, "line", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type10_A.field144_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "a", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(Type10_A.field145_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type10_A.field146_c, new PropertyInfo(Variant.Type.Vector2, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "centre", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2, "size", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type10_A.field147_D, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Rect2, "a", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Rect2, "b", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type10_A.field148_d, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Rect2, "r", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "upTo", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type10_A.field149_E, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "speaker", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(Type10_A.field150_e, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "speaker", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.Object, "staff", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(Type10_A.field151_F, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type10_A.field152_f, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "a", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(Type10_A.field153_G, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "c", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(Type10_A.field154_g, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type10_A.field155_H, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "c", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "radius", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "thick", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "v01", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "col", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type10_A.field156_h, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "head", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "p", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type10_A.field157_I, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "head", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "p", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "index", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type10_A.field158_i, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "head", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "happy", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "t", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type10_A.field159_J, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "a", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type10_A.field141_A && P_1.Count == 1)
		{
			Method70_A(VariantUtils.ConvertTo<ActorManager>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type10_A.field142_a && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type10_A.field143_B && P_1.Count == 2)
		{
			Method74_A(VariantUtils.ConvertTo<Actor>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type10_A.field144_b && P_1.Count == 1)
		{
			Method75_A(VariantUtils.ConvertTo<Actor>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type10_A.field145_C && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type10_A.field146_c && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<Vector2>(Method77_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<Vector2>(in P_1[1])));
			return true;
		}
		if (method == Type10_A.field147_D && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method78_A(VariantUtils.ConvertTo<Rect2>(in P_1[0]), VariantUtils.ConvertTo<Rect2>(in P_1[1])));
			return true;
		}
		if (method == Type10_A.field148_d && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method79_A(VariantUtils.ConvertTo<Rect2>(in P_1[0]), VariantUtils.ConvertTo<int>(in P_1[1])));
			return true;
		}
		if (method == Type10_A.field149_E && P_1.Count == 1)
		{
			Method81_a(VariantUtils.ConvertTo<Actor>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type10_A.field150_e && P_1.Count == 2)
		{
			Method82_A(VariantUtils.ConvertTo<Actor>(in P_1[0]), VariantUtils.ConvertTo<Actor>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type10_A.field151_F && P_1.Count == 0)
		{
			Method84_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type10_A.field152_f && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method85_B(VariantUtils.ConvertTo<Actor>(in P_1[0])));
			return true;
		}
		if (method == Type10_A.field153_G && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method86_A(VariantUtils.ConvertTo<CustomerActor>(in P_1[0])));
			return true;
		}
		if (method == Type10_A.field154_g && P_1.Count == 0)
		{
			_Draw();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type10_A.field155_H && P_1.Count == 5)
		{
			Method88_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]), VariantUtils.ConvertTo<float>(in P_1[3]), VariantUtils.ConvertTo<Color>(in P_1[4]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type10_A.field156_h && P_1.Count == 2)
		{
			Method89_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type10_A.field157_I && P_1.Count == 3)
		{
			Method90_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<int>(in P_1[2]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type10_A.field158_i && P_1.Count == 3)
		{
			Method91_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type10_A.field159_J && P_1.Count == 3)
		{
			Method92_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method95_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type10_A.field147_D && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method78_A(VariantUtils.ConvertTo<Rect2>(in P_1[0]), VariantUtils.ConvertTo<Rect2>(in P_1[1])));
			return true;
		}
		if (method == Type10_A.field152_f && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method85_B(VariantUtils.ConvertTo<Actor>(in P_1[0])));
			return true;
		}
		if (method == Type10_A.field153_G && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method86_A(VariantUtils.ConvertTo<CustomerActor>(in P_1[0])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type10_A.field141_A)
		{
			return true;
		}
		if (method == Type10_A.field142_a)
		{
			return true;
		}
		if (method == Type10_A.field143_B)
		{
			return true;
		}
		if (method == Type10_A.field144_b)
		{
			return true;
		}
		if (method == Type10_A.field145_C)
		{
			return true;
		}
		if (method == Type10_A.field146_c)
		{
			return true;
		}
		if (method == Type10_A.field147_D)
		{
			return true;
		}
		if (method == Type10_A.field148_d)
		{
			return true;
		}
		if (method == Type10_A.field149_E)
		{
			return true;
		}
		if (method == Type10_A.field150_e)
		{
			return true;
		}
		if (method == Type10_A.field151_F)
		{
			return true;
		}
		if (method == Type10_A.field152_f)
		{
			return true;
		}
		if (method == Type10_A.field153_G)
		{
			return true;
		}
		if (method == Type10_A.field154_g)
		{
			return true;
		}
		if (method == Type10_A.field155_H)
		{
			return true;
		}
		if (method == Type10_A.field156_h)
		{
			return true;
		}
		if (method == Type10_A.field157_I)
		{
			return true;
		}
		if (method == Type10_A.field158_i)
		{
			return true;
		}
		if (method == Type10_A.field159_J)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type11_a.field162_B)
		{
			field121_A = VariantUtils.ConvertTo<ActorManager>(in value);
			return true;
		}
		if (name == Type11_a.field163_b)
		{
			field124_A = VariantUtils.ConvertTo<Actor>(in value);
			return true;
		}
		if (name == Type11_a.field164_C)
		{
			field125_A = VariantUtils.ConvertTo<string>(in value);
			return true;
		}
		if (name == Type11_a.field165_c)
		{
			field126_a = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type11_a.field166_D)
		{
			field127_B = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type11_a.field167_d)
		{
			field128_b = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type11_a.field168_E)
		{
			field129_C = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type11_a.field169_e)
		{
			field130_A = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == Type11_a.field170_F)
		{
			field136_A = VariantUtils.ConvertTo<Node>(in value);
			return true;
		}
		if (name == Type11_a.field171_f)
		{
			field137_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type11_a.field160_A)
		{
			value = VariantUtils.CreateFrom<Actor>(Hovered);
			return true;
		}
		if (name == Type11_a.field161_a)
		{
			value = VariantUtils.CreateFrom<int>(BubbleCount);
			return true;
		}
		if (name == Type11_a.field162_B)
		{
			value = VariantUtils.CreateFrom(in field121_A);
			return true;
		}
		if (name == Type11_a.field163_b)
		{
			value = VariantUtils.CreateFrom(in field124_A);
			return true;
		}
		if (name == Type11_a.field164_C)
		{
			value = VariantUtils.CreateFrom(in field125_A);
			return true;
		}
		if (name == Type11_a.field165_c)
		{
			value = VariantUtils.CreateFrom(in field126_a);
			return true;
		}
		if (name == Type11_a.field166_D)
		{
			value = VariantUtils.CreateFrom(in field127_B);
			return true;
		}
		if (name == Type11_a.field167_d)
		{
			value = VariantUtils.CreateFrom(in field128_b);
			return true;
		}
		if (name == Type11_a.field168_E)
		{
			value = VariantUtils.CreateFrom(in field129_C);
			return true;
		}
		if (name == Type11_a.field169_e)
		{
			value = VariantUtils.CreateFrom(in field130_A);
			return true;
		}
		if (name == Type11_a.field170_F)
		{
			value = VariantUtils.CreateFrom(in field136_A);
			return true;
		}
		if (name == Type11_a.field171_f)
		{
			value = VariantUtils.CreateFrom(in field137_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type11_a.field162_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type11_a.field163_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type11_a.field164_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type11_a.field165_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type11_a.field166_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type11_a.field167_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type11_a.field168_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type11_a.field169_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type11_a.field170_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type11_a.field171_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type11_a.field160_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type11_a.field161_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type11_a.field162_B, Variant.From(in field121_A));
		P_0.AddProperty(Type11_a.field163_b, Variant.From(in field124_A));
		P_0.AddProperty(Type11_a.field164_C, Variant.From(in field125_A));
		P_0.AddProperty(Type11_a.field165_c, Variant.From(in field126_a));
		P_0.AddProperty(Type11_a.field166_D, Variant.From(in field127_B));
		P_0.AddProperty(Type11_a.field167_d, Variant.From(in field128_b));
		P_0.AddProperty(Type11_a.field168_E, Variant.From(in field129_C));
		P_0.AddProperty(Type11_a.field169_e, Variant.From(in field130_A));
		P_0.AddProperty(Type11_a.field170_F, Variant.From(in field136_A));
		P_0.AddProperty(Type11_a.field171_f, Variant.From(in field137_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type11_a.field162_B, out var value))
		{
			field121_A = value.As<ActorManager>();
		}
		if (P_0.TryGetProperty(Type11_a.field163_b, out var value2))
		{
			field124_A = value2.As<Actor>();
		}
		if (P_0.TryGetProperty(Type11_a.field164_C, out var value3))
		{
			field125_A = value3.As<string>();
		}
		if (P_0.TryGetProperty(Type11_a.field165_c, out var value4))
		{
			field126_a = value4.As<float>();
		}
		if (P_0.TryGetProperty(Type11_a.field166_D, out var value5))
		{
			field127_B = value5.As<float>();
		}
		if (P_0.TryGetProperty(Type11_a.field167_d, out var value6))
		{
			field128_b = value6.As<float>();
		}
		if (P_0.TryGetProperty(Type11_a.field168_E, out var value7))
		{
			field129_C = value7.As<float>();
		}
		if (P_0.TryGetProperty(Type11_a.field169_e, out var value8))
		{
			field130_A = value8.As<Vector2>();
		}
		if (P_0.TryGetProperty(Type11_a.field170_F, out var value9))
		{
			field136_A = value9.As<Node>();
		}
		if (P_0.TryGetProperty(Type11_a.field171_f, out var value10))
		{
			field137_A = value10.As<bool>();
		}
	}

	[CompilerGenerated]
	private Vector2 Method103_A(float P_0, float P_1, ref Type13_b P_2)
	{
		return new Vector2(Mathf.Clamp(P_0, 14f, P_2.field172_A), Mathf.Clamp(P_1, 14f, P_2.field173_a));
	}

	[CompilerGenerated]
	private void Method104_a(float P_0, float P_1, ref Type13_b P_2)
	{
		if (field139_b.Count >= 90)
		{
			return;
		}
		Vector2 vector = Method103_A(P_0, P_1, ref P_2);
		for (int i = 0; i < field139_b.Count; i++)
		{
			if ((field139_b[i].Position - vector).LengthSquared() < 4f)
			{
				return;
			}
		}
		field139_b.Add(new Rect2(vector, P_2.field175_A));
	}
}
