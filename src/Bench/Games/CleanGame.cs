using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_A;
using Recovered_B;
using Recovered_a;
using Recovered_b;
using Recovered_c;
using ServisJaya;

namespace Recovered_F;

[Type730_o(StepKind.Clean)]
[ScriptPath("res://src/Bench/Games/CleanGame.cs")]
public class CleanGame : MiniGame
{
	private sealed class Type300_A
	{
		public MeshInstance3D field2330_A;

		public Vector3 field2331_A;

		public float field2332_A;

		public bool field2333_A;

		public Vector2 field2334_A;

		public Node3D field2335_A;
	}

	private sealed class Type301_a
	{
		public MeshInstance3D field2336_A;

		public MeshInstance3D field2337_a;

		public Vector3 field2338_A;

		public Vector3 field2339_a;

		public Vector3 field2340_B;

		public float field2341_A;

		public float field2342_a;

		public int field2343_A;

		public int field2344_a;

		public bool field2345_A;

		public Type325_Z field2346_A;

		public Node3D field2347_A;
	}

	private sealed class Type302_B
	{
		public Node3D field2348_A;

		public Node3D field2349_a;

		public Vector3 field2350_A;

		public float field2351_A;

		public float field2352_a;

		public float field2353_B;

		public Type321_y field2354_A;
	}

	private sealed class Type303_b
	{
		public float field2355_A;

		public float field2356_a;

		public float field2357_B;

		public float field2358_b;

		public float field2359_C;

		public int field2360_A;

		public int field2361_a;

		public float[] field2362_A;

		public Type303_b(float P_0, float P_1, float P_2, int P_3, int P_4, float P_5)
		{
			field2355_A = P_0;
			field2356_a = P_1;
			field2357_B = P_2;
			field2360_A = P_3;
			field2361_a = P_4;
			field2358_b = (field2359_C = P_5);
			field2362_A = new float[P_3 * P_4];
			Array.Fill(field2362_A, P_5);
		}

		public float Method2270_A(float P_0, float P_1)
		{
			int num = Mathf.FloorToInt((P_0 - field2355_A) / field2357_B);
			int num2 = Mathf.FloorToInt((P_1 - field2356_a) / field2357_B);
			if (num >= 0 && num2 >= 0 && num < field2360_A && num2 < field2361_a)
			{
				return field2362_A[num2 * field2360_A + num];
			}
			return field2358_b;
		}

		private void Method2271_A(int P_0, int P_1, float P_2)
		{
			if (P_0 >= 0 && P_1 >= 0 && P_0 < field2360_A && P_1 < field2361_a)
			{
				int num = P_1 * field2360_A + P_0;
				if (P_2 > field2362_A[num])
				{
					field2362_A[num] = P_2;
				}
				if (P_2 > field2359_C)
				{
					field2359_C = P_2;
				}
			}
		}

		private void Method2272_A(Vector3 P_0)
		{
			Method2271_A(Mathf.FloorToInt((P_0.X - field2355_A) / field2357_B), Mathf.FloorToInt((P_0.Z - field2356_a) / field2357_B), P_0.Y);
		}

		public void Method2273_A(Vector3 P_0, Vector3 P_1, Vector3 P_2)
		{
			Method2272_A(P_0);
			Method2272_A(P_1);
			Method2272_A(P_2);
			float num = (P_1.Z - P_2.Z) * (P_0.X - P_2.X) + (P_2.X - P_1.X) * (P_0.Z - P_2.Z);
			if (Mathf.Abs(num) < 1E-12f)
			{
				return;
			}
			int num2 = Mathf.Max(0, Mathf.FloorToInt((Mathf.Min(P_0.X, Mathf.Min(P_1.X, P_2.X)) - field2355_A) / field2357_B));
			int num3 = Mathf.Min(field2360_A - 1, Mathf.FloorToInt((Mathf.Max(P_0.X, Mathf.Max(P_1.X, P_2.X)) - field2355_A) / field2357_B));
			int num4 = Mathf.Max(0, Mathf.FloorToInt((Mathf.Min(P_0.Z, Mathf.Min(P_1.Z, P_2.Z)) - field2356_a) / field2357_B));
			int num5 = Mathf.Min(field2361_a - 1, Mathf.FloorToInt((Mathf.Max(P_0.Z, Mathf.Max(P_1.Z, P_2.Z)) - field2356_a) / field2357_B));
			for (int i = num4; i <= num5; i++)
			{
				float num6 = field2356_a + ((float)i + 0.5f) * field2357_B;
				for (int j = num2; j <= num3; j++)
				{
					float num7 = field2355_A + ((float)j + 0.5f) * field2357_B;
					float num8 = ((P_1.Z - P_2.Z) * (num7 - P_2.X) + (P_2.X - P_1.X) * (num6 - P_2.Z)) / num;
					float num9 = ((P_2.Z - P_0.Z) * (num7 - P_2.X) + (P_0.X - P_2.X) * (num6 - P_2.Z)) / num;
					float num10 = 1f - num8 - num9;
					if (!(num8 < -0.03f) && !(num9 < -0.03f) && !(num10 < -0.03f))
					{
						Method2271_A(j, i, num8 * P_0.Y + num9 * P_1.Y + num10 * P_2.Y);
					}
				}
			}
		}
	}

	public class Type304_C : Type733_A
	{
		public static readonly StringName field2363_A = "StainPoint";

		public static readonly StringName field2364_a = "StainGone";

		public static readonly StringName field2365_B = "FragilePoint";

		public static readonly StringName field2366_b = "FragileReach";

		public static readonly StringName field2367_C = "Begin";

		public static readonly StringName field2368_c = "InBoard";

		public static readonly StringName field2369_D = "FindBoard";

		public static readonly StringName field2370_d = "BuildHeights";

		public static readonly StringName field2371_E = "SurfaceLevel";

		public static readonly StringName field2372_e = "SurfaceUnder";

		public static readonly StringName field2373_F = "PickFragile";

		public static readonly StringName field2374_f = "Flat";

		public static readonly StringName field2375_G = "AddFragile";

		public static readonly StringName field2376_g = "PlaceStains";

		public static readonly StringName field2377_H = "AddStain";

		public static readonly StringName field2378_h = "IsFlat";

		public static readonly StringName field2379_I = "PlaceClumps";

		public static readonly StringName field2380_i = "AddClump";

		public static readonly StringName field2381_J = "BuildFilm";

		public static readonly StringName field2382_j = "StampFilm";

		public static readonly StringName field2383_K = "UploadFilm";

		public static readonly StringName field2384_k = "OnToolChanged";

		public static readonly StringName field2385_L = "Tick";

		public static readonly StringName field2386_l = "Quiet";

		public static readonly StringName field2387_M = "Sweep";

		public static readonly StringName field2388_m = "UpdateFragile";

		public static readonly StringName field2389_N = "UpdateStainTags";

		public static readonly StringName field2390_n = "UpdateProgress";

		public static readonly StringName field2391_O = "StatusText";

		public static readonly StringName field2392_o = "Assist";

		public static readonly StringName field2393_P = "Finish";

		public static readonly StringName field2394_p = "End";
	}

	public class Type305_c : Type734_a
	{
		public static readonly StringName field2395_A = "Cleanliness";

		public static readonly StringName field2396_a = "Warnings";

		public static readonly StringName field2397_B = "ClumpsLeft";

		public static readonly StringName field2398_b = "StainsLeft";

		public static readonly StringName field2399_C = "StainCount";

		public static readonly StringName field2400_c = "FragileCount";

		public static readonly StringName field2401_D = "BoardMin";

		public static readonly StringName field2402_d = "BoardMax";

		public static readonly StringName field2403_E = "BrushRadius";

		public static readonly StringName field2404_e = "SpeedLimit";

		public static readonly StringName field2405_F = "BrushSpeed";

		public static readonly StringName field2406_f = "Par";

		public static readonly StringName field2407_G = "Done";

		public static readonly StringName field2408_g = "Meter";

		public static readonly StringName field2409_H = "_x0";

		public static readonly StringName field2410_h = "_x1";

		public static readonly StringName field2411_I = "_z0";

		public static readonly StringName field2412_i = "_z1";

		public static readonly StringName field2413_J = "_pcbY";

		public static readonly StringName field2414_j = "_radius";

		public static readonly StringName field2415_K = "_limit";

		public static readonly StringName field2416_k = "_par";

		public static readonly StringName field2417_L = "_fw";

		public static readonly StringName field2418_l = "_fh";

		public static readonly StringName field2419_M = "_dust";

		public static readonly StringName field2420_m = "_px";

		public static readonly StringName field2421_N = "_filmImg";

		public static readonly StringName field2422_n = "_filmTex";

		public static readonly StringName field2423_O = "_film";

		public static readonly StringName field2424_o = "_filmMat";

		public static readonly StringName field2425_P = "_dustSum";

		public static readonly StringName field2426_p = "_dustSum0";

		public static readonly StringName field2427_Q = "_filmDirty";

		public static readonly StringName field2428_q = "_last";

		public static readonly StringName field2429_R = "_brush";

		public static readonly StringName field2430_r = "_hasLast";

		public static readonly StringName field2431_S = "_hasBrush";

		public static readonly StringName field2432_s = "_wasDown";

		public static readonly StringName field2433_T = "_speed";

		public static readonly StringName field2434_t = "_carry";

		public static readonly StringName field2435_U = "_ppm";

		public static readonly StringName field2436_u = "_time";

		public static readonly StringName field2437_V = "_emit";

		public static readonly StringName field2438_v = "_loopVol";

		public static readonly StringName field2439_W = "_busy";

		public static readonly StringName field2440_w = "_clean";

		public static readonly StringName field2441_X = "_shown";

		public static readonly StringName field2442_x = "_outro";

		public static readonly StringName field2443_Y = "_final";

		public static readonly StringName field2444_y = "_warnCool";

		public static readonly StringName field2445_Z = "_assist";

		public static readonly StringName field2446_z = "_warnings";

		public static readonly StringName field2447_aA = "_lastMilestone";

		public static readonly StringName field2448_aa = "_done";

		public static readonly StringName field2449_aB = "_dustChecked";

		public static readonly StringName field2450_ab = "_stainsChecked";

		public static readonly StringName field2451_aC = "_marked";

		public static readonly StringName field2452_ac = "_hinted";

		public static readonly StringName field2453_aD = "_meter";

		public static readonly StringName field2454_ad = "_ring";
	}

	public class Type306_D : Type735_B
	{
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct Type315_h
	{
		public SurfaceTool field2487_A;
	}

	private const float field2267_A = 0.95f;

	private const float field2268_a = 0.002f;

	private const float field2269_B = 0.68f;

	private const float field2270_b = 0.9f;

	private const float field2271_C = 0.22f;

	private const float field2272_c = 0.02f;

	private const float field2273_D = 0.012f;

	private const float field2274_d = 0.45f;

	private const float field2275_E = 0.35f;

	private const float field2276_e = 0.2f;

	private static readonly Color[] field2277_A = new Color[3]
	{
		new Color("#8F897E"),
		new Color("#7F796F"),
		new Color("#9C958A")
	};

	private static readonly Color field2278_A = new Color("#4FA890");

	private static readonly Color field2279_a = new Color("#8E4A26");

	private readonly List<Type300_A> field2280_A = new List<Type300_A>();

	private readonly List<Type301_a> field2281_A = new List<Type301_a>();

	private readonly List<Type302_B> field2282_A = new List<Type302_B>();

	private Type303_b field2283_A;

	private float field2284_F;

	private float field2285_f;

	private float field2286_G;

	private float field2287_g;

	private float field2288_H;

	private float field2289_h;

	private float field2290_I;

	private float field2291_i;

	private int field2292_A;

	private int field2293_a;

	private float[] field2294_A;

	private byte[] field2295_A;

	private Image field2296_A;

