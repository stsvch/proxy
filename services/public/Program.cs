var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => Results.Json(new
{
    service = "public-api",
    message = "Hello from the public API",
    timeUtc = DateTime.UtcNow
}));

app.MapGet("/health", () => Results.Ok("public-api-ok"));

app.Run("http://0.0.0.0:8080");
