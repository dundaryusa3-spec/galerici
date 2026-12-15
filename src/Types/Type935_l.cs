using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Recovered_B;

[GeneratedCode("System.Text.Json.SourceGeneration", "10.0.15.2326")]
internal sealed class Type935_l : JsonSerializerContext, IJsonTypeInfoResolver
{

	private JsonTypeInfo<bool>? field8327_A;

	private JsonTypeInfo<Type929_i>? field8328_A;

	private JsonTypeInfo<Type930_J>? field8329_A;

	private JsonTypeInfo<Type931_j>? field8330_A;

	private JsonTypeInfo<Type934_L>? field8331_A;

	private JsonTypeInfo<Type933_k>? field8332_A;

	private JsonTypeInfo<Type932_K>? field8333_A;

	private JsonTypeInfo<Dictionary<string, int>>? field8334_A;

	private JsonTypeInfo<List<Type930_J>>? field8335_A;

	private JsonTypeInfo<List<Type933_k>>? field8336_A;

	private JsonTypeInfo<List<string>>? field8337_A;

	private JsonTypeInfo<int>? field8338_A;

	private JsonTypeInfo<long>? field8339_A;

	private JsonTypeInfo<string>? field8340_A;

	private static readonly JsonSerializerOptions field8341_A = new JsonSerializerOptions
	{
		WriteIndented = false
	};

	private const BindingFlags field8342_A = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

	[CompilerGenerated]
	private static readonly Type935_l field8343_A = new Type935_l(new JsonSerializerOptions(field8341_A));

	[CompilerGenerated]
	private readonly JsonSerializerOptions? field8344_a = field8341_A;

	private static readonly JsonEncodedText field8345_A = JsonEncodedText.Encode("server");

	private static readonly JsonEncodedText field8346_a = JsonEncodedText.Encode("id_perangkat");

	private static readonly JsonEncodedText field8347_B = JsonEncodedText.Encode("kunci");

	private static readonly JsonEncodedText field8348_b = JsonEncodedText.Encode("id_akun");

	private static readonly JsonEncodedText field8349_C = JsonEncodedText.Encode("penyegar");

	private static readonly JsonEncodedText field8350_c = JsonEncodedText.Encode("penyegar_berakhir");

	private static readonly JsonEncodedText field8351_D = JsonEncodedText.Encode("tiket");

	private static readonly JsonEncodedText field8352_d = JsonEncodedText.Encode("tiket_berakhir");

	private static readonly JsonEncodedText field8353_E = JsonEncodedText.Encode("tiket_tingkat");

	private static readonly JsonEncodedText field8354_e = JsonEncodedText.Encode("keaslian_lagi");

	private static readonly JsonEncodedText field8355_F = JsonEncodedText.Encode("kunci_attest");

	private static readonly JsonEncodedText field8356_f = JsonEncodedText.Encode("tautan");

	private static readonly JsonEncodedText field8357_G = JsonEncodedText.Encode("berhenti");

	private static readonly JsonEncodedText field8358_g = JsonEncodedText.Encode("kabar");

	private static readonly JsonEncodedText field8359_H = JsonEncodedText.Encode("id");

	private static readonly JsonEncodedText field8360_h = JsonEncodedText.Encode("akun");

	private static readonly JsonEncodedText field8361_I = JsonEncodedText.Encode("jalur");

	private static readonly JsonEncodedText field8362_i = JsonEncodedText.Encode("jenis");

	private static readonly JsonEncodedText field8363_J = JsonEncodedText.Encode("metode");

	private static readonly JsonEncodedText field8364_j = JsonEncodedText.Encode("alamat");

	private static readonly JsonEncodedText field8365_K = JsonEncodedText.Encode("isi");

	private static readonly JsonEncodedText field8366_k = JsonEncodedText.Encode("dibuat");

	private static readonly JsonEncodedText field8367_L = JsonEncodedText.Encode("coba");

	private static readonly JsonEncodedText field8368_l = JsonEncodedText.Encode("asing");

	private static readonly JsonEncodedText field8369_M = JsonEncodedText.Encode("tunggu");

	private static readonly JsonEncodedText field8370_m = JsonEncodedText.Encode("versi_tahan");

	private static readonly JsonEncodedText field8371_N = JsonEncodedText.Encode("antrean");

	private static readonly JsonEncodedText field8372_n = JsonEncodedText.Encode("plakat");

	private static readonly JsonEncodedText field8373_O = JsonEncodedText.Encode("dilihat");

