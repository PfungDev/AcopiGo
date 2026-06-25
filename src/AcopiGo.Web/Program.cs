using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using AcopiGo.Web;
using AcopiGo.Web.Helpers;
using AcopiGo.Web.Services;
using System;
using System.Net.Http;
using Microsoft.Extensions.DependencyInjection;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Point HttpClient to the backend Web API port
builder.Services.AddScoped(sp => new HttpClient 
{ 
    BaseAddress = new Uri("http://localhost:6005/") 
});

builder.Services.AddScoped<LocalStorageHelper>();
builder.Services.AddScoped<ApiService>();

var host = builder.Build();

// Pre-initialize ApiService to load any saved JWT credentials
var apiService = host.Services.GetRequiredService<ApiService>();
await apiService.InitializeAsync();

await host.RunAsync();
