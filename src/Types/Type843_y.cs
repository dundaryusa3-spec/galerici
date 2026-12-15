using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using Godot;

namespace Recovered_a;

public static class Type843_y
{

	public static void Method6434_A(GameRoot P_0)
	{
		List<(int, MethodInfo)> list = new List<(int, MethodInfo)>();
		Type[] types = typeof(Type843_y).Assembly.GetTypes();
		for (int i = 0; i < types.Length; i++)
		{
			MethodInfo[] methods = types[i].GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			foreach (MethodInfo methodInfo in methods)
			{
				Type842_Y customAttribute = methodInfo.GetCustomAttribute<Type842_Y>();
				if (customAttribute != null)
				{
					list.Add((customAttribute.Order, methodInfo));
				}
			}
		}
		list.Sort(((int order, MethodInfo m) a, (int order, MethodInfo m) b) => a.order.CompareTo(b.order));
		foreach (var item2 in list)
		{
			MethodInfo item = item2.Item2;
			try
			{
				item.Invoke(null, new object[1] { P_0 });
			}
			catch (Exception value)
			{
				GD.PushError($"[GameInit] {item.DeclaringType?.Name}.{item.Name} failed: {value}");
			}
		}
	}
}
