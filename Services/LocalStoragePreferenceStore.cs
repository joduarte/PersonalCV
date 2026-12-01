using Microsoft.JSInterop;

namespace PersonalCV.Services;

public sealed class LocalStoragePreferenceStore(IJSRuntime js) : IPreferenceStore
{
    public async Task<string?> GetAsync(string key)
    {
        try
        {
            return await js.InvokeAsync<string?>("localStorage.getItem", key);
        }
        catch (JSException)
        {
            return null; // Storage may be unavailable (e.g. private mode).
        }
    }

    public async Task SetAsync(string key, string value)
    {
        try
        {
            await js.InvokeVoidAsync("localStorage.setItem", key, value);
        }
        catch (JSException)
        {
            // The preference simply won't persist.
        }
    }
}
