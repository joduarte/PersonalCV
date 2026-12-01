namespace PersonalCV.Services;

/// <summary>Persists small user preferences (e.g. the chosen language).</summary>
public interface IPreferenceStore
{
    Task<string?> GetAsync(string key);
    Task SetAsync(string key, string value);
}
