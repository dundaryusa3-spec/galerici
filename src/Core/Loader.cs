using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;
using Recovered_A;
using Recovered_C;
using Recovered_D;
using Recovered_a;
using Recovered_b;
using Recovered_c;
using Recovered_d;
using Recovered_k;
using ServisJaya;

namespace Recovered_B;

[ScriptPath("res://src/Core/Loader.cs")]
public class Loader : CanvasLayer
{
	public static class Type875_A
	{
		private const string field7983_A = "res://assets/models/bench_tools/";

		private const string field7984_a = "res://assets/models/bench_dev/";

		public const string field7985_B = "res://assets/models/events/genset.glb";

		private static void Method6928_A(List<string> P_0, string P_1)
		{
			if (!string.IsNullOrEmpty(P_1) && !P_0.Contains(P_1) && ResourceLoader.Exists(P_1))
			{
				P_0.Add(P_1);
			}
		}

		public static List<string> Method6929_A()
		{
			List<string> list = new List<string>();
			Type1096_F[] field11248_A = Type1082_a.field11248_A;
			foreach (Type1096_F type1096_F in field11248_A)
			{
				Method6928_A(list, type1096_F.Model);
			}
			Method6928_A(list, "res://assets/models/chars/char_tech.glb");
			Method6928_A(list, "res://assets/models/chars/char_kasir.glb");
			Method6928_A(list, "res://assets/models/chars/char_asisten.glb");
			Type1198_z[] field12087_A = Type1202_b.field12087_A;
			foreach (Type1198_z type1198_z in field12087_A)
			{
				Method6928_A(list, type1198_z.Model);
			}
			return list;
		}

		public static List<string> Method6930_a()
		{
			List<string> list = Method6929_A();
			Method6928_A(list, "res://assets/models/chars/item_magazine_open.glb");
			Type1089_C[] field11243_A = Type1082_a.field11243_A;
			foreach (Type1089_C type1089_C in field11243_A)
			{
				Method6928_A(list, type1089_C.ShopModel);
			}
			Method6928_A(list, "res://assets/models/devices/pc_parcel.glb");
			string[] array = new string[2] { "res://assets/data/shop_layout.json", "res://assets/data/shop_layout_kios.json" };
			for (int i = 0; i < array.Length; i++)
			{
				Type2220_g type2220_g = Type2220_g.Method18709_c(array[i]);
				foreach (Type2217_F item in type2220_g.field17932_A)
				{
					Method6928_A(list, item.field17905_a);
				}
				foreach (Type2218_f item2 in type2220_g.field17933_A)
				{
					Method6928_A(list, item2.field17911_a);
				}
			}
			Method6928_A(list, "res://assets/models/events/genset.glb");
			foreach (Type2218_f item3 in Type2220_g.Method18708_A("res://assets/data/shop_layout_loft.json", false).field17933_A)
			{
				Method6928_A(list, item3.field17911_a);
			}
			Type1160_T[] field11857_A = Type1161_t.field11857_A;
			foreach (Type1160_T type1160_T in field11857_A)
			{
				Method6928_A(list, type1160_T.Model);
				Method6928_A(list, type1160_T.ModelOk);
			}
			Method6928_A(list, "res://assets/models/chars/char_loak.glb");
			Method6928_A(list, "res://assets/models/events/prop_gerobak_loak.glb");
			Method6928_A(list, "res://assets/models/chars/char_wongbaim.glb");
			Method6928_A(list, "res://assets/models/devices/dev_smartphone.glb");
			Method6928_A(list, "res://assets/models/chars/char_oknum.glb");
			Type1113_K[] field11614_A = Type1116_l.field11614_A;
			foreach (Type1113_K type1113_K in field11614_A)
			{
				Method6928_A(list, type1113_K.Model);
			}
			return list;
		}

		public static List<string> Method6931_B()
		{
			List<string> list = new List<string>();
			Method6928_A(list, Type129_K.Method1124_B().field1399_a);
			Type1089_C[] field11243_A = Type1082_a.field11243_A;
			foreach (Type1089_C type1089_C in field11243_A)
			{
				Method6928_A(list, type1089_C.BenchModel);
			}
			Type1160_T[] field11857_A = Type1161_t.field11857_A;
			foreach (Type1160_T type1160_T in field11857_A)
			{
				if (type1160_T.BenchModel != null)
				{
					Method6928_A(list, type1160_T.BenchModel);
				}
			}
			Type1093_E[] field11229_A = Type1082_a.field11229_A;
			foreach (Type1093_E type1093_E in field11229_A)
			{
				Method6928_A(list, type1093_E.Model);
			}
			string[] array = new string[9] { "hand_l_flat", "hand_l_grip", "hand_r_grip", "hand_r_pliers", "hand_r_point", "tool_probe_red", "tool_probe_black", "tool_solder_wire", "bench_multimeter" };
			foreach (string text in array)
			{
				Method6928_A(list, "res://assets/models/bench_tools/" + text + ".glb");
			}
			Method6928_A(list, "res://assets/models/bench_dev/organizer_box.glb");
			Method6928_A(list, "res://assets/models/bench_dev/jig_resistor.glb");
			Method6928_A(list, "res://assets/models/bench_dev/jig_cable.glb");
			return list;
		}

		public static List<string> Method6932_b()
		{
			List<string> list = new List<string>();
			Method6928_A(list, Type2220_g.Method18709_c().field17925_C);
			Method6928_A(list, Type2220_g.Method18709_c("res://assets/data/shop_layout_kios.json").field17925_C);
			foreach (string item in Method6930_a())
			{
				Method6928_A(list, item);
			}
			foreach (string item2 in Method6931_B())
			{
				Method6928_A(list, item2);
			}
			return list;
		}
	}

