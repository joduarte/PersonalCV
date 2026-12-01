using System.Collections.Concurrent;
using System.Net.Http.Json;
using System.Text.Json;

namespace PersonalCV.Services;

public sealed class JsonContentLoader(HttpClient http) : IContentLoader
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);
    private readonly ConcurrentDictionary<string, object> _cache = new();

    public async Task<T> LoadAsync<T>(string name, string language)
    {
        var key = $"{language}/{name}";
        if (_cache.TryGetValue(key, out var cached))
        {
            return (T)cached;
        }

        var data = await http.GetFromJsonAsync<T>($"data/{key}.json", Options)
                   ?? throw new InvalidOperationException($"Content file 'data/{key}.json' is empty.");

        _cache[key] = data!;
        return data;
    }
}
