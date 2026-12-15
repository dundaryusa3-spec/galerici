using System;
using System.Collections.Generic;
using System.Reflection;
using Godot;
using Recovered_f;
using ServisJaya;

namespace Recovered_a;

public static class Type736_p
{
	private static Dictionary<StepKind, Type> field7068_A;

	private static readonly Dictionary<StepKind, Type> field7069_a = new Dictionary<StepKind, Type>();

	private static void Method5689_A()
	{
		if (field7068_A != null)
		{
			return;
		}
		field7068_A = new Dictionary<StepKind, Type>();
		Type[] types = typeof(Type736_p).Assembly.GetTypes();
		foreach (Type type in types)
		{
			if (type.IsAbstract || !typeof(MiniGame).IsAssignableFrom(type))
			{
				continue;
			}
			foreach (Type730_o customAttribute in type.GetCustomAttributes<Type730_o>())
			{
				if (field7068_A.TryGetValue(customAttribute.Kind, out var value) && value != type)
				{
					GD.PushWarning($"[Bench] two minigames registered for {customAttribute.Kind}: {value.Name} and {type.Name} (using {type.Name})");
				}
				field7068_A[customAttribute.Kind] = type;
			}
		}
	}

	public static bool Method5690_A(StepKind P_0)
	{
		Method5689_A();
		return field7068_A.ContainsKey(P_0);
	}

	public static Type Method5691_a(StepKind P_0)
	{
		Method5689_A();
		if (field7069_a.TryGetValue(P_0, out var value))
		{
			return value;
		}
		if (!field7068_A.TryGetValue(P_0, out var value2))
		{
			return typeof(FallbackGame);
		}
		return value2;
	}

	public static void Method5692_A(StepKind P_0, Type P_1)
	{
		if (P_1 == null)
		{
			field7069_a.Remove(P_0);
		}
		else if (!typeof(MiniGame).IsAssignableFrom(P_1) || P_1.IsAbstract)
		{
			GD.PushError("[Bench] " + P_1.Name + " is not a MiniGame");
		}
		else
		{
			field7069_a[P_0] = P_1;
		}
	}

	public static void Method5693_a()
	{
		field7069_a.Clear();
	}

	public static MiniGame Method5694_B(StepKind P_0)
	{
		Method5689_A();
		MiniGame miniGame = null;
		if (field7069_a.TryGetValue(P_0, out var value) || field7068_A.TryGetValue(P_0, out value))
		{
			try
			{
				miniGame = Activator.CreateInstance(value) as MiniGame;
			}
			catch (Exception value2)
			{
				GD.PushError($"[Bench] cannot create minigame {value.Name}: {value2}");
			}
		}
		if (miniGame == null)
		{
			miniGame = new FallbackGame();
		}
		miniGame.Name = miniGame.GetType().Name;
		return miniGame;
	}
}