	public class Type876_a : MethodName
	{
		public static readonly StringName field7986_A = "Timings";

		public static readonly StringName field7987_a = "Enter";

		public static readonly StringName field7988_B = "_Notification";

		public static readonly StringName field7989_b = "_Ready";

		public static readonly StringName field7990_C = "ModeText";

		public static readonly StringName field7991_c = "DeviceText";
	}

	public class Type877_B : PropertyName
	{
		public static readonly StringName field7992_A = "_view";

		public static readonly StringName field7993_a = "_under";
	}

	public class Type878_b : SignalName
	{
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct Type880_c
	{
		public bool field7997_A;
	}

	public const int field7959_A = 110;

	public static readonly string[] field7960_A = new string[3] { "hangat_toko", "hangat_meja", "hangat_foto" };

	public const string field7961_A = "3d_bayangan";

	public const string field7962_a = "3d_suasana";

	public const string field7963_B = "3d_skala";

	public const string field7964_b = "3d_shader_";

	public const string field7965_C = "3d_bangun";

	public const string field7966_c = "3d_toko";

	public const string field7967_D = "_aman";

	[CompilerGenerated]
	private static string field7968_d = "";

	[CompilerGenerated]
	private static bool field7969_A;

	public static int field7970_a;

	public static int field7971_B;

	public static int field7972_b;

	public static int field7973_C;

	public static int field7974_c;

	public static double field7975_A;

	public static readonly List<string> field7976_A = new List<string>();

	[CompilerGenerated]
	private static string field7977_E = "";

	private static readonly List<(string Stage, ulong Ms, ulong Frame)> field7978_A = new List<(string, ulong, ulong)>();

	private Type894_e field7979_A;

	private Control field7980_A;

	private const float field7981_A = 0.004f;

	[CompilerGenerated]
	private static bool field7982_a;

	private static ulong SliceMs
	{
		get
		{
			if (Engine.MaxFps <= 0)
			{
				return 10uL;
			}
			return (ulong)Mathf.Clamp(600 / Engine.MaxFps, 10, 24);
		}
	}

	public static string Mode
	{
		[CompilerGenerated]
		get
		{
			return field7968_d;
		}
		[CompilerGenerated]
		private set
		{
			field7968_d = value;
		}
	}

	public static bool Showing
	{
		[CompilerGenerated]
		get
		{
			return field7969_A;
		}
		[CompilerGenerated]
		private set
		{
			field7969_A = value;
		}
	}

	public static string Timing
	{
		[CompilerGenerated]
		get
		{
			return field7977_E;
		}
		[CompilerGenerated]
		private set
		{
			field7977_E = value;
		}
	}

	public static bool NoticeUp
	{
		[CompilerGenerated]
		get
		{
			return field7982_a;
		}
		[CompilerGenerated]
		private set
		{
			field7982_a = value;
		}
	}

	private static string Method6896_A()
	{
		StringBuilder stringBuilder = new StringBuilder();
		ulong ticksMsec = Time.GetTicksMsec();
		ulong processFrames = Engine.GetProcessFrames();
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		for (int i = 0; i < field7978_A.Count; i++)
		{
			ulong num = ((i + 1 < field7978_A.Count) ? field7978_A[i + 1].Ms : ticksMsec) - field7978_A[i].Ms;
			ulong value = ((i + 1 < field7978_A.Count) ? field7978_A[i + 1].Frame : processFrames) - field7978_A[i].Frame;
			if (i > 0)
			{
				stringBuilder.Append(", ");
			}
			stringBuilder.Append(field7978_A[i].Stage).Append(' ').Append(((double)num / 1000.0).ToString("0.0", invariantCulture))
				.Append('/')
				.Append(value);
		}
		return stringBuilder.ToString();
	}

