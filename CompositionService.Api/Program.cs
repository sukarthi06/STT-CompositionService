using CompositionService.Api.Endpoints;
using CompositionService.Application;
using CompositionService.Infra;
using CompositionService.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);

builder.AddGatewayKeyVault();
builder.AddServiceDefaults();

builder.Services.AddApplication();
builder.Host.AddHostInfrastructure(builder.Configuration);
builder.Services.AddInfrastructure(builder.Configuration);
if (!builder.Environment.IsEnvironment("Local"))
{
    builder.Services.AddObservability(builder.Configuration);
}
builder.Services.AddSingleton<RecordingListResponseMapper>();

builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseExceptionHandler();
app.UseMiddleware<GatewaySecretMiddleware>();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment() || app.Environment.IsEnvironment("Local"))
{
    app.MapOpenApi();
}

app.MapDefaultEndpoints();

app.MapGet("/", () => "CompositionService.Api is running.");
app.MapRecordingListEndpoints();

app.Run();