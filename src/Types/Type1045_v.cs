using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Godot;
using Recovered_a;
using Recovered_b;

namespace Recovered_B;

public static class Type1045_v
{

	[CompilerGenerated]
	private static bool field11004_A;

	[CompilerGenerated]
	private static bool field11005_a;

	[CompilerGenerated]
	private static bool field11006_B;

	[CompilerGenerated]
	private static bool field11007_b;

	[CompilerGenerated]
	private static double field11008_A;

	[CompilerGenerated]
	private static string field11009_A;

	[CompilerGenerated]
	private static string field11010_a = "user://shots";

	[CompilerGenerated]
	private static string[] field11011_A = Array.Empty<string>();

	private static bool field11012_C;

	public static bool Active
	{
		[CompilerGenerated]
		get
		{
			return field11004_A;
		}
		[CompilerGenerated]
		private set
		{
			field11004_A = value;
		}
	}

	public static bool Fast
	{
		[CompilerGenerated]
		get
		{
			return field11005_a;
		}
		[CompilerGenerated]
		private set
		{
			field11005_a = value;
		}
	}

	public static bool Keep
	{
		[CompilerGenerated]
		get
		{
			return field11006_B;
		}
		[CompilerGenerated]
		private set
		{
			field11006_B = value;
		}
	}

	public static bool NoShots
	{
		[CompilerGenerated]
		get
		{
			return field11007_b;
		}
		[CompilerGenerated]
		private set
		{
			field11007_b = value;
		}
	}

	public static double ShotPause
	{
		[CompilerGenerated]
		get
		{
			return field11008_A;
		}
		[CompilerGenerated]
		private set
		{
			field11008_A = value;
		}
	}

	public static string ScenarioName
	{
		[CompilerGenerated]
		get
		{
			return field11009_A;
		}
		[CompilerGenerated]
		private set
		{
			field11009_A = value;
		}
	}

	public static string OutDir
	{
		[CompilerGenerated]
		get
		{
			return field11010_a;
		}
		[CompilerGenerated]
		private set
		{
			field11010_a = value;
		}
	}

	public static string[] Extra
	{
		[CompilerGenerated]
		get
		{
			return field11011_A;
		}
		[CompilerGenerated]
		private set
		{
			field11011_A = value;
		}
	}

	public static void Method9974_A(string P_0)
	{
		if (!Type870_c.field7940_B)
		{
			throw new Exception(P_0);
		}
		GD.Print("[Soft] " + P_0);
	}

	public static void Method9975_A(string[] P_0)
	{
		List<string> list = new List<string>();
		for (int i = 0; i < P_0.Length; i++)
		{
			switch (P_0[i])
			{
			case "--scenario":
				if (i + 1 < P_0.Length)
				{
					ScenarioName = P_0[++i];
					Active = true;
					continue;
				}
				break;
			case "--outdir":
				if (i + 1 < P_0.Length)
				{
					OutDir = P_0[++i].Replace('\\', '/');
					continue;
				}
				break;
			case "--fast":
				Fast = true;
				continue;
			case "--keep":
				Keep = true;
				continue;
			case "--noshots":
				NoShots = true;
				continue;
			case "--shotpause":
				if (i + 1 < P_0.Length)
				{
					if (double.TryParse(P_0[++i], NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
					{
						ShotPause = result;
					}
					continue;
				}
				break;
			case "--list":
				field11012_C = true;
				Active = true;
				continue;
			}
			list.Add(P_0[i]);
		}
		Extra = list.ToArray();
	}

	private static Dictionary<string, (MethodInfo m, string desc)> Method9976_A()
	{
		Dictionary<string, (MethodInfo, string)> dictionary = new Dictionary<string, (MethodInfo, string)>();
		Type[] types = typeof(Type1045_v).Assembly.GetTypes();
		for (int i = 0; i < types.Length; i++)
		{
			MethodInfo[] methods = types[i].GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			foreach (MethodInfo methodInfo in methods)
			{
				Type1044_V customAttribute = methodInfo.GetCustomAttribute<Type1044_V>();
				if (customAttribute != null)
				{
					dictionary[customAttribute.Name] = (methodInfo, customAttribute.Description);
				}
			}
		}
		return dictionary;
	}

	public static async void Method9977_A(GameRoot P_0)
	{
		int exitCode = 0;
		try
		{
			Dictionary<string, (MethodInfo m, string desc)> dictionary = Method9976_A();
			if (field11012_C || ScenarioName == null || !dictionary.ContainsKey(ScenarioName))
			{
				GD.Print("[Shots] scenarios:");
				foreach (KeyValuePair<string, (MethodInfo, string)> item in dictionary.OrderBy((KeyValuePair<string, (MethodInfo m, string desc)> k) => k.Key))
				{
					GD.Print($"  {item.Key,-22} {item.Value.Item2}");
				}
				if (!field11012_C)
				{
					GD.PrintErr("[Shots] unknown scenario '" + ScenarioName + "'");
					exitCode = 1;
				}
			}
			else
			{
				Type1049_W type1049_W = new Type1049_W(P_0);
				await type1049_W.Method9992_A(2);
				GD.Print("[Shots] running '" + ScenarioName + "' -> " + OutDir);
				if (dictionary[ScenarioName].m.Invoke(null, new object[1] { type1049_W }) is Task task)
				{
					await task;
				}
				GD.Print("[Shots] scenario '" + ScenarioName + "' finished OK");
			}
		}
		catch (Exception ex)
		{
			Exception ex2;
			if (ex is TargetInvocationException)
			{
				Exception innerException = ex.InnerException;
				if (innerException != null)
				{
					ex2 = innerException;
					goto IL_0297;
				}
			}
			ex2 = ex;
			goto IL_0297;
			IL_0297:
			Exception value = ex2;
			GD.PrintErr($"[Shots] scenario '{ScenarioName}' FAILED: {value}");
			exitCode = 1;
		}
		if (!Keep)
		{
			await Method9978_a(P_0);
			P_0.GetTree().Quit(exitCode);
		}
	}

	private static async Task Method9978_a(GameRoot P_0)
	{
		_ = 1;
		try
		{
			SceneTree tree = P_0.GetTree();
			if (Type841_x.Audio != null)
			{
				Type841_x.Audio.field770_B = true;
			}
			foreach (AudioStreamPlayer item in P_0.Method10164_A<AudioStreamPlayer>())
			{
				item.Stop();
				item.Stream = null;
			}
			await P_0.ToSignal(tree.CreateTimer(0.4, processAlways: true, processInPhysics: false, ignoreTimeScale: true), SceneTreeTimer.SignalName.Timeout);
			for (int i = 0; i < 2; i++)
			{
				GC.Collect();
				GC.WaitForPendingFinalizers();
				await P_0.ToSignal(tree, SceneTree.SignalName.ProcessFrame);
			}
		}
		catch (Exception ex)
		{
			GD.Print("[Shots] quiesce skipped: " + ex.Message);
		}
	}
}