	public static async Task Method6897_A(GameRoot P_0)
	{
		ulong ticksMsec = Time.GetTicksMsec();
		field7976_A.Clear();
		field7978_A.Clear();
		Timing = "";
		field7970_a = (field7971_B = (field7972_b = (field7973_C = (field7974_c = 0))));
		Loader field7994_A = new Loader
		{
			Name = "Loader",
			Layer = 110
		};
		P_0.AddChild(field7994_A, forceReadableName: false, InternalMode.Disabled);
		Showing = true;
		ShopScene field7995_A = null;
		try
		{
			Type873_d.Method6883_B();
			int num = Type873_d.Method6878_A("3d_bangun") + Type873_d.Method6878_A("3d_toko");
			int num2 = Type873_d.Method6878_A("3d_bangun_aman") + Type873_d.Method6878_A("3d_toko_aman");
			bool flag = (Type976_p.SafeGraphics = num >= 2);
			Type976_p.NoGpuParticles = flag || Type873_d.Method6878_A("3d_partikel") >= 2;
			Type976_p.NoShadows = flag || Type873_d.Method6878_A("3d_bayangan") >= 2;
			Type976_p.PlainLook = flag || Type873_d.Method6878_A("3d_suasana") >= 2;
			Type976_p.FullSize3D = flag || Type873_d.Method6878_A("3d_skala") >= 2;
			Type2250_j.field18738_A = flag;
			Type2250_j.field18737_A.Clear();
			string[] field18736_A = Type2250_j.field18736_A;
			foreach (string text in field18736_A)
			{
				if (Type873_d.Method6878_A("3d_shader_" + text) >= 2)
				{
					Type2250_j.field18737_A.Add(text);
				}
			}
			Mode = Method6906_A();
			if (Mode != "")
			{
				GD.Print("[Boot] graphics of this device: " + Mode + " (the game stopped twice where the rest first showed: " + Type873_d.Method6879_A() + ")");
			}
			bool flag3 = true;
			field18736_A = field7960_A;
			foreach (string text2 in field18736_A)
			{
				flag3 &= Type873_d.Method6878_A(text2) < 2;
			}
			if (!flag3)
			{
				GD.Print("[Boot] warm-up skipped (the game stopped twice in it)");
			}
			field7994_A.field7979_A.field8108_a = Method6906_A(true);
			field7994_A.Method6898_A("layar", Type870_c.Method6855_b("Menyiapkan"), 0.02f);
			await field7994_A.Method6900_A(2);
			int num3 = Type873_d.Method6878_A("3d_dasar");
			if (num3 >= 2 || num2 >= 2 || (flag && !Type873_d.Method6881_B("aman")))
			{
				await field7994_A.Method6912_A(P_0, num3 + num + num2, flag && num2 < 2 && num3 < 2);
			}
			field7994_A.Method6898_A("suara", Type870_c.Method6855_b("Menyiapkan suara"), 0.05f);
			await field7994_A.Method6904_A(0.05f, 0.2f);
			field7994_A.Method6898_A("model", Type870_c.Method6855_b("Memuat model"), 0.2f);
			await field7994_A.Method6905_a(0.2f, 0.5f);
			await field7994_A.Method6907_a(P_0);
			field7994_A.Method6898_A("3d_bangun" + (flag ? "_aman" : ""), Type870_c.Method6855_b("Menata toko"), 0.56f);
			ShopScene.field18013_g = true;
			field7995_A = new ShopScene
			{
				Name = "MenuBackdrop",
				InputEnabled = false
			};
			P_0.WorldRoot.AddChild(field7995_A, forceReadableName: false, InternalMode.Disabled);
			field7995_A.Method18763_A(false);
			await field7994_A.Method6900_A(2);
			field7994_A.Method6898_A("3d_toko" + (flag ? "_aman" : ""), Type870_c.Method6855_b("Menata toko"), 0.6f);
			field7995_A.Method18763_A(true);
			await field7994_A.Method6900_A(3);
			ShopScene.field18013_g = false;
			if (!Type976_p.NoGpuParticles)
			{
				field7994_A.Method6898_A("3d_partikel", Type870_c.Method6855_b("Menata toko"), 0.64f);
				field7995_A.Method18818_I();
				await field7994_A.Method6900_A(4);
			}
			if (flag3)
			{
				field7994_A.Method6898_A(field7960_A[0], Type870_c.Method6855_b("Menyiapkan pelanggan dan barang"), 0.68f);
				await field7994_A.Method6899_A(() => field7994_A.Method6909_A(field7995_A, 0.68f, 0.8f));
				field7994_A.Method6898_A(field7960_A[1], Type870_c.Method6855_b("Menyiapkan meja servis"), 0.8f);
				await field7994_A.Method6899_A(() => field7994_A.Method6910_A(P_0, field7995_A, 0.8f, 0.9f));
				field7994_A.Method6898_A(field7960_A[2], Type870_c.Method6855_b("Menyiapkan foto pelanggan"), 0.9f);
				await field7994_A.Method6899_A(() => field7994_A.Method6911_B(0.9f, 0.96f));
			}
			field7994_A.Method6898_A("menu", Type870_c.Method6855_b("Membuka toko"), 0.97f);
			MainMenu.field14465_a = field7995_A;
			field7995_A = null;
			P_0.Method6460_a();
			for (int num4 = 0; num4 < 600; num4++)
			{
				if (P_0.Current == GameRoot.Screen.Menu)
				{
					break;
				}
				await field7994_A.Method6900_A(1);
			}
			await field7994_A.Method6900_A(2);
			field7994_A.field7979_A.Method6969_A(Type870_c.Method6855_b("Membuka toko"), 1f);
			if (flag)
			{
				Type873_d.Method6880_a("aman");
			}
			Type873_d.Method6885_b();
			field7975_A = (double)(Time.GetTicksMsec() - ticksMsec) / 1000.0;
			GD.Print($"[Boot] loaded in {field7975_A:0.0} s: {field7970_a} models, {field7971_B} sounds; drawn once: {field7972_b} in the shop, {field7973_C} at the bench, {field7974_c} photos" + (flag3 ? "" : " (warm-up skipped)") + ((Mode != "") ? (" (" + Mode + ")") : ""));
			Timing = Method6896_A();
			GD.Print("[Boot] stages, seconds/frames: " + Timing);
			await field7994_A.Method6903_a();
		}
		finally
		{
			ShopScene.field18013_g = false;
			if (field7995_A != null && GodotObject.IsInstanceValid(field7995_A))
			{
				field7995_A.QueueFree();
			}
			if (MainMenu.field14465_a != null)
			{
				if (GodotObject.IsInstanceValid(MainMenu.field14465_a))
				{
					MainMenu.field14465_a.QueueFree();
				}
				MainMenu.field14465_a = null;
			}
			Showing = false;
			if (GodotObject.IsInstanceValid(field7994_A))
			{
				field7994_A.QueueFree();
			}
		}
	}

