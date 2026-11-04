using PortfolioDemo;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<DemoConversationService>();
builder.Services.AddSingleton<DemoToolRegistry>();
builder.Services.AddSingleton<DemoTaskService>();
var app = builder.Build();

app.MapGet("/api/demo/overview", () => Results.Ok(new
{
    application = "ApiTMCentral Portfolio Edition",
    mode = "demo-only",
    channels = new[] { "WEB_CHAT", "WHATSAPP", "GOOGLE_CHAT" },
    agents = new[] { "logistics", "inventory", "sales" }
}));

app.MapGet("/api/demo/tools", (string agent, DemoToolRegistry registry) =>
    Results.Ok(registry.ForAgent(agent)));

app.MapPost("/api/demo/messages", (IncomingMessage input, DemoConversationService service) =>
{
    try { return Results.Ok(service.Process(input)); }
    catch (ArgumentException e) { return Results.BadRequest(new { error = e.Message }); }
});

app.MapGet("/api/demo/tasks", (DemoTaskService service) => Results.Ok(service.List()));
app.MapPost("/api/demo/tasks", (NewTask input, DemoTaskService service) =>
{
    try { return Results.Created("/api/demo/tasks", service.Create(input)); }
    catch (ArgumentException e) { return Results.BadRequest(new { error = e.Message }); }
});

app.Run();
