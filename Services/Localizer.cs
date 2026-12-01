namespace PersonalCV.Services;

public sealed class Localizer(ILanguageService language, IContentLoader loader) : ILocalizer
{
    private IReadOnlyDictionary<string, string> _strings = new Dictionary<string, string>();
    private string? _loadedFor;

    public string this[string key] => _strings.TryGetValue(key, out var value) ? value : key;

    public async Task EnsureLoadedAsync()
    {
        var current = language.Current;
        if (_loadedFor == current)
        {
            return;
        }

        _strings = await loader.LoadAsync<Dictionary<string, string>>("ui", current);
        _loadedFor = current;
    }
}
