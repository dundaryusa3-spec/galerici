using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Recovered_a;

[GeneratedCode("System.Text.Json.SourceGeneration", "10.0.15.2326")]
internal sealed class Type807_w : JsonSerializerContext, IJsonTypeInfoResolver
{

	private JsonTypeInfo<bool>? field7418_A;

	private JsonTypeInfo<Type792_W.Type794_a>? field7419_A;

	private JsonTypeInfo<Type792_W.Type798_c>? field7420_A;

	private JsonTypeInfo<Type792_W.Type796_b>? field7421_A;

	private JsonTypeInfo<Type792_W.Type797_C>? field7422_A;

	private JsonTypeInfo<Dictionary<string, Type792_W.Type797_C>>? field7423_A;

	private JsonTypeInfo<List<Type792_W.Type796_b>>? field7424_A;

	private JsonTypeInfo<int>? field7425_A;

	private JsonTypeInfo<long>? field7426_A;

	private JsonTypeInfo<string>? field7427_A;

	private static readonly JsonSerializerOptions field7428_A = new JsonSerializerOptions();

	private const BindingFlags field7429_A = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

	[CompilerGenerated]
	private static readonly Type807_w field7430_A = new Type807_w(new JsonSerializerOptions(field7428_A));

	[CompilerGenerated]
	private readonly JsonSerializerOptions? field7431_a = field7428_A;

	private static readonly JsonEncodedText field7432_A = JsonEncodedText.Encode("Rev");

	private static readonly JsonEncodedText field7433_a = JsonEncodedText.Encode("Device");

	private static readonly JsonEncodedText field7434_B = JsonEncodedText.Encode("Time");

	private static readonly JsonEncodedText field7435_b = JsonEncodedText.Encode("Slot");

	private static readonly JsonEncodedText field7436_C = JsonEncodedText.Encode("Player");

	private static readonly JsonEncodedText field7437_c = JsonEncodedText.Encode("Slots");

	private static readonly JsonEncodedText field7438_D = JsonEncodedText.Encode("Server");

	private static readonly JsonEncodedText field7439_d = JsonEncodedText.Encode("Hash");

	private static readonly JsonEncodedText field7440_E = JsonEncodedText.Encode("Sent");

	public JsonTypeInfo<bool> Boolean => field7418_A ?? (field7418_A = (JsonTypeInfo<bool>)base.Options.GetTypeInfo(typeof(bool)));

	public JsonTypeInfo<Type792_W.Type794_a> Meta => field7419_A ?? (field7419_A = (JsonTypeInfo<Type792_W.Type794_a>)base.Options.GetTypeInfo(typeof(Type792_W.Type794_a)));

	public JsonTypeInfo<Type792_W.Type798_c> Notes => field7420_A ?? (field7420_A = (JsonTypeInfo<Type792_W.Type798_c>)base.Options.GetTypeInfo(typeof(Type792_W.Type798_c)));

	public JsonTypeInfo<Type792_W.Type796_b> SentNote => field7421_A ?? (field7421_A = (JsonTypeInfo<Type792_W.Type796_b>)base.Options.GetTypeInfo(typeof(Type792_W.Type796_b)));

	public JsonTypeInfo<Type792_W.Type797_C> SlotNote => field7422_A ?? (field7422_A = (JsonTypeInfo<Type792_W.Type797_C>)base.Options.GetTypeInfo(typeof(Type792_W.Type797_C)));

	public JsonTypeInfo<Dictionary<string, Type792_W.Type797_C>> DictionaryStringSlotNote => field7423_A ?? (field7423_A = (JsonTypeInfo<Dictionary<string, Type792_W.Type797_C>>)base.Options.GetTypeInfo(typeof(Dictionary<string, Type792_W.Type797_C>)));

	public JsonTypeInfo<List<Type792_W.Type796_b>> ListSentNote => field7424_A ?? (field7424_A = (JsonTypeInfo<List<Type792_W.Type796_b>>)base.Options.GetTypeInfo(typeof(List<Type792_W.Type796_b>)));

	public JsonTypeInfo<int> Int32 => field7425_A ?? (field7425_A = (JsonTypeInfo<int>)base.Options.GetTypeInfo(typeof(int)));

	public JsonTypeInfo<long> Int64 => field7426_A ?? (field7426_A = (JsonTypeInfo<long>)base.Options.GetTypeInfo(typeof(long)));

	public JsonTypeInfo<string> String => field7427_A ?? (field7427_A = (JsonTypeInfo<string>)base.Options.GetTypeInfo(typeof(string)));

