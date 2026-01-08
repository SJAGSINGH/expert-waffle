var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// This is a "Catch-All" - it doesn't care about the URL path
app.MapMethods("/{*suffix}", new[] { "GET", "POST" }, async (HttpContext context) => 
{
    using var reader = new StreamReader(context.Request.Body);
    var body = await reader.ReadToEndAsync();
    
    Console.WriteLine("\n[SUCCESS!] Signal Received!");
    Console.WriteLine($"Method: {context.Request.Method}");
    Console.WriteLine($"Body: {body}");
    
    return Results.Ok("Expert-Waffle is listening!");
});

app.Run();




