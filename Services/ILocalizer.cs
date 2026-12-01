namespace PersonalCV.Services;

/// <summary>Translates UI strings (data/&lt;lang&gt;/ui.json).</summary>
public interface ILocalizer
{
    string this[string key] { get; }
    Task EnsureLoadedAsync();
}
