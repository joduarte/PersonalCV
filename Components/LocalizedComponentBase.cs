using Microsoft.AspNetCore.Components;
using PersonalCV.Services;

namespace PersonalCV.Components;

/// <summary>
/// Base for components that show translated text or language-specific data.
/// Override <see cref="LoadDataAsync"/> to load content; it re-runs whenever the language changes.
/// </summary>
public abstract class LocalizedComponentBase : ComponentBase, IDisposable
{
    [Inject] protected ILanguageService Language { get; set; } = default!;
    [Inject] protected ILocalizer L { get; set; } = default!;

    protected override async Task OnInitializedAsync()
    {
        Language.Changed += OnLanguageChanged;
        await RefreshAsync();
    }

    protected virtual Task LoadDataAsync() => Task.CompletedTask;

    private async Task RefreshAsync()
    {
        await L.EnsureLoadedAsync();
        await LoadDataAsync();
    }

    private void OnLanguageChanged() =>
        _ = InvokeAsync(async () =>
        {
            await RefreshAsync();
            StateHasChanged();
        });

    public void Dispose() => Language.Changed -= OnLanguageChanged;
}
