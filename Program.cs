var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => new { message = "Hello, world!" });
app.MapGet("/time", () => new { serverTime = DateTime.UtcNow });

app.Run();
