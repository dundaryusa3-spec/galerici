using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_A;
using Recovered_B;
using Recovered_a;
using Recovered_c;
using Recovered_f;
using Recovered_k;
using ServisJaya;

namespace Recovered_o;

[Type730_o(StepKind.PcMount)]
public class Type436_g : Type426_N
{
	public enum PastePattern
	{
		Titik,
		Silang,
		Garis
	}

	public class Type438_a : Type427_A
	{
		public static readonly StringName field3585_A = "IsIn";

		public static readonly StringName field3586_a = "PatternButton";

		public static readonly StringName field3587_B = "ScrewPoint";

		public static readonly StringName field3588_b = "Next";

		public static readonly StringName field3589_C = "Begin";

		public static readonly StringName field3590_c = "SetPattern";

		public static readonly StringName field3591_D = "TickPaste";

		public static readonly StringName field3592_d = "HidePatternBar";

		public static readonly StringName field3593_E = "EndPaste";

		public static readonly StringName field3594_e = "TickSpread";

		public static readonly StringName field3595_F = "StartScrews";

		public static readonly StringName field3596_f = "Marks";

		public static readonly StringName field3597_G = "HoleOf";

		public static readonly StringName field3598_g = "ScrewUnderPointer";

		public static readonly StringName field3599_H = "Turn";

		public static readonly StringName field3600_h = "TickScrews";

		public static readonly StringName field3601_I = "Tick";

		public static readonly StringName field3602_i = "End";
	}

	public class Type439_B : Type428_a
	{
		public static readonly StringName field3603_A = "Pasting";

		public static readonly StringName field3604_a = "ScrewsReady";

		public static readonly StringName field3605_B = "Pattern";

		public static readonly StringName field3606_b = "PasteLaid";

		public static readonly StringName field3607_C = "StartTool";

		public static readonly StringName field3608_c = "_cooler";

		public static readonly StringName field3609_D = "_pasting";

		public static readonly StringName field3610_d = "_ready";

		public static readonly StringName field3611_E = "_praised";

		public static readonly StringName field3612_e = "_delay";

		public static readonly StringName field3613_F = "_doneIn";

		public static readonly StringName field3614_f = "_spread";

		public static readonly StringName field3615_G = "_dot";

		public static readonly StringName field3616_g = "_last";

		public static readonly StringName field3617_H = "_pattern";

		public static readonly StringName field3618_h = "_patternBar";

		public static readonly StringName field3619_I = "_film";

		public static readonly StringName field3620_i = "_cpuTop";
	}

	public class Type440_b : Type429_B
	{
	}

	[CompilerGenerated]
	private sealed class Type443_D
	{
		public Type436_g field3631_A;

		public Vector3 field3632_A;

		public float field3633_A;

		public float field3634_a;

		internal void Method3250_A(Vector2 P_0, Vector2 P_1, int P_2)
		{
			for (int i = 0; i < P_2; i++)
			{
				Vector2 vector = P_0.Lerp(P_1, (float)i / (float)(P_2 - 1));
				field3631_A.field3573_A.Add(field3632_A + new Vector3(vector.X * field3633_A, 0f, vector.Y * field3634_a));
			}
		}

		internal Vector3 Method3251_A()
		{
			return field3631_A.field3573_A[Math.Max(0, field3631_A.field3574_a.IndexOf(item: false))];
		}
	}

	private const float field3555_A = 0.42f;

	private const float field3556_a = 0.0065f;

	private const float field3557_B = 0.8f;

	private static readonly Color field3558_A = new Color("#D9DDE2");

	private bool field3559_A;

	private bool field3560_a;

	private bool field3561_B;

	private bool field3562_b;

	private float field3563_b = -1f;

	private float field3564_C = -1f;

	private float field3565_c = -1f;

	private float field3566_D;

	private readonly List<Node3D> field3567_A = new List<Node3D>();

	private readonly List<bool> field3568_A = new List<bool>();

	private readonly List<float> field3569_A = new List<float>();

	private readonly List<Node3D> field3570_a = new List<Node3D>();

	private int field3571_A = -1;

	private PastePattern field3572_A = PastePattern.Silang;

	private readonly List<Vector3> field3573_A = new List<Vector3>();

	private readonly List<bool> field3574_a = new List<bool>();

	private readonly List<Node3D> field3575_B = new List<Node3D>();

	private readonly List<MeshInstance3D> field3576_A = new List<MeshInstance3D>();

	private readonly Dictionary<PastePattern, Type1446_h> field3577_A = new Dictionary<PastePattern, Type1446_h>();

	private Control field3578_A;

	private MeshInstance3D field3579_A;

	private Vector3 field3580_A;

