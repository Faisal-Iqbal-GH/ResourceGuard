using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using ResourceGuard.ClientShared;
using ResourceGuard.ClientShared.Extensions;
using ResourceGuard.Framework;
using ResourceGuard.WebPortal.Client;


var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddAuthenticationStateDeserialization();
builder.Services.AddClientSideFeatureServices();

// UI Framework Services






builder.Services.AddSingleton<ILocalStorageService, LocalStorageService>();
builder.Services.AddTransient<CookieHandler>();

// Dialog Service
builder.Services.AddSingleton<ResourceGuard.Framework.Services.DialogService>();

builder.Services.AddHttpClient<BaseHttpClient, HttpCookieClient>("ServerAPI", client =>
{
    client.BaseAddress = new Uri(builder.HostEnvironment.BaseAddress);
}).AddHttpMessageHandler<CookieHandler>();

await builder.Build().RunAsync();
