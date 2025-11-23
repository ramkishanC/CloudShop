using Radzen;
using Web.UI.Client;
using Web.UI.Components;
using Web.UI.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRadzenComponents();

builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri("http://localhost:5000") // The Gateway URL
});

// Add services to the container.

builder.Services.AddScoped<ApiClient>();
builder.Services.AddScoped<IAuthUiService, AuthUiService>();

//builder.Services.AddRazorComponents()
//    .AddInteractiveServerComponents();
// Find this section:
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents(options => options.DetailedErrors = true); // <--- ADD THIS

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