	public IReadOnlyList<Node3D> Screws => field3567_A;

	public bool Pasting => field3560_a;

	public bool ScrewsReady
	{
		get
		{
			if (field3561_B)
			{
				return !field3560_a;
			}
			return false;
		}
	}

	public PastePattern Pattern => field3572_A;

	public IReadOnlyList<Vector3> PasteGuide => field3573_A;

	public int PasteLaid => field3574_a.Count((bool P_0) => P_0);

	public override string StartTool
	{
		get
		{
			if (!(base.Step.Target == "Cooler"))
			{
				return "obeng";
			}
			return "rakit";
		}
	}

	public bool Method3198_A(int P_0)
	{
		if (P_0 >= 0 && P_0 < field3568_A.Count)
		{
			return field3568_A[P_0];
		}
		return false;
	}

	public Type1446_h Method3204_A(PastePattern P_0)
	{
		return field3577_A.GetValueOrDefault(P_0);
	}

	public Vector3 Method3205_a(int P_0)
	{
		if (P_0 < 0 || P_0 >= field3567_A.Count)
		{
			return base.Ctx.Method630_B("device");
		}
		return Method3216_A(field3567_A[P_0]);
	}

	public int Method3206_b()
	{
		List<int> list = (from P_0 in Enumerable.Range(0, field3567_A.Count)
			where !field3568_A[P_0] && field3569_A[P_0] < 0f
			select P_0).ToList();
		if (list.Count == 0)
		{
			return -1;
		}
		if (field3559_A && field3571_A >= 0 && list.Contains((field3571_A + 2) % 4))
		{
			return (field3571_A + 2) % 4;
		}
		return list[0];
	}

	public override void Virtual_A()
	{
		field3559_A = base.Step.Target == "Cooler";
		string text = (field3559_A ? "CoolerScrew_" : "BoardScrew_");
		for (int i = 0; i < 4; i++)
		{
			Node3D node3D = Method3139_a(text + i);
			if (node3D != null)
			{
				field3567_A.Add(node3D);
				field3568_A.Add(item: false);
				field3569_A.Add(-1f);
			}
		}
		if (Method3159_A(field3559_A ? "Cooler" : "Board", Method3146_B(field3559_A ? "Slot_Cpu" : "Mobo")))
		{
			return;
		}
		Method3150_c();
		if (field3559_A)
		{
			field3560_a = true;
			Node3D node3D2 = Method3139_a("Cpu");
			field3580_A = ((node3D2 != null) ? base.Ctx.Method643_A(node3D2) : Method3146_B("Slot_Cpu"));
			Method3148_A(field3580_A, 2.5f);
			HBoxContainer hBoxContainer = Type1419_p.Method14077_A(8);
			hBoxContainer.Name = "PastePattern";
			hBoxContainer.AddChild(Type1419_p.Method14072_A(Type870_c.Method6855_b("Pola pasta:"), 22, Type1419_p.field13956_k, true, 7), forceReadableName: false, InternalMode.Disabled);
			PastePattern[] array = new PastePattern[3]
			{
				PastePattern.Titik,
				PastePattern.Silang,
				PastePattern.Garis
			};
			for (int j = 0; j < array.Length; j++)
			{
				PastePattern pastePattern = array[j];
				PastePattern field3629_A = pastePattern;
				Type1446_h type1446_h = Type1419_p.Method14075_A(pastePattern switch
				{
					PastePattern.Silang => "X", 
					PastePattern.Titik => Type870_c.Method6861_a("pasta", "Titik"), 
					_ => Type870_c.Method6861_a("pasta", "Garis"), 
				}, BtnStyle.Cream, 22, delegate
				{
					Method3209_a(field3629_A);
				});
				type1446_h.Name = "Pattern_" + pastePattern;
				type1446_h.field14069_A = "ui_tab";
				field3577_A[pastePattern] = type1446_h;
				hBoxContainer.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
			}
			field3578_A = base.Ctx.Hud.Method896_A(HudSlot.Bottom, hBoxContainer);
			Method3209_a(field3572_A);
			base.Ctx.Hud.Method918_b(Type870_c.Method6855_b("Pasta termal: belum ada"));
			return;
		}
		Node3D node3D3 = Method3139_a("Mobo");
		if (node3D3 != null)
		{
			foreach (string item in from P_0 in Type424_C.Method3125_A(base.Ctx.Ticket, "Board")
				where !P_0.StartsWith("BoardScrew")
				select P_0)
			{
				Node3D node3D4 = Method3139_a(item);
				if (node3D4 != null)
				{
					node3D4.Visible = true;
					base.Rig.Method1877_B(node3D4);
					node3D4.Position += Vector3.Up * 0.09f;
					base.Ctx.Method670_A(node3D4, 0.5f);
				}
			}
			base.Ctx.Method663_A("device_place", -6f);
			Method3148_A(base.Ctx.Method644_a(node3D3), 1.3f);
		}
		field3563_b = 0.6f;
		base.Ctx.Hud.Method919_C(Type870_c.Method6859_A("{0}: obeng memutarnya sampai kencang. Boleh juga tahan dan geser dari satu lubang ke lubang berikutnya.", BenchHud.Method874_A(Type870_c.Method6859_A("{0} tiap lubang sekrup", Type426_N.Tap), Type1419_p.field13943_E)));
	}