	private ImageTexture field2297_A;

	private MeshInstance3D field2298_A;

	private StandardMaterial3D field2299_A;

	private float field2300_J;

	private float field2301_j;

	private bool field2302_A;

	private Vector2 field2303_A;

	private Vector2 field2304_a;

	private bool field2305_a;

	private bool field2306_B;

	private bool field2307_b;

	private float field2308_K;

	private float field2309_k;

	private float field2310_L = 2750f;

	private float field2311_l;

	private float field2312_M;

	private float field2313_m = -40f;

	private float field2314_N;

	private float field2315_n;

	private float field2316_O = -1f;

	private float field2317_o = -1f;

	private float field2318_P = 0.6f;

	private float field2319_p;

	private float field2320_Q;

	private int field2321_B;

	private int field2322_b;

	private bool field2323_C;

	private bool field2324_c;

	private bool field2325_D;

	private bool field2326_d;

	private bool field2327_E;

	private Type317_Y field2328_A;

	private Node3D field2329_A;

	public float Cleanliness => field2315_n;

	public int Warnings => field2321_B;

	public int ClumpsLeft => field2280_A.Count((Type300_A P_0) => !P_0.field2333_A);

	public int StainsLeft => field2281_A.Count((Type301_a P_0) => !P_0.field2345_A);

	public int StainCount => field2281_A.Count;

	public int FragileCount => field2282_A.Count;

	public Vector3 BoardMin => new Vector3(field2284_F, field2288_H, field2286_G);

	public Vector3 BoardMax => new Vector3(field2285_f, field2288_H, field2287_g);

	public float BrushRadius => field2289_h;

	public float SpeedLimit => field2290_I;

	public float BrushSpeed => field2308_K;

	public float Par => field2291_i;

	public bool Done => field2323_C;

	public Control Meter
	{
		get
		{
			if (!GodotObject.IsInstanceValid(field2328_A))
			{
				return null;
			}
			return field2328_A;
		}
	}

	public Vector3 Method2212_A(int P_0)
	{
		if (P_0 < 0 || P_0 >= field2281_A.Count)
		{
			return BoardMin;
		}
		return field2281_A[P_0].field2338_A;
	}

	public bool Method2213_a(int P_0)
	{
		if (P_0 >= 0 && P_0 < field2281_A.Count)
		{
			return field2281_A[P_0].field2345_A;
		}
		return false;
	}

	public Vector3 Method2214_B(int P_0)
	{
		if (P_0 < 0 || P_0 >= field2282_A.Count)
		{
			return BoardMin;
		}
		return field2282_A[P_0].field2350_A;
	}

	public float Method2215_b(int P_0)
	{
		if (P_0 < 0 || P_0 >= field2282_A.Count)
		{
			return 0f;
		}
		return field2282_A[P_0].field2351_A + field2289_h * 0.5f;
	}

	public List<Vector3> Method2222_b()
	{
		List<Vector3> list = (from P_0 in field2280_A
			where !P_0.field2333_A
			select P_0.field2331_A).ToList();
		list.AddRange(from P_0 in field2281_A
			where !P_0.field2345_A
			select P_0.field2338_A);
		return list;
	}

	public override void Virtual_A()
	{
		if (!Method2225_C())
		{
			Method5656_A(0.8f);
			return;
		}
		Method2226_c();
		field2288_H = Method2227_D();
		field2289_h = Mathf.Min(0.022f, Method5662_B(0.0125f));
		field2290_I = Method5662_B(0.4f);
		float num = (field2285_f - field2284_F) * (field2287_g - field2286_G);
		field2291_i = Mathf.Clamp(20f * Mathf.Sqrt(num / 0.018f), 20f, 30f);
		Method2229_d();
		Method2232_E();
		Method2237_F();
		Method2235_e();
		base.Ctx.Hands.Right.field900_b = 0.045f;
		Vector3 vector = new Vector3((field2284_F + field2285_f) * 0.5f, field2288_H, (field2286_G + field2287_g) * 0.5f);
		base.Ctx.Method658_A(vector, 0.1f);
		field2329_A = base.Ctx.Method650_A(vector, field2289_h, Type1419_p.field13956_k);
		if (field2329_A is MeshInstance3D { MaterialOverride: StandardMaterial3D materialOverride })
		{
			materialOverride.AlbedoColor = new Color(Type1419_p.field13956_k, 0.5f);
		}
		field2329_A.Visible = false;
		if (field2281_A.Count > 0)
		{
			base.Ctx.Hud.Method883_A(Type870_c.Method6855_b("Sapu debu di seluruh papan"), Type870_c.Method6859_A("Gosok {0} noda korosi sampai hilang", field2281_A.Count));
		}
		else
		{
			base.Ctx.Hud.Method883_A(Type870_c.Method6855_b("Sapu debu di seluruh papan"));
		}
		if (!Type976_p.IsMobile || !base.Primed)
		{
			field2328_A = base.Ctx.Hud.Method896_A(Type976_p.IsMobile ? HudSlot.Top : HudSlot.Bottom, new Type317_Y
			{
				field2490_A = 0.95f
			});
		}
		base.Ctx.Hud.Method919_C(Type870_c.Method6859_A("Noda {0} digosok bolak-balik, tapi sapu {1} di part bertanda {2}!", BenchHud.Method874_A(Type870_c.Method6855_b("korosi"), field2278_A), BenchHud.Method874_A(Type870_c.Method6855_b("pelan-pelan"), Type1419_p.field13950_h), BenchHud.Method874_A(Type870_c.Method6855_b("RAPUH"), Type1419_p.field13950_h)));
		base.Ctx.Method664_A("brush_loop", -40f);
		Method2249_A(true);
	}

	private bool Method2224_A(float P_0, float P_1, float P_2 = 0f)
	{
		if (P_0 >= field2284_F - P_2 && P_0 <= field2285_f + P_2 && P_1 >= field2286_G - P_2)
		{
			return P_1 <= field2287_g + P_2;
		}
		return false;
	}

	private bool Method2225_C()
	{
		if (base.Ctx.DeviceRoot == null)
		{
			return false;
		}
		List<Vector3> list = new List<Vector3>();
		foreach (Node3D item in base.Ctx.Method642_C("Screw"))
		{
			if (item != null)
			{
				Transform3D transform3D = base.Ctx.Fault.Method1876_a(item);
				list.Add((item.GetParent() is Node3D node3D) ? (node3D.GlobalTransform * transform3D.Origin) : transform3D.Origin);
			}
		}
		if (list.Count >= 3 && !base.Ctx.Fault.IsPhone)
		{
			field2284_F = list.Min((Vector3 P_0) => P_0.X) - 0.0065f;
			field2285_f = list.Max((Vector3 P_0) => P_0.X) + 0.0065f;
			field2286_G = list.Min((Vector3 P_0) => P_0.Z) - 0.0065f;
			field2287_g = list.Max((Vector3 P_0) => P_0.Z) + 0.0065f;
		}
		else
		{
			Aabb aabb = base.Ctx.Method645_B(base.Ctx.Method641_b("Board") ?? base.Ctx.DeviceRoot);
			field2284_F = aabb.Position.X + aabb.Size.X * 0.08f;
			field2285_f = aabb.End.X - aabb.Size.X * 0.08f;
			field2286_G = aabb.Position.Z + aabb.Size.Z * 0.08f;
			field2287_g = aabb.End.Z - aabb.Size.Z * 0.08f;
		}
		if (field2285_f - field2284_F >= 0.03f)
		{
			return field2287_g - field2286_G >= 0.03f;
		}
		return false;
	}

	private void Method2226_c()
	{
		Node3D obj = base.Ctx.Scene.DeviceHolder ?? base.Ctx.DeviceRoot;
		Aabb aabb = Type260_u.Method1930_C(obj);
		float num = Mathf.Min(aabb.Position.X, field2284_F) - 0.012f;
		float num2 = Mathf.Max(aabb.End.X, field2285_f) + 0.012f;
		float num3 = Mathf.Min(aabb.Position.Z, field2286_G) - 0.012f;
		float num4 = Mathf.Max(aabb.End.Z, field2287_g) + 0.012f;
		float num5 = Mathf.Max(0.002f, Mathf.Max(num2 - num, num4 - num3) / 260f);
		field2283_A = new Type303_b(num, num3, num5, Mathf.CeilToInt((num2 - num) / num5), Mathf.CeilToInt((num4 - num3) / num5), base.Ctx.DeskY);
		foreach (MeshInstance3D item in obj.Method10164_A<MeshInstance3D>())
		{
			if (item.Mesh != null && item.IsVisibleInTree() && !((string?)item.Name).EndsWith("_Ghost", StringComparison.Ordinal))
			{
				Vector3[] faces = item.Mesh.GetFaces();
				Transform3D globalTransform = item.GlobalTransform;
				for (int i = 0; i + 2 < faces.Length; i += 3)
				{
					field2283_A.Method2273_A(globalTransform * faces[i], globalTransform * faces[i + 1], globalTransform * faces[i + 2]);
				}
			}
		}
	}

	private float Method2227_D()
	{
		Dictionary<int, (int, float)> dictionary = new Dictionary<int, (int, float)>();
		for (float num = field2286_G + 0.004f; num < field2287_g - 0.004f; num += field2283_A.field2357_B)
		{
			for (float num2 = field2284_F + 0.004f; num2 < field2285_f - 0.004f; num2 += field2283_A.field2357_B)
			{
				float num3 = field2283_A.Method2270_A(num2, num);
				if (!(num3 < field2283_A.field2358_b + 0.001f))
				{
					int key = Mathf.RoundToInt((num3 - field2283_A.field2358_b) / 0.0005f);
					dictionary.TryGetValue(key, out var value);
					dictionary[key] = (value.Item1 + 1, value.Item2 + (num3 - field2283_A.field2358_b));
				}
			}
		}
		if (dictionary.Count == 0)
		{
			return field2283_A.field2358_b + 0.002f;
		}
		(int, float) tuple = dictionary.Values.OrderByDescending<(int, float), int>(((int n, float sum) e) => e.n).First();
		return field2283_A.field2358_b + tuple.Item2 / (float)tuple.Item1;
	}

	private Vector3 Method2228_A(Vector2 P_0)
	{
		Camera3D camera = base.Ctx.Camera;
		if (camera == null)
		{
			return base.Ctx.Method637_A(P_0);
		}
		Vector3 vector = camera.ProjectRayOrigin(P_0);
		Vector3 vector2 = camera.ProjectRayNormal(P_0);
		if (vector2.Y > -0.0001f)
		{
			return base.Ctx.Method637_A(P_0);
		}
		float b = (field2283_A.field2359_C + 0.002f - vector.Y) / vector2.Y;
		float num = (field2283_A.field2358_b - vector.Y) / vector2.Y;
		Vector3 vector3 = vector + vector2 * num;
		Vector3 vector4 = vector + vector2 * Mathf.Max(0f, b);
		for (int i = 1; i <= 56; i++)
		{
			Vector3 vector5 = vector + vector2 * Mathf.Lerp(Mathf.Max(0f, b), num, (float)i / 56f);
			if (vector5.Y <= field2283_A.Method2270_A(vector5.X, vector5.Z))
			{
				for (int j = 0; j < 5; j++)
				{
					Vector3 vector6 = (vector4 + vector5) * 0.5f;
					if (vector6.Y <= field2283_A.Method2270_A(vector6.X, vector6.Z))
					{
						vector5 = vector6;
					}
					else
					{
						vector4 = vector6;
					}
				}
				vector3 = new Vector3(vector5.X, Mathf.Max(vector5.Y, field2283_A.Method2270_A(vector5.X, vector5.Z)), vector5.Z);
				break;
			}
			vector4 = vector5;
		}
		Vector3 vector7 = base.Ctx.Method628_a(vector3);
		vector7.X = Mathf.Clamp(vector7.X, -0.4f, 0.44f);
		vector7.Z = Mathf.Clamp(vector7.Z, -0.3f, 0.27f);
		return base.Ctx.Method627_A(vector7);
	}

