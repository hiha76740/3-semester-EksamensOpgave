using EmailService.ApplicationLib.Extensions;
using EmailService.InfrastructureLib.Extensions;
using VidensVejen.BuildingBlocksLib.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddDaprClient();

builder.Services.AddDatabaseDI(builder.Configuration);
builder.Services.AddHandlerDI();
builder.Services.AddInboxStrategiesDI();
builder.Services.AddBackgroundWorkersDI();
builder.Services.AddEventPublisherDI();
builder.Services.AddRepositoryDI();
builder.Services.AddServiceDI();
builder.Services.AddUnitOfWorkDI();

builder.Services.AddSingleton(builder.Configuration);

builder.Services.AddControllers();

var serviceName = builder.Environment.ApplicationName[..^4];

builder.Services.AddOpenApi(options =>
    options.WithCustomApiInfo(serviceName));

var app = builder.Build();
app.Services.ApplyDatabaseMigrations();

if (app.Environment.IsDevelopment())
{
    app.MapDefaultEndpoints();
    app.MapOpenApi();
    app.AddCustomScalar(serviceName);
}
else
{
    app.MapHealthChecks("/health");
}

//app.UseHttpsRedirection();

app.UseCloudEvents();
app.UseAuthorization();
app.MapSubscribeHandler();
app.MapControllers();

app.Run();