	public void Method3209_a(PastePattern P_0)
	{
		Type443_D CS_0024_003C_003E8__locals10 = new Type443_D();
		CS_0024_003C_003E8__locals10.field3631_A = this;
		if (!field3560_a || PasteLaid > 0 || field3566_D > 0f)
		{
			return;
		}
		field3572_A = P_0;
		foreach (KeyValuePair<PastePattern, Type1446_h> item in field3577_A)
		{
			item.Deconstruct(out var key, out var value);
			PastePattern pastePattern = key;
			value.Style = ((pastePattern == P_0) ? BtnStyle.Dark : BtnStyle.Cream);
		}
		foreach (Node3D item2 in field3575_B)
		{
			if (GodotObject.IsInstanceValid(item2))
			{
				item2.QueueFree();
			}
		}
		field3575_B.Clear();
		field3573_A.Clear();
		field3574_a.Clear();
		Node3D node3D = Method3139_a("Cpu");
		Aabb aabb = ((node3D != null) ? Type260_u.Method1930_C(node3D) : new Aabb(field3580_A - new Vector3(0.018f, 0f, 0.018f), new Vector3(0.036f, 0.004f, 0.036f)));
		CS_0024_003C_003E8__locals10.field3633_A = aabb.Size.X * 0.5f * 0.6f;
		CS_0024_003C_003E8__locals10.field3634_a = aabb.Size.Z * 0.5f * 0.6f;
		CS_0024_003C_003E8__locals10.field3632_A = field3580_A + Vector3.Up * 0.0006f;
		switch (P_0)
		{
		case PastePattern.Titik:
			field3573_A.Add(CS_0024_003C_003E8__locals10.field3632_A);
			break;
		case PastePattern.Garis:
			CS_0024_003C_003E8__locals10.Method3250_A(new Vector2(-1f, 0f), new Vector2(1f, 0f), 9);
			break;
		default:
			CS_0024_003C_003E8__locals10.Method3250_A(new Vector2(-1f, -1f), new Vector2(1f, 1f), 9);
			CS_0024_003C_003E8__locals10.Method3250_A(new Vector2(1f, -1f), new Vector2(-1f, 1f), 9);
			break;
		}
		foreach (Vector3 item3 in field3573_A)
		{
			field3574_a.Add(item: false);
			field3575_B.Add((P_0 == PastePattern.Titik) ? base.Ctx.Method650_A(item3, 0.005f, Type1419_p.field13943_E) : base.Ctx.Method651_A(item3, 0.0009f, Type1419_p.field13943_E, true, true));
		}
		Method3151_A(() => CS_0024_003C_003E8__locals10.field3631_A.field3573_A[Math.Max(0, CS_0024_003C_003E8__locals10.field3631_A.field3574_a.IndexOf(item: false))], (P_0 == PastePattern.Titik) ? Type870_c.Method6855_b("Tahan") : Type870_c.Method6855_b("Seret"));
		string text = P_0 switch
		{
			PastePattern.Titik => Type870_c.Method6859_A("{0} suntikan di tengah CPU sampai titiknya seukuran kacang.", BenchHud.Method874_A(Type870_c.Method6855_b("Tahan"), Type1419_p.field13943_E)), 
			PastePattern.Garis => Type870_c.Method6859_A("{0} suntikan mengikuti garis titik-titik dari kiri ke kanan.", BenchHud.Method874_A(Type870_c.Method6855_b("Seret"), Type1419_p.field13943_E)), 
			_ => Type870_c.Method6859_A("{0} suntikan mengikuti dua garis titik-titik yang menyilang.", BenchHud.Method874_A(Type870_c.Method6855_b("Seret"), Type1419_p.field13943_E)), 
		};
		base.Ctx.Hud.Method919_C(text + Type870_c.Method6855_b(" Pasta menyalurkan panas CPU ke pendingin; ketiga pola sama baiknya."));
	}

