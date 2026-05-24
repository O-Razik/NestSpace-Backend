using System.Collections.Concurrent;
using System.Reflection;
using System.Text.Json;

namespace UserSpaceService.BLL.Localization;

public class Translator(ILanguageContext ctx) : ITranslator
{
    private static readonly ConcurrentDictionary<string, Dictionary<string, string>> _cache = new();

    public string Get(string key, params object[] args)
    {
        var dict = _cache.GetOrAdd(ctx.Lang, LoadDict);
        if (!dict.TryGetValue(key, out var val))
        {
            dict = _cache.GetOrAdd("en", LoadDict);
            if (!dict.TryGetValue(key, out val))
            {
                return key;
            }
        }
        return args.Length > 0 ? string.Format(val, args) : val;
    }

    private static Dictionary<string, string> LoadDict(string lang)
    {
        var assembly = Assembly.GetExecutingAssembly();
        var name = $"UserSpaceService.BLL.Resources.{lang}.json";
        var stream = assembly.GetManifestResourceStream(name)
            ?? assembly.GetManifestResourceStream("UserSpaceService.BLL.Resources.en.json")!;
        using var reader = new StreamReader(stream);
        return JsonSerializer.Deserialize<Dictionary<string, string>>(reader.ReadToEnd())
            ?? new Dictionary<string, string>();
    }
}
