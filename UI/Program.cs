using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using UI.Authentication;
using UI.Clients;
using UI.Components;
using UI.Exstensions;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents(options =>
    {
        options.DetailedErrors = true;
    });


builder.Services.AddSignalR();


// Authentication & Authorization
builder.Services.AddAuthentication();
builder.Services.AddAuthorization();

builder.Services.AddCascadingAuthenticationState();

builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<AuthManager>();
builder.Services.AddScoped<CustomAuthStateProvider>();

builder.Services.AddScoped<AuthenticationStateProvider>(provider =>
    provider.GetRequiredService<CustomAuthStateProvider>());

builder.Services.AddSingleton<ITokenStore, TokenStore>();
builder.Services.AddTransient<AuthHeaderHandler>();

builder.Services.AddScoped<MonitoringHubClient>();
builder.Services.AddScoped<AlertHubClient>();



//Bases fpr authHandler

var userBase = builder.Configuration["ApiSettings:UserBaseUrl"];

var incidentBase = builder.Configuration["Incident:IncidentUrl"];

var configBase = builder.Configuration["Alerting:ConfigUrl"];

var sharedBase = builder.Configuration["Shared:SharedUrl"];

builder.Services.AddHttpClient<AuthClient>(c =>
{
    c.BaseAddress = new Uri(userBase!);
})
    .AddHttpMessageHandler<AuthHeaderHandler>();

builder.Services.AddHttpClient<UserClient>(c =>
{
    c.BaseAddress = new Uri(userBase!);
})
    .AddHttpMessageHandler<AuthHeaderHandler>();


builder.Services.AddHttpClient<RegisterClient>(c =>
{
    c.BaseAddress = new Uri(userBase!);
})
    .AddHttpMessageHandler<AuthHeaderHandler>();

builder.Services.AddHttpClient<AssignmentClient>(c =>
{
    c.BaseAddress = new Uri(incidentBase!);
})
    .AddHttpMessageHandler<AuthHeaderHandler>();

builder.Services.AddHttpClient<IncidentClient>(c =>
{
    c.BaseAddress = new Uri(incidentBase!);
})
    .AddHttpMessageHandler<AuthHeaderHandler>();

builder.Services.AddHttpClient<ConfigClient>(c =>
{
    c.BaseAddress = new Uri(configBase!);
})
    .AddHttpMessageHandler<AuthHeaderHandler>();

builder.Services.AddHttpClient<PlaybookClient>(c =>
{
    c.BaseAddress = new Uri(sharedBase!);
})
    .AddHttpMessageHandler<AuthHeaderHandler>();


//

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.UseAntiforgery();

app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