	private void Method2229_d()
	{
		Method2231_A(base.Ctx.Method641_b("IC_0"));
		Node3D node3D = base.Ctx.Method641_b("Fuse_0");
		if (node3D != null && !node3D.Visible)
		{
			node3D = base.Ctx.Method641_b("Fuse_0_Bad") ?? node3D;
		}
		Method2231_A(node3D);
		if (base.Difficulty < 4)
		{
			return;
		}
		List<Node3D> list = (from P_0 in base.Ctx.Method642_C("Q")
			where P_0?.IsVisibleInTree() ?? false
			select P_0).ToList();
		int num = ((list.Count > 0) ? base.Ctx.Rng.Next(list.Count) : 0);
		Node3D node3D2 = null;
		float num2 = 0.03f;
		for (int num3 = 0; num3 < list.Count; num3++)
		{
			Node3D node3D3 = list[(num + num3) % list.Count];
			Vector3 field2476_A = base.Ctx.Method644_a(node3D3);
			float num4 = ((field2282_A.Count == 0) ? 1f : field2282_A.Min((Type302_B P_0) => Method2230_A(P_0.field2350_A, field2476_A)));
			if (num4 > num2)
			{
				num2 = num4;
				node3D2 = node3D3;
			}
		}
		Method2231_A(node3D2);
	}

	private static float Method2230_A(Vector3 P_0, Vector3 P_1)
	{
		return new Vector2(P_0.X - P_1.X, P_0.Z - P_1.Z).Length();
	}

	private void Method2231_A(Node3D P_0)
	{
		if (P_0 == null || !P_0.IsVisibleInTree())
		{
			return;
		}
		Aabb aabb = base.Ctx.Method645_B(P_0);
		Vector3 center = aabb.GetCenter();
		if (Method2224_A(center.X, center.Z))
		{
			float num = Mathf.Clamp(Mathf.Max(aabb.Size.X, aabb.Size.Z) * 0.5f + 0.004f, 0.011f, 0.019f);
			Type302_B field2477_A = new Type302_B
			{
				field2348_A = P_0,
				field2350_A = new Vector3(center.X, aabb.End.Y, center.Z),
				field2351_A = num
			};
			base.Ctx.Method647_A(P_0, true, Type1419_p.field13950_h);
			field2477_A.field2349_a = base.Ctx.Method650_A(new Vector3(center.X, field2288_H + 0.0008f, center.Z), num, Type1419_p.field13950_h);
			field2477_A.field2354_A = new Type321_y();
			base.Ctx.Hud.Method899_A(field2477_A.field2354_A, () => field2477_A.field2350_A, new Vector2(0f, -50f));
			field2282_A.Add(field2477_A);
		}
	}

	private void Method2232_E()
	{
		int num = ((base.Difficulty >= 3) ? 3 : 2);
		int num2 = ((base.Difficulty >= 4) ? 5 : 4);
		List<Vector3> list = new List<Vector3>();
		foreach (Node3D item in base.Ctx.Method642_C("Pad").Concat(base.Ctx.Method642_C("TP")))
		{
			if (item != null)
			{
				Vector3 globalPosition = item.GlobalPosition;
				if (Method2224_A(globalPosition.X, globalPosition.Z, -0.008f))
				{
					list.Add(globalPosition);
				}
			}
		}
		for (int num3 = list.Count - 1; num3 > 0; num3--)
		{
			int num4 = base.Ctx.Rng.Next(num3 + 1);
			List<Vector3> list2 = list;
			int index = num3;
			List<Vector3> list3 = list;
			int index2 = num4;
			Vector3 value = list[num4];
			Vector3 value2 = list[num3];
			list2[index] = value;
			list3[index2] = value2;
		}
		foreach (Vector3 field2478_A in list)
		{
			if (field2281_A.Count >= num)
			{
				break;
			}
			if (!field2282_A.Any((Type302_B P_0) => Method2230_A(P_0.field2350_A, field2478_A) < P_0.field2351_A + field2289_h + 0.0065f + 0.009f) && !field2281_A.Any((Type301_a P_0) => Method2230_A(P_0.field2338_A, field2478_A) < 0.036f))
			{
				Method2233_A(new Vector3(field2478_A.X, field2288_H, field2478_A.Z), 0.0065f, num2);
			}
		}
		int num5 = 0;
		while (field2281_A.Count < num && num5 < 200)
		{
			float num6 = base.Ctx.Rng.Method10157_A(field2284_F + 0.012f, field2285_f - 0.012f);
			float num7 = base.Ctx.Rng.Method10157_A(field2286_G + 0.012f, field2287_g - 0.012f);
			Vector3 field2480_A = new Vector3(num6, field2288_H, num7);
			if (Method2234_a(num6, num7, 0.0065f) && !(Mathf.Abs(field2283_A.Method2270_A(num6, num7) - field2288_H) > 0.0015f) && !field2282_A.Any((Type302_B P_0) => Method2230_A(P_0.field2350_A, field2480_A) < P_0.field2351_A + field2289_h + 0.0065f + 0.012f) && !field2281_A.Any((Type301_a P_0) => Method2230_A(P_0.field2338_A, field2480_A) < 0.036f))
			{
				Method2233_A(field2480_A, 0.0065f, num2);
			}
			num5++;
		}
	}

	private void Method2233_A(Vector3 P_0, float P_1, int P_2)
	{
		Type301_a field2482_A = new Type301_a
		{
			field2338_A = P_0,
			field2341_A = P_1,
			field2344_a = P_2
		};
		field2482_A.field2336_A = base.Ctx.Method651_A(P_0 + Vector3.Up * 0.0006f, P_1, field2278_A);
		field2482_A.field2337_a = base.Ctx.Method651_A(P_0 + Vector3.Up * 0.0011f, P_1 * 0.55f, field2279_a);
		if (field2482_A.field2336_A != null)
		{
			field2482_A.field2336_A.RotationDegrees = new Vector3(0f, base.Ctx.Rng.Method10157_A(0f, 360f), 0f);
			field2482_A.field2336_A.Scale = new Vector3(P_1 * base.Ctx.Rng.Method10157_A(0.9f, 1.2f), P_1 * 0.2f, P_1 * base.Ctx.Rng.Method10157_A(0.85f, 1.1f));
			field2482_A.field2339_a = field2482_A.field2336_A.Scale;
		}
		if (field2482_A.field2337_a != null)
		{
			field2482_A.field2337_a.Position += new Vector3(base.Ctx.Rng.Method10157_A(-0.3f, 0.3f), 0f, base.Ctx.Rng.Method10157_A(-0.3f, 0.3f)) * P_1;
			field2482_A.field2337_a.Scale = new Vector3(P_1 * 0.55f, P_1 * 0.22f, P_1 * 0.5f);
			field2482_A.field2340_B = field2482_A.field2337_a.Scale;
		}
		field2482_A.field2346_A = new Type325_Z
		{
			field2519_A = P_2
		};
		base.Ctx.Hud.Method899_A(field2482_A.field2346_A, () => field2482_A.field2338_A, new Vector2(0f, -50f));
		field2281_A.Add(field2482_A);
	}

	private bool Method2234_a(float P_0, float P_1, float P_2)
	{
		float num = field2283_A.Method2270_A(P_0, P_1);
		float num2 = P_2 * 0.8f;
		if (Mathf.Abs(field2283_A.Method2270_A(P_0 - num2, P_1) - num) < 0.0022f && Mathf.Abs(field2283_A.Method2270_A(P_0 + num2, P_1) - num) < 0.0022f && Mathf.Abs(field2283_A.Method2270_A(P_0, P_1 - num2) - num) < 0.0022f)
		{
			return Mathf.Abs(field2283_A.Method2270_A(P_0, P_1 + num2) - num) < 0.0022f;
		}
		return false;
	}

	private void Method2235_e()
	{
		int num = 44 + 2 * base.Difficulty;
		foreach (Type302_B item in field2282_A)
		{
			Method2236_A(item.field2350_A.X, item.field2350_A.Z, base.Ctx.Rng.Method10157_A(0.0036f, 0.0044f), item.field2350_A.Y);
		}
		while (field2280_A.Count < num)
		{
			float field2483_A = base.Ctx.Rng.Method10157_A(0.003f, 0.0058f);
			float num2 = 0f;
			float num3 = 0f;
			float num4 = -1f;
			bool flag = false;
			for (int i = 0; i < 14; i++)
			{
				float field2484_A = base.Ctx.Rng.Method10157_A(field2284_F + field2483_A, field2285_f - field2483_A);
				float field2485_a = base.Ctx.Rng.Method10157_A(field2286_G + field2483_A, field2287_g - field2483_A);
				if (!Method2234_a(field2484_A, field2485_a, field2483_A) || field2281_A.Any((Type301_a P_0) => Method2230_A(P_0.field2338_A, new Vector3(field2484_A, 0f, field2485_a)) < P_0.field2341_A + field2483_A))
				{
					continue;
				}
				float num5 = 1f;
				foreach (Type300_A item2 in field2280_A)
				{
					num5 = Mathf.Min(num5, Method2230_A(item2.field2331_A, new Vector3(field2484_A, 0f, field2485_a)) - item2.field2332_A - field2483_A);
				}
				if (num5 > num4)
				{
					num4 = num5;
					num2 = field2484_A;
					num3 = field2485_a;
					flag = true;
				}
			}
			if (!flag)
			{
				num2 = base.Ctx.Rng.Method10157_A(field2284_F + field2483_A, field2285_f - field2483_A);
				num3 = base.Ctx.Rng.Method10157_A(field2286_G + field2483_A, field2287_g - field2483_A);
			}
			Method2236_A(num2, num3, field2483_A, field2283_A.Method2270_A(num2, num3));
		}
	}

	private void Method2236_A(float P_0, float P_1, float P_2, float P_3)
	{
		Vector3 vector = new Vector3(P_0, Mathf.Max(P_3, base.Ctx.DeskY) + P_2 * 0.1f, P_1);
		Type300_A type300_A = new Type300_A
		{
			field2331_A = vector,
			field2332_A = P_2
		};
		type300_A.field2330_A = base.Ctx.Method651_A(vector, P_2, field2277_A[base.Ctx.Rng.Next(field2277_A.Length)]);
		if (type300_A.field2330_A != null)
		{
			type300_A.field2330_A.RotationDegrees = new Vector3(0f, base.Ctx.Rng.Method10157_A(0f, 360f), 0f);
			type300_A.field2330_A.Scale = new Vector3(P_2 * base.Ctx.Rng.Method10157_A(0.85f, 1.2f), P_2 * base.Ctx.Rng.Method10157_A(0.24f, 0.34f), P_2 * base.Ctx.Rng.Method10157_A(0.85f, 1.2f));
		}
		field2280_A.Add(type300_A);
	}

