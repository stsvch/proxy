var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => Results.Json(new
{
    service = "admin-api",
    message = "Hello from the admin API",
    environment = builder.Environment.EnvironmentName,
    timeUtc = DateTime.UtcNow
}));

app.MapGet("/health", () => Results.Ok("admin-api-ok"));

app.Run("http://0.0.0.0:8080");
