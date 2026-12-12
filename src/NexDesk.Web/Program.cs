using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;
using NexDesk.Web;
using NexDesk.Web.Providers;
using NexDesk.Web.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// API HttpClient — point to the backend API base URL
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"] ?? builder.HostEnvironment.BaseAddress)
});

// Auth services
builder.Services.AddBlazoredLocalStorage();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<CustomAuthStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp => sp.GetRequiredService<CustomAuthStateProvider>());
builder.Services.AddAuthorizationCore();

builder.Services.AddMudServices();

// Application services
builder.Services.AddScoped<OrganizationService>();
builder.Services.AddScoped<HrService>();
builder.Services.AddScoped<CrmService>();
builder.Services.AddScoped<CatalogService>();
builder.Services.AddScoped<InventoryService>();
builder.Services.AddScoped<ProcurementService>();
builder.Services.AddScoped<SalesService>();
builder.Services.AddScoped<FinanceService>();
builder.Services.AddScoped<AssetService>();
builder.Services.AddScoped<HelpdeskService>();

await builder.Build().RunAsync();
