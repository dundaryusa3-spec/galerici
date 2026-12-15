using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace Recovered_B;

public sealed class Type929_i
{
	[CompilerGenerated]
	private string field8291_A = "";

	[CompilerGenerated]
	private string field8292_a = "";

	[CompilerGenerated]
	private string field8293_B = "";

	[CompilerGenerated]
	private string field8294_b = "";

	[CompilerGenerated]
	private string field8295_C = "";

	[CompilerGenerated]
	private long field8296_A;

	[CompilerGenerated]
	private string field8297_c = "";

	[CompilerGenerated]
	private long field8298_a;

	[CompilerGenerated]
	private string field8299_D = "";

	[CompilerGenerated]
	private long field8300_B;

	[CompilerGenerated]
	private string field8301_d = "";

	[CompilerGenerated]
	private List<string> field8302_A = new List<string>();

	[CompilerGenerated]
	private bool field8303_A;

	[CompilerGenerated]
	private string field8304_E = "";

	[JsonPropertyName("server")]
	public string Server
	{
		[CompilerGenerated]
		get
		{
			return field8291_A;
		}
		[CompilerGenerated]
		set
		{
			field8291_A = value;
		}
	}

	[JsonPropertyName("id_perangkat")]
	public string DeviceId
	{
		[CompilerGenerated]
		get
		{
			return field8292_a;
		}
		[CompilerGenerated]
		set
		{
			field8292_a = value;
		}
	}

	[JsonPropertyName("kunci")]
	public string Key
	{
		[CompilerGenerated]
		get
		{
			return field8293_B;
		}
		[CompilerGenerated]
		set
		{
			field8293_B = value;
		}
	}

	[JsonPropertyName("id_akun")]
	public string AccountId
	{
		[CompilerGenerated]
		get
		{
			return field8294_b;
		}
		[CompilerGenerated]
		set
		{
			field8294_b = value;
		}
	}

	[JsonPropertyName("penyegar")]
	public string RefreshToken
	{
		[CompilerGenerated]
		get
		{
			return field8295_C;
		}
		[CompilerGenerated]
		set
		{
			field8295_C = value;
		}
	}

	[JsonPropertyName("penyegar_berakhir")]
	public long RefreshExpiresAt
	{
		[CompilerGenerated]
		get
		{
			return field8296_A;
		}
		[CompilerGenerated]
		set
		{
			field8296_A = value;
		}
	}

	[JsonPropertyName("tiket")]
	public string Ticket
	{
		[CompilerGenerated]
		get
		{
			return field8297_c;
		}
		[CompilerGenerated]
		set
		{
			field8297_c = value;
		}
	}

	[JsonPropertyName("tiket_berakhir")]
	public long TicketExpiresAt
	{
		[CompilerGenerated]
		get
		{
			return field8298_a;
		}
		[CompilerGenerated]
		set
		{
			field8298_a = value;
		}
	}

	[JsonPropertyName("tiket_tingkat")]
	public string TicketTier
	{
		[CompilerGenerated]
		get
		{
			return field8299_D;
		}
		[CompilerGenerated]
		set
		{
			field8299_D = value;
		}
	}

	[JsonPropertyName("keaslian_lagi")]
	public long AttestNotBefore
	{
		[CompilerGenerated]
		get
		{
			return field8300_B;
		}
		[CompilerGenerated]
		set
		{
			field8300_B = value;
		}
	}

	[JsonPropertyName("kunci_attest")]
	public string AttestKeyId
	{
		[CompilerGenerated]
		get
		{
			return field8301_d;
		}
		[CompilerGenerated]
		set
		{
			field8301_d = value;
		}
	}

	[JsonPropertyName("tautan")]
	public List<string> Links
	{
		[CompilerGenerated]
		get
		{
			return field8302_A;
		}
		[CompilerGenerated]
		set
		{
			field8302_A = value;
		}
	}

	[JsonPropertyName("berhenti")]
	public bool Stopped
	{
		[CompilerGenerated]
		get
		{
			return field8303_A;
		}
		[CompilerGenerated]
		set
		{
			field8303_A = value;
		}
	}

	[JsonPropertyName("kabar")]
	public string Notice
	{
		[CompilerGenerated]
		get
		{
			return field8304_E;
		}
		[CompilerGenerated]
		set
		{
			field8304_E = value;
		}
	}
}
