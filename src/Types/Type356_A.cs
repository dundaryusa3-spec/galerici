using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_A;
using Recovered_B;
using Recovered_c;
using Recovered_f;

namespace Recovered_a;

public class Type356_A : Control
{
	public class Type357_A : MethodName
	{
		public static readonly StringName field2944_A = "_Process";

		public static readonly StringName field2945_a = "Text";

		public static readonly StringName field2946_B = "_Draw";

		public static readonly StringName field2947_b = "DrawCone";

		public static readonly StringName field2948_C = "DrawHeat";

		public static readonly StringName field2949_c = "Ring";

		public static readonly StringName field2950_D = "DrawSolder";

		public static readonly StringName field2951_d = "Bar";

		public static readonly StringName field2952_E = "DrawIron";

		public static readonly StringName field2953_e = "DrawWire";

		public static readonly StringName field2954_F = "DrawGrip";
	}

	public class Type358_a : PropertyName
	{
		public static readonly StringName field2955_A = "_game";

		public static readonly StringName field2956_a = "_t";

		public static readonly StringName field2957_B = "_dt";

		public static readonly StringName field2958_b = "_ringShift";
	}

	public class Type359_B : SignalName
	{
	}

	private HdmiGame field2936_A;

	private float field2937_A;

	private static readonly Color field2938_A = new Color(0.07f, 0.08f, 0.11f, 0.9f);

	private static readonly Color field2939_a = new Color("#5FA8E8");

	private float field2940_a;

	public const float field2941_B = 34f;

	private float[] field2942_A = Array.Empty<float>();

	private static readonly Color field2943_B = new Color(0f, 0f, 0f, 0.28f);

	public Type356_A()
		: this(null)
	{
	}