	private void Method2237_F()
	{
		field2292_A = Mathf.Clamp(Mathf.CeilToInt((field2285_f - field2284_F) / 0.002f), 8, 200);
		field2293_a = Mathf.Clamp(Mathf.CeilToInt((field2287_g - field2286_G) / 0.002f), 8, 200);
		field2294_A = new float[field2292_A * field2293_a];
		field2295_A = new byte[field2292_A * field2293_a * 4];
		int num = field2292_A / 9 + 2;
		int num2 = field2293_a / 9 + 2;
		float[] array = new float[num * num2];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = base.Ctx.Rng.Method10157_A(0f, 1f);
		}
		float num3 = (field2285_f - field2284_F) / (float)field2292_A;
		float num4 = (field2287_g - field2286_G) / (float)field2293_a;
		for (int j = 0; j < field2293_a; j++)
		{
			for (int k = 0; k < field2292_A; k++)
			{
				float num5 = (float)k / 9f;
				float num6 = (float)j / 9f;
				int num7 = (int)num5;
				int num8 = (int)num6;
				float weight = Mathf.SmoothStep(0f, 1f, num5 - (float)num7);
				float weight2 = Mathf.SmoothStep(0f, 1f, num6 - (float)num8);
				float num9 = Mathf.Lerp(Mathf.Lerp(array[num8 * num + num7], array[num8 * num + num7 + 1], weight), Mathf.Lerp(array[(num8 + 1) * num + num7], array[(num8 + 1) * num + num7 + 1], weight), weight2);
				float num10 = Mathf.Clamp(0.5f + 0.5f * num9 + base.Ctx.Rng.Method10157_A(-0.1f, 0.1f), 0.3f, 1f);
				float num11 = Mathf.Min(Mathf.Min(k, field2292_A - 1 - k), Mathf.Min(j, field2293_a - 1 - j));
				num10 *= Mathf.Clamp((num11 + 0.5f) / 2.5f, 0f, 1f);
				float num12 = field2284_F + ((float)k + 0.5f) * num3;
				float num13 = field2286_G + ((float)j + 0.5f) * num4;
				if (field2283_A.Method2270_A(num12, num13) > field2288_H + 0.0035f)
				{
					num10 = 0f;
				}
				int num14 = j * field2292_A + k;
				field2294_A[num14] = num10;
				field2301_j += num10;
				field2295_A[num14 * 4] = 168;
				field2295_A[num14 * 4 + 1] = 163;
				field2295_A[num14 * 4 + 2] = 154;
				field2295_A[num14 * 4 + 3] = (byte)(num10 * 0.68f * 255f);
			}
		}
		field2300_J = field2301_j;
		field2296_A = Image.CreateFromData(field2292_A, field2293_a, useMipmaps: false, Image.Format.Rgba8, field2295_A);
		field2297_A = ImageTexture.CreateFromImage(field2296_A);
		field2299_A = new StandardMaterial3D
		{
			AlbedoTexture = field2297_A,
			Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
			TextureFilter = BaseMaterial3D.TextureFilterEnum.Linear,
			Roughness = 1f,
			MetallicSpecular = 0f,
			CullMode = BaseMaterial3D.CullModeEnum.Disabled
		};
		float num15 = (field2285_f - field2284_F) * 0.5f;
		float num16 = (field2287_g - field2286_G) * 0.5f;
		Type315_h type315_h = default(Type315_h);
		type315_h.field2487_A = new SurfaceTool();
		type315_h.field2487_A.Begin(Mesh.PrimitiveType.Triangles);
		Method2265_A(0f - num15, 0f - num16, 0f, 0f, ref type315_h);
		Method2265_A(num15, 0f - num16, 1f, 0f, ref type315_h);
		Method2265_A(num15, num16, 1f, 1f, ref type315_h);
		Method2265_A(0f - num15, 0f - num16, 0f, 0f, ref type315_h);
		Method2265_A(num15, num16, 1f, 1f, ref type315_h);
		Method2265_A(0f - num15, num16, 0f, 1f, ref type315_h);
		field2298_A = new MeshInstance3D
		{
			Name = "DustFilm",
			Mesh = type315_h.field2487_A.Commit(null, 0uL),
			MaterialOverride = field2299_A,
			CastShadow = GeometryInstance3D.ShadowCastingSetting.Off
		};
		AddChild(field2298_A, forceReadableName: false, InternalMode.Disabled);
		field2298_A.GlobalPosition = new Vector3((field2284_F + field2285_f) * 0.5f, field2288_H + 0.0007f, (field2286_G + field2287_g) * 0.5f);
	}

	private float Method2238_a(Vector2 P_0)
	{
		float num = (field2285_f - field2284_F) / (float)field2292_A;
		float num2 = (field2287_g - field2286_G) / (float)field2293_a;
		float num3 = (P_0.X - field2284_F) / num;
		float num4 = (P_0.Y - field2286_G) / num2;
		int num5 = Mathf.Max(0, Mathf.FloorToInt(num3 - field2289_h / num));
		int num6 = Mathf.Min(field2292_A - 1, Mathf.CeilToInt(num3 + field2289_h / num));
		int num7 = Mathf.Max(0, Mathf.FloorToInt(num4 - field2289_h / num2));
		int num8 = Mathf.Min(field2293_a - 1, Mathf.CeilToInt(num4 + field2289_h / num2));
		float num9 = 0f;
		for (int i = num7; i <= num8; i++)
		{
			for (int j = num5; j <= num6; j++)
			{
				int num10 = i * field2292_A + j;
				float num11 = field2294_A[num10];
				if (num11 <= 0f)
				{
					continue;
				}
				float num12 = ((float)j + 0.5f - num3) * num;
				float num13 = ((float)i + 0.5f - num4) * num2;
				float num14 = Mathf.Sqrt(num12 * num12 + num13 * num13) / field2289_h;
				if (!(num14 >= 1f))
				{
					float num15 = ((num14 < 0.55f) ? 1f : (1f - Mathf.SmoothStep(0.55f, 1f, num14)));
					float num16 = num11 - 0.22f * num15;
					if (num16 < 0.06f)
					{
						num16 = 0f;
					}
					num9 += num11 - num16;
					field2294_A[num10] = num16;
					field2295_A[num10 * 4 + 3] = (byte)(num16 * 0.68f * 255f);
				}
			}
		}
		if (num9 > 0f)
		{
			field2300_J -= num9;
			field2302_A = true;
		}
		return num9;
	}

	private void Method2239_f()
	{
		if (field2302_A && field2296_A != null)
		{
			field2302_A = false;
			field2296_A.SetData(field2292_A, field2293_a, useMipmaps: false, Image.Format.Rgba8, field2295_A);
			field2297_A.Update(field2296_A);
		}
	}

	public override void Virtual_A(string P_0)
	{
		field2305_a = false;
		field2309_k = 0f;
	}

	public override void Virtual_A(double P_0)
	{
		float num = (float)P_0;
		if (field2283_A == null)
		{
			return;
		}
		field2311_l += num;
		Type86_g right = base.Ctx.Hands.Right;
		if (field2317_o >= 0f)
		{
			field2317_o -= num;
			if (field2299_A != null)
			{
				field2299_A.AlbedoColor = new Color(1f, 1f, 1f, Mathf.MoveToward(field2299_A.AlbedoColor.A, 0f, num * 3.5f));
			}
			Method2242_A(num);
			if (field2317_o < 0f)
			{
				Method5656_A(field2318_P);
			}
			return;
		}
		if (!base.Ctx.ToolOk)
		{
			field2305_a = false;
			field2306_B = false;
			if (field2329_A != null)
			{
				field2329_A.Visible = false;
			}
			foreach (Type302_B item in field2282_A)
			{
				item.field2354_A.field2503_A = false;
			}
			Method2242_A(num);
			return;
		}
		Vector3 vector = Method2228_A(base.Ctx.MouseScreen);
		Vector3 vector2 = base.Ctx.Method637_A(base.Ctx.MouseScreen, field2288_H - base.Ctx.DeskY);
		Vector2 to = new Vector2(vector2.X, vector2.Z);
		bool mouseDown = base.Ctx.MouseDown;
		if (!field2306_B || field2304_a.DistanceTo(to) > 0.12f)
		{
			field2304_a = to;
			field2306_B = true;
			field2305_a = false;
		}
		else
		{
			field2304_a = field2304_a.Lerp(to, Type1078_Z.Method10151_A(26f, num));
		}
		Vector2 vector3 = field2304_a;
		Vector3 vector4 = new Vector3(vector3.X, field2288_H, vector3.Y);
		Vector2 vector5 = base.Ctx.Method638_B(vector4);
		Vector3 vector6 = Method2228_A(vector5);
		bool flag = Method2224_A(vector3.X, vector3.Y, field2289_h) || Method2224_A(vector6.X, vector6.Z, field2289_h * 0.5f);
		if (mouseDown && !field2307_b)
		{
			field2305_a = false;
			field2309_k = 0f;
		}
		field2307_b = mouseDown;
		bool flag2 = mouseDown && flag;
		Vector3 vector7 = ((base.Ctx.Camera != null) ? base.Ctx.Camera.ProjectRayNormal(base.Ctx.MouseScreen) : Vector3.Down);
		right.Method799_A(vector - vector7 * ((flag2 ? 0.0008f : 0.012f) / Mathf.Max(0.3f, 0f - vector7.Y)));
		right.field901_C = (flag2 ? 0.6f : 1f);
		float num2 = (field2305_a ? vector3.DistanceTo(field2303_A) : 0f);
		field2308_K = Mathf.Lerp(field2308_K, num2 / Mathf.Max(num, 0.0001f), Type1078_Z.Method10151_A(20f, num));
		field2310_L = Mathf.Max(200f, base.Ctx.Method640_C(vector4));
		bool flag3 = flag2 && num2 > 1E-05f && field2308_K > 0.02f;
		bool flag4 = false;
		if (flag3)
		{
			flag4 = Method2243_A(field2303_A, vector3, num2, num);
		}
		else
		{
			field2309_k = Mathf.Min(field2309_k, field2289_h * 0.4f);
		}
		field2303_A = vector3;
		field2305_a = true;
		Method2246_A(vector5, flag2, flag3 ? num2 : 0f, num);
		Method2248_B(vector5);
		Method2239_f();
		if (field2329_A != null)
		{
			field2329_A.Visible = flag;
			field2329_A.GlobalPosition = vector6 + Vector3.Up * 0.0012f;
		}
		right.Method798_b();
		if (flag3)
		{
			right.field898_a += Mathf.Sin(field2311_l * 17f) * 5f * Mathf.Clamp(field2308_K / 0.25f, 0f, 1f);
		}
		field2314_N = Mathf.MoveToward(field2314_N, flag3 ? 1f : 0f, num * (flag3 ? 9f : 5f));
		float num3 = Mathf.Clamp(field2308_K / 0.45f, 0f, 1f) * field2314_N;
		field2313_m = Mathf.Lerp(-40f, (flag4 || field2314_N > 0.5f) ? (-7f) : (-14f), Mathf.Sqrt(num3));
		base.Ctx.Method665_a("brush_loop", field2313_m, 0.88f + 0.4f * num3);
		Method2249_A();
		Method2251_a(num);
		if (!field2323_C && base.Elapsed > 100f)
		{
			Method2252_a(true);
		}
	}

	private void Method2242_A(float P_0)
	{
		field2314_N = Mathf.MoveToward(field2314_N, 0f, P_0 * 5f);
		field2313_m = Mathf.MoveToward(field2313_m, -40f, P_0 * 90f);
		base.Ctx.Method665_a("brush_loop", field2313_m);
		field2308_K = 0f;
	}

