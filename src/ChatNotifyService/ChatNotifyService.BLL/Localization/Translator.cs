using System.Collections.Concurrent;
using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace ChatNotifyService.BLL.Localization;

public class Translator(ILanguageContext ctx) : ITranslator
{
    private static readonly ConcurrentDictionary<string, Dictionary<string, string>> _cache = new();
    private static readonly Regex _placeholder = new(@"\{(\w+)\}", RegexOptions.Compiled);

    public string Get(string key, params object[] args)
    {
        var val = Lookup(key);
        return args.Length > 0 ? string.Format(val, args) : val;
    }

    public string GetWithParams(string key, IDictionary<string, string> values)
    {
        var val = Lookup(key);
        return _placeholder.Replace(val, m =>
            values.TryGetValue(m.Groups[1].Value, out var v) ? v : m.Value);
    }

    private string Lookup(string key)
    {
        var dict = _cache.GetOrAdd(ctx.Lang, LoadDict);
        if (dict.TryGetValue(key, out var val)) return val;

        var fallback = _cache.GetOrAdd("en", LoadDict);
        return fallback.TryGetValue(key, out var fallbackVal) ? fallbackVal : key;
    }

    private static Dictionary<string, string> LoadDict(string lang)
    {
        var assembly = Assembly.GetExecutingAssembly();
        var name = $"ChatNotifyService.BLL.Resources.{lang}.json";
        var stream = assembly.GetManifestResourceStream(name)
            ?? assembly.GetManifestResourceStream("ChatNotifyService.BLL.Resources.en.json")!;
        using var reader = new StreamReader(stream);
        return JsonSerializer.Deserialize<Dictionary<string, string>>(reader.ReadToEnd())
            ?? new Dictionary<string, string>();
    }
}