	public static Type807_w Default
	{
		[CompilerGenerated]
		get
		{
			return field7430_A;
		}
	}

	protected override JsonSerializerOptions? GeneratedSerializerOptions
	{
		[CompilerGenerated]
		get
		{
			return field7431_a;
		}
	}

	private JsonTypeInfo<bool> Method6137_A(JsonSerializerOptions P_0)
	{
		if (!Method6170_A(P_0, out JsonTypeInfo<bool> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<bool>(P_0, JsonMetadataServices.BooleanConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<Type792_W.Type794_a> Method6139_a(JsonSerializerOptions P_0)
	{
		if (!Method6170_A(P_0, out JsonTypeInfo<Type792_W.Type794_a> jsonTypeInfo))
		{
			JsonObjectInfoValues<Type792_W.Type794_a> objectInfo = new JsonObjectInfoValues<Type792_W.Type794_a>
			{
				ObjectCreator = () => new Type792_W.Type794_a(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext jsonSerializerContext) => Method6140_B(P_0),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Type792_W.Type794_a).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = Method6141_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] Method6140_B(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[4];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type792_W.Type794_a),
			Converter = null,
			Getter = (object obj) => ((Type792_W.Type794_a)obj).Rev,
			Setter = delegate(object obj, string? value)
			{
				((Type792_W.Type794_a)obj).Rev = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Rev",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type792_W.Type794_a).GetProperty("Rev", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type792_W.Type794_a),
			Converter = null,
			Getter = (object obj) => ((Type792_W.Type794_a)obj).Device,
			Setter = delegate(object obj, string? value)
			{
				((Type792_W.Type794_a)obj).Device = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Device",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type792_W.Type794_a).GetProperty("Device", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		JsonPropertyInfoValues<long> propertyInfo3 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type792_W.Type794_a),
			Converter = null,
			Getter = (object obj) => ((Type792_W.Type794_a)obj).Time,
			Setter = delegate(object obj, long time)
			{
				((Type792_W.Type794_a)obj).Time = time;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Time",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type792_W.Type794_a).GetProperty("Time", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(long), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		JsonPropertyInfoValues<int> propertyInfo4 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type792_W.Type794_a),
			Converter = null,
			Getter = (object obj) => ((Type792_W.Type794_a)obj).Slot,
			Setter = delegate(object obj, int slot)
			{
				((Type792_W.Type794_a)obj).Slot = slot;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Slot",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type792_W.Type794_a).GetProperty("Slot", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null)
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo4);
		return array;
	}

	private void Method6141_A(Utf8JsonWriter P_0, Type792_W.Type794_a? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteString(field7432_A, value.Rev);
		P_0.WriteString(field7433_a, value.Device);
		P_0.WriteNumber(field7434_B, value.Time);
		P_0.WriteNumber(field7435_b, value.Slot);
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<Type792_W.Type798_c> Method6143_b(JsonSerializerOptions P_0)
	{
		if (!Method6170_A(P_0, out JsonTypeInfo<Type792_W.Type798_c> jsonTypeInfo))
		{
			JsonObjectInfoValues<Type792_W.Type798_c> objectInfo = new JsonObjectInfoValues<Type792_W.Type798_c>
			{
				ObjectCreator = () => new Type792_W.Type798_c(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext jsonSerializerContext) => Method6144_C(P_0),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Type792_W.Type798_c).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = Method6145_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] Method6144_C(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[3];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type792_W.Type798_c),
			Converter = null,
			Getter = (object obj) => ((Type792_W.Type798_c)obj).Player,
			Setter = delegate(object obj, string? value)
			{
				((Type792_W.Type798_c)obj).Player = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Player",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type792_W.Type798_c).GetProperty("Player", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		JsonPropertyInfoValues<Dictionary<string, Type792_W.Type797_C>> propertyInfo2 = new JsonPropertyInfoValues<Dictionary<string, Type792_W.Type797_C>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type792_W.Type798_c),
			Converter = null,
			Getter = (object obj) => ((Type792_W.Type798_c)obj).Slots,
			Setter = delegate(object obj, Dictionary<string, Type792_W.Type797_C>? value)
			{
				((Type792_W.Type798_c)obj).Slots = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Slots",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type792_W.Type798_c).GetProperty("Slots", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(Dictionary<string, Type792_W.Type797_C>), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		JsonPropertyInfoValues<bool> propertyInfo3 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type792_W.Type798_c),
			Converter = null,
			Getter = (object obj) => ((Type792_W.Type798_c)obj).Server,
			Setter = delegate(object obj, bool server)
			{
				((Type792_W.Type798_c)obj).Server = server;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Server",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type792_W.Type798_c).GetProperty("Server", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		return array;
	}

	private void Method6145_A(Utf8JsonWriter P_0, Type792_W.Type798_c? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteString(field7436_C, value.Player);
		P_0.WritePropertyName(field7437_c);
		Method6156_A(P_0, value.Slots);
		P_0.WriteBoolean(field7438_D, value.Server);
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<Type792_W.Type796_b> Method6147_c(JsonSerializerOptions P_0)
	{
		if (!Method6170_A(P_0, out JsonTypeInfo<Type792_W.Type796_b> jsonTypeInfo))
		{
			JsonObjectInfoValues<Type792_W.Type796_b> objectInfo = new JsonObjectInfoValues<Type792_W.Type796_b>
			{
				ObjectCreator = () => new Type792_W.Type796_b(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext jsonSerializerContext) => Method6148_D(P_0),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Type792_W.Type796_b).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = Method6149_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] Method6148_D(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type792_W.Type796_b),
			Converter = null,
			Getter = (object obj) => ((Type792_W.Type796_b)obj).Rev,
			Setter = delegate(object obj, string? value)
			{
				((Type792_W.Type796_b)obj).Rev = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Rev",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type792_W.Type796_b).GetProperty("Rev", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type792_W.Type796_b),
			Converter = null,
			Getter = (object obj) => ((Type792_W.Type796_b)obj).Hash,
			Setter = delegate(object obj, string? value)
			{
				((Type792_W.Type796_b)obj).Hash = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Hash",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type792_W.Type796_b).GetProperty("Hash", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		return array;
	}

	private void Method6149_A(Utf8JsonWriter P_0, Type792_W.Type796_b? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteString(field7432_A, value.Rev);
		P_0.WriteString(field7439_d, value.Hash);
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<Type792_W.Type797_C> Method6151_d(JsonSerializerOptions P_0)
	{
		if (!Method6170_A(P_0, out JsonTypeInfo<Type792_W.Type797_C> jsonTypeInfo))
		{
			JsonObjectInfoValues<Type792_W.Type797_C> objectInfo = new JsonObjectInfoValues<Type792_W.Type797_C>
			{
				ObjectCreator = () => new Type792_W.Type797_C(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext jsonSerializerContext) => Method6152_E(P_0),
				ConstructorParameterMetadataInitializer = null,
				ConstructorAttributeProviderFactory = () => typeof(Type792_W.Type797_C).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Array.Empty<Type>(), null),
				SerializeHandler = Method6153_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(P_0, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] Method6152_E(JsonSerializerOptions P_0)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[3];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type792_W.Type797_C),
			Converter = null,
			Getter = (object obj) => ((Type792_W.Type797_C)obj).Rev,
			Setter = delegate(object obj, string? value)
			{
				((Type792_W.Type797_C)obj).Rev = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Rev",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type792_W.Type797_C).GetProperty("Rev", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type792_W.Type797_C),
			Converter = null,
			Getter = (object obj) => ((Type792_W.Type797_C)obj).Hash,
			Setter = delegate(object obj, string? value)
			{
				((Type792_W.Type797_C)obj).Hash = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Hash",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type792_W.Type797_C).GetProperty("Hash", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null)
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo2);
		JsonPropertyInfoValues<List<Type792_W.Type796_b>> propertyInfo3 = new JsonPropertyInfoValues<List<Type792_W.Type796_b>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(Type792_W.Type797_C),
			Converter = null,
			Getter = (object obj) => ((Type792_W.Type797_C)obj).Sent,
			Setter = delegate(object obj, List<Type792_W.Type796_b>? value)
			{
				((Type792_W.Type797_C)obj).Sent = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Sent",
			JsonPropertyName = null,
			AttributeProviderFactory = () => typeof(Type792_W.Type797_C).GetProperty("Sent", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(List<Type792_W.Type796_b>), Array.Empty<Type>(), null)
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(P_0, propertyInfo3);
		return array;
	}

	private void Method6153_A(Utf8JsonWriter P_0, Type792_W.Type797_C? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		P_0.WriteString(field7432_A, value.Rev);
		P_0.WriteString(field7439_d, value.Hash);
		P_0.WritePropertyName(field7440_E);
		Method6159_A(P_0, value.Sent);
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<Dictionary<string, Type792_W.Type797_C>> Method6155_e(JsonSerializerOptions P_0)
	{
		if (!Method6170_A(P_0, out JsonTypeInfo<Dictionary<string, Type792_W.Type797_C>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<string, Type792_W.Type797_C>> collectionInfo = new JsonCollectionInfoValues<Dictionary<string, Type792_W.Type797_C>>
			{
				ObjectCreator = () => new Dictionary<string, Type792_W.Type797_C>(),
				SerializeHandler = Method6156_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<string, Type792_W.Type797_C>, string, Type792_W.Type797_C>(P_0, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void Method6156_A(Utf8JsonWriter P_0, Dictionary<string, Type792_W.Type797_C>? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartObject();
		foreach (KeyValuePair<string, Type792_W.Type797_C> item in value)
		{
			P_0.WritePropertyName(item.Key);
			Method6153_A(P_0, item.Value);
		}
		P_0.WriteEndObject();
	}

	private JsonTypeInfo<List<Type792_W.Type796_b>> Method6158_F(JsonSerializerOptions P_0)
	{
		if (!Method6170_A(P_0, out JsonTypeInfo<List<Type792_W.Type796_b>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<Type792_W.Type796_b>> collectionInfo = new JsonCollectionInfoValues<List<Type792_W.Type796_b>>
			{
				ObjectCreator = () => new List<Type792_W.Type796_b>(),
				SerializeHandler = Method6159_A
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<Type792_W.Type796_b>, Type792_W.Type796_b>(P_0, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void Method6159_A(Utf8JsonWriter P_0, List<Type792_W.Type796_b>? value)
	{
		if (value == null)
		{
			P_0.WriteNullValue();
			return;
		}
		P_0.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			Method6149_A(P_0, value[i]);
		}
		P_0.WriteEndArray();
	}

	private JsonTypeInfo<int> Method6161_f(JsonSerializerOptions P_0)
	{
		if (!Method6170_A(P_0, out JsonTypeInfo<int> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<int>(P_0, JsonMetadataServices.Int32Converter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<long> Method6163_G(JsonSerializerOptions P_0)
	{
		if (!Method6170_A(P_0, out JsonTypeInfo<long> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<long>(P_0, JsonMetadataServices.Int64Converter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<string> Method6165_g(JsonSerializerOptions P_0)
	{
		if (!Method6170_A(P_0, out JsonTypeInfo<string> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<string>(P_0, JsonMetadataServices.StringConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	public Type807_w()
		: base(null)
	{
	}

	public Type807_w(JsonSerializerOptions P_0)
		: base(P_0)
	{
	}

	private static bool Method6170_A<TJsonMetadataType>(JsonSerializerOptions P_0, out JsonTypeInfo<TJsonMetadataType> P_1)
	{
		JsonConverter jsonConverter = Method6171_A(typeof(TJsonMetadataType), P_0);
		if (jsonConverter != null)
		{
			P_1 = JsonMetadataServices.CreateValueInfo<TJsonMetadataType>(P_0, jsonConverter);
			return true;
		}
		P_1 = null;
		return false;
	}

	private static JsonConverter? Method6171_A(Type P_0, JsonSerializerOptions P_1)
	{
		for (int i = 0; i < P_1.Converters.Count; i++)
		{
			JsonConverter jsonConverter = P_1.Converters[i];
			if (jsonConverter != null && jsonConverter.CanConvert(P_0))
			{
				return Method6172_A(P_0, jsonConverter, P_1, false);
			}
		}
		return null;
	}

	private static JsonConverter Method6172_A(Type P_0, JsonConverter P_1, JsonSerializerOptions P_2, bool P_3 = true)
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
			return Method6137_A(P_1);
		}
		if (P_0 == typeof(Type792_W.Type794_a))
		{
			return Method6139_a(P_1);
		}
		if (P_0 == typeof(Type792_W.Type798_c))
		{
			return Method6143_b(P_1);
		}
		if (P_0 == typeof(Type792_W.Type796_b))
		{
			return Method6147_c(P_1);
		}
		if (P_0 == typeof(Type792_W.Type797_C))
		{
			return Method6151_d(P_1);
		}
		if (P_0 == typeof(Dictionary<string, Type792_W.Type797_C>))
		{
			return Method6155_e(P_1);
		}
		if (P_0 == typeof(List<Type792_W.Type796_b>))
		{
			return Method6158_F(P_1);
		}
		if (P_0 == typeof(int))
		{
			return Method6161_f(P_1);
		}
		if (P_0 == typeof(long))
		{
			return Method6163_G(P_1);
		}
		if (P_0 == typeof(string))
		{
			return Method6165_g(P_1);
		}
		return null;
	}

	JsonTypeInfo? IJsonTypeInfoResolver.GetTypeInfo(Type P_0, JsonSerializerOptions P_1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in Virtual_a
		return this.Virtual_a(P_0, P_1);
	}
}
