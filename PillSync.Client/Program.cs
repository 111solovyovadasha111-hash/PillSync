using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using PillSync.Client;
using PillSync.Client.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

var apiBaseUrl = builder.Configuration["ApiBaseUrl"] ?? "http://localhost:5113";
if (!apiBaseUrl.EndsWith("/")) apiBaseUrl += "/";

builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri(apiBaseUrl)
});

// Регистрация всех клиентских сервисов
builder.Services.AddScoped<AuthApiService>();
builder.Services.AddScoped<MedicationApiService>();
builder.Services.AddScoped<EventsApiService>();
builder.Services.AddScoped<AiPlannerApiService>();
builder.Services.AddScoped<ProfileApiService>();

await builder.Build().RunAsync();