	private void Method6898_A(string P_0, string P_1, float P_2)
	{
		field7976_A.Add(P_0);
		field7978_A.Add((P_0, Time.GetTicksMsec(), Engine.GetProcessFrames()));
		Type873_d.Method6884_b(P_0);
		field7979_A.Method6969_A(P_1, P_2);
		field7979_A.field8107_A = P_0;
	}

	private async Task Method6899_A(Func<Task> P_0)
	{
		try
		{
			await P_0();
		}
		catch (Exception ex)
		{
			GD.PushWarning("[Boot] warm-up stage '" + Type873_d.Stage + "' left out: " + ex.Message);
		}
	}

	private async Task Method6900_A(int P_0)
	{
		for (int i = 0; i < P_0; i++)
		{
			await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
		}
	}

	public override void _Notification(int P_0)
	{
		if ((long)P_0 == 2015)
		{
			Type873_d.Method6886_A(true);
		}
		else if ((long)P_0 == 2014)
		{
			Type873_d.Method6886_A(false);
		}
	}

	public override void _Ready()
	{
		base.ProcessMode = ProcessModeEnum.Always;
		field7980_A = new Control
		{
			Name = "Under",
			MouseFilter = Control.MouseFilterEnum.Ignore
		};
		Type1419_p.Method14083_A(field7980_A);
		AddChild(field7980_A, forceReadableName: false, InternalMode.Disabled);
		field7979_A = new Type894_e
		{
			Name = "View"
		};
		Type1419_p.Method14083_A(field7979_A);
		AddChild(field7979_A, forceReadableName: false, InternalMode.Disabled);
	}

	private async Task Method6903_a()
	{
		if (!Type1045_v.Fast)
		{
			Tween tween = CreateTween();
			tween.TweenProperty(field7979_A, "modulate:a", 0f, 0.3499999940395355).SetTrans(Tween.TransitionType.Sine);
			await ToSignal(tween, Tween.SignalName.Finished);
		}
	}

	private async Task Method6904_A(float P_0, float P_1)
	{
		if (Type841_x.Audio == null)
		{
			return;
		}
		List<(string, string)> list = new List<(string, string)>();
		string[] array = new string[2] { "sfx", "ambience" };
		foreach (string text in array)
		{
			foreach (string item in AudioManager.Method559_B(text))
			{
				list.Add((text, item));
			}
		}
		ulong ticksMsec = Time.GetTicksMsec();
		for (int j = 0; j < list.Count; j++)
		{
			if (Type841_x.Audio.Method558_A(list[j].Item1, list[j].Item2))
			{
				field7971_B++;
			}
			if (Time.GetTicksMsec() - ticksMsec >= SliceMs)
			{
				field7979_A.Method6969_A(null, Mathf.Lerp(P_0, P_1, ((float)j + 1f) / (float)list.Count));
				await Method6900_A(1);
				ticksMsec = Time.GetTicksMsec();
			}
		}
	}

	private async Task Method6905_a(float P_0, float P_1)
	{
		List<string> list = Type875_A.Method6932_b();
		ulong ticksMsec = Time.GetTicksMsec();
		for (int i = 0; i < list.Count; i++)
		{
			try
			{
				if (Type1080_A.Method10168_a(list[i]) != null)
				{
					field7970_a++;
				}
			}
			catch (Exception ex)
			{
				GD.Print("[Boot] " + list[i] + " not read ahead: " + ex.Message);
			}
			if (Time.GetTicksMsec() - ticksMsec >= SliceMs)
			{
				field7979_A.Method6969_A(null, Mathf.Lerp(P_0, P_1, ((float)i + 1f) / (float)list.Count));
				await Method6900_A(1);
				ticksMsec = Time.GetTicksMsec();
			}
		}
	}

	private static string Method6906_A(bool P_0 = false)
	{
		Type880_c type880_c = default(Type880_c);
		type880_c.field7997_A = P_0;
		if (Type976_p.SafeGraphics)
		{
			return Method6927_A(Type870_c.Method6860_d("grafis mode aman"), ref type880_c);
		}
		List<string> list = new List<string>();
		if (Type976_p.NoShadows)
		{
			list.Add(Method6927_A(Type870_c.Method6860_d("bayangan"), ref type880_c));
		}
		if (Type976_p.PlainLook)
		{
			list.Add(Method6927_A(Type870_c.Method6860_d("koreksi warna"), ref type880_c));
		}
		if (Type976_p.FullSize3D)
		{
			list.Add(Method6927_A(Type870_c.Method6860_d("skala 3D"), ref type880_c));
		}
		if (Type976_p.NoGpuParticles)
		{
			list.Add(Method6927_A(Type870_c.Method6860_d("partikel"), ref type880_c));
		}
		if (Type2250_j.field18737_A.Count > 0)
		{
			List<string> list2 = new List<string>(Type2250_j.field18737_A);
			list2.Sort(StringComparer.Ordinal);
			list.Add("shader " + string.Join("/", list2));
		}
		if (list.Count == 0)
		{
			return "";
		}
		if (!type880_c.field7997_A)
		{
			return "tanpa " + string.Join(", ", list);
		}
		return Type870_c.Method6859_A("tanpa {0}", string.Join(", ", list));
	}

