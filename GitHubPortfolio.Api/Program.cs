using GitHubPortfolio.Api;
using GitHubPortfolio.Service.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var token = builder.Configuration["GitHub:Token"];

builder.Services.AddScoped<IGitHubService>(_ => new GitHubService(token));
builder.Services.Decorate<IGitHubService,CachedGitHubService>();
builder.Services.AddMemoryCache();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
