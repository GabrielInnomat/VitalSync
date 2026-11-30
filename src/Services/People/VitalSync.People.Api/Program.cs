using VitalSync.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();
builder.AddNpgSqlReadinessCheck(connectionName: "people-write", name: "people-write");
builder.AddNpgSqlReadinessCheck(connectionName: "people-read", name: "people-read");
builder.AddRabbitMqReadinessCheck();

builder.Services.AddProblemDetails();

var app = builder.Build();
app.UseExceptionHandler();
app.MapGet("/", () => "VitalSync People service is running.");

app.MapDefaultEndpoints();
await app.RunAsync().ConfigureAwait(false);