	private bool Method2243_A(Vector2 P_0, Vector2 P_1, float P_2, float P_3)
	{
		Vector2 vector = (P_1 - P_0) / P_2;
		Vector3 vector2 = new Vector3(vector.X, 0.35f, vector.Y).Normalized();
		float num = field2289_h * 0.4f;
		foreach (Type300_A item in field2280_A)
		{
			if (!item.field2333_A)
			{
				item.field2334_A = base.Ctx.Method638_B(item.field2331_A);
			}
		}
		field2309_k += P_2;
		float num2 = 0f;
		int num3 = 0;
		int num4 = 0;
		while (field2309_k >= num && num4 < 30)
		{
			field2309_k -= num;
			num4++;
			Vector2 vector3 = P_1 - vector * Mathf.Min(field2309_k, P_2);
			num2 += Method2238_a(vector3);
			Vector2 to = base.Ctx.Method638_B(new Vector3(vector3.X, field2288_H, vector3.Y));
			foreach (Type300_A item2 in field2280_A)
			{
				if (!item2.field2333_A && !(item2.field2334_A.DistanceTo(to) > (field2289_h + item2.field2332_A * 0.4f) * field2310_L))
				{
					Method2244_A(item2, vector2);
					num3++;
				}
			}
			foreach (Type301_a item3 in field2281_A)
			{
				if (!item3.field2345_A && !(base.Ctx.Method638_B(item3.field2338_A).DistanceTo(to) > (field2289_h * 0.35f + item3.field2341_A) * field2310_L))
				{
					item3.field2342_a += num;
					while (!item3.field2345_A && item3.field2342_a >= 0.02f)
					{
						item3.field2342_a -= 0.02f;
						Method2245_A(item3, vector2);
					}
				}
			}
		}
		if (num4 >= 30)
		{
			field2309_k = 0f;
		}
		field2312_M -= P_3;
		int num5;
		if (!(num2 > 0.4f))
		{
			num5 = ((num3 > 0) ? 1 : 0);
			if (num5 == 0)
			{
				goto IL_0300;
			}
		}
		else
		{
			num5 = 1;
		}
		if (field2312_M <= 0f)
		{
			field2312_M = 0.05f;
			Vector3 tip = base.Ctx.Hands.Right.Tip;
			base.Ctx.Method662_A(tip + Vector3.Up * 0.002f, (num3 > 0) ? 5 : 3, new Color(0.8f, 0.77f, 0.7f, 0.85f), vector2);
		}
		goto IL_0300;
		IL_0300:
		return (byte)num5 != 0;
	}

