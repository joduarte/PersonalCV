namespace PersonalCV.Services;

public sealed class LanguageService(IPreferenceStore store) : ILanguageService
{
    private const string StorageKey = "cv.language";

    public string Current { get; private set; } = "pt";

    // To add a language, add its code here and a data/<code>/ folder with the JSON files.
    public IReadOnlyList<string> Supported { get; } = ["pt", "en"];

    public event Action? Changed;

    public async Task InitializeAsync()
    {
        var saved = await store.GetAsync(StorageKey);
        if (saved is not null && Supported.Contains(saved))
        {
            Current = saved;
        }
    }

    public async Task SetAsync(string code)
    {
        if (code == Current || !Supported.Contains(code))
        {
            return;
        }

        Current = code;
        await store.SetAsync(StorageKey, code);
        Changed?.Invoke();
    }
}
