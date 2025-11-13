var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!");
app.MapGet("/api", () => "hi");
app.MapGet("/api/{id}", (string id) => $"hi {id}    ");
app.Run();