	private void Method3210_A(float P_0)
	{
		if (!base.Ctx.MouseDown)
		{
			base.Ctx.Hands.Right.Method802_A(0f);
			return;
		}
		Vector3 vector = base.Ctx.Method636_A(field3580_A.Y - base.Ctx.DeskY);
		base.Ctx.Hands.Right.Method802_A(0.002f);
		if (field3572_A == PastePattern.Titik)
		{
			if (!(new Vector2(vector.X - field3573_A[0].X, vector.Z - field3573_A[0].Z).Length() > 0.014300001f))
			{
				if (field3566_D <= 0f)
				{
					Method3211_C();
					field3576_A.Add(base.Ctx.Method651_A(field3573_A[0], 0.0015f, field3558_A));
				}
				field3566_D = Mathf.Min(1f, field3566_D + P_0 / 0.7f);
				float num = 0.0015f + 0.0042f * field3566_D;
				field3576_A[0].Scale = new Vector3(num, num * 0.38f, num);
				base.Ctx.Hud.Method918_b((field3566_D < 1f) ? Type870_c.Method6855_b("Pasta termal: tahan terus") : Type870_c.Method6855_b("Pasta termal: pas"));
				if (field3566_D >= 1f)
				{
					Method3212_c();
				}
			}
			return;
		}
		bool flag = false;
		for (int i = 0; i < field3573_A.Count; i++)
		{
			if (!field3574_a[i] && !(new Vector2(vector.X - field3573_A[i].X, vector.Z - field3573_A[i].Z).Length() > 0.0065f))
			{
				if (PasteLaid == 0)
				{
					Method3211_C();
				}
				field3574_a[i] = true;
				flag = true;
				if (GodotObject.IsInstanceValid(field3575_B[i]))
				{
					field3575_B[i].Visible = false;
				}
				field3576_A.Add(base.Ctx.Method651_A(field3573_A[i], 0.0021f, field3558_A));
			}
		}
		if (!flag)
		{
			return;
		}
		base.Ctx.Method663_A("ui_hover", -9f, 0.9f + 0.5f * (float)PasteLaid / (float)field3573_A.Count);
		base.Ctx.Hud.Method918_b(Type870_c.Method6859_A("Pasta termal: {0}%", PasteLaid * 100 / field3573_A.Count));
		if ((float)PasteLaid < (float)field3573_A.Count * 0.8f)
		{
			return;
		}
		for (int j = 0; j < field3573_A.Count; j++)
		{
			if (!field3574_a[j])
			{
				field3574_a[j] = true;
				if (GodotObject.IsInstanceValid(field3575_B[j]))
				{
					field3575_B[j].Visible = false;
				}
				field3576_A.Add(base.Ctx.Method651_A(field3573_A[j], 0.0021f, field3558_A));
			}
		}
		Method3212_c();
	}

	private void Method3211_C()
	{
		if (field3578_A != null)
		{
			base.Ctx.Hud.Method897_A(field3578_A);
		}
		field3578_A = null;
	}

	private void Method3212_c()
	{
		field3560_a = false;
		base.Ctx.Hands.Right.Method802_A(0f);
		Method3211_C();
		Method3152_D();
		foreach (Node3D item in field3575_B)
		{
			if (GodotObject.IsInstanceValid(item))
			{
				item.Visible = false;
			}
		}
		base.Ctx.Method656_A(Hit.Perfect, field3580_A, Type870_c.Method6855_b("PAS!"));
		base.Ctx.Hud.Method918_b(Type870_c.Method6855_b("Pasta termal: pas"));
		Node3D node3D = Method3139_a("Cooler");
		if (node3D != null)
		{
			node3D.Visible = true;
			base.Rig.Method1877_B(node3D);
			node3D.Position += Vector3.Up * 0.1f;
			Type251_s.Method1832_A(node3D, 0.3f);
			base.Ctx.Method670_A(node3D, 0.5f);
			base.Ctx.Method663_A("device_place", -6f);
			Method3148_A(field3580_A, 2f);
		}
		field3565_c = 0f;
		base.Ctx.Method679_D("obeng");
		base.Ctx.Scene.Method1425_A("obeng");
		base.Ctx.Hud.Method919_C(Type870_c.Method6855_b("Pendingin menekan pasta sampai rata menutup CPU. Sekrupnya dikencangkan menyilang supaya tekanannya merata."));
	}

