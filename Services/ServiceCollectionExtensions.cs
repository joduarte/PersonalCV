using Microsoft.Extensions.DependencyInjection;

namespace PersonalCV.Services;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddCvServices(this IServiceCollection services) => services
        .AddScoped<IPreferenceStore, LocalStoragePreferenceStore>()
        .AddScoped<ILanguageService, LanguageService>()
        .AddScoped<IContentLoader, JsonContentLoader>()
        .AddScoped<ILocalizer, Localizer>()
        .AddScoped<ICvRepository, CvRepository>();
}
