namespace PersonalCV.Services;

/// <summary>Loads a JSON content file for a given language.</summary>
public interface IContentLoader
{
    Task<T> LoadAsync<T>(string name, string language);
}