	private void Method3213_a(float P_0)
	{
		float num = field3565_c;
		field3565_c += P_0;
		if (num < 0.45f && field3565_c >= 0.45f)
		{
			Method3158_a(field3580_A, 0.85f);
			Node3D node3D = Method3139_a("Cpu");
			float num2 = ((node3D != null) ? Mathf.Min(Type260_u.Method1930_C(node3D).Size.X, Type260_u.Method1930_C(node3D).Size.Z) : 0.036f);
			field3579_A = base.Ctx.Method651_A(field3580_A + Vector3.Up * 0.0003f, num2 * 0.2f, field3558_A);
			field3579_A.SetMeta("to", num2 * 0.47f);
			foreach (MeshInstance3D item in field3576_A)
			{
				if (GodotObject.IsInstanceValid(item))
				{
					item.Visible = false;
				}
			}
		}
		if (field3579_A != null && GodotObject.IsInstanceValid(field3579_A) && field3565_c >= 0.45f)
		{
			float weight = Type1078_Z.Method10154_a(Mathf.Clamp((field3565_c - 0.45f) / 0.7f, 0f, 1f));
			float num3 = field3579_A.GetMeta("to").AsSingle();
			float num4 = Mathf.Lerp(num3 * 0.42f, num3, weight);
			field3579_A.Scale = new Vector3(num4, 0.0004f, num4);
		}
		if (!(field3565_c < 1.75f))
		{
			field3565_c = -1f;
			Node3D node3D2 = Method3139_a("Cooler");
			if (node3D2 != null)
			{
				Type251_s.Method1832_A(node3D2, 1f);
			}
			if (field3579_A != null && GodotObject.IsInstanceValid(field3579_A))
			{
				field3579_A.Visible = false;
			}
			Node3D node3D3 = Method3139_a("Cooler");
			if (node3D3 != null)
			{
				Method3148_A(base.Ctx.Method644_a(node3D3), 1.7f);
			}
			field3563_b = 0.05f;
			base.Ctx.Hud.Method919_C(Type870_c.Method6859_A("{0}: sesudah satu sekrup, yang berseberangan. Obeng memutarnya sampai kencang.", BenchHud.Method874_A(Type870_c.Method6859_A("{0} sekrup yang ditunjuk panah", Type426_N.Tap), Type1419_p.field13943_E)));
		}
	}

	private void Method3214_D()
	{
		field3561_B = true;
		Method3215_d();
		base.Ctx.Hud.Method918_b(Type870_c.Method6859_A("Sekrup: {0} dari {1}", field3568_A.Count((bool P_0) => P_0), field3567_A.Count));
	}

	private void Method3215_d()
	{
		foreach (Node3D item in field3570_a)
		{
			if (GodotObject.IsInstanceValid(item))
			{
				item.QueueFree();
			}
		}
		field3570_a.Clear();
		for (int i = 0; i < field3567_A.Count; i++)
		{
			if (!field3568_A[i] && field3569_A[i] < 0f)
			{
				field3570_a.Add(base.Ctx.Method650_A(base.Ctx.Method643_A(field3567_A[i]), 0.007f, Type1419_p.field13943_E));
			}
		}
		int num = Method3206_b();
		if (num < 0)
		{
			Method3152_D();
			return;
		}
		Node3D field3636_A = field3567_A[num];
		Method3151_A(() => Method3216_A(field3636_A));
	}

	private Vector3 Method3216_A(Node3D P_0)
	{
		return (((P_0.GetParent() is Node3D node3D) ? node3D.GlobalTransform : Transform3D.Identity) * base.Rig.Method1876_a(P_0)).Origin;
	}

	private int Method3217_E()
	{
		int result = -1;
		float num = 62f * (Type976_p.IsMobile ? 1.7f : 1f);
		for (int i = 0; i < field3567_A.Count; i++)
		{
			if (!field3568_A[i] && !(field3569_A[i] >= 0f))
			{
				float num2 = base.Ctx.Method639_b(Method3216_A(field3567_A[i]));
				if (num2 < num)
				{
					num = num2;
					result = i;
				}
			}
		}
		return result;
	}

	private void Method3218_B(int P_0)
	{
		field3569_A[P_0] = 0f;
		Node3D node3D = field3567_A[P_0];
		node3D.Visible = true;
		base.Ctx.Hands.Right.Method799_A(Method3216_A(node3D));
		base.Ctx.Hands.Right.Method802_A(0.002f);
		base.Ctx.Method664_A("screw_turn", -8f);
		Method3215_d();
	}