	private async Task Method6907_a(GameRoot P_0)
	{
		Node3D node3D = new Node3D
		{
			Name = "FirstMesh",
			Position = new Vector3(0f, 400f, 0f)
		};
		P_0.WorldRoot.AddChild(node3D, forceReadableName: false, InternalMode.Disabled);
		Viewport viewport = GetViewport();
		float scaling3DScale = viewport.Scaling3DScale;
		try
		{
			Method6898_A("3d_dasar", Type870_c.Method6855_b("Menyiapkan grafis"), 0.5f);
			Camera3D camera3D = new Camera3D
			{
				Position = new Vector3(0f, 0.4f, 2.2f),
				Near = 0.1f,
				Far = 20f
			};
			node3D.AddChild(camera3D, forceReadableName: false, InternalMode.Disabled);
			camera3D.MakeCurrent();
			DirectionalLight3D directionalLight3D = new DirectionalLight3D
			{
				RotationDegrees = new Vector3(-50f, 30f, 0f),
				ShadowEnabled = false,
				DirectionalShadowMode = DirectionalLight3D.ShadowMode.Orthogonal,
				DirectionalShadowMaxDistance = 8f
			};
			node3D.AddChild(directionalLight3D, forceReadableName: false, InternalMode.Disabled);
			node3D.AddChild(new MeshInstance3D
			{
				Mesh = new BoxMesh
				{
					Size = Vector3.One * 0.5f,
					Material = new StandardMaterial3D
					{
						AlbedoColor = new Color("#F7C531"),
						Roughness = 0.8f
					}
				},
				RotationDegrees = new Vector3(20f, 35f, 0f)
			}, forceReadableName: false, InternalMode.Disabled);
			await Method6900_A(2);
			if (!Type976_p.NoShadows)
			{
				Method6898_A("3d_bayangan", Type870_c.Method6855_b("Menyiapkan grafis"), 0.51f);
				node3D.AddChild(new MeshInstance3D
				{
					Mesh = new PlaneMesh
					{
						Size = Vector2.One * 3f,
						Material = new StandardMaterial3D
						{
							AlbedoColor = new Color("#8A8078"),
							Roughness = 1f
						}
					},
					Position = new Vector3(0f, -0.45f, 0f)
				}, forceReadableName: false, InternalMode.Disabled);
				directionalLight3D.ShadowEnabled = true;
				await Method6900_A(2);
			}
			if (!Type976_p.PlainLook)
			{
				Method6898_A("3d_suasana", Type870_c.Method6855_b("Menyiapkan grafis"), 0.52f);
				camera3D.Environment = new Godot.Environment
				{
					BackgroundMode = Godot.Environment.BGMode.Color,
					BackgroundColor = new Color("#1B1715"),
					AmbientLightSource = Godot.Environment.AmbientSource.Color,
					AmbientLightColor = new Color("#8A8078"),
					TonemapMode = Godot.Environment.ToneMapper.Filmic,
					TonemapExposure = 1.1f,
					TonemapWhite = 4f,
					AdjustmentEnabled = true,
					AdjustmentContrast = 1.05f,
					AdjustmentSaturation = 1.1f
				};
				await Method6900_A(2);
			}
			if (!Type976_p.FullSize3D)
			{
				Method6898_A("3d_skala", Type870_c.Method6855_b("Menyiapkan grafis"), 0.53f);
				viewport.Scaling3DScale = 0.8f;
				await Method6900_A(2);
				viewport.Scaling3DScale = scaling3DScale;
			}
			for (int i = 0; i < Type2250_j.field18736_A.Length; i++)
			{
				string text = Type2250_j.field18736_A[i];
				if (!Type2250_j.Method19061_A(text))
				{
					Method6898_A("3d_shader_" + text, Type870_c.Method6855_b("Menyiapkan grafis"), 0.54f);
					ShaderMaterial shaderMaterial = new ShaderMaterial
					{
						Shader = Type2250_j.Method19062_a(text)
					};
					Node node;
					if (shaderMaterial.Shader.GetMode() == Shader.Mode.CanvasItem)
					{
						ColorRect colorRect = new ColorRect
						{
							Material = shaderMaterial,
							Color = Colors.White,
							Size = new Vector2(64f, 64f),
							MouseFilter = Control.MouseFilterEnum.Ignore
						};
						field7980_A.AddChild(colorRect, forceReadableName: false, InternalMode.Disabled);
						node = colorRect;
					}
					else
					{
						MeshInstance3D meshInstance3D = new MeshInstance3D
						{
							Mesh = new QuadMesh
							{
								Size = Vector2.One * 0.3f
							},
							MaterialOverride = shaderMaterial,
							Position = new Vector3(0f, 0.3f, 0.6f)
						};
						node3D.AddChild(meshInstance3D, forceReadableName: false, InternalMode.Disabled);
						node = meshInstance3D;
					}
					await Method6900_A(1);
					node.QueueFree();
				}
			}
		}
		finally
		{
			if (!Mathf.IsEqualApprox(viewport.Scaling3DScale, scaling3DScale))
			{
				viewport.Scaling3DScale = scaling3DScale;
			}
			node3D.QueueFree();
			await Method6900_A(1);
		}
	}

	private async Task<int> Method6908_A(Node3D P_0, List<string> P_1, float P_2, float P_3)
	{
		int num = 0;
		ulong ticksMsec = Time.GetTicksMsec();
		for (int i = 0; i < P_1.Count; i++)
		{
			try
			{
				Node3D node3D = Type1080_A.Method10167_A(P_1[i]);
				if (node3D != null)
				{
					node3D.Scale = Vector3.One * 0.004f;
					P_0.AddChild(node3D, forceReadableName: false, InternalMode.Disabled);
					Type2207_c.Method18656_A(node3D);
					num++;
				}
			}
			catch (Exception ex)
			{
				GD.Print("[Boot] " + P_1[i] + " not drawn ahead: " + ex.Message);
			}
			if (Time.GetTicksMsec() - ticksMsec >= SliceMs)
			{
				field7979_A.Method6969_A(null, Mathf.Lerp(P_2, P_3, ((float)i + 1f) / (float)P_1.Count));
				await Method6900_A(1);
				ticksMsec = Time.GetTicksMsec();
			}
		}
		return num;
	}

