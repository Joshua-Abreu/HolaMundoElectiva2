var builder = WebApplication.CreateBuilder(args);

// Render (y otros proveedores) indican el puerto con la variable PORT.
// Si no existe, se usa 8080 (el puerto del Dockerfile).
var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

var app = builder.Build();

app.MapGet("/", () => "¡Hola Mundo desde C# (.NET) y Docker!");

app.Run();
