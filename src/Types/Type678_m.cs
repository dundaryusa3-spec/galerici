using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_A;
using Recovered_B;
using Recovered_c;
using Recovered_g;

namespace Recovered_a;

public class Type678_m : Control
{
	public class Type679_A : MethodName
	{
		public static readonly StringName field6280_A = "_Process";

		public static readonly StringName field6281_a = "Line";

		public static readonly StringName field6282_B = "Words";

		public static readonly StringName field6283_b = "Dot";

		public static readonly StringName field6284_C = "Arrow";

		public static readonly StringName field6285_c = "_Draw";

		public static readonly StringName field6286_D = "DrawCut";

		public static readonly StringName field6287_d = "DrawStrip";

		public static readonly StringName field6288_E = "PowerArc";

		public static readonly StringName field6289_e = "DrawCard";
	}

	public class Type680_a : PropertyName
	{
		public static readonly StringName field6290_A = "LastArrow";

		public static readonly StringName field6291_a = "LastCard";

		public static readonly StringName field6292_B = "LastArc";

		public static readonly StringName field6293_b = "_game";

		public static readonly StringName field6294_C = "_t";

		public static readonly StringName field6295_c = "_card";

		public static readonly StringName field6296_D = "_row";
	}

	public class Type681_B : SignalName
	{
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct Type682_b
	{
		public Font field6297_A;
	}

	private StripGame field6272_A;

	private float field6273_A;

	private static readonly Color field6274_A = new Color(0.07f, 0.08f, 0.11f, 0.9f);

	private StyleBoxFlat field6275_A;

	private StyleBoxFlat field6276_a;

	[CompilerGenerated]
	private Rect2 field6277_A;

	[CompilerGenerated]
	private Rect2 field6278_a;

	[CompilerGenerated]
	private Rect2 field6279_B;

	public Rect2 LastArrow
	{
		[CompilerGenerated]
		get
		{
			return field6277_A;
		}
		[CompilerGenerated]
		private set
		{
			field6277_A = value;
		}
	}

	public Rect2 LastCard
	{
		[CompilerGenerated]
		get
		{
			return field6278_a;
		}
		[CompilerGenerated]
		private set
		{
			field6278_a = value;
		}
	}

	public Rect2 LastArc
	{
		[CompilerGenerated]
		get
		{
			return field6279_B;
		}
		[CompilerGenerated]
		private set
		{
			field6279_B = value;
		}
	}

	public Type678_m()
		: this(null)
	{
	}

	public Type678_m(StripGame P_0)
	{
		field6272_A = P_0;
		base.Name = "StripOverlay";
		base.MouseFilter = MouseFilterEnum.Ignore;
		SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect, LayoutPresetMode.Minsize);
	}

	public override void _Process(double P_0)
	{
		field6273_A += (float)P_0;
		QueueRedraw();
	}

	private void Method5130_A(Vector2 P_0, Vector2 P_1, Color P_2, float P_3, float P_4 = 1f)
	{
		DrawLine(P_0, P_1, new Color(field6274_A, field6274_A.A * P_4), P_3 + 5f, antialiased: true);
		DrawLine(P_0, P_1, new Color(P_2, P_2.A * P_4), P_3, antialiased: true);
	}