	private async Task Method6909_A(ShopScene P_0, float P_1, float P_2)
	{
		Node3D node3D = new Node3D
		{
			Name = "WarmUp"
		};
		P_0.AddChild(node3D, forceReadableName: false, InternalMode.Disabled);
		node3D.GlobalPosition = P_0.CameraFocusNow + new Vector3(0f, 0.3f, 0f);
		field7972_b = await Method6908_A(node3D, Type875_A.Method6930_a(), P_1, P_2);
		P_0.Method18819_C(true);
		await Method6900_A(3);
		P_0.Method18819_C(false);
		node3D.QueueFree();
		await Method6900_A(1);
	}

	private async Task Method6910_A(GameRoot P_0, ShopScene P_1, float P_2, float P_3)
	{
		bool phoneBuild = Type976_p.PhoneBuild;
		int num = Type841_x.Settings?.Quality ?? 2;
		P_1.Method18763_A(false);
		Node3D node3D = new Node3D
		{
			Name = "WarmBench",
			Position = new Vector3(0f, -200f, 0f)
		};
		P_0.WorldRoot.AddChild(node3D, forceReadableName: false, InternalMode.Disabled);
		try
		{
			Camera3D camera3D = new Camera3D
			{
				Position = new Vector3(0f, 0.5f, 0.9f),
				Fov = 40f,
				Near = 0.02f,
				Far = 12f
			};
			node3D.AddChild(camera3D, forceReadableName: false, InternalMode.Disabled);
			camera3D.LookAt(node3D.GlobalPosition + new Vector3(0f, 0.05f, 0f), Vector3.Up);
			camera3D.Environment = new Godot.Environment
			{
				BackgroundMode = Godot.Environment.BGMode.Color,
				BackgroundColor = new Color("#1B1715"),
				AmbientLightSource = Godot.Environment.AmbientSource.Color,
				AmbientLightColor = new Color("#8A8078"),
				AmbientLightEnergy = Type165_l.field1506_b,
				TonemapMode = (Godot.Environment.ToneMapper)(Type976_p.PlainLook ? 0 : 2),
				TonemapExposure = Type165_l.field1508_c,
				TonemapWhite = Type165_l.field1509_D,
				AdjustmentEnabled = !Type976_p.PlainLook,
				AdjustmentContrast = Type165_l.field1510_d,
				AdjustmentSaturation = Type165_l.field1511_E
			};
			camera3D.MakeCurrent();
			DirectionalLight3D directionalLight3D = new DirectionalLight3D
			{
				ShadowEnabled = ((!phoneBuild || num >= 1) && !Type976_p.NoShadows),
				DirectionalShadowMode = DirectionalLight3D.ShadowMode.Orthogonal,
				DirectionalShadowMaxDistance = 1.5f,
				LightEnergy = Type165_l.field1503_A
			};
			node3D.AddChild(directionalLight3D, forceReadableName: false, InternalMode.Disabled);
			directionalLight3D.Basis = Basis.LookingAt(-new Vector3(-0.45f, 0.8f, -0.25f).Normalized(), Vector3.Up);
			DirectionalLight3D directionalLight3D2 = new DirectionalLight3D
			{
				ShadowEnabled = false,
				LightEnergy = Type165_l.field1504_a
			};
			node3D.AddChild(directionalLight3D2, forceReadableName: false, InternalMode.Disabled);
			directionalLight3D2.Basis = Basis.LookingAt(-new Vector3(0.4f, 0.6f, 0.75f).Normalized(), Vector3.Up);
			DirectionalLight3D directionalLight3D3 = new DirectionalLight3D
			{
				ShadowEnabled = false,
				LightEnergy = Type165_l.field1505_B,
				LightSpecular = 0f
			};
			node3D.AddChild(directionalLight3D3, forceReadableName: false, InternalMode.Disabled);
			directionalLight3D3.Basis = Basis.LookingAt(-new Vector3(-0.1f, 0.22f, 1f).Normalized(), Vector3.Up);
			OmniLight3D omniLight3D = new OmniLight3D
			{
				OmniRange = 1.05f,
				LightEnergy = Type165_l.field1507_C,
				ShadowEnabled = false,
				Position = new Vector3(0f, 0.3f, 0f)
			};
			node3D.AddChild(omniLight3D, forceReadableName: false, InternalMode.Disabled);
			Node3D node3D2 = new Node3D
			{
				Name = "Things",
				Position = new Vector3(0f, 0.05f, 0f)
			};
			node3D.AddChild(node3D2, forceReadableName: false, InternalMode.Disabled);
			field7973_C = await Method6908_A(node3D2, Type875_A.Method6931_B(), P_2, P_3);
			try
			{
				Type86_g.Method777_A(node3D2, 0.004f);
			}
			catch (Exception ex)
			{
				GD.Print("[Boot] work pose of the pliers not built ahead: " + ex.Message);
			}
			try
			{
				BenchFx benchFx = new BenchFx
				{
					Name = "WarmFx"
				};
				node3D2.AddChild(benchFx, forceReadableName: false, InternalMode.Disabled);
				Vector3 vector = node3D2.GlobalPosition + new Vector3(0f, 0.02f, 0f);
				benchFx.Method703_A(vector, 3);
				benchFx.Method706_a(vector, 3);
				benchFx.Method708_A(vector, 3);
				benchFx.Method709_A(vector).Emitting = true;
			}
			catch (Exception ex2)
			{
				GD.Print("[Boot] effects of the bench not drawn ahead: " + ex2.Message);
			}
			try
			{
				BenchScene.Method1399_A(node3D2, 0.004f);
			}
			catch (Exception ex3)
			{
				GD.Print("[Boot] close view of the PC bench not drawn ahead: " + ex3.Message);
			}
			await Method6900_A(4);
			omniLight3D.Visible = false;
			await Method6900_A(2);
		}
		finally
		{
			node3D.QueueFree();
			await Method6900_A(1);
			if (GodotObject.IsInstanceValid(P_1))
			{
				P_1.Method18763_A(true);
			}
		}
	}

