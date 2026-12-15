using System.Reflection;
using System.Runtime.Loader;
using System.Text.Json;
using System.Text.Json.Serialization;
using ServisJaya.Shared;
using ServisJaya.Shared.Wire;

var rebuilt = typeof(WireJson).Assembly;
if (args.Length == 1)
{
    // Load the Android assembly separately, even when its name and version match.
    var context = new AssemblyLoadContext("Android");
    var original = context.LoadFromAssemblyPath(Path.GetFullPath(args[0]));
    var expected = PublicApi(original);
    var actual = PublicApi(rebuilt);
    if (!expected.SetEquals(actual))
    {
        foreach (var s in expected.Except(actual)) Console.Error.WriteLine("Missing " + s);
        foreach (var s in actual.Except(expected)) Console.Error.WriteLine("Added " + s);
        return 1;
    }
    Console.WriteLine($"Public API matches ({rebuilt.GetExportedTypes().Length} types, {actual.Count} entries including members and identity).");
}

int messages = 0;
foreach (var type in rebuilt.GetExportedTypes().Where(t => t.Namespace == typeof(WireJson).Namespace && t != typeof(WireJson)))
{
    var metadata = WireJson.Default.GetTypeInfo(type) ?? throw new Exception("Missing serializer for " + type);
    var json = JsonSerializer.Serialize(Activator.CreateInstance(type), metadata);
    var obj = JsonSerializer.Deserialize(json, metadata);
    if (obj is null || JsonSerializer.Serialize(obj, metadata) != json) throw new Exception("Round trip failed for " + type);
    messages++;
}
Console.WriteLine($"WireJson round trips passed ({messages} message types).");
const string sample = """{"nomor":2,"revisi":"v1","hash":"abc","ukuran":4,"diperbarui":7,"isi":"test"}""";
var slot = JsonSerializer.Deserialize(sample, WireJson.Default.SlotContent);
if (slot is not { Number: 2, Content: "test", UpdatedAt: 7 } || JsonSerializer.Serialize(slot, WireJson.Default.SlotContent) != sample)
    throw new Exception("SlotContent wire contract mismatch.");
if (!GameVersion.TryParse("0.1.12", out var version) || version.ToString() != "0.1.12")
    throw new Exception("Version parse failed.");
if (RankRules.JobPoints(5, 5, "wni", false, false) != 75 || RankRules.JobPoints(5, 5, "wni", true, false) != 0)
    throw new Exception("Job score check failed.");
Console.WriteLine("SlotContent payload, version and job score checks passed.");
return 0;

static HashSet<string> PublicApi(Assembly assembly)
{
    var set = new HashSet<string>(StringComparer.Ordinal) { assembly.GetName().FullName };
    const BindingFlags declared = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
    foreach (var type in assembly.GetExportedTypes())
    {
        set.Add($"{type} {type.Attributes} {type.BaseType} {string.Join(',', type.GetInterfaces().Select(i => i.ToString()).Order())}");
        foreach (var member in type.GetMembers(declared))
        {
            string detail = member switch
            {
                MethodBase method => $"{method.Attributes} " + string.Join(',', method.GetParameters().Select(p => $"{p.Name} {p.Attributes} {p.DefaultValue}")),
                FieldInfo field => $"{field.Attributes} {(field.IsLiteral ? field.GetRawConstantValue() : null)}",
                PropertyInfo prop => $"{prop.CanRead} {prop.CanWrite} " + prop.CustomAttributes.SingleOrDefault(a => a.AttributeType == typeof(JsonPropertyNameAttribute))?.ToString(),
                _ => ""
            };
            set.Add($"{type} {member.MemberType} {member} {detail}");
        }
    }
    return set;
}