	private void Method5131_A(string P_0, Vector2 P_1, int P_2, Color P_3, float P_4 = 1f)
	{
		Font fontHeavy = Type1419_p.FontHeavy;
		Vector2 stringSize = fontHeavy.GetStringSize(P_0, HorizontalAlignment.Left, -1f, P_2, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal);
		Vector2 pos = new Vector2(P_1.X - stringSize.X * 0.5f, P_1.Y + (fontHeavy.GetAscent(P_2) - fontHeavy.GetDescent(P_2)) * 0.5f);
		DrawStringOutline(fontHeavy, pos, P_0, HorizontalAlignment.Left, -1f, P_2, 9, new Color(field6274_A, field6274_A.A * P_4), TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
		DrawString(fontHeavy, pos, P_0, HorizontalAlignment.Left, -1f, P_2, new Color(P_3, P_3.A * P_4), TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
	}

	private void Method5132_A(Vector2 P_0, float P_1, Color P_2, float P_3 = 1f)
	{
		DrawCircle(P_0, P_1 + 4f, new Color(field6274_A, field6274_A.A * P_3));
		DrawCircle(P_0, P_1, new Color(P_2, P_2.A * P_3));
	}

	private void Method5133_a(Vector2 P_0, Vector2 P_1, Color P_2, float P_3, float P_4 = 9f)
	{
		Vector2 vector = P_1 - P_0;
		if (!(vector.Length() < 12f))
		{
			Vector2 vector2 = vector.Normalized();
			Vector2 vector3 = new Vector2(0f - vector2.Y, vector2.X);
			Method5130_A(P_0, P_1 - vector2 * 18f, P_2, P_4, P_3);
			DrawColoredPolygon(new Vector2[3]
			{
				P_1 + vector2 * 6f,
				P_1 - vector2 * 26f + vector3 * 22f,
				P_1 - vector2 * 26f - vector3 * 22f
			}, new Color(field6274_A, field6274_A.A * P_3));
			DrawColoredPolygon(new Vector2[3]
			{
				P_1,
				P_1 - vector2 * 21f + vector3 * 15f,
				P_1 - vector2 * 21f - vector3 * 15f
			}, new Color(P_2, P_2.A * P_3));
		}
	}

	public override void _Draw()
	{
		Rect2 rect = (LastArc = default(Rect2));
		Rect2 lastArrow = (LastCard = rect);
		LastArrow = lastArrow;
		StripGame stripGame = field6272_A;
		if (stripGame != null && GodotObject.IsInstanceValid(stripGame) && stripGame.Ctx != null && stripGame.JigReady)
		{
			StripGame.Type669_D field5978_A = StripGame.field5978_A;
			long num = ((field5978_A != null) ? GC.GetAllocatedBytesForCurrentThread() : 0);
			long num2 = ((field5978_A != null) ? Stopwatch.GetTimestamp() : 0);
			if (stripGame.State == StripGame.Stage.Cut)
			{
				Method5135_A(stripGame);
			}
			else if (stripGame.State == StripGame.Stage.Strip)
			{
				Method5136_a(stripGame);
			}
			field5978_A?.Method5088_A(Stopwatch.GetTimestamp() - num2, GC.GetAllocatedBytesForCurrentThread() - num);
		}
	}

	private void Method5135_A(StripGame P_0)
	{
		Type73_F ctx = P_0.Ctx;
		Vector2 vector = ctx.Method638_B(P_0.CableOutWorld);
		Vector2 vector2 = ctx.Method638_B(P_0.CableEndWorld);
		Vector2 vector3 = (((vector2 - vector).LengthSquared() > 1f) ? (vector2 - vector).Normalized() : Vector2.Right);
		Vector2 vector4 = new Vector2(vector3.Y, 0f - vector3.X);
		if (vector4.Y > 0f)
		{
			vector4 = -vector4;
		}
		float num = 0.008f * ctx.Method640_C(P_0.CutLineWorld);
		float num2 = 0.5f + 0.5f * Mathf.Sin(field6273_A * 5.2f);
		if (P_0.Busy && P_0.Last == StripGame.Outcome.CutDone)
		{
			return;
		}
		if (P_0.DamageMm > 0.5f)
		{
			Vector2 vector5 = ctx.Method638_B(P_0.DamageStartWorld) - vector4 * (num + 16f);
			Vector2 vector6 = vector2 - vector4 * (num + 16f);
			Method5130_A(vector5, vector6, Type1419_p.field13947_G, 5f);
			Method5130_A(vector5, vector5 + vector4 * 10f, Type1419_p.field13947_G, 5f);
			Method5130_A(vector6, vector6 + vector4 * 10f, Type1419_p.field13947_G, 5f);
			Method5131_A(Type870_c.Method6855_b("GOSONG"), (vector5 + vector6) * 0.5f - vector4 * 22f, 22, Type1419_p.field13947_G);
		}
		Vector2 cutLineScreen = P_0.CutLineScreen;
		float num3 = num + 30f;
		for (float num4 = 0f - num3; num4 < num3; num4 += 15f)
		{
			Method5130_A(cutLineScreen + vector4 * num4, cutLineScreen + vector4 * Mathf.Min(num4 + 9f, num3), Type1419_p.field13943_E, 5f);
		}
		Method5131_A(Type870_c.Method6855_b("POTONG DI SINI"), cutLineScreen + vector4 * (num3 + 22f), 24, Type1419_p.field13943_E);
		Vector2 pliersScreen = P_0.PliersScreen;
		float s = (ctx.Method638_B(P_0.PliersWorld) - cutLineScreen).Dot(vector3) / Mathf.Max(1f, ctx.Method640_C(P_0.CutLineWorld));
		bool flag = P_0.DamageMm > 0.5f && (pliersScreen - ctx.Method638_B(P_0.DamageStartWorld)).Dot(vector3) > 2f;
		Color color = (flag ? Type1419_p.field13947_G : ((Mathf.Abs(s) <= P_0.CutTolerance) ? Type1419_p.field13945_F : Type1419_p.field13956_k));
		if (!P_0.Busy)
		{
			Method5130_A(pliersScreen - vector4 * (num + 12f), pliersScreen + vector4 * (num + 12f), color, P_0.Holding ? 7f : 4f, P_0.Holding ? 1f : 0.75f);
			if (P_0.Holding)
			{
				string text = Type1076_Y.Method10137_a(flag ? Type870_c.Method6855_b("Masih gosong") : ((Mathf.Abs(s) <= P_0.CutTolerance) ? Type870_c.Method6855_b("Lepas tombol: PAS") : Type870_c.Method6855_b("Lepas tombol untuk memotong")));
				float x = Type1419_p.FontHeavy.GetStringSize(text, HorizontalAlignment.Left, -1f, 24, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal).X;
				Method5131_A(text, pliersScreen + vector4 * (num + 18f) - vector3 * (x * 0.5f + 48f), 24, color);
			}
		}
		if (P_0.Holding || P_0.Busy)
		{
			return;
		}
		float num5 = ((!P_0.CutTried || P_0.Guide != null) ? 1f : 0.45f);
		Vector2 vector7 = (P_0.Snap ? cutLineScreen : (StripGame.Method5066_B(P_0) + P_0.Lift));
		float num6 = Mathf.PosMod(field6273_A * 0.55f, 1f);
		Vector2 vector8 = vector7.Lerp(cutLineScreen, Type1078_Z.Method10155_B(Mathf.Clamp(num6 / 0.7f, 0f, 1f)));
		if (num6 > 0.7f)
		{
			DrawArc(cutLineScreen, 16f + 46f * (num6 - 0.7f) / 0.3f, 0f, (float)Math.PI * 2f, 32, new Color(Type1419_p.field13943_E, num5 * (1f - (num6 - 0.7f) / 0.3f)), 4f, antialiased: true);
		}
		Method5132_A(vector8, 11f + ((num6 < 0.7f) ? (2f * num2) : 0f), Type1419_p.field13943_E, num5);
		if (num5 >= 1f)
		{
			Type683_o guide = P_0.Guide;
			if (guide == null || guide.At == Type683_o.Step.Done)
			{
				Method5131_A(Type1076_Y.Method10137_a(P_0.Snap ? Type870_c.Method6855_b("Tahan, lalu lepas") : Type870_c.Method6855_b("Tahan, geser ke garis, lepas")), cutLineScreen + vector4 * (num3 + 54f), 24, Type1419_p.field13943_E);
			}
		}
	}

	private void Method5136_a(StripGame P_0)
	{
		Type73_F ctx = P_0.Ctx;
		float num = 0.5f + 0.5f * Mathf.Sin(field6273_A * 5.2f);
		int wireIndex = P_0.WireIndex;
		for (int i = 0; i < P_0.WireCount; i++)
		{
			StripGame.Type666_b type666_b = P_0.Wires[i];
			Vector2 vector = P_0.Method4983_b(i);
			Vector2 vector2 = new Vector2(vector.Y, 0f - vector.X);
			if (vector2.Y > 0f)
			{
				vector2 = -vector2;
			}
			Vector2 vector3 = ctx.Method638_B(P_0.Method4980_a(i));
			float num2 = P_0.Method4984_C(i);
			if (type666_b.field6003_A)
			{
				Type1472_V.Method14352_A(this, Type1472_V.Kind.Check, new Rect2(vector3 + vector * 12f - new Vector2(0f, 13f), new Vector2(26f, 26f)), type666_b.field6004_a ? Type1419_p.field13950_h : Type1419_p.field13945_F);
				continue;
			}
			float num3 = ((i == wireIndex) ? 1f : 0.45f);
			if (P_0.Mixed && !type666_b.field6005_B)
			{
				for (int j = 2; j <= 26; j += 2)
				{
					Vector2 vector4 = vector3 - vector * ((float)j * 0.0025714287f * num2);
					float num4 = ((j % 10 == 0) ? 11f : 6f);
					DrawLine(vector4 - vector2 * num4, vector4 + vector2 * num4, new Color(field6274_A, 0.85f * num3), 4f, antialiased: true);
					DrawLine(vector4 - vector2 * num4, vector4 + vector2 * num4, new Color(Type1419_p.field13956_k, num3), 2f, antialiased: true);
				}
			}
			else
			{
				Vector2 vector5 = ctx.Method638_B(P_0.Method4981_B(i));
				Method5130_A(vector5 - vector2 * 15f, vector5 + vector2 * 15f, Type1419_p.field13943_E, 5f, num3);
			}
		}
		if (P_0.Mixed)
		{
			Method5140_B(P_0);
		}
		StripGame.Type666_b current = P_0.Current;
		if (current == null || current.field6003_A)
		{
			Method5139_A(P_0, ctx.Method638_B(P_0.Method4980_a(Mathf.Max(0, wireIndex))));
			return;
		}
		Vector2 vector6 = P_0.Method4983_b(wireIndex);
		Vector2 vector7 = new Vector2(vector6.Y, 0f - vector6.X);
		if (vector7.Y > 0f)
		{
			vector7 = -vector7;
		}
		Vector2 vector8 = P_0.PliersScreen;
		if (P_0.Pulling)
		{
			vector8 = ctx.Method638_B(P_0.Method4982_A(wireIndex, P_0.BiteMm));
		}
		bool flag = P_0.Snap || current.field6005_B;
		bool flag2 = Mathf.Abs(P_0.BiteMm - current.field5999_A) <= P_0.ToleranceMm;
		Color color = ((!P_0.Mixed && flag2) ? Type1419_p.field13945_F : Type1419_p.field13956_k);
		if (!P_0.Busy || P_0.Holding)
		{
			float num5 = (P_0.Holding ? 7f : 4f);
			Method5130_A(vector8 - vector7 * 20f, vector8 + vector7 * 20f, color, num5);
			Method5130_A(vector8 - vector7 * 20f, vector8 - vector7 * 20f + vector6 * 9f, color, num5);
			Method5130_A(vector8 + vector7 * 20f, vector8 + vector7 * 20f + vector6 * 9f, color, num5);
			float num6 = ((P_0.WireCount > 1 && wireIndex == P_0.WireCount - 1) ? (-1f) : 1f);
			float num7 = ((num6 < 0f) ? 150f : 76f);
			Method5131_A(Type870_c.Method6859_A("{0} mm", Mathf.RoundToInt(P_0.BiteMm)), vector8 + vector7 * (num6 * 38f) - vector6 * num7, 30, color);
			if (!P_0.Mixed)
			{
				Method5131_A(Type870_c.Method6859_A("tanda {0} mm", Mathf.RoundToInt(current.field5999_A)), vector8 + vector7 * (num6 * 69f) - vector6 * num7, Type976_p.IsMobile ? 24 : 20, Type1419_p.field13943_E);
			}
		}
		Method5139_A(P_0, vector8);
		float num8 = Mathf.Clamp(P_0.Tug / 0.006f, 0f, 1f);
		if (num8 > 0.05f && P_0.Pulling)
		{
			float num9 = 0.0033f * P_0.Method4984_C(wireIndex) + 5f;
			for (int k = 0; k < 3; k++)
			{
				Vector2 vector9 = vector8 - vector6 * (13f + 12f * (float)k + 2f * Mathf.Sin(field6273_A * 38f + (float)k * 2.1f));
				Vector2 vector10 = vector7 * (4f + 5f * num8);
				Vector2 vector11 = vector6 * (2f + 3f * num8);
				Method5130_A(vector9 + vector7 * num9, vector9 + vector7 * num9 + vector10 - vector11, Type1419_p.field13956_k, 3f, num8);
				Method5130_A(vector9 - vector7 * num9, vector9 - vector7 * num9 - vector10 - vector11, Type1419_p.field13956_k, 3f, num8);
			}
		}
		if (P_0.Busy)
		{
			return;
		}
		if (P_0.Pulling)
		{
			if (P_0.FullPullStrips)
			{
				Vector2 vector12 = vector8 + vector7 * 16f + vector6 * 14f;
				Vector2 vector13 = vector12 + vector6 * 96f;
				Method5133_a(vector12, vector13, Type1419_p.field13943_E, 1f);
				LastArrow = new Rect2(vector12, Vector2.Zero).Expand(vector13).Grow(22f);
				Method5132_A(vector12.Lerp(vector13, Mathf.Clamp(P_0.PullTravel / 110f, 0f, 1f)), 10f, Type1419_p.field13956_k);
				string text = Type870_c.Method6855_b("sampai sini");
				Method5131_A(text, vector13 + vector6 * (Type1419_p.FontHeavy.GetStringSize(text, HorizontalAlignment.Left, -1f, 24, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal).X * 0.5f + 26f), 24, Type1419_p.field13943_E);
			}
			return;
		}
		bool flag3 = false;
		for (int l = 0; l < P_0.WireCount; l++)
		{
			flag3 |= P_0.Wires[l].field6003_A;
		}
		float num10 = ((!flag3 || P_0.Guide != null || current.field6006_a > 0) ? 1f : 0.45f);
		Vector2 vector14 = ((flag || (!P_0.Holding && !P_0.Mixed)) ? ctx.Method638_B(P_0.Method4981_B(wireIndex)) : vector8) + vector7 * 16f + vector6 * 14f;
		Vector2 vector15 = vector14 + vector6 * 96f;
		Method5133_a(vector14, vector15, Type1419_p.field13943_E, num10);
		LastArrow = new Rect2(vector14, Vector2.Zero).Expand(vector15).Grow(22f);
		float num11 = Mathf.PosMod(field6273_A * 0.9f, 1f);
		float num12 = ((num11 < 0.55f) ? 0f : Mathf.Clamp((num11 - 0.55f) / 0.16f, 0f, 1f));
		float num13 = ((num11 > 0.86f) ? (1f - (num11 - 0.86f) / 0.14f) : 1f);
		Vector2 vector16 = vector14.Lerp(vector15, num12 * num12);
		if (num12 > 0f)
		{
			Vector2 vector17 = vector14.Lerp(vector15, Mathf.Max(0f, num12 * num12 - 0.55f));
			Method5130_A(vector17, vector16, Type1419_p.field13956_k, 7f, num10 * num13);
			Method5130_A(vector17 + vector7 * 15f, vector16 + vector7 * 15f - vector6 * 22f, Type1419_p.field13956_k, 3f, num10 * num13 * 0.8f);
			Method5130_A(vector17 - vector7 * 15f, vector16 - vector7 * 15f - vector6 * 22f, Type1419_p.field13956_k, 3f, num10 * num13 * 0.8f);
		}
		Method5132_A(vector16, 10f + ((num12 <= 0f) ? (2f * num) : 0f), Type1419_p.field13943_E, num10 * num13);
		if (!(num10 < 1f))
		{
			string text2 = Type870_c.Method6855_b("Sentak ke kanan");
			string text3 = (P_0.FullPullStrips ? Type870_c.Method6855_b("atau tarik pelan sampai sini") : Type870_c.Method6855_b("pendek dan cepat!"));
			float num14 = Mathf.Max(Type1419_p.FontHeavy.GetStringSize(text2, HorizontalAlignment.Left, -1f, 24, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal).X, Type1419_p.FontHeavy.GetStringSize(text3, HorizontalAlignment.Left, -1f, 22, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal).X) * 0.5f;
			Method5131_A(text2, vector15 + vector6 * (num14 + 26f), 24, Type1419_p.field13943_E);
			Method5131_A(text3, vector15 + vector6 * (num14 + 26f) - vector7 * 29f, 22, Type1419_p.field13956_k);
		}
	}

	private void Method5139_A(StripGame P_0, Vector2 P_1)
	{
		bool holding = P_0.Holding;
		if (holding || !(P_0.ArcTime <= 0f) || P_0.ArcNamed)
		{
			float num = ((P_0.MaxFlickSpeed > 0f) ? P_0.MaxFlickSpeed : (P_0.MinFlickSpeed * 2.5f)) * 1.25f;
			float num2 = Mathf.Sqrt(P_0.NeedSpeed / num);
			float num3 = ((P_0.TearSpeed > 0f) ? Mathf.Sqrt(P_0.TearSpeed / num) : 1f);
			float num4 = Mathf.Sqrt(Mathf.Clamp(P_0.ArcSpeed / num, 0f, 1f));
			float num5 = ((holding || P_0.ArcNamed) ? 1f : Mathf.Clamp(P_0.ArcTime / 0.35f, 0f, 1f));
			Vector2 vector = new Vector2(P_1.X, Mathf.Min(P_1.Y, P_0.Ctx.Method638_B(P_0.Method4980_a(0)).Y) - 96f);
			float num6 = Mathf.Max(Type976_p.SafeTop, P_0.Guide?.CardBottom ?? 0f) + 6f;
			if (vector.Y - 44f - 9f < num6)
			{
				vector = new Vector2(vector.X + 76f, num6 + 44f + 9f);
			}
			LastArc = new Rect2(vector.X - 44f - 9f, vector.Y - 44f - 9f, 106f, 62f);
			DrawArc(vector, 44f, 3.3929203f, 6.031858f, 32, new Color(field6274_A, field6274_A.A * num5), 17f, antialiased: true);
			DrawArc(vector, 44f, 3.3929203f, Method5150_A(num2), 12, new Color(new Color("#8D97A8"), num5), 9f, antialiased: true);
			DrawArc(vector, 44f, Method5150_A(num2), Method5150_A(num3), 20, new Color(Type1419_p.field13945_F, num5), 9f, antialiased: true);
			if (num3 < 1f)
			{
				DrawArc(vector, 44f, Method5150_A(num3), 6.031858f, 12, new Color(Type1419_p.field13947_G, num5), 9f, antialiased: true);
			}
			if (P_0.Pulling)
			{
				float num7 = Mathf.Sqrt(Mathf.Clamp(P_0.PeakSpeed / num, 0f, 1f));
				Vector2 vector2 = new Vector2(Mathf.Cos(Method5150_A(num7)), Mathf.Sin(Method5150_A(num7)));
				DrawLine(vector + vector2 * 35f, vector + vector2 * 53f, Type1419_p.field13956_k, 3f, antialiased: true);
			}
			Vector2 vector3 = new Vector2(Mathf.Cos(Method5150_A(num4)), Mathf.Sin(Method5150_A(num4)));
			Vector2 vector4 = vector + vector3 * 44f;
			Color color = ((num4 < num2) ? Type1419_p.field13956_k : ((num4 > num3) ? Type1419_p.field13947_G : Type1419_p.field13945_F));
			Method5130_A(vector + vector3 * 27f, vector4, color, 3f, num5);
			Method5132_A(vector4, 8f, color, num5);
			Method5131_A(Type870_c.Method6855_b("TENAGA"), vector + new Vector2(0f, -4f), Type976_p.IsMobile ? 20 : 17, Type1419_p.field13956_k, num5);
		}
	}

	private void Method5140_B(StripGame P_0)
	{
		Type682_b type682_b = default(Type682_b);
		type682_b.field6297_A = Type1419_p.FontBold;
		float num = 0f;
		foreach (StripGame.Type666_b wire in P_0.Wires)
		{
			num = Mathf.Max(num, type682_b.field6297_A.GetStringSize(Type870_c.Method6855_b(wire.field5997_A), HorizontalAlignment.Left, -1f, 24, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal).X);
		}
		float num2 = 58f + num + 22f + type682_b.field6297_A.GetStringSize("00 mm", HorizontalAlignment.Left, -1f, 24, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal).X + 30f;
		float num3 = 58f + 38f * (float)P_0.WireCount;
		Vector2 vector = P_0.Ctx.Method638_B(P_0.Method4979_A(0));
		Vector2 vector2 = new Vector2(vector.X - num2 - 40f, vector.Y - num3 - 70f);
		vector2 = new Vector2(Mathf.Clamp(vector2.X, Mathf.Max(Type976_p.SafeSide, P_0.Ctx.Hud.NoteRight) + 10f, base.Size.X - num2 - 8f), Mathf.Clamp(vector2.Y, Mathf.Max(P_0.Ctx.Hud.TopSlotBottom, Type976_p.SafeTop) + 8f, base.Size.Y - num3 - 8f));
		DrawStyleBox(rect: LastCard = new Rect2(vector2, new Vector2(num2, num3)), styleBox: field6275_A ?? (field6275_A = Type1419_p.Method14062_A(Type1419_p.field13935_A, 12, 2, Type1419_p.field13938_b, 8)));
		DrawString(Type1419_p.FontHeavy, new Vector2(vector2.X + 14f, Method5151_A(vector2.Y + 14f + 12f, 22, ref type682_b)), Type870_c.Method6855_b("PANJANG KUPAS"), HorizontalAlignment.Left, -1f, 22, Type1419_p.field13939_C, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
		for (int i = 0; i < P_0.WireCount; i++)
		{
			StripGame.Type666_b type666_b = P_0.Wires[i];
			Rect2 rect2 = new Rect2(vector2.X + 8f, vector2.Y + 14f + 30f + 38f * (float)i, num2 - 16f, 34f);
			if (i == P_0.WireIndex && !type666_b.field6003_A)
			{
				DrawStyleBox(field6276_a ?? (field6276_a = Type1419_p.Method14062_A(Type1419_p.field13943_E, 8, 2, Type1419_p.field13944_e)), rect2);
			}
			float num4 = rect2.GetCenter().Y - 1f;
			DrawCircle(new Vector2(rect2.Position.X + 18f, num4), 10f, Type1419_p.field13939_C);
			DrawCircle(new Vector2(rect2.Position.X + 18f, num4), 8f, type666_b.field5998_A);
			DrawString(type682_b.field6297_A, new Vector2(rect2.Position.X + 36f, Method5151_A(num4, 24, ref type682_b)), Type870_c.Method6855_b(type666_b.field5997_A), HorizontalAlignment.Left, -1f, 24, Type1419_p.field13939_C, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
			string text = Type870_c.Method6859_A("{0} mm", Mathf.RoundToInt(type666_b.field5999_A));
			float x = type682_b.field6297_A.GetStringSize(text, HorizontalAlignment.Left, -1f, 24, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal).X;
			float num5 = rect2.End.X - (type666_b.field6003_A ? 36f : 10f);
			DrawString(type682_b.field6297_A, new Vector2(num5 - x, Method5151_A(num4, 24, ref type682_b)), text, HorizontalAlignment.Left, -1f, 24, Type1419_p.field13939_C, TextServer.JustificationFlag.Kashida | TextServer.JustificationFlag.WordBound, TextServer.Direction.Auto, TextServer.Orientation.Horizontal, 0f);
			if (type666_b.field6003_A)
			{
				Type1472_V.Method14352_A(this, Type1472_V.Kind.Check, new Rect2(rect2.End.X - 30f, num4 - 12f, 24f, 24f), type666_b.field6004_a ? Type1419_p.field13950_h : Type1419_p.field13946_f);
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(10)
		{
			new MethodInfo(Type679_A.field6280_A, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type679_A.field6281_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "a", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2, "b", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "col", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "width", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "alpha", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type679_A.field6282_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "text", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2, "centre", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "size", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "col", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "alpha", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type679_A.field6283_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "at", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "r", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "col", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "alpha", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type679_A.field6284_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "from", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2, "to", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "col", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "alpha", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "width", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type679_A.field6285_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type679_A.field6286_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "g", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(Type679_A.field6287_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "g", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(Type679_A.field6288_E, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "g", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false),
				new PropertyInfo(Variant.Type.Vector2, "at", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type679_A.field6289_e, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "g", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type679_A.field6280_A && P_1.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type679_A.field6281_a && P_1.Count == 5)
		{
			Method5130_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<Vector2>(in P_1[1]), VariantUtils.ConvertTo<Color>(in P_1[2]), VariantUtils.ConvertTo<float>(in P_1[3]), VariantUtils.ConvertTo<float>(in P_1[4]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type679_A.field6282_B && P_1.Count == 5)
		{
			Method5131_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<Vector2>(in P_1[1]), VariantUtils.ConvertTo<int>(in P_1[2]), VariantUtils.ConvertTo<Color>(in P_1[3]), VariantUtils.ConvertTo<float>(in P_1[4]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type679_A.field6283_b && P_1.Count == 4)
		{
			Method5132_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<Color>(in P_1[2]), VariantUtils.ConvertTo<float>(in P_1[3]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type679_A.field6284_C && P_1.Count == 5)
		{
			Method5133_a(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<Vector2>(in P_1[1]), VariantUtils.ConvertTo<Color>(in P_1[2]), VariantUtils.ConvertTo<float>(in P_1[3]), VariantUtils.ConvertTo<float>(in P_1[4]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type679_A.field6285_c && P_1.Count == 0)
		{
			_Draw();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type679_A.field6286_D && P_1.Count == 1)
		{
			Method5135_A(VariantUtils.ConvertTo<StripGame>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type679_A.field6287_d && P_1.Count == 1)
		{
			Method5136_a(VariantUtils.ConvertTo<StripGame>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type679_A.field6288_E && P_1.Count == 2)
		{
			Method5139_A(VariantUtils.ConvertTo<StripGame>(in P_1[0]), VariantUtils.ConvertTo<Vector2>(in P_1[1]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type679_A.field6289_e && P_1.Count == 1)
		{
			Method5140_B(VariantUtils.ConvertTo<StripGame>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type679_A.field6280_A)
		{
			return true;
		}
		if (method == Type679_A.field6281_a)
		{
			return true;
		}
		if (method == Type679_A.field6282_B)
		{
			return true;
		}
		if (method == Type679_A.field6283_b)
		{
			return true;
		}
		if (method == Type679_A.field6284_C)
		{
			return true;
		}
		if (method == Type679_A.field6285_c)
		{
			return true;
		}
		if (method == Type679_A.field6286_D)
		{
			return true;
		}
		if (method == Type679_A.field6287_d)
		{
			return true;
		}
		if (method == Type679_A.field6288_E)
		{
			return true;
		}
		if (method == Type679_A.field6289_e)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type680_a.field6290_A)
		{
			LastArrow = VariantUtils.ConvertTo<Rect2>(in value);
			return true;
		}
		if (name == Type680_a.field6291_a)
		{
			LastCard = VariantUtils.ConvertTo<Rect2>(in value);
			return true;
		}
		if (name == Type680_a.field6292_B)
		{
			LastArc = VariantUtils.ConvertTo<Rect2>(in value);
			return true;
		}
		if (name == Type680_a.field6293_b)
		{
			field6272_A = VariantUtils.ConvertTo<StripGame>(in value);
			return true;
		}
		if (name == Type680_a.field6294_C)
		{
			field6273_A = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type680_a.field6295_c)
		{
			field6275_A = VariantUtils.ConvertTo<StyleBoxFlat>(in value);
			return true;
		}
		if (name == Type680_a.field6296_D)
		{
			field6276_a = VariantUtils.ConvertTo<StyleBoxFlat>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		Rect2 from;
		if (name == Type680_a.field6290_A)
		{
			from = LastArrow;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type680_a.field6291_a)
		{
			from = LastCard;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type680_a.field6292_B)
		{
			from = LastArc;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type680_a.field6293_b)
		{
			value = VariantUtils.CreateFrom(in field6272_A);
			return true;
		}
		if (name == Type680_a.field6294_C)
		{
			value = VariantUtils.CreateFrom(in field6273_A);
			return true;
		}
		if (name == Type680_a.field6295_c)
		{
			value = VariantUtils.CreateFrom(in field6275_A);
			return true;
		}
		if (name == Type680_a.field6296_D)
		{
			value = VariantUtils.CreateFrom(in field6276_a);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type680_a.field6293_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type680_a.field6294_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type680_a.field6295_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type680_a.field6296_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Rect2, Type680_a.field6290_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Rect2, Type680_a.field6291_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Rect2, Type680_a.field6292_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type680_a.field6290_A, Variant.From<Rect2>(LastArrow));
		P_0.AddProperty(Type680_a.field6291_a, Variant.From<Rect2>(LastCard));
		P_0.AddProperty(Type680_a.field6292_B, Variant.From<Rect2>(LastArc));
		P_0.AddProperty(Type680_a.field6293_b, Variant.From(in field6272_A));
		P_0.AddProperty(Type680_a.field6294_C, Variant.From(in field6273_A));
		P_0.AddProperty(Type680_a.field6295_c, Variant.From(in field6275_A));
		P_0.AddProperty(Type680_a.field6296_D, Variant.From(in field6276_a));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type680_a.field6290_A, out var value))
		{
			LastArrow = value.As<Rect2>();
		}
		if (P_0.TryGetProperty(Type680_a.field6291_a, out var value2))
		{
			LastCard = value2.As<Rect2>();
		}
		if (P_0.TryGetProperty(Type680_a.field6292_B, out var value3))
		{
			LastArc = value3.As<Rect2>();
		}
		if (P_0.TryGetProperty(Type680_a.field6293_b, out var value4))
		{
			field6272_A = value4.As<StripGame>();
		}
		if (P_0.TryGetProperty(Type680_a.field6294_C, out var value5))
		{
			field6273_A = value5.As<float>();
		}
		if (P_0.TryGetProperty(Type680_a.field6295_c, out var value6))
		{
			field6275_A = value6.As<StyleBoxFlat>();
		}
		if (P_0.TryGetProperty(Type680_a.field6296_D, out var value7))
		{
			field6276_a = value7.As<StyleBoxFlat>();
		}
	}

	[CompilerGenerated]
	internal static float Method5150_A(float P_0)
	{
		return Mathf.Lerp(3.3929203f, 6.031858f, P_0);
	}

	[CompilerGenerated]
	private static float Method5151_A(float P_0, int P_1, ref Type682_b P_2)
	{
		return P_0 + (P_2.field6297_A.GetAscent(P_1) - P_2.field6297_A.GetDescent(P_1)) * 0.5f;
	}
}
