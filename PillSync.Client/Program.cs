using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using PillSync.Client;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient 
{ 
    BaseAddress = new Uri("http://localhost:5113") //нужно заменить на реальный порт
});

builder.Services.AddScoped<PillSync.Client.Services.AuthApiService>();
builder.Services.AddScoped<PillSync.Client.Services.MedicationApiService>();
builder.Services.AddScoped<PillSync.Client.Services.EventsApiService>();
builder.Services.AddScoped<PillSync.Client.Services.AiPlannerApiService>();
builder.Services.AddScoped<PillSync.Client.Services.ProfileApiService>();

await builder.Build().RunAsync();
