namespace PersonalCV.Services;

/// <summary>Owns the current UI/content language and notifies when it changes.</summary>
public interface ILanguageService
{
    string Current { get; }
    IReadOnlyList<string> Supported { get; }
    event Action? Changed;

    Task InitializeAsync();
    Task SetAsync(string code);
}