	private static readonly JsonEncodedText field8374_o = JsonEncodedText.Encode("teks");

	private static readonly JsonEncodedText field8375_P = JsonEncodedText.Encode("diberi");

	private static readonly JsonEncodedText field8376_p = JsonEncodedText.Encode("toko");

	public JsonTypeInfo<bool> Boolean => field8327_A ?? (field8327_A = (JsonTypeInfo<bool>)base.Options.GetTypeInfo(typeof(bool)));

	public JsonTypeInfo<Type929_i> AccountFile => field8328_A ?? (field8328_A = (JsonTypeInfo<Type929_i>)base.Options.GetTypeInfo(typeof(Type929_i)));

	public JsonTypeInfo<Type930_J> OutboxEntry => field8329_A ?? (field8329_A = (JsonTypeInfo<Type930_J>)base.Options.GetTypeInfo(typeof(Type930_J)));

	public JsonTypeInfo<Type931_j> OutboxFile => field8330_A ?? (field8330_A = (JsonTypeInfo<Type931_j>)base.Options.GetTypeInfo(typeof(Type931_j)));

	public JsonTypeInfo<Type934_L> PlaqueFile => field8331_A ?? (field8331_A = (JsonTypeInfo<Type934_L>)base.Options.GetTypeInfo(typeof(Type934_L)));

	public JsonTypeInfo<Type933_k> PlaqueFileEntry => field8332_A ?? (field8332_A = (JsonTypeInfo<Type933_k>)base.Options.GetTypeInfo(typeof(Type933_k)));

	public JsonTypeInfo<Type932_K> RankSentFile => field8333_A ?? (field8333_A = (JsonTypeInfo<Type932_K>)base.Options.GetTypeInfo(typeof(Type932_K)));

	public JsonTypeInfo<Dictionary<string, int>> DictionaryStringInt32 => field8334_A ?? (field8334_A = (JsonTypeInfo<Dictionary<string, int>>)base.Options.GetTypeInfo(typeof(Dictionary<string, int>)));

	public JsonTypeInfo<List<Type930_J>> ListOutboxEntry => field8335_A ?? (field8335_A = (JsonTypeInfo<List<Type930_J>>)base.Options.GetTypeInfo(typeof(List<Type930_J>)));

	public JsonTypeInfo<List<Type933_k>> ListPlaqueFileEntry => field8336_A ?? (field8336_A = (JsonTypeInfo<List<Type933_k>>)base.Options.GetTypeInfo(typeof(List<Type933_k>)));

	public JsonTypeInfo<List<string>> ListString => field8337_A ?? (field8337_A = (JsonTypeInfo<List<string>>)base.Options.GetTypeInfo(typeof(List<string>)));

	public JsonTypeInfo<int> Int32 => field8338_A ?? (field8338_A = (JsonTypeInfo<int>)base.Options.GetTypeInfo(typeof(int)));

	public JsonTypeInfo<long> Int64 => field8339_A ?? (field8339_A = (JsonTypeInfo<long>)base.Options.GetTypeInfo(typeof(long)));

	public JsonTypeInfo<string> String => field8340_A ?? (field8340_A = (JsonTypeInfo<string>)base.Options.GetTypeInfo(typeof(string)));

	public static Type935_l Default
	{
		[CompilerGenerated]
		get
		{
			return field8343_A;
		}
	}

	protected override JsonSerializerOptions? GeneratedSerializerOptions
	{
		[CompilerGenerated]
		get
		{
			return field8344_a;
		}
	}

