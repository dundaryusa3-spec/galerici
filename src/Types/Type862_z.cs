using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using Recovered_b;

namespace Recovered_a;

public sealed class Type862_z
{
	[CompilerGenerated]
	private int field7741_A;

	[CompilerGenerated]
	private string field7742_A;

	[CompilerGenerated]
	private string field7743_a;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return field7741_A;
		}
		[CompilerGenerated]
		set
		{
			field7741_A = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return field7742_A;
		}
		[CompilerGenerated]
		set
		{
			field7742_A = value;
		}
	}

	public string ArchetypeId
	{
		[CompilerGenerated]
		get
		{
			return field7743_a;
		}
		[CompilerGenerated]
		set
		{
			field7743_a = value;
		}
	}

	[JsonIgnore]
	public Type1096_F Arch => Type1082_a.Method10209_D(ArchetypeId);

	[JsonIgnore]
	public string Model => Arch?.Model;

	[JsonIgnore]
	public string Voice => Arch?.Voice ?? "bapak";
}