	private async Task Method6911_B(float P_0, float P_1)
	{
		List<Portrait3D> list = new List<Portrait3D>();
		try
		{
			List<string> list2 = Type875_A.Method6929_A();
			for (int i = 0; i < list2.Count; i++)
			{
				Portrait3D portrait3D = new Portrait3D
				{
					field16695_A = list2[i],
					field16696_a = "",
					CustomMinimumSize = new Vector2(48f, 56f),
					Position = new Vector2(8 + 52 * i, 8f)
				};
				field7980_A.AddChild(portrait3D, forceReadableName: false, InternalMode.Disabled);
				portrait3D.Size = portrait3D.CustomMinimumSize;
				list.Add(portrait3D);
				if (i % 4 == 3)
				{
					field7979_A.Method6969_A(null, Mathf.Lerp(P_0, P_1, ((float)i + 1f) / (float)list2.Count));
					await Method6900_A(1);
				}
			}
			await Method6900_A(3);
			foreach (Portrait3D item in list)
			{
				if (!item.IsFallback)
				{
					field7974_c++;
				}
			}
		}
		finally
		{
			foreach (Portrait3D item2 in list)
			{
				if (GodotObject.IsInstanceValid(item2))
				{
					item2.QueueFree();
				}
			}
			await Method6900_A(1);
		}
	}

	private async Task Method6912_A(GameRoot P_0, int P_1, bool P_2)
	{
		TaskCompletionSource<bool> field7998_A = new TaskCompletionSource<bool>();
		string text = Type873_d.Method6879_A();
		string text2 = ProjectSettings.GetSetting("application/config/version", "").AsString();
		string text3 = Type870_c.Method6859_A("Tahap {0} · {1} · versi {2}", text, Method6915_B(), text2);
		GD.Print("[Boot] notice: the first 3D picture ended the game " + P_1 + " times" + (P_2 ? " (safe graphics next). " : ". ") + "Tahap " + text + " · " + Method6915_B() + " · versi " + text2);
		Type1441_S type1441_S = new Type1441_S
		{
			Name = "Notice"
		};
		VBoxContainer vBoxContainer = Type1419_p.Method14078_a(14);
		vBoxContainer.AddChild(Type1419_p.Method14071_A(Type870_c.Method6855_b("GAME TERTUTUP SENDIRI"), 40, Type1419_p.field13939_C, false, HorizontalAlignment.Center, true), forceReadableName: false, InternalMode.Disabled);
		string text4 = (P_2 ? Type870_c.Method6855_b("\"Coba Lagi\" akan memakai grafis mode aman (tanpa bayangan dan efek) supaya game tetap bisa dibuka.") : Type870_c.Method6855_b("Kemungkinan perangkat ini belum didukung."));
		Label label = Type1419_p.Method14071_A(Type870_c.Method6859_A("Game ini sudah {0} kali tertutup saat menyiapkan gambar 3D di perangkat ini. {1}\n\nTolong kirim tangkapan layar ini ke pengembang:", P_1, text4), 26, Type1419_p.field13939_C, false, HorizontalAlignment.Left);
		label.AutowrapMode = TextServer.AutowrapMode.WordSmart;
		label.CustomMinimumSize = new Vector2(980f, 0f);
		vBoxContainer.AddChild(label, forceReadableName: false, InternalMode.Disabled);
		Label label2 = Type1419_p.Method14071_A(text3, 22, Type1419_p.field13940_c, false, HorizontalAlignment.Left);
		label2.AutowrapMode = TextServer.AutowrapMode.WordSmart;
		label2.CustomMinimumSize = new Vector2(980f, 0f);
		vBoxContainer.AddChild(label2, forceReadableName: false, InternalMode.Disabled);
		HBoxContainer hBoxContainer = Type1419_p.Method14077_A(14);
		hBoxContainer.Alignment = BoxContainer.AlignmentMode.Center;
		Type1446_h type1446_h = Type1419_p.Method14075_A(Type870_c.Method6855_b("Keluar"), BtnStyle.Cream, 28, delegate
		{
			field7998_A.TrySetResult(result: false);
		});
		type1446_h.CustomMinimumSize = new Vector2(200f, 0f);
		hBoxContainer.AddChild(type1446_h, forceReadableName: false, InternalMode.Disabled);
		Type1446_h type1446_h2 = Type1419_p.Method14075_A(Type870_c.Method6855_b("Coba Lagi"), BtnStyle.Yellow, 28, delegate
		{
			field7998_A.TrySetResult(result: true);
		});
		type1446_h2.CustomMinimumSize = new Vector2(260f, 0f);
		hBoxContainer.AddChild(type1446_h2, forceReadableName: false, InternalMode.Disabled);
		vBoxContainer.AddChild(Type1419_p.Method14079_A(hBoxContainer, 0, 8, 0, 0), forceReadableName: false, InternalMode.Disabled);
		type1441_S.AddChild(vBoxContainer, forceReadableName: false, InternalMode.Disabled);
		CenterContainer centerContainer = new CenterContainer
		{
			Name = "NoticeBox"
		};
		Type1419_p.Method14083_A(centerContainer);
		centerContainer.AddChild(type1441_S, forceReadableName: false, InternalMode.Disabled);
		AddChild(centerContainer, forceReadableName: false, InternalMode.Disabled);
		field7979_A.field8109_A = true;
		NoticeUp = true;
		bool flag;
		try
		{
			flag = await field7998_A.Task;
		}
		finally
		{
			NoticeUp = false;
		}
		if (!flag)
		{
			P_0.Method6501_j();
			await Method6900_A(600);
		}
		centerContainer.QueueFree();
		field7979_A.field8109_A = false;
	}

