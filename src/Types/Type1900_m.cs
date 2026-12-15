using System;
using System.Linq;
using System.Runtime.CompilerServices;
using Godot;
using Recovered_b;

namespace Recovered_D;

public sealed class Type1900_m
{

	public string field16371_A;

	public Control field16372_A;

	public string field16373_a = "";

	public string Text
	{
		get
		{
			if (field16372_A != null && GodotObject.IsInstanceValid(field16372_A))
			{
				return string.Join(" | ", from P_0 in field16372_A.Method10164_A<Label>()
					where P_0.Visible && P_0.Text.Length > 0
					select P_0.Text);
			}
			return "";
		}
	}
}