	private void Method3219_B(float P_0)
	{
		if (base.Ctx.MouseDown && base.Ctx.ToolOk && !field3569_A.Any((float num4) => num4 >= 0f))
		{
			int num = Method3217_E();
			if (num >= 0)
			{
				Method3218_B(num);
			}
		}
		for (int num2 = 0; num2 < field3567_A.Count; num2++)
		{
			if (field3569_A[num2] < 0f)
			{
				continue;
			}
			field3569_A[num2] += P_0;
			Node3D node3D = field3567_A[num2];
			Transform3D transform3D = ((node3D.GetParent() is Node3D node3D2) ? node3D2.GlobalTransform : Transform3D.Identity) * base.Rig.Method1876_a(node3D);
			float num3 = Mathf.Clamp(field3569_A[num2] / 0.42f, 0f, 1f);
			base.Ctx.Hands.Right.field902_c += P_0 * 15f;
			if (num3 < 1f)
			{
				node3D.GlobalTransform = new Transform3D(new Basis(Vector3.Up, field3569_A[num2] * 20f) * transform3D.Basis, transform3D.Origin + Vector3.Up * (0.006f * (1f - Type1078_Z.Method10154_a(num3))));
				continue;
			}
			base.Rig.Method1877_B(node3D);
			field3569_A[num2] = -1f;
			field3568_A[num2] = true;
			field3571_A = num2;
			base.Ctx.Method666_c("screw_turn");
			base.Ctx.Hands.Right.Method802_A(0f);
			base.Ctx.Method663_A("screw_done", -4f, 0.95f + 0.05f * (float)field3568_A.Count((bool result) => result));
			base.Ctx.Method660_A(base.Ctx.Method643_A(node3D), new Color("#FFF1C2"), 0.016f);
			if (Type976_p.IsMobile)
			{
				Input.VibrateHandheld(12);
			}
			base.Ctx.Hud.Method918_b(Type870_c.Method6859_A("Sekrup: {0} dari {1}", field3568_A.Count((bool result) => result), field3567_A.Count));
			Method3215_d();
		}
		if (!field3562_b && field3568_A.All((bool result) => result))
		{
			field3562_b = true;
			Method3152_D();
			base.Ctx.Hands.Right.Method800_a();
			base.Ctx.Method656_A(Hit.Perfect, null, Type870_c.Method6855_b("KENCANG!"));
			field3564_C = 0.7f;
		}
	}

	public override void Virtual_A(double P_0)
	{
		if (base.Blocked)
		{
			return;
		}
		float num = (float)P_0;
		if (field3564_C >= 0f)
		{
			field3564_C -= num;
			if (field3564_C < 0f)
			{
				Method5656_A(1f);
			}
			return;
		}
		Method3153_A(num);
		if (field3560_a)
		{
			Method3210_A(num);
		}
		else if (field3565_c >= 0f)
		{
			Method3213_a(num);
		}
		else if (field3563_b >= 0f)
		{
			field3563_b -= num;
			if (field3563_b < 0f && base.Ctx.ToolOk)
			{
				Method3214_D();
			}
			else if (field3563_b < 0f)
			{
				field3563_b = 0.05f;
			}
		}
		else if (field3561_B)
		{
			Method3219_B(num);
		}
	}

