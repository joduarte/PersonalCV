using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using PersonalCV;
using PersonalCV.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(_ => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
builder.Services.AddCvServices();

var host = builder.Build();

await host.Services.GetRequiredService<ILanguageService>().InitializeAsync();

// Warm the cache so pages render instantly, with no loading spinner between routes.
await host.Services.GetRequiredService<ILocalizer>().EnsureLoadedAsync();
var cv = host.Services.GetRequiredService<ICvRepository>();
await Task.WhenAll(cv.GetProfileAsync(), cv.GetExperienceAsync(), cv.GetSkillsAsync(), cv.GetEducationAsync());

await host.RunAsync();