	private void Method2244_A(Type300_A P_0, Vector3 P_1)
	{
		P_0.field2333_A = true;
		if (P_0.field2335_A != null && GodotObject.IsInstanceValid(P_0.field2335_A))
		{
			P_0.field2335_A.QueueFree();
		}
		P_0.field2335_A = null;
		MeshInstance3D field2330_A = P_0.field2330_A;
		if (field2330_A != null && GodotObject.IsInstanceValid(field2330_A))
		{
			Tween tween = field2330_A.CreateTween().SetParallel();
			tween.TweenProperty(field2330_A, "global_position", field2330_A.GlobalPosition + P_1 * 0.022f + Vector3.Up * 0.004f, 0.18000000715255737).SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.Out);
			tween.TweenProperty(field2330_A, "scale", field2330_A.Scale * 0.08f, 0.18000000715255737).SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.In);
			tween.Chain().TweenCallback(Callable.From(field2330_A.QueueFree));
		}
	}

	private void Method2245_A(Type301_a P_0, Vector3 P_1)
	{
		P_0.field2343_A++;
		float num = 1f - (float)P_0.field2343_A / (float)P_0.field2344_a;
		P_0.field2346_A.Passes = P_0.field2343_A;
		base.Ctx.Method662_A(P_0.field2338_A + Vector3.Up * 0.002f, 6, new Color(field2279_a.Lightened(0.15f), 0.9f), P_1);
		base.Ctx.Method663_A("qte_hit", -13f, 0.85f + 0.14f * (float)P_0.field2343_A);
		if (P_0.field2343_A >= P_0.field2344_a)
		{
			P_0.field2345_A = true;
			if (P_0.field2336_A != null && GodotObject.IsInstanceValid(P_0.field2336_A))
			{
				P_0.field2336_A.QueueFree();
			}
			if (P_0.field2337_a != null && GodotObject.IsInstanceValid(P_0.field2337_a))
			{
				P_0.field2337_a.QueueFree();
			}
			if (P_0.field2347_A != null && GodotObject.IsInstanceValid(P_0.field2347_A))
			{
				P_0.field2347_A.QueueFree();
			}
			P_0.field2347_A = null;
			P_0.field2346_A.Method2359_A();
			base.Ctx.Method660_A(P_0.field2338_A + Vector3.Up * 0.003f, new Color("#FFF1C2"), 0.02f);
			base.Ctx.Hud.Method922_A(Type870_c.Method6855_b("BERSIH!"), Type1419_p.field13945_F, base.Ctx.Method638_B(P_0.field2338_A) + new Vector2(0f, -92f), 28);
			base.Ctx.Method663_A("qte_perfect", -8f);
		}
		else
		{
			float num2 = 0.45f + 0.55f * num;
			if (P_0.field2336_A != null && GodotObject.IsInstanceValid(P_0.field2336_A))
			{
				P_0.field2336_A.Scale = new Vector3(P_0.field2339_a.X * num2, P_0.field2339_a.Y, P_0.field2339_a.Z * num2);
			}
			if (P_0.field2337_a != null && GodotObject.IsInstanceValid(P_0.field2337_a))
			{
				P_0.field2337_a.Scale = new Vector3(P_0.field2340_B.X * num2 * num, P_0.field2340_B.Y, P_0.field2340_B.Z * num2 * num);
			}
		}
	}

	private void Method2246_A(Vector2 P_0, bool P_1, float P_2, float P_3)
	{
		if (field2319_p > 0f)
		{
			field2319_p -= P_3;
		}
		foreach (Type302_B item in field2282_A)
		{
			bool flag = base.Ctx.Method638_B(item.field2350_A).DistanceTo(P_0) <= (item.field2351_A + field2289_h * 0.5f) * field2310_L;
			item.field2354_A.field2503_A = flag && P_1;
			item.field2354_A.field2504_A = ((flag && P_1) ? (field2308_K / field2290_I) : 0f);
			if (item.field2353_B > 0f)
			{
				item.field2353_B -= P_3;
				if (item.field2353_B <= 0f)
				{
					base.Ctx.Method647_A(item.field2348_A, true, Type1419_p.field13950_h);
				}
			}
			if (flag && P_1 && field2308_K > field2290_I && field2319_p <= 0f)
			{
				item.field2352_a += P_2;
			}
			else
			{
				item.field2352_a = Mathf.Max(0f, item.field2352_a - P_3 * 0.03f);
			}
			if (!(item.field2352_a < 0.012f))
			{
				item.field2352_a = 0f;
				Method2247_A(item);
			}
		}
	}

	private void Method2247_A(Type302_B P_0)
	{
		field2321_B++;
		field2319_p = 1.1f;
		P_0.field2353_B = 0.6f;
		P_0.field2354_A.Method2339_A();
		base.Ctx.Method647_A(P_0.field2348_A, true, Type1419_p.field13947_G);
		base.Ctx.Method656_A(Hit.Miss, null, Type870_c.Method6855_b("PELAN-PELAN!"));
		Method2249_A(true);
	}

	private void Method2248_B(Vector2 P_0)
	{
		foreach (Type301_a item in field2281_A)
		{
			if (!item.field2345_A)
			{
				item.field2346_A.field2520_A = base.Ctx.Method638_B(item.field2338_A).DistanceTo(P_0) <= (field2289_h + item.field2341_A) * field2310_L * 1.6f;
			}
		}
	}

	private void Method2249_A(bool P_0 = false)
	{
		int num = field2280_A.Count((Type300_A type300_A) => type300_A.field2333_A);
		float num2 = ((field2280_A.Count == 0) ? 1f : ((float)num / (float)field2280_A.Count));
		float num3 = ((field2301_j <= 0.001f) ? 1f : Mathf.Clamp((1f - field2300_J / field2301_j) / 0.9f, 0f, 1f));
		float num4 = ((field2281_A.Count == 0) ? 1f : ((float)field2281_A.Sum((Type301_a type301_a) => Mathf.Min(type301_a.field2343_A, type301_a.field2344_a)) / (float)field2281_A.Sum((Type301_a type301_a) => type301_a.field2344_a)));
		float num5 = ((field2281_A.Count == 0) ? 0f : 0.2f);
		field2315_n = Mathf.Clamp((0.45f * num2 + 0.35f * num3 + num5 * num4) / (0.79999995f + num5), 0f, 1f);
		if (field2328_A != null)
		{
			field2328_A.Value = field2315_n;
		}
		if (!field2324_c && num2 >= 0.999f && num3 >= 0.999f)
		{
			field2324_c = true;
			base.Ctx.Hud.Method884_A(0);
		}
		if (!field2325_D && field2281_A.Count > 0 && field2281_A.All((Type301_a type301_a) => type301_a.field2345_A))
		{
			field2325_D = true;
			base.Ctx.Hud.Method884_A(1);
		}
		int num6 = Mathf.FloorToInt(field2315_n * 100f + 0.001f);
		if (P_0 || num6 != Mathf.RoundToInt(field2316_O))
		{
			field2316_O = num6;
			Color color = ((field2315_n >= 0.95f) ? Type1419_p.field13945_F : Type1419_p.field13943_E);
			base.Ctx.Hud.Method918_b(Method2250_A(num6 + "%", color));
		}
		int num7 = num6 / 25;
		if (num7 > field2322_b && num6 < 95)
		{
			field2322_b = num7;
			field2328_A?.Method2322_A();
			base.Ctx.Method663_A("qte_hit", -12f, 1f + 0.1f * (float)num7);
		}
		if (!field2323_C && field2315_n >= 0.95f)
		{
			Method2252_a(false);
		}
	}

	private string Method2250_A(string P_0, Color P_1)
	{
		if (field2321_B <= 0)
		{
			return Type870_c.Method6859_A("Kebersihan: {0}", BenchHud.Method874_A(P_0, P_1));
		}
		return Type870_c.Method6859_A("Kebersihan: {0}   ·   Terlalu kasar: {1}", BenchHud.Method874_A(P_0, P_1), BenchHud.Method874_A(field2321_B + "x", Type1419_p.field13947_G));
	}

	private void Method2251_a(float P_0)
	{
		if (field2323_C)
		{
			return;
		}
		if (!field2326_d && (field2315_n >= 0.8f || base.Elapsed > field2291_i * 0.9f))
		{
			field2326_d = true;
			foreach (Type300_A item in field2280_A.Where((Type300_A type300_A) => !type300_A.field2333_A))
			{
				item.field2335_A = base.Ctx.Method650_A(item.field2331_A + Vector3.Up * 0.001f, Mathf.Max(0.0065f, item.field2332_A * 1.5f));
			}
			foreach (Type301_a item2 in field2281_A.Where((Type301_a type301_a) => !type301_a.field2345_A))
			{
				item2.field2347_A = base.Ctx.Method650_A(item2.field2338_A + Vector3.Up * 0.001f, item2.field2341_A * 1.7f, field2278_A.Lightened(0.25f));
			}
		}
		if (!field2327_E && !(base.Elapsed < 7f) && !(field2315_n > 0.03f))
		{
			field2320_Q += P_0;
			if (!(field2320_Q < 0.5f))
			{
				field2327_E = true;
				base.Ctx.Method655_A(Type1076_Y.Method10137_a(Type870_c.Method6855_b("Tahan LMB lalu sapukan kuas")), Type1419_p.field13943_E, new Vector3((field2284_F + field2285_f) * 0.5f, field2288_H, (field2286_G + field2287_g) * 0.5f), 30);
			}
		}
	}

	private void Method2252_a(bool P_0)
	{
		if (field2323_C)
		{
			return;
		}
		field2323_C = true;
		float num = 1f - Method5672_a(field2291_i, 0.3f) - 0.08f * (float)field2321_B;
		if (P_0)
		{
			num = Mathf.Min(num, 0.3f + 0.3f * field2315_n);
		}
		field2318_P = Mathf.Clamp(num, 0.15f, 1f);
		field2317_o = 1f;
		Type86_g right = base.Ctx.Hands.Right;
		right.Method800_a(0.03f);
		right.field901_C = 1f;
		if (field2329_A != null)
		{
			field2329_A.Visible = false;
		}
		foreach (Type302_B item in field2282_A)
		{
			item.field2354_A.field2503_A = false;
			base.Ctx.Hud.Method897_A(item.field2354_A);
			base.Ctx.Method647_A(item.field2348_A, false);
			if (item.field2349_a != null && GodotObject.IsInstanceValid(item.field2349_a))
			{
				item.field2349_a.QueueFree();
			}
			item.field2349_a = null;
		}
		Vector3 vector = new Vector3(0.2f, 1f, -0.2f).Normalized();
		foreach (Type300_A item2 in field2280_A.Where((Type300_A type300_A) => !type300_A.field2333_A))
		{
			Method2244_A(item2, vector);
			base.Ctx.Method662_A(item2.field2331_A, 3, new Color(0.8f, 0.77f, 0.7f, 0.8f));
		}
		foreach (Type301_a item3 in field2281_A.Where((Type301_a type301_a) => !type301_a.field2345_A))
		{
			item3.field2345_A = true;
			item3.field2346_A.Method2359_A();
			if (item3.field2336_A != null && GodotObject.IsInstanceValid(item3.field2336_A))
			{
				item3.field2336_A.QueueFree();
			}
			if (item3.field2337_a != null && GodotObject.IsInstanceValid(item3.field2337_a))
			{
				item3.field2337_a.QueueFree();
			}
			if (item3.field2347_A != null && GodotObject.IsInstanceValid(item3.field2347_A))
			{
				item3.field2347_A.QueueFree();
			}
		}
		base.Ctx.Hud.Method919_C(null);
		if (P_0)
		{
			base.Ctx.Hud.Method915_a(Type870_c.Method6855_b("SUDAH CUKUP"), Type1419_p.field13943_E);
			base.Ctx.Method663_A("ui_confirm", -6f);
			return;
		}
		field2315_n = 1f;
		if (field2328_A != null)
		{
			field2328_A.Value = 1f;
			field2328_A.Method2322_A();
		}
		base.Ctx.Hud.Method884_A(0);
		if (field2281_A.Count > 0)
		{
			base.Ctx.Hud.Method884_A(1);
		}
		base.Ctx.Hud.Method918_b(Method2250_A("100%", Type1419_p.field13945_F));
		Vector3 value = new Vector3((field2284_F + field2285_f) * 0.5f, field2288_H + 0.004f, (field2286_G + field2287_g) * 0.5f);
		base.Ctx.Method656_A((!(field2318_P >= 0.92f)) ? ((field2318_P >= 0.78f) ? Hit.Good : Hit.Ok) : Hit.Perfect, value, Type870_c.Method6855_b("KINCLONG!"));
		base.Ctx.Method663_A("sweep", -9f, 1.25f);
		Tween tween = CreateTween();
		for (int num2 = 0; num2 < 5; num2++)
		{
			Vector3 field2488_A = new Vector3(Mathf.Lerp(field2284_F, field2285_f, 0.12f + 0.19f * (float)num2), field2288_H + 0.006f, Mathf.Lerp(field2286_G, field2287_g, (num2 % 2 == 0) ? 0.3f : 0.7f));
			tween.TweenCallback(Callable.From(delegate
			{
				base.Ctx.Method660_A(field2488_A, new Color("#FFF6D8"), 0.026f);
			}));
			tween.TweenInterval(0.09);
		}
	}

	public override void Virtual_a()
	{
		if (field2298_A != null && GodotObject.IsInstanceValid(field2298_A))
		{
			field2298_A.QueueFree();
		}
		field2298_A = null;
		foreach (Type302_B item in field2282_A)
		{
			if (GodotObject.IsInstanceValid(item.field2348_A))
			{
				base.Ctx.Method647_A(item.field2348_A, false);
			}
		}
		Type86_g right = base.Ctx.Hands.Right;
		right.field901_C = 1f;
		right.Method798_b();
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(32)
		{
			new MethodInfo(Type304_C.field2363_A, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type304_C.field2364_a, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type304_C.field2365_B, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type304_C.field2366_b, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "i", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type304_C.field2367_C, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type304_C.field2368_c, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "x", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "z", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "grow", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type304_C.field2369_D, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type304_C.field2370_d, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type304_C.field2371_E, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type304_C.field2372_e, new PropertyInfo(Variant.Type.Vector3, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "screen", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type304_C.field2373_F, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type304_C.field2374_f, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "a", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector3, "b", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type304_C.field2375_G, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "node", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Node3D"), exported: false)
			}, null),
			new MethodInfo(Type304_C.field2376_g, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type304_C.field2377_H, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "radius", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Int, "need", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type304_C.field2378_h, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "x", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "z", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "r", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type304_C.field2379_I, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type304_C.field2380_i, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "x", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "z", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "r", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "surfaceY", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type304_C.field2381_J, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type304_C.field2382_j, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "q", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type304_C.field2383_K, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type304_C.field2384_k, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "toolId", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type304_C.field2385_L, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "dt", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type304_C.field2386_l, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type304_C.field2387_M, new PropertyInfo(Variant.Type.Bool, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "a", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Vector2, "b", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "moved", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type304_C.field2388_m, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "tipScreen", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Bool, "touching", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "moved", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type304_C.field2389_N, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector2, "tipScreen", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type304_C.field2390_n, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "force", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type304_C.field2391_O, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "percent", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "col", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type304_C.field2392_o, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "d", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type304_C.field2393_P, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "timedOut", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type304_C.field2394_p, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type304_C.field2363_A && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Vector3>(Method2212_A(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type304_C.field2364_a && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method2213_a(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type304_C.field2365_B && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Vector3>(Method2214_B(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type304_C.field2366_b && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method2215_b(VariantUtils.ConvertTo<int>(in P_1[0])));
			return true;
		}
		if (method == Type304_C.field2367_C && P_1.Count == 0)
		{
			Virtual_A();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type304_C.field2368_c && P_1.Count == 3)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method2224_A(VariantUtils.ConvertTo<float>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2])));
			return true;
		}
		if (method == Type304_C.field2369_D && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method2225_C());
			return true;
		}
		if (method == Type304_C.field2370_d && P_1.Count == 0)
		{
			Method2226_c();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type304_C.field2371_E && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method2227_D());
			return true;
		}
		if (method == Type304_C.field2372_e && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<Vector3>(Method2228_A(VariantUtils.ConvertTo<Vector2>(in P_1[0])));
			return true;
		}
		if (method == Type304_C.field2373_F && P_1.Count == 0)
		{
			Method2229_d();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type304_C.field2374_f && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method2230_A(VariantUtils.ConvertTo<Vector3>(in P_1[0]), VariantUtils.ConvertTo<Vector3>(in P_1[1])));
			return true;
		}
		if (method == Type304_C.field2375_G && P_1.Count == 1)
		{
			Method2231_A(VariantUtils.ConvertTo<Node3D>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type304_C.field2376_g && P_1.Count == 0)
		{
			Method2232_E();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type304_C.field2377_H && P_1.Count == 3)
		{
			Method2233_A(VariantUtils.ConvertTo<Vector3>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<int>(in P_1[2]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type304_C.field2378_h && P_1.Count == 3)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method2234_a(VariantUtils.ConvertTo<float>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2])));
			return true;
		}
		if (method == Type304_C.field2379_I && P_1.Count == 0)
		{
			Method2235_e();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type304_C.field2380_i && P_1.Count == 4)
		{
			Method2236_A(VariantUtils.ConvertTo<float>(in P_1[0]), VariantUtils.ConvertTo<float>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]), VariantUtils.ConvertTo<float>(in P_1[3]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type304_C.field2381_J && P_1.Count == 0)
		{
			Method2237_F();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type304_C.field2382_j && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method2238_a(VariantUtils.ConvertTo<Vector2>(in P_1[0])));
			return true;
		}
		if (method == Type304_C.field2383_K && P_1.Count == 0)
		{
			Method2239_f();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type304_C.field2384_k && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<string>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type304_C.field2385_L && P_1.Count == 1)
		{
			Virtual_A(VariantUtils.ConvertTo<double>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type304_C.field2386_l && P_1.Count == 1)
		{
			Method2242_A(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type304_C.field2387_M && P_1.Count == 4)
		{
			P_2 = VariantUtils.CreateFrom<bool>(Method2243_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<Vector2>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]), VariantUtils.ConvertTo<float>(in P_1[3])));
			return true;
		}
		if (method == Type304_C.field2388_m && P_1.Count == 4)
		{
			Method2246_A(VariantUtils.ConvertTo<Vector2>(in P_1[0]), VariantUtils.ConvertTo<bool>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]), VariantUtils.ConvertTo<float>(in P_1[3]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type304_C.field2389_N && P_1.Count == 1)
		{
			Method2248_B(VariantUtils.ConvertTo<Vector2>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type304_C.field2390_n && P_1.Count == 1)
		{
			Method2249_A(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type304_C.field2391_O && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method2250_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<Color>(in P_1[1])));
			return true;
		}
		if (method == Type304_C.field2392_o && P_1.Count == 1)
		{
			Method2251_a(VariantUtils.ConvertTo<float>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type304_C.field2393_P && P_1.Count == 1)
		{
			Method2252_a(VariantUtils.ConvertTo<bool>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type304_C.field2394_p && P_1.Count == 0)
		{
			Virtual_a();
			P_2 = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method2256_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type304_C.field2374_f && P_1.Count == 2)
		{
			P_2 = VariantUtils.CreateFrom<float>(Method2230_A(VariantUtils.ConvertTo<Vector3>(in P_1[0]), VariantUtils.ConvertTo<Vector3>(in P_1[1])));
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type304_C.field2363_A)
		{
			return true;
		}
		if (method == Type304_C.field2364_a)
		{
			return true;
		}
		if (method == Type304_C.field2365_B)
		{
			return true;
		}
		if (method == Type304_C.field2366_b)
		{
			return true;
		}
		if (method == Type304_C.field2367_C)
		{
			return true;
		}
		if (method == Type304_C.field2368_c)
		{
			return true;
		}
		if (method == Type304_C.field2369_D)
		{
			return true;
		}
		if (method == Type304_C.field2370_d)
		{
			return true;
		}
		if (method == Type304_C.field2371_E)
		{
			return true;
		}
		if (method == Type304_C.field2372_e)
		{
			return true;
		}
		if (method == Type304_C.field2373_F)
		{
			return true;
		}
		if (method == Type304_C.field2374_f)
		{
			return true;
		}
		if (method == Type304_C.field2375_G)
		{
			return true;
		}
		if (method == Type304_C.field2376_g)
		{
			return true;
		}
		if (method == Type304_C.field2377_H)
		{
			return true;
		}
		if (method == Type304_C.field2378_h)
		{
			return true;
		}
		if (method == Type304_C.field2379_I)
		{
			return true;
		}
		if (method == Type304_C.field2380_i)
		{
			return true;
		}
		if (method == Type304_C.field2381_J)
		{
			return true;
		}
		if (method == Type304_C.field2382_j)
		{
			return true;
		}
		if (method == Type304_C.field2383_K)
		{
			return true;
		}
		if (method == Type304_C.field2384_k)
		{
			return true;
		}
		if (method == Type304_C.field2385_L)
		{
			return true;
		}
		if (method == Type304_C.field2386_l)
		{
			return true;
		}
		if (method == Type304_C.field2387_M)
		{
			return true;
		}
		if (method == Type304_C.field2388_m)
		{
			return true;
		}
		if (method == Type304_C.field2389_N)
		{
			return true;
		}
		if (method == Type304_C.field2390_n)
		{
			return true;
		}
		if (method == Type304_C.field2391_O)
		{
			return true;
		}
		if (method == Type304_C.field2392_o)
		{
			return true;
		}
		if (method == Type304_C.field2393_P)
		{
			return true;
		}
		if (method == Type304_C.field2394_p)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type305_c.field2409_H)
		{
			field2284_F = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type305_c.field2410_h)
		{
			field2285_f = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type305_c.field2411_I)
		{
			field2286_G = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type305_c.field2412_i)
		{
			field2287_g = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type305_c.field2413_J)
		{
			field2288_H = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type305_c.field2414_j)
		{
			field2289_h = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type305_c.field2415_K)
		{
			field2290_I = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type305_c.field2416_k)
		{
			field2291_i = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type305_c.field2417_L)
		{
			field2292_A = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type305_c.field2418_l)
		{
			field2293_a = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type305_c.field2419_M)
		{
			field2294_A = VariantUtils.ConvertTo<float[]>(in value);
			return true;
		}
		if (name == Type305_c.field2420_m)
		{
			field2295_A = VariantUtils.ConvertTo<byte[]>(in value);
			return true;
		}
		if (name == Type305_c.field2421_N)
		{
			field2296_A = VariantUtils.ConvertTo<Image>(in value);
			return true;
		}
		if (name == Type305_c.field2422_n)
		{
			field2297_A = VariantUtils.ConvertTo<ImageTexture>(in value);
			return true;
		}
		if (name == Type305_c.field2423_O)
		{
			field2298_A = VariantUtils.ConvertTo<MeshInstance3D>(in value);
			return true;
		}
		if (name == Type305_c.field2424_o)
		{
			field2299_A = VariantUtils.ConvertTo<StandardMaterial3D>(in value);
			return true;
		}
		if (name == Type305_c.field2425_P)
		{
			field2300_J = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type305_c.field2426_p)
		{
			field2301_j = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type305_c.field2427_Q)
		{
			field2302_A = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type305_c.field2428_q)
		{
			field2303_A = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == Type305_c.field2429_R)
		{
			field2304_a = VariantUtils.ConvertTo<Vector2>(in value);
			return true;
		}
		if (name == Type305_c.field2430_r)
		{
			field2305_a = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type305_c.field2431_S)
		{
			field2306_B = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type305_c.field2432_s)
		{
			field2307_b = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type305_c.field2433_T)
		{
			field2308_K = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type305_c.field2434_t)
		{
			field2309_k = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type305_c.field2435_U)
		{
			field2310_L = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type305_c.field2436_u)
		{
			field2311_l = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type305_c.field2437_V)
		{
			field2312_M = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type305_c.field2438_v)
		{
			field2313_m = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type305_c.field2439_W)
		{
			field2314_N = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type305_c.field2440_w)
		{
			field2315_n = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type305_c.field2441_X)
		{
			field2316_O = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type305_c.field2442_x)
		{
			field2317_o = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type305_c.field2443_Y)
		{
			field2318_P = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type305_c.field2444_y)
		{
			field2319_p = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type305_c.field2445_Z)
		{
			field2320_Q = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == Type305_c.field2446_z)
		{
			field2321_B = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type305_c.field2447_aA)
		{
			field2322_b = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == Type305_c.field2448_aa)
		{
			field2323_C = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type305_c.field2449_aB)
		{
			field2324_c = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type305_c.field2450_ab)
		{
			field2325_D = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type305_c.field2451_aC)
		{
			field2326_d = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type305_c.field2452_ac)
		{
			field2327_E = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == Type305_c.field2453_aD)
		{
			field2328_A = VariantUtils.ConvertTo<Type317_Y>(in value);
			return true;
		}
		if (name == Type305_c.field2454_ad)
		{
			field2329_A = VariantUtils.ConvertTo<Node3D>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		float from;
		if (name == Type305_c.field2395_A)
		{
			from = Cleanliness;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		int from2;
		if (name == Type305_c.field2396_a)
		{
			from2 = Warnings;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type305_c.field2397_B)
		{
			from2 = ClumpsLeft;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type305_c.field2398_b)
		{
			from2 = StainsLeft;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type305_c.field2399_C)
		{
			from2 = StainCount;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		if (name == Type305_c.field2400_c)
		{
			from2 = FragileCount;
			value = VariantUtils.CreateFrom(in from2);
			return true;
		}
		Vector3 from3;
		if (name == Type305_c.field2401_D)
		{
			from3 = BoardMin;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type305_c.field2402_d)
		{
			from3 = BoardMax;
			value = VariantUtils.CreateFrom(in from3);
			return true;
		}
		if (name == Type305_c.field2403_E)
		{
			from = BrushRadius;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type305_c.field2404_e)
		{
			from = SpeedLimit;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type305_c.field2405_F)
		{
			from = BrushSpeed;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type305_c.field2406_f)
		{
			from = Par;
			value = VariantUtils.CreateFrom(in from);
			return true;
		}
		if (name == Type305_c.field2407_G)
		{
			value = VariantUtils.CreateFrom<bool>(Done);
			return true;
		}
		if (name == Type305_c.field2408_g)
		{
			value = VariantUtils.CreateFrom<Control>(Meter);
			return true;
		}
		if (name == Type305_c.field2409_H)
		{
			value = VariantUtils.CreateFrom(in field2284_F);
			return true;
		}
		if (name == Type305_c.field2410_h)
		{
			value = VariantUtils.CreateFrom(in field2285_f);
			return true;
		}
		if (name == Type305_c.field2411_I)
		{
			value = VariantUtils.CreateFrom(in field2286_G);
			return true;
		}
		if (name == Type305_c.field2412_i)
		{
			value = VariantUtils.CreateFrom(in field2287_g);
			return true;
		}
		if (name == Type305_c.field2413_J)
		{
			value = VariantUtils.CreateFrom(in field2288_H);
			return true;
		}
		if (name == Type305_c.field2414_j)
		{
			value = VariantUtils.CreateFrom(in field2289_h);
			return true;
		}
		if (name == Type305_c.field2415_K)
		{
			value = VariantUtils.CreateFrom(in field2290_I);
			return true;
		}
		if (name == Type305_c.field2416_k)
		{
			value = VariantUtils.CreateFrom(in field2291_i);
			return true;
		}
		if (name == Type305_c.field2417_L)
		{
			value = VariantUtils.CreateFrom(in field2292_A);
			return true;
		}
		if (name == Type305_c.field2418_l)
		{
			value = VariantUtils.CreateFrom(in field2293_a);
			return true;
		}
		if (name == Type305_c.field2419_M)
		{
			value = VariantUtils.CreateFrom(in field2294_A);
			return true;
		}
		if (name == Type305_c.field2420_m)
		{
			value = VariantUtils.CreateFrom(in field2295_A);
			return true;
		}
		if (name == Type305_c.field2421_N)
		{
			value = VariantUtils.CreateFrom(in field2296_A);
			return true;
		}
		if (name == Type305_c.field2422_n)
		{
			value = VariantUtils.CreateFrom(in field2297_A);
			return true;
		}
		if (name == Type305_c.field2423_O)
		{
			value = VariantUtils.CreateFrom(in field2298_A);
			return true;
		}
		if (name == Type305_c.field2424_o)
		{
			value = VariantUtils.CreateFrom(in field2299_A);
			return true;
		}
		if (name == Type305_c.field2425_P)
		{
			value = VariantUtils.CreateFrom(in field2300_J);
			return true;
		}
		if (name == Type305_c.field2426_p)
		{
			value = VariantUtils.CreateFrom(in field2301_j);
			return true;
		}
		if (name == Type305_c.field2427_Q)
		{
			value = VariantUtils.CreateFrom(in field2302_A);
			return true;
		}
		if (name == Type305_c.field2428_q)
		{
			value = VariantUtils.CreateFrom(in field2303_A);
			return true;
		}
		if (name == Type305_c.field2429_R)
		{
			value = VariantUtils.CreateFrom(in field2304_a);
			return true;
		}
		if (name == Type305_c.field2430_r)
		{
			value = VariantUtils.CreateFrom(in field2305_a);
			return true;
		}
		if (name == Type305_c.field2431_S)
		{
			value = VariantUtils.CreateFrom(in field2306_B);
			return true;
		}
		if (name == Type305_c.field2432_s)
		{
			value = VariantUtils.CreateFrom(in field2307_b);
			return true;
		}
		if (name == Type305_c.field2433_T)
		{
			value = VariantUtils.CreateFrom(in field2308_K);
			return true;
		}
		if (name == Type305_c.field2434_t)
		{
			value = VariantUtils.CreateFrom(in field2309_k);
			return true;
		}
		if (name == Type305_c.field2435_U)
		{
			value = VariantUtils.CreateFrom(in field2310_L);
			return true;
		}
		if (name == Type305_c.field2436_u)
		{
			value = VariantUtils.CreateFrom(in field2311_l);
			return true;
		}
		if (name == Type305_c.field2437_V)
		{
			value = VariantUtils.CreateFrom(in field2312_M);
			return true;
		}
		if (name == Type305_c.field2438_v)
		{
			value = VariantUtils.CreateFrom(in field2313_m);
			return true;
		}
		if (name == Type305_c.field2439_W)
		{
			value = VariantUtils.CreateFrom(in field2314_N);
			return true;
		}
		if (name == Type305_c.field2440_w)
		{
			value = VariantUtils.CreateFrom(in field2315_n);
			return true;
		}
		if (name == Type305_c.field2441_X)
		{
			value = VariantUtils.CreateFrom(in field2316_O);
			return true;
		}
		if (name == Type305_c.field2442_x)
		{
			value = VariantUtils.CreateFrom(in field2317_o);
			return true;
		}
		if (name == Type305_c.field2443_Y)
		{
			value = VariantUtils.CreateFrom(in field2318_P);
			return true;
		}
		if (name == Type305_c.field2444_y)
		{
			value = VariantUtils.CreateFrom(in field2319_p);
			return true;
		}
		if (name == Type305_c.field2445_Z)
		{
			value = VariantUtils.CreateFrom(in field2320_Q);
			return true;
		}
		if (name == Type305_c.field2446_z)
		{
			value = VariantUtils.CreateFrom(in field2321_B);
			return true;
		}
		if (name == Type305_c.field2447_aA)
		{
			value = VariantUtils.CreateFrom(in field2322_b);
			return true;
		}
		if (name == Type305_c.field2448_aa)
		{
			value = VariantUtils.CreateFrom(in field2323_C);
			return true;
		}
		if (name == Type305_c.field2449_aB)
		{
			value = VariantUtils.CreateFrom(in field2324_c);
			return true;
		}
		if (name == Type305_c.field2450_ab)
		{
			value = VariantUtils.CreateFrom(in field2325_D);
			return true;
		}
		if (name == Type305_c.field2451_aC)
		{
			value = VariantUtils.CreateFrom(in field2326_d);
			return true;
		}
		if (name == Type305_c.field2452_ac)
		{
			value = VariantUtils.CreateFrom(in field2327_E);
			return true;
		}
		if (name == Type305_c.field2453_aD)
		{
			value = VariantUtils.CreateFrom(in field2328_A);
			return true;
		}
		if (name == Type305_c.field2454_ad)
		{
			value = VariantUtils.CreateFrom(in field2329_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal new static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, Type305_c.field2409_H, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type305_c.field2410_h, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type305_c.field2411_I, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type305_c.field2412_i, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type305_c.field2413_J, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type305_c.field2414_j, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type305_c.field2415_K, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type305_c.field2416_k, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type305_c.field2417_L, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type305_c.field2418_l, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.PackedFloat32Array, Type305_c.field2419_M, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.PackedByteArray, Type305_c.field2420_m, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type305_c.field2421_N, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type305_c.field2422_n, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type305_c.field2423_O, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type305_c.field2424_o, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type305_c.field2425_P, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type305_c.field2426_p, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type305_c.field2427_Q, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type305_c.field2428_q, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector2, Type305_c.field2429_R, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type305_c.field2430_r, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type305_c.field2431_S, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type305_c.field2432_s, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type305_c.field2433_T, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type305_c.field2434_t, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type305_c.field2435_U, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type305_c.field2436_u, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type305_c.field2437_V, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type305_c.field2438_v, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type305_c.field2439_W, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type305_c.field2440_w, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type305_c.field2441_X, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type305_c.field2442_x, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type305_c.field2443_Y, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type305_c.field2444_y, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type305_c.field2445_Z, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type305_c.field2446_z, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type305_c.field2447_aA, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type305_c.field2448_aa, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type305_c.field2449_aB, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type305_c.field2450_ab, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type305_c.field2451_aC, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type305_c.field2452_ac, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type305_c.field2453_aD, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type305_c.field2454_ad, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type305_c.field2395_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type305_c.field2396_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type305_c.field2397_B, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type305_c.field2398_b, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type305_c.field2399_C, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, Type305_c.field2400_c, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type305_c.field2401_D, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Vector3, Type305_c.field2402_d, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type305_c.field2403_E, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type305_c.field2404_e, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type305_c.field2405_F, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, Type305_c.field2406_f, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Bool, Type305_c.field2407_G, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type305_c.field2408_g, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type305_c.field2409_H, Variant.From(in field2284_F));
		P_0.AddProperty(Type305_c.field2410_h, Variant.From(in field2285_f));
		P_0.AddProperty(Type305_c.field2411_I, Variant.From(in field2286_G));
		P_0.AddProperty(Type305_c.field2412_i, Variant.From(in field2287_g));
		P_0.AddProperty(Type305_c.field2413_J, Variant.From(in field2288_H));
		P_0.AddProperty(Type305_c.field2414_j, Variant.From(in field2289_h));
		P_0.AddProperty(Type305_c.field2415_K, Variant.From(in field2290_I));
		P_0.AddProperty(Type305_c.field2416_k, Variant.From(in field2291_i));
		P_0.AddProperty(Type305_c.field2417_L, Variant.From(in field2292_A));
		P_0.AddProperty(Type305_c.field2418_l, Variant.From(in field2293_a));
		P_0.AddProperty(Type305_c.field2419_M, Variant.From(in field2294_A));
		P_0.AddProperty(Type305_c.field2420_m, Variant.From(in field2295_A));
		P_0.AddProperty(Type305_c.field2421_N, Variant.From(in field2296_A));
		P_0.AddProperty(Type305_c.field2422_n, Variant.From(in field2297_A));
		P_0.AddProperty(Type305_c.field2423_O, Variant.From(in field2298_A));
		P_0.AddProperty(Type305_c.field2424_o, Variant.From(in field2299_A));
		P_0.AddProperty(Type305_c.field2425_P, Variant.From(in field2300_J));
		P_0.AddProperty(Type305_c.field2426_p, Variant.From(in field2301_j));
		P_0.AddProperty(Type305_c.field2427_Q, Variant.From(in field2302_A));
		P_0.AddProperty(Type305_c.field2428_q, Variant.From(in field2303_A));
		P_0.AddProperty(Type305_c.field2429_R, Variant.From(in field2304_a));
		P_0.AddProperty(Type305_c.field2430_r, Variant.From(in field2305_a));
		P_0.AddProperty(Type305_c.field2431_S, Variant.From(in field2306_B));
		P_0.AddProperty(Type305_c.field2432_s, Variant.From(in field2307_b));
		P_0.AddProperty(Type305_c.field2433_T, Variant.From(in field2308_K));
		P_0.AddProperty(Type305_c.field2434_t, Variant.From(in field2309_k));
		P_0.AddProperty(Type305_c.field2435_U, Variant.From(in field2310_L));
		P_0.AddProperty(Type305_c.field2436_u, Variant.From(in field2311_l));
		P_0.AddProperty(Type305_c.field2437_V, Variant.From(in field2312_M));
		P_0.AddProperty(Type305_c.field2438_v, Variant.From(in field2313_m));
		P_0.AddProperty(Type305_c.field2439_W, Variant.From(in field2314_N));
		P_0.AddProperty(Type305_c.field2440_w, Variant.From(in field2315_n));
		P_0.AddProperty(Type305_c.field2441_X, Variant.From(in field2316_O));
		P_0.AddProperty(Type305_c.field2442_x, Variant.From(in field2317_o));
		P_0.AddProperty(Type305_c.field2443_Y, Variant.From(in field2318_P));
		P_0.AddProperty(Type305_c.field2444_y, Variant.From(in field2319_p));
		P_0.AddProperty(Type305_c.field2445_Z, Variant.From(in field2320_Q));
		P_0.AddProperty(Type305_c.field2446_z, Variant.From(in field2321_B));
		P_0.AddProperty(Type305_c.field2447_aA, Variant.From(in field2322_b));
		P_0.AddProperty(Type305_c.field2448_aa, Variant.From(in field2323_C));
		P_0.AddProperty(Type305_c.field2449_aB, Variant.From(in field2324_c));
		P_0.AddProperty(Type305_c.field2450_ab, Variant.From(in field2325_D));
		P_0.AddProperty(Type305_c.field2451_aC, Variant.From(in field2326_d));
		P_0.AddProperty(Type305_c.field2452_ac, Variant.From(in field2327_E));
		P_0.AddProperty(Type305_c.field2453_aD, Variant.From(in field2328_A));
		P_0.AddProperty(Type305_c.field2454_ad, Variant.From(in field2329_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type305_c.field2409_H, out var value))
		{
			field2284_F = value.As<float>();
		}
		if (P_0.TryGetProperty(Type305_c.field2410_h, out var value2))
		{
			field2285_f = value2.As<float>();
		}
		if (P_0.TryGetProperty(Type305_c.field2411_I, out var value3))
		{
			field2286_G = value3.As<float>();
		}
		if (P_0.TryGetProperty(Type305_c.field2412_i, out var value4))
		{
			field2287_g = value4.As<float>();
		}
		if (P_0.TryGetProperty(Type305_c.field2413_J, out var value5))
		{
			field2288_H = value5.As<float>();
		}
		if (P_0.TryGetProperty(Type305_c.field2414_j, out var value6))
		{
			field2289_h = value6.As<float>();
		}
		if (P_0.TryGetProperty(Type305_c.field2415_K, out var value7))
		{
			field2290_I = value7.As<float>();
		}
		if (P_0.TryGetProperty(Type305_c.field2416_k, out var value8))
		{
			field2291_i = value8.As<float>();
		}
		if (P_0.TryGetProperty(Type305_c.field2417_L, out var value9))
		{
			field2292_A = value9.As<int>();
		}
		if (P_0.TryGetProperty(Type305_c.field2418_l, out var value10))
		{
			field2293_a = value10.As<int>();
		}
		if (P_0.TryGetProperty(Type305_c.field2419_M, out var value11))
		{
			field2294_A = value11.As<float[]>();
		}
		if (P_0.TryGetProperty(Type305_c.field2420_m, out var value12))
		{
			field2295_A = value12.As<byte[]>();
		}
		if (P_0.TryGetProperty(Type305_c.field2421_N, out var value13))
		{
			field2296_A = value13.As<Image>();
		}
		if (P_0.TryGetProperty(Type305_c.field2422_n, out var value14))
		{
			field2297_A = value14.As<ImageTexture>();
		}
		if (P_0.TryGetProperty(Type305_c.field2423_O, out var value15))
		{
			field2298_A = value15.As<MeshInstance3D>();
		}
		if (P_0.TryGetProperty(Type305_c.field2424_o, out var value16))
		{
			field2299_A = value16.As<StandardMaterial3D>();
		}
		if (P_0.TryGetProperty(Type305_c.field2425_P, out var value17))
		{
			field2300_J = value17.As<float>();
		}
		if (P_0.TryGetProperty(Type305_c.field2426_p, out var value18))
		{
			field2301_j = value18.As<float>();
		}
		if (P_0.TryGetProperty(Type305_c.field2427_Q, out var value19))
		{
			field2302_A = value19.As<bool>();
		}
		if (P_0.TryGetProperty(Type305_c.field2428_q, out var value20))
		{
			field2303_A = value20.As<Vector2>();
		}
		if (P_0.TryGetProperty(Type305_c.field2429_R, out var value21))
		{
			field2304_a = value21.As<Vector2>();
		}
		if (P_0.TryGetProperty(Type305_c.field2430_r, out var value22))
		{
			field2305_a = value22.As<bool>();
		}
		if (P_0.TryGetProperty(Type305_c.field2431_S, out var value23))
		{
			field2306_B = value23.As<bool>();
		}
		if (P_0.TryGetProperty(Type305_c.field2432_s, out var value24))
		{
			field2307_b = value24.As<bool>();
		}
		if (P_0.TryGetProperty(Type305_c.field2433_T, out var value25))
		{
			field2308_K = value25.As<float>();
		}
		if (P_0.TryGetProperty(Type305_c.field2434_t, out var value26))
		{
			field2309_k = value26.As<float>();
		}
		if (P_0.TryGetProperty(Type305_c.field2435_U, out var value27))
		{
			field2310_L = value27.As<float>();
		}
		if (P_0.TryGetProperty(Type305_c.field2436_u, out var value28))
		{
			field2311_l = value28.As<float>();
		}
		if (P_0.TryGetProperty(Type305_c.field2437_V, out var value29))
		{
			field2312_M = value29.As<float>();
		}
		if (P_0.TryGetProperty(Type305_c.field2438_v, out var value30))
		{
			field2313_m = value30.As<float>();
		}
		if (P_0.TryGetProperty(Type305_c.field2439_W, out var value31))
		{
			field2314_N = value31.As<float>();
		}
		if (P_0.TryGetProperty(Type305_c.field2440_w, out var value32))
		{
			field2315_n = value32.As<float>();
		}
		if (P_0.TryGetProperty(Type305_c.field2441_X, out var value33))
		{
			field2316_O = value33.As<float>();
		}
		if (P_0.TryGetProperty(Type305_c.field2442_x, out var value34))
		{
			field2317_o = value34.As<float>();
		}
		if (P_0.TryGetProperty(Type305_c.field2443_Y, out var value35))
		{
			field2318_P = value35.As<float>();
		}
		if (P_0.TryGetProperty(Type305_c.field2444_y, out var value36))
		{
			field2319_p = value36.As<float>();
		}
		if (P_0.TryGetProperty(Type305_c.field2445_Z, out var value37))
		{
			field2320_Q = value37.As<float>();
		}
		if (P_0.TryGetProperty(Type305_c.field2446_z, out var value38))
		{
			field2321_B = value38.As<int>();
		}
		if (P_0.TryGetProperty(Type305_c.field2447_aA, out var value39))
		{
			field2322_b = value39.As<int>();
		}
		if (P_0.TryGetProperty(Type305_c.field2448_aa, out var value40))
		{
			field2323_C = value40.As<bool>();
		}
		if (P_0.TryGetProperty(Type305_c.field2449_aB, out var value41))
		{
			field2324_c = value41.As<bool>();
		}
		if (P_0.TryGetProperty(Type305_c.field2450_ab, out var value42))
		{
			field2325_D = value42.As<bool>();
		}
		if (P_0.TryGetProperty(Type305_c.field2451_aC, out var value43))
		{
			field2326_d = value43.As<bool>();
		}
		if (P_0.TryGetProperty(Type305_c.field2452_ac, out var value44))
		{
			field2327_E = value44.As<bool>();
		}
		if (P_0.TryGetProperty(Type305_c.field2453_aD, out var value45))
		{
			field2328_A = value45.As<Type317_Y>();
		}
		if (P_0.TryGetProperty(Type305_c.field2454_ad, out var value46))
		{
			field2329_A = value46.As<Node3D>();
		}
	}

	[CompilerGenerated]
	private static void Method2265_A(float P_0, float P_1, float P_2, float P_3, ref Type315_h P_4)
	{
		P_4.field2487_A.SetNormal(Vector3.Up);
		P_4.field2487_A.SetUV(new Vector2(P_2, P_3));
		P_4.field2487_A.AddVertex(new Vector3(P_0, 0f, P_1));
	}
}