	public override void Virtual_a()
	{
		base.Ctx.Method666_c("screw_turn");
		Method3149_C();
		Node3D node3D = Method3139_a("Cooler");
		if (node3D != null)
		{
			Type251_s.Method1832_A(node3D, 1f);
		}
		if (base.Finished || base.Blocked)
		{
			return;
		}
		foreach (string item in Type424_C.Method3125_A(base.Ctx.Ticket, base.Step.Target))
		{
			Node3D node3D2 = Method3139_a(item);
			if (node3D2 != null)
			{
				base.Rig.Method1877_B(node3D2);
				node3D2.Visible = false;
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(18)
		{
			new MethodInfo(Type438_a.field3585_A, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type438_a.field3586_a, new PropertyInfo(Variant.Type.Object, "", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Button"), exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "p", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type438_a.field3587_B, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type438_a.field3588_b, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type438_a.field3589_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type438_a.field3590_c, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "p", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type438_a.field3591_D, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type438_a.field3592_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type438_a.field3593_E, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type438_a.field3594_e, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type438_a.field3595_F, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type438_a.field3596_f, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type438_a.field3597_G, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "screw", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(Type438_a.field3598_g, new PropertyInfo(Variant.Type.Int, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type438_a.field3599_H, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type438_a.field3600_h, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type438_a.field3601_I, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type438_a.field3602_i, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type438_a.field3585_A && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method3198_A(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type438_a.field3586_a && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Type1446_h>(Method3204_A(VariantUtils.ConvertTo<PastePattern>(in P_1[0])));
			return true;
		}
		if (method == Type438_a.field3587_B && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Vector3>(Method3205_a(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type438_a.field3588_b && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<int>(Method3206_b());
			return true;
		}
		if (method == Type438_a.field3589_C && P_1.Count == 0)
		{
			Virtual_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type438_a.field3590_c && P_1.Count == 1)
		{
			Method3209_a(VariantUtils.ConvertTo<PastePattern>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type438_a.field3591_D && P_1.Count == 1)
		{
			Method3210_A(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type438_a.field3592_d && P_1.Count == 0)
		{
			Method3211_C();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type438_a.field3593_E && P_1.Count == 0)
		{
			Method3212_c();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type438_a.field3594_e && P_1.Count == 1)
		{
			Method3213_a(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type438_a.field3595_F && P_1.Count == 0)
		{
			Method3214_D();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type438_a.field3596_f && P_1.Count == 0)
		{
			Method3215_d();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type438_a.field3597_G && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Vector3>(Method3216_A(VariantUtils.ConvertTo<Node3D>(in P_1[0])));
			return true;
		}
		if (method == Type438_a.field3598_g && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<int>(Method3217_E());
			return true;
		}
		if (method == Type438_a.field3599_H && P_1.Count == 1)
		{
			Method3218_B(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type438_a.field3600_h && P_1.Count == 1)
		{
			Method3219_B(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type438_a.field3601_I && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type438_a.field3602_i && P_1.Count == 0)
		{
			Virtual_a();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type438_a.field3585_A)
		{
			return true;
		}
		if (method == Type438_a.field3586_a)
		{
			return true;
		}
		if (method == Type438_a.field3587_B)
		{
			return true;
		}
		if (method == Type438_a.field3588_b)
		{
			return true;
		}
		if (method == Type438_a.field3589_C)
		{
			return true;
		}
		if (method == Type438_a.field3590_c)
		{
			return true;
		}
		if (method == Type438_a.field3591_D)
		{
			return true;
		}
		if (method == Type438_a.field3592_d)
		{
			return true;
		}
		if (method == Type438_a.field3593_E)
		{
			return true;
		}
		if (method == Type438_a.field3594_e)
		{
			return true;
		}
		if (method == Type438_a.field3595_F)
		{
			return true;
		}
		if (method == Type438_a.field3596_f)
		{
			return true;
		}
		if (method == Type438_a.field3597_G)
		{
			return true;
		}
		if (method == Type438_a.field3598_g)
		{
			return true;
		}
		if (method == Type438_a.field3599_H)
		{
			return true;
		}
		if (method == Type438_a.field3600_h)
		{
			return true;
		}
		if (method == Type438_a.field3601_I)
		{
			return true;
		}
		if (method == Type438_a.field3602_i)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type439_B.field3608_c)
		{
			field3559_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type439_B.field3609_D)
		{
			field3560_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type439_B.field3610_d)
		{
			field3561_B = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type439_B.field3611_E)
		{
			field3562_b = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type439_B.field3612_e)
		{
			field3563_b = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type439_B.field3613_F)
		{
			field3564_C = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type439_B.field3614_f)
		{
			field3565_c = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type439_B.field3615_G)
		{
			field3566_D = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type439_B.field3616_g)
		{
			field3571_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type439_B.field3617_H)
		{
			field3572_A = VariantUtils.ConvertTo<PastePattern>(in value);
			return true;
		}
		if (name == Type439_B.field3618_h)
		{
			field3578_A = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == Type439_B.field3619_I)
		{
			field3579_A = VariantUtils.ConvertTo<MeshInstance3D>(in value);
			return true;
		}
		if (name == Type439_B.field3620_i)
		{
			field3580_A = VariantUtils.ConvertTo<Vector3>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		bool from;
		if (name == Type439_B.field3603_A)
		{
			from = Pasting;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type439_B.field3604_a)
		{
			from = ScrewsReady;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type439_B.field3605_B)
		{
			value = VariantUtils.CreateFrom<PastePattern>(Pattern);
			return true;
		}
		if (name == Type439_B.field3606_b)
		{
			value = VariantUtils.CreateFrom<int>(PasteLaid);
			return true;
		}
		if (name == Type439_B.field3607_C)
		{
			value = VariantUtils.CreateFrom<string>(StartTool);
			return true;
		}
		if (name == Type439_B.field3608_c)
		{
			value = VariantUtils.CreateFrom(in field3559_A);
			return true;
		}
		if (name == Type439_B.field3609_D)
		{
			value = VariantUtils.CreateFrom(in field3560_a);
			return true;
		}
		if (name == Type439_B.field3610_d)
		{
			value = VariantUtils.CreateFrom(in field3561_B);
			return true;
		}
		if (name == Type439_B.field3611_E)
		{
			value = VariantUtils.CreateFrom(in field3562_b);
			return true;
		}
		if (name == Type439_B.field3612_e)
		{
			value = VariantUtils.CreateFrom(in field3563_b);
			return true;
		}
		if (name == Type439_B.field3613_F)
		{
			value = VariantUtils.CreateFrom(in field3564_C);
			return true;
		}
		if (name == Type439_B.field3614_f)
		{
			value = VariantUtils.CreateFrom(in field3565_c);
			return true;
		}
		if (name == Type439_B.field3615_G)
		{
			value = VariantUtils.CreateFrom(in field3566_D);
			return true;
		}
		if (name == Type439_B.field3616_g)
		{
			value = VariantUtils.CreateFrom(in field3571_A);
			return true;
		}
		if (name == Type439_B.field3617_H)
		{
			value = VariantUtils.CreateFrom(in field3572_A);
			return true;
		}
		if (name == Type439_B.field3618_h)
		{
			value = VariantUtils.CreateFrom(in field3578_A);
			return true;
		}
		if (name == Type439_B.field3619_I)
		{
			value = VariantUtils.CreateFrom(in field3579_A);
			return true;
		}
		if (name == Type439_B.field3620_i)
		{
			value = VariantUtils.CreateFrom(in field3580_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, Type439_B.field3608_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type439_B.field3609_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type439_B.field3610_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type439_B.field3611_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type439_B.field3612_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type439_B.field3613_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type439_B.field3614_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type439_B.field3615_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type439_B.field3616_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type439_B.field3617_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type439_B.field3618_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type439_B.field3619_I, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type439_B.field3620_i, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type439_B.field3603_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type439_B.field3604_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type439_B.field3605_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type439_B.field3606_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.String, Type439_B.field3607_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type439_B.field3608_c, Variant.From(in field3559_A));
		P_0.AddProperty(Type439_B.field3609_D, Variant.From(in field3560_a));
		P_0.AddProperty(Type439_B.field3610_d, Variant.From(in field3561_B));
		P_0.AddProperty(Type439_B.field3611_E, Variant.From(in field3562_b));
		P_0.AddProperty(Type439_B.field3612_e, Variant.From(in field3563_b));
		P_0.AddProperty(Type439_B.field3613_F, Variant.From(in field3564_C));
		P_0.AddProperty(Type439_B.field3614_f, Variant.From(in field3565_c));
		P_0.AddProperty(Type439_B.field3615_G, Variant.From(in field3566_D));
		P_0.AddProperty(Type439_B.field3616_g, Variant.From(in field3571_A));
		P_0.AddProperty(Type439_B.field3617_H, Variant.From(in field3572_A));
		P_0.AddProperty(Type439_B.field3618_h, Variant.From(in field3578_A));
		P_0.AddProperty(Type439_B.field3619_I, Variant.From(in field3579_A));
		P_0.AddProperty(Type439_B.field3620_i, Variant.From(in field3580_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type439_B.field3608_c, out var value))
		{
			field3559_A = value.As<bool>();
		}
		if (P_0.TryGetProperty(Type439_B.field3609_D, out var value2))
		{
			field3560_a = value2.As<bool>();
		}
		if (P_0.TryGetProperty(Type439_B.field3610_d, out var value3))
		{
			field3561_B = value3.As<bool>();
		}
		if (P_0.TryGetProperty(Type439_B.field3611_E, out var value4))
		{
			field3562_b = value4.As<bool>();
		}
		if (P_0.TryGetProperty(Type439_B.field3612_e, out var value5))
		{
			field3563_b = value5.As<float>();
		}
		if (P_0.TryGetProperty(Type439_B.field3613_F, out var value6))
		{
			field3564_C = value6.As<float>();
		}
		if (P_0.TryGetProperty(Type439_B.field3614_f, out var value7))
		{
			field3565_c = value7.As<float>();
		}
		if (P_0.TryGetProperty(Type439_B.field3615_G, out var value8))
		{
			field3566_D = value8.As<float>();
		}
		if (P_0.TryGetProperty(Type439_B.field3616_g, out var value9))
		{
			field3571_A = value9.As<int>();
		}
		if (P_0.TryGetProperty(Type439_B.field3617_H, out var value10))
		{
			field3572_A = value10.As<PastePattern>();
		}
		if (P_0.TryGetProperty(Type439_B.field3618_h, out var value11))
		{
			field3578_A = value11.As<Control>();
		}
		if (P_0.TryGetProperty(Type439_B.field3619_I, out var value12))
		{
			field3579_A = value12.As<MeshInstance3D>();
		}
		if (P_0.TryGetProperty(Type439_B.field3620_i, out var value13))
		{
			field3580_A = value13.As<Vector3>();
		}
	}

	[CompilerGenerated]
	private bool Method3232_b(int P_0)
	{
		if (!field3568_A[P_0])
		{
			return field3569_A[P_0] < 0f;
		}
		return false;
	}
}
