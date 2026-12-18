using AdSlots;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.ConfigureKestrel(options => options.Limits.MaxRequestBodySize = 32_768);
var app = builder.Build();
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapPost("/schedule", (Plan input) =>
{
    try { return Results.Ok(Scheduler.Build(input)); }
    catch (ArgumentException e) { return Results.BadRequest(new { error = e.Message }); }
});

app.Run();