	public Type356_A(HdmiGame P_0)
	{
		field2936_A = P_0;
		base.Name = "HdmiOverlay";
		base.MouseFilter = MouseFilterEnum.Ignore;
		SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect, LayoutPresetMode.Minsize);
	}

	public override void _Process(double P_0)
	{
		field2937_A += (float)P_0;
		field2940_a = (float)P_0;
		QueueRedraw();
	}

	private void Method2628_A(Vector2 P_0, string P_1, int P_2, Color P_3)
	{
		Font fontHeavy = Type1419_p.FontHeavy;
		Vector2 stringSize = fontHeavy.GetStringSize(P_1, HorizontalAlignment.Left, -1f, P_2, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal);
		Vector2 pos = new Vector2(P_0.X - stringSize.X * 0.5f, P_0.Y);
		DrawStringOutline(fontHeavy, pos, P_1, HorizontalAlignment.Left, -1f, P_2, 9, field2938_A, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
		DrawString(fontHeavy, pos, P_1, HorizontalAlignment.Left, -1f, P_2, P_3, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
	}

	public override void _Draw()
	{
		if (field2936_A != null && GodotObject.IsInstanceValid(field2936_A) && field2936_A.Ctx != null)
		{
			HdmiGame.Stage state = field2936_A.State;
			bool flag = (uint)(state - 2) <= 3u;
			if (flag && field2936_A.View < 1.15f)
			{
				Method2630_A(field2936_A);
			}
			if (field2936_A.State == HdmiGame.Stage.Heat)
			{
				Method2631_a(field2936_A);
			}
			else if (field2936_A.State == HdmiGame.Stage.Solder)
			{
				Method2633_B(field2936_A);
			}
		}
	}

	private void Method2630_A(HdmiGame P_0)
	{
		Vector3? realPortWorld = P_0.RealPortWorld;
		if (!realPortWorld.HasValue)
		{
			return;
		}
		Vector3 valueOrDefault = realPortWorld.GetValueOrDefault();
		Vector2 vector = P_0.Ctx.Method638_B(valueOrDefault);
		Vector2 vector2 = P_0.Ctx.Method638_B(P_0.LensWorld);
		float num = vector2.DistanceTo(P_0.Ctx.Method638_B(P_0.LensEdgeWorld));
		Vector2 vector3 = vector2 - vector;
		float num2 = vector3.Length();
		if (!(num2 < num * 0.9f))
		{
			Vector2 vector4 = vector3 / num2;
			Vector2 vector5 = new Vector2(0f - vector4.Y, vector4.X);
			Color color = new Color(1f, 1f, 1f, 0.75f);
			float[] array = new float[2] { -1f, 1f };
			foreach (float num3 in array)
			{
				Vector2 to = vector2 + vector5 * (num3 * num * 0.82f) - vector4 * (num * 0.45f);
				DrawLine(vector, to, field2938_A, 5f, antialiased: true);
				DrawLine(vector, to, color, 2.5f, antialiased: true);
			}
			DrawArc(vector, 13f, 0f, (float)Math.PI * 2f, 20, field2938_A, 6f, antialiased: true);
			DrawArc(vector, 13f, 0f, (float)Math.PI * 2f, 20, color, 3f, antialiased: true);
		}
	}

	private void Method2631_a(HdmiGame P_0)
	{
		if (field2942_A.Length != P_0.ZoneCount)
		{
			field2942_A = new float[P_0.ZoneCount];
		}
		bool flag = Type976_p.IsMobile && P_0.Ctx.MouseDown;
		float x = P_0.Ctx.Method638_B(P_0.PortWorld).X;
		float num = BenchHud.FingerClearance + 34f + 8f;
		for (int i = 0; i < P_0.ZoneCount; i++)
		{
			Vector2 vector = P_0.Ctx.Method638_B(P_0.Method2414_a(i));
			Method2632_A(P_0, i, vector);
			float num2 = 0f;
			if (flag && vector.DistanceTo(P_0.Ctx.MouseScreen) < BenchHud.FingerRadius)
			{
				float num3 = ((vector.X < x) ? 1f : (-1f));
				float num4 = P_0.Ctx.MouseScreen.X + num3 * num;
				if ((num4 - vector.X) * num3 > 0f)
				{
					num2 = num4 - vector.X;
				}
			}
			field2942_A[i] = Mathf.Lerp(field2942_A[i], num2, Mathf.Clamp(field2940_a * 16f, 0f, 1f));
			if (Mathf.Abs(field2942_A[i] - num2) < 0.5f)
			{
				field2942_A[i] = num2;
			}
			if (!(Mathf.Abs(field2942_A[i]) <= 68f))
			{
				Vector2 vector2 = vector + new Vector2(field2942_A[i], 0f);
				DrawLine(vector, vector2, field2938_A, 7f, antialiased: true);
				DrawLine(vector, vector2, new Color(1f, 1f, 1f, 0.8f), 3f, antialiased: true);
				Method2632_A(P_0, i, vector2);
			}
		}
		if (!P_0.Heating)
		{
			Vector2 vector3 = P_0.Ctx.Method638_B(P_0.PortWorld);
			Method2628_A(vector3 + new Vector2(0f, -96f), Type1076_Y.Method10137_a(Type870_c.Method6855_b("Tahan LMB, putar-putar di atas port")), 28, Type1419_p.field13943_E);
		}
	}

	private void Method2632_A(HdmiGame P_0, int P_1, Vector2 P_2)
	{
		float num = P_0.Burn + 0.08f;
		float num2 = P_0.Method2413_A(P_1);
		DrawArc(P_2, 34f, 0f, (float)Math.PI * 2f, 40, field2938_A, 16f, antialiased: true);
		DrawArc(P_2, 34f, -(float)Math.PI / 2f + (float)Math.PI * 2f * P_0.BandLo / num, -(float)Math.PI / 2f + (float)Math.PI * 2f * P_0.Burn / num, 20, new Color(Type1419_p.field13945_F, 0.45f), 12f, antialiased: true);
		if (P_0.CanCook)
		{
			DrawArc(P_2, 34f, -(float)Math.PI / 2f + (float)Math.PI * 2f * P_0.Burn / num, 4.712389f, 8, new Color(Type1419_p.field13947_G, 0.7f), 12f, antialiased: true);
		}
		Color color = ((num2 < P_0.BandLo) ? field2939_a.Lerp(Type1419_p.field13950_h, Mathf.SmoothStep(0.42f, 0.58f, num2 / P_0.BandLo)) : ((num2 <= P_0.BandHi) ? Type1419_p.field13945_F : Type1419_p.field13950_h.Lerp(Type1419_p.field13947_G, Mathf.Clamp((num2 - P_0.BandHi) / (P_0.Burn - P_0.BandHi), 0f, 1f))));
		if (num2 > 0.01f)
		{
			DrawArc(P_2, 34f, -(float)Math.PI / 2f, -(float)Math.PI / 2f + (float)Math.PI * 2f * Mathf.Min(num2, num) / num, 32, color, 8f, antialiased: true);
		}
		DrawCircle(P_2, 13f, field2938_A);
		DrawCircle(P_2, 10f, P_0.Method2496_d(P_1) ? Type1419_p.field13945_F : color.Darkened(0.25f));
		if (P_0.Method2496_d(P_1))
		{
			DrawLine(P_2 + new Vector2(-5f, 0f), P_2 + new Vector2(-1f, 4f), field2938_A, 3f, antialiased: true);
			DrawLine(P_2 + new Vector2(-1f, 4f), P_2 + new Vector2(6f, -4f), field2938_A, 3f, antialiased: true);
		}
	}

	private void Method2633_B(HdmiGame P_0)
	{
		bool fingers = HdmiGame.Fingers;
		float pitchPx = P_0.PitchPx;
		float num = 1f + 0.12f * Mathf.Sin(field2937_A * 6f);
		if (!P_0.Close)
		{
			Vector2 vector = P_0.Ctx.Method638_B(P_0.RowWorld);
			float num2 = pitchPx * 20f * 0.5f;
			Rect2 rect = new Rect2(vector.X - num2, vector.Y - pitchPx * 1.6f, num2 * 2f, pitchPx * 3.2f).Grow(4f * num);
			DrawRect(rect, field2938_A, filled: false, 8f);
			DrawRect(rect, Type1419_p.field13943_E, filled: false, 4f);
			Method2628_A(new Vector2(vector.X, rect.End.Y + 44f), fingers ? Type870_c.Method6855_b("Cubit atau ketuk untuk memperbesar") : Type870_c.Method6855_b("Roda mouse atau klik untuk memperbesar"), 28, Type1419_p.field13943_E);
		}
		else
		{
			int nextPin = P_0.NextPin;
			if (nextPin >= 0 && P_0.OnPin < 0 && (P_0.Marks || !P_0.Tried))
			{
				Vector2 vector2 = P_0.Ctx.Method638_B(P_0.Method2428_C(nextPin)) + new Vector2(0f, (0f - pitchPx) * 1.9f - 6f * num);
				DrawColoredPolygon(new Vector2[3]
				{
					vector2 + new Vector2(0f, 20f),
					vector2 + new Vector2(-15f, -6f),
					vector2 + new Vector2(15f, -6f)
				}, field2938_A);
				DrawColoredPolygon(new Vector2[3]
				{
					vector2 + new Vector2(0f, 14f),
					vector2 + new Vector2(-10f, -3f),
					vector2 + new Vector2(10f, -3f)
				}, Type1419_p.field13943_E);
			}
		}
		if (P_0.Marks)
		{
			bool flag = false;
			bool flag2 = false;
			for (int i = 0; i < 19; i++)
			{
				if (P_0.Method2426_B(i) == HdmiGame.Joint.Dry && i != P_0.OnPin)
				{
					Vector2 vector3 = P_0.Ctx.Method638_B(P_0.Method2428_C(i));
					float num3 = Mathf.Max(15f, pitchPx * 0.5f) * num;
					DrawArc(vector3, num3, 0f, (float)Math.PI * 2f, 20, field2938_A, 7f, antialiased: true);
					DrawArc(vector3, num3, 0f, (float)Math.PI * 2f, 20, Type1419_p.field13947_G, 4f, antialiased: true);
					if (!flag && P_0.OnPin < 0)
					{
						flag = true;
						Method2628_A(vector3 + new Vector2(0f, 0f - num3 - 12f), Type870_c.Method6855_b("BELUM KENA"), 20, Type1419_p.field13947_G);
					}
				}
				if (i < 18 && P_0.Method2427_b(i))
				{
					Vector2 vector4 = P_0.Ctx.Method638_B(P_0.Method2429_c(i));
					float num4 = Mathf.Max(19f, pitchPx * 0.6f) * num;
					DrawArc(vector4, num4, 0f, (float)Math.PI * 2f, 20, field2938_A, 7f, antialiased: true);
					DrawArc(vector4, num4, 0f, (float)Math.PI * 2f, 20, Type1419_p.field13950_h, 4f, antialiased: true);
					if (!flag2 && P_0.OnPin < 0)
					{
						flag2 = true;
						Method2628_A(vector4 + new Vector2(0f, num4 + 34f), fingers ? Type870_c.Method6855_b("JEMBATAN: ketuk") : Type870_c.Method6855_b("JEMBATAN: klik"), 20, Type1419_p.field13950_h);
					}
				}
			}
		}
		bool flag3 = P_0.OnPin >= 0;
		Method2636_a(P_0.WireTip, P_0.WireOn, flag3);
		Method2635_A(P_0.IronTip, P_0.IronDown, flag3);
		if (fingers)
		{
			Method2637_A(P_0.IronGrip, P_0.IronHeld, Type870_c.Method6855_b("SOLDER"));
			Method2637_A(P_0.WireGrip, P_0.WireHeld, Type870_c.Method6855_b("TIMAH"));
		}
		else if (P_0.Close && P_0.IronDown && !P_0.WireOn && P_0.OnPin < 0)
		{
			Method2628_A(P_0.IronTip + new Vector2(0f, (0f - pitchPx) * 1.9f - 30f), Type870_c.Method6855_b("Tahan [Spasi]: timah"), 24, Type1419_p.field13943_E);
		}
		if (flag3)
		{
			Vector2 vector5 = P_0.Ctx.Method638_B(P_0.Method2428_C(P_0.OnPin)) + new Vector2(0f, 0f - Mathf.Max(96f, pitchPx * 1.9f));
			float fillMax = P_0.FillMax;
			float fill = P_0.Fill;
			DrawCircle(vector5, 46f, field2938_A);
			DrawArc(vector5, 34f, -(float)Math.PI / 2f + (float)Math.PI * 2f * P_0.GreenAt / fillMax, -(float)Math.PI / 2f + (float)Math.PI * 2f * P_0.OverAt / fillMax, 20, new Color(Type1419_p.field13945_F, 0.5f), 12f, antialiased: true);
			DrawArc(vector5, 34f, -(float)Math.PI / 2f + (float)Math.PI * 2f * P_0.OverAt / fillMax, 4.712389f, 12, new Color(Type1419_p.field13947_G, 0.7f), 12f, antialiased: true);
			Color color = ((fill < P_0.GreenAt) ? Type1419_p.field13943_E : ((fill <= P_0.OverAt) ? Type1419_p.field13945_F : Type1419_p.field13947_G));
			if (fill > 0.01f)
			{
				DrawArc(vector5, 34f, -(float)Math.PI / 2f, -(float)Math.PI / 2f + (float)Math.PI * 2f * Mathf.Min(fill, fillMax) / fillMax, 32, color, 8f, antialiased: true);
			}
			DrawCircle(vector5, 14f, color);
			string text = ((fill < P_0.GreenAt) ? Type870_c.Method6855_b("TAHAN") : ((fill <= P_0.OverAt) ? Type870_c.Method6855_b("ANGKAT!") : Type870_c.Method6855_b("KELAMAAN")));
			Method2628_A(vector5 + new Vector2(0f, -56f), text, 26, color);
		}
	}

	private void Method2634_A(Vector2 P_0, Vector2 P_1, float P_2, float P_3, Color P_4)
	{
		Vector2 vector = (P_1 - P_0).Normalized();
		Vector2 vector2 = new Vector2(0f - vector.Y, vector.X);
		DrawColoredPolygon(new Vector2[4]
		{
			P_0 + vector2 * P_2,
			P_1 + vector2 * P_3,
			P_1 - vector2 * P_3,
			P_0 - vector2 * P_2
		}, P_4);
	}

	private void Method2635_A(Vector2 P_0, bool P_1, bool P_2)
	{
		Vector2 field2609_A = HdmiGame.field2609_A;
		float num = Mathf.Max(300f, HdmiGame.GripLen + 96f);
		Vector2 vector = (P_1 ? Vector2.Zero : new Vector2(0f, -7f));
		Vector2 vector2 = P_0 + vector;
		Vector2 vector3 = new Vector2(5f, 8f) + (P_1 ? Vector2.Zero : new Vector2(3f, 6f));
		Method2634_A(vector2 + vector3, vector2 + vector3 + field2609_A * num, 4f, 17f, field2943_B);
		Method2634_A(vector2 + field2609_A * 128f, vector2 + field2609_A * num, 17f, 17f, new Color("#2F6FB8"));
		DrawCircle(vector2 + field2609_A * num, 17f, new Color("#2F6FB8"));
		Method2634_A(vector2 + field2609_A * 150f, vector2 + field2609_A * (num - 26f), 5f, 5f, new Color("#4F8FD6"));
		Method2634_A(vector2 + field2609_A * 108f, vector2 + field2609_A * 130f, 13f, 14f, new Color("#22262C"));
		Method2634_A(vector2 + field2609_A * 44f, vector2 + field2609_A * 110f, 6f, 6f, new Color("#AEB6C0"));
		Color color = (P_2 ? new Color("#FFB347") : (P_1 ? new Color("#E8C9A0") : new Color("#D9DEE4")));
		Method2634_A(vector2, vector2 + field2609_A * 46f, 1.5f, 8f, color);
		if (P_2)
		{
			DrawCircle(vector2, 7f + 2f * Mathf.Sin(field2937_A * 18f), new Color(1f, 0.75f, 0.3f, 0.45f));
		}
	}

	private void Method2636_a(Vector2 P_0, bool P_1, bool P_2)
	{
		Vector2 field2610_a = HdmiGame.field2610_a;
		float num = Mathf.Max(250f, HdmiGame.GripLen + 70f);
		Vector2 vector = P_0 + field2610_a * num;
		DrawLine(P_0 + new Vector2(4f, 7f), vector + new Vector2(4f, 7f), field2943_B, 9f, antialiased: true);
		DrawLine(P_0, vector, field2938_A, 11f, antialiased: true);
		DrawLine(P_0, vector, P_1 ? new Color("#F1F4F7") : new Color("#C3CAD2"), 6f, antialiased: true);
		DrawCircle(vector, 30f, field2938_A);
		DrawCircle(vector, 26f, new Color("#8E97A3"));
		DrawArc(vector, 18f, 0f, (float)Math.PI * 2f, 24, new Color("#D9DEE4"), 7f, antialiased: true);
		DrawCircle(vector, 8f, new Color("#22262C"));
		if (P_2)
		{
			DrawCircle(P_0, 6f, new Color("#F1F4F7"));
		}
	}

	private void Method2637_A(Vector2 P_0, bool P_1, string P_2)
	{
		float num = Type1419_p.FingerSize * 0.5f;
		if (P_1)
		{
			DrawArc(P_0, num, 0f, (float)Math.PI * 2f, 32, new Color(Type1419_p.field13945_F, 0.8f), 5f, antialiased: true);
			return;
		}
		float num2 = 1f + 0.06f * Mathf.Sin(field2937_A * 5f);
		DrawArc(P_0, num * num2, 0f, (float)Math.PI * 2f, 32, field2938_A, 9f, antialiased: true);
		DrawArc(P_0, num * num2, 0f, (float)Math.PI * 2f, 32, Type1419_p.field13943_E, 5f, antialiased: true);
		Method2628_A(P_0 + new Vector2(0f, num + 30f), P_2, 22, Type1419_p.field13943_E);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(11)
		{
			new MethodInfo(Type357_A.field2944_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type357_A.field2945_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "at", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "fs", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "c", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type357_A.field2946_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type357_A.field2947_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "g", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(Type357_A.field2948_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "g", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(Type357_A.field2949_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "g", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2, "c", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type357_A.field2950_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "g", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(Type357_A.field2951_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "a", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2, "b", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "halfA", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "halfB", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "c", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type357_A.field2952_E, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "tip", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "down", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "melting", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type357_A.field2953_e, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "tip", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "on", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "melting", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type357_A.field2954_F, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "at", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "held", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "name", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type357_A.field2944_A && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type357_A.field2945_a && P_1.Count == 4)
		{
			Method2628_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]), VariantUtils.ConvertTo<int>(in P_1[2]), VariantUtils.ConvertTo<Color>(in P_1[3]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type357_A.field2946_B && P_1.Count == 0)
		{
			_Draw();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type357_A.field2947_b && P_1.Count == 1)
		{
			Method2630_A(VariantUtils.ConvertTo<HdmiGame>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type357_A.field2948_C && P_1.Count == 1)
		{
			Method2631_a(VariantUtils.ConvertTo<HdmiGame>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type357_A.field2949_c && P_1.Count == 3)
		{
			Method2632_A(VariantUtils.ConvertTo<HdmiGame>(in P_1[0]), VariantUtils.ConvertTo<int>(in P_1[1]), VariantUtils.ConvertTo<Vector2>(in P_1[2]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type357_A.field2950_D && P_1.Count == 1)
		{
			Method2633_B(VariantUtils.ConvertTo<HdmiGame>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type357_A.field2951_d && P_1.Count == 5)
		{
			Method2634_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<Vector2>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]), VariantUtils.ConvertTo<float>(in P_1[3]), VariantUtils.ConvertTo<Color>(in P_1[4]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type357_A.field2952_E && P_1.Count == 3)
		{
			Method2635_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1]), VariantUtils.ConvertTo<bool>(in P_1[2]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type357_A.field2953_e && P_1.Count == 3)
		{
			Method2636_a(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1]), VariantUtils.ConvertTo<bool>(in P_1[2]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type357_A.field2954_F && P_1.Count == 3)
		{
			Method2637_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1]), VariantUtils.ConvertTo<string>(in P_1[2]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type357_A.field2944_A)
		{
			return true;
		}
		if (method == Type357_A.field2945_a)
		{
			return true;
		}
		if (method == Type357_A.field2946_B)
		{
			return true;
		}
		if (method == Type357_A.field2947_b)
		{
			return true;
		}
		if (method == Type357_A.field2948_C)
		{
			return true;
		}
		if (method == Type357_A.field2949_c)
		{
			return true;
		}
		if (method == Type357_A.field2950_D)
		{
			return true;
		}
		if (method == Type357_A.field2951_d)
		{
			return true;
		}
		if (method == Type357_A.field2952_E)
		{
			return true;
		}
		if (method == Type357_A.field2953_e)
		{
			return true;
		}
		if (method == Type357_A.field2954_F)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type358_a.field2955_A)
		{
			field2936_A = VariantUtils.ConvertTo<HdmiGame>(in value);
			return true;
		}
		if (name == Type358_a.field2956_a)
		{
			field2937_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type358_a.field2957_B)
		{
			field2940_a = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type358_a.field2958_b)
		{
			field2942_A = VariantUtils.ConvertTo<float[]>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type358_a.field2955_A)
		{
			value = VariantUtils.CreateFrom(in field2936_A);
			return true;
		}
		if (name == Type358_a.field2956_a)
		{
			value = VariantUtils.CreateFrom(in field2937_A);
			return true;
		}
		if (name == Type358_a.field2957_B)
		{
			value = VariantUtils.CreateFrom(in field2940_a);
			return true;
		}
		if (name == Type358_a.field2958_b)
		{
			value = VariantUtils.CreateFrom(in field2942_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type358_a.field2955_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type358_a.field2956_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type358_a.field2957_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.PackedFloat32Array, Type358_a.field2958_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type358_a.field2955_A, Variant.From(in field2936_A));
		P_0.AddProperty(Type358_a.field2956_a, Variant.From(in field2937_A));
		P_0.AddProperty(Type358_a.field2957_B, Variant.From(in field2940_a));
		P_0.AddProperty(Type358_a.field2958_b, Variant.From(in field2942_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type358_a.field2955_A, out var value))
		{
			field2936_A = value.As<HdmiGame>();
		}
		if (P_0.TryGetProperty(Type358_a.field2956_a, out var value2))
		{
			field2937_A = value2.As<float>();
		}
		if (P_0.TryGetProperty(Type358_a.field2957_B, out var value3))
		{
			field2940_a = value3.As<float>();
		}
		if (P_0.TryGetProperty(Type358_a.field2958_b, out var value4))
		{
			field2942_A = value4.As<float[]>();
		}
	}
}
