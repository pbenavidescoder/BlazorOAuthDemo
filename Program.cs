using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using BlazorGitHubDashboard.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration
    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables();

var githubClientId = Environment.GetEnvironmentVariable("GITHUB_CLIENT_ID")
    ?? builder.Configuration["Authentication:GitHub:ClientId"];

var githubClientSecret = Environment.GetEnvironmentVariable("GITHUB_CLIENT_SECRET")
    ?? builder.Configuration["Authentication:GitHub:ClientSecret"];

var missing = new List<string>();
if (string.IsNullOrWhiteSpace(githubClientId)) missing.Add("GITHUB_CLIENT_ID / Authentication:GitHub:ClientId");
if (string.IsNullOrWhiteSpace(githubClientSecret)) missing.Add("GITHUB_CLIENT_SECRET / Authentication:GitHub:ClientSecret");

if (missing.Any())
{
    var msg = $"Missing required configuration: {string.Join(", ", missing)}. " +
              "Set them as environment variables, or in appsettings (not recommended for secrets).";
    throw new InvalidOperationException(msg);
}

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();
builder.Services.AddSingleton<WeatherForecastService>();
//builder.Services.Configure<GitHubOAuthSettings>(builder.Configuration.GetSection("Authentication:GitHub"));
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = "GitHub";
})
.AddCookie(options =>
{
    options.ExpireTimeSpan = TimeSpan.FromMinutes(5);
    options.SlidingExpiration = false;
    options.Cookie.Name = "GitHubAuth";
})

.AddOAuth("GitHub", options =>
{
    var config = builder.Configuration.GetSection("Authentication:GitHub");

    options.ClientId = githubClientId!;
    options.ClientSecret = githubClientSecret!;

    options.CallbackPath = config["CallbackPath"]!;

    options.AuthorizationEndpoint = config["AuthorizationEndpoint"]!;
    options.TokenEndpoint = config["TokenEndpoint"]!;
    options.UserInformationEndpoint = config["UserInformationEndpoint"]!;

    options.Scope.Add("read:user");

    options.ClaimActions.MapJsonKey("urn:github:login", "login");
    options.ClaimActions.MapJsonKey("urn:github:name", "name");
    options.ClaimActions.MapJsonKey("urn:github:url", "html_url");
    options.ClaimActions.MapJsonKey("urn:github:avatar_url", "avatar_url");


    options.SaveTokens = true;

    options.Events.OnCreatingTicket = async context =>
    {
        var request = new HttpRequestMessage(HttpMethod.Get, context.Options.UserInformationEndpoint);
        request.Headers.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
        request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", context.AccessToken);

        var response = await context.Backchannel.SendAsync(request);
        var user = System.Text.Json.JsonDocument.Parse(await response.Content.ReadAsStringAsync());

        context.RunClaimActions(user.RootElement);
    };

});
builder.Services.AddHttpContextAccessor();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.MapGet("/login", async context =>
{
    await context.ChallengeAsync("GitHub", new AuthenticationProperties() { RedirectUri = "/profile", AllowRefresh = true, IsPersistent = false });
});

app.MapGet("/logout", async context =>
{
    await context.SignOutAsync("Cookies");
    context.Response.Redirect("/");
});

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");


app.Run();
