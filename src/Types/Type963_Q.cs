using System;
using System.Runtime.CompilerServices;
using System.Text;
using Godot;
using Recovered_B;

namespace Recovered_I;

public sealed class Type963_Q : Type962_o
{

	public const double field8590_A = 20.0;

	private readonly Node field8591_A;

	private int field8592_A;

	public int Waiting => field8592_A;

	public Type963_Q(Node P_0)
	{
		field8591_A = new Node
		{
			Name = "ServerLink",
			ProcessMode = Node.ProcessModeEnum.Always
		};
		P_0.AddChild(field8591_A, forceReadableName: false, Node.InternalMode.Disabled);
	}

	public void Virtual_A(string P_0, string P_1, string[] P_2, string P_3, Action<int, string, string> P_4)
	{
		HttpRequest httpRequest = null;
		try
		{
			httpRequest = new HttpRequest
			{
				Timeout = 20.0,
				BodySizeLimit = 1048576,
				MaxRedirects = 0,
				UseThreads = true
			};
			field8591_A.AddChild(httpRequest, forceReadableName: false, Node.InternalMode.Disabled);
			HttpRequest field8596_A = httpRequest;
			bool field8595_A = false;
			field8596_A.RequestCompleted += delegate(long num, long num2, string[] array2, byte[] array)
			{
				if (!field8595_A)
				{
					field8595_A = true;
					field8592_A--;
					field8596_A.QueueFree();
					if (num != 0L)
					{
						Action<int, string, string> action = P_4;
						HttpRequest.Result result = (HttpRequest.Result)num;
						action(0, "", result.ToString());
					}
					else
					{
						P_4((int)num2, (array == null) ? "" : Encoding.UTF8.GetString(array), null);
					}
				}
			};
			HttpClient.Method method = P_1 switch
			{
				"POST" => HttpClient.Method.Post, 
				"PUT" => HttpClient.Method.Put, 
				"DELETE" => HttpClient.Method.Delete, 
				_ => HttpClient.Method.Get, 
			};
			field8592_A++;
			Error error = field8596_A.Request(P_0, P_2, method, P_3 ?? "");
			if (error != Error.Ok)
			{
				field8595_A = true;
				field8592_A--;
				field8596_A.QueueFree();
				Method7569_A(P_4, "request: " + error);
			}
		}
		catch (Exception ex)
		{
			httpRequest?.QueueFree();
			Method7569_A(P_4, ex.Message);
		}
	}

	private static void Method7569_A(Action<int, string, string> P_0, string P_1)
	{
		Callable.From(delegate
		{
			P_0(0, "", P_1);
		}).CallDeferred();
	}
}