	private JsonTypeInfo<bool> Method7272_A(JsonSerializerOptions P_0)
	{
		if (!Method7319_A(P_0, out JsonTypeInfo<bool> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<bool>(P_0, JsonMetadataServices.BooleanConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Type929_i> Method7274_a(JsonSerializerOptions P_0)
	{
		if (!Method7319_A(P_0, out JsonTypeInfo<Type929_i> jsonTypeInfo))
		{
			JsonObjectInfoValues<Type929_i> objectInfo = new JsonObjectInfoValues<Type929_i>
			{
				ObjectCreator = () => new Type929_i(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext jsonSerializerContext) => Method7275_B(P_0),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Type929_i).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = Method7276_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] Method7275_B(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[14];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type929_i),
			Converter = null,
			Getter = (object obj) => ((Type929_i)obj).Server,
			Setter = delegate(object obj, string? value)
			{
				((Type929_i)obj).Server = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Server",
			JsonPropertyName = "server",
			AttributeProviderFactory = () => typeof(Type929_i).GetProperty("Server", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type929_i),
			Converter = null,
			Getter = (object obj) => ((Type929_i)obj).DeviceId,
			Setter = delegate(object obj, string? value)
			{
				((Type929_i)obj).DeviceId = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DeviceId",
			JsonPropertyName = "id_perangkat",
			AttributeProviderFactory = () => typeof(Type929_i).GetProperty("DeviceId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type929_i),
			Converter = null,
			Getter = (object obj) => ((Type929_i)obj).Key,
			Setter = delegate(object obj, string? value)
			{
				((Type929_i)obj).Key = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Key",
			JsonPropertyName = "kunci",
			AttributeProviderFactory = () => typeof(Type929_i).GetProperty("Key", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		JsonPropertyInfoValues<string> propertyInfo4 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type929_i),
			Converter = null,
			Getter = (object obj) => ((Type929_i)obj).AccountId,
			Setter = delegate(object obj, string? value)
			{
				((Type929_i)obj).AccountId = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "AccountId",
			JsonPropertyName = "id_akun",
			AttributeProviderFactory = () => typeof(Type929_i).GetProperty("AccountId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo4);
		JsonPropertyInfoValues<string> propertyInfo5 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type929_i),
			Converter = null,
			Getter = (object obj) => ((Type929_i)obj).RefreshToken,
			Setter = delegate(object obj, string? value)
			{
				((Type929_i)obj).RefreshToken = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RefreshToken",
			JsonPropertyName = "penyegar",
			AttributeProviderFactory = () => typeof(Type929_i).GetProperty("RefreshToken", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo5);
		JsonPropertyInfoValues<long> propertyInfo6 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type929_i),
			Converter = null,
			Getter = (object obj) => ((Type929_i)obj).RefreshExpiresAt,
			Setter = delegate(object obj, long refreshExpiresAt)
			{
				((Type929_i)obj).RefreshExpiresAt = refreshExpiresAt;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RefreshExpiresAt",
			JsonPropertyName = "penyegar_berakhir",
			AttributeProviderFactory = () => typeof(Type929_i).GetProperty("RefreshExpiresAt", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo6);
		JsonPropertyInfoValues<string> propertyInfo7 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type929_i),
			Converter = null,
			Getter = (object obj) => ((Type929_i)obj).Ticket,
			Setter = delegate(object obj, string? value)
			{
				((Type929_i)obj).Ticket = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Ticket",
			JsonPropertyName = "tiket",
			AttributeProviderFactory = () => typeof(Type929_i).GetProperty("Ticket", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo7);
		JsonPropertyInfoValues<long> propertyInfo8 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type929_i),
			Converter = null,
			Getter = (object obj) => ((Type929_i)obj).TicketExpiresAt,
			Setter = delegate(object obj, long ticketExpiresAt)
			{
				((Type929_i)obj).TicketExpiresAt = ticketExpiresAt;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "TicketExpiresAt",
			JsonPropertyName = "tiket_berakhir",
			AttributeProviderFactory = () => typeof(Type929_i).GetProperty("TicketExpiresAt", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo8);
		JsonPropertyInfoValues<string> propertyInfo9 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type929_i),
			Converter = null,
			Getter = (object obj) => ((Type929_i)obj).TicketTier,
			Setter = delegate(object obj, string? value)
			{
				((Type929_i)obj).TicketTier = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "TicketTier",
			JsonPropertyName = "tiket_tingkat",
			AttributeProviderFactory = () => typeof(Type929_i).GetProperty("TicketTier", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo9);
		JsonPropertyInfoValues<long> propertyInfo10 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type929_i),
			Converter = null,
			Getter = (object obj) => ((Type929_i)obj).AttestNotBefore,
			Setter = delegate(object obj, long attestNotBefore)
			{
				((Type929_i)obj).AttestNotBefore = attestNotBefore;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "AttestNotBefore",
			JsonPropertyName = "keaslian_lagi",
			AttributeProviderFactory = () => typeof(Type929_i).GetProperty("AttestNotBefore", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo10);
		JsonPropertyInfoValues<string> propertyInfo11 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type929_i),
			Converter = null,
			Getter = (object obj) => ((Type929_i)obj).AttestKeyId,
			Setter = delegate(object obj, string? value)
			{
				((Type929_i)obj).AttestKeyId = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "AttestKeyId",
			JsonPropertyName = "kunci_attest",
			AttributeProviderFactory = () => typeof(Type929_i).GetProperty("AttestKeyId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo11);
		JsonPropertyInfoValues<List<string>> propertyInfo12 = new JsonPropertyInfoValues<List<string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type929_i),
			Converter = null,
			Getter = (object obj) => ((Type929_i)obj).Links,
			Setter = delegate(object obj, List<string>? value)
			{
				((Type929_i)obj).Links = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Links",
			JsonPropertyName = "tautan",
			AttributeProviderFactory = () => typeof(Type929_i).GetProperty("Links", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<string>), Array.Empty<Type>(), null)
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo12);
		JsonPropertyInfoValues<bool> propertyInfo13 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type929_i),
			Converter = null,
			Getter = (object obj) => ((Type929_i)obj).Stopped,
			Setter = delegate(object obj, bool stopped)
			{
				((Type929_i)obj).Stopped = stopped;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Stopped",
			JsonPropertyName = "berhenti",
			AttributeProviderFactory = () => typeof(Type929_i).GetProperty("Stopped", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo13);
		JsonPropertyInfoValues<string> propertyInfo14 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type929_i),
			Converter = null,
			Getter = (object obj) => ((Type929_i)obj).Notice,
			Setter = delegate(object obj, string? value)
			{
				((Type929_i)obj).Notice = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Notice",
			JsonPropertyName = "kabar",
			AttributeProviderFactory = () => typeof(Type929_i).GetProperty("Notice", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[13] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo14);
		return array;
	}

	private void Method7276_A(Utf8JsonWriter P_0, Type929_i? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteString(field8345_A, value.Server);
		P_0.WriteString(field8346_a, value.DeviceId);
		P_0.WriteString(field8347_B, value.Key);
		P_0.WriteString(field8348_b, value.AccountId);
		P_0.WriteString(field8349_C, value.RefreshToken);
		P_0.WriteNumber(field8350_c, value.RefreshExpiresAt);
		P_0.WriteString(field8351_D, value.Ticket);
		P_0.WriteNumber(field8352_d, value.TicketExpiresAt);
		P_0.WriteString(field8353_E, value.TicketTier);
		P_0.WriteNumber(field8354_e, value.AttestNotBefore);
		P_0.WriteString(field8355_F, value.AttestKeyId);
		P_0.WritePropertyName(field8356_f);
		Method7308_A(P_0, value.Links);
		P_0.WriteBoolean(field8357_G, value.Stopped);
		P_0.WriteString(field8358_g, value.Notice);
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<Type930_J> Method7278_b(JsonSerializerOptions P_0)
	{
		if (!Method7319_A(P_0, out JsonTypeInfo<Type930_J> jsonTypeInfo))
		{
			JsonObjectInfoValues<Type930_J> objectInfo = new JsonObjectInfoValues<Type930_J>
			{
				ObjectCreator = () => new Type930_J(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext jsonSerializerContext) => Method7279_C(P_0),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Type930_J).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = Method7280_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] Method7279_C(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[13];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type930_J),
			Converter = null,
			Getter = (object obj) => ((Type930_J)obj).Id,
			Setter = delegate(object obj, string? value)
			{
				((Type930_J)obj).Id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Id",
			JsonPropertyName = "id",
			AttributeProviderFactory = () => typeof(Type930_J).GetProperty("Id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type930_J),
			Converter = null,
			Getter = (object obj) => ((Type930_J)obj).Account,
			Setter = delegate(object obj, string? value)
			{
				((Type930_J)obj).Account = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Account",
			JsonPropertyName = "akun",
			AttributeProviderFactory = () => typeof(Type930_J).GetProperty("Account", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type930_J),
			Converter = null,
			Getter = (object obj) => ((Type930_J)obj).Lane,
			Setter = delegate(object obj, string? value)
			{
				((Type930_J)obj).Lane = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Lane",
			JsonPropertyName = "jalur",
			AttributeProviderFactory = () => typeof(Type930_J).GetProperty("Lane", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		JsonPropertyInfoValues<string> propertyInfo4 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type930_J),
			Converter = null,
			Getter = (object obj) => ((Type930_J)obj).Kind,
			Setter = delegate(object obj, string? value)
			{
				((Type930_J)obj).Kind = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Kind",
			JsonPropertyName = "jenis",
			AttributeProviderFactory = () => typeof(Type930_J).GetProperty("Kind", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo4);
		JsonPropertyInfoValues<string> propertyInfo5 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type930_J),
			Converter = null,
			Getter = (object obj) => ((Type930_J)obj).Method,
			Setter = delegate(object obj, string? value)
			{
				((Type930_J)obj).Method = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Method",
			JsonPropertyName = "metode",
			AttributeProviderFactory = () => typeof(Type930_J).GetProperty("Method", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo5);
		JsonPropertyInfoValues<string> propertyInfo6 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type930_J),
			Converter = null,
			Getter = (object obj) => ((Type930_J)obj).Path,
			Setter = delegate(object obj, string? value)
			{
				((Type930_J)obj).Path = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Path",
			JsonPropertyName = "alamat",
			AttributeProviderFactory = () => typeof(Type930_J).GetProperty("Path", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo6);
		JsonPropertyInfoValues<string> propertyInfo7 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type930_J),
			Converter = null,
			Getter = (object obj) => ((Type930_J)obj).Body,
			Setter = delegate(object obj, string? value)
			{
				((Type930_J)obj).Body = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Body",
			JsonPropertyName = "isi",
			AttributeProviderFactory = () => typeof(Type930_J).GetProperty("Body", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo7);
		JsonPropertyInfoValues<bool> propertyInfo8 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type930_J),
			Converter = null,
			Getter = (object obj) => ((Type930_J)obj).Ticket,
			Setter = delegate(object obj, bool ticket)
			{
				((Type930_J)obj).Ticket = ticket;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Ticket",
			JsonPropertyName = "tiket",
			AttributeProviderFactory = () => typeof(Type930_J).GetProperty("Ticket", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo8);
		JsonPropertyInfoValues<long> propertyInfo9 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type930_J),
			Converter = null,
			Getter = (object obj) => ((Type930_J)obj).Created,
			Setter = delegate(object obj, long created)
			{
				((Type930_J)obj).Created = created;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Created",
			JsonPropertyName = "dibuat",
			AttributeProviderFactory = () => typeof(Type930_J).GetProperty("Created", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo9);
		JsonPropertyInfoValues<int> propertyInfo10 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type930_J),
			Converter = null,
			Getter = (object obj) => ((Type930_J)obj).Tries,
			Setter = delegate(object obj, int tries)
			{
				((Type930_J)obj).Tries = tries;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Tries",
			JsonPropertyName = "coba",
			AttributeProviderFactory = () => typeof(Type930_J).GetProperty("Tries", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo10);
		JsonPropertyInfoValues<int> propertyInfo11 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type930_J),
			Converter = null,
			Getter = (object obj) => ((Type930_J)obj).Foreign,
			Setter = delegate(object obj, int foreign)
			{
				((Type930_J)obj).Foreign = foreign;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Foreign",
			JsonPropertyName = "asing",
			AttributeProviderFactory = () => typeof(Type930_J).GetProperty("Foreign", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo11);
		JsonPropertyInfoValues<long> propertyInfo12 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type930_J),
			Converter = null,
			Getter = (object obj) => ((Type930_J)obj).NotBefore,
			Setter = delegate(object obj, long notBefore)
			{
				((Type930_J)obj).NotBefore = notBefore;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "NotBefore",
			JsonPropertyName = "tunggu",
			AttributeProviderFactory = () => typeof(Type930_J).GetProperty("NotBefore", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo12);
		JsonPropertyInfoValues<string> propertyInfo13 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type930_J),
			Converter = null,
			Getter = (object obj) => ((Type930_J)obj).HeldVersion,
			Setter = delegate(object obj, string? value)
			{
				((Type930_J)obj).HeldVersion = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "HeldVersion",
			JsonPropertyName = "versi_tahan",
			AttributeProviderFactory = () => typeof(Type930_J).GetProperty("HeldVersion", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo13);
		return array;
	}

	private void Method7280_A(Utf8JsonWriter P_0, Type930_J? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteString(field8359_H, value.Id);
		P_0.WriteString(field8360_h, value.Account);
		P_0.WriteString(field8361_I, value.Lane);
		P_0.WriteString(field8362_i, value.Kind);
		P_0.WriteString(field8363_J, value.Method);
		P_0.WriteString(field8364_j, value.Path);
		P_0.WriteString(field8365_K, value.Body);
		P_0.WriteBoolean(field8351_D, value.Ticket);
		P_0.WriteNumber(field8366_k, value.Created);
		P_0.WriteNumber(field8367_L, value.Tries);
		P_0.WriteNumber(field8368_l, value.Foreign);
		P_0.WriteNumber(field8369_M, value.NotBefore);
		P_0.WriteString(field8370_m, value.HeldVersion);
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<Type931_j> Method7282_c(JsonSerializerOptions P_0)
	{
		if (!Method7319_A(P_0, out JsonTypeInfo<Type931_j> jsonTypeInfo))
		{
			JsonObjectInfoValues<Type931_j> objectInfo = new JsonObjectInfoValues<Type931_j>
			{
				ObjectCreator = () => new Type931_j(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext jsonSerializerContext) => Method7283_D(P_0),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Type931_j).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = Method7284_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] Method7283_D(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[1];
		JsonPropertyInfoValues<List<Type930_J>> propertyInfo = new JsonPropertyInfoValues<List<Type930_J>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type931_j),
			Converter = null,
			Getter = (object obj) => ((Type931_j)obj).Entries,
			Setter = delegate(object obj, List<Type930_J>? value)
			{
				((Type931_j)obj).Entries = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Entries",
			JsonPropertyName = "antrean",
			AttributeProviderFactory = () => typeof(Type931_j).GetProperty("Entries", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<Type930_J>), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		return array;
	}

	private void Method7284_A(Utf8JsonWriter P_0, Type931_j? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WritePropertyName(field8371_N);
		Method7302_A(P_0, value.Entries);
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<Type934_L> Method7286_d(JsonSerializerOptions P_0)
	{
		if (!Method7319_A(P_0, out JsonTypeInfo<Type934_L> jsonTypeInfo))
		{
			JsonObjectInfoValues<Type934_L> objectInfo = new JsonObjectInfoValues<Type934_L>
			{
				ObjectCreator = () => new Type934_L(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext jsonSerializerContext) => Method7287_E(P_0),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Type934_L).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = Method7288_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] Method7287_E(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[3];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type934_L),
			Converter = null,
			Getter = (object obj) => ((Type934_L)obj).Account,
			Setter = delegate(object obj, string? value)
			{
				((Type934_L)obj).Account = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Account",
			JsonPropertyName = "akun",
			AttributeProviderFactory = () => typeof(Type934_L).GetProperty("Account", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		JsonPropertyInfoValues<List<Type933_k>> propertyInfo2 = new JsonPropertyInfoValues<List<Type933_k>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type934_L),
			Converter = null,
			Getter = (object obj) => ((Type934_L)obj).Plaques,
			Setter = delegate(object obj, List<Type933_k>? value)
			{
				((Type934_L)obj).Plaques = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Plaques",
			JsonPropertyName = "plakat",
			AttributeProviderFactory = () => typeof(Type934_L).GetProperty("Plaques", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<Type933_k>), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		JsonPropertyInfoValues<List<string>> propertyInfo3 = new JsonPropertyInfoValues<List<string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type934_L),
			Converter = null,
			Getter = (object obj) => ((Type934_L)obj).Seen,
			Setter = delegate(object obj, List<string>? value)
			{
				((Type934_L)obj).Seen = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Seen",
			JsonPropertyName = "dilihat",
			AttributeProviderFactory = () => typeof(Type934_L).GetProperty("Seen", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<string>), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		return array;
	}

	private void Method7288_A(Utf8JsonWriter P_0, Type934_L? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteString(field8360_h, value.Account);
		P_0.WritePropertyName(field8372_n);
		Method7305_A(P_0, value.Plaques);
		P_0.WritePropertyName(field8373_O);
		Method7308_A(P_0, value.Seen);
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<Type933_k> Method7290_e(JsonSerializerOptions P_0)
	{
		if (!Method7319_A(P_0, out JsonTypeInfo<Type933_k> jsonTypeInfo))
		{
			JsonObjectInfoValues<Type933_k> objectInfo = new JsonObjectInfoValues<Type933_k>
			{
				ObjectCreator = () => new Type933_k(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext jsonSerializerContext) => Method7291_F(P_0),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Type933_k).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = Method7292_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] Method7291_F(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[3];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type933_k),
			Converter = null,
			Getter = (object obj) => ((Type933_k)obj).Kind,
			Setter = delegate(object obj, string? value)
			{
				((Type933_k)obj).Kind = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Kind",
			JsonPropertyName = "jenis",
			AttributeProviderFactory = () => typeof(Type933_k).GetProperty("Kind", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type933_k),
			Converter = null,
			Getter = (object obj) => ((Type933_k)obj).Text,
			Setter = delegate(object obj, string? value)
			{
				((Type933_k)obj).Text = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Text",
			JsonPropertyName = "teks",
			AttributeProviderFactory = () => typeof(Type933_k).GetProperty("Text", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		JsonPropertyInfoValues<long> propertyInfo3 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type933_k),
			Converter = null,
			Getter = (object obj) => ((Type933_k)obj).GrantedAt,
			Setter = delegate(object obj, long grantedAt)
			{
				((Type933_k)obj).GrantedAt = grantedAt;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "GrantedAt",
			JsonPropertyName = "diberi",
			AttributeProviderFactory = () => typeof(Type933_k).GetProperty("GrantedAt", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		return array;
	}

	private void Method7292_A(Utf8JsonWriter P_0, Type933_k? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteString(field8362_i, value.Kind);
		P_0.WriteString(field8374_o, value.Text);
		P_0.WriteNumber(field8375_P, value.GrantedAt);
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<Type932_K> Method7294_f(JsonSerializerOptions P_0)
	{
		if (!Method7319_A(P_0, out JsonTypeInfo<Type932_K> jsonTypeInfo))
		{
			JsonObjectInfoValues<Type932_K> objectInfo = new JsonObjectInfoValues<Type932_K>
			{
				ObjectCreator = () => new Type932_K(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext jsonSerializerContext) => Method7295_G(P_0),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Type932_K).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = Method7296_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] Method7295_G(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type932_K),
			Converter = null,
			Getter = (object obj) => ((Type932_K)obj).Account,
			Setter = delegate(object obj, string? value)
			{
				((Type932_K)obj).Account = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Account",
			JsonPropertyName = "akun",
			AttributeProviderFactory = () => typeof(Type932_K).GetProperty("Account", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		JsonPropertyInfoValues<Dictionary<string, int>> propertyInfo2 = new JsonPropertyInfoValues<Dictionary<string, int>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type932_K),
			Converter = null,
			Getter = (object obj) => ((Type932_K)obj).Shops,
			Setter = delegate(object obj, Dictionary<string, int>? value)
			{
				((Type932_K)obj).Shops = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Shops",
			JsonPropertyName = "toko",
			AttributeProviderFactory = () => typeof(Type932_K).GetProperty("Shops", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Dictionary<string, int>), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		return array;
	}

	private void Method7296_A(Utf8JsonWriter P_0, Type932_K? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteString(field8360_h, value.Account);
		P_0.WritePropertyName(field8376_p);
		Method7299_A(P_0, value.Shops);
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<Dictionary<string, int>> Method7298_g(JsonSerializerOptions P_0)
	{
		if (!Method7319_A(P_0, out JsonTypeInfo<Dictionary<string, int>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<string, int>> collectionInfo = new JsonCollectionInfoValues<Dictionary<string, int>>
			{
				ObjectCreator = () => new Dictionary<string, int>(),
				SerializeHandler = Method7299_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<string, int>, string, int>(P_0, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void Method7299_A(Utf8JsonWriter P_0, Dictionary<string, int>? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		foreach (KeyValuePair<string, int> item in value)
		{
			P_0.WriteNumber(item.Key, item.Value);
		}
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<List<Type930_J>> Method7301_H(JsonSerializerOptions P_0)
	{
		if (!Method7319_A(P_0, out JsonTypeInfo<List<Type930_J>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<Type930_J>> collectionInfo = new JsonCollectionInfoValues<List<Type930_J>>
			{
				ObjectCreator = () => new List<Type930_J>(),
				SerializeHandler = Method7302_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<Type930_J>, Type930_J>(P_0, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void Method7302_A(Utf8JsonWriter P_0, List<Type930_J>? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			Method7280_A(P_0, value[i]);
		}
		P_0.WriteEndArray();
	}

	private JsonTypeInfo<List<Type933_k>> Method7304_h(JsonSerializerOptions P_0)
	{
		if (!Method7319_A(P_0, out JsonTypeInfo<List<Type933_k>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<Type933_k>> collectionInfo = new JsonCollectionInfoValues<List<Type933_k>>
			{
				ObjectCreator = () => new List<Type933_k>(),
				SerializeHandler = Method7305_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<Type933_k>, Type933_k>(P_0, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void Method7305_A(Utf8JsonWriter P_0, List<Type933_k>? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			Method7292_A(P_0, value[i]);
		}
		P_0.WriteEndArray();
	}

	private JsonTypeInfo<List<string>> Method7307_I(JsonSerializerOptions P_0)
	{
		if (!Method7319_A(P_0, out JsonTypeInfo<List<string>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<string>> collectionInfo = new JsonCollectionInfoValues<List<string>>
			{
				ObjectCreator = () => new List<string>(),
				SerializeHandler = Method7308_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<string>, string>(P_0, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void Method7308_A(Utf8JsonWriter P_0, List<string>? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			P_0.WriteStringValue(value[i]);
		}
		P_0.WriteEndArray();
	}

	private JsonTypeInfo<int> Method7310_i(JsonSerializerOptions P_0)
	{
		if (!Method7319_A(P_0, out JsonTypeInfo<int> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<int>(P_0, JsonMetadataServices.Int32Converter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<long> Method7312_J(JsonSerializerOptions P_0)
	{
		if (!Method7319_A(P_0, out JsonTypeInfo<long> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<long>(P_0, JsonMetadataServices.Int64Converter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<string> Method7314_j(JsonSerializerOptions P_0)
	{
		if (!Method7319_A(P_0, out JsonTypeInfo<string> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<string>(P_0, JsonMetadataServices.StringConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	public Type935_l()
		: base(null)
	{
	}

	public Type935_l(JsonSerializerOptions P_0)
		: base(P_0)
	{
	}

	private static bool Method7319_A<TJsonMetadataType>(JsonSerializerOptions P_0, out JsonTypeInfo<TJsonMetadataType> P_1)
	{
		JsonConverter jsonConverter = Method7320_A(typeof(TJsonMetadataType), P_0);
		if (jsonConverter != null)
		{
			P_1 = JsonMetadataServices.CreateValueInfo<TJsonMetadataType>(P_0, jsonConverter);
			return true;
		}
		P_1 = null;
		return false;
	}

	private static JsonConverter? Method7320_A(Type P_0, JsonSerializerOptions P_1)
	{
		for (int i = 0; i < P_1.Converters.Count; i++)
		{
			JsonConverter jsonConverter = P_1.Converters[i];
			if (jsonConverter != null && jsonConverter.CanConvert(P_0))
			{
				return Method7321_A(P_0, jsonConverter, P_1, false);
			}
		}
		return null;
	}

	private static JsonConverter Method7321_A(Type P_0, JsonConverter P_1, JsonSerializerOptions P_2, bool P_3 = true)
	{
		if (P_3 && !P_1.CanConvert(P_0))
		{
			throw new InvalidOperationException($"The converter '{P_1.GetType()}' is not compatible with the type '{P_0}'.");
		}
		if (P_1 is JsonConverterFactory jsonConverterFactory)
		{
			P_1 = jsonConverterFactory.CreateConverter(P_0, P_2);
			if (P_1 == null || P_1 is JsonConverterFactory)
			{
				throw new InvalidOperationException($"The converter '{jsonConverterFactory.GetType()}' cannot return null or a JsonConverterFactory instance.");
			}
		}
		return P_1;
	}

	public override JsonTypeInfo? GetTypeInfo(Type P_0)
	{
		base.Options.TryGetTypeInfo(P_0, out JsonTypeInfo typeInfo);
		return typeInfo;
	}

	private JsonTypeInfo? Virtual_a(Type P_0, JsonSerializerOptions P_1)
	{
		if (P_0 == typeof(bool))
		{
			return Method7272_A(P_1);
		}
		if (P_0 == typeof(Type929_i))
		{
			return Method7274_a(P_1);
		}
		if (P_0 == typeof(Type930_J))
		{
			return Method7278_b(P_1);
		}
		if (P_0 == typeof(Type931_j))
		{
			return Method7282_c(P_1);
		}
		if (P_0 == typeof(Type934_L))
		{
			return Method7286_d(P_1);
		}
		if (P_0 == typeof(Type933_k))
		{
			return Method7290_e(P_1);
		}
		if (P_0 == typeof(Type932_K))
		{
			return Method7294_f(P_1);
		}
		if (P_0 == typeof(Dictionary<string, int>))
		{
			return Method7298_g(P_1);
		}
		if (P_0 == typeof(List<Type930_J>))
		{
			return Method7301_H(P_1);
		}
		if (P_0 == typeof(List<Type933_k>))
		{
			return Method7304_h(P_1);
		}
		if (P_0 == typeof(List<string>))
		{
			return Method7307_I(P_1);
		}
		if (P_0 == typeof(int))
		{
			return Method7310_i(P_1);
		}
		if (P_0 == typeof(long))
		{
			return Method7312_J(P_1);
		}
		if (P_0 == typeof(string))
		{
			return Method7314_j(P_1);
		}
		return null;
	}

	JsonTypeInfo? IJsonTypeInfoResolver.GetTypeInfo(Type P_0, JsonSerializerOptions P_1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in Virtual_a
		return this.Virtual_a(P_0, P_1);
	}
}