	public static string Method6915_B()
	{
		string value = "?";
		string value2 = "";
		string value3 = "";
		try
		{
			value = RenderingServer.GetVideoAdapterName();
		}
		catch (Exception)
		{
		}
		try
		{
			value2 = OS.GetModelName();
		}
		catch (Exception)
		{
		}
		try
		{
			value3 = OS.GetName() + " " + OS.GetVersion();
		}
		catch (Exception)
		{
		}
		return $"{value2} · {value3} · GPU {value}";
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(6)
		{
			new MethodInfo(Type876_a.field7986_A, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, null, null),
			new MethodInfo(Type876_a.field7987_a, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "stage", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.String, "label", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "progress", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type876_a.field7988_B, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "what", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type876_a.field7989_b, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(Type876_a.field7990_C, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Bool, "shown", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(Type876_a.field7991_c, new PropertyInfo(Variant.Type.String, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal | MethodFlags.Static, null, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type876_a.field7986_A && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method6896_A());
			return true;
		}
		if (method == Type876_a.field7987_a && P_1.Count == 3)
		{
			Method6898_A(VariantUtils.ConvertTo<string>(in P_1[0]), VariantUtils.ConvertTo<string>(in P_1[1]), VariantUtils.ConvertTo<float>(in P_1[2]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type876_a.field7988_B && P_1.Count == 1)
		{
			_Notification(VariantUtils.ConvertTo<int>(in P_1[0]));
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type876_a.field7989_b && P_1.Count == 0)
		{
			_Ready();
			P_2 = default(godot_variant);
			return true;
		}
		if (method == Type876_a.field7990_C && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method6906_A(VariantUtils.ConvertTo<bool>(in P_1[0])));
			return true;
		}
		if (method == Type876_a.field7991_c && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method6915_B());
			return true;
		}
		return base.InvokeGodotClassMethod(in method, P_1, out P_2);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static bool Method6918_A(in godot_string_name method, NativeVariantPtrArgs P_1, out godot_variant P_2)
	{
		if (method == Type876_a.field7986_A && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method6896_A());
			return true;
		}
		if (method == Type876_a.field7990_C && P_1.Count == 1)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method6906_A(VariantUtils.ConvertTo<bool>(in P_1[0])));
			return true;
		}
		if (method == Type876_a.field7991_c && P_1.Count == 0)
		{
			P_2 = VariantUtils.CreateFrom<string>(Method6915_B());
			return true;
		}
		P_2 = default(godot_variant);
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == Type876_a.field7986_A)
		{
			return true;
		}
		if (method == Type876_a.field7987_a)
		{
			return true;
		}
		if (method == Type876_a.field7988_B)
		{
			return true;
		}
		if (method == Type876_a.field7989_b)
		{
			return true;
		}
		if (method == Type876_a.field7990_C)
		{
			return true;
		}
		if (method == Type876_a.field7991_c)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == Type877_B.field7992_A)
		{
			field7979_A = VariantUtils.ConvertTo<Type894_e>(in value);
			return true;
		}
		if (name == Type877_B.field7993_a)
		{
			field7980_A = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == Type877_B.field7992_A)
		{
			value = VariantUtils.CreateFrom(in field7979_A);
			return true;
		}
		if (name == Type877_B.field7993_a)
		{
			value = VariantUtils.CreateFrom(in field7980_A);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Object, Type877_B.field7992_A, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Object, Type877_B.field7993_a, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo P_0)
	{
		base.SaveGodotObjectData(P_0);
		P_0.AddProperty(Type877_B.field7992_A, Variant.From(in field7979_A));
		P_0.AddProperty(Type877_B.field7993_a, Variant.From(in field7980_A));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo P_0)
	{
		base.RestoreGodotObjectData(P_0);
		if (P_0.TryGetProperty(Type877_B.field7992_A, out var value))
		{
			field7979_A = value.As<Type894_e>();
		}
		if (P_0.TryGetProperty(Type877_B.field7993_a, out var value2))
		{
			field7980_A = value2.As<Control>();
		}
	}

	[CompilerGenerated]
	private static string Method6927_A(string P_0, ref Type880_c P_1)
	{
		if (!P_1.field7997_A)
		{
			return P_0;
		}
		return Type870_c.Method6855_b(P_0);
	}
}
